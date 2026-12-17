using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace MashShielder.MashShielderCode.Powers;

/// <summary>Mash takes the damage that gets through an allied player's defenses. Her own Block applies.</summary>
public sealed class CoverPower : MashShielderPower, IBeforeOstyLate
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.Static(StaticHoverTip.Block)];

    private List<IncomingHit> _hits = [];
    private static Creature? _transferTarget;

    protected override void DeepCloneFields()
    {
        base.DeepCloneFields();
        _hits = [];
    }

    private bool Covers(Creature target, Creature? dealer) =>
        target != Owner && target != _transferTarget && target.IsPlayer && target.IsAlive &&
        dealer is { IsMonster: true } && dealer.Side != target.Side && Owner.IsAlive;

    public override Task BeforeDamageReceived(PlayerChoiceContext choiceContext, Creature target, decimal amount,
        ValueProp props, Creature? dealer, CardModel? cardSource)
    {
        if (Covers(target, dealer))
            _hits.Add(new IncomingHit(choiceContext, target, props, dealer!, cardSource));
        return Task.CompletedTask;
    }

    public override decimal ModifyHpLostBeforeOstyLate(Creature target, decimal amount, ValueProp props,
        Creature? dealer, CardModel? cardSource) => ApplyCover(target, amount, dealer, preview: false);

    public decimal ApplyCover(Creature target, decimal amount, Creature? dealer, bool preview)
    {
        if (amount <= 0 || !Covers(target, dealer)) return amount;

        // Both branches recalculate after BeforeDamageReceived. The preliminary pass
        // in 0.115 and damage previews must not create or overwrite a pending transfer.
        if (!preview && _hits.Count > 0)
        {
            var hit = _hits[^1];
            if (hit.Target == target && hit.Dealer == dealer) hit.Loss = amount;
        }
        return 0;
    }

    public override async Task AfterModifyingHpLostBeforeOsty()
    {
        var hit = _hits[^1];
        _hits.RemoveAt(_hits.Count - 1);
        var previousTarget = _transferTarget;
        _transferTarget = Owner;
        try
        {
            Flash();
            await CoverDamage.Deal(hit.Context, Owner, hit.Loss, hit.Props, hit.Dealer, hit.Card);
        }
        finally
        {
            _transferTarget = previousTarget;
        }
    }

    public override Task AfterDamageReceivedLate(PlayerChoiceContext choiceContext, Creature target, DamageResult result,
        ValueProp props, Creature? dealer, CardModel? cardSource)
    {
        // Fully blocked hits and hits intercepted by another ally never confirm this power.
        // Area attacks resolve every target before they emit the results.
        for (var i = _hits.Count - 1; i >= 0; i--)
        {
            if (_hits[i].Target != target || _hits[i].Dealer != dealer) continue;
            _hits.RemoveAt(i);
            break;
        }
        return Task.CompletedTask;
    }

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (Owner.Side != side) await PowerCmd.Remove(this);
    }

    private sealed record IncomingHit(PlayerChoiceContext Context, Creature Target, ValueProp Props, Creature Dealer, CardModel? Card)
    {
        public decimal Loss { get; set; }
    }
}
