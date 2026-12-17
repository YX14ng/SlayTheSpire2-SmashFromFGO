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

    // (offset 2 libre: «perdiste Vida» vive en la presencia de ExposedPower, no en un bit de turno,
    // porque FgoTurnState se resetea al empezar TU turno y las lectoras la necesitan después de la
    // volea enemiga.)

    /// <summary>Pago de Vida imparable en curso (驚天動地): ningún lector factura.</summary>
    public const int PayingUnstoppable = 3;

    /// <summary>Procs de «Zona de Exclusión» este turno (0-2).</summary>
    public const int ExclusionZoneProcs = 4;
    public const int ExclusionZoneProcsWidth = 2;

    /// <summary>Ya llegó un Decreto a la mano este turno (máximo 1 por turno).</summary>
    public const int DecreeDelivered = 6;

    /// <summary>Regente del Planeta ya cobró su bono al primer Crítico de este turno.</summary>
    public const int RulerCritSpent = 7;

    /// <summary>Custodia de la Directora ya pagó la primera pérdida de Vida de este turno.</summary>
    public const int DirectorsCustodyPaid = 8;

    /// <summary>Protocolo de Emergencia ya pagó la primera pérdida de Vida de este turno.</summary>
    public const int EmergencyProtocolFired = 9;

    /// <summary>El Té de la Directora ya cobró la primera Arts de este turno.</summary>
    public const int DirectorsTeaArts = 10;

    /// <summary>La Balanza del Presupuesto ya cobró el primer gasto de 50★ de este turno.</summary>
    public const int BudgetScaleSpent = 11;

    /// <summary>Reasignación de Fondos ya devolvió Energía este turno, entre todas las copias.</summary>
    public const int FundReallocationEnergy = 12;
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

    /// <summary>Forcejeo Inútil ya entregó su única Fuerza de este combate.</summary>
    public const int FutileStrengthGranted = 4;
}
