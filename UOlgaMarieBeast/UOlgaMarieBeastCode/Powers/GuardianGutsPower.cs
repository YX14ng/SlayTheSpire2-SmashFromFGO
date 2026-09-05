using BaseLib.Extensions;
using BaseLib.Patches.Localization;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Extensions;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Relics;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Threats;

namespace UOlgaMarieBeast.UOlgaMarieBeastCode.Powers;

/// <summary>
/// Alzarse: Protectora del Orden Humano (人理の防人 EX) — subclase local de <see cref="GutsPower"/>
/// gateada por el ATACANTE: sólo dispara si quien te mata es una Amenaza para la Humanidad
/// (「〔人類の脅威〕特性の敵にやられた時」). Veneno, quemadura o daño ambiental (dealer nulo) no
/// disparan: canon exacto. Se arma sólo en combates con Amenaza. Al levantarte: <see cref="Guardian.Rise"/>.
/// </summary>
public sealed class GuardianGutsPower : GutsPower, IAddDumbVariablesToPowerDescription
{
    public override bool ShouldScaleInMultiplayer => false;
    public override string CustomPackedIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PowerImagePath();
    public override string CustomBigIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigPowerImagePath();

    /// <summary>
    /// P2: el tooltip imprime la Vida con la que te levantás. <c>GutsPower.Floor</c> ya recorre los
    /// <c>IGutsFloorBooster</c> del jugador (el Reactor devuelve 10), así que el número es el real.
    /// Sobre el modelo canónico <c>Owner</c> lanza <c>CanonicalModelException</c>: ahí se imprime la
    /// constante del diseño.
    /// </summary>
    public void AddDumbVariablesToPowerDescription(LocString description) =>
        description.Add("Floor", IsMutable ? Floor : ManaReactorCore.GutsFloor);

    public override decimal ModifyHpLostAfterOstyLate(
        Creature target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource)
    {
        if (dealer?.HasPower<ThreatToHumanityPower>() != true) return amount;
        return base.ModifyHpLostAfterOstyLate(target, amount, props, dealer, cardSource);
    }

    protected override Task OnTriggered(PlayerChoiceContext choiceContext) =>
        Guardian.Rise(choiceContext, Owner, null);
}
