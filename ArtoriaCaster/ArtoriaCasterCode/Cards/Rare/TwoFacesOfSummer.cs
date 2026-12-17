using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using ArtoriaCaster.ArtoriaCasterCode.Powers;

namespace ArtoriaCaster.ArtoriaCasterCode.Cards.Rare;

/// <summary>
/// Dos Caras del Verano — los dos primeros cambios por turno roban 1/2, dan 10 estrellas
/// y 5 NP. (El robo lo gobierna TwoFacesOfSummerPower.Draws,
/// patrón Ojos Feéricos para fijar la propiedad tras aplicar.)
/// </summary>
public sealed class TwoFacesOfSummer() : ArtoriaCard(1, CardType.Power, CardRarity.Rare, TargetType.Self), INpDependentCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<TwoFacesOfSummerPower>("Power", 1m),
        new CardsVar(1),
        new DynamicVar("Stars", TwoFacesOfSummerPower.StarsGain),
        new DynamicVar("NpCharge", TwoFacesOfSummerPower.NpGain),
        new DynamicVar("Triggers", TwoFacesOfSummerPower.MaxTriggers)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<CriticalStarsPower>(), HoverTipFactory.FromPower<NpChargePower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<TwoFacesOfSummerPower>(choiceContext, Owner.Creature, DynamicVars["Power"].BaseValue, Owner.Creature, this);
        var power = Owner.Creature.GetPower<TwoFacesOfSummerPower>();
        if (power != null)
        {
            // Math.Max (audit 2026-07-04): una copia base tras la mejorada degradaba la propiedad.
            power.Draws = Math.Max(power.Draws, DynamicVars.Cards.IntValue);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Cards.UpgradeValueBy(1m);
    }
}
