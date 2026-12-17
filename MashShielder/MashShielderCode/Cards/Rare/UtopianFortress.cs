using MashShielder.MashShielderCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace MashShielder.MashShielderCode.Cards.Rare;

/// <summary>
/// Fortaleza Utópica — Block equal to part of your NP Charge, without spending it. Exhaust.
/// Parche P4 del rediseño v2: con el banco de 300 el 50%/75% sin tope era ×5-7.5
/// Impervious, así que el Bloqueo queda capado a 40 (up 60) — lee el banco sin
/// convertirlo en un combate-resuelto de una carta.
/// </summary>
public sealed class UtopianFortress() : MashShielderCard(2, CardType.Skill, CardRarity.Rare, TargetType.Self), INpDependentCard
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("Percent", 50),
        new DynamicVar("MaxBlock", 40)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<NpChargePower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var block = Math.Min(
            NpCharge.Current(Owner.Creature) * DynamicVars["Percent"].IntValue / 100,
            DynamicVars["MaxBlock"].IntValue);
        if (block > 0)
        {
            await CreatureCmd.GainBlock(Owner.Creature, block, ValueProp.Move, cardPlay);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Percent"].UpgradeValueBy(25m);
        DynamicVars["MaxBlock"].UpgradeValueBy(20m);
    }
}
