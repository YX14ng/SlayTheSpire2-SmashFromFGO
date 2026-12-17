using FGOCore.FGOCoreCode.CardTypes;
using FGOCore.FGOCoreCode.Cleanse;
using FGOCore.FGOCoreCode.Np;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.ValueProps;

namespace FGOCore.FGOCoreCode.Stars;

/// <summary>Recurso que pagó un crítico global.</summary>
public enum CriticalSource
{
    CritReady,
    Stars
}

/// <summary>Foto inmutable de un crítico ya pagado, emitida antes del primer golpe.</summary>
public readonly record struct CriticalHit(
    Creature Owner,
    CardPlay CardPlay,
    CriticalSource Source,
    int StarsSpent,
    decimal Multiplier)
{
    public CardModel Card => CardPlay.Card;

    public bool IsNoblePhantasm => Card is ICommandTyped { IsNoblePhantasm: true };
}

/// <summary>Reacciona una vez cuando una carta consume un crítico global.</summary>
public interface ICriticalConsumedListener
{
    Task AfterCriticalConsumed(PlayerChoiceContext context, CriticalHit critical);
}

/// <summary>Regla opcional del dueño que puede cerrar temporalmente el gasto automático.</summary>
public interface ICriticalAccessRule
{
    bool CanSpendCritical(CardModel card);
}

/// <summary>
/// Bono aditivo al multiplicador crítico (0.2 convierte ×1.5 en ×1.7). Consulta pura:
/// también se ejecuta en preview; no consume recursos ni modifica estado.
/// </summary>
public interface ICriticalDamageBonus
{
    decimal CriticalMultiplierBonus(CardModel card);
}

/// <summary>Marcador explícito para el caso excepcional de un Noble Phantasm que sí puede criticar.</summary>
public interface INoblePhantasmCritical
{
}

/// <summary>API pública y única del sistema Critical v2.</summary>
public static class Criticals
{
    public const decimal DamageMultiplier = 1.5m;

    /// <summary>Compone el factor antes de multiplicar el daño, sin cocientes periódicos.</summary>
    public static decimal GetDamageMultiplier(Creature owner, CardModel card)
    {
        decimal bonus = 0m;
        var powers = owner.Powers;
        for (var i = 0; i < powers.Count; i++)
            if (powers[i] is ICriticalDamageBonus listener) bonus += listener.CriticalMultiplierBonus(card);
        if (owner.Player?.Relics is { } relics)
        {
            for (var i = 0; i < relics.Count; i++)
                if (!relics[i].IsMelted && relics[i] is ICriticalDamageBonus listener)
                    bonus += listener.CriticalMultiplierBonus(card);
        }
        return DamageMultiplier + bonus;
    }

    public static bool IsNoblePhantasm(CardModel card) =>
        card is ICommandTyped { IsNoblePhantasm: true };

    public static bool IsEligible(CardModel card) =>
        card.Type == CardType.Attack &&
        (!IsNoblePhantasm(card) || card is INoblePhantasmCritical);

    public static bool CanSpend(Creature owner, CardModel card)
    {
        if (!IsEligible(card)) return false;
        if (!NpCharge.CanFundPlay(owner, card)) return false;
        var powers = owner.Powers;
        for (var i = 0; i < powers.Count; i++)
            if (powers[i] is ICriticalAccessRule rule && !rule.CanSpendCritical(card)) return false;
        if (owner.Player?.Relics is { } relics)
        {
            for (var i = 0; i < relics.Count; i++)
                if (!relics[i].IsMelted && relics[i] is ICriticalAccessRule rule && !rule.CanSpendCritical(card))
                    return false;
        }
        return true;
    }

    /// <summary>Predicción pura para hover/glow. No consume estrellas ni altera estado.</summary>
    public static bool WillCrit(Creature owner, CardModel card)
    {
        if (owner.GetPower<CriticalResolverPower>()?.TryGetActive(card, out var active) == true)
            return active;
        return CanFundCritical(owner) && CanSpend(owner, card);
    }

    internal static bool CanFundCritical(Creature owner)
    {
        var powers = owner.Powers;
        for (var i = 0; i < powers.Count; i++)
            if (powers[i] is CritReadyPower { Amount: > 0 } or CritStarsPower { Amount: >= CritStarsPower.CritCost })
                return true;
        return false;
    }

    /// <summary>Verdadero sólo durante la resolución de la carta que ya pagó el crítico.</summary>
    public static bool IsCritical(Creature owner, CardModel card) =>
        owner.GetPower<CriticalResolverPower>()?.IsActive(card) == true;

    public static bool IsCritical(CardPlay cardPlay) =>
        cardPlay.Card.Owner?.Creature is { } owner &&
        owner.GetPower<CriticalResolverPower>()?.IsActive(cardPlay) == true;

    public static Task EnsureInstalled(Creature owner) =>
        EnsureInstalled(new BlockingPlayerChoiceContext(), owner);

    public static async Task EnsureInstalled(PlayerChoiceContext context, Creature owner)
    {
        if (owner.GetPower<CriticalResolverPower>() == null)
        {
            await PowerCmd.Apply<CriticalResolverPower>(context, owner, 1m, owner, null, silent: true);
        }
    }

