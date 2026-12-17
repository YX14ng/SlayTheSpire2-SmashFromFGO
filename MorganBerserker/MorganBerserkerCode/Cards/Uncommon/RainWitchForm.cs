using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MorganBerserker.MorganBerserkerCode.Powers.Forms;

namespace MorganBerserker.MorganBerserkerCode.Cards.Uncommon;

/// <summary>Bruja de la Lluvia — 20/30 NP al cambiar realmente de forma; 10 si no cambia.
/// Repetir la misma forma no financia por sí solo el ciclo gratuito de Memoria del Fresno.</summary>
public sealed class RainWitchForm() : MorganCard(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self), INpDependentCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("NpCharge", 20), new DynamicVar("FallbackCharge", 10)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<NpChargePower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var wasRainWitch = Owner.Creature.HasPower<RainWitchFormPower>();
        await FormSwitch.Enter<RainWitchFormPower>(choiceContext, Owner.Creature, this);
        var changed = !wasRainWitch && Owner.Creature.HasPower<RainWitchFormPower>();
        var charge = DynamicVars[changed ? "NpCharge" : "FallbackCharge"].IntValue;
        await NpCharge.Gain(choiceContext, Owner.Creature, charge, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["NpCharge"].UpgradeValueBy(10m);
    }
}
