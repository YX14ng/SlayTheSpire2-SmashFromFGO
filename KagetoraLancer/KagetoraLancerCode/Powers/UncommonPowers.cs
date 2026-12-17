using KagetoraLancer.KagetoraLancerCode.Doctrine;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace KagetoraLancer.KagetoraLancerCode.Powers;

public sealed class BulletCurtainPower : KagetoraPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;
    public override bool ShouldScaleInMultiplayer => false;

    public override async Task AfterDamageReceived(PlayerChoiceContext context, Creature target,
        DamageResult result, ValueProp props, Creature? dealer, CardModel? cardSource)
    {
        if (target != Owner || dealer == null || dealer.Side == Owner.Side ||
            !props.IsPoweredAttack() || result.UnblockedDamage > 0) return;
        await CritStars.Gain(context, Owner, (int)Amount, null);
        await PowerCmd.Remove(this);
    }

    public override async Task BeforeSideTurnStart(
        PlayerChoiceContext context, CombatSide side,
        IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (participants.Contains(Owner)) await PowerCmd.Remove(this);
    }
}

public sealed class SereneCounterPower : KagetoraPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;
    public override bool ShouldScaleInMultiplayer => false;

    public override async Task AfterDamageReceived(PlayerChoiceContext context, Creature target,
        DamageResult result, ValueProp props, Creature? dealer, CardModel? cardSource)
    {
        if (target != Owner || dealer == null || dealer.Side == Owner.Side || !props.IsPoweredAttack()) return;
        await CreatureCmdCompatibility.Damage(context, dealer, Amount,
            ValueProp.Unblockable | ValueProp.Unpowered, Owner, null, null);
        await PowerCmd.Remove(this);
    }

    public override async Task BeforeSideTurnStart(
        PlayerChoiceContext context, CombatSide side,
        IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (participants.Contains(Owner)) await PowerCmd.Remove(this);
    }
}

public sealed class FearlessChestPower : KagetoraPower, IDoctrineAdvanceListener
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;
    public override bool ShouldScaleInMultiplayer => false;

    public async Task AfterDoctrineAdvance(PlayerChoiceContext context, DoctrineAdvance result)
    {
        if (!result.Advanced || result.Attempted != Precept.Chest) return;
        Flash();
        await CreatureCmd.GainBlock(Owner, Amount, ValueProp.Unpowered, null);
    }
}

public sealed class JustPathPower : KagetoraPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;
    public override bool ShouldScaleInMultiplayer => false;

    public override async Task BeforeSideTurnEnd(
        PlayerChoiceContext context, CombatSide side, IEnumerable<Creature> participants)
    {
        // `?? 0` obligatorio: `null < 2` es FALSE en C# (toda comparación relacional levantada con
        // null lo es), así que sin DoctrinePower este power NO retornaba y regalaba el Bloqueo sin
        // condición — el mismo error de razonamiento que KagetoraUsages.WasUsed, con signo opuesto.
        if (!participants.Contains(Owner) || (Owner.GetPower<DoctrinePower>()?.AdvancesThisTurn ?? 0) < 2) return;
        Flash();
        await CreatureCmd.GainBlock(Owner, Amount, ValueProp.Unpowered, null);
    }
}

public sealed class RidingPower : KagetoraPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;
    public override bool ShouldScaleInMultiplayer => false;

    public override async Task AfterCardPlayed(PlayerChoiceContext context, CardPlay cardPlay)
    {
        if (KagetoraUsages.WasUsed(Owner, KagetoraUsage.Riding) ||
            cardPlay.Card.Owner?.Creature != Owner ||
            cardPlay.Card is not ICommandTyped { CommandType: CommandType.Quick, IsNoblePhantasm: false }) return;
        await KagetoraUsages.Mark(context, Owner, KagetoraUsage.Riding, cardPlay.Card);
        Flash();
        await CritStars.Gain(context, Owner, (int)Amount, cardPlay.Card);
    }
}

