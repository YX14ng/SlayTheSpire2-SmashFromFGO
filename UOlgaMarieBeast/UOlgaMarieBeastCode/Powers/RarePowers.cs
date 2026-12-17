using BaseLib.Patches.Localization;
using FGOCore.FGOCoreCode.Cleanse;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Extensions;

namespace UOlgaMarieBeast.UOlgaMarieBeastCode.Powers;

/// <summary>
/// Autoridad Delegada (rara, ex «Ultra Manifiesto» — balance 15): tus Decretos pegan +!Amount!.
/// Mejorada: además, al jugar un Decreto ganás 10 Estrellas de Crítico (<see cref="StarsOnDecree"/>).
/// El Decreto lo lee al computar su daño (cap +15 interno, Lote 2).
/// </summary>
public sealed class DelegatedAuthorityPower : OlgaPower, IAddDumbVariablesToPowerDescription
{
    public const int StarsOnDecree = 10;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override bool ShouldScaleInMultiplayer => false;

    /// <summary>La versión mejorada de la carta activa el rider de estrellas.</summary>
    public bool GrantsStars { get; set; }

    public void AddDumbVariablesToPowerDescription(LocString description)
    {
        var extra = new LocString("powers", Id.Entry + ".upgradeDescription");
        extra.Add("Stars", StarsOnDecree);
        description.Add("UpgradeEffect", IsMutable && GrantsStars ? extra.GetFormattedText() : "");
    }
}

/// <summary>
/// Cansancio de Sin Precedentes EX — el demérito de la rara #1: el próximo turno robás
/// <see cref="PowerModel.Amount"/> cartas menos y el marcador se va solo. Va por
/// <c>ModifyHandDraw</c> ABSOLUTO (<c>max(0, count − Amount)</c>, patrón <c>MindRotPower</c>): un
/// robo negativo rompería la mano inicial. Se quita en <c>AfterPlayerTurnStart</c>, que corre DESPUÉS
/// del robo del turno (<c>CombatManager.StartPlayerTurn</c>: robo → hook), así que el descuento se
/// cobra exactamente una vez.
/// </summary>
public sealed class UnparalleledFatiguePower : OlgaPower
{
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override bool ShouldScaleInMultiplayer => false;

    public override decimal ModifyHandDraw(Player player, decimal count) =>
        player != Owner.Player ? count : Math.Max(0m, count - Amount);

    public override Task AfterModifyingHandDraw()
    {
        Flash();
        return Task.CompletedTask;
    }

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext context, Player player)
    {
        if (Owner.Player is not { } owner || player != owner) return;
        await PowerCmd.Remove(this);
    }
}

/// <summary>
/// Regente del Planeta (統治此星者) — Poder *Mal. Al inicio de tu turno +<see cref="PowerModel.Amount"/>
/// Estrellas Críticas; además tu PRIMER Crítico del turno pega +<see cref="MalCritBonus"/> al daño
/// base, ANTES del ×1,5 (así lo cuenta §18.3). Como Protectora el rider al Crítico desaparece y
/// quedan sólo las estrellas (parche 35: el número impreso ya es el de tu forma).
///
/// <para>Doble candado, patrón <c>DivinityPower</c> de Kagetora: el bit de turno
/// <see cref="OlgaTurnBits.RulerCritSpent"/> limita a UN crítico por turno y la ligadura al
/// <c>CardPlay</c> limita a UN impacto dentro de esa carta (un multi-hit crítico cobraría el plano
/// por golpe y encima ×1,5 — el bug que ya se pagó en Mordred). <c>ModifyDamageAdditiveFgo</c> queda
/// PURO: leer el bit no muta nada; marcarlo va en <c>AfterDamageGiven</c>, que sólo corre sobre daño
/// real, así un Ataque que no llega a pegar no quema el bono del turno.</para>
/// </summary>
public sealed class RulerOfThisPlanetPower : OlgaPower, IMalPower
{
    public const int MalCritBonus = 6;

    private CardPlay? _play;
    private bool _hitUsed;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override bool ShouldScaleInMultiplayer => false;

