using BaseLib.Extensions;
using FGOCore.FGOCoreCode.Block;
using FGOCore.FGOCoreCode.Combat;
using MashShielder.MashShielderCode.Extensions;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace MashShielder.MashShielderCode.Powers.Forms;

/// <summary>
/// Base for Mash's three forms (Shielder / Ortinax / Paladin) on top of FGOCore's
/// generic FormPower. Each passive is a flag so Paladin can combine them.
/// </summary>
public abstract class MashFormPower : FormPower
{
    public const int FirstBlockBonus = 3;
    public const int ShielderEndTurnThreshold = 8;
    public const int ShielderEndTurnCharge = 5;
    public const int BunkerBoltMax = 5;

    // Icons live in MashShielder's resources, not FGOCore's.
    public override string CustomPackedIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PowerImagePath();
    public override string CustomBigIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigPowerImagePath();

    /// <summary>End your turn with Block → NP Charge; first Block card each turn is stronger.</summary>
    protected virtual bool ShielderPassive => false;

    /// <summary>Attacks consume up to 5 Block and add that much damage (Bunker Bolt).</summary>
    protected virtual bool OrtinaxPassive => false;

    /// <summary>
    /// Ortinax/Paladín son las formas artilleras: sus efectos de <see cref="Powers.Descarga"/>
    /// convierten ×1.5 (REDESIGN-MASH-V2 §3 CANDADO 3 — la forma tiene que cambiar la DECISIÓN, no
    /// sólo los números: entrás a Ortinax el turno que vaciás el muro).
    /// </summary>
    public bool BoostsDischarge => OrtinaxPassive;

    /// <summary>Defense cards grant 1 less Block (Ortinax only).</summary>
    protected virtual bool DefensePenalty => false;

    private bool _blockCardBonusUsed;

    // Bunker Bolt: el bono se calcula y el Bloqueo se consume UNA sola vez por carta en
    // BeforeCardPlayed (camino REAL; las previews no lo invocan). _pendingBunkerBonus se devuelve en
    // cada golpe vía ModifyDamageAdditive (PURO, sin mutar — ese hook corre también en preview y NO
    // recibe el previewMode) y se limpia en AfterDamageGiven tras la primera pegada REAL, así un
    // multi-hit no lo repite y ninguna preview se come la munición antes de la pegada.
    private int _pendingBunkerBonus;

