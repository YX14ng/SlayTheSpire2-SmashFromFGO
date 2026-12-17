using FGOCore.FGOCoreCode.Ritsu;
using STS2RitsuLib;
using Godot;
using HarmonyLib;
using FGOCore.FGOCoreCode.Forms;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Modding;
using MegaCrit.Sts2.Core.Models;
using ShutenDouji.ShutenDoujiCode.Cards.Special;
using ShutenDouji.ShutenDoujiCode.Character;
using ShutenDouji.ShutenDoujiCode.Powers;

namespace ShutenDouji.ShutenDoujiCode;

[ModInitializer(nameof(Initialize))]
public partial class MainFile : Node
{
    public const string ModId = "ShutenDouji";
    public const string ResPath = $"res://{ModId}";

    public static MegaCrit.Sts2.Core.Logging.Logger Logger { get; } =
        RitsuLibFramework.CreateLogger(ModId);

    private static readonly PileType[] NpPiles = [PileType.Hand, PileType.Draw, PileType.Discard];

    public static void Initialize()
    {
        FgoRitsuIntegration.RegisterCharacterMod<
            Shuten,
            Relics.ScarletGourd,
            Relics.InexhaustibleGourd,
            Cards.Basic.FruityWineAroma,
            Cards.Rare.FruityAromaEx>(ModId, "scarlet_gourd");
        FormVisuals.RegisterFramesWithSpriteTransform(
            ($"{ResPath}/character/shuten_frames.tres", 15.8f, -261.3f, 1f));
        new Harmony(ModId).CreateClassProcessor(typeof(PoisonDamagePatch)).Patch();
        NpCharge.GaugeFilledWithContext += EnsureNpsInCombat;
        NpCharge.GaugeDroppedWithContext += DisarmManifest;
        FgoAttributes.RegisterOverride(ModelDb.GetId<Shuten>(), FgoAttribute.Earth);
    }

    public static async Task EnsureNpsInCombat(PlayerChoiceContext context, Creature creature)
    {
        if (creature.Player is not { Character: Shuten } player || creature.CombatState == null) return;
        if (!NpCharge.IsOvercharged(creature)) return;

        if (!creature.HasPower<DualNpManifestedPower>())
        {
            await PowerCmd.Apply<DualNpManifestedPower>(
                context, creature, 1m, creature, null, silent: true);
        }

        if (!HasLiveNp<SenjiBankoShinpenKidoku>(player))
            await ManifestCards.ManifestToHand<SenjiBankoShinpenKidoku>(creature);
        if (!HasLiveNp<GohoShojoKuzuryuOsatsu>(player))
            await ManifestCards.ManifestToHand<GohoShojoKuzuryuOsatsu>(creature);
    }

    public static Task EnsureNpsInCombat(Creature creature) =>
        EnsureNpsInCombat(new BlockingPlayerChoiceContext(), creature);

    public static async Task ExhaustSiblingNp(
        PlayerChoiceContext context, Creature creature, CardModel played)
    {
        var player = creature.Player;
        if (player == null) return;

        foreach (var pile in NpPiles)
        {
            foreach (var sibling in pile.GetPile(player).Cards
                         .Where(card => card != played && card is IShutenNpCard).ToList())
            {
                await CardCmdCompatibility.Exhaust(context, sibling, skipVisuals: true);
            }
        }
    }

    private static bool HasLiveNp<T>(Player player) where T : CardModel
    {
        foreach (var pile in NpPiles)
        {
            if (pile.GetPile(player).Cards.Any(card => card is T)) return true;
        }
        return false;
    }

    private static async Task DisarmManifest(PlayerChoiceContext _, Creature creature)
    {
        if (creature.Player?.Character is not Shuten) return;
        if (creature.GetPower<DualNpManifestedPower>() is { } marker)
            await PowerCmd.Remove(marker);
    }
}
