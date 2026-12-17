using FGOCore.FGOCoreCode.Cleanse;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MordredSaber.MordredSaberCode.Extensions;

namespace MordredSaber.MordredSaberCode.Powers;

/// <summary>
/// Hidden, synchronized count of HP-loss events paid by Accumulated Hatred this turn. Amount
/// is the exact count; absence means zero. Repeated upgrades can exceed the former two-bit cap.
/// </summary>
public sealed class AccumulatedHatredUsesPower : MordredPower, IResourcePower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override bool ShouldScaleInMultiplayer => false;
    protected override bool IsVisibleInternal => false;

    public override string CustomPackedIconPath => "accumulated_hatred_power.png".PowerImagePath();
    public override string CustomBigIconPath => "accumulated_hatred_power.png".BigPowerImagePath();

    public override async Task BeforeSideTurnStart(
        PlayerChoiceContext context, CombatSide side,
        IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (participants.Contains(Owner)) await PowerCmd.Remove(this);
    }
}