    /// <summary>Concede Crítico Listo respetando su máximo global de tres cargas.</summary>
    public static async Task GrantReady(
        PlayerChoiceContext context, Creature owner, int amount, CardModel? source = null)
    {
        if (amount <= 0) return;
        await EnsureInstalled(context, owner);
        var room = CritReadyPower.MaxStacks - (int)owner.GetPowerAmount<CritReadyPower>();
        if (room <= 0) return;
        await PowerCmd.Apply<CritReadyPower>(context, owner, Math.Min(amount, room), owner, source);
    }
}

/// <summary>
/// Motor oculto que reserva el recurso antes de resolver la carta y aplica ×1.5 a todos sus golpes.
/// El estado se ata al CardPlay para que Repetir y los previews no gasten ni hereden críticos.
/// </summary>
public sealed class CriticalResolverPower : FGOCorePower, IResourcePower
{
    private sealed class Reservation(CardPlay play)
    {
        public CardPlay Play { get; } = play;
        public bool Paid { get; set; }
        public decimal Multiplier { get; set; } = 1m;
    }

    // También conservamos las jugadas sin pago: una repetición anidada de la misma carta
    // no debe heredar la reserva exterior en MAIN, donde el hook de daño no recibe CardPlay.
    private List<Reservation> _plays = [];

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    protected override bool IsVisibleInternal => false;

    public override bool ShouldScaleInMultiplayer => false;

    internal bool IsActive(CardModel card) => TryGetActive(card, out var paid) && paid;

    internal bool IsActive(CardPlay cardPlay) => Find(cardPlay)?.Paid == true;

    internal bool TryGetActive(CardModel card, out bool paid)
    {
        for (var index = _plays.Count - 1; index >= 0; index--)
        {
            var reservation = _plays[index];
            if (reservation.Play.Card != card) continue;
            paid = reservation.Paid;
            return true;
        }
        paid = false;
        return false;
    }

    private Reservation? Find(CardPlay play)
    {
        for (var index = _plays.Count - 1; index >= 0; index--)
            if (_plays[index].Play == play) return _plays[index];
        return null;
    }

    public override async Task BeforeCardPlayed(CardPlay cardPlay)
    {
        var card = cardPlay.Card;
        if (card.Owner?.Creature != Owner) return;

        var reservation = new Reservation(cardPlay);
        _plays.Add(reservation);
        try
        {
            if (!Criticals.CanSpend(Owner, card)) return;

            CriticalSource source;
            var starsSpent = 0;

            // Se marca antes de tocar recursos: los hooks de cambio de power ya ven la carta correcta.
            var ready = Owner.GetPower<CritReadyPower>();
            if (ready is not { Amount: > 0 } && !CritStars.CanPay(Owner, CritStarsPower.CritCost)) return;
            reservation.Paid = true;
            reservation.Multiplier = Criticals.GetDamageMultiplier(Owner, card);

            // El hook vanilla no entrega el contexto original. Un único contexto bloqueante conserva el
            // orden determinista y permite reaccionar antes del primer golpe sin abrir elecciones.
            var context = new BlockingPlayerChoiceContext();
            if (ready is { Amount: > 0 })
            {
                source = CriticalSource.CritReady;
                await PowerCmd.ModifyAmount(context, ready, -1m, Owner, card);
            }
            else if (await CritStars.Spend(context, Owner, CritStarsPower.CritCost, card))
            {
                source = CriticalSource.Stars;
                starsSpent = CritStarsPower.CritCost;
            }
            else
            {
                reservation.Paid = false;
                reservation.Multiplier = 1m;
                return;
            }

            var critical = new CriticalHit(Owner, cardPlay, source, starsSpent, reservation.Multiplier);
            await Listeners.ForEachListener<ICriticalConsumedListener>(
                Owner, listener => listener.AfterCriticalConsumed(context, critical));
        }
        catch
        {
            _plays.Remove(reservation);
            throw;
        }
    }

    public override decimal ModifyDamageMultiplicativeFgo(
        Creature? target, decimal amount, ValueProp props, Creature? dealer,
        CardModel? cardSource, CardPlay? cardPlay)
    {
        const ValueProp attackFlags = ValueProp.Move | ValueProp.Unpowered;
        if (dealer != Owner || (props & attackFlags) != ValueProp.Move || cardSource == null) return 1m;

        if (cardPlay != null)
        {
            var reservation = Find(cardPlay);
            return reservation is { Paid: true } && reservation.Play.Card == cardSource
                ? reservation.Multiplier
                : 1m;
        }

        for (var index = _plays.Count - 1; index >= 0; index--)
        {
            var reservation = _plays[index];
            if (reservation.Play.Card == cardSource) return reservation.Multiplier;
        }

        // Sin CardPlay también puede ser un preview. No crear reservas ni gastar recursos aquí.
        return Criticals.CanFundCritical(Owner) && Criticals.CanSpend(Owner, cardSource)
            ? Criticals.GetDamageMultiplier(Owner, cardSource)
            : 1m;
    }

    public override Task AfterCardPlayed(PlayerChoiceContext context, CardPlay cardPlay)
    {
        var reservation = Find(cardPlay);
        if (reservation != null) _plays.Remove(reservation);
        return Task.CompletedTask;
    }

    public override Task AfterCombatEnd(CombatRoom room)
    {
        _plays.Clear();
        return Task.CompletedTask;
    }

    public override Task AfterRemoved(Creature oldOwner)
    {
        _plays.Clear();
        return Task.CompletedTask;
    }

    protected override void AfterCloned()
    {
        base.AfterCloned();
        _plays = [];
    }
}
