using MashShielder.MashShielderCode.Cards.Uncommon;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace MashShielder.MashShielderCode.Cards.Rare;

/// <summary>Herencia de Galahad — manifest Mold Camelot+ into your hand. Exhaust.</summary>
public sealed class GalahadsLegacy() : MashShielderCard(1, CardType.Skill, CardRarity.Rare, TargetType.Self), INpDependentCard
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Copies", 1)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var mold = ModelDb.Card<MoldCamelot>();
        if (!NpCardEligibility.CanReceive(Owner, mold)) return;
        var copies = DynamicVars["Copies"].IntValue;
        for (var i = 0; i < copies; i++)
        {
            var card = CombatState!.CreateCard(mold, Owner);
            CardCmd.Upgrade(card);
            await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Hand, Owner);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Copies"].UpgradeValueBy(1m);
    }
}
