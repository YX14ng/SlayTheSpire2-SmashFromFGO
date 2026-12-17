using System.Reflection;
using System.Runtime.Loader;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Modding;
using MegaCrit.Sts2.Core.Models;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Cards;
using static UOlgaMarieBeast.UOlgaMarieBeastCode.Compatibility.CardUpgraderProfiles;

namespace UOlgaMarieBeast.UOlgaMarieBeastCode.Compatibility;

/// <summary>
/// Optional bridge for Card Upgrader. No reference, copied DLL, new save property or RNG.
/// Its ledger, preview, serialization and multiplayer choice codec remain the authority.
/// </summary>
internal static class CardUpgraderCompatibility
{
    private const string PatchId = "UOlgaMarieBeast.CardUpgrader";
    private const BindingFlags Any = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance;
    private static Api? _api;
    private static bool _initialized;

    internal static void Initialize()
    {
        if (_initialized) return;
        _initialized = true;
        BaseLib.Utils.CustomLocTableManager.Register("card_upgrader");
        // ModManager fires after the foreign initializer, on the same loading thread. Covers both
        // mod orders without patching inside an AssemblyLoad callback or polling every frame.
        ModManager.OnModDetected += OnModDetected;
        foreach (var mod in ModManager.GetLoadedMods()) OnModDetected(mod);
    }

    private static void OnModDetected(Mod mod)
    {
        if (_api != null) return;
        if (mod.manifest?.id != "cardupgrader" || mod.state != ModLoadState.Loaded) return;
        ModManager.OnModDetected -= OnModDetected;
        if (mod.errors is { Count: > 0 }) return;
        var harmony = new Harmony(PatchId);
        try
        {
            // MAIN exposes Mod.assembly; BETA replaced it with Mod.assemblies. Resolve the loaded
            // assembly in the game's context instead of linking either incompatible field.
            var assembly = AssemblyLoadContext.GetLoadContext(typeof(CardModel).Assembly)!.Assemblies
                .Single(a => a.GetName().Name == "cardupgrader");
            var api = new Api(assembly); // Verify the entire supported contract before patching.
            _api = api;
            Patch(api.BaseAttributes, nameof(BaseAttributes));
            Patch(api.VarName, nameof(VarName));
            Patch(api.Family, nameof(Family));
            Patch(api.AttributeName, nameof(AttributeName));
            Patch(api.HitsFor, nameof(HitsFor));
            Patch(api.BuildRequest, nameof(ValidateRequest));
            Patch(api.MaxUnits, nameof(MaxUnits));
            Patch(api.Refresh, nameof(NormalizeUnits));
            Patch(api.ChangeUnits, nameof(ChangeUnits));
            Patch(api.ApplyWhole, nameof(BeforeApplyWhole));
            harmony.Patch(AccessTools.Method(typeof(CardModel), nameof(CardModel.UpgradeInternal)),
                prefix: new HarmonyMethod(typeof(CardUpgraderCompatibility), nameof(BeforeUpgrade)) { before = ["FGOCore"] },
                postfix: new HarmonyMethod(typeof(CardUpgraderCompatibility), nameof(AfterUpgrade)) { after = ["FGOCore"] });
            MainFile.Logger.Info($"Card Upgrader {api.Version}: perfiles de U-Olga activos.");

            void Patch(MethodInfo original, string prefix) =>
                harmony.Patch(original, prefix: new HarmonyMethod(typeof(CardUpgraderCompatibility), prefix));
        }
        catch (Exception exception)
        {
            harmony.UnpatchAll(PatchId);
            _api = null;
            MainFile.Logger.Warn($"Compatibilidad Card Upgrader desactivada: {exception.GetBaseException().Message}");
        }
    }

    private static bool BaseAttributes(CardModel card, ref IEnumerable<string> __result)
    {
        if (card is not OlgaCard) return true;
        __result = All.TryGetValue(card.GetType(), out var profile) ? Offered(card, profile) : [];
        return false; // Manifested NP, Decrees and choice cards have no roulette profile.
    }

    private static IEnumerable<string> Offered(CardModel card, Profile profile)
    {
        foreach (var stat in profile.Stats)
            if (Limit(card, stat) >= stat.Step) yield return stat.Key(profile.CardType);
        if (!card.EnergyCost.CostsX && card.EnergyCost.GetWithModifiers(CostModifiers.None) > 0)
            yield return "cost";
    }

