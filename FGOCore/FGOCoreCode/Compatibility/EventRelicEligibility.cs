using HarmonyLib;
using MegaCrit.Sts2.Core.Models;

namespace FGOCore.FGOCoreCode.Compatibility;

/// <summary>
/// Grials are obtained explicitly by HolyGrailRitual, never random rolls. Patch the stable public
/// entry point: in 0.113 it became nonvirtual and delegates to IsAllowedInternal.
/// </summary>
[HarmonyPatch(typeof(RelicModel), nameof(RelicModel.IsAllowed))]
internal static class EventRelicEligibility
{
    private static void Postfix(RelicModel __instance, ref bool __result)
    {
        if (__instance is ILimitBreaker) __result = false;
    }
}
