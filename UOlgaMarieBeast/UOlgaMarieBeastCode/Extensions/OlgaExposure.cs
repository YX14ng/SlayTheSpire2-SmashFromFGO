using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Powers;

namespace UOlgaMarieBeast.UOlgaMarieBeastCode.Extensions;

/// <summary>
/// ÚNICO punto de registro de la exposición (parche 34 del panel): «perdiste Vida este turno», el
/// contador visible <see cref="ExposedPower"/> y el cobro del Reactor de Maná pasan por acá. Así el
/// candado de 驚天動地 (la Vida imparable pagada no factura en NINGÚN lector) es un solo <c>if</c>.
/// Lecturas puras (preview-safe); las mutaciones van por <see cref="FgoCombatState"/> y PowerCmd.
/// </summary>
public static class OlgaExposure
{
    public const int StarterNpPerHit = 10;
    public const int StarterCapPerTurn = 3;

    /// <summary>«Perdiste Vida este turno» = el marcador Expuesta está presente (se limpia al empezar
    /// el turno enemigo, no el tuyo: ver <see cref="ExposedPower"/>).</summary>
    public static bool LostHpThisTurn(Creature owner) => owner.HasPower<ExposedPower>();

    /// <summary>
    /// CONTADOR de exposición (P3): golpes que te quitaron Vida desde tu último cierre de turno,
    /// 0-3 (<see cref="ExposedPower.DisplayCap"/>, el mismo cupo que cobra el Reactor). Lectura pura.
    /// </summary>
    public static int Exposures(Creature owner) =>
        Math.Clamp((int)owner.GetPowerAmount<ExposedPower>(), 0, ExposedPower.DisplayCap);

    public static int StarterProcs(Creature owner) =>
        FgoCombatState.GetTurn(owner, OlgaTurnBits.StarterProcs, OlgaTurnBits.StarterProcsWidth);

    public static bool IsPayingUnstoppable(Creature owner) =>
        FgoCombatState.GetTurn(owner, OlgaTurnBits.PayingUnstoppable) == 1;

    /// <summary>
    /// Registra una pérdida de Vida real de cualquier origen (Ataque, veneno, quemadura…). Devuelve
    /// <c>true</c> si fue la primera del turno. Ignora el pago imparable.
    /// </summary>
    public static async Task<bool> RegisterHpLoss(
        PlayerChoiceContext context, Creature owner, CardModel? source)
    {
        if (IsPayingUnstoppable(owner)) return false;
        var first = !LostHpThisTurn(owner);
        await ExposedPower.Bump(context, owner, source);
        return first;
    }

    /// <summary>
    /// Cobra un golpe para el Reactor de Maná (+10 Carga NP) si queda cupo. Devuelve el ordinal del
    /// proc (1-3) o 0 si no cobró.
    /// </summary>
    public static async Task<int> TryChargeStarter(
        PlayerChoiceContext context, Creature owner, CardModel? source)
    {
        if (IsPayingUnstoppable(owner)) return 0;
        if (StarterProcs(owner) >= StarterCapPerTurn) return 0;
        var ordinal = await FgoCombatState.IncrementTurn(
            context, owner, OlgaTurnBits.StarterProcs, StarterCapPerTurn, source,
            OlgaTurnBits.StarterProcsWidth);
        await NpCharge.Gain(context, owner, StarterNpPerHit, source);
        return ordinal;
    }
}
