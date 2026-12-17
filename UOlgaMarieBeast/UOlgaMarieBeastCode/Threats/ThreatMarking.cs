using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Powers;

namespace UOlgaMarieBeast.UOlgaMarieBeastCode.Threats;

/// <summary>
/// Marca las Amenazas para la Humanidad (acta §4): jefes siempre; Estrella (enemigos definidos fuera
/// del assembly del juego, o sea de otros mods) siempre; élites sólo como fallback cuando la run no
/// tiene ningún enemigo Estrella cargado (alcance de RUN: se mira el catálogo de modelos, no la
/// sala). Los Estrella reciben además el atributo Estrella vía <see cref="FgoAttributes"/>, que es un
/// diccionario estático de proceso → se desregistra al cerrar el combate (parche impl. 8).
/// </summary>
public static class ThreatMarking
{
    private static readonly HashSet<ModelId> RegisteredStars = [];
    private static bool? _customMonstersLoaded;

    public static bool HasThreat(Creature owner) =>
        owner.CombatState?.Enemies.Any(enemy => !enemy.IsDead && enemy.HasPower<ThreatToHumanityPower>()) == true;

    /// <summary>Un monstruo definido fuera del assembly del juego (BaseLib prefija sus ids).</summary>
    public static bool IsStar(Creature creature) =>
        creature.Monster is { } monster && monster.GetType().Assembly != typeof(MonsterModel).Assembly;

    /// <summary>¿Hay algún modelo de monstruo de otro mod cargado en esta sesión? (alcance de run)</summary>
    public static bool CustomMonstersLoaded()
    {
        _customMonstersLoaded ??= ModelDb.AllAbstractModelSubtypes.Any(type =>
            !type.IsAbstract && type.IsAssignableTo(typeof(MonsterModel)) &&
            type.Assembly != typeof(MonsterModel).Assembly);
        return _customMonstersLoaded.Value;
    }

    public static async Task MarkAsync(PlayerChoiceContext context, Creature owner)
    {
        var state = owner.CombatState;
        if (state == null) return;
        // Idempotente y sin depender de que U-Olga siga viva al cerrar el combate: los overrides de
        // atributo son estáticos de PROCESO y `AfterCombatEnd` no corre con ella muerta (§20.8).
        Clear();
        var roomType = state.Encounter?.RoomType;
        var eliteFallback = roomType == RoomType.Elite && !CustomMonstersLoaded();

        foreach (var enemy in state.Enemies.Where(enemy => !enemy.IsDead).ToList())
        {
            var star = IsStar(enemy);
            var qualifies = roomType == RoomType.Boss || star || eliteFallback;
            if (!qualifies) continue;
            if (!enemy.HasPower<ThreatToHumanityPower>())
                await PowerCmd.Apply<ThreatToHumanityPower>(context, enemy, 1m, owner, null, silent: true);
            if (star && RegisteredStars.Add(enemy.ModelId))
                FgoAttributes.RegisterOverride(enemy.ModelId, FgoAttribute.Star);
        }
    }

    /// <summary>Desregistra los atributos Estrella de este combate (idempotente).</summary>
    public static void Clear()
    {
        foreach (var id in RegisteredStars) FgoAttributes.RemoveOverride(id);
        RegisteredStars.Clear();
    }
}
