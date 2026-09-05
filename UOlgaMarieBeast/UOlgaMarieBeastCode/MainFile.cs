using FGOCore.FGOCoreCode.Forms;
using FGOCore.FGOCoreCode.Ritsu;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Modding;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Cards.Special;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Character;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Powers;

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
        Meta.OlgaProgress.Register();

        // Poses estáticas (charaFigure asc. 1 = Diosa Foránea, asc. 3 = Protectora), importadas con
        // size_limit 1024 (viven en character/, no en character/frames): escala = 362 / (768 · 1024/ancho),
        // pivote Y = −181 (WORKFLOW-FGO §3.4). Recalibrar si se cambia el lienzo.
        FormVisuals.RegisterFramesWithSpriteTransform(
            ($"{ResPath}/character/olga_frames.tres", 0f, -181.0f, 0.753f),
            ($"{ResPath}/character/guardian_frames.tres", 0f, -181.0f, 0.835f));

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
        if (!state.HittableEnemies.Any(enemy => !enemy.IsDead)) return;

        await PowerCmd.Apply<OlgaNpManifestedPower>(context, creature, 1m, creature, null, silent: true);
        if (!HasLive<PlanetOlgaMarieUnleashed>(creature))
            await ManifestCards.ManifestToHand<PlanetOlgaMarieUnleashed>(creature);
        if (!HasLive<ConversionCard>(creature))
        {
            // Creada a mano (no ManifestToHand<T>) para hornearle el presupuesto antes de que entre.
            var conversion = creature.HasPower<GuardianFormPower>()
                ? state.CreateCard(ModelDb.Card<UltimateUEx>(), player)
                : state.CreateCard(ModelDb.Card<FlawlessnessEx>(), player);
            if (conversion is ConversionCard budget) budget.BakeBudget(creature);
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
        foreach (var pile in new[] { PileType.Hand, PileType.Draw, PileType.Discard })
        {
            foreach (var card in pile.GetPile(player).Cards
                         .Where(card => card != played && card is PlanetOlgaMarieUnleashed or ConversionCard).ToList())
            {
                if (card == played) continue;
                await CardCmdCompatibility.Exhaust(context, card);
            }
        }
    }

    private static bool HasLive<T>(Creature creature) where T : CardModel
    {
        if (creature.Player is not { } player) return false;
        foreach (var pile in new[] { PileType.Hand, PileType.Draw, PileType.Discard })
            if (pile.GetPile(player).Cards.Any(card => card is T)) return true;
        return false;
    }
}
