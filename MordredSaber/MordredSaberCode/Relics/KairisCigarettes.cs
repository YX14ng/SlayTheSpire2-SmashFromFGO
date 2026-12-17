using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;

namespace MordredSaber.MordredSaberCode.Relics;

/// <summary>
/// La primera vez que Mordred consume un crítico por combate, roba hasta dos cartas de su mazo de robo.
/// </summary>
public sealed class KairisCigarettes : MordredRelic, ICriticalConsumedListener
{
    private const int DrawOnFirstCrit = 2;

    public override RelicRarity Rarity => RelicRarity.Uncommon;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<CritReadyPower>(), HoverTipFactory.FromPower<CritStarsPower>()];

    public async Task AfterCriticalConsumed(PlayerChoiceContext choiceContext, CriticalHit critical)
    {
        if (FgoCombatState.GetCombat(Owner.Creature, 10) != 0 || critical.Owner != Owner.Creature) return;
        if (Owner.PlayerCombatState is not { } playerCombatState) return;
        await FgoCombatState.SetCombat(choiceContext, Owner.Creature, 10, 1, critical.Card);
        Flash();
        // Un crítico puede consumirse mientras su carta se resuelve. No mezclar el descarte en ese momento.
        var inDeck = playerCombatState.DrawPile.Cards.Count;
        var toDraw = System.Math.Min(DrawOnFirstCrit, inDeck);
        if (toDraw > 0)
        {
            await CardPileCmd.Draw(choiceContext, toDraw, Owner);
        }
    }
}
