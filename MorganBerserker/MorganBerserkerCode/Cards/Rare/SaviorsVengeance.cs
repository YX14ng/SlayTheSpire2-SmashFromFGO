using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace MorganBerserker.MorganBerserkerCode.Cards.Rare;

/// <summary>
/// Venganza de la Salvadora — 8/11 de daño + Vida perdida ÷ 3, máximo 30/40.
/// La mejora aumenta el daño incluso antes de alcanzar el tope.
/// </summary>
public sealed class SaviorsVengeance() : MorganCard(1, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(8m, ValueProp.Move),
        new DynamicVar("Divisor", 3),
        new DynamicVar("Max", 30)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        var missing = (decimal)(Owner.Creature.MaxHp - Owner.Creature.CurrentHp);
        var bonus = Math.Floor(missing / DynamicVars["Divisor"].IntValue);
        var damage = Math.Min(DynamicVars.Damage.BaseValue + bonus, DynamicVars["Max"].BaseValue);
        await DamageCmd.Attack(damage).FromCardFgoCompatibility(this, cardPlay).Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_bloody_impact")
            .Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3m);
        DynamicVars["Max"].UpgradeValueBy(10m);
    }
}
