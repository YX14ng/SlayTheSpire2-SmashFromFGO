using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using FGOCore.FGOCoreCode.Stars;
using OberonPretender.OberonPretenderCode.Powers;

namespace OberonPretender.OberonPretenderCode.Cards.Uncommon;

/// <summary>
/// Asalto de Medianoche (午夜突袭 / Midnight Assault) — DESIGN-OBERON §6.3. 1⚡ Ataque: 7 de daño; si
/// tenés CRÍTICO LISTO, +20 Carga NP (up 10 / +30). El que cose estrellas → NP: el Crítico Listo se lee
/// ANTES de pegar (el golpe lo consume vía CritReadyPower). Glow con Crítico Listo.
/// </summary>
public sealed class MidnightAssault() : OberonCard(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy), INpDependentCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(7m, ValueProp.Move), new DynamicVar("Charge", 20)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<CritReadyPower>(), HoverTipFactory.FromPower<NpChargePower>()];

    private bool WillCrit => Criticals.WillCrit(Owner.Creature, this);

    protected override bool ShouldGlowGoldInternal => WillCrit;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        // Capturado ANTES de pegar: el golpe consume el Crítico Listo al resolver la carta.
        var critical = Criticals.IsCritical(cardPlay);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCardFgoCompatibility(this, cardPlay).Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
        if (critical)
        {
            await NpCharge.Gain(choiceContext, Owner.Creature, DynamicVars["Charge"].IntValue, this);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3m);
        DynamicVars["Charge"].UpgradeValueBy(10m);
    }
}
