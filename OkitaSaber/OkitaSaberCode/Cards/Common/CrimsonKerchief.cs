using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using OkitaSaber.OkitaSaberCode.Cards.Special;

namespace OkitaSaber.OkitaSaberCode.Cards.Common;

/// <summary>
/// Pañuelo Carmesí (染血手帕) — DESIGN-OKITA §5.2. 0⚡ Hab: exhaustá todas las *Tos de tu mano:
/// +20 Carga NP por cada una (up: +20 NP y +10★ por cada una). Glow cuando hay una Tos en mano.
/// Conversor de Estados (patrón Flak). Lee la mano vía PlayerCombatState.Hand.
/// </summary>
public sealed class CrimsonKerchief() : OkitaCard(0, CardType.Skill, CardRarity.Common, TargetType.Self), INpDependentCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("NpCharge", 20), new DynamicVar("Stars", 0)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<NpChargePower>()];

    private IReadOnlyList<CardModel> HandCards =>
        Owner.Creature.CombatState != null && Owner.PlayerCombatState is { } combat
            ? combat.Hand.Cards
            : [];

    protected override bool ShouldGlowGoldInternal
    {
        get
        {
            var hand = HandCards;
            for (var i = 0; i < hand.Count; i++)
            {
                if (hand[i] is Tos) return true;
            }
            return false;
        }
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var np = DynamicVars["NpCharge"].IntValue;
        var stars = DynamicVars["Stars"].IntValue;
        foreach (var tos in HandCards.OfType<Tos>().ToList())
        {
            await CardCmdCompatibility.Exhaust(choiceContext, tos);
            await NpCharge.Gain(choiceContext, Owner.Creature, np, this);
            if (stars > 0) await CritStars.Gain(choiceContext, Owner.Creature, stars, this);
        }
    }

    protected override void OnUpgrade() => DynamicVars["Stars"].UpgradeValueBy(10m); // 0 -> +10★ por Tos
}
