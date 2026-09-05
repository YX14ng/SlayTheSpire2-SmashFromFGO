using FGOCore.FGOCoreCode.Forms;

namespace UOlgaMarieBeast.UOlgaMarieBeastCode.Powers;

/// <summary>
/// Protectora del Orden Humano (人理の防人) — Forma 3, irreversible. Sólo se entra al levantarse con
/// el Alzarse tras morir a manos de una Amenaza (Lote 3). Las pasivas (Planta Atómica: +10 NP al
/// inicio de turno; Ultimate U: Decretos en área) se agregan en el Lote 3; por ahora es el marcador
/// de forma que leen los riders «como Protectora» y los poderes Mal en modo disminuido.
/// </summary>
public sealed class GuardianFormPower : FormPower
{
    public override string FramesPath => $"{MainFile.ResPath}/character/guardian_frames.tres";
    public override bool IsPermanent => true;
    public override bool ShouldScaleInMultiplayer => false;
}
