using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MorganBerserker.MorganBerserkerCode.Powers;

namespace MorganBerserker.MorganBerserkerCode.Cards.Uncommon;

/// <summary>
/// Grants NP for the first three HP losses on the owner's turn. Upgrading adds one trigger.
/// </summary>
public sealed class MadnessEnhancement() : MorganCard(1, CardType.Power, CardRarity.Uncommon, TargetType.Self), INpDependentCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<MadnessEnhancementPower>("Triggers", 3m),
        new DynamicVar("NpCharge", MadnessEnhancementPower.NpPerTrigger)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<NpChargePower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<MadnessEnhancementPower>(choiceContext, Owner.Creature, DynamicVars["Triggers"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Triggers"].UpgradeValueBy(1m);
    }
}
