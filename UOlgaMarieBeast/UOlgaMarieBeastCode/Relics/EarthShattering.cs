using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Cards.Special;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Extensions;

namespace UOlgaMarieBeast.UOlgaMarieBeastCode.Relics;

/// <summary>
/// Conmoción de Cielo y Tierra B (驚天動地) — reliquia de JEFE drafteable (acta §5): una vez por
/// combate, llená el medidor pagando Vida imparable. Se activa con una carta manifestada a la mano al
/// empezar tu turno (precedente QueensScepter de Morgan): 0⚡, Retener, Agotar. La Vida pagada NO
/// alimenta nada (candado de lectores: bit «pago en curso» que consultan todos los lectores propios).
/// </summary>
public sealed class EarthShattering : OlgaRelic
{
    public override RelicRarity Rarity => RelicRarity.Ancient;
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<NpChargePower>()];

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext context, Player player)
    {
        if (player != Owner || Owner.Creature.IsDead) return;
        if (FgoCombatState.GetCombat(Owner.Creature, OlgaCombatBits.EarthShatteringUsed) == 1) return;
        foreach (var pile in new[] { PileType.Hand, PileType.Draw, PileType.Discard })
            if (pile.GetPile(Owner).Cards.Any(card => card is EarthShatteringCommand)) return;
        await ManifestCards.ManifestToHand<EarthShatteringCommand>(Owner.Creature);
    }
}
