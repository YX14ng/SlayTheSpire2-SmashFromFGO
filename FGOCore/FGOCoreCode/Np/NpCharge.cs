using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using FGOCore.FGOCoreCode.Ritsu;
using FGOCore.FGOCoreCode.CardTypes;

namespace FGOCore.FGOCoreCode.Np;

/// <summary>
/// Helpers for the NP Charge resource. All charge changes must go through here
/// so the 0-100 bounds hold everywhere. Character mods hook their ult-manifestation
/// (or other full-gauge effects) via <see cref="GaugeFilled"/>/<see cref="GaugeDropped"/>.
/// </summary>
public static class NpCharge
{
    /// <summary>Fired after a gain leaves the gauge at or above 100 (ManifestThreshold).
    /// Handlers decide per-creature (check the creature's character) and must be
    /// idempotent per peak.</summary>
    public static event Func<Creature, Task>? GaugeFilled;

    /// <summary>
    /// Context-preserving counterpart to <see cref="GaugeFilled"/>. In-tree integrations use this
    /// event so nested effects remain in the card or hook resolution that changed the gauge.
    /// The legacy event remains available for already compiled consumers.
    /// </summary>
    public static event Func<PlayerChoiceContext, Creature, Task>? GaugeFilledWithContext;

    /// <summary>Fired after a spend leaves the gauge below 100 (re-arm point for ults).</summary>
    public static event Func<Creature, Task>? GaugeDropped;

    /// <summary>Context-preserving counterpart to <see cref="GaugeDropped"/>.</summary>
    public static event Func<PlayerChoiceContext, Creature, Task>? GaugeDroppedWithContext;

    public static int Current(Creature creature) => creature.GetPowerAmount<NpChargePower>();

    /// <summary>
    /// Dynamic charge ceiling gated by the owner's NP level (dupes). Un-duped (level 1)
    /// caps at <see cref="NpChargePower.ChargePerNpLevel"/> (=100, the manifest floor);
    /// each dupe lifts it by another <see cref="NpChargePower.ChargePerNpLevel"/>. The
    /// Holy Grail (<see cref="ILimitBreaker"/>, via <see cref="NpLevels.MaxLevel"/>)
    /// extends the hard cap above the base <see cref="NpChargePower.Max"/> (=300).
    /// Floored at <see cref="NpChargePower.ManifestThreshold"/> so ults can always manifest.
    /// </summary>
    public static int Max(Creature creature)
    {
        var player = creature.Player;
        if (player == null) return NpChargePower.ManifestThreshold;

        var level = NpLevels.Get(player);
        var raw = NpChargePower.ChargePerNpLevel * level;
        var hardCap = NpChargePower.Max
            + System.Math.Max(0, NpLevels.MaxLevel(player) - NpLevels.BaseMaxLevel) * NpChargePower.ChargePerNpLevel;
        return System.Math.Clamp(raw, NpChargePower.ManifestThreshold, hardCap);
    }

    public static bool IsFull(Creature creature) => Current(creature) >= Max(creature);

    // --- Guard de re-entrancia COMPARTIDO entre amplificadores de NP (GoldenRule, FormalCraft, ...) ---
    // Cada amplificador suma su extra con PowerCmd.ModifyAmount, que re-dispara AfterPowerAmountChanged en
    // TODOS los powers del dueño. Un guard per-INSTANCIA solo evita la re-entrada de sí mismo; este guard
    // per-CREATURE evita que un amplificador amplifique el bonus de OTRO (compounding cruzado). Estático
    // por-cliente, keyeado por Creature (no bloquea entre criaturas distintas en MP).
    private static readonly HashSet<Creature> AmplifyingCreatures = [];

    /// <summary>True mientras algún amplificador de NP está aplicando su extra sobre esta criatura.
    /// Los amplificadores deben checkearlo al entrar y saltar si es true.</summary>
    public static bool IsAmplifying(Creature creature) => AmplifyingCreatures.Contains(creature);