    private static bool VarName(string attribute, ref string __result)
    {
        if (attribute == null || !Aliases.TryGetValue(attribute, out var a)) return true;
        __result = a.Stat.Variable;
        return false;
    }

    private static bool Family(string attribute, ref string __result)
    {
        if (!Aliases.TryGetValue(attribute, out var a)) return true;
        __result = a.Stat.Family;
        return false;
    }

    private static bool AttributeName(string attribute, ref string __result)
    {
        if (!Aliases.TryGetValue(attribute, out var a)) return true;
        __result = new LocString("card_upgrader", $"UOLGA_UPGRADER.{a.Stat.Label}").GetRawText();
        return false;
    }

    private static bool HitsFor(CardModel card, ref int __result)
    {
        if (card == null || !All.TryGetValue(card.GetType(), out var p)) return true;
        __result = p.Hits; // Per target, independent of a combat scene or enemy count.
        return false;
    }

    private static int Limit(CardModel card, Stat stat) => Math.Min(stat.Available(card),
        _api!.ConfiguredMax(stat.Key(card.GetType())));

    private static void ValidateRequest(CardModel card, string attribute, int units)
    {
        if (IsRetired(card, attribute))
            throw new ArgumentException("El atributo conserva mejoras antiguas, pero ya no admite apuestas.", nameof(attribute));
        var stat = Find(card, attribute);
        if (stat != null && (units <= 0 || units % stat.Step != 0 || units > Limit(card, stat)))
            throw new ArgumentOutOfRangeException(nameof(units), "La apuesta excede el tramo o límite del atributo.");
    }

    private static int SpinLimit(CardModel card, Stat stat)
    {
        int limit = Limit(card, stat), result = 0;
        for (int units = stat.Step; units <= limit; units += stat.Step)
        {
            result = units;
            if (_api!.AtMinimumChance(card, stat.Key(card.GetType()), units)) break;
        }
        return result;
    }

    private static bool MaxUnits(object __instance, ref int __result)
    {
        if (!_api!.Selection(__instance, out var card, out var stat)) return true;
        __result = SpinLimit(card, stat);
        return false;
    }

    private static void NormalizeUnits(object __instance, ref int ____units)
    {
        if (!_api!.Selection(__instance, out var card, out var stat)) return;
        var max = SpinLimit(card, stat);
        if (max >= stat.Step)
            ____units = Math.Clamp(____units / stat.Step * stat.Step, stat.Step, max);
    }

    private static void ChangeUnits(object __instance, ref int delta)
    {
        if (_api!.Selection(__instance, out _, out var stat)) delta *= stat.Step;
    }

    private static void BeforeApplyWhole(CardModel card, object state)
    {
        foreach (var migration in Migrations)
            if (migration.CardType == card.GetType())
                _api!.MigrateLedger(state, migration.Source, migration.Destination);
        ConstrainReductions(card, state);
    }

    private static void ConstrainReductions(CardModel card, object state)
    {
        if (!All.TryGetValue(card.GetType(), out var profile)) return;
        foreach (var stat in profile.Stats.Where(s => s.Decrease))
        {
            // A roulette discount cannot make a conversion free or a countdown zero. If ordinary
            // upgrades already reached the floor, trim the ledger, not the card's native rules.
            int room = Math.Max(0, card.DynamicVars[stat.Variable].IntValue - stat.Minimum);
            _api!.ConstrainLoss.Invoke(state, [stat.Key(profile.CardType), room]);
        }
    }

    private static void BeforeUpgrade(CardModel __instance, out object? __state)
    {
        __state = null;
        if (!All.TryGetValue(__instance.GetType(), out var profile)) return;
        var state = _api!.GetState.Invoke(null, [__instance]);
        if (state == null) return;
        // Only decreasing stats need isolation from native upgrade floors. Positive deltas are
        // additive and Card Upgrader already preserves those through clone/save/normal upgrades.
        foreach (var stat in profile.Stats.Where(s => s.Decrease))
        {
            var key = stat.Key(profile.CardType);
            int raw = (int)_api.RawDelta.Invoke(state, [key])!;
            if (raw != 0) _api.ApplyRaw.Invoke(null, [__instance, key, -raw]);
        }
        __state = state;
    }

