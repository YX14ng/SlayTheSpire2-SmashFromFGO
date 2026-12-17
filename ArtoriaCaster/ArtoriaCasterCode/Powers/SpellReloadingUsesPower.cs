using FGOCore.FGOCoreCode.Cleanse;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using ArtoriaCaster.ArtoriaCasterCode.Extensions;

namespace ArtoriaCaster.ArtoriaCasterCode.Powers;

/// <summary>
/// Hidden, synchronized count of Skills that used Spell Reloading's turn budget. Amount is the
/// exact count; absence means zero. This supports stacked caps beyond the former two-bit slot.
/// </summary>
public sealed class SpellReloadingUsesPower : ArtoriaPower, IResourcePower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override bool ShouldScaleInMultiplayer => false;
    protected override bool IsVisibleInternal => false;

    public override string CustomPackedIconPath => "spell_reloading_power.png".PowerImagePath();
    public override string CustomBigIconPath => "spell_reloading_power.png".BigPowerImagePath();

    public override async Task BeforeSideTurnStart(
        PlayerChoiceContext context, CombatSide side,
        IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (participants.Contains(Owner)) await PowerCmd.Remove(this);
    }
}
