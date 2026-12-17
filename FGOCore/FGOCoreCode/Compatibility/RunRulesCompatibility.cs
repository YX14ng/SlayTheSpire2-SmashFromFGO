using System.Reflection;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Saves;

namespace FGOCore.FGOCoreCode.Compatibility;

/// <summary>Reglas de run cuya representación cambió entre MAIN y BETA.</summary>
public static class RunRulesCompatibility
{
    private static readonly Func<SerializableRun, bool> ReadIsCustomGame = CreateCustomGameReader();

    /// <summary>
    /// BETA 0.113.1 separa el modo de juego de la personalización: una run Standard puede ser
    /// personalizada. Resolver el getter una sola vez permite usar el mismo artefacto en MAIN,
    /// donde la distinción todavía vive en GameMode.Custom.
    /// </summary>
    public static bool IsCustomGame(SerializableRun run) => ReadIsCustomGame(run);

    private static Func<SerializableRun, bool> CreateCustomGameReader()
    {
        var property = typeof(SerializableRun).GetProperty("IsCustomGame", BindingFlags.Public | BindingFlags.Instance);
        if (property?.GetMethod is { } getter)
            return getter.CreateDelegate<Func<SerializableRun, bool>>();

        // El valor numérico de Custom pasó a significar Dread. Sólo el runtime anterior,
        // identificado por la ausencia del getter, usa el miembro legacy resuelto por nombre.
        if (Enum.TryParse<GameMode>("Custom", out var customMode))
            return run => run.GameMode == customMode;

        throw new MissingMemberException(typeof(SerializableRun).FullName, "IsCustomGame");
    }
}
