using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace FGOCore.FGOCoreCode.Invincible;

/// <summary>
/// Invencible compartido (無敵 / 无敌). Anula POR COMPLETO los próximos N impactos de Ataque enemigo:
/// tope de daño 0 ANTES de que se gaste el Bloqueo (patrón Intangible vanilla / Anti-Purga de
/// Artoria). Se distingue de <see cref="Evasion.EvasionPower"/>, que sólo evita el impacto que
/// llegaría a la Vida después de Bloqueo y Buffer. Cada impacto anulado consume 1 carga; el daño
/// propio y el ambiental pasan de largo. Tope global <see cref="MaxStacks"/>.
/// Quirk heredado del motor (CreatureCmd): un impacto capado a 0 sólo cuenta como
/// <c>WasFullyBlocked</c> si el objetivo tenía Bloqueo; por eso el consumo se decide con el mismo
/// predicado que el tope, no con el resultado.
/// </summary>
public sealed class InvinciblePower : FGOCorePower
{
    public const int MaxStacks = 3;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override bool ShouldScaleInMultiplayer => false;

    private bool _isClamping;

    private bool Covers(Creature? target, ValueProp props, Creature? dealer) =>
        target == Owner && dealer?.Monster != null && props.IsPoweredAttack() && Amount > 0;

    public override decimal ModifyDamageCapFgo(
        Creature? target, ValueProp props, Creature? dealer, CardModel? cardSource, CardPlay? cardPlay) =>
        Covers(target, props, dealer) ? 0m : decimal.MaxValue;

    public override Task AfterModifyingDamageAmount(CardModel? cardSource)
    {
        Flash();
        return Task.CompletedTask;
    }

    public override async Task AfterDamageReceived(
        PlayerChoiceContext choiceContext,
        Creature target,
        DamageResult result,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource)
    {
        if (!Covers(target, props, dealer)) return;
        await PowerCmd.Decrement(this);
    }

    public override async Task AfterPowerAmountChanged(
        PlayerChoiceContext choiceContext,
        PowerModel power,
        decimal amount,
        Creature? applier,
        CardModel? cardSource)
    {
        await base.AfterPowerAmountChanged(choiceContext, power, amount, applier, cardSource);
        if (power != this || _isClamping || Amount <= MaxStacks) return;

        // try/finally (patrón CritStarsPower/EvasionPower): una excepción de un listener ajeno
        // dejaría el guard clavado y desactivaría el tope el resto del combate.
        _isClamping = true;
        try
        {
            await PowerCmd.ModifyAmount(
                choiceContext, this, MaxStacks - Amount, applier ?? Owner, cardSource);
        }
        finally
        {
            _isClamping = false;
        }
    }
}

/// <summary>Punto de entrada único para otorgar Invencible respetando el tope global.</summary>
public static class Invincible
{
    public static int Of(Creature creature) => (int)creature.GetPowerAmount<InvinciblePower>();

    public static Task Grant(Creature creature, int amount, CardModel? source = null) =>
        Grant(new BlockingPlayerChoiceContext(), creature, amount, source);

    public static async Task Grant(
        PlayerChoiceContext context,
        Creature creature,
        int amount,
        CardModel? source = null)
    {
        if (amount <= 0) return;
        var room = InvinciblePower.MaxStacks - Of(creature);
        if (room <= 0) return;
        await PowerCmd.Apply<InvinciblePower>(
            context, creature, Math.Min(amount, room), creature, source);
    }
}
