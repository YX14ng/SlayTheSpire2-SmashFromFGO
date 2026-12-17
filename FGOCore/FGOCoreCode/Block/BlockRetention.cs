using MegaCrit.Sts2.Core.Commands;
using FGOCore.FGOCoreCode.Compatibility;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.ValueProps;

namespace FGOCore.FGOCoreCode.Block;

/// <summary>
/// Single source of truth for how much Block a creature retains at the start of its turn.
/// The game picks ONE block-clear preventer, so every preventer (relic, Bulwark power)
/// delegates here and the result is identical no matter which one runs.
/// Cap = Bulwark stacks + MAX over all <see cref="IBlockRetentionSource"/> (relics and powers).
/// </summary>
public static class BlockRetention
{
    public static decimal Cap(Creature creature)
    {
        decimal best = 0m;

        // The engine chooses a single block-clear preventer. Include vanilla sources
        // so the retained amount is independent of which preventer ran.
        var powers = creature.Powers;
        for (var i = 0; i < powers.Count; i++)
        {
            var power = powers[i];
            if (power is BarricadePower or BlurPower or BurrowedPower) return decimal.MaxValue;
            if (power is IBlockRetentionSource source)
            {
                best = Math.Max(best, source.RetentionCap(creature));
                if (best == decimal.MaxValue) return best;
            }
        }

        if (creature.Player?.Relics is { } relics)
        {
            for (var i = 0; i < relics.Count; i++)
            {
                var relic = relics[i];
                if (relic.IsMelted) continue;
                if (relic is SturdyClamp) best = Math.Max(best, 10m);
                if (relic is IBlockRetentionSource source)
                {
                    best = Math.Max(best, source.RetentionCap(creature));
                    if (best == decimal.MaxValue) return best;
                }
            }
        }

        return creature.GetPowerAmount<BulwarkPower>() + best;
    }

    /// <summary>Reduce current Block down to the retention cap (called after a prevented clear).</summary>
    public static async Task Enforce(Creature creature)
    {
        var block = creature.Block;
        if (block == 0) return;

        var cap = Cap(creature);
        if (block > cap)
        {
            await CreatureCmdCompatibility.LoseBlock(creature, block - cap);
        }
    }

    /// <summary>Gain Block that persists between turns (Bulwark): block + matching Bulwark stacks.
    /// <paramref name="choiceContext"/>: si el caller corre en un hook de borde de turno, pasá el
    /// contexto del hook (sincronizado); un contexto fresco solo para caminos fuera de hooks.</summary>
    public static async Task GainBulwarkBlock(CardModel card, Creature creature, BlockVar blockVar, CardPlay? cardPlay, PlayerChoiceContext? choiceContext = null)
    {
        var gained = await CreatureCmd.GainBlock(creature, blockVar, cardPlay);
        if (gained > 0)
        {
            await PowerCmd.Apply<BulwarkPower>(choiceContext ?? new BlockingPlayerChoiceContext(), creature, gained, creature, card);
        }
    }

    /// <summary>Bulwark Block from a flat amount (powers, relics). Ver nota de contexto arriba.</summary>
    public static async Task GainBulwarkBlock(CardModel? source, Creature creature, decimal amount, ValueProp props = ValueProp.Move, PlayerChoiceContext? choiceContext = null)
    {
        var gained = await CreatureCmd.GainBlock(creature, amount, props, null);
        if (gained > 0)
        {
            await PowerCmd.Apply<BulwarkPower>(choiceContext ?? new BlockingPlayerChoiceContext(), creature, gained, creature, source);
        }
    }
}
