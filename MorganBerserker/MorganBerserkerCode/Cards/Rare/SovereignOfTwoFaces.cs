using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MorganBerserker.MorganBerserkerCode.Powers;

namespace MorganBerserker.MorganBerserkerCode.Cards.Rare;

/// <summary>
/// Soberana de Dos Rostros (双面君主) — Poder: cada vez que cambias de forma, roba 2 y Carga
/// NP +10 (rediseño 2026-06-15: swap Estrellas→Maldición; premia la danza Caster↔Berserker, el
/// corazón del motor de siembra/cosecha). Mejora: coste 0⚡ (stack único).
/// </summary>
public sealed class SovereignOfTwoFaces() : MorganCard(1, CardType.Power, CardRarity.Rare, TargetType.Self), INpDependentCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new PowerVar<SovereignOfTwoFacesPower>("Stacks", 2m)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<NpChargePower>()
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<SovereignOfTwoFacesPower>(choiceContext, Owner.Creature, DynamicVars["Stacks"].BaseValue,
            Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Stacks"].UpgradeValueBy(1m);
    }
}
