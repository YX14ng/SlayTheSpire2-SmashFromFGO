using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace MorganBerserker.MorganBerserkerCode.Powers;

/// <summary>
/// Grants NP when the owner loses HP on their own turn, up to Amount times.
/// Fae Blood Pact already pays for its own HP loss.
/// </summary>
public sealed class MadnessEnhancementPower : MorganPower
{
    public const int NpPerTrigger = 10;

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterDamageReceived(PlayerChoiceContext choiceContext, Creature target, DamageResult result, ValueProp props, Creature? dealer, CardModel? cardSource)
    {
        if (target != Owner || result.UnblockedDamage <= 0 ||
            Owner.Player is not { } player || !CombatManager.Instance.IsPartOfPlayerTurn(player)) return;
        if (FaeBloodPactPower.TickInProgress) return; // P4: el tick del Pacto no cuenta.
        var maximum = Math.Min(7, Math.Max(0, (int)Amount));
        if (FgoCombatState.GetTurn(Owner, 0, 3) >= maximum) return;
        await FgoCombatState.IncrementTurn(
            choiceContext, Owner, 0, maximum, cardSource, width: 3);

        Flash();
        await NpCharge.Gain(choiceContext, Owner, NpPerTrigger, null);
    }
}
