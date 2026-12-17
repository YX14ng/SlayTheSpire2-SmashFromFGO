using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using FGOCore.FGOCoreCode.Cleanse;
using OberonPretender.OberonPretenderCode.Powers.Forms;

namespace OberonPretender.OberonPretenderCode.Powers;

/// <summary>
/// El Fin de los Sueños (Ending of Dreams EX) -- DESIGN-OBERON 6.4, la apoteosis clímax (S3): este
/// turno tus Ataques hacen +50% (×1.5) y tu PRÓXIMA carta-NP hace ×2; al final del turno perdés TODOS
/// tus Poderes positivos y NO robás cartas el próximo turno (caés en el Sueño Eterno). Tasa 500%, el
/// demérito es irrenunciable.
///
/// - El ×1.5 a todo Ataque + ×2 a el primer Noble Phantasm viven en
///   <see cref="ModifyDamageMultiplicative"/> (los multiplicadores de StS componen: ×1.5×2 = ×3 sobre
///   la NP); se consume el bono cuando se juega ese NP
///   (<see cref="AfterCardPlayed"/>).
/// - En <see cref="AfterTurnEnd"/> instala <see cref="NoDrawNextTurnPower"/> y se quita TODOS los Buff
///   positivos (incluido este power). Las FORMAS (<see cref="FormPower"/>) se conservan: son identidad/
///   visual, no un "Poder positivo" del kit, y Vortigern es permanente.
/// </summary>
public sealed class EndingOfDreamsPower : OberonPower
{
    public const decimal AttackMultiplier = 1.5m;

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override bool ShouldScaleInMultiplayer => false;

    public override decimal ModifyDamageMultiplicativeFgo(Creature? target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource, CardPlay? cardPlay)
    {
        if (dealer != Owner || !props.IsPoweredAttack()) return 1m;
        var mult = AttackMultiplier;
        if (Amount < 2m && cardSource is ICommandTyped { IsNoblePhantasm: true }) mult *= 2m;
        return mult;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext context, CardPlay cardPlay)
    {
        if (NpCharge.WasPlayCancelled(cardPlay)) return;
        if (Amount < 2m && cardPlay.Card is ICommandTyped { IsNoblePhantasm: true } && cardPlay.Card.Owner?.Creature == Owner)
        {
            await PowerCmd.ModifyAmount(context, this, 2m - Amount, Owner, cardPlay.Card, silent: true);
        }
    }

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (!participants.Contains(Owner) || Owner.IsDead) return;
        Flash();

        // El Sueño Eterno: no robás el próximo turno.
        await PowerCmd.Apply<NoDrawNextTurnPower>(choiceContext, Owner, 1m, Owner, null);

        // Perdés todos los Poderes positivos. Cleanse.RemoveBuffs preserva las formas (FormPower) y los
        // RECURSOS (IResourcePower: NP/Estrellas/Sobrecarga), que antes el strip por TypeForCurrentAmount
        // == Buff nukeaba por error (NpChargePower/CritStarsPower/OverchargeBlessingPower son Buff-type).
        await Cleanse.RemoveBuffs(Owner);
    }
}

/// <summary>
/// El Sueño Eterno se aplica al final del turno de su dueño. Impide su siguiente robo inicial
/// y se consume cuando termina ese robo, incluso si se trata de un turno extra.
/// </summary>
public sealed class NoDrawNextTurnPower : OberonPower
{
    public override PowerType Type => PowerType.Debuff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override bool ShouldScaleInMultiplayer => false;

    public override bool ShouldDraw(Player player, bool fromHandDraw) =>
        player != Owner.Player || !fromHandDraw;

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner.Player || Owner.IsDead) return;
        Flash();
        await PowerCmd.Remove(this);
    }
}
