using FGOCore.FGOCoreCode.Cleanse;
using FGOCore.FGOCoreCode.Forms;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace MashShielder.MashShielderCode.Powers;

/// <summary>
/// Black Barrel — the Atlas Institute's conceptual cannon. Black Barrel damage
/// ignores enemy Block and strips one buff from the target ("kills the immortal").
/// </summary>
public static class BlackBarrel
{
    public static Task Hit(PlayerChoiceContext choiceContext, CardPlay? cardPlay, Creature target, decimal amount, Creature dealer, CardModel source)
        => HitAndStrip(choiceContext, cardPlay, target, amount, dealer, source);

    internal static async Task<int> HitAndStrip(PlayerChoiceContext choiceContext, CardPlay? cardPlay, Creature target, decimal amount, Creature dealer, CardModel source)
    {
        VfxCmdCompatibility.PlayOnCreatureCenter(target, "vfx/vfx_dramatic_stab");
        await CreatureCmdCompatibility.Damage(choiceContext, target, amount,
            ValueProp.Move | ValueProp.Unblockable, dealer, source, cardPlay);
        return await RemoveBuffs(choiceContext, target, 1, dealer, source);
    }

    /// <summary>
    /// Quita hasta <paramref name="count"/> buffs del objetivo y devuelve cuántos quitó. Si pasás
    /// el <paramref name="stripper"/> (el jugador atacante) y ése tiene <see cref="ConceptualAmmoPower"/>,
    /// otorga sus Estrellas de Crítico por cada buff efectivamente removido (payoff del eje de strip).
    /// </summary>
    public static Task<int> RemoveBuffs(Creature target, int count, Creature? stripper = null, CardModel? source = null)
        => RemoveBuffs(null, target, count, stripper, source);

    internal static async Task<int> RemoveBuffs(PlayerChoiceContext? context, Creature target, int count, Creature? stripper, CardModel? source)
    {
        if (target.IsSecondaryEnemy || target.IsDead) return 0;

        var removed = 0;
        for (var i = 0; i < count; i++)
        {
            var buff = target.Powers.FirstOrDefault(IsStrippableBuff);
            if (buff == null) break;
            if (context != null && source != null)
                await Cleanse.RemovePower(context, buff, source);
            else
                await PowerCmd.Remove(buff);
            removed++;
        }

        if (removed > 0 && stripper != null)
        {
            var ammo = stripper.GetPower<ConceptualAmmoPower>();
            if (ammo != null) await ammo.OnBuffsStripped(removed, source);
        }

        return removed;
    }

    public static Task<int> RemoveAllBuffs(Creature target, Creature? stripper = null, CardModel? source = null)
        => RemoveBuffs(target, int.MaxValue, stripper, source);

    internal static bool HasStrippableBuff(Creature target) =>
        !target.IsDead && !target.IsSecondaryEnemy && target.Powers.Any(IsStrippableBuff);

    // The game also displays encounter state as buffs. Its removal callbacks can execute a
    // countdown, advance a phase, or discard property the enemy owes the player.
    private static bool IsStrippableBuff(PowerModel power) =>
        power.TypeForCurrentAmount == PowerType.Buff && power is not (
            IResourcePower or FormPower or
            SandpitPower or SkittishPower or PersonalHivePower or MinionPower or IllusionPower or
            ReattachPower or AdaptablePower or SteamEruptionPower or InfestedPower or StockPower or SurprisePower or
            AsleepPower or SlumberPower or BurrowedPower or HatchPower or EscapeArtistPower or BattlewornDummyTimeLimitPower or
            BackAttackLeftPower or BackAttackRightPower or
            HeistPower or SwipePower or ThieveryPower or PossessStrengthPower or PossessSpeedPower);
}
