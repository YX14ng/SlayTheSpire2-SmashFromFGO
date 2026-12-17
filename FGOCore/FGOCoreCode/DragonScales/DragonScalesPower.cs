using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace FGOCore.FGOCoreCode.DragonScales;

/// <summary>
/// Sangre de Dragón / Dragonblood (龙血护甲) — Siegfried's scales. Reduces EACH
/// incoming attack by this power's amount, applied AFTER Block and BEFORE Guts. It is
/// per-hit damage reduction, NOT Block: it is never spent and persists between turns
/// (it is his skin). A hit may be reduced all the way to 0 — that is fine, but the
/// armour then worked "for free" (the Linden Leaf relic only refunds NP on a reduced
/// hit that still deals ≥1, enforced relic-side, P2).
///
/// The "first reaching hit each turn bypasses one scale" weakness lives in the relic
/// (the Linden leaf), surfaced here via <see cref="IDragonScalePiercer"/> so FGOCore
/// never references the character mod. The remaining scales still reduce that hit.
/// Only real attacks are reduced
/// (<see cref="ValuePropExtensions.IsPoweredAttack"/> — Curse, Poison and HP-cost
/// self-damage are not "golpes" and pass through).
///
/// The ModifyHpLost* hooks return the ABSOLUTE resulting amount (not a delta).
/// </summary>
public sealed class DragonScalesPower : FGOCorePower, IBeforeOsty
{
    private const int ScalesBypassedByPierce = 1;

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    // Personal defensive layer — like Block, it does NOT scale with player count.
    public override bool ShouldScaleInMultiplayer => false;

    public override decimal ModifyHpLostBeforeOsty(Creature target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource)
    {
        if (target != Owner) return amount;
        // Fully blocked / nothing got through: the scales have nothing to absorb and the
        // hit never "reaches" you, so it must not consume the Linden-leaf pierce.
        if (amount <= 0m) return amount;
        // Only blows (powered attacks). Curse/Poison/HP-cost are Unpowered and ignore the scales.
        if (!props.IsPoweredAttack()) return amount;

        // Whole-turn suppression (Espalda Expuesta): the scales reduce nothing this turn.
        if (IsSuppressed()) return amount;

        decimal reduction = base.Amount;
        if (ShouldPierce(props, dealer))
        {
            // Espalda expuesta: la primera acometida sólo encuentra un punto débil. El resto de
            // la armadura sigue funcionando, de modo que cada acumulación conserva valor.
            reduction = System.Math.Max(0m, reduction - ScalesBypassedByPierce);
        }

        // Sin Flash() acá: ModifyHpLost* debe ser una lectura pura porque los previews también
        // lo evalúan. El feedback visual se dispara en AfterModifyingHpLostBeforeOsty, que el
        // motor sólo llama en el camino real cuando este modificador cambió el daño entero.
        return System.Math.Max(amount - reduction, 0m);
    }

    public override Task AfterModifyingHpLostBeforeOsty()
    {
        Flash();
        return Task.CompletedTask;
    }

    // Pure read (preview-safe): any ISdDSuppressor power on the owner disables all reduction this turn.
    private bool IsSuppressed()
    {
        foreach (var p in Owner.GetPowerInstances<PowerModel>())
        {
            if (p is ISdDSuppressor suppressor && suppressor.SuppressScales) return true;
        }
        return false;
    }

    private bool ShouldPierce(ValueProp props, Creature? dealer)
    {
        var relics = Owner.Player?.Relics;
        if (relics == null) return false;
        foreach (var relic in relics)
        {
            if (relic is IDragonScalePiercer piercer && piercer.ShouldPierceScales(props, dealer)) return true;
        }
        return false;
    }
}
