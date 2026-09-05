using FGOCore.FGOCoreCode.Cleanse;
using MegaCrit.Sts2.Core.Entities.Powers;

namespace UOlgaMarieBeast.UOlgaMarieBeastCode.Powers;

/// <summary>
/// Marcador oculto «la pareja ya se manifestó en este pico» (patrón CamelotManifestedPower de Mash):
/// evita duplicar Planet Olga Marie / Perfección Absoluta en el mismo cruce de 100; gastar por debajo
/// de 100 lo re-arma. NO renombrar con saves activos.
/// </summary>
public sealed class OlgaNpManifestedPower : OlgaPower, IResourcePower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;
    public override bool ShouldScaleInMultiplayer => false;
    protected override bool IsVisibleInternal => false;
}