    /// <summary>Modo disminuido de la Protectora: conserva las estrellas, pierde el rider.</summary>
    private int CritBonus => Owner.HasPower<GuardianFormPower>() ? 0 : MalCritBonus;

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext context, Player player)
    {
        if (Owner.Player is not { } owner || player != owner || Owner.IsDead || Amount <= 0) return;
        Flash();
        await CritStars.Gain(context, Owner, Amount, null);
    }

    public override Task BeforeCardPlayed(CardPlay cardPlay)
    {
        // Ligadura incondicional: el resolver de Críticos se arma en su propio BeforeCardPlayed y el
        // orden entre powers no está garantizado, así que acá NO se puede preguntar IsCritical.
        if (cardPlay.Card.Owner?.Creature == Owner)
        {
            _play = cardPlay;
            _hitUsed = false;
        }
        return Task.CompletedTask;
    }

    public override decimal ModifyDamageAdditiveFgo(
        Creature? target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource, CardPlay? cardPlay)
    {
        if (dealer != Owner || !props.IsPoweredAttack() || CritBonus <= 0 || cardSource == null) return 0m;
        // MAIN reenvía estos hooks con `cardPlay` SIEMPRE null (FGOCorePower, rama #else): sin este
        // fallback por carta el bono valía +0 en toda la rama MAIN.
        if (!IsCriticalNow(cardSource, cardPlay)) return 0m;
        if (FgoCombatState.GetTurn(Owner, OlgaTurnBits.RulerCritSpent) == 1) return 0m;
        if (_play == null) return CritBonus;
        if (_hitUsed || _play.Card != cardSource || (cardPlay != null && cardPlay != _play)) return 0m;
        return CritBonus;
    }

    private bool IsCriticalNow(CardModel cardSource, CardPlay? cardPlay) =>
        cardPlay != null ? Criticals.IsCritical(cardPlay) : Criticals.IsCritical(Owner, cardSource);

    public override async Task AfterDamageGiven(
        PlayerChoiceContext context, Creature? dealer, DamageResult result, ValueProp props,
        Creature target, CardModel? cardSource)
    {
        if (_hitUsed || _play == null || dealer != Owner || CritBonus <= 0) return;
        if (_play.Card != cardSource || !props.IsPoweredAttack()) return;
        if (!Criticals.IsCritical(_play)) return;
        _hitUsed = true;
        await FgoCombatState.SetTurn(context, Owner, OlgaTurnBits.RulerCritSpent, 1, cardSource);
    }

    public override Task AfterCardPlayed(PlayerChoiceContext context, CardPlay cardPlay)
    {
        if (_play == cardPlay) { _play = null; _hitUsed = false; }
        return Task.CompletedTask;
    }
}

/// <summary>
/// Maná Tan Bien Guardado (好不容易攒下的魔力) — el colchón del turno post-vaciado: cuando el medidor
/// entero se consume (Planet Olga Marie o la conversión) llegan <see cref="PowerModel.Amount"/>
/// Estrellas Críticas y <see cref="DrawCount"/> cartas. Cuelga de <see cref="IMeterConsumedListener"/>,
/// el único embudo de los dos consumos (<c>OlgaMeter.AfterConsumed</c>).
/// </summary>
public sealed class AllThatSavedUpManaPower : OlgaPower, IMeterConsumedListener
{
    public const int DrawCount = 2;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override bool ShouldScaleInMultiplayer => false;

    public async Task AfterMeterConsumed(
        PlayerChoiceContext context, Creature owner, int tier, CardModel? source)
    {
        if (owner != Owner || Owner.IsDead || Amount <= 0) return;
        Flash();
        await CritStars.Gain(context, owner, Amount, source);
        if (owner.Player is not { } player) return;
        // Sin cartas en robo NI en descarte el robo sólo pinta el globito «no podés robar».
        if (PileType.Draw.GetPile(player).Cards.Count + PileType.Discard.GetPile(player).Cards.Count <= 0) return;
        await CardPileCmd.Draw(context, DrawCount, player);
    }
}

