using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace MashShielder.MashShielderCode.Powers;

internal static class CoverDamage
{
    private delegate Task<IEnumerable<DamageResult>> DamageWithHookType(PlayerChoiceContext context,
        IEnumerable<Creature> targets, decimal amount, ValueProp props, Creature dealer, CardModel? card,
        CardPlay? play, ModifyDamageHookType hookType);

    private static readonly DamageWithHookType? NativeDamage = BindDamage();
    private static Creature? _legacyTarget;

    public static Task Deal(PlayerChoiceContext context, Creature target, decimal amount, ValueProp props,
        Creature dealer, CardModel? card)
    {
        if (NativeDamage != null)
            return NativeDamage(context, [target], amount, props, dealer, card, null, ModifyDamageHookType.Cap);

        // 0.111 calls Hook.ModifyDamage synchronously before the first await in CreatureCmd.Damage.
        // Restrict that one calculation to caps, preserving the original attack flags and dealer.
        _legacyTarget = target;
        try
        {
            return CreatureCmd.Damage(context, target, amount, props, dealer, card, null);
        }
        finally
        {
            _legacyTarget = null;
        }
    }

    private static DamageWithHookType? BindDamage()
    {
        var method = typeof(CreatureCmd).GetMethod(nameof(CreatureCmd.Damage),
            [typeof(PlayerChoiceContext), typeof(IEnumerable<Creature>), typeof(decimal), typeof(ValueProp),
             typeof(Creature), typeof(CardModel), typeof(CardPlay), typeof(ModifyDamageHookType)]);
        if (method != null) return method.CreateDelegate<DamageWithHookType>();

        var harmony = new Harmony(MainFile.ModId + ".cover");
        harmony.Patch(AccessTools.Method(typeof(Hook), nameof(Hook.ModifyDamage)),
            prefix: new HarmonyMethod(typeof(CoverDamage), nameof(ApplyLegacyCap)));
        return null;
    }

    private static void ApplyLegacyCap(Creature? target, ref ModifyDamageHookType modifyDamageHookType)
    {
        if (_legacyTarget == null || _legacyTarget != target) return;
        _legacyTarget = null;
        modifyDamageHookType = ModifyDamageHookType.Cap;
    }
}