    private static void AfterUpgrade(CardModel __instance, object? __state)
    {
        if (__state == null) return;
        ConstrainReductions(__instance, __state);
        foreach (var stat in All[__instance.GetType()].Stats.Where(s => s.Decrease))
        {
            var key = stat.Key(__instance.GetType());
            int raw = (int)_api!.RawDelta.Invoke(__state, [key])!;
            if (raw != 0) _api.ApplyRaw.Invoke(null, [__instance, key, raw]);
        }
    }

    /// <summary>Reflection is confined to the foreign ABI. A missing signature disables the bridge.</summary>
    private sealed class Api
    {
        internal readonly string Version;
        internal readonly MethodInfo BaseAttributes, VarName, Family, AttributeName, HitsFor, BuildRequest,
            MaxUnits, Refresh, ChangeUnits, ApplyWhole, ApplyRaw, GetState, RawDelta, ConstrainLoss;
        private readonly MethodInfo _balance, _for, _chance;
        private readonly PropertyInfo _configuredMax, _minChance;
        private readonly FieldInfo _card, _attributes, _index;
        private readonly MethodInfo _ledger, _removeAttribute, _tryGetLedger;
        private readonly PropertyInfo _ledgers, _gain, _loss;

        internal Api(Assembly assembly)
        {
            Type T(string name) => assembly.GetType(name, true)!;
            MethodInfo M(string type, string method, Type result, params Type[] args)
            {
                var found = T(type).GetMethod(method, Any, args);
                return found?.ReturnType == result ? found : throw new MissingMethodException(type, method);
            }
            FieldInfo F(string name, Type type)
            {
                var field = T("Ruleta.Game.MachineScreen").GetField(name, Any);
                return field?.FieldType == type ? field : throw new MissingFieldException("MachineScreen", name);
            }
            PropertyInfo P(string type, string name, Type value)
            {
                var property = T(type).GetProperty(name, Any);
                return property?.PropertyType == value ? property : throw new MissingMemberException(type, name);
            }
            var version = T("Ruleta.Game.ModEntry").GetField("Version", Any)?.GetRawConstantValue() as string;
            // Saved ledger limits and multiplayer attribute indices can change without ABI changes.
            if (version is not ("0.4.3" or "0.9.0" or "0.9.1" or "0.9.3"))
                throw new NotSupportedException($"Card Upgrader {version ?? "desconocido"}: formato de inversiones sin verificar");
            Version = version;
            var state = T("Ruleta.Core.CardMachineState");
            var ledger = T("Ruleta.Core.AttributeLedger");
            var request = T("Ruleta.Core.UpgradeRequest");
            var balance = T("Ruleta.Core.BalanceConfig");
            BaseAttributes = M("Ruleta.Game.CardAttributes", "BaseAttributes", typeof(IEnumerable<string>), typeof(CardModel));
            VarName = M("Ruleta.Core.AttributeKeys", "VarName", typeof(string), typeof(string));
            Family = M("Ruleta.Core.BalanceFamilies", "Of", typeof(string), typeof(string));
            AttributeName = M("Ruleta.Game.Lines", "AttributeName", typeof(string), typeof(string));
            HitsFor = M("Ruleta.Game.VarDirections", "HitsFor", typeof(int), typeof(CardModel));
            BuildRequest = M("Ruleta.Game.MachineFlow", "BuildRequest", request, typeof(CardModel), typeof(string), typeof(int));
            MaxUnits = M("Ruleta.Game.MachineScreen", "get_MaxUnits", typeof(int));
            Refresh = M("Ruleta.Game.MachineScreen", "Refresh", typeof(void));
            ChangeUnits = M("Ruleta.Game.MachineScreen", "ChangeUnits", typeof(void), typeof(int));
            ApplyWhole = M("Ruleta.Game.CardAttributes", "ApplyWhole", typeof(void), typeof(CardModel), state);
            ApplyRaw = M("Ruleta.Game.CardAttributes", "ApplyRaw", typeof(void), typeof(CardModel), typeof(string), typeof(int));
            GetState = M("Ruleta.Game.CardStateStore", "Get", state, typeof(CardModel));
            RawDelta = M("Ruleta.Core.CardMachineState", "RawDelta", typeof(int), typeof(string));
            ConstrainLoss = M("Ruleta.Core.CardMachineState", "ConstrainLossToBase", typeof(void), typeof(string), typeof(int));
            _ledger = M("Ruleta.Core.CardMachineState", "Ledger", ledger, typeof(string));
            _removeAttribute = M("Ruleta.Core.CardMachineState", "RemoveAttribute", typeof(bool), typeof(string));
            var dictionary = typeof(IReadOnlyDictionary<,>).MakeGenericType(typeof(string), ledger);
            _ledgers = P("Ruleta.Core.CardMachineState", "Ledgers", dictionary);
            _tryGetLedger = dictionary.GetMethod("TryGetValue", [typeof(string), ledger.MakeByRefType()])
                ?? throw new MissingMethodException(dictionary.FullName, "TryGetValue");
            _gain = P("Ruleta.Core.AttributeLedger", "Gain", typeof(int));
            _loss = P("Ruleta.Core.AttributeLedger", "Loss", typeof(int));
            if (!_gain.CanWrite || !_loss.CanWrite)
                throw new MissingMemberException(ledger.FullName, "Gain/Loss setters");
            _balance = M("Ruleta.Game.MachineFlow", "get_Balance", balance);
            _for = M("Ruleta.Core.BalanceConfig", "For", T("Ruleta.Core.AttributeBalance"), typeof(string));
            _chance = M("Ruleta.Core.Odds", "SuccessChance", typeof(double), request, balance);
            _configuredMax = P("Ruleta.Core.AttributeBalance", "MaxUnits", typeof(int));
            _minChance = P("Ruleta.Core.BalanceConfig", "MinChance", typeof(double));
            _card = F("_card", typeof(CardModel));
            _attributes = F("_attributes", typeof(List<string>));
            _index = F("_attributeIndex", typeof(int));
            F("_units", typeof(int));
        }