/// <summary>
/// Forcejeo Inútil (徒労の抵抗) — Poder *Mal: al final de tu turno, si estás *Expuesta, +1 Fuerza,
/// con tope <see cref="StrengthCap"/> en todo el combate (parche 9: el tope bajó de +2 a +1). Como
/// Protectora el escalado se cambia por <see cref="GuardianBlock"/> de Bloqueo, que no tiene tope.
/// Mejorada, además, +<see cref="NpOnTrigger"/> de Carga NP en la misma cláusula.
///
/// <para>El tope vive en un bit de combate de <c>FgoCombatState</c>
/// (<see cref="OlgaCombatBits.FutileStrengthGranted"/>) y no en el Amount del power ni en la Fuerza
/// del dueño: la Fuerza es un buff común y otras cartas la mueven, así que compararla mentiría. Va
/// por <c>PowerCmd</c> —y no en un campo privado— porque DECISIONS lo exige para todo flag
/// «una vez por combate»: así participa de los snapshots y checksums de multiplayer.</para>
/// </summary>
public sealed class FutileStrugglePower : OlgaPower, IMalPower, IAddDumbVariablesToPowerDescription
{
    public const int StrengthCap = 1;
    public const int GuardianBlock = 3;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override bool ShouldScaleInMultiplayer => false;

    /// <summary>La carta mejorada enciende el rider de Carga NP.</summary>
    public int NpOnTrigger { get; set; }

    public void AddDumbVariablesToPowerDescription(LocString description)
    {
        var guardian = IsMutable && Owner?.HasPower<GuardianFormPower>() == true;
        var form = new LocString("powers", Id.Entry + (guardian ? ".guardianDescription" : ".beastDescription"));
        form.Add("Remaining", IsMutable && Owner != null
            ? Math.Max(0, StrengthCap - FgoCombatState.GetCombat(Owner, OlgaCombatBits.FutileStrengthGranted))
            : StrengthCap);
        form.Add("Block", GuardianBlock);
        description.Add("FormEffect", form.GetFormattedText());
        var extra = new LocString("powers", Id.Entry + ".upgradeDescription");
        extra.Add("NpCharge", NpOnTrigger);
        description.Add("UpgradeEffect", IsMutable && NpOnTrigger > 0 ? extra.GetFormattedText() : "");
    }

    public override async Task AfterSideTurnEnd(
        PlayerChoiceContext context, CombatSide side, IEnumerable<Creature> participants)
    {
        if (!participants.Contains(Owner) || Owner.IsDead) return;
        if (!OlgaExposure.LostHpThisTurn(Owner)) return;

        Flash();
        if (Owner.HasPower<GuardianFormPower>())
        {
            await CreatureCmd.GainBlock(Owner, GuardianBlock, ValueProp.Unpowered, null);
        }
        else if (FgoCombatState.GetCombat(Owner, OlgaCombatBits.FutileStrengthGranted) < StrengthCap)
        {
            await FgoCombatState.SetCombat(
                context, Owner, OlgaCombatBits.FutileStrengthGranted, StrengthCap, null);
            await PowerCmd.Apply<StrengthPower>(context, Owner, 1m, Owner, null);
        }
        if (NpOnTrigger > 0) await NpCharge.Gain(context, Owner, NpOnTrigger, null);
    }
}

/// <summary>
/// Reunión Matutina (朝礼) — la consistencia sin condiciones: robás <see cref="PowerModel.Amount"/>
/// carta(s) extra cada turno. <c>ModifyHandDraw</c> ABSOLUTO (devuelve <c>count + Amount</c>, no un
/// delta). Mejorada, además, +<see cref="NpOnTurnStart"/> de Carga NP al inicio de tu turno.
/// </summary>
public sealed class MorningBriefingPower : OlgaPower, IAddDumbVariablesToPowerDescription
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override bool ShouldScaleInMultiplayer => false;

    /// <summary>La carta mejorada enciende el rider de Carga NP.</summary>
    public int NpOnTurnStart { get; set; }

    public void AddDumbVariablesToPowerDescription(LocString description)
    {
        var extra = new LocString("powers", Id.Entry + ".upgradeDescription");
        extra.Add("NpCharge", NpOnTurnStart);
        description.Add("UpgradeEffect", IsMutable && NpOnTurnStart > 0 ? extra.GetFormattedText() : "");
    }

    public override decimal ModifyHandDraw(Player player, decimal count) =>
        player != Owner.Player ? count : count + Amount;

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext context, Player player)
    {
        if (Owner.Player is not { } owner || player != owner || Owner.IsDead) return;
        if (NpOnTurnStart <= 0) return;
        Flash();
        await NpCharge.Gain(context, Owner, NpOnTurnStart, null);
    }
}

