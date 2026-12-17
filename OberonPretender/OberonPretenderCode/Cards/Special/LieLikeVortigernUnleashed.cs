using FGOCore.FGOCoreCode.Visuals;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using FGOCore.FGOCoreCode.CardTypes;
using OberonPretender.OberonPretenderCode.Cards;
using OberonPretender.OberonPretenderCode.Powers;

namespace OberonPretender.OberonPretenderCode.Cards.Special;

/// <summary>
/// «Lie Like Vortigern: Desatado» (谎言如伏提庚) — la Desatada que se auto-manifiesta a 100 NP en
/// VORTIGERN (handler GaugeFilled). Ataque NP 0⚡ Exhaust (DESIGN-OBERON §6.5):
///   35 de daño a TODOS; consume TODA tu Deuda: +<see cref="DamagePerDebt"/> de daño por punto
///   consumido (ignora Dormido sin despertar — VortigernPower es ISleepIgnorer). SOBRECARGA:
///   +<see cref="PerTen"/> por cada 10 sobre 100. Sin sueño — el dragón no arrulla, devora.
/// +15%/nivel (NpLevels). El +3 de Ataque de Vortigern se suma vía ModifyDamageAdditive.
/// </summary>
public sealed class LieLikeVortigernUnleashed() : OberonCard(0, CardType.Attack, CardRarity.Event, TargetType.AllEnemies), IOberonNpCard, ICommandTyped, INpChargeCard
{
    public const int ChargeCost = 100;

    // TAREA D: tipo de NP del juego original (NP de Oberon = Buster) → bonus de ulti del sistema de tipos.
    CommandType ICommandTyped.CommandType => CommandType.Buster;
    public bool IsNoblePhantasm => true;
    private const int PerTen = 4;
    private const int DamagePerDebt = 3;

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Retain, CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(35m, ValueProp.Move),
        new DynamicVar("ChargeCost", ChargeCost),
        new DynamicVar("PerTen", PerTen),
        new DynamicVar("PerDebt", DamagePerDebt)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<NpChargePower>(), HoverTipFactory.FromPower<DebtPower>()];

    int INpChargeCard.MinimumCharge => ChargeCost;
    protected override bool IsPlayable => NpCharge.CanPay(Owner.Creature, ChargeCost, this);
    protected override bool ShouldGlowGoldInternal => IsPlayable;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (await NpCharge.TryConsumeForPlay(choiceContext, cardPlay, this) is not int tier) return;
        await NpCinematics.BeforeImpact(
            cardPlay.Player, MainFile.ResPath + "/cinematics/lie_like_vortigern.ogv");
        var overcharge = (tier - ChargeCost) / 10 * DynamicVars["PerTen"].IntValue;

        // Consume TODA la Deuda → +3 daño por punto (el default declarado contra el mundo).
        var debt = DebtPower.Of(Owner.Creature);
        var consumed = await DebtPower.Forgive(choiceContext, Owner.Creature, debt);
        var debtBonus = consumed * DynamicVars["PerDebt"].IntValue;

        var damage = NpLevels.Scale(Owner, DynamicVars.Damage.BaseValue + overcharge + debtBonus);
        await DamageCmd.Attack(damage).FromCardFgoCompatibility(this, cardPlay).TargetingAllOpponents(Owner.Creature.CombatState!)
            .WithHitFx("vfx/vfx_starry_impact")
            .Execute(choiceContext);
    }
}
