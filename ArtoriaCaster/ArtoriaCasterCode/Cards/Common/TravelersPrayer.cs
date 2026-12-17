using ArtoriaCaster.ArtoriaCasterCode.Powers.Forms;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace ArtoriaCaster.ArtoriaCasterCode.Cards.Common;

/// <summary>Plegaria Viajera — cubre parte de la penalización defensiva de la forma Berserker.</summary>
public sealed class TravelersPrayer() : ArtoriaCard(1, CardType.Skill, CardRarity.Common, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CalculationBaseVar(8m),
        new CalculationExtraVar(2m),
        new CalculatedBlockVar(ValueProp.Move).WithMultiplier(static (card, _) => InBerserkerForm(card) ? 1m : 0m)
    ];

    private static bool InBerserkerForm(CardModel card) =>
        card.IsMutable && card.Owner?.Creature.HasPower<SummerBerserkerFormPower>() == true;

    protected override bool ShouldGlowGoldInternal => InBerserkerForm(this);

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var block = DynamicVars.CalculatedBlock;
        await CreatureCmd.GainBlock(Owner.Creature, block.Calculate(null), block.Props, cardPlay);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.CalculationBase.UpgradeValueBy(3m);
    }
}
