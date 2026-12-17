using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace MorganBerserker.MorganBerserkerCode.Cards.Rare;

/// <summary>
/// ROADLESS CAMELOT (业已无法抵达的理想乡) — Morgan's real NP (min 70, consumes ALL):
/// AoE damage + Curse to ALL + Blessing of Rhongomyniad (the "Overcharge +1").
/// </summary>
public sealed class RoadlessCamelot() : MorganCard(2, CardType.Attack, CardRarity.Rare, TargetType.AllEnemies), ICommandTyped, INpChargeCard
{
    CommandType ICommandTyped.CommandType => CommandType.Buster;
    public bool IsNoblePhantasm => true;

    public const int ChargeCost = 50; // RE-POOL V2: mín 70→50 (cambio declarado J3-13; paridad con los otros dos NP)

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(30m, ValueProp.Move),
        new DynamicVar("Curse", 4),
        new DynamicVar("ChargeCost", ChargeCost),
        new DynamicVar("PerTen", 3)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<NpChargePower>(), HoverTipFactory.FromPower<CursePower>(), HoverTipFactory.FromPower<OverchargeBlessingPower>()];

    int INpChargeCard.MinimumCharge => ChargeCost;
    protected override bool IsPlayable => NpCharge.CanPay(Owner.Creature, ChargeCost, this);

    protected override bool ShouldGlowGoldInternal => IsPlayable;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (await NpCharge.TryConsumeForPlay(choiceContext, cardPlay, this) is not int tier) return;
        var bonus = (tier - ChargeCost) / 10 * DynamicVars["PerTen"].IntValue;
        var damage = NpLevels.Scale(Owner, DynamicVars.Damage.BaseValue + bonus);

        await DamageCmd.Attack(damage).FromCardFgoCompatibility(this, cardPlay).TargetingAllOpponents(Owner.Creature.CombatState!)
            .WithHitFx("vfx/vfx_starry_impact")
            .Execute(choiceContext);
        foreach (var enemy in Owner.Creature.CombatState!.GetOpponentsOf(Owner.Creature).ToArray())
        {
            if (!enemy.IsDead)
            {
                await Curses.Apply(choiceContext, enemy, DynamicVars["Curse"].IntValue, Owner.Creature, this);
            }
        }
        await PowerCmd.Apply<OverchargeBlessingPower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(8m);
        DynamicVars["Curse"].UpgradeValueBy(1m);
    }
}
