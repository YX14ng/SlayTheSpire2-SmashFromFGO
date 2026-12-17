using System.Collections.Generic;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using FGOCore.FGOCoreCode.Stars;

namespace GilgameshArcher.GilgameshArcherCode.Powers;

/// <summary>La primera vez que el dueño pierde Vida cada turno, obtiene las estrellas configuradas por la carta.</summary>
public sealed class GoldenArrogancePower : GilgameshPower
{
    public int Stars => Owner.GetPower<GoldenArroganceStarsPower>()?.Amount ??
        Math.Max(20, FgoCombatState.GetCombat(Owner, 7, 6));

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override bool ShouldScaleInMultiplayer => false;

    public Task Configure(PlayerChoiceContext context, int stars, CardModel source)
    {
        return stars > Stars
            ? FgoPowerMagnitude.Set<GoldenArroganceStarsPower>(context, Owner, stars, source)
            : Task.CompletedTask;
    }

    public override async Task AfterDamageReceived(PlayerChoiceContext choiceContext, Creature target, DamageResult result, ValueProp props, Creature? dealer, CardModel? cardSource)
    {
        if (target != Owner || result.UnblockedDamage <= 0 || FgoCombatState.GetTurn(Owner, 0) != 0) return;
        await FgoCombatState.SetTurn(choiceContext, Owner, 0, 1, cardSource);
        Flash();
        await CritStars.Gain(choiceContext, Owner, Stars, null);
    }
}

public sealed class GoldenArroganceStarsPower : FgoPowerMagnitude;
