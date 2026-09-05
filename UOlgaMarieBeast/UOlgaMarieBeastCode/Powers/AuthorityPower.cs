using BaseLib.Patches.Localization;
using FGOCore.FGOCoreCode.Cleanse;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Cards.Special;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Extensions;

namespace UOlgaMarieBeast.UOlgaMarieBeastCode.Powers;

/// <summary>Reacciona a la apertura de una ventana de Autoridad (p. ej. Garantía de Cumplimiento).</summary>
public interface IAuthorityListener
{
    Task AfterAuthorityOpened(PlayerChoiceContext context, Creature owner, int charges, int tier, CardModel? source);
}

/// <summary>
/// Autoridad (権能) — el controlador visible de la mecánica grande 1 (acta §2 + parches 5/41). Contador =
/// cargas (Decretos que faltan entregar); <c>Tier</c> = Carga NP consumida al convertir (fija el daño
/// del Decreto); <c>TurnsLeft</c> = reloj de 5 turnos. Entrega como máximo 1 Decreto por turno al
/// empezar tu turno; al agotar cargas o reloj se cierra y agota los Decretos no jugados. Re-convertir
/// REEMPLAZA la ventana: <see cref="Authority.Open"/> reescribe los tres valores explícitamente
/// (StackType.Single no lo hace solo — hecho verificado 2 del plan). Es recurso: no lo limpian los cleanse.
/// </summary>
public sealed class AuthorityPower : OlgaPower, IResourcePower, IAddDumbVariablesToPowerDescription
{
    public const int ChargesPerTier = 50;
    public const int MaxCharges = 5;
    public const int WindowTurns = 5;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override bool ShouldScaleInMultiplayer => false;

    /// <summary>Carga NP consumida al abrir la ventana (magnitud del Decreto). El combate no se
    /// serializa (FINDINGS), así que un campo del power alcanza.</summary>
    public int Tier { get; set; }

    /// <summary>Turnos que le quedan a la ventana.</summary>
    public int TurnsLeft { get; set; }

    /// <summary>Flash público para el helper estático (Flash es protegido en PowerModel).</summary>
    public void Announce() => Flash();

    /// <summary>
    /// P4: el reloj y la magnitud se imprimen en el tooltip. Va por
    /// <c>IAddDumbVariablesToPowerDescription</c> de BaseLib (postfix sobre el
    /// <c>AddDumbVariablesToDescription</c> privado de <c>PowerModel</c>, verificado en
    /// <c>PowerModelLocPatch</c>): cubre las DOS ramas del tooltip, la smart y la plana, mientras
    /// que <c>CanonicalVars</c> sólo llega a la smart. Sobre el modelo canónico (el tooltip que
    /// cuelga de una carta fuera de la ventana) los campos valen 0, así que se cae al valor
    /// impreso del diseño: 5 turnos y la magnitud mínima.
    /// </summary>
    public void AddDumbVariablesToPowerDescription(LocString description)
    {
        description.Add("Turns", IsMutable && TurnsLeft > 0 ? TurnsLeft : WindowTurns);
        description.Add("Magnitude", DecreeCard.BaseDamage(IsMutable ? Tier : 0));
    }

    public override async Task BeforeSideTurnStart(
        PlayerChoiceContext context, CombatSide side,
        IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (!participants.Contains(Owner) || Owner.IsDead) return;
        if (Amount > 0)
        {
            await Authority.DeliverDecree(context, Owner, this, null);
        }
        TurnsLeft--;
        if (Amount <= 0 || TurnsLeft <= 0)
        {
            await Authority.Close(context, Owner, null);
        }
    }
}

/// <summary>Helper único de la Autoridad: abrir (convertir), entregar un Decreto, cerrar.</summary>
public static class Authority
{
    public static AuthorityPower? Of(Creature owner) => owner.GetPower<AuthorityPower>();

    public static int ChargesFor(int tier) =>
        Math.Clamp(tier / AuthorityPower.ChargesPerTier, 0, AuthorityPower.MaxCharges);

    /// <summary>
    /// Convierte <paramref name="tier"/> de Carga NP en una ventana de Autoridad. Si ya hay una
    /// ventana activa, la REEMPLAZA (los Decretos pendientes se agotan). Entrega el primer Decreto
    /// en el acto si todavía no llegó uno este turno.
    /// </summary>
    public static async Task Open(PlayerChoiceContext context, Creature owner, int tier, CardModel? source)
    {
        var charges = ChargesFor(tier);
        if (charges <= 0) return;

        await ExhaustPendingDecrees(context, owner);
        var power = Of(owner);
        if (power == null)
        {
            await PowerCmd.Apply<AuthorityPower>(context, owner, charges, owner, source);
            power = Of(owner);
            if (power == null) return;
        }
        else if (power.Amount != charges)
        {
            await PowerCmd.ModifyAmount(context, power, charges - power.Amount, owner, source, silent: true);
        }
        power.Tier = tier;
        power.TurnsLeft = AuthorityPower.WindowTurns;
        power.Announce();

        await Listeners.ForEachListener<IAuthorityListener>(
            owner, listener => listener.AfterAuthorityOpened(context, owner, charges, tier, source));

        if (FgoCombatState.GetTurn(owner, OlgaTurnBits.DecreeDelivered) == 0)
        {
            await DeliverDecree(context, owner, power, source);
        }
    }

    /// <summary>Manifiesta UN Decreto (en área como Protectora), consume una carga y marca el turno.</summary>
    public static async Task DeliverDecree(
        PlayerChoiceContext context, Creature owner, AuthorityPower power, CardModel? source)
    {
        if (owner.Player is not { } player || owner.CombatState is not { } state) return;
        if (power.Amount <= 0) return;

        CardModel card = owner.HasPower<GuardianFormPower>()
            ? state.CreateCard(ModelDb.Card<AreaDecree>(), player)
            : state.CreateCard(ModelDb.Card<Decree>(), player);
        if (card is DecreeCard decree) decree.Bake(power.Tier);

        await FgoCombatState.SetTurn(context, owner, OlgaTurnBits.DecreeDelivered, 1, source);
        await PowerCmd.ModifyAmount(context, power, -1m, owner, source, silent: true);
        await ManifestCards.ManifestToHand(owner, card);
    }

    /// <summary>Cierra la ventana: quita el controlador y agota los Decretos que quedaron sin jugar.</summary>
    public static async Task Close(PlayerChoiceContext context, Creature owner, CardModel? source)
    {
        if (Of(owner) is { } power) await PowerCmd.Remove(power);
        await ExhaustPendingDecrees(context, owner);
    }

    private static async Task ExhaustPendingDecrees(PlayerChoiceContext context, Creature owner)
    {
        if (owner.Player is not { } player) return;
        foreach (var pile in new[] { PileType.Hand, PileType.Draw, PileType.Discard })
        {
            // El Decreto de emergencia del Alzarse (P2) no es de la ventana: sobrevive al cierre.
            foreach (var card in pile.GetPile(player).Cards
                         .Where(card => card is DecreeCard { FromEmergency: false }).ToList())
            {
                await CardCmdCompatibility.Exhaust(context, card, skipVisuals: true);
            }
        }
    }
}
