using FGOCore.FGOCoreCode.Forms;
using FGOCore.FGOCoreCode.Ritsu;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Modding;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Character;

namespace UOlgaMarieBeast.UOlgaMarieBeastCode;

[ModInitializer(nameof(Initialize))]
public partial class MainFile : Node
{
    public const string ModId = "UOlgaMarieBeast";
    public const string ResPath = $"res://{ModId}";
    public static MegaCrit.Sts2.Core.Logging.Logger Logger { get; } =
        RitsuLibFramework.CreateLogger(ModId);

    public static void Initialize()
    {
        FgoRitsuIntegration.RegisterCharacterMod<
            Olga,
            Relics.ManaReactorCore,
            Relics.OriginalOutput,
            Cards.Basic.GrandOrder,
            Cards.Rare.DelegatedAuthority>(ModId, "mana_reactor_core");
        new Harmony(ModId).PatchAll();

        // Pose estática de la ascensión 1 (Diosa Foránea) y de la 3 (Protectora); los pivotes se
        // calibran con el arte real en la fase de assets (WORKFLOW-FGO §3.4).
        FormVisuals.RegisterFramesWithSpriteTransform(
            ($"{ResPath}/character/olga_frames.tres", 0f, 0f, 1f),
            ($"{ResPath}/character/guardian_frames.tres", 0f, 0f, 1f));

        // Atributo canónico: Estrella (trait attributeStar de Atlas 4000100).
        FgoAttributes.RegisterOverride(ModelDb.GetId<Olga>(), FgoAttribute.Star);
    }
}
