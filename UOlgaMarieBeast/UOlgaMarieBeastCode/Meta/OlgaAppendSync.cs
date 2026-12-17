using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions;
using MegaCrit.Sts2.Core.Multiplayer.Game;
using MegaCrit.Sts2.Core.Runs;

namespace UOlgaMarieBeast.UOlgaMarieBeastCode.Meta;

/// <summary>Foto del perfil que viaja como estado de run; nunca se consulta el perfil de otro jugador.</summary>
public readonly record struct OlgaAppendSnapshot(int Mask, int FreePoints, int UnlockPoints)
{
    public static OlgaAppendSnapshot Unavailable => new(OlgaAppends.Unset, -1, -1);
    public bool IsAvailable => Mask >= 0 && FreePoints >= 0 && UnlockPoints >= 0;
    public bool HasPoints => FreePoints > 0 || UnlockPoints > 0;

    public bool CanRaise(AppendKind kind) => IsAvailable && OlgaAppends.Level(Mask, kind) switch
    {
        0 => HasPoints,
        1 => FreePoints > 0,
        _ => false
    };

    public static OlgaAppendSnapshot ReadProfile()
    {
        try
        {
            return OlgaProgress.Get() is { } data
                ? new(data.Mask, Math.Max(0, data.FreePoints), Math.Max(0, data.UnlockPoints))
                : Unavailable;
        }
        catch (Exception e)
        {
            MainFile.Logger.Error($"OlgaAppendSync: perfil invalido ({e.Message})");
            return Unavailable;
        }
    }

    public static OlgaAppendSnapshot FromIndexes(IReadOnlyList<int> values)
    {
        if (values.Count != 3 || values[0] < 0 || values[1] < 0 || values[2] < 0) return Unavailable;
        // El perfil editable ya se normaliza mediante Encode. Aplicar el mismo rango al recibirlo.
        var levels = Enumerable.Range(0, OlgaAppends.Count)
            .Select(i => OlgaAppends.Level(values[0], (AppendKind)i)).ToArray();
        return new(OlgaAppends.Encode(levels), values[1], values[2]);
    }
}

/// <summary>
/// Usa el canal vanilla de elecciones con tres enteros. Invocar sólo después de Launch:
/// PlayerChoiceMessage se almacena en buffer durante FinalizeStartingRelics y esperarlo allí
/// bloquearía el arranque. La foto se obtiene fuera de combate y queda en el estado inicial de
/// sus replays; no se leen perfiles ni se esperan elecciones durante una reproducción.
/// </summary>
public static class OlgaAppendSync
{
    public static async Task<OlgaAppendSnapshot> Exchange(
        Player owner, Func<OlgaAppendSnapshot> readLocal)
    {
        var manager = RunManager.Instance;
        if (manager.NetService.Type == NetGameType.Replay) return OlgaAppendSnapshot.Unavailable;
        var sync = manager.PlayerChoiceSynchronizer;
        var choiceId = sync.ReserveChoiceId(owner);
        if (manager.NetService.NetId == owner.NetId)
        {
            OlgaAppendSnapshot snapshot;
            try { snapshot = readLocal(); }
            catch (Exception e)
            {
                MainFile.Logger.Error($"OlgaAppendSync: no se pudo actualizar el perfil ({e.Message})");
                snapshot = OlgaAppendSnapshot.Unavailable;
            }
            sync.SyncLocalChoice(owner, choiceId,
                PlayerChoiceResult.FromIndexes([snapshot.Mask, snapshot.FreePoints, snapshot.UnlockPoints]));
            return snapshot;
        }
        return OlgaAppendSnapshot.FromIndexes((await sync.WaitForRemoteChoice(owner, choiceId)).AsIndexes());
    }
}