        internal void MigrateLedger(object state, string source, string destination)
        {
            var ledgers = _ledgers.GetValue(state)!;
            object?[] sourceArgs = [source, null];
            if (!(bool)_tryGetLedger.Invoke(ledgers, sourceArgs)!) return;
            object?[] destinationArgs = [destination, null];
            _tryGetLedger.Invoke(ledgers, destinationArgs);
            var old = sourceArgs[1]!;
            var current = destinationArgs[1];
            int gain = checked((int)_gain.GetValue(old)! + (current == null ? 0 : (int)_gain.GetValue(current)!));
            int loss = checked((int)_loss.GetValue(old)! + (current == null ? 0 : (int)_loss.GetValue(current)!));
            // Each foreign ledger is capped at one million units. Leave extreme combined states
            // under their original keys, resolved by the legacy alias, rather than corrupting or
            // truncating a valid saved payment. Normal migrations remove the source exactly once.
            if (gain > 1000000 || loss > 1000000) return;
            current ??= _ledger.Invoke(state, [destination])!;
            _gain.SetValue(current, gain);
            _loss.SetValue(current, loss);
            _removeAttribute.Invoke(state, [source]);
            // Attempts, exceptional property/growth and reward-floor metadata are untouched.
        }

        internal int ConfiguredMax(string key) => (int)_configuredMax.GetValue(
            _for.Invoke(_balance.Invoke(null, null), [key]))!;

        internal bool AtMinimumChance(CardModel card, string key, int units)
        {
            var balance = _balance.Invoke(null, null);
            double chance = (double)_chance.Invoke(null, [BuildRequest.Invoke(null, [card, key, units]), balance])!;
            static double Percent(double value) => Math.Round(value * 100, MidpointRounding.AwayFromZero);
            return Percent(chance) <= Percent((double)_minChance.GetValue(balance)!);
        }

        internal bool Selection(object screen, out CardModel card, out Stat stat)
        {
            card = (CardModel)_card.GetValue(screen)!;
            var attributes = (List<string>?)_attributes.GetValue(screen);
            int index = (int)_index.GetValue(screen)!;
            stat = card != null && attributes != null && index >= 0 && index < attributes.Count
                ? Find(card, attributes[index])! : null!;
            return stat != null;
        }
    }
}