/// <summary>
/// Custodia de la Directora (所長の庇護) — la primera vez que perdés Vida en cada turno: +
/// <see cref="PowerModel.Amount"/> Estrellas Críticas y <see cref="BlockOnTrigger"/> de Bloqueo.
/// Paga en estrellas y no en Carga NP a propósito: no se apila con el Reactor de Maná.
///
/// <para>El «una vez por turno» va por bit propio (<see cref="OlgaTurnBits.DirectorsCustodyPaid"/>)
/// y no por la presencia de *Expuesta: el orden entre este power y el <c>AfterDamageReceived</c> de
/// la reliquia starter no está garantizado, y leer el marcador que la otra mano acaba de escribir
/// sería una carrera. El pago de Vida imparable de 驚天動地 no factura (candado de
/// <see cref="OlgaExposure.IsPayingUnstoppable"/>).</para>
/// </summary>
public sealed class DirectorsCustodyPower : OlgaPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override bool ShouldScaleInMultiplayer => false;

    /// <summary>Bloqueo del disparo (3, 5 con la carta mejorada).</summary>
    public int BlockOnTrigger { get; set; } = 3;

    public override async Task AfterDamageReceived(
        PlayerChoiceContext context, Creature target, DamageResult result, ValueProp props,
        Creature? dealer, CardModel? cardSource)
    {
        if (target != Owner || Owner.IsDead || result.UnblockedDamage < 1) return;
        if (OlgaExposure.IsPayingUnstoppable(Owner)) return;
        if (FgoCombatState.GetTurn(Owner, OlgaTurnBits.DirectorsCustodyPaid) == 1) return;

        await FgoCombatState.SetTurn(context, Owner, OlgaTurnBits.DirectorsCustodyPaid, 1, cardSource);
        Flash();
        if (Amount > 0) await CritStars.Gain(context, Owner, Amount, cardSource);
        if (BlockOnTrigger > 0)
            await CreatureCmd.GainBlock(Owner, BlockOnTrigger, ValueProp.Unpowered, null);
    }
}

/// <summary>
/// Tres, Dos, Uno (三、二、一！) — cada copia tiene su reloj. Cobra al inicio del tercer/segundo
/// turno siguiente, antes del robo. AmountOnTurnStart excluye también una aplicación por autoplay
/// durante ese mismo inicio. El contador es el estado sincronizado del power; no hay un reloj
/// paralelo. Al vencer se retira antes de cobrar: los hooks de ganar NP ya no ven un reloj vencido.
/// </summary>
public sealed class ThreeTwoOnePower : OlgaPower
{
    public const int NpPayload = 100;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;
    public override bool ShouldScaleInMultiplayer => false;

    public override async Task BeforeHandDraw(
        Player player, PlayerChoiceContext choiceContext, ICombatState combatState)
    {
        if (player != Owner.Player || Owner.IsDead || AmountOnTurnStart <= 0 || Amount <= 0) return;
        if (Amount > 1)
        {
            await PowerCmd.Decrement(this);
            return;
        }
        Flash();
        var owner = Owner;
        await PowerCmd.Remove(this);
        await NpCharge.Gain(choiceContext, owner, NpPayload, null);
    }
}

/// <summary>
/// Trono de la Bestia VII (獣Ⅶの王座) — Poder *Mal: al inicio de tu turno +<see cref="PowerModel.Amount"/>⚡
/// (parche 14: perder los Mal al levantarte tiene que DOLER, y la economía de energía es lo que más
/// duele). Como Protectora la energía se cambia por <see cref="GuardianBlock"/> de Bloqueo.
/// </summary>
public sealed class ThroneOfBeastViiPower : OlgaPower, IMalPower
{
    public const int GuardianBlock = 3;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override bool ShouldScaleInMultiplayer => false;

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext context, Player player)
    {
        if (Owner.Player is not { } owner || player != owner || Owner.IsDead || Amount <= 0) return;
        Flash();
        if (Owner.HasPower<GuardianFormPower>())
            await CreatureCmd.GainBlock(Owner, GuardianBlock, ValueProp.Unpowered, null);
        else
            await PlayerCmd.GainEnergy(Amount, owner);
    }
}

