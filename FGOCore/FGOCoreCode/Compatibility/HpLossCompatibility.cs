using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace FGOCore.FGOCoreCode.Compatibility;

public interface IBeforeOsty
{
    decimal ModifyHpLostBeforeOsty(Creature target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource);
}

public interface IBeforeOstyLate
{
    decimal ApplyCover(Creature target, decimal amount, Creature? dealer, bool preview);
}

public interface IAfterOstyLate
{
    decimal ModifyHpLostAfterOstyLate(Creature target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource);
}

// MAIN dispatches the five-argument overrides directly. In 0.115 the added DamagePreviewTiming
// creates different virtual slots. Keep vanilla's listener order and modifier tracking by
// forwarding just the three default implementations used by FGO, including during previews.
[HarmonyPatch(typeof(AbstractModel))]
internal static class HpLossCompatibility
{
    [HarmonyPrepare]
    private static bool Prepare() =>
        typeof(AbstractModel).GetMethod(nameof(AbstractModel.ModifyHpLostBeforeOsty))!.GetParameters().Length == 6;

    [HarmonyPostfix, HarmonyPatch(nameof(AbstractModel.ModifyHpLostBeforeOsty))]
    private static void Before(AbstractModel __instance, Creature target, ValueProp props,
        Creature? dealer, CardModel? cardSource, ref decimal __result)
    {
        if (__instance is IBeforeOsty modifier)
            __result = modifier.ModifyHpLostBeforeOsty(target, __result, props, dealer, cardSource);
    }

    [HarmonyPostfix, HarmonyPatch(nameof(AbstractModel.ModifyHpLostBeforeOstyLate))]
    private static void BeforeLate(AbstractModel __instance, Creature target, Creature? dealer,
        int timing, ref decimal __result)
    {
        if (__instance is IBeforeOstyLate modifier)
            __result = modifier.ApplyCover(target, __result, dealer, preview: timing != 0);
    }

    [HarmonyPostfix, HarmonyPatch(nameof(AbstractModel.ModifyHpLostAfterOstyLate))]
    private static void AfterLate(AbstractModel __instance, Creature target, ValueProp props,
        Creature? dealer, CardModel? cardSource, ref decimal __result)
    {
        if (__instance is IAfterOstyLate modifier)
            __result = modifier.ModifyHpLostAfterOstyLate(target, __result, props, dealer, cardSource);
    }
}
