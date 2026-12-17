using FGOCore.FGOCoreCode.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using GilgameshArcher.GilgameshArcherCode.Cards.Special;

namespace GilgameshArcher.GilgameshArcherCode.Powers;

/// <summary>
/// El ARSENAL del Rey (王之财宝·武具库) — la fuente que MANIFIESTA Armas del Tesoro a la mano, equivalente
/// local del (futuro) módulo Arsenal de FGOCore (DESIGN-GILGAMESH §10). Modelado EXACTO sobre
/// <see cref="TiamatBeast.TiamatCode.Powers.BeastDeck"/>: factoriza el bloque de manifestación para que
/// la firma (Puerta de Babilonia), la Apertura del Tesoro y cualquier otro generador usen el MISMO set
/// de 8 Armas y la misma vía de manifestación (<see cref="ManifestCards.ManifestToHand{T}"/>).
///
/// Las 8 Armas son <see cref="Cards.ITreasureArm"/> + 0⚡ + Exhaust + <c>CardRarity.Event</c> (no
/// drafteables; se esfuman al exhaustarse). Al jugarse, el hook central de <see cref="ArmsPlayedPower"/>
/// cuenta cada una para los riders de tribu.
/// </summary>
public static class TreasureDeck
{
    // Resolve canonical models after ModelDb initialization, in the original RNG order.
    private static readonly Func<CardModel>[] Arms =
    [
        ModelDb.Card<Merodach>, ModelDb.Card<Caladbolg>, ModelDb.Card<Harpe>, ModelDb.Card<Vajra>,
        ModelDb.Card<Durandal>, ModelDb.Card<Houtengeki>, ModelDb.Card<Dainsleif>, ModelDb.Card<TreasureCuirass>,
    ];

    private static IEnumerable<CardModel> EligibleArms(Player player) =>
        NpCardEligibility.ForRecipient(player, Arms.Select(static get => get()));

    /// <summary>Cantidad total de Armas distintas en el arsenal.</summary>
    public static int Count => Arms.Length;

    /// <summary>Manifiesta a la mano <paramref name="count"/> Armas elegidas AL AZAR (con repetición), con
    /// su preview animado. Patrón <c>BeastDeck.ManifestAll</c> + el RNG <c>Rng.CombatCardGeneration</c> del
    /// ecosistema (QueensScepter/ClaimCaliburn). No-op si la criatura no está en combate (lo gestiona
    /// ManifestCards).</summary>
    public static async Task ManifestRandom(Creature creature, int count)
    {
        if (creature.Player is not { } player || creature.CombatState is not { } state) return;
        var rng = state.RunState.Rng.CombatCardGeneration;
        var arms = EligibleArms(player).ToArray();
        for (var i = 0; i < count; i++)
        {
            var card = state.CreateCard(arms[rng.NextInt(arms.Length)], player);
            await ManifestCards.ManifestToHand(creature, card);
        }
    }

    /// <summary>Manifiesta a la mano las 8 Armas del arsenal de golpe (la cosecha del «Tesoro Abierto»
    /// total), en el orden del kit. Espejo de <c>BeastDeck.ManifestAll</c>.</summary>
    public static async Task ManifestAll(Creature creature)
    {
        if (creature.Player is not { } player || creature.CombatState is not { } state) return;
        foreach (var model in EligibleArms(player))
        {
            await ManifestCards.ManifestToHand(creature, state.CreateCard(model, player));
        }
    }
}
