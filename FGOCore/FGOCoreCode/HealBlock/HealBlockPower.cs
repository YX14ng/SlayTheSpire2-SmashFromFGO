using BaseLib.Hooks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace FGOCore.FGOCoreCode.HealBlock;

/// <summary>
/// Bloqueo de Curación compartido (HP回復不能 / 治疗无效). Mientras dure, el dueño no recupera Vida:
/// multiplica por 0 toda curación que le llegue vía el hook <see cref="IHealAmountModifier"/> de
/// BaseLib (que itera TODOS los listeners de la run, de ahí el filtro por dueño). El contador son
/// turnos y baja 1 al cerrar el turno enemigo, igual que Vulnerable/Intangible vanilla.
/// </summary>
public sealed class HealBlockPower : FGOCorePower, IHealAmountModifier
{
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override bool ShouldScaleInMultiplayer => false;

    public decimal ModifyHealMultiplicative(Creature creature, decimal amount) =>
        creature == Owner && Amount > 0 ? 0m : 1m;

    public override async Task AfterSideTurnEnd(
        PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side == CombatSide.Enemy)
        {
            await PowerCmd.Decrement(this);
        }
    }
}

/// <summary>Punto de entrada único para aplicar Bloqueo de Curación por turnos.</summary>
public static class HealBlock
{
    public static int Of(Creature creature) => (int)creature.GetPowerAmount<HealBlockPower>();

    public static async Task Apply(
        PlayerChoiceContext context,
        Creature target,
        int turns,
        Creature? applier = null,
        CardModel? source = null)
    {
        if (turns <= 0) return;
        await PowerCmd.Apply<HealBlockPower>(context, target, turns, applier ?? target, source);
    }
}
