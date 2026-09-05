using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Saves;
using STS2RitsuLib;
using STS2RitsuLib.Data;
using STS2RitsuLib.Utils.Persistence;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Character;

namespace UOlgaMarieBeast.UOlgaMarieBeastCode.Meta;

/// <summary>
/// Metaprogresión 追加技能 (acta §6): store por perfil + acreditación al fin de run.
/// Ritmo: victoria = 1 punto libre (desbloquear o subir); derrota habiendo llegado al Acto 3 = 1
/// punto de sólo desbloqueo; abandono = nada. Candados (parche impl. 7): idempotencia por run
/// (StartTime), sólo runs Standard (ni Daily ni Custom), y sólo si la run tenía a U-Olga.
/// </summary>
public static class OlgaProgress
{
    public const string Key = "appends";
    private const string FileName = "uolga_appends";
    private const int ActThreeIndex = 2; // 0-based

    private static bool _registered;

    public static void Register()
    {
        if (_registered) return;
        _registered = true;
        ModDataStore.For(MainFile.ModId).Register<OlgaAppendsData>(
            Key, FileName, SaveScope.Profile, () => new OlgaAppendsData(), true, null, null);
        RitsuLibFramework.SubscribeLifecycle<RunEndedEvent>(OnRunEnded, false);
    }

    public static OlgaAppendsData? Get()
    {
        try
        {
            return ModDataStore.For(MainFile.ModId).Get<OlgaAppendsData>(Key);
        }
        catch (Exception e)
        {
            MainFile.Logger.Error($"OlgaProgress: no se pudo leer el progreso ({e.Message})");
            return null;
        }
    }

    public static void Save()
    {
        try
        {
            ModDataStore.For(MainFile.ModId).Save(Key);
        }
        catch (Exception e)
        {
            MainFile.Logger.Error($"OlgaProgress: no se pudo guardar el progreso ({e.Message})");
        }
    }

    /// <summary>Máscara de appends del perfil actual (0 si no hay datos).</summary>
    public static int CurrentMask() => Get()?.Mask ?? 0;

    private static void OnRunEnded(RunEndedEvent ended)
    {
        try
        {
            AwardFor(ended.Run, ended.IsVictory, ended.IsAbandoned);
        }
        catch (Exception e)
        {
            MainFile.Logger.Error($"OlgaProgress: error acreditando el fin de run ({e.Message})");
        }
    }

    /// <summary>Acredita puntos por una run terminada. Devuelve true si acreditó algo.</summary>
    public static bool AwardFor(SerializableRun run, bool isVictory, bool isAbandoned)
    {
        if (isAbandoned) return false;
        if (run.GameMode != GameMode.Standard) return false;
        var olgaId = ModelDb.GetId<Olga>();
        if (run.Players == null || !run.Players.Any(player => player.CharacterId == olgaId)) return false;

        var data = Get();
        if (data == null) return false;
        if (data.LastAwardedRunStart == run.StartTime && run.StartTime != 0) return false;

        if (isVictory) data.FreePoints++;
        else if (run.CurrentActIndex >= ActThreeIndex) data.UnlockPoints++;
        else return false;

        data.LastAwardedRunStart = run.StartTime;
        Save();
        return true;
    }

    /// <summary>Desbloquea (nivel 0→1, con punto libre o de desbloqueo) o sube (1→2, sólo libre).</summary>
    public static bool TryRaise(AppendKind kind)
    {
        var data = Get();
        if (data == null) return false;
        var index = (int)kind;
        while (data.Levels.Count < OlgaAppends.Count) data.Levels.Add(0);
        var level = data.Levels[index];
        if (level >= OlgaAppends.MaxLevel) return false;
        if (level == 0)
        {
            if (data.UnlockPoints > 0) data.UnlockPoints--;
            else if (data.FreePoints > 0) data.FreePoints--;
            else return false;
        }
        else
        {
            if (data.FreePoints <= 0) return false;
            data.FreePoints--;
        }
        data.Levels[index] = level + 1;
        Save();
        return true;
    }

    public static bool CanRaise(AppendKind kind, OlgaAppendsData data)
    {
        var level = (int)kind < data.Levels.Count ? data.Levels[(int)kind] : 0;
        if (level >= OlgaAppends.MaxLevel) return false;
        return level == 0 ? data.HasPoints : data.FreePoints > 0;
    }
}
