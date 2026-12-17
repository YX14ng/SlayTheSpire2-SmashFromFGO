using System.Collections.Generic;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using OkitaSaber.OkitaSaberCode.Cards;

namespace OkitaSaber.OkitaSaberCode.Powers;

/// <summary>La primera Ráfaga del turno reembolsa un Aliento y las estrellas configuradas por la carta.</summary>
public sealed class SteadyStepPower : OkitaPower, IFirstRafagaRefund
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override bool ShouldScaleInMultiplayer => false;

    public int RefundStarsValue => Owner.GetPower<SteadyStepStarsPower>()?.Amount ??
        FgoCombatState.GetCombat(Owner, 5, 3);

    public int RefundAmount => 1;

    public int RefundStars => RefundStarsValue;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<AlientoPower>()];

    public Task Configure(PlayerChoiceContext context, int refundStars, CardModel source)
    {
        return refundStars > RefundStarsValue
            ? FgoPowerMagnitude.Set<SteadyStepStarsPower>(context, Owner, refundStars, source)
            : Task.CompletedTask;
    }

    public async Task<bool> TryConsumeRefund(PlayerChoiceContext context, CardModel? source)
    {
        if (FgoCombatState.GetTurn(Owner, 2) != 0) return false;
        await FgoCombatState.SetTurn(context, Owner, 2, 1, source);
        Flash();
        return true;
    }
}

public sealed class SteadyStepStarsPower : FgoPowerMagnitude;