    /// <summary>Aplica un extra de Carga NP marcando el guard compartido, de modo que ningún otro
    /// amplificador reaccione a este ModifyAmount. Usalo en vez de un guard <c>_amplifying</c> local.</summary>
    public static async Task Amplify(PlayerChoiceContext choiceContext, NpChargePower np, int extra, Creature owner, CardModel? source)
    {
        // El propio núcleo rechaza reentradas para que consumidores externos no puedan
        // reabrir por accidente la ventana de amplificación cruzada.
        if (!AmplifyingCreatures.Add(owner)) return;
        try
        {
            await PowerCmd.ModifyAmount(choiceContext, np, extra, owner, source);
        }
        finally
        {
            AmplifyingCreatures.Remove(owner);
        }
    }

    /// <summary>Gain charge, capped at 300. Fires <see cref="GaugeFilled"/> when at or
    /// above the manifest threshold afterwards.</summary>
    public static Task Gain(Creature creature, int amount, CardModel? source) =>
        Gain(new BlockingPlayerChoiceContext(), creature, amount, source);

    /// <summary>Context-preserving charge gain for card and hook resolution paths.</summary>
    public static async Task Gain(
        PlayerChoiceContext choiceContext, Creature creature, int amount, CardModel? source)
    {
        var wasBelow = Current(creature) < NpChargePower.ManifestThreshold;
        var toAdd = Math.Min(amount, Max(creature) - Current(creature));
        if (toAdd > 0)
        {
            await PowerCmd.Apply<NpChargePower>(choiceContext, creature, toAdd, creature, source);
            await FgoSecondaryResources.SynchronizeNpFromLegacy(creature, source);
        }
        // GaugeFilled SOLO en el CRUCE real del umbral (below -> >=100): no re-invocar los handlers de
        // los 9 personajes en cada gain con el medidor ya lleno (son no-op por sus markers, pero es
        // trabajo desperdiciado en camino caliente y un footgun para handlers futuros sin marker).
        if (toAdd > 0 && wasBelow && Current(creature) >= NpChargePower.ManifestThreshold)
        {
            // Invoke() de un delegado multicast solo DEVUELVE la Task del último handler:
            // los demás corrían sin await (fire-and-forget). Esperamos todos en orden.
            await NotifyGaugeFilled(choiceContext, creature);
        }
    }

    // Parche P3 del panel de rediseño: los waivers NUNCA cubren las ultis
    // auto-manifestadas (CardRarity.Event) — solo las cartas NP manuales del pool.
    private static INpCostWaiver? GetWaiver(Creature creature, CardModel? source)
    {
        if (source?.Rarity == CardRarity.Event) return null;
        var powers = creature.Powers;
        for (var i = 0; i < powers.Count; i++)
        {
            if (powers[i] is INpCostWaiver { Used: false } waiver) return waiver;
        }
        return null;
    }

    /// <summary>Can an NP card costing <paramref name="amount"/> be played right now?
    /// <paramref name="source"/> es OBLIGATORIO a propósito (audit 2026-07-04): con un default null,
    /// una ulti Event con un waiver activo reportaba jugable con el medidor vacío (la exclusión P3 de
    /// GetWaiver solo ve la rareza si le pasás la carta). Las cartas pasan <c>this</c>.</summary>
    public static bool CanPay(Creature creature, int amount, CardModel? source) =>
        amount >= 0 && (Current(creature) >= amount || GetWaiver(creature, source) != null);

    /// <summary>Checks the minimum NP charge of this card before its play hooks spend resources.</summary>
    public static bool CanFundPlay(Creature owner, CardModel card) =>
        card is not INpChargeCard cost || CanPay(owner, cost.MinimumCharge, card);

    /// <summary>Whether this particular play failed its NP payment. Each replay pays independently.</summary>
    public static bool WasPlayCancelled(CardPlay play) => CommandBonusPower.WasNpCancelled(play);

    /// <summary>
    /// True when the gauge reached the 100 threshold — NP cards played now trigger their
    /// peak effects. Check BEFORE spending.
    /// </summary>
    public static bool IsOvercharged(Creature creature) => Current(creature) >= NpChargePower.ManifestThreshold;

