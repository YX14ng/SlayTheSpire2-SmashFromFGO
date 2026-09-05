using FGOCore.FGOCoreCode.Cleanse;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace UOlgaMarieBeast.UOlgaMarieBeastCode.Powers;

/// <summary>
/// Expuesta (暴露) — el ÚNICO marcador visible de exposición (parche 34). Su presencia = «perdiste
/// Vida este turno»; el contador = golpes que te quitaron Vida (tope visible 3, el cupo del Reactor).
/// Se limpia al EMPEZAR el turno ENEMIGO (patrón FormPower.BlockedHitsThisTurn): los golpes ocurren en
/// la volea enemiga N, tus cartas la leen en tu turno N+1 y los cierres de turno («al final de tu
/// turno, si estás Expuesta») todavía la ven. Limpiarla al empezar tu turno dejaba a todas las
/// lectoras leyendo 0 (objeción bloqueante del panel). Es recurso (no lo limpian los cleanse).
/// </summary>
public sealed class ExposedPower : OlgaPower, IResourcePower
{
    public const int DisplayCap = 3;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override bool ShouldScaleInMultiplayer => false;

    public static async Task Bump(PlayerChoiceContext context, Creature owner, CardModel? source)
    {
        var power = owner.GetPower<ExposedPower>();
        if (power == null)
        {
            await PowerCmd.Apply<ExposedPower>(context, owner, 1m, owner, source);
            return;
        }
        if (power.Amount >= DisplayCap) return;
        await PowerCmd.ModifyAmount(context, power, 1m, owner, source);
    }

    public override async Task BeforeSideTurnStart(
        PlayerChoiceContext context, CombatSide side,
        IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (side == CombatSide.Enemy) await PowerCmd.Remove(this);
    }
}
