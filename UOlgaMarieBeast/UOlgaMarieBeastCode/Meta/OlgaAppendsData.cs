namespace UOlgaMarieBeast.UOlgaMarieBeastCode.Meta;

/// <summary>
/// Progreso entre runs de U-Olga, guardado POR PERFIL por RitsuLib (<c>ModDataStore</c>,
/// <c>SaveScope.Profile</c>). Editable a mano y se acepta: cero anti-cheat (acta §6.i).
/// </summary>
public sealed class OlgaAppendsData
{
    public int SchemaVersion { get; set; } = 1;

    /// <summary>Nivel 0-2 de cada append, en el orden de <see cref="AppendKind"/>.</summary>
    public List<int> Levels { get; set; } = [0, 0, 0, 0, 0];

    /// <summary>Puntos libres (victorias): desbloquean o suben a nivel alto.</summary>
    public int FreePoints { get; set; }

    /// <summary>Puntos de sólo desbloqueo (derrotas llegando al Acto 3).</summary>
    public int UnlockPoints { get; set; }

    /// <summary>Guard de idempotencia: StartTime de la última run acreditada.</summary>
    public long LastAwardedRunStart { get; set; }

    public int Mask => OlgaAppends.Encode(Levels);
    public bool HasPoints => FreePoints > 0 || UnlockPoints > 0;
}
