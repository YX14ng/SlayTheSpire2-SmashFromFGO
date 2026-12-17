using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace ArtoriaCaster.ArtoriaCasterCode.Powers;

/// <summary>
/// Recarga de Hechizos (Append 5) — las primeras <see cref="PowerModel.Amount"/> Habilidades que
/// jugás cada turno cuestan 1⚡ menos. Usa el hook vanilla TryModifyEnergyCostInCombat (patrón
/// FreeSkillPower: el costo se captura antes de BeforeCardPlayed, así que marcar el contador ahí
/// no le quita el descuento a la propia carta jugada). Los usos viven en SpellReloadingUsesPower
/// para admitir el cap apilado completo; los antiguos bits 9-10 se migran al primer uso.
/// </summary>
public sealed class SpellReloadingPower : ArtoriaPower
{
    private const int StateOffset = 9;
    private const int StateWidth = 2;

    public override PowerType Type => PowerType.Buff;

    // Counter: el icono muestra cuántas Habilidades por turno reciben el descuento (1 base, 2 con
    // la carta mejorada; dos copias también apilan a 2).
    public override PowerStackType StackType => PowerStackType.Counter;

    // Previews only read state. Old snapshots keep their spent budget until the first play
    // migrates it; a dedicated counter, when present, is always authoritative.
    private int UsedThisTurn => Owner.GetPower<SpellReloadingUsesPower>()?.Amount ??
        FgoCombatState.GetTurn(Owner, StateOffset, StateWidth);

    public override bool TryModifyEnergyCostInCombat(CardModel card, decimal originalCost, out decimal modifiedCost)
    {
        modifiedCost = originalCost;
        if (card.Owner.Creature != Owner) return false;
        if (card.Type != CardType.Skill) return false;
        if (card.Pile?.Type is not (PileType.Hand or PileType.Play)) return false;
        if (UsedThisTurn >= Amount) return false;

        modifiedCost = Math.Max(0m, originalCost - 1m);
        return true;
    }

    public override async Task BeforeCardPlayed(CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner.Creature != Owner || cardPlay.Card.Type != CardType.Skill) return;
        if (cardPlay.Card.Pile?.Type is not (PileType.Hand or PileType.Play)) return;
        if (!NpCharge.CanFundPlay(Owner, cardPlay.Card)) return;

        var context = new BlockingPlayerChoiceContext();
        var counter = Owner.GetPower<SpellReloadingUsesPower>();
        var legacyUsed = FgoCombatState.GetTurn(Owner, StateOffset, StateWidth);
        if (legacyUsed > 0)
        {
            if (counter == null)
            {
                counter = await PowerCmd.Apply<SpellReloadingUsesPower>(
                    context, Owner, legacyUsed, Owner, cardPlay.Card, silent: true);
            }
            await FgoCombatState.SetTurn(
                context, Owner, StateOffset, 0, cardPlay.Card, StateWidth);
        }

        if ((counter?.Amount ?? 0) >= Amount) return;
        if (counter == null)
        {
            await PowerCmd.Apply<SpellReloadingUsesPower>(
                context, Owner, 1m, Owner, cardPlay.Card, silent: true);
        }
        else
        {
            await PowerCmd.ModifyAmount(
                context, counter, 1m, Owner, cardPlay.Card, silent: true);
        }
        Flash();
    }
}
