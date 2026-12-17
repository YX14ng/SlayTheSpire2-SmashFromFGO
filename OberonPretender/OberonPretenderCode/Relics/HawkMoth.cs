using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace OberonPretender.OberonPretenderCode.Relics;

/// <summary>
/// La primera carta Quick del dueño en cada turno roba una carta.
/// </summary>
public sealed class HawkMoth : OberonRelic
{
    public override RelicRarity Rarity => RelicRarity.Uncommon;

    public override async Task AfterCardPlayed(PlayerChoiceContext context, CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner != Owner || cardPlay.Card is not ICommandTyped { CommandType: CommandType.Quick } ||
            NpCharge.WasPlayCancelled(cardPlay) || FgoCombatState.GetTurn(Owner.Creature, 1) != 0) return;
        await FgoCombatState.SetTurn(context, Owner.Creature, 1, 1, cardPlay.Card);
        Flash();
        await CardPileCmd.Draw(context, 1, Owner);
    }
}
