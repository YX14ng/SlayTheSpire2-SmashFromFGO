namespace UOlgaMarieBeast.UOlgaMarieBeastCode.Extensions;

/// <summary>
/// Mapa de bits de <see cref="FgoCombatState"/> propio de U-Olga. Los mods pueden reutilizar offsets
/// entre sí (cada criatura pertenece a un solo personaje); lo único que importa es no solaparse
/// ACÁ. Techo de la clase: 29 bits.
/// </summary>
public static class OlgaTurnBits
{
    /// <summary>Golpes cobrados por el Reactor de Maná este turno (0-3).</summary>
    public const int StarterProcs = 0;
    public const int StarterProcsWidth = 2;

    /// <summary>Perdiste Vida este turno (cualquier origen salvo el pago imparable).</summary>
    public const int LostHp = 2;

    /// <summary>Pago de Vida imparable en curso (驚天動地): ningún lector factura.</summary>
    public const int PayingUnstoppable = 3;

    /// <summary>Procs de «Zona de Exclusión» este turno (0-2).</summary>
    public const int ExclusionZoneProcs = 4;
    public const int ExclusionZoneProcsWidth = 2;

    /// <summary>Ya llegó un Decreto a la mano este turno (máximo 1 por turno).</summary>
    public const int DecreeDelivered = 6;
}

public static class OlgaCombatBits
{
    /// <summary>驚天動地 ya usada en este combate.</summary>
    public const int EarthShatteringUsed = 0;

    /// <summary>«Seguro Laboral de Chaldea» ya pagó en este combate.</summary>
    public const int StaffInsuranceUsed = 1;

    /// <summary>El medidor ya se consumió al menos una vez (NP o conversión).</summary>
    public const int MeterConsumed = 2;

    /// <summary>El append 技能再装填 ya entregó su arranque en este combate.</summary>
    public const int AppendReloadFired = 3;
}
