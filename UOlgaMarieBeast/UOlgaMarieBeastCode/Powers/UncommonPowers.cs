using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Extensions;

namespace UOlgaMarieBeast.UOlgaMarieBeastCode.Powers;

/// <summary>
/// Reglas compartidas por los Poderes de las poco comunes (§12.2). El modo disminuido de los
/// Poderes *Mal es una RESTA fija: el doc imprime «Mal: 20 (Protectora 10)» y «Mal: 30
/// (Protectora 20)» para las dos cartas Mal de este lote, así que la mejora conserva la brecha.
/// </summary>
internal static class UncommonPowerRules
{
    /// <summary>Cuánto pierde un Poder *Mal de este lote al rendir como Protectora.</summary>
    public const int MalPenalty = 10;

    public static bool IsGuardian(Creature owner) => owner.HasPower<GuardianFormPower>();

    /// <summary>Valor efectivo de un Poder *Mal: el impreso como Bestia, disminuido como Protectora.</summary>
    public static int Diminished(Creature owner, decimal printed) =>
        Math.Max(0, (int)printed - (IsGuardian(owner) ? MalPenalty : 0));
}

/// <summary>
/// Desdén Absoluto (§12.2 #1) — Poder *Mal. Al final de TU turno, si estás *Expuesta y te quedaste
/// sin Bloqueo, cobrás !Amount! de Carga NP (como Protectora, <see cref="UncommonPowerRules.MalPenalty"/>
/// menos). Las dos condiciones son la tesis del personaje: te dejaste pegar y no lo tapaste.
/// El cierre va en <c>AfterSideTurnEnd</c> con <c>participants.Contains(Owner)</c> (precedente
/// <see cref="BacklightPower"/>): ahí el marcador Expuesta todavía está en juego, porque se limpia
/// al empezar el turno ENEMIGO.
/// </summary>
public sealed class UtterDisdainPower : OlgaPower, IMalPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override bool ShouldScaleInMultiplayer => false;

    private int Effective => UncommonPowerRules.Diminished(Owner, Amount);

    public override async Task AfterSideTurnEnd(
        PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (!participants.Contains(Owner) || Owner.IsDead) return;
        if (!OlgaExposure.LostHpThisTurn(Owner) || Owner.Block > 0) return;
        if (Effective <= 0) return;
        Flash();
        await NpCharge.Gain(choiceContext, Owner, Effective, null);
    }
}

/// <summary>
/// ¡Nuevo Récord! (§12.2 #2) — Poder *Mal. Al inicio de tu turno, si el banco de Estrellas Críticas
/// llegó al precio de un crítico (<see cref="CritStarsPower.CritCost"/>), cobrás !Amount! de Carga NP
/// (como Protectora, <see cref="UncommonPowerRules.MalPenalty"/> menos). NO gasta estrellas: es un
/// gatillo de lectura, no un conversor (parche 43, gatillo no-Mordred).
/// </summary>
public sealed class NewRecordPower : OlgaPower, IMalPower
{
    public const int StarThreshold = CritStarsPower.CritCost;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override bool ShouldScaleInMultiplayer => false;

    private int Effective => UncommonPowerRules.Diminished(Owner, Amount);

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext context, Player player)
    {
        if (Owner.Player is not { } owner || player != owner || Owner.IsDead) return;
        if (CritStars.Of(Owner) < StarThreshold || Effective <= 0) return;
        Flash();
        await NpCharge.Gain(context, Owner, Effective, null);
    }
}

/// <summary>
/// Manipulación Estelar (§12.2 #3) — la válvula pasiva sin condiciones: +!Amount! de Carga NP al
/// inicio de tu turno. La versión mejorada de la carta enciende además <see cref="Stars"/>
/// (patrón <see cref="DelegatedAuthorityPower.GrantsStars"/>: el rider vive en el power, el texto
/// mejorado en la carta).
/// </summary>
public sealed class StellarManipulationPower : OlgaPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override bool ShouldScaleInMultiplayer => false;

    /// <summary>Estrellas Críticas por turno que agrega la versión mejorada (acumulables).</summary>
    public int Stars { get; set; }

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext context, Player player)
    {
        if (Owner.Player is not { } owner || player != owner || Owner.IsDead) return;
        Flash();
        if (Amount > 0) await NpCharge.Gain(context, Owner, (int)Amount, null);
        if (Stars > 0) await CritStars.Gain(context, Owner, Stars, null);
    }
}

