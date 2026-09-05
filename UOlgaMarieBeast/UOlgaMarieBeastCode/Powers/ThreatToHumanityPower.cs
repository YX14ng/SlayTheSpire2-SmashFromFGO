using FGOCore.FGOCoreCode.Cleanse;
using MegaCrit.Sts2.Core.Entities.Powers;

namespace UOlgaMarieBeast.UOlgaMarieBeastCode.Powers;

/// <summary>
/// Amenaza para la Humanidad (人類の脅威 / 人类的威胁) — marcador visible sobre los enemigos que
/// califican (acta §4): jefes siempre, Estrella (enemigos de otros mods) siempre, élites sólo como
/// fallback cuando la run no tiene Estrella. Lo leen las cartas «contra Amenaza», el Alzarse de
/// 人理の防人 y el special del NP. La lógica de aplicación vive en <c>Threats/ThreatMarking</c>
/// (Lote 3); este power es un marcador inerte y no limpiable.
/// </summary>
public sealed class ThreatToHumanityPower : OlgaPower, IResourcePower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;
    public override bool ShouldScaleInMultiplayer => false;
}
