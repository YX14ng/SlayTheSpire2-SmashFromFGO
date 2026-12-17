using FGOCore.FGOCoreCode.Cleanse;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using ArtoriaCaster.ArtoriaCasterCode.Extensions;

namespace ArtoriaCaster.ArtoriaCasterCode.Powers;

/// <summary>
/// Counts Anti-Purge hits which vanilla did not mark as fully blocked. It outlives the
/// consumable defense and remains available for Counter Blade during the following turn.
/// </summary>
public sealed class AntiPurgeAnnulmentsPower : ArtoriaPower, IResourcePower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override bool ShouldScaleInMultiplayer => false;
    protected override bool IsVisibleInternal => false;

    public override string CustomPackedIconPath => "anti_purge_power.png".PowerImagePath();
    public override string CustomBigIconPath => "anti_purge_power.png".BigPowerImagePath();

    public override async Task BeforeSideTurnStart(
        PlayerChoiceContext context, CombatSide side,
        IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        // Reset before the next enemy volley, never before the player's counterattack.
        if (side == CombatSide.Enemy) await PowerCmd.Remove(this);
    }
}
