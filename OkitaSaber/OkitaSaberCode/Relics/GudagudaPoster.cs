using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using OkitaSaber.OkitaSaberCode.Powers;

namespace OkitaSaber.OkitaSaberCode.Relics;

/// <summary>
/// Póster GUDAGUDA con Nobu (与信长的GUDAGUDA海报) — reliquia de TIENDA (DESIGN-OKITA §6.2): la PRIMERA
/// vez que tu *Aliento llega a 0 cada combate, +<see cref="Stars"/> *Estrellas. (¡El drama es glorioso!)
/// </summary>
public sealed class GudagudaPoster : OkitaRelic
{
    public override RelicRarity Rarity => RelicRarity.Shop;

    private const int Stars = 50;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<AlientoPower>(), HoverTipFactory.FromPower<CritStarsPower>()];

    internal async Task AfterBreathEmptied(PlayerChoiceContext context, CardModel? source)
    {
        if (FgoCombatState.GetCombat(Owner.Creature, 9) != 0) return;
        await FgoCombatState.SetCombat(context, Owner.Creature, 9, 1, source);
        Flash();
        await CritStars.Gain(context, Owner.Creature, Stars, source);
    }
}
