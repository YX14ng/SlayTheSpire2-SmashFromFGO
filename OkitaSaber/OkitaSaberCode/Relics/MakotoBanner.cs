using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;

namespace OkitaSaber.OkitaSaberCode.Relics;

/// <summary>
/// Cada vez que Okita consume un crítico, gana Carga NP y roba una carta si queda alguna en su mazo de robo.
/// </summary>
public sealed class MakotoBanner : OkitaRelic, ICriticalConsumedListener
{
    public override RelicRarity Rarity => RelicRarity.Rare;

    private const int NpGain = 10;
    private const int Draw = 1;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<CritStarsPower>(), HoverTipFactory.FromPower<NpChargePower>()];

    public async Task AfterCriticalConsumed(PlayerChoiceContext choiceContext, CriticalHit critical)
    {
        if (critical.Owner != Owner.Creature) return;
        Flash();
        await NpCharge.Gain(choiceContext, Owner.Creature, NpGain, null);
        if (PileType.Draw.GetPile(Owner).Cards.Count > 0)
        {
            await CardPileCmd.Draw(choiceContext, Draw, Owner);
        }
    }
}