public sealed class GeneralsDoctrinePower : KagetoraPower, IDoctrineAdvanceListener
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;
    public override bool ShouldScaleInMultiplayer => false;

    public async Task AfterDoctrineAdvance(PlayerChoiceContext context, DoctrineAdvance result)
    {
        if (KagetoraUsages.WasUsed(Owner, KagetoraUsage.GeneralsDoctrine) ||
            result.Advanced || result.Attempted == Precept.None) return;
        await KagetoraUsages.Mark(
            context, Owner, KagetoraUsage.GeneralsDoctrine, result.CardPlay.Card);
        Flash();
        await CreatureCmd.GainBlock(Owner, Amount, ValueProp.Unpowered, null);
    }
}

/// <summary>
/// Divinidad C→A: el primer impacto de <b>UN</b> Ataque por turno recibe +<c>Amount</c>
/// (+<see cref="KenshinBonus"/> más como Kenshin).
///
/// <para><b>Cap P-5 / §14.1-2:</b> este power se re-arma por <c>CardPlay</c>, así que sin tope
/// bonificaba el primer impacto de CADA Ataque — con 4-5 Ataques en el turno de pico eso son +15/+25
/// que la auditoría de §14 no contaba, y el texto de la carta («UN Ataque por turno») sería falso.
/// El flag por turno es <c>KagetoraUsage.Divinity</c>, visible en el mask de
/// <c>KagetoraUsagePower</c> (§16.3).</para>
///
/// <para><b>Reparto de estado, deliberado:</b> el bit POR TURNO es visible y se resetea con el mask;
/// <c>_active</c> / <c>_usedHit</c> siguen siendo privados porque son ligaduras de <c>CardPlay</c> —
/// deciden QUÉ impacto de esta jugada es el primero — y <c>ModifyDamageAdditiveFgo</c> corre varias
/// veces por preview, así que tiene que quedar puro (DECISIONS:83-84, excepción documentada en
/// §11.3). Leer el bit acá es puro; MARCARLO va en <see cref="AfterDamageGiven"/>, que sólo corre
/// sobre daño real.</para>
/// </summary>
public sealed class DivinityPower : KagetoraPower
{
    public const int KenshinBonus = 2;

    private CardPlay? _active;
    private bool _usedHit;
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;
    public override bool ShouldScaleInMultiplayer => false;

    private decimal Bonus => Amount + (Owner.HasPower<KenshinFormPower>() ? KenshinBonus : 0m);

    public override Task BeforeCardPlayed(CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner?.Creature == Owner && cardPlay.Card.Type == CardType.Attack &&
            !KagetoraUsages.WasUsed(Owner, KagetoraUsage.Divinity))
        {
            _active = cardPlay;
            _usedHit = false;
        }
        return Task.CompletedTask;
    }

    public override decimal ModifyDamageAdditiveFgo(Creature? target, decimal amount, ValueProp props,
        Creature? dealer, CardModel? cardSource, CardPlay? cardPlay)
    {
        if (dealer != Owner || cardSource?.Type != CardType.Attack || !props.IsPoweredAttack()) return 0m;
        // Antes de la ligadura de jugada: si el turno ya gastó su Ataque bonificado, no hay bonus ni
        // en el daño real ni en el preview. Que el preview mienta es un bug de UI, no una licencia.
        if (KagetoraUsages.WasUsed(Owner, KagetoraUsage.Divinity)) return 0m;
        if (_active == null) return Bonus;
        if (_usedHit || _active.Card != cardSource || (cardPlay != null && cardPlay != _active)) return 0m;
        return Bonus;
    }

    public override async Task AfterDamageGiven(PlayerChoiceContext choiceContext, Creature? dealer,
        DamageResult result, ValueProp props, Creature target, CardModel? cardSource)
    {
        if (_usedHit || _active == null || dealer != Owner || _active.Card != cardSource ||
            !props.IsPoweredAttack()) return;
        _usedHit = true;
        // El bit se enciende recién cuando el bonus se COBRÓ de verdad: un Ataque que no llega a
        // pegar (esquiva, muerte previa, 0 impactos) no debería quemar la Divinidad del turno.
        await KagetoraUsages.Mark(choiceContext, Owner, KagetoraUsage.Divinity, cardSource);
    }

    public override Task AfterCardPlayed(PlayerChoiceContext context, CardPlay cardPlay)
    {
        if (_active == cardPlay) { _active = null; _usedHit = false; }
        return Task.CompletedTask;
    }
}
