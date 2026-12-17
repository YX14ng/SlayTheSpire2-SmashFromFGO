using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace MashShielder.MashShielderCode.Cards.Common;

/// <summary>
/// Paso de Guardia — defensa y reemplazo incluso sin estrellas. Si alcanza el banco,
/// paga 30/20 estrellas por una carta adicional; la mejora también da 6 de Bloqueo.
/// </summary>
public sealed class GuardStep() : MashShielderCard(1, CardType.Skill, CardRarity.Common, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("StarCost", 30),
        new CardsVar(1),
        new BlockVar(4m, ValueProp.Move)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<CritStarsPower>()];

    protected override bool ShouldGlowGoldInternal => CritStars.CanPay(Owner.Creature, DynamicVars["StarCost"].IntValue);

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var empowered = CritStars.CanPay(Owner.Creature, DynamicVars["StarCost"].IntValue);
        if (empowered)
            await CritStars.Gain(choiceContext, Owner.Creature, -DynamicVars["StarCost"].IntValue, this);
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
        await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.BaseValue + (empowered ? 1 : 0), Owner);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["StarCost"].UpgradeValueBy(-10m);
        DynamicVars.Block.UpgradeValueBy(2m);
    }
}
