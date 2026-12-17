using System.Collections.Generic;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using OkitaSaber.OkitaSaberCode.Cards.Special;

namespace OkitaSaber.OkitaSaberCode.Relics;

/// <summary>
/// Otorga Carga NP una vez por combate si Okita empieza su turno con Tos en la mano, el mazo de robo o el descarte.
/// </summary>
public sealed class DrMatsumotoMedicine : OkitaRelic
{
    public override RelicRarity Rarity => RelicRarity.Uncommon;

    private const int NpGain = 20;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<NpChargePower>()];

    public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (!participants.Contains(Owner.Creature) ||
            FgoCombatState.GetCombat(Owner.Creature, 8) != 0) return;
        if (!CardPile.GetCards(Owner, PileType.Hand, PileType.Draw, PileType.Discard).Any(card => card is Tos)) return;
        var context = new BlockingPlayerChoiceContext();
        await FgoCombatState.SetCombat(context, Owner.Creature, 8, 1);
        Flash();
        await NpCharge.Gain(context, Owner.Creature, NpGain, null);
    }
}
