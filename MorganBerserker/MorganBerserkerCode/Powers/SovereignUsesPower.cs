using FGOCore.FGOCoreCode.Cleanse;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MorganBerserker.MorganBerserkerCode.Extensions;

namespace MorganBerserker.MorganBerserkerCode.Powers;

/// <summary>
/// Hidden, synchronized count of Sovereign triggers used this turn. Amount is the exact count;
/// absence means zero. A dedicated power preserves stacked caps beyond the former two-bit slot.
/// </summary>
public sealed class SovereignUsesPower : MorganPower, IResourcePower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override bool ShouldScaleInMultiplayer => false;
    protected override bool IsVisibleInternal => false;

    // Reuse the visible power's existing assets even if an auditor/preloader requests an icon.
    public override string CustomPackedIconPath => "sovereign_of_two_faces_power.png".PowerImagePath();
    public override string CustomBigIconPath => "sovereign_of_two_faces_power.png".BigPowerImagePath();

    public override async Task BeforeSideTurnStart(
        PlayerChoiceContext context, CombatSide side,
        IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (participants.Contains(Owner)) await PowerCmd.Remove(this);
    }
}
