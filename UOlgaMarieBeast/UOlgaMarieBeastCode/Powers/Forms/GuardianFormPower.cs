using FGOCore.FGOCoreCode.Forms;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace UOlgaMarieBeast.UOlgaMarieBeastCode.Powers;

/// <summary>
/// Protectora del Orden Humano (人理の防人) — Forma 3, irreversible. Sólo se entra al levantarse con
/// el Alzarse tras morir a manos de una Amenaza (<c>Guardian.Rise</c>). Pasivas: Planta Atómica
/// (+<see cref="AtomicPlantNp"/> Carga NP al inicio de tu turno, el motor de segunda mitad) y
/// Ultimate U (los Decretos llegan en área: lo resuelve <c>Authority.DeliverDecree</c>). Los poderes
/// *Mal rinden en modo disminuido leyendo esta forma.
/// </summary>
public sealed class GuardianFormPower : FormPower
{
    public const int AtomicPlantNp = 10;

    public override string FramesPath => $"{MainFile.ResPath}/character/guardian_frames.tres";
    public override bool IsPermanent => true;
    public override bool ShouldScaleInMultiplayer => false;

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext context, Player player)
    {
        if (Owner.Player is not { } owner || player != owner || Owner.IsDead) return;
        Flash();
        await NpCharge.Gain(context, Owner, AtomicPlantNp, null);
    }
}
