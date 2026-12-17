using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;

namespace MordredSaber.MordredSaberCode.Powers;

/// <summary>
/// Odio Acumulado (积怨, §5.2) — cada vez que perdés Vida ganás <see cref="NpPerLoss"/> de Carga NP
/// (10), con tope <see cref="MaxProcsPerTurn"/> activaciones/turno (2; up 3). DESIGN-MORDRED §5.2:
/// cada sangrado paga DOS economías con la starter (la starter da ★ por pérdida de Vida, este
/// poder da NP) — el odio se recicla. Reacciona a CUALQUIER pérdida de Vida (golpe enemigo o
/// auto-daño de cartas como Mandoble Orgulloso/Berrinche Real), espejo de la conversión de la
/// reliquia «Clarent, la Espada Robada» (AfterCurrentHpChanged + cap por turno + reset al inicio).
/// El tope es campo settable que fija la carta desde su DynamicVar; Amount es el conteo de stacks.
/// </summary>
public sealed class AccumulatedHatredPower : MordredPower
{
    public const int NpPerLoss = 10;
    private const int LegacyStateOffset = 3;
    private const int LegacyStateWidth = 2;

    public int MaxProcsPerTurn = 2; // up 3

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override bool ShouldScaleInMultiplayer => false;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<NpChargePower>()];

    public override async Task AfterCurrentHpChanged(Creature creature, decimal delta)
    {
        if (creature != Owner || delta >= 0) return;
        if (!CombatManager.Instance.IsInProgress) return;
        var context = new BlockingPlayerChoiceContext();
        var counter = Owner.GetPower<AccumulatedHatredUsesPower>();
        var legacyUsed = FgoCombatState.GetTurn(Owner, LegacyStateOffset, LegacyStateWidth);
        if (legacyUsed > 0)
        {
            // The dedicated counter is authoritative when both representations exist.
            // Clear only this power's old slot; neighbouring turn flags retain their values.
            if (counter == null)
            {
                counter = await PowerCmd.Apply<AccumulatedHatredUsesPower>(
                    context, Owner, legacyUsed, Owner, null, silent: true);
            }
            await FgoCombatState.SetTurn(
                context, Owner, LegacyStateOffset, 0, null, LegacyStateWidth);
        }

        if ((counter?.Amount ?? 0) >= MaxProcsPerTurn) return;
        if (counter == null)
        {
            await PowerCmd.Apply<AccumulatedHatredUsesPower>(
                context, Owner, 1m, Owner, null, silent: true);
        }
        else
        {
            await PowerCmd.ModifyAmount(context, counter, 1m, Owner, null, silent: true);
        }
        Flash();
        // x Amount (audit 2026-07-05): apilar copias no hacia NADA — ahora cada stack suma su NP
        // por proc (el cap de procs por turno se mantiene).
        await NpCharge.Gain(context, Owner, NpPerLoss * (int)Math.Max(1m, Amount), null);
    }
}