    /// <summary>Pay an NP card's charge cost. A waiver power covers it for free.</summary>
    public static Task PayForNpCard(Creature creature, int amount, CardModel source) =>
        PayForNpCard(new BlockingPlayerChoiceContext(), creature, amount, source);

    public static async Task PayForNpCard(
        PlayerChoiceContext choiceContext, Creature creature, int amount, CardModel source)
    {
        var waiver = GetWaiver(creature, source);
        if (waiver != null)
        {
            waiver.Used = true;
            return;
        }
        await Spend(choiceContext, creature, amount, source);
    }

    /// <summary>
    /// FGO-style Overcharge: an NP card consumes ALL the gauge (at least its minimum cost)
    /// and its power scales with what was consumed. Returns the effective charge tier
    /// (>= minCost), or zero when unpaid. Parche P3: con waiver el NP sale gratis pero resuelve a tier
    /// MÍNIMO (sin doble-dip de banco lleno + medidor intacto).
    /// </summary>
    public static Task<int> ConsumeAllForNpCard(Creature creature, int minCost, CardModel source) =>
        ConsumeAllForNpCard(new BlockingPlayerChoiceContext(), creature, minCost, source);

    public static async Task<int> ConsumeAllForNpCard(
        PlayerChoiceContext choiceContext, Creature creature, int minCost, CardModel source)
        => await ConsumeAll(choiceContext, creature, minCost, source) ?? 0;

    /// <summary>Returns the paid tier, or null if this play cannot spend its minimum or use a waiver.</summary>
    public static async Task<int?> TryConsumeForPlay(PlayerChoiceContext context, CardPlay play, INpChargeCard cost)
    {
        var card = play.Card;
        var tier = await ConsumeAll(context, card.Owner.Creature, cost.MinimumCharge, card);
        if (!tier.HasValue) CommandBonusPower.CancelNpForPlay(play);
        return tier;
    }

    private static async Task<int?> ConsumeAll(
        PlayerChoiceContext choiceContext, Creature creature, int minCost, CardModel source)
    {
        var current = Current(creature);
        var waiver = GetWaiver(creature, source);
        if (minCost < 0 || (waiver == null && current < minCost)) return null;
        var tier = waiver != null ? minCost : current;

        // Bendición de Rhongomyniad: +10 al tier de Sobrecarga por carga, se consume.
        var blessing = creature.GetPower<OverchargeBlessingPower>();
        if (blessing != null)
        {
            tier += blessing.Amount * OverchargeBlessingPower.TierPerStack;
            await PowerCmd.Remove(blessing);
        }

        // Preparaciones de OC de otros mods/personajes: snapshot porque cada listener se consume.
        foreach (var preparation in Listeners.PowersOf<INpOverchargePreparation>(creature).ToList())
        {
            tier += preparation.ExtraTier;
            await preparation.ConsumeOverchargePreparation(choiceContext);
        }

        if (waiver != null)
        {
            waiver.Used = true;
        }
        else if (current > 0)
        {
            await Spend(choiceContext, creature, current, source);
        }

        // P5: marca que UNA carta-NP resolvió este turno (último paso, tras consumir
        // OverchargeBlessing y el medidor). Único punto por el que pasan TODAS las cartas-NP,
        // así que el flag cubre cualquier ult del ecosistema sin duplicar el set por carta.
        await MarkNpResolvedThisTurn(choiceContext, creature);
        return tier;
    }

    /// <summary>True if an NP card already resolved this turn (P5). Capture this BEFORE
    /// calling <see cref="ConsumeAllForNpCard"/> (which sets it) to size a refund.</summary>
    public static bool WasNpResolvedThisTurn(Creature creature) => creature.HasPower<NpResolvedThisTurnPower>();

    /// <summary>Set the once-per-turn "an NP card resolved" marker (auto-removed next turn).</summary>
    public static Task MarkNpResolvedThisTurn(Creature creature) =>
        MarkNpResolvedThisTurn(new BlockingPlayerChoiceContext(), creature);

