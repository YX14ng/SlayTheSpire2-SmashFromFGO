using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace UOlgaMarieBeast.UOlgaMarieBeastCode.Powers;

/// <summary>
/// Contraluz EX (逆光) — la ventana dramática al levantarse: tus cartas Buster (NP incluido) pegan
/// +<see cref="BonusPerHit"/> por impacto durante N turnos (contador). Lectura pura en el hook de
/// daño; baja 1 al terminar tu turno.
/// </summary>
public sealed class BacklightPower : OlgaPower
{
    public const int BonusPerHit = 2;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override bool ShouldScaleInMultiplayer => false;

    public override decimal ModifyDamageAdditiveFgo(
        Creature? target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource, CardPlay? cardPlay)
    {
        if (dealer != Owner || Amount <= 0 || !props.IsPoweredAttack()) return 0m;
        return cardSource is ICommandTyped { CommandType: CommandType.Buster } ? BonusPerHit : 0m;
    }

    public override async Task AfterSideTurnEnd(
        PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (participants.Contains(Owner)) await PowerCmd.Decrement(this);
    }
}
