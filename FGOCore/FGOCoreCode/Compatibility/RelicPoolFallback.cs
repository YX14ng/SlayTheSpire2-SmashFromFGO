using System.Reflection.Emit;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models;

namespace FGOCore.FGOCoreCode.Compatibility;

/// <summary>
/// RelicModel.Pool hace First() sobre ModelDb.AllRelicPools y tira InvalidOperationException para
/// cualquier reliquia que no esté en un pool — el caso de TODAS las reliquias de personajes custom
/// (RitsuLib ya lo advierte al cargar: "not contained in any relic pool"). El juego llama Pool
/// incondicionalmente desde DynamicDescription/HoverTip, así que hoverear una reliquia FGO en el
/// inventario rompía el tooltip y llenaba el log (visto en reportes de jugadores, MAIN v0.107.1).
/// No registramos pools nuevos porque los RelicPool gobiernan los drops de recompensas; sólo
/// amortiguamos la lectura: reliquias que sí tienen pool no cambian en nada.
/// </summary>
[HarmonyPatch(typeof(RelicModel), "get_Pool")]
internal static class RelicPoolFallback
{
    private static readonly HashSet<string> LoggedRelicIds = [];

    [HarmonyTranspiler]
    private static IEnumerable<CodeInstruction> SupplyFallbackPool(IEnumerable<CodeInstruction> instructions)
    {
        var first = ((Func<IEnumerable<RelicPoolModel>, Func<RelicPoolModel, bool>, RelicPoolModel>)Enumerable.First).Method;
        var findPool = AccessTools.DeclaredMethod(typeof(RelicPoolFallback), nameof(FindPool));
        foreach (var instruction in instructions)
        {
            if (instruction.Calls(first))
            {
                yield return new CodeInstruction(OpCodes.Ldarg_0).MoveLabelsFrom(instruction);
                yield return new CodeInstruction(OpCodes.Call, findPool);
            }
            else
            {
                yield return instruction;
            }
        }
    }

    private static RelicPoolModel FindPool(IEnumerable<RelicPoolModel> pools, Func<RelicPoolModel, bool> containsRelic, RelicModel relic)
    {
        var pool = pools.FirstOrDefault(containsRelic);
        if (pool != null) return pool;

        // Canonical relics in the compendium have no owner. For a run instance
        // its character's pool supplies the appropriate energy icon for the tooltip.
        var fallback = (relic.IsMutable ? relic.Owner : null)?.Character?.RelicPool ?? pools.First();
        var id = relic.Id.ToString();
        lock (LoggedRelicIds)
        {
            if (LoggedRelicIds.Add(id))
                MainFile.Logger.Info(
                    $"Relic '{id}' no pertenece a ningún relic pool; usando '{fallback.Id}' para su tooltip.");
        }

        return fallback;
    }
}
