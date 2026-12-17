using FGOCore.FGOCoreCode.Np;
using FGOCore.FGOCoreCode.Ritsu;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;

namespace FGOCore.FGOCoreCode.Memes;

/// <summary>Original public marker for shared colorless cards that use NP.</summary>
public interface INpDependentColorless : INpDependentCard;

[HarmonyPatch]
internal static class NpCardGenerationPatches
{
    [HarmonyPostfix]
    [HarmonyPatch(typeof(CardCreationOptions), nameof(CardCreationOptions.GetPossibleCards))]
    private static void FilterReward(Player player, ref IEnumerable<CardModel> __result) =>
        __result = NpCardEligibility.ForRecipient(player, __result);

    [HarmonyPostfix]
    [HarmonyPatch(typeof(Hook), nameof(Hook.ModifyMerchantCardPool))]
    private static void FilterMerchant(Player player, ref IEnumerable<CardModel> __result) =>
        __result = NpCardEligibility.ForRecipient(player, __result);

    [HarmonyPrefix]
    [HarmonyPatch(typeof(CardFactory), nameof(CardFactory.GetDistinctForCombat))]
    private static void FilterCombatChoices(Player player, ref IEnumerable<CardModel> cards) =>
        cards = NpCardEligibility.ForRecipient(player, cards);

    [HarmonyPrefix]
    [HarmonyPatch(typeof(CardFactory), nameof(CardFactory.GetForCombat))]
    private static void FilterRepeatedCombatChoices(Player player, ref IEnumerable<CardModel> cards, ref int count)
    {
        if (FgoSecondaryResources.SupportsNp(player.Character)) return;
        var candidates = cards.ToList();
        cards = candidates;
        if (candidates.RemoveAll(static card => card is INpDependentCard) == 0) return;

        // This factory draws with replacement and requires a nonempty pool for every draw.
        if (!FilterForRun(player.RunState, CardFactory.FilterForCombat(candidates)).Any())
            count = 0;
    }

    // The engine renamed its run filter when Blitz added another eligibility condition.
    private static readonly Func<IRunState, IEnumerable<CardModel>, IEnumerable<CardModel>> FilterForRun =
        (AccessTools.Method(typeof(CardFactory), "FilterForRun")
            ?? AccessTools.Method(typeof(CardFactory), "FilterForPlayerCount")
            ?? throw new MissingMethodException(typeof(CardFactory).FullName, "FilterForRun / FilterForPlayerCount"))
        .CreateDelegate<Func<IRunState, IEnumerable<CardModel>, IEnumerable<CardModel>>>();

    [HarmonyPrefix]
    [HarmonyPatch(typeof(CardFactory), "GetFilteredTransformationOptions")]
    private static void FilterTransformation(CardModel original, ref IEnumerable<CardModel> originalOptions) =>
        originalOptions = NpCardEligibility.ForRecipient(original.Owner, originalOptions);
}
