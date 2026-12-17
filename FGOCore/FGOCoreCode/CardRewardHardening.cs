using System;
using System.Collections.Generic;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;

namespace FGOCore.FGOCoreCode;

/// <summary>Small filtered pools can run out of distinct reward cards. Allow duplicates for
/// the remaining slots when CardFactory reports that it exhausted its candidates.</summary>
[HarmonyPatch(typeof(CardFactory), "CreateForReward",
    new[] { typeof(Player), typeof(IEnumerable<CardModel>), typeof(CardCreationOptions) })]
internal static class CardRewardHardening
{
    private delegate CardModel CreateForRewardDelegate(
        Player player, IEnumerable<CardModel> blacklist, CardCreationOptions options);

    private static readonly CreateForRewardDelegate Original = AccessTools.Method(
            typeof(CardFactory), "CreateForReward",
            [typeof(Player), typeof(IEnumerable<CardModel>), typeof(CardCreationOptions)])
        .CreateDelegate<CreateForRewardDelegate>();

    private static Exception? Finalizer(Exception? __exception, ref CardModel? __result,
        Player player, IEnumerable<CardModel> blacklist, CardCreationOptions options)
    {
        if (!IsEmptyPoolFailure(__exception) || !blacklist.Any()) return __exception;

        try
        {
            __result = Original(player, Array.Empty<CardModel>(), options);
            return null;
        }
        catch (Exception retryFailure)
        {
            return IsEmptyPoolFailure(retryFailure) ? __exception : retryFailure;
        }
    }

    private static bool IsEmptyPoolFailure(Exception? error)
    {
        const string prefix = "Tried to create a card for a reward, but we couldn't generate a valid ";
        return error is InvalidOperationException &&
               (error.Message.StartsWith(prefix + "rarity!", StringComparison.Ordinal) ||
                error.Message.StartsWith(prefix + "card!", StringComparison.Ordinal));
    }
}
