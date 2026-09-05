using MegaCrit.Sts2.Core.Entities.Powers;

namespace UOlgaMarieBeast.UOlgaMarieBeastCode.Powers;

/// <summary>Anexo Pendiente — tu próximo Decreto de este combate pega +!Amount! (se consume al jugarlo).</summary>
public sealed class PendingAnnexPower : OlgaPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override bool ShouldScaleInMultiplayer => false;
}
