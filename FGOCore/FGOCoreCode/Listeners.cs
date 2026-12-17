using System.Collections.Generic;
using MegaCrit.Sts2.Core.Entities.Creatures;

namespace FGOCore.FGOCoreCode;

/// <summary>Enumerates a creature's power and active relic listeners in combat order.</summary>
public static class Listeners
{
    /// <summary>Los powers del dueño que implementan <typeparamref name="T"/>.</summary>
    public static IEnumerable<T> PowersOf<T>(Creature creature) where T : class
    {
        foreach (var power in creature.Powers)
        {
            if (power is T match) yield return match;
        }
    }

    /// <summary>Las reliquias del jugador dueño que implementan <typeparamref name="T"/> (vacío si no hay jugador).</summary>
    public static IEnumerable<T> RelicsOf<T>(Creature creature) where T : class
    {
        var relics = creature.Player?.Relics;
        if (relics == null) yield break;
        foreach (var relic in relics)
        {
            if (!relic.IsMelted && relic is T match) yield return match;
        }
    }

    /// <summary>
    /// Powers Y reliquias del dueño que implementan <typeparamref name="T"/> (powers primero,
    /// luego reliquias — el orden que usaba <c>Lahmu.Devour</c> y <c>BlockRetention.Cap</c>).
    /// </summary>
    public static IEnumerable<T> Of<T>(Creature creature) where T : class
    {
        foreach (var power in creature.Powers)
        {
            if (power is T match) yield return match;
        }
        if (creature.Player?.Relics is not { } relics) yield break;
        foreach (var relic in relics)
        {
            if (!relic.IsMelted && relic is T match) yield return match;
        }
    }

    public static bool Any<T>(Creature creature) where T : class => First<T>(creature) is not null;

    /// <summary>El primero (power o reliquia) que implementa <typeparamref name="T"/>, o null.</summary>
    public static T? First<T>(Creature creature) where T : class
    {
        var powers = creature.Powers;
        for (var i = 0; i < powers.Count; i++)
        {
            if (powers[i] is T match) return match;
        }
        if (creature.Player?.Relics is not { } relics) return null;
        for (var i = 0; i < relics.Count; i++)
        {
            var relic = relics[i];
            if (!relic.IsMelted && relic is T match) return match;
        }
        return null;
    }

    /// <summary>
    /// Notifica de forma asíncrona y EN ORDEN a cada listener <typeparamref name="T"/> del dueño
    /// (powers, luego reliquias). Es el patrón exacto de <c>Lahmu.Devour</c> al avisar el devorar.
    /// </summary>
    public static async Task ForEachListener<T>(Creature creature, Func<T, Task> action) where T : class
    {
        // A callback can remove a later listener. Capture both collections before awaiting.
        List<T>? snapshot = null;
        var powers = creature.Powers;
        for (var i = 0; i < powers.Count; i++)
        {
            if (powers[i] is T match) (snapshot ??= []).Add(match);
        }
        if (creature.Player?.Relics is { } relics)
        {
            for (var i = 0; i < relics.Count; i++)
            {
                var relic = relics[i];
                if (!relic.IsMelted && relic is T match) (snapshot ??= []).Add(match);
            }
        }
        if (snapshot is null) return;
        foreach (var listener in snapshot)
        {
            await action(listener);
        }
    }

    /// <summary>Variante síncrona de <see cref="ForEachListener{T}"/> (acumular cap/suma/flag).</summary>
    public static void ForEach<T>(Creature creature, Action<T> action) where T : class
    {
        foreach (var power in creature.Powers)
        {
            if (power is T match) action(match);
        }
        if (creature.Player?.Relics is not { } relics) return;
        foreach (var relic in relics)
        {
            if (!relic.IsMelted && relic is T match) action(match);
        }
    }
}
