using System.Collections.Generic;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;

namespace OkitaSaber.OkitaSaberCode.Powers;

/// <summary>El tercer Ataque del turno concede estrellas y NP por cada copia del poder.</summary>
public sealed class ThousandThrustsPower : OkitaPower
{
    public int StarsGain => Owner.GetPower<ThousandThrustsStarsPower>()?.Amount ??
        Math.Max(10, FgoCombatState.GetCombat(Owner, 0, 5));
    public int NpGainValue = 10;
    public const int ThrustNumber = 3;

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override bool ShouldScaleInMultiplayer => false;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<CritStarsPower>(), HoverTipFactory.FromPower<NpChargePower>()];

    public Task Configure(PlayerChoiceContext context, int stars, int np, CardModel source)
    {
        NpGainValue = Math.Max(NpGainValue, np);
        return stars > StarsGain
            ? FgoPowerMagnitude.Set<ThousandThrustsStarsPower>(context, Owner, stars, source)
            : Task.CompletedTask;
    }

    public override Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        var attacks = CombatManager.Instance.History.CardPlaysFinished
            .Where(entry => entry.CardPlay.Player == Owner.Player &&
                entry.CardPlay.Card.Type == CardType.Attack && entry.HappenedThisTurn(CombatState))
            .Take(ThrustNumber).Count();
        return FgoCombatState.SetTurn(new BlockingPlayerChoiceContext(), Owner, 0, attacks, cardSource, width: 2);
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext context, CardPlay cardPlay)
    {
        if (cardPlay.Card.Type != CardType.Attack || cardPlay.Card.Owner?.Creature != Owner) return;
        var previous = FgoCombatState.GetTurn(Owner, 0, width: 2);
        if (previous >= ThrustNumber) return;
        var attacks = previous + 1;
        await FgoCombatState.SetTurn(context, Owner, 0, attacks, cardPlay.Card, width: 2);
        if (attacks != ThrustNumber) return;
        Flash();
        for (var i = 0; i < Amount; i++)
        {
            await CritStars.Gain(context, Owner, StarsGain, null);
            await NpCharge.Gain(context, Owner, NpGainValue, null);
        }
    }
}

public sealed class ThousandThrustsStarsPower : FgoPowerMagnitude;
