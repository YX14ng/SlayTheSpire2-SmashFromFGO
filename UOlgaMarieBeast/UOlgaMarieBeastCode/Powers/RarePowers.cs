using FGOCore.FGOCoreCode.Cleanse;
using MegaCrit.Sts2.Core.Entities.Powers;

namespace UOlgaMarieBeast.UOlgaMarieBeastCode.Powers;

/// <summary>
/// Autoridad Delegada (rara, ex «Ultra Manifiesto» — balance 15): tus Decretos pegan +!Amount!.
/// Mejorada: además, al jugar un Decreto ganás 10 Estrellas de Crítico (<see cref="StarsOnDecree"/>).
/// El Decreto lo lee al computar su daño (cap +15 interno, Lote 2).
/// </summary>
public sealed class DelegatedAuthorityPower : OlgaPower
{
    public const int StarsOnDecree = 10;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override bool ShouldScaleInMultiplayer => false;

    /// <summary>La versión mejorada de la carta activa el rider de estrellas.</summary>
    public bool GrantsStars { get; set; }
}