/// <summary>
/// Ultra Bestia (超獣) — Poder *Mal: el PRIMER impacto de cada Ataque tuyo contra una *Amenaza pega
/// +<see cref="PowerModel.Amount"/> (Protectora: <see cref="GuardianBonus"/>). Patrón
/// <c>DivinityPower</c>: la ligadura al <c>CardPlay</c> mantiene el plano en un solo golpe por carta
/// (si no, un multi-hit lo cobraría por impacto y el crítico lo re-escalaría). No toca al Decreto:
/// el Decreto es Habilidad y viaja <c>Unpowered</c> (§14.4 candado 4).
/// </summary>
public sealed class UltraBeastPower : OlgaPower, IMalPower
{
    private CardPlay? _play;
    private bool _hitUsed;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override bool ShouldScaleInMultiplayer => false;

    /// <summary>Modo disminuido de la Protectora (1, 2 con la carta mejorada).</summary>
    public int GuardianBonus { get; set; } = 1;

    private decimal Bonus => Owner.HasPower<GuardianFormPower>() ? GuardianBonus : Amount;

    public override Task BeforeCardPlayed(CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner?.Creature == Owner && cardPlay.Card.Type == CardType.Attack)
        {
            _play = cardPlay;
            _hitUsed = false;
        }
        return Task.CompletedTask;
    }

    public override decimal ModifyDamageAdditiveFgo(
        Creature? target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource, CardPlay? cardPlay)
    {
        if (dealer != Owner || !props.IsPoweredAttack() || cardSource?.Type != CardType.Attack) return 0m;
        if (target == null || !target.HasPower<ThreatToHumanityPower>()) return 0m;
        if (_play == null) return Bonus;
        if (_hitUsed || _play.Card != cardSource || (cardPlay != null && cardPlay != _play)) return 0m;
        return Bonus;
    }

    public override Task AfterDamageGiven(
        PlayerChoiceContext context, Creature? dealer, DamageResult result, ValueProp props,
        Creature target, CardModel? cardSource)
    {
        if (!_hitUsed && _play != null && dealer == Owner && _play.Card == cardSource &&
            props.IsPoweredAttack() && target.HasPower<ThreatToHumanityPower>())
        {
            _hitUsed = true;
        }
        return Task.CompletedTask;
    }

    public override Task AfterCardPlayed(PlayerChoiceContext context, CardPlay cardPlay)
    {
        if (_play == cardPlay) { _play = null; _hitUsed = false; }
        return Task.CompletedTask;
    }
}

/// <summary>
/// Cabeza de la Casa Animusphere (アニムスフィア家当主) — el capstone dual y el ÚNICO Poder de la
/// rara que NO es *Mal: no se quita al levantarte, cambia de función. Como Bestia entrega
/// +<see cref="PowerModel.Amount"/> de Carga NP al inicio de tu turno; como Protectora deja de dar NP
/// y tus cartas Buster pasan a pegar +<see cref="BusterBonus"/> POR IMPACTO (lectura pura en el hook
/// de daño, patrón <c>BacklightPower</c>; el Decreto no es <c>ICommandTyped</c> y no lo ve).
/// </summary>
public sealed class HeadOfHouseAnimuspherePower : OlgaPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override bool ShouldScaleInMultiplayer => false;

    /// <summary>Bono por impacto del modo Protectora (1, 2 con la carta mejorada).</summary>
    public int BusterBonus { get; set; } = 1;

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext context, Player player)
    {
        if (Owner.Player is not { } owner || player != owner || Owner.IsDead || Amount <= 0) return;
        if (Owner.HasPower<GuardianFormPower>()) return;
        Flash();
        await NpCharge.Gain(context, Owner, Amount, null);
    }

    public override decimal ModifyDamageAdditiveFgo(
        Creature? target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource, CardPlay? cardPlay)
    {
        if (dealer != Owner || !props.IsPoweredAttack()) return 0m;
        if (!Owner.HasPower<GuardianFormPower>()) return 0m;
        return cardSource is ICommandTyped { CommandType: CommandType.Buster } ? BusterBonus : 0m;
    }
}