/// <summary>
/// Protocolo de Emergencia (§12.2 #4) — la primera vez que perdés Vida cada turno, !Amount! de
/// Bloqueo. Lee el EVENTO (daño que pasó el Bloqueo), no el marcador Expuesta, y respeta el candado
/// de 驚天動地: la Vida imparable que vos misma pagás no factura
/// (<see cref="OlgaExposure.IsPayingUnstoppable"/>). El bit de turno propio vive en
/// <see cref="OlgaTurnBits.EmergencyProtocolFired"/>; como el estado de turno de FGOCore se limpia al
/// empezar TU turno, «cada turno» cubre la volea enemiga y el turno tuyo que le sigue.
/// </summary>
public sealed class EmergencyProtocolPower : OlgaPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override bool ShouldScaleInMultiplayer => false;

    public override async Task AfterDamageReceived(
        PlayerChoiceContext choiceContext, Creature target, DamageResult result, ValueProp props,
        Creature? dealer, CardModel? cardSource)
    {
        if (target != Owner || Owner.IsDead || Amount <= 0) return;
        if (result.UnblockedDamage < 1) return;
        if (OlgaExposure.IsPayingUnstoppable(Owner)) return;
        if (FgoCombatState.GetTurn(Owner, OlgaTurnBits.EmergencyProtocolFired) == 1) return;

        await FgoCombatState.SetTurn(choiceContext, Owner, OlgaTurnBits.EmergencyProtocolFired, 1, cardSource);
        Flash();
        await CreatureCmd.GainBlock(Owner, Amount, ValueProp.Unpowered, null);
    }
}

/// <summary>
/// Zona de Exclusión (§12.2 #5) — válvula anti-lente: cuando un Ataque enemigo llega y NO te quita
/// Vida (lo comió el Bloqueo entero), +!Amount! Estrellas Críticas, máximo
/// <see cref="MaxProcsPerTurn"/> por turno (<see cref="OlgaTurnBits.ExclusionZoneProcs"/>, ancho 2).
/// Sólo Ataques ajenos con daño real: un golpe de 0 o tu propio daño no cuentan.
/// </summary>
public sealed class ExclusionZonePower : OlgaPower
{
    public const int MaxProcsPerTurn = 2;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override bool ShouldScaleInMultiplayer => false;

    public override async Task AfterDamageReceived(
        PlayerChoiceContext choiceContext, Creature target, DamageResult result, ValueProp props,
        Creature? dealer, CardModel? cardSource)
    {
        if (target != Owner || Owner.IsDead || Amount <= 0) return;
        if (dealer == null || dealer == Owner || !props.IsPoweredAttack()) return;
        if (result.TotalDamage <= 0 || !result.WasFullyBlocked) return;
        if (FgoCombatState.GetTurn(
                Owner, OlgaTurnBits.ExclusionZoneProcs, OlgaTurnBits.ExclusionZoneProcsWidth)
            >= MaxProcsPerTurn) return;

        await FgoCombatState.IncrementTurn(
            choiceContext, Owner, OlgaTurnBits.ExclusionZoneProcs, MaxProcsPerTurn, cardSource,
            OlgaTurnBits.ExclusionZoneProcsWidth);
        Flash();
        await CritStars.Gain(choiceContext, Owner, (int)Amount, null);
    }
}

/// <summary>
/// Puesto de la Protectora (§12.2 #23) — al final de TU turno, !Amount! de Bloqueo; como
/// *Protectora, <see cref="GuardianBlock"/> en su lugar (rider F3 de §16.4). NO es un Poder *Mal:
/// sobrevive a levantarse y ahí es cuando rinde de más, por eso guarda los dos valores.
/// </summary>
public sealed class SentinelsPostPower : OlgaPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override bool ShouldScaleInMultiplayer => false;

    /// <summary>Bloqueo que rinde como Protectora (lo hornea la carta al aplicarse, acumulable).</summary>
    public int GuardianBlock { get; set; }

    private int Effective => UncommonPowerRules.IsGuardian(Owner) ? GuardianBlock : (int)Amount;

    public override async Task AfterSideTurnEnd(
        PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (!participants.Contains(Owner) || Owner.IsDead || Effective <= 0) return;
        Flash();
        await CreatureCmd.GainBlock(Owner, Effective, ValueProp.Unpowered, null);
    }
}