    public static async Task MarkNpResolvedThisTurn(PlayerChoiceContext choiceContext, Creature creature)
    {
        if (!creature.HasPower<NpResolvedThisTurnPower>())
        {
            await PowerCmd.Apply<NpResolvedThisTurnPower>(choiceContext, creature, 1m, creature, null);
        }
    }

    /// <summary>Refund NP after an NP card: <paramref name="full"/> if this was the first NP
    /// card of the turn, else <paramref name="reduced"/> (P5 anti-double-refund). Pass the
    /// value of <see cref="WasNpResolvedThisTurn"/> captured BEFORE the consume.</summary>
    public static Task RefundAfterNpCard(Creature creature, int full, int reduced,
        bool wasAlreadyResolvedBeforeThisCard, CardModel? source) =>
        RefundAfterNpCard(new BlockingPlayerChoiceContext(), creature, full, reduced,
            wasAlreadyResolvedBeforeThisCard, source);

    public static async Task RefundAfterNpCard(PlayerChoiceContext choiceContext, Creature creature, int full,
        int reduced, bool wasAlreadyResolvedBeforeThisCard, CardModel? source)
    {
        await Gain(choiceContext, creature, wasAlreadyResolvedBeforeThisCard ? reduced : full, source);
    }

    /// <summary>Spend charge. Returns false (and spends nothing) if there isn't enough.</summary>
    public static Task<bool> Spend(Creature creature, int amount, CardModel? source) =>
        Spend(new BlockingPlayerChoiceContext(), creature, amount, source);

    /// <summary>Context-preserving charge spend for card and hook resolution paths.</summary>
    public static async Task<bool> Spend(
        PlayerChoiceContext choiceContext, Creature creature, int amount, CardModel? source)
    {
        if (amount < 0) return false;
        if (amount == 0) return true;

        var power = creature.GetPower<NpChargePower>();
        if (power == null || power.Amount < amount) return false;
        var wasAtOrAbove = Current(creature) >= NpChargePower.ManifestThreshold;

        if (power.Amount == amount)
        {
            await PowerCmd.Remove(power);
        }
        else
        {
            await PowerCmd.ModifyAmount(choiceContext, power, -amount, creature, source);
        }

        await FgoSecondaryResources.SynchronizeNpFromLegacy(creature, source);

        // GaugeDropped SOLO en el CRUCE real (>=100 → below): no re-disparar si ya estabas debajo.
        if (wasAtOrAbove && Current(creature) < NpChargePower.ManifestThreshold)
        {
            await NotifyGaugeDropped(choiceContext, creature);
        }
        return true;
    }

    private static async Task NotifyGaugeFilled(PlayerChoiceContext choiceContext, Creature creature)
    {
        var contextualHandlers = GaugeFilledWithContext;
        if (contextualHandlers != null)
        {
            foreach (var handler in contextualHandlers.GetInvocationList()
                         .Cast<Func<PlayerChoiceContext, Creature, Task>>())
            {
                await handler(choiceContext, creature);
            }
        }

        var legacyHandlers = GaugeFilled;
        if (legacyHandlers != null)
        {
            foreach (var handler in legacyHandlers.GetInvocationList().Cast<Func<Creature, Task>>())
            {
                await handler(creature);
            }
        }
    }

    private static async Task NotifyGaugeDropped(PlayerChoiceContext choiceContext, Creature creature)
    {
        var contextualHandlers = GaugeDroppedWithContext;
        if (contextualHandlers != null)
        {
            foreach (var handler in contextualHandlers.GetInvocationList()
                         .Cast<Func<PlayerChoiceContext, Creature, Task>>())
            {
                await handler(choiceContext, creature);
            }
        }

        var legacyHandlers = GaugeDropped;
        if (legacyHandlers != null)
        {
            foreach (var handler in legacyHandlers.GetInvocationList().Cast<Func<Creature, Task>>())
            {
                await handler(creature);
            }
        }
    }
}
