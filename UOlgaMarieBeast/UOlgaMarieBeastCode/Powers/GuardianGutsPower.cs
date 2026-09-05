using BaseLib.Extensions;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Extensions;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Threats;

namespace UOlgaMarieBeast.UOlgaMarieBeastCode.Powers;

/// <summary>
/// Alzarse: Protectora del Orden Humano (人理の防人 EX) — subclase local de <see cref="GutsPower"/>
/// gateada por el ATACANTE: sólo dispara si quien te mata es una Amenaza para la Humanidad
/// (「〔人類の脅威〕特性の敵にやられた時」). Veneno, quemadura o daño ambiental (dealer nulo) no
/// disparan: canon exacto. Se arma sólo en combates con Amenaza. Al levantarte: <see cref="Guardian.Rise"/>.
/// </summary>
public sealed class GuardianGutsPower : GutsPower
{
    public override bool ShouldScaleInMultiplayer => false;
    public override string CustomPackedIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PowerImagePath();
    public override string CustomBigIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigPowerImagePath();

    public override decimal ModifyHpLostAfterOstyLate(
        Creature target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource)
    {
        if (dealer?.HasPower<ThreatToHumanityPower>() != true) return amount;
        return base.ModifyHpLostAfterOstyLate(target, amount, props, dealer, cardSource);
    }

    protected override Task OnTriggered(PlayerChoiceContext choiceContext) =>
        Guardian.Rise(choiceContext, Owner, null);
}
