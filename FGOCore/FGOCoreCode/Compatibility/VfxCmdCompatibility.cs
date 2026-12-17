using System.Reflection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;

namespace FGOCore.FGOCoreCode.Compatibility;

/// <summary>Bind once: 0.113 added an optional argument but removed the old CLR signature.</summary>
public static class VfxCmdCompatibility
{
    private static readonly Action<Creature, string> PlayAtCenter = BindCenter();

    public static void PlayOnCreatureCenter(Creature creature, string path) =>
        PlayAtCenter(creature, path);

    private static Action<Creature, string> BindCenter()
    {
        const BindingFlags flags = BindingFlags.Public | BindingFlags.Static;
        var current = typeof(VfxCmd).GetMethod(nameof(VfxCmd.PlayOnCreatureCenter), flags, null,
            [typeof(Creature), typeof(string), typeof(bool)], null);
        if (current is not null)
        {
            var invoke = current.CreateDelegate<Action<Creature, string, bool>>();
            return (creature, path) => invoke(creature, path, false);
        }

        var legacy = typeof(VfxCmd).GetMethod(nameof(VfxCmd.PlayOnCreatureCenter), flags, null,
            [typeof(Creature), typeof(string)], null)
            ?? throw new MissingMethodException(typeof(VfxCmd).FullName, nameof(VfxCmd.PlayOnCreatureCenter));
        return legacy.CreateDelegate<Action<Creature, string>>();
    }
}
