using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;
using System.Runtime.CompilerServices;
using System.Runtime.Loader;
using System.Text.Json;

if (args.Length < 4 || args[0] is not ("main" or "beta") ||
    args[1] is not ("main" or "beta"))
{
    Console.Error.WriteLine(
        "Usage: CompatibilityProbe <runtime-branch> <build-branch> <game-assembly-dir> <FGOCore.dll> [artifact.dll ...]\n" +
        "Branches: main, beta (versions pinned in Sts2Compatibility.props).");
    return 2;
}

var runtimeBranch = args[0];
var buildBranch = args[1];
var gameAssemblyDir = Path.GetFullPath(args[2]);
var corePath = Path.GetFullPath(args[3]);
var artifactPaths = args.Skip(4).Select(Path.GetFullPath).ToArray();
var settings = Assembly.GetExecutingAssembly().GetCustomAttributes<AssemblyMetadataAttribute>()
    .ToDictionary(attribute => attribute.Key, attribute => attribute.Value!, StringComparer.Ordinal);
string Setting(string name) => settings.TryGetValue(name, out var value) && !string.IsNullOrWhiteSpace(value)
    ? value : throw new InvalidOperationException($"Missing probe build setting {name}; rebuild from Sts2Compatibility.props.");
var expectedBaseLibVersion = Setting("FgoBaseLibVersion");
var expectedRitsuVersion = Setting("FgoRitsuLibVersion");
var expectedRuntimeVersion = Setting(runtimeBranch switch
{
    "main" => "FgoMainVersion",
    _ => "FgoBetaVersion"
});
var releaseInfoPath = Path.GetFullPath(Path.Combine(gameAssemblyDir, "..", "release_info.json"));
if (!File.Exists(releaseInfoPath))
{
    Console.Error.WriteLine($"Cannot verify {runtimeBranch} {expectedRuntimeVersion}: {releaseInfoPath} is missing.");
    return 2;
}
using (var releaseInfo = JsonDocument.Parse(File.ReadAllText(releaseInfoPath)))
{
    var actualVersion = releaseInfo.RootElement.GetProperty("version").GetString()?.TrimStart('v');
    if (actualVersion != expectedRuntimeVersion)
    {
        Console.Error.WriteLine($"Runtime fixture mismatch: {runtimeBranch} requires {expectedRuntimeVersion}, found {actualVersion}.");
        return 2;
    }
}
var explicitSearchDirectories = artifactPaths
    .Select(path => Path.GetDirectoryName(path)!)
    .Prepend(Path.GetDirectoryName(corePath)!)
    .Prepend(gameAssemblyDir)
    .ToList();

string? baseLibRuntimeOverride = null;
var configuredBaseLibRuntime = Environment.GetEnvironmentVariable("FGO_BASELIB_RUNTIME_DLL");
if (!string.IsNullOrWhiteSpace(configuredBaseLibRuntime))
{
    baseLibRuntimeOverride = Path.GetFullPath(configuredBaseLibRuntime);
    if (!File.Exists(baseLibRuntimeOverride))
        throw new FileNotFoundException("Configured BaseLib runtime override was not found.", baseLibRuntimeOverride);
    explicitSearchDirectories.Insert(0, Path.GetDirectoryName(baseLibRuntimeOverride)!);
}

var userProfile = Environment.GetEnvironmentVariable("USERPROFILE")
                  ?? Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
var nugetRoot = Environment.GetEnvironmentVariable("NUGET_PACKAGES")
                ?? Path.Combine(userProfile, ".nuget", "packages");
var baseLibPackageDirectory = Path.Combine(nugetRoot, "alchyr.sts2.baselib", expectedBaseLibVersion, "lib", "net9.0");
explicitSearchDirectories.Add(baseLibPackageDirectory);

var ritsuPackageName = (runtimeBranch switch
{
    "beta" => Setting("FgoRitsuBetaPackage"),
    _ => Setting("FgoRitsuMainPackage")
}).ToLowerInvariant();
var ritsuPackageRoot = Path.Combine(nugetRoot, ritsuPackageName, expectedRitsuVersion);
var configuredRitsuRuntime = Environment.GetEnvironmentVariable("FGO_RITSULIB_RUNTIME_DIR");
var ritsuAssemblyDirectory = string.IsNullOrWhiteSpace(configuredRitsuRuntime)
    ? Path.Combine(ritsuPackageRoot, "lib", "net9.0")
    : Path.GetFullPath(configuredRitsuRuntime);
var ritsuAssemblyNames = new[]
{
    "STS2-RitsuLib", "STS2-RitsuLib.Runtime", "STS2-RitsuLib.Shared", "STS2-RitsuLib.Ui", "STS2-RitsuLib.Settings"
};
foreach (var assemblyName in ritsuAssemblyNames)
{
    if (!File.Exists(Path.Combine(ritsuAssemblyDirectory, assemblyName + ".dll")))
    {
        Console.Error.WriteLine($"RitsuLib {expectedRitsuVersion} for {runtimeBranch}: {assemblyName}.dll is missing from {ritsuAssemblyDirectory}.");
        return 2;
    }
}
explicitSearchDirectories.Insert(0, ritsuAssemblyDirectory);

var searchDirectories = explicitSearchDirectories.Distinct(StringComparer.OrdinalIgnoreCase).ToArray();

AssemblyLoadContext.Default.Resolving += (_, assemblyName) =>
{
    string? fallback = null;
    foreach (var directory in searchDirectories)
    {
        var candidate = Path.Combine(directory, $"{assemblyName.Name}.dll");
        if (!File.Exists(candidate)) continue;

        fallback ??= candidate;
        if (assemblyName.Version == null ||
            AssemblyName.GetAssemblyName(candidate).Version == assemblyName.Version)
            return AssemblyLoadContext.Default.LoadFromAssemblyPath(candidate);
    }

    return fallback == null ? null : AssemblyLoadContext.Default.LoadFromAssemblyPath(fallback);
};

var baseLibPath = baseLibRuntimeOverride ?? Path.Combine(baseLibPackageDirectory, "BaseLib.dll");
if (!File.Exists(baseLibPath))
{
    Console.Error.WriteLine(
        $"BaseLib {expectedBaseLibVersion} was not found at {baseLibPath}.");
    return 2;
}

var baseLib = AssemblyLoadContext.Default.LoadFromAssemblyPath(baseLibPath);
var ritsuAssemblies = ritsuAssemblyNames.Select(name => AssemblyLoadContext.Default.LoadFromAssemblyPath(
    Path.Combine(ritsuAssemblyDirectory, name + ".dll"))).ToArray();
var ritsuLib = ritsuAssemblies[0];
foreach (var assembly in ritsuAssemblies)
{
    var expectedPath = Path.Combine(ritsuAssemblyDirectory, assembly.GetName().Name + ".dll");
    if (!string.Equals(assembly.Location, expectedPath, StringComparison.OrdinalIgnoreCase))
        throw new InvalidOperationException($"RitsuLib runtime was preloaded from {assembly.Location}, expected {expectedPath}.");
}
Console.WriteLine($"Runtime fixture: {runtimeBranch} {expectedRuntimeVersion}; BaseLib: {baseLibPath}; RitsuLib: {ritsuAssemblyDirectory}");

