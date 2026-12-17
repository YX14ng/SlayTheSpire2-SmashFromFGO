using System.Collections.Generic;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace SiegfriedSaber.SiegfriedSaberCode.Powers;

public sealed class WeightOfExpectationsPower : SiegfriedPower
{
    public const int MaxTriggersPerTurn = 2;
    public const int ScalesPerTrigger = 1;

    public int NpPerTrigger => Owner.GetPower<WeightOfExpectationsNpPower>()?.Amount ??
        Math.Max(20, FgoCombatState.GetCombat(Owner, 0, 6));

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public Task Configure(PlayerChoiceContext context, int npPerTrigger, CardModel source) =>
        npPerTrigger > NpPerTrigger
            ? FgoPowerMagnitude.Set<WeightOfExpectationsNpPower>(context, Owner, npPerTrigger, source)
            : Task.CompletedTask;

    public override async Task BeforeSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (participants.Contains(Owner) && !CombatManager.Instance.History.CardPlaysFinished.Any(entry =>
                entry.CardPlay.Player == Owner.Player && entry.CardPlay.Card.Type == CardType.Attack &&
                entry.HappenedThisTurn(Owner.CombatState)))
        {
            for (var i = 0; i < System.Math.Min(Amount, MaxTriggersPerTurn); i++)
            {
                await NpCharge.Gain(choiceContext, Owner, NpPerTrigger, null);
                await PowerCmd.Apply<DragonScalesPower>(choiceContext, Owner, ScalesPerTrigger, Owner, null);
            }
            Flash();
        }
    }
}

public sealed class WeightOfExpectationsNpPower : FgoPowerMagnitude;
