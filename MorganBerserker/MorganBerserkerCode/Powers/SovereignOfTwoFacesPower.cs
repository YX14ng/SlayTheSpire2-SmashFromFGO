using System.Linq;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace MorganBerserker.MorganBerserkerCode.Powers;

/// <summary>
/// Soberana de Dos Rostros (双面君主) — rediseño 2026-06-15 (swap Estrellas→Maldición): whenever
/// you change form: draw 2 and NP +10 (premia la danza Caster↔Berserker, el corazón del motor).
/// RE-POOL V2 (J1-9/J2-9/J3-7, el cap más estricto del panel): máximo Amount veces por turno
/// (2 base, 3 mejorada) — sin el cap, el toggle común nuevo la volvía un motor de robo sin freno.
/// Usos en SovereignUsesPower; migra los antiguos bits 7-8 sin limitar el cap apilado a 3.
/// Notified by FGOCore's FormSwitch via IFormChangeListener.
/// </summary>
public sealed class SovereignOfTwoFacesPower : MorganPower, IFormChangeListener
{
    public const int Draws = 2;
    public const int NpGain = 10;

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public async Task OnFormChanged(PlayerChoiceContext? choiceContext)
    {
        var context = choiceContext ?? new BlockingPlayerChoiceContext();
        var counter = Owner.GetPower<SovereignUsesPower>();
        var legacyUsed = FgoCombatState.GetTurn(Owner, 7, 2);
        if (legacyUsed > 0)
        {
            // Old combat snapshots only have bits 7-8. Once the dedicated counter exists it
            // is authoritative: never add the old value a second time after restoring a save.
            if (counter == null)
            {
                counter = await PowerCmd.Apply<SovereignUsesPower>(
                    context, Owner, legacyUsed, Owner, null, silent: true);
            }
            await FgoCombatState.SetTurn(context, Owner, 7, 0, null, 2);
        }

        if ((counter?.Amount ?? 0) >= Amount) return;
        if (counter == null)
        {
            await PowerCmd.Apply<SovereignUsesPower>(
                context, Owner, 1m, Owner, null, silent: true);
        }
        else
        {
            await PowerCmd.ModifyAmount(context, counter, 1m, Owner, null, silent: true);
        }
        Flash();
        var player = Owner.Player;
        if (choiceContext != null && player?.PlayerCombatState is { } playerCombatState)
        {
            // Preserve the existing form-trigger draw rule: only cards already in the draw
            // pile are eligible. A nested form change must not initiate a reshuffle.
            var inDeck = playerCombatState.DrawPile.Cards.Count;
            var toDraw = System.Math.Min(Draws, inDeck);
            if (toDraw > 0)
            {
                await CardPileCmd.Draw(choiceContext, toDraw, player);
            }
        }
        await NpCharge.Gain(context, Owner, NpGain, null);
    }
}