try
{
    static void Assert(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }

    static Type RequireType(Assembly assembly, string name) =>
        assembly.GetType(name, throwOnError: true)!;

    // Public contracts can be forwarded by the facade or live in one of the split assemblies.
    Type RequireRitsuType(string name) => ritsuAssemblies
        .Select(assembly => assembly.GetType(name, throwOnError: false))
        .FirstOrDefault(type => type is not null)
        ?? throw new TypeLoadException($"RitsuLib contract {name} was not found in the selected runtime.");

    static MethodInfo RequireDeclaredMethod(Type type, string name, params Type[] parameters) =>
        type.GetMethod(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly,
            binder: null, types: parameters, modifiers: null)
        ?? throw new MissingMethodException(type.FullName, $"{name}({string.Join(", ", parameters.Select(t => t.Name))})");

    static MethodInfo RequirePublicStaticMethod(Type type, string name, params Type[] parameters) =>
        type.GetMethod(name, BindingFlags.Static | BindingFlags.Public,
            binder: null, types: parameters, modifiers: null)
        ?? throw new MissingMethodException(type.FullName, $"{name}({string.Join(", ", parameters.Select(t => t.Name))})");

    static string? GetReferenceAssemblyName(MetadataReader metadata, EntityHandle handle)
    {
        while (!handle.IsNil)
        {
            switch (handle.Kind)
            {
                case HandleKind.AssemblyReference:
                    return metadata.GetString(metadata.GetAssemblyReference((AssemblyReferenceHandle)handle).Name);
                case HandleKind.TypeReference:
                    handle = metadata.GetTypeReference((TypeReferenceHandle)handle).ResolutionScope;
                    continue;
                default:
                    return null;
            }
        }

        return null;
    }

    static bool IsRitsuAssembly(string? assemblyName) =>
        string.Equals(assemblyName, "STS2-RitsuLib", StringComparison.OrdinalIgnoreCase) ||
        assemblyName?.StartsWith("STS2-RitsuLib.", StringComparison.OrdinalIgnoreCase) == true;

    static bool IsRuntimeContractAssembly(string? assemblyName) => IsRitsuAssembly(assemblyName) ||
        (assemblyName is not null && assemblyName.ToUpperInvariant() is
            "STS2" or "BASELIB" or "FGOCORE" or "0HARMONY" or "GODOTSHARP");

    static (int Types, int Members, int ForwardedRitsuTypes) ValidateRuntimeReferences(
        string artifactPath,
        Module module,
        string runtime)
    {
        using var stream = File.OpenRead(artifactPath);
        using var pe = new PEReader(stream);
        var metadata = pe.GetMetadataReader();
        var resolvedTypes = 0;
        var resolvedMembers = 0;
        var forwardedRitsuTypes = 0;

        foreach (var handle in metadata.TypeReferences)
        {
            var type = metadata.GetTypeReference(handle);
            var assemblyName = GetReferenceAssemblyName(metadata, type.ResolutionScope);
            if (!IsRuntimeContractAssembly(assemblyName)) continue;

            var token = MetadataTokens.GetToken(handle);
            try
            {
                var resolvedType = module.ResolveType(token);
                if (resolvedType is null)
                {
                    throw new TypeLoadException($"Metadata token 0x{token:X8} did not resolve.");
                }

                if (IsRitsuAssembly(assemblyName) &&
                    !string.Equals(resolvedType.Assembly.GetName().Name, assemblyName, StringComparison.OrdinalIgnoreCase))
                    forwardedRitsuTypes++;

                resolvedTypes++;
            }
            catch (Exception exception)
            {
                var namespaceName = metadata.GetString(type.Namespace);
                var typeName = metadata.GetString(type.Name);
                throw new InvalidOperationException(
                    $"{Path.GetFileName(artifactPath)} references {assemblyName} type " +
                    $"{namespaceName}.{typeName} that is unavailable on the {runtime} runtime " +
                    $"(token 0x{token:X8}).", exception);
            }
        }

        foreach (var handle in metadata.MemberReferences)
        {
            var member = metadata.GetMemberReference(handle);
            var assemblyName = GetReferenceAssemblyName(metadata, member.Parent);
            if (!IsRuntimeContractAssembly(assemblyName)) continue;

            var token = MetadataTokens.GetToken(handle);
            try
            {
                if (module.ResolveMember(token) is null)
                {
                    throw new MissingMemberException($"Metadata token 0x{token:X8} did not resolve.");
                }

                resolvedMembers++;
            }
            catch (Exception exception)
            {
                var typeName = member.Parent.Kind == HandleKind.TypeReference
                    ? metadata.GetString(metadata.GetTypeReference((TypeReferenceHandle)member.Parent).Name)
                    : member.Parent.Kind.ToString();
                var memberName = metadata.GetString(member.Name);
                throw new InvalidOperationException(
                    $"{Path.GetFileName(artifactPath)} references {assemblyName} member {typeName}.{memberName} " +
                    $"that is unavailable on the {runtime} runtime (token 0x{token:X8}).", exception);
            }
        }

        return (resolvedTypes, resolvedMembers, forwardedRitsuTypes);
    }

    static IEnumerable<CustomAttributeData> HarmonyPatchAttributes(MemberInfo member) =>
        member.CustomAttributes.Where(attribute =>
            attribute.AttributeType.FullName == "HarmonyLib.HarmonyPatch");

    static bool IsHarmonyPatchMethod(MethodInfo method) =>
        method.Name is "Prefix" or "Postfix" or "Transpiler" or "Finalizer" or
            "InnerPrefix" or "InnerPostfix" ||
        method.CustomAttributes.Any(attribute => attribute.AttributeType.FullName is
            "HarmonyLib.HarmonyPrefix" or "HarmonyLib.HarmonyPostfix" or
            "HarmonyLib.HarmonyTranspiler" or "HarmonyLib.HarmonyFinalizer" or
            "HarmonyLib.HarmonyInnerPrefix" or "HarmonyLib.HarmonyInnerPostfix");

    static void MergeHarmonyPatchAttribute(
        CustomAttributeData attribute,
        ref Type? declaringType,
        ref string? methodName,
        ref string? methodType,
        ref Type[]? argumentTypes)
    {
        var parameters = attribute.Constructor.GetParameters();
        for (var index = 0; index < parameters.Length; index++)
        {
            var parameter = parameters[index];
            var argument = attribute.ConstructorArguments[index];
            switch (parameter.Name)
            {
                case "declaringType" when argument.Value is Type type:
                    declaringType = type;
                    break;
                case "methodName" when argument.Value is string name:
                    methodName = name;
                    break;
                case "methodType" when argument.Value is not null:
                    methodType = Enum.GetName(argument.ArgumentType, argument.Value);
                    break;
                case "argumentTypes" when argument.Value is IReadOnlyCollection<CustomAttributeTypedArgument> values:
                    argumentTypes = values.Select(value => (Type)value.Value!).ToArray();
                    break;
            }
        }
    }

    static MethodBase? ResolveHarmonyTarget(
        Type declaringType,
        string? methodName,
        string? methodType,
        Type[]? argumentTypes)
    {
        const BindingFlags declared = BindingFlags.Instance | BindingFlags.Static |
                                      BindingFlags.Public | BindingFlags.NonPublic |
                                      BindingFlags.DeclaredOnly;
        methodType ??= "Normal";

        if (methodType == "Getter")
        {
            return methodName is null
                ? null
                : declaringType.GetProperty(methodName, declared)?.GetGetMethod(nonPublic: true);
        }
        if (methodType == "Setter")
        {
            return methodName is null
                ? null
                : declaringType.GetProperty(methodName, declared)?.GetSetMethod(nonPublic: true);
        }
        if (methodType == "Constructor")
        {
            return argumentTypes is null
                ? declaringType.GetConstructors(declared).SingleOrDefault()
                : declaringType.GetConstructor(declared, binder: null, argumentTypes, modifiers: null);
        }
        if (methodType == "StaticConstructor")
        {
            return declaringType.TypeInitializer;
        }
        if (methodType is not ("Normal" or "Async") || string.IsNullOrEmpty(methodName)) return null;

        var methods = declaringType.GetMethods(declared).Where(method => method.Name == methodName);
        if (argumentTypes is not null)
        {
            methods = methods.Where(method => method.GetParameters()
                .Select(parameter => parameter.ParameterType)
                .SequenceEqual(argumentTypes));
        }
        var method = methods.SingleOrDefault();
        return methodType == "Async"
            ? method?.GetCustomAttribute<AsyncStateMachineAttribute>()?.StateMachineType
                .GetMethod(nameof(IAsyncStateMachine.MoveNext), declared)
            : method;
    }

    static int ValidateHarmonyTargets(Assembly artifact, string runtime)
    {
        const BindingFlags declared = BindingFlags.Instance | BindingFlags.Static |
                                      BindingFlags.Public | BindingFlags.NonPublic |
                                      BindingFlags.DeclaredOnly;
        var resolved = 0;

        foreach (var type in artifact.GetTypes())
        {
            var classAttributes = HarmonyPatchAttributes(type).ToArray();
            if (classAttributes.Length == 0) continue;

            foreach (var patchMethod in type.GetMethods(declared).Where(IsHarmonyPatchMethod))
            {
                Type? declaringType = null;
                string? methodName = null;
                string? methodType = null;
                Type[]? argumentTypes = null;
                foreach (var attribute in classAttributes.Concat(HarmonyPatchAttributes(patchMethod)))
                {
                    MergeHarmonyPatchAttribute(
                        attribute, ref declaringType, ref methodName, ref methodType, ref argumentTypes);
                }

                MethodBase? target;
                if (declaringType is not null)
                {
                    target = ResolveHarmonyTarget(declaringType, methodName, methodType, argumentTypes);
                }
                else
                {
                    var prepare = type.GetMethod("Prepare", declared, binder: null, Type.EmptyTypes, modifiers: null);
                    if (prepare?.ReturnType == typeof(bool) && !(bool)prepare.Invoke(null, null)!)
                    {
                        continue;
                    }

                    var targetMethod = type.GetMethod(
                        "TargetMethod", declared, binder: null, Type.EmptyTypes, modifiers: null);
                    target = targetMethod?.Invoke(null, null) as MethodBase;
                }

                if (target is null)
                {
                    var signature = argumentTypes is null
                        ? string.Empty
                        : $"({string.Join(", ", argumentTypes.Select(type => type.Name))})";
                    throw new MissingMethodException(
                        $"Harmony target for {type.FullName}.{patchMethod.Name} is unavailable on " +
                        $"{runtime}: {declaringType?.FullName ?? "<dynamic>"}.{methodName}{signature} " +
                        $"[{methodType ?? "Normal"}].");
                }

                resolved++;
            }
        }

        return resolved;
    }

    var game = AssemblyLoadContext.Default.LoadFromAssemblyPath(Path.Combine(gameAssemblyDir, "sts2.dll"));
    var core = AssemblyLoadContext.Default.LoadFromAssemblyPath(corePath);
    RequireType(core, "FGOCore.FGOCoreCode.Compatibility.PreparedOrobasUpgradeCompatibility");
    RequireType(core, "FGOCore.FGOCoreCode.Compatibility.FgoRelicReplacementStateCompatibility");
    RequireType(core, "FGOCore.FGOCoreCode.Compatibility.SeaGlassCompatibility");
    var customTypeTextCard = RequireType(baseLib, "BaseLib.Abstracts.ICustomTypeTextCard");
    var customCardPoolModel = RequireType(baseLib, "BaseLib.Abstracts.CustomCardPoolModel");
    var transcendenceCard = RequireType(baseLib, "BaseLib.Abstracts.ITranscendenceCard");
    var colorfulPhilosophersPool = RequireRitsuType(
        "STS2RitsuLib.Scaffolding.Characters.IModColorfulPhilosophersCardPool");
    var commandTyped = RequireType(core, "FGOCore.FGOCoreCode.CardTypes.ICommandTyped");
    Assert(customTypeTextCard.IsAssignableFrom(commandTyped),
        "ICommandTyped must expose BaseLib's custom card-type plaque API.");

    var ritsuIntegration = RequireType(core, "FGOCore.FGOCoreCode.Ritsu.FgoRitsuIntegration");
    Assert(ritsuIntegration.GetMethods(BindingFlags.Public | BindingFlags.Static).Any(method =>
            method.Name == "RegisterCharacterMod" && method.IsGenericMethodDefinition &&
            method.GetGenericArguments().Length == 1 &&
            method.GetParameters().Select(parameter => parameter.ParameterType).SequenceEqual([typeof(string), typeof(string)])),
        "FgoRitsuIntegration must expose the character-owned Yummy Cookie registration overload.");
    Assert(ritsuIntegration.GetMethods(BindingFlags.Public | BindingFlags.Static).Any(method =>
            method.Name == "RegisterCharacterMod" && method.IsGenericMethodDefinition &&
            method.GetGenericArguments().Length == 3 &&
            method.GetParameters().Select(parameter => parameter.ParameterType).SequenceEqual([typeof(string), typeof(string)])),
        "FgoRitsuIntegration must expose the RitsuLib Orobas registration overload.");
    Assert(ritsuIntegration.GetMethods(BindingFlags.Public | BindingFlags.Static).Any(method =>
            method.Name == "RegisterCharacterMod" && method.IsGenericMethodDefinition &&
            method.GetGenericArguments().Length == 5 &&
            method.GetParameters().Select(parameter => parameter.ParameterType).SequenceEqual([typeof(string), typeof(string)])),
        "FgoRitsuIntegration must expose the combined Orobas/Archaic Tooth registration overload.");
    var ritsuContentRegistry = RequireRitsuType("STS2RitsuLib.Content.ModContentRegistry");
    var getQualifiedCardTagId = RequirePublicStaticMethod(
        ritsuContentRegistry, "GetQualifiedCardTagId", typeof(string), typeof(string));
    var getQualifiedModelCapabilityId = RequirePublicStaticMethod(
        ritsuContentRegistry, "GetQualifiedModelCapabilityId", typeof(string), typeof(string));
    var expectedRitsuIds = new Dictionary<string, string>
    {
        ["BusterTagId"] = (string)getQualifiedCardTagId.Invoke(null, ["FGOCore", "COMMAND_BUSTER"])!,
        ["ArtsTagId"] = (string)getQualifiedCardTagId.Invoke(null, ["FGOCore", "COMMAND_ARTS"])!,
        ["QuickTagId"] = (string)getQualifiedCardTagId.Invoke(null, ["FGOCore", "COMMAND_QUICK"])!,
        ["CommandTagCapabilityId"] = (string)getQualifiedModelCapabilityId.Invoke(
            null, ["FGOCore", "COMMAND_TAG"])!
    };
    foreach (var (fieldName, generatedId) in expectedRitsuIds)
    {
        var publishedId = (string)(ritsuIntegration.GetField(
            fieldName, BindingFlags.Public | BindingFlags.Static)?.GetRawConstantValue()
            ?? throw new MissingFieldException(ritsuIntegration.FullName, fieldName));
        Assert(string.Equals(publishedId, generatedId, StringComparison.Ordinal),
            $"{fieldName} must match RitsuLib's official ID generator: expected {generatedId}, got {publishedId}.");
    }

    var secondaryResources = RequireType(core, "FGOCore.FGOCoreCode.Ritsu.FgoSecondaryResources");
    var secondaryResourceRegistry = RequireRitsuType(
        "STS2RitsuLib.Combat.SecondaryResources.ModSecondaryResourceRegistry");
    var getSecondaryResourceId = RequirePublicStaticMethod(
        secondaryResourceRegistry, "GetResourceId", typeof(string), typeof(string));
    var expectedSecondaryResourceIds = new Dictionary<string, string>
    {
        ["NpChargeResourceId"] = (string)getSecondaryResourceId.Invoke(null, ["FGOCore", "NP_CHARGE"])!,
        ["CritStarsResourceId"] = (string)getSecondaryResourceId.Invoke(null, ["FGOCore", "CRIT_STARS"])!
    };
    foreach (var (fieldName, generatedId) in expectedSecondaryResourceIds)
    {
        var publishedId = (string)(secondaryResources.GetField(
            fieldName, BindingFlags.Public | BindingFlags.Static)?.GetRawConstantValue()
            ?? throw new MissingFieldException(secondaryResources.FullName, fieldName));
        Assert(string.Equals(publishedId, generatedId, StringComparison.Ordinal),
            $"{fieldName} must match RitsuLib's official secondary-resource ID generator: " +
            $"expected {generatedId}, got {publishedId}.");
    }

    var ritsuCapability = RequireType(core, "FGOCore.FGOCoreCode.Ritsu.FgoCommandTagCapability");
    Assert(ritsuCapability.GetInterfaces().Any(type =>
            type.FullName == "STS2RitsuLib.Models.Capabilities.ICardPropertyContributor"),
        "FgoCommandTagCapability must contribute RitsuLib card properties.");

    var touchOfOrobas = RequireType(game, "MegaCrit.Sts2.Core.Models.Relics.TouchOfOrobas");
    Assert(touchOfOrobas.GetField("_upgradedRelic", BindingFlags.Instance | BindingFlags.NonPublic) is not null,
        "TouchOfOrobas._upgradedRelic reflection target is missing.");
    var compatibilityType = core.GetType(
        "FGOCore.FGOCoreCode.Compatibility.CreatureCmdCompatibility", throwOnError: true)!;
    RuntimeHelpers.RunClassConstructor(compatibilityType.TypeHandle);

    var supportsCardPlay = (bool)compatibilityType
        .GetProperty("SupportsCardPlayDamageContext", BindingFlags.Static | BindingFlags.Public)!
        .GetValue(null)!;
    Assert(supportsCardPlay,
        $"Runtime branch detection mismatch: expected {runtimeBranch}, CardPlay support={supportsCardPlay}.");

    var cardCmdCompatibility = RequireType(core, "FGOCore.FGOCoreCode.Compatibility.CardCmdCompatibility");
    RuntimeHelpers.RunClassConstructor(cardCmdCompatibility.TypeHandle);
    var supportsExhaustResult = (bool)cardCmdCompatibility
        .GetProperty("SupportsExhaustResult", BindingFlags.Static | BindingFlags.Public)!
        .GetValue(null)!;
    Assert(RequirePublicStaticMethod(cardCmdCompatibility, "Exhaust",
        RequireType(game, "MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext"),
        RequireType(game, "MegaCrit.Sts2.Core.Models.CardModel"),
        typeof(bool), typeof(bool)) is not null,
        "CardCmdCompatibility.Exhaust must expose the runtime's Exhaust parameter list.");

    var creature = RequireType(game, "MegaCrit.Sts2.Core.Entities.Creatures.Creature");
    var cardModel = RequireType(game, "MegaCrit.Sts2.Core.Models.CardModel");
    var relicModel = RequireType(game, "MegaCrit.Sts2.Core.Models.RelicModel");
    var cardPlay = RequireType(game, "MegaCrit.Sts2.Core.Entities.Cards.CardPlay");
    var valueProp = RequireType(game, "MegaCrit.Sts2.Core.ValueProps.ValueProp");
    var choiceContext = RequireType(game, "MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext");
    var abstractModel = RequireType(game, "MegaCrit.Sts2.Core.Models.AbstractModel");
    var power = RequireType(core, "FGOCore.FGOCoreCode.FGOCorePower");
    var hooks = RequireType(core, "FGOCore.FGOCoreCode.Compatibility.IFgoDamageHooks");

    // Invoke the selected production prefix. Only Type/Rarity are needed; avoiding card
    // constructors keeps these selection checks independent of Godot and ModelDb setup.
    var merchantHardening = RequireType(core, "FGOCore.FGOCoreCode.MerchantCardTypeHardening");
    const BindingFlags hiddenStatic = BindingFlags.Static | BindingFlags.NonPublic;
    var hpBridge = RequireType(core, "FGOCore.FGOCoreCode.Compatibility.HpLossCompatibility");
    var previewTiming = game.GetType("MegaCrit.Sts2.Core.Entities.Creatures.DamagePreviewTiming");
    var bridgeActive = (bool)hpBridge.GetMethod("Prepare", hiddenStatic)!.Invoke(null, null)!;
    Assert(bridgeActive == (previewTiming != null), "HP loss dispatch must match the runtime preview contract.");
    if (previewTiming != null)
        Assert(previewTiming.GetEnumUnderlyingType() == typeof(int) && (int)Enum.Parse(previewTiming, "None") == 0,
            "Only DamagePreviewTiming.None denotes a real hit.");
    var hpPhases = new[] { "BeforeOsty", "BeforeOstyLate", "AfterOstyLate" };
    var hpModifiers = new Dictionary<string, Type>();
    foreach (var phase in hpPhases)
    {
        var method = "ModifyHpLost" + phase;
        var expected = new List<Type> { creature, typeof(decimal), valueProp, creature, cardModel };
        if (previewTiming != null) expected.Add(previewTiming);
        var hook = abstractModel.GetMethod(method, expected.ToArray());
        Assert(hook?.ReturnType == typeof(decimal) && hook.IsVirtual, $"Unexpected {method} signature.");
        hpModifiers.Add(method, RequireType(core, "FGOCore.FGOCoreCode.Compatibility.I" + phase));
    }
    var qpBlitzPatch = RequireType(core, "FGOCore.FGOCoreCode.Memes.InsufficientQpBlitzEligibility");
    var hasBlitz = Enum.IsDefined(RequireType(game, "MegaCrit.Sts2.Core.Runs.GameMode"), "Blitz");
    Assert((bool)qpBlitzPatch.GetMethod("Prepare", hiddenStatic)!.Invoke(null, null)! == hasBlitz,
        "The QP eligibility patch must be enabled exactly on runtimes with Blitz.");
    if (hasBlitz)
    {
        var blitzGetter = cardModel.GetProperty("IsAllowedInBlitz")?.GetMethod;
        Assert(blitzGetter?.ReturnType == typeof(bool) && blitzGetter ==
            (MethodBase?)qpBlitzPatch.GetMethod("TargetMethod", hiddenStatic)!.Invoke(null, null),
            "QP must use the runtime's native Blitz eligibility getter.");
    }
    var merchantPatches = merchantHardening.GetNestedTypes(BindingFlags.NonPublic)
        .Where(type => type.GetMethod("Prepare", hiddenStatic) is not null).ToArray();
    var activeMerchantPatches = merchantPatches.Where(type =>
        (bool)type.GetMethod("Prepare", hiddenStatic)!.Invoke(null, null)!).ToArray();
    Assert(activeMerchantPatches.Length == 1, "Exactly one merchant signature patch must be active.");
    var merchantPrefix = activeMerchantPatches[0].GetMethod("Prefix", hiddenStatic)!;
    var merchantTarget = (MethodBase)activeMerchantPatches[0].GetMethod("TargetMethod", hiddenStatic)!
        .Invoke(null, null)!;
    var merchantHasBlacklist = merchantTarget.GetParameters().Any(parameter => parameter.Name == "blacklist");
    Assert(merchantPrefix.GetParameters().Length == (merchantHasBlacklist ? 3 : 2),
        "Merchant prefix must match the selected runtime's blacklist contract.");
    var cardType = RequireType(game, "MegaCrit.Sts2.Core.Entities.Cards.CardType");
    var cardRarity = RequireType(game, "MegaCrit.Sts2.Core.Entities.Cards.CardRarity");
    var cardTypeField = cardModel.GetField("<Type>k__BackingField", BindingFlags.Instance | BindingFlags.NonPublic)!;
    var cardRarityField = cardModel.GetField("<Rarity>k__BackingField", BindingFlags.Instance | BindingFlags.NonPublic)!;
    object MerchantCard(string type, string rarity = "Common")
    {
        var card = RuntimeHelpers.GetUninitializedObject(RequireType(game, "MegaCrit.Sts2.Core.Models.Cards.StrikeIronclad"));
        cardTypeField.SetValue(card, Enum.Parse(cardType, type));
        cardRarityField.SetValue(card, Enum.Parse(cardRarity, rarity));
        return card;
    }
    Array MerchantCards(object[] cards)
    {
        var array = Array.CreateInstance(cardModel, cards.Length);
        for (var index = 0; index < cards.Length; index++) array.SetValue(cards[index], index);
        return array;
    }
    var merchantChecks = 0;
    void CheckMerchant(object[] options, object[] blacklist, string requested, string expected)
    {
        object?[] prefixArgs = merchantHasBlacklist
            ? [MerchantCards(options), MerchantCards(blacklist), Enum.Parse(cardType, requested)]
            : [MerchantCards(options), Enum.Parse(cardType, requested)];
        merchantPrefix.Invoke(null, prefixArgs);
        Assert(prefixArgs[^1]!.ToString() == expected,
            $"Merchant type fallback: requested {requested}, expected {expected}, got {prefixArgs[^1]}.");
        merchantChecks++;
    }
    var attackOne = MerchantCard("Attack");
    var attackTwo = MerchantCard("Attack");
    var skillCard = MerchantCard("Skill");
    var basicPower = MerchantCard("Power", "Basic");
    CheckMerchant([attackOne, attackTwo, skillCard], [], "Power", "Attack");
    CheckMerchant([attackOne, attackTwo, skillCard], [], "Skill", "Skill");
    CheckMerchant([basicPower, skillCard], [], "Power", "Skill");
    CheckMerchant([], [], "Power", "Power");
    if (merchantHasBlacklist)
    {
        CheckMerchant([attackOne, attackTwo, skillCard], [attackOne, attackTwo], "Attack", "Skill");
        CheckMerchant([attackOne, skillCard], [attackOne, skillCard], "Power", "Power");
    }

    var vfxCompatibility = RequireType(core, "FGOCore.FGOCoreCode.Compatibility.VfxCmdCompatibility");
    RuntimeHelpers.RunClassConstructor(vfxCompatibility.TypeHandle);
    Assert(RequirePublicStaticMethod(vfxCompatibility, "PlayOnCreatureCenter", creature, typeof(string))
            .ReturnType == typeof(void),
        "VfxCmdCompatibility must bind the current runtime without exposing its optional-argument ABI.");
    Assert(RequirePublicStaticMethod(compatibilityType, "LoseMaxHp", choiceContext, creature, typeof(decimal), cardModel)
            .ReturnType == typeof(Task),
        "CreatureCmdCompatibility.LoseMaxHp must preserve source attribution across runtimes.");

    var runRules = RequireType(core, "FGOCore.FGOCoreCode.Compatibility.RunRulesCompatibility");
    var serializableRun = RequireType(game, "MegaCrit.Sts2.Core.Saves.SerializableRun");
    var gameMode = RequireType(game, "MegaCrit.Sts2.Core.Runs.GameMode");
    var isCustomGame = RequirePublicStaticMethod(runRules, "IsCustomGame", serializableRun);
    var customProperty = serializableRun.GetProperty("IsCustomGame");
    var modeProperty = serializableRun.GetProperty("GameMode")!;
    var runRulesChecks = 0;
    foreach (var mode in Enum.GetValues(gameMode))
    {
        foreach (var custom in customProperty is null ? new[] { false } : new[] { false, true })
        {
            var run = Activator.CreateInstance(serializableRun)!;
            modeProperty.SetValue(run, mode);
            customProperty?.SetValue(run, custom);
            var expectedCustom = customProperty is null ? mode.ToString() == "Custom" : custom;
            Assert((bool)isCustomGame.Invoke(null, [run])! == expectedCustom,
                $"Custom-run detection mismatch for {mode}, IsCustomGame={custom}.");
            runRulesChecks++;
        }
    }

    var eventEligibility = RequireType(core, "FGOCore.FGOCoreCode.Compatibility.EventRelicEligibility");
    var eligibilityPostfix = eventEligibility.GetMethod("Postfix", BindingFlags.Static | BindingFlags.NonPublic)
        ?? throw new MissingMethodException(eventEligibility.FullName, "Postfix");
    var limitBreaker = RequireType(core, "FGOCore.FGOCoreCode.ILimitBreaker");
    var vanillaRelic = RuntimeHelpers.GetUninitializedObject(RequireType(game, "MegaCrit.Sts2.Core.Models.Relics.Anchor"));
    foreach (var allowed in new[] { false, true })
    {
        object?[] eligibilityArgs = [vanillaRelic, allowed];
        eligibilityPostfix.Invoke(null, eligibilityArgs);
        Assert((bool)eligibilityArgs[1]! == allowed, "EventRelicEligibility must preserve vanilla eligibility.");
    }

    Assert(hooks.GetMethods().Length == 3, "IFgoDamageHooks must expose exactly three damage modifiers.");
    Assert(hooks.GetMethods().All(method => method.GetParameters().Last().ParameterType == cardPlay),
        "Every IFgoDamageHooks method must preserve CardPlay context.");

    var npCharge = RequireType(core, "FGOCore.FGOCoreCode.Np.NpCharge");
    var critStars = RequireType(core, "FGOCore.FGOCoreCode.Stars.CritStars");
    var curses = RequireType(core, "FGOCore.FGOCoreCode.Curses.Curses");
    var lahmu = RequireType(core, "FGOCore.FGOCoreCode.Lahmu.Lahmu");
    var legacyGain = new[] { creature, typeof(int), cardModel };
    var contextualGain = new[] { choiceContext, creature, typeof(int), cardModel };

    Assert(RequirePublicStaticMethod(npCharge, "Gain", legacyGain).ReturnType == typeof(Task),
        "NpCharge legacy Gain signature changed.");
    Assert(RequirePublicStaticMethod(npCharge, "Gain", contextualGain).ReturnType == typeof(Task),
        "NpCharge contextual Gain signature is missing.");
    Assert(RequirePublicStaticMethod(npCharge, "Spend", legacyGain).ReturnType == typeof(Task<bool>),
        "NpCharge legacy Spend signature changed.");
    Assert(RequirePublicStaticMethod(npCharge, "Spend", contextualGain).ReturnType == typeof(Task<bool>),
        "NpCharge contextual Spend signature is missing.");
    Assert(RequirePublicStaticMethod(critStars, "Gain", legacyGain).ReturnType == typeof(Task),
        "CritStars legacy Gain signature changed.");
    Assert(RequirePublicStaticMethod(critStars, "Gain", contextualGain).ReturnType == typeof(Task),
        "CritStars contextual Gain signature is missing.");

    var legacyApply = new[] { creature, typeof(int), creature, cardModel };
    var contextualApply = new[] { choiceContext, creature, typeof(int), creature, cardModel };
    var legacyConsume = new[] { creature, typeof(int) };
    var contextualConsume = new[] { choiceContext, creature, typeof(int) };
    Assert(RequirePublicStaticMethod(curses, "Apply", legacyApply).ReturnType == typeof(Task<int>),
        "Curses legacy Apply signature changed.");
    Assert(RequirePublicStaticMethod(curses, "Apply", contextualApply).ReturnType == typeof(Task<int>),
        "Curses contextual Apply signature is missing.");
    Assert(RequirePublicStaticMethod(curses, "Consume", legacyConsume).ReturnType == typeof(Task<int>),
        "Curses legacy Consume signature changed.");
    Assert(RequirePublicStaticMethod(curses, "Consume", contextualConsume).ReturnType == typeof(Task<int>),
        "Curses contextual Consume signature is missing.");
    Assert(RequirePublicStaticMethod(lahmu, "Spawn", legacyGain).ReturnType == typeof(Task<int>),
        "Lahmu legacy Spawn signature changed.");
    Assert(RequirePublicStaticMethod(lahmu, "Spawn", contextualGain).ReturnType == typeof(Task<int>),
        "Lahmu contextual Spawn signature is missing.");
    Assert(RequirePublicStaticMethod(lahmu, "Feed", legacyGain).ReturnType == typeof(Task),
        "Lahmu legacy Feed signature changed.");
    Assert(RequirePublicStaticMethod(lahmu, "Feed", contextualGain).ReturnType == typeof(Task),
        "Lahmu contextual Feed signature is missing.");
    Assert(RequirePublicStaticMethod(lahmu, "Devour", legacyConsume).ReturnType == typeof(Task<int>),
        "Lahmu legacy Devour signature changed.");
    Assert(RequirePublicStaticMethod(lahmu, "Devour", contextualConsume).ReturnType == typeof(Task<int>),
        "Lahmu contextual Devour signature is missing.");

    var legacyFilledType = typeof(Func<,>).MakeGenericType(creature, typeof(Task));
    var contextualFilledType = typeof(Func<,,>).MakeGenericType(choiceContext, creature, typeof(Task));
    Assert(npCharge.GetEvent("GaugeFilled")?.EventHandlerType == legacyFilledType,
        "NpCharge legacy GaugeFilled event changed.");
    Assert(npCharge.GetEvent("GaugeFilledWithContext")?.EventHandlerType == contextualFilledType,
        "NpCharge contextual GaugeFilled event is missing.");

    var additiveParameters = new[] { creature, typeof(decimal), valueProp, creature, cardModel, cardPlay };
    var multiplicativeParameters = additiveParameters;
    var capParameters = new[] { creature, valueProp, creature, cardModel, cardPlay };

    foreach (var (name, parameters) in new[]
             {
                 ("ModifyDamageAdditive", additiveParameters),
                 ("ModifyDamageMultiplicative", multiplicativeParameters),
                 ("ModifyDamageCap", capParameters)
             })
    {
        var method = RequireDeclaredMethod(power, name, parameters);
        Assert(method.GetBaseDefinition().DeclaringType == abstractModel,
            $"{name} is not a native override for the {runtimeBranch} runtime.");
    }

    var auditedArtifacts = artifactPaths.Prepend(corePath).ToArray();
    var starterUpgradeTypes = new Dictionary<string, (string Starter, string Upgrade)>(StringComparer.OrdinalIgnoreCase)
    {
        ["MashShielder"] = (
            "MashShielder.MashShielderCode.Relics.RoundTableFragment",
            "MashShielder.MashShielderCode.Relics.LordCamelotRestored"),
        ["MorganBerserker"] = (
            "MorganBerserker.MorganBerserkerCode.Relics.QueensScepter",
            "MorganBerserker.MorganBerserkerCode.Relics.WorldsEndCoronation"),
        ["ArtoriaCaster"] = (
            "ArtoriaCaster.ArtoriaCasterCode.Relics.SelectionStaff",
            "ArtoriaCaster.ArtoriaCasterCode.Relics.ForgedSacredSword"),
        ["MordredSaber"] = (
            "MordredSaber.MordredSaberCode.Relics.ClarentTheStolenSword",
            "MordredSaber.MordredSaberCode.Relics.ClarentOverloadedWithHatred"),
        ["GilgameshArcher"] = (
            "GilgameshArcher.GilgameshArcherCode.Relics.BabIlu",
            "GilgameshArcher.GilgameshArcherCode.Relics.EaSwordOfRupture"),
        ["OkitaSaber"] = (
            "OkitaSaber.OkitaSaberCode.Relics.HaoriAsagi",
            "OkitaSaber.OkitaSaberCode.Relics.FlowerOfImperialCapital"),
        ["OberonPretender"] = (
            "OberonPretender.OberonPretenderCode.Relics.DreamContract",
            "OberonPretender.OberonPretenderCode.Relics.BookOfDreamsEnd"),
        ["SiegfriedSaber"] = (
            "SiegfriedSaber.SiegfriedSaberCode.Relics.LindenLeaf",
            "SiegfriedSaber.SiegfriedSaberCode.Relics.FafnirHeartblood"),
        ["TiamatBeast"] = (
            "TiamatBeast.TiamatCode.Relics.SeaOfLifeWomb",
            "TiamatBeast.TiamatCode.Relics.SeaOfLifeGenesis"),
        ["KagetoraLancer"] = (
            "KagetoraLancer.KagetoraLancerCode.Relics.JeweledPagodaOfBishamonten",
            "KagetoraLancer.KagetoraLancerCode.Relics.GreatPagodaOfBishamonten"),
        ["ShutenDouji"] = (
            "ShutenDouji.ShutenDoujiCode.Relics.ScarletGourd",
            "ShutenDouji.ShutenDoujiCode.Relics.InexhaustibleGourd"),
        ["AstolfoRider"] = (
            "AstolfoRider.AstolfoRiderCode.Relics.ReasonEvaporatedRelic",
            "AstolfoRider.AstolfoRiderCode.Relics.CompletelyEvaporatedReason"),
        ["UOlgaMarieBeast"] = (
            "UOlgaMarieBeast.UOlgaMarieBeastCode.Relics.ManaReactorCore",
            "UOlgaMarieBeast.UOlgaMarieBeastCode.Relics.OriginalOutput")
    };
    var transcendenceTypes = new Dictionary<string, (string Starter, string Transcendence)>(StringComparer.OrdinalIgnoreCase)
    {
        ["MashShielder"] = (
            "MashShielder.MashShielderCode.Cards.Basic.ShieldBash",
            "MashShielder.MashShielderCode.Cards.Rare.PaladinAssault"),
        ["MorganBerserker"] = (
            "MorganBerserker.MorganBerserkerCode.Cards.Basic.LanceOfTheWorldsEnd",
            "MorganBerserker.MorganBerserkerCode.Cards.Rare.FromTheWorldsEnd"),
        ["ArtoriaCaster"] = (
            "ArtoriaCaster.ArtoriaCasterCode.Cards.Basic.SummerOutburst",
            "ArtoriaCaster.ArtoriaCasterCode.Cards.Rare.SummerComet"),
        ["MordredSaber"] = (
            "MordredSaber.MordredSaberCode.Cards.Basic.Rebellion",
            "MordredSaber.MordredSaberCode.Cards.Rare.CoupDEtat"),
        ["GilgameshArcher"] = (
            "GilgameshArcher.GilgameshArcherCode.Cards.Basic.GateOfBabylon",
            "GilgameshArcher.GilgameshArcherCode.Cards.Rare.KingsArsenal"),
        ["OkitaSaber"] = (
            "OkitaSaber.OkitaSaberCode.Cards.Basic.Shukuchi",
            "OkitaSaber.OkitaSaberCode.Cards.Rare.InfiniteInstant"),
        ["OberonPretender"] = (
            "OberonPretender.OberonPretenderCode.Cards.Basic.Nightfall",
            "OberonPretender.OberonPretenderCode.Cards.Rare.EndOfTheTale"),
        ["SiegfriedSaber"] = (
            "SiegfriedSaber.SiegfriedSaberCode.Cards.Basic.BloodBaptism",
            "SiegfriedSaber.SiegfriedSaberCode.Cards.Rare.DragonbloodAscendant"),
        ["TiamatBeast"] = (
            "TiamatBeast.TiamatCode.Cards.Basic.SpawnLahmu",
            "TiamatBeast.TiamatCode.Cards.Rare.ElevenBelLahmu"),
        ["KagetoraLancer"] = (
            "KagetoraLancer.KagetoraLancerCode.Cards.Basic.IncarnationOfBishamonten",
            "KagetoraLancer.KagetoraLancerCode.Cards.Rare.ManifestationOfBishamonten"),
        ["ShutenDouji"] = (
            "ShutenDouji.ShutenDoujiCode.Cards.Basic.FruityWineAroma",
            "ShutenDouji.ShutenDoujiCode.Cards.Rare.FruityAromaEx"),
        ["AstolfoRider"] = (
            "AstolfoRider.AstolfoRiderCode.Cards.Basic.PaladinsHunch",
            "AstolfoRider.AstolfoRiderCode.Cards.Rare.PerfectImprovisation"),
        ["UOlgaMarieBeast"] = (
            "UOlgaMarieBeast.UOlgaMarieBeastCode.Cards.Basic.GrandOrder",
            "UOlgaMarieBeast.UOlgaMarieBeastCode.Cards.Rare.DelegatedAuthority")
    };
    var resolvedRuntimeTypes = 0;
    var resolvedRuntimeMembers = 0;
    var resolvedHarmonyTargets = 0;
    var npDependentCard = RequireType(core, "FGOCore.FGOCoreCode.Np.INpDependentCard");
    foreach (var name in new[] { "Kaleidoscope", "PrismaCosmos", "FormalCraft", "ImaginaryElement", "GoldenApple", "BlackKeys" })
    {
        var card = RequireType(core, $"FGOCore.FGOCoreCode.Memes.{name}");
        Assert(npDependentCard.IsAssignableFrom(card) == (name is not ("GoldenApple" or "BlackKeys")),
            $"Incorrect NP requirement on shared card {name}.");
    }
    var forwardedRitsuTypes = 0;
    var checkedEventRelics = 0;
    var directRitsuAssemblies = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    foreach (var artifactPath in auditedArtifacts)
    {
        if (!File.Exists(artifactPath))
        {
            throw new FileNotFoundException("Compatibility artifact not found.", artifactPath);
        }

        var artifact = string.Equals(artifactPath, corePath, StringComparison.OrdinalIgnoreCase)
            ? core
            : AssemblyLoadContext.Default.LoadFromAssemblyPath(artifactPath);
        foreach (var type in artifact.GetTypes().Where(t => !t.IsAbstract && abstractModel.IsAssignableFrom(t)))
        foreach (var method in type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
        {
            if (!hpModifiers.TryGetValue(method.Name, out var contract) || method.GetParameters().Length != 5) continue;
            Assert(contract.IsAssignableFrom(type), $"{type.FullName}.{method.Name} would be ignored on BETA.");
            if (!bridgeActive)
                Assert(method.GetBaseDefinition().DeclaringType == abstractModel,
                    $"{type.FullName}.{method.Name} would be ignored on MAIN.");
        }
        if (artifact.GetName().Name == "MashShielder")
        {
            var cover = RequireType(artifact, "MashShielder.MashShielderCode.Powers.CoverDamage");
            RuntimeHelpers.RunClassConstructor(cover.TypeHandle);
            var nativeDamage = cover.GetField("NativeDamage", BindingFlags.NonPublic | BindingFlags.Static)
                ?? throw new MissingFieldException(cover.FullName, "NativeDamage");
            var damageHookType = RequireType(game, "MegaCrit.Sts2.Core.Hooks.ModifyDamageHookType");
            var usesNativeCap = RequireType(game, "MegaCrit.Sts2.Core.Commands.CreatureCmd").GetMethod("Damage",
                [choiceContext, typeof(IEnumerable<>).MakeGenericType(creature), typeof(decimal),
                 valueProp, creature, cardModel, cardPlay, damageHookType]) != null;
            Assert((nativeDamage.GetValue(null) is Delegate) == usesNativeCap,
                "Mash's Cover must bind the native capped damage overload when available.");
        }
        foreach (var marker in artifact.GetTypes().Where(t => t.IsInterface && t.Name.EndsWith("NpCard", StringComparison.Ordinal)))
            Assert(npDependentCard.IsAssignableFrom(marker), $"{marker.FullName} must declare its NP requirement.");
        Assert(artifact.GetReferencedAssemblies().Any(reference => IsRitsuAssembly(reference.Name)),
            $"{Path.GetFileName(artifactPath)} must directly require RitsuLib.");
        directRitsuAssemblies.UnionWith(artifact.GetReferencedAssemblies()
            .Where(reference => IsRitsuAssembly(reference.Name)).Select(reference => reference.Name!));
        foreach (var grail in artifact.GetTypes().Where(type => !type.IsAbstract && limitBreaker.IsAssignableFrom(type)))
        {
            var instance = RuntimeHelpers.GetUninitializedObject(grail);
            Assert(grail.GetProperty("Rarity")!.GetValue(instance)!.ToString() == "Event",
                $"{grail.FullName} must be an event relic.");
            object?[] eligibilityArgs = [instance, true];
            eligibilityPostfix.Invoke(null, eligibilityArgs);
            Assert(!(bool)eligibilityArgs[1]!, $"{grail.FullName} must be excluded from random relic rolls.");
            checkedEventRelics++;
        }

        if (starterUpgradeTypes.TryGetValue(artifact.GetName().Name ?? string.Empty, out var upgradeTypes))
        {
            var characterPools = artifact.GetTypes()
                .Where(type => !type.IsAbstract && customCardPoolModel.IsAssignableFrom(type))
                .ToArray();
            Assert(characterPools.Length == 1,
                $"{artifact.GetName().Name} must expose exactly one custom character card pool; " +
                $"found {characterPools.Length}.");
            Assert(colorfulPhilosophersPool.IsAssignableFrom(characterPools[0]),
                $"{characterPools[0].FullName} must opt into RitsuLib's Colorful Philosophers integration.");

            var starter = RequireType(artifact, upgradeTypes.Starter);
            var upgrade = RequireType(artifact, upgradeTypes.Upgrade);
            var mapping = starter.GetMethod(
                "GetUpgradeReplacement",
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly)
                ?? throw new MissingMethodException(starter.FullName, "GetUpgradeReplacement()");
            Assert(mapping.ReturnType.FullName == "MegaCrit.Sts2.Core.Models.RelicModel",
                $"{starter.FullName} has an invalid Orobas replacement signature.");
            Assert(relicModel.IsAssignableFrom(upgrade),
                $"{upgrade.FullName} is not a valid relic model type.");

            if (string.Equals(artifact.GetName().Name, "SiegfriedSaber", StringComparison.OrdinalIgnoreCase))
            {
                var startingScales = starter.GetProperty(
                    "StartingScales",
                    BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly)
                    ?? throw new MissingMemberException(starter.FullName, "StartingScales");
                Assert(startingScales.PropertyType == typeof(int) && startingScales.CanRead && startingScales.CanWrite,
                    $"{starter.FullName}.StartingScales must be a mutable Int32 saved property.");
                Assert(startingScales.CustomAttributes.Any(attribute =>
                        attribute.AttributeType.Name == "SavedPropertyAttribute"),
                    $"{starter.FullName}.StartingScales must carry SavedPropertyAttribute.");
                Assert(starter.IsAssignableFrom(upgrade),
                    $"{upgrade.FullName} must inherit {starter.FullName} so Orobas can preserve starting Scales.");
            }
        }

        if (transcendenceTypes.TryGetValue(artifact.GetName().Name ?? string.Empty, out var cardTypes))
        {
            var starter = RequireType(artifact, cardTypes.Starter);
            var transcendence = RequireType(artifact, cardTypes.Transcendence);
            Assert(transcendenceCard.IsAssignableFrom(starter),
                $"{starter.FullName} must implement BaseLib ITranscendenceCard.");
            var mapping = starter.GetMethod(
                "GetTranscendenceTransformedCard",
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly)
                ?? throw new MissingMethodException(starter.FullName, "GetTranscendenceTransformedCard()");
            Assert(mapping.ReturnType == cardModel,
                $"{starter.FullName} has an invalid Archaic Tooth mapping signature.");
            Assert(cardModel.IsAssignableFrom(transcendence),
                $"{transcendence.FullName} is not a valid card model type.");
        }

        if (string.Equals(artifact.GetName().Name, "UOlgaMarieBeast", StringComparison.OrdinalIgnoreCase))
        {
            // Resolve the exact Hook.ModifyDamage overload in MAIN, MAIN→BETA and BETA→BETA.
            // A source allowlist alone would miss a delegate/signature mismatch until a choice opens.
            var preview = RequireType(artifact,
                "UOlgaMarieBeast.UOlgaMarieBeastCode.Cards.Special.OlgaChoicePreview");
            RuntimeHelpers.RunClassConstructor(preview.TypeHandle);
            Assert(preview.GetField("DamageInvoker", BindingFlags.Static | BindingFlags.NonPublic)
                    ?.GetValue(null) is Delegate,
                "OlgaChoicePreview must bind its damage preview delegate on this runtime.");
            Assert(RequirePublicStaticMethod(preview, "Damage", cardModel, cardPlay, creature, typeof(decimal))
                    .ReturnType == typeof(decimal),
                "OlgaChoicePreview.Damage must preserve the original card/play/target context.");
            Assert(RequirePublicStaticMethod(preview, "Block", cardModel, cardPlay, typeof(decimal))
                    .ReturnType == typeof(decimal),
                "OlgaChoicePreview.Block must preserve the original card/play context.");

            var upgrader = RequireType(artifact,
                "UOlgaMarieBeast.UOlgaMarieBeastCode.Compatibility.CardUpgraderCompatibility");
            Assert(!artifact.GetReferencedAssemblies().Any(a => a.Name == "cardupgrader"),
                "Card Upgrader must remain an optional runtime integration.");
            Assert(RequireType(game, "MegaCrit.Sts2.Core.Modding.ModManager")
                    .GetEvent("OnModDetected", BindingFlags.Static | BindingFlags.Public) != null,
                "Card Upgrader integration requires the completed-mod-load event.");
            var upgrade = cardModel.GetMethod("UpgradeInternal", BindingFlags.Instance | BindingFlags.Public);
            var upgradeParams = upgrade?.GetParameters();
            Assert(upgradeParams is [] || (upgradeParams is [{ ParameterType: var flag, IsOptional: true }] && flag == typeof(bool)),
                "Card Upgrader upgrade ordering target is missing.");
            var foreignPath = Environment.GetEnvironmentVariable("FGO_CARD_UPGRADER_DLL");
            if (!string.IsNullOrWhiteSpace(foreignPath))
            {
                var foreign = AssemblyLoadContext.Default.LoadFromAssemblyPath(Path.GetFullPath(foreignPath));
                var api = upgrader.GetNestedType("Api", BindingFlags.NonPublic)
                    ?? throw new MissingMemberException(upgrader.FullName, "Api");
                // Production binder validates every method, property, field and supported version.
                // It neither runs the foreign initializer nor installs patches/telemetry.
                _ = Activator.CreateInstance(api, BindingFlags.Instance | BindingFlags.NonPublic,
                    binder: null, args: [foreign], culture: null);
                Console.WriteLine($"Card Upgrader optional ABI OK: {foreign.Location}");
            }
            else
                Console.WriteLine("Card Upgrader optional ABI skipped: FGO_CARD_UPGRADER_DLL is not set.");
        }

        var resolvedReferences = ValidateRuntimeReferences(
            artifactPath, artifact.ManifestModule, runtimeBranch);
        resolvedRuntimeTypes += resolvedReferences.Types;
        resolvedRuntimeMembers += resolvedReferences.Members;
        forwardedRitsuTypes += resolvedReferences.ForwardedRitsuTypes;
        resolvedHarmonyTargets += ValidateHarmonyTargets(artifact, runtimeBranch);
    }

    Console.WriteLine(
        $"Compatibility OK: build={buildBranch}, runtime={runtimeBranch}, CardPlay={supportsCardPlay}, " +
        $"ExhaustResult={supportsExhaustResult}, " +
        $"artifacts={auditedArtifacts.Length}, runtime types={resolvedRuntimeTypes}, " +
        $"runtime members={resolvedRuntimeMembers}, Harmony targets={resolvedHarmonyTargets}, " +
        $"BaseLib={baseLib.GetName().Version}, RitsuLib={ritsuLib.GetName().Version}, " +
        $"direct RitsuLib references={auditedArtifacts.Length} [{string.Join(", ", directRitsuAssemblies.Order())}], " +
        $"forwarded RitsuLib types={forwardedRitsuTypes}, custom-run cases={runRulesChecks}, " +
        $"event-only relics={checkedEventRelics}, merchant-prefix cases={merchantChecks}");
    return 0;
}
catch (Exception exception)
{
    Console.Error.WriteLine(exception);
    return 1;
}