    public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        await base.AfterSideTurnStart(side, participants, combatState);
        if (participants.Contains(Owner))
        {
            _blockCardBonusUsed = false;
        }
    }

    /// <summary>
    /// Multiplayer: each turn Mash offers to cover her allies — a free, Ethereal
    /// "Behind Me!" card. Only generated while a living allied player exists.
    /// </summary>
    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, MegaCrit.Sts2.Core.Entities.Players.Player player)
    {
        if (player != Owner.Player) return;
        if (Owner.CombatState is not { } combatState) return;
        var hasAlly = combatState.PlayerCreatures.Any(c => c != Owner && !c.IsDead);
        if (!hasAlly) return;

        await ManifestCards.ManifestToHand<Cards.Special.BehindMeSenpai>(Owner, 1.0f);
    }

    public override decimal ModifyBlockAdditive(Creature target, decimal block, ValueProp props, CardModel? cardSource, CardPlay? cardPlay)
    {
        if (target != Owner || cardSource == null) return 0m;

        var delta = 0m;
        if (ShielderPassive && !_blockCardBonusUsed) delta += FirstBlockBonus;
        if (DefensePenalty) delta -= 1m;
        return delta;
    }

    /// <summary>
    /// Shielder (REDESIGN-MASH-V2 §3 CANDADO 3): el PRIMER Bloqueo que ganás con una carta cada turno
    /// es además <b>Baluarte</b> — el piso de muro de la forma defensiva, sin gastar cartas de
    /// Baluarte. Acotado por construcción: una carta por turno, y el Baluarte dura un solo turno.
    ///
    /// <para>Guard F6 (revisión adversarial): este hook corre TAMBIÉN cuando el Bloqueo ya vino por
    /// <c>GainBulwarkBlock</c>. Sin el guard, jugar FirmStance como primera carta aplicaría DOS tandas
    /// de stacks (14 por 7 de Bloqueo) y el techo quedaría por encima del Bloqueo real.</para>
    /// </summary>
    public override async Task AfterBlockGained(Creature creature, decimal amount, ValueProp props, CardModel? cardSource)
    {
        if (creature != Owner || cardSource == null) return;

        var wasFirstBlockCard = !_blockCardBonusUsed;
        _blockCardBonusUsed = true;

        if (!ShielderPassive || !wasFirstBlockCard || amount <= 0) return;
        // Sólo Bloqueo que NO sea ya de Baluarte: si la carta lo aplica ella misma, no re-stackear.
        if (cardSource is Cards.IBulwarkCard) return;

        await PowerCmd.Apply<BulwarkPower>(
            new BlockingPlayerChoiceContext(), Owner, amount, Owner, cardSource);
    }

    public override async Task BeforeSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (!ShielderPassive || !participants.Contains(Owner) || Owner.Block < ShielderEndTurnThreshold) return;
        Flash();
        await NpCharge.Gain(choiceContext, Owner, ShielderEndTurnCharge, null);
    }

    /// <summary>
    /// Consume hasta 5 de Bloqueo UNA vez por carta (antes de resolver los golpes) y cachea el bono.
    /// Así un Ataque multi-hit no consume 5 por golpe ni suma +5 a cada golpe (era double-dip).
    /// </summary>
    public override async Task BeforeCardPlayed(CardPlay cardPlay)
    {
        if (!OrtinaxPassive) return;
        if (cardPlay.Card.Type != CardType.Attack || cardPlay.Card.Owner?.Creature != Owner) return;
        // Riesgo 4 de la revisión: sobre una carta que YA se lleva todo el muro, comerle 5 antes del
        // OnPlay es cobrar dos veces — y el reembolso de AfterCardPlayed se los devolvería DESPUÉS de
        // vaciarlo, dejándola con 5 de Bloqueo justo cuando el diseño dice "quedás desnuda".
        if (cardPlay.Card is Cards.IDischargeCard) return;

        var consume = (int)Math.Min(BunkerBoltMax, Owner.Block);
        if (consume <= 0) return;

        _pendingBunkerBonus = consume;
        Flash();
        await CreatureCmdCompatibility.LoseBlock(
            new BlockingPlayerChoiceContext(), Owner, consume, Owner);
    }

    public override decimal ModifyDamageAdditiveFgo(Creature? target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource, CardPlay? cardPlay)
    {
        if (!OrtinaxPassive || Owner != dealer || !props.IsPoweredAttack()) return 0m;
        if (cardSource is Cards.IDischargeCard) return 0m;
        // A preview has no CardPlay. A real play uses the Block paid before its first hit.
        if (cardPlay is null) return Math.Min(BunkerBoltMax, Owner.Block);
        return _pendingBunkerBonus > 0 ? _pendingBunkerBonus : 0m;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext context, CardPlay cardPlay)
    {
        if (OrtinaxPassive && cardPlay.Card.Type == CardType.Attack && cardPlay.Card.Owner?.Creature == Owner
            && cardPlay.Card is not Cards.IDischargeCard)
        {
            // Si NADIE cobró el bono (fizzle, o un Ataque Unpowered como el Embate de Lord Camelot,
            // cuyo daño no pasa por ModifyDamageAdditive), REEMBOLSAR el Bloqueo consumido en
            // BeforeCardPlayed — antes se perdía sin dar nada a cambio (audit 2026-07-04).
            if (_pendingBunkerBonus > 0)
            {
                var refund = _pendingBunkerBonus;
                _pendingBunkerBonus = 0;
                await CreatureCmd.GainBlock(Owner, refund, ValueProp.Unpowered, null);
            }
        }
    }

    // En KILLS AfterDamageReceived puede saltearse y el bono quedaba vivo: un multi-hit re-aplicaba
    // el +5 al siguiente golpe y encima AfterCardPlayed lo "reembolsaba" (audit 2026-07-05).
    // AfterDamageGiven corre SIEMPRE (tambien cuando el golpe mata).
    public override Task AfterDamageGiven(PlayerChoiceContext choiceContext, Creature? dealer, DamageResult result, ValueProp props, Creature target, CardModel? cardSource)
    {
        if (OrtinaxPassive && dealer == Owner && !target.IsPlayer && props.IsPoweredAttack() && _pendingBunkerBonus > 0)
        {
            _pendingBunkerBonus = 0;
        }
        return Task.CompletedTask;
    }

}
