using FGOCore.FGOCoreCode.Forms;
using FGOCore.FGOCoreCode.Ritsu;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Modding;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Cards.Special;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Character;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Powers;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Visuals;

namespace UOlgaMarieBeast.UOlgaMarieBeastCode;

[ModInitializer(nameof(Initialize))]
public partial class MainFile : Node
{
    public const string ModId = "UOlgaMarieBeast";
    public const string ResPath = $"res://{ModId}";
    public static MegaCrit.Sts2.Core.Logging.Logger Logger { get; } =
        RitsuLibFramework.CreateLogger(ModId);

    private static readonly PileType[] NpPiles = [PileType.Hand, PileType.Draw, PileType.Discard];

    public static void Initialize()
    {
        FgoRitsuIntegration.RegisterCharacterMod<
            Olga,
            Relics.ManaReactorCore,
            Relics.OriginalOutput,
            Cards.Basic.GrandOrder,
            Cards.Rare.DelegatedAuthority>(ModId, "mana_reactor_core");
        new Harmony(ModId).PatchAll();
        Compatibility.CardUpgraderCompatibility.Initialize();
        Meta.OlgaProgress.Register();

        // Rigs oficiales 4000100/4000120. La escena sólo referencia el fotograma de arranque;
        // FormVisuals carga la forma visible y resuelve su variante Balanced/High bajo demanda.
        // Los mismos pivotes medidos se usan en los idles de tienda y fogata.
        FormVisuals.RegisterFramesWithSpriteTransform(
            ($"{ResPath}/character/olga_frames.tres", OlgaVisuals.OlgaSpriteX,
                OlgaVisuals.OlgaSpriteY, OlgaVisuals.OlgaSpriteScale),
            ($"{ResPath}/character/guardian_frames.tres", OlgaVisuals.GuardianSpriteX,
                OlgaVisuals.GuardianSpriteY, OlgaVisuals.GuardianSpriteScale));

        // La pareja manifestada (acta §2): al cruzar 100 llegan JUNTAS la carta-NP y la conversión;
        // jugar una (el medidor cae) agota a la hermana (parche impl. 3). Marcador por pico, patrón Mash.
        NpCharge.GaugeFilledWithContext += ManifestPair;
        NpCharge.GaugeDroppedWithContext += DisarmAndExhaustSister;

        // Atributo canónico: Estrella (trait attributeStar de Atlas 4000100).
        FgoAttributes.RegisterOverride(ModelDb.GetId<Olga>(), FgoAttribute.Star);
    }

    public static async Task ManifestPair(PlayerChoiceContext context, Creature creature)
    {
        if (creature.Player is not { Character: Olga } player || creature.CombatState is not { } state) return;
        if (!NpCharge.IsOvercharged(creature)) return;
        if (creature.HasPower<OlgaNpManifestedPower>()) return;
        // P4: nada de manifestar la pareja sobre el cadáver del último enemigo. El marcador tampoco
        // se arma, así que el próximo combate la entrega por el cruce normal (OlgaNpManifestedPower
        // es IResourcePower y muere con el CombatState).
        if (state.HittableEnemies.Count == 0) return;

        await PowerCmd.Apply<OlgaNpManifestedPower>(context, creature, 1m, creature, null, silent: true);
        if (!HasLive<PlanetOlgaMarieUnleashed>(player))
            await ManifestCards.ManifestToHand<PlanetOlgaMarieUnleashed>(creature);
        if (!HasLive<ConversionCard>(player))
        {
            // Creada a mano (no ManifestToHand<T>) para hornearle el presupuesto antes de que entre.
            ConversionCard conversion = creature.HasPower<GuardianFormPower>()
                ? state.CreateCard<UltimateUEx>(player)
                : state.CreateCard<FlawlessnessEx>(player);
            conversion.BakeBudget(creature);
            await ManifestCards.ManifestToHand(creature, conversion);
        }
    }

    public static Task ManifestPair(Creature creature) =>
        ManifestPair(new BlockingPlayerChoiceContext(), creature);

    // GaugeDropped también dispara cuando el medidor baja de 100 SIN jugar ninguna de las dos (p. ej.
    // «Informe de Daños» gasta 50 NP): acá sólo se desarma el marcador (patrón Mash); la hermana se
    // agota desde el OnPlay de la carta jugada (ExhaustSister).
    private static async Task DisarmAndExhaustSister(PlayerChoiceContext context, Creature creature)
    {
        if (creature.Player?.Character is not Olga) return;
        if (creature.GetPower<OlgaNpManifestedPower>() is { } marker) await PowerCmd.Remove(marker);
    }

    /// <summary>
    /// Al jugar una de las dos cartas del pico, la otra se agota. **P4: CON visuales**
    /// (<c>skipVisuals: false</c>, el default del motor) — que la hermana se vea irse a la pila de
    /// agotadas y no desaparezca en silencio. Es seguro porque las dos llamadas viven en el ÚLTIMO
    /// <c>await</c> del <c>OnPlay</c> de la carta jugada (<c>ConversionCard</c> y
    /// <c>PlanetOlgaMarieUnleashed</c>): todos los efectos ya resolvieron. <c>skipVisuals</c> sólo
    /// salta el tween a la pila y el humito (<c>CardPileCmd.RemoveFromCombat</c>), no cambia estado.
    /// </summary>
    public static async Task ExhaustSister(PlayerChoiceContext context, Creature creature, CardModel played)
    {
        if (creature.Player is not { } player) return;
        foreach (var pile in NpPiles)
        {
            foreach (var card in pile.GetPile(player).Cards
                         .Where(card => card != played && card is PlanetOlgaMarieUnleashed or ConversionCard).ToList())
            {
                await CardCmdCompatibility.Exhaust(context, card);
            }
        }
    }

    private static bool HasLive<T>(Player player) where T : CardModel
    {
        foreach (var pile in NpPiles)
            if (pile.GetPile(player).Cards.Any(card => card is T)) return true;
        return false;
    }
}
