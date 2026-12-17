using System.Reflection;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace FGOCore.FGOCoreCode.Memes;

/// <summary>QP不足 — never enough QP. Scrape some together.</summary>
public sealed class InsufficientQp() : MemeCard(0, CardType.Skill, CardRarity.Common, TargetType.Self)
{
    public override bool CanBeGeneratedInCombat => false;

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new GoldVar(18)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PlayerCmd.GainGold(DynamicVars.Gold.BaseValue, Owner);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Gold.UpgradeValueBy(12m);
    }
}

// MAIN has no Blitz API. Use the beta's native eligibility check when that mode is present.
[HarmonyPatch]
internal static class InsufficientQpBlitzEligibility
{
    private static readonly MethodInfo? Getter = typeof(CardModel).GetProperty("IsAllowedInBlitz")?.GetMethod;

    private static bool Prepare() => Getter != null;
    private static MethodBase TargetMethod() => Getter!;
    private static void Postfix(CardModel __instance, ref bool __result)
    {
        if (__instance is InsufficientQp) __result = false;
    }
}
