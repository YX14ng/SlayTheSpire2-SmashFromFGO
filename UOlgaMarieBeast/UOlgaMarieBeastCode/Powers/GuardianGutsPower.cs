using BaseLib.Extensions;
using BaseLib.Patches.Localization;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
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
    private bool _resolving;

    public override bool ShouldScaleInMultiplayer => false;
    public override string CustomPackedIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PowerImagePath();
    public override string CustomBigIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigPowerImagePath();

    /// <summary>
    /// P2: el tooltip imprime la Vida con la que te levantás. <c>GutsPower.Floor</c> ya recorre los
    /// <c>IGutsFloorBooster</c> del jugador (el Reactor devuelve 10). El precio de la transformación
    /// puede dejar una Vida máxima menor: el piso mostrado también respeta ese límite.
    /// Sobre el modelo canónico <c>Owner</c> lanza <c>CanonicalModelException</c>: ahí se imprime la
    /// constante del diseño.
    /// </summary>
    public void AddDumbVariablesToPowerDescription(LocString description) =>
        description.Add(new DynamicVar("Floor", IsMutable
            ? Math.Min(Floor, Guardian.MaxHpAfterRise(Owner))
            : ManaReactorCore.GutsFloor));

    public override decimal ModifyHpLostAfterOstyLate(
        Creature target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource)
    {
        if (dealer?.HasPower<ThreatToHumanityPower>() != true) return amount;
        return base.ModifyHpLostAfterOstyLate(target, amount, props, dealer, cardSource);
    }

    public override async Task AfterModifyingHpLostAfterOsty()
    {
        await base.AfterModifyingHpLostAfterOsty();
        // Resolución, nunca preview: el Guts compartido evita la muerte pero no aumenta la Vida
        // cuando ya estaba debajo del piso. P2 completa ese piso sin convertirlo en una curación.
        var floor = Math.Min(Floor, Owner.MaxHp);
        if (Owner.CurrentHp > 0 && Owner.CurrentHp < floor)
            await CreatureCmd.SetCurrentHp(Owner, floor);
    }

    public override async Task AfterDamageReceived(
        PlayerChoiceContext choiceContext, Creature target, DamageResult result, ValueProp props,
        Creature? dealer, CardModel? cardSource)
    {
        // LoseMaxHp puede causar daño durante Rise. El Guts todavía está instalado hasta que
        // termina base.AfterDamageReceived: ese daño anidado no debe repetir la transformación.
        if (_resolving) return;
        _resolving = true;
        try
        {
            await base.AfterDamageReceived(choiceContext, target, result, props, dealer, cardSource);
        }
        finally
        {
            _resolving = false;
        }
    }

    protected override Task OnTriggered(PlayerChoiceContext choiceContext) =>
        Guardian.Rise(choiceContext, Owner, null);
}
