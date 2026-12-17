using BaseLib.Abstracts;
using Godot;
using MegaCrit.Sts2.Core.Helpers;

namespace AstolfoRider.AstolfoRiderCode.Character;

public sealed class AstolfoCardPool : CustomCardPoolModel,
    STS2RitsuLib.Scaffolding.Characters.IModColorfulPhilosophersCardPool
{
    // Colorful Philosophers uses the pool prefix for its option text. Only override the artwork.
    internal const string InlineEnergyIcon = "res://images/packed/sprite_fonts/ironclad_energy_icon.png";

    public override string Title => Astolfo.CharacterId;
    public override string BigEnergyIconPath => EnergyIconHelper.GetPath("ironclad");
    public override string TextEnergyIconPath => InlineEnergyIcon;
    public override float H => 0.92f;
    public override float S => 0.48f;
    public override float V => 1f;
    public override Color DeckEntryCardColor => Astolfo.Color;
    public override bool IsColorless => false;
}

public sealed class AstolfoRelicPool : CustomRelicPoolModel
{
    public override string BigEnergyIconPath => EnergyIconHelper.GetPath("ironclad");
    public override string TextEnergyIconPath => AstolfoCardPool.InlineEnergyIcon;
    public override Color LabOutlineColor => Astolfo.Color;
}

public sealed class AstolfoPotionPool : CustomPotionPoolModel
{
    public override string BigEnergyIconPath => EnergyIconHelper.GetPath("ironclad");
    public override string TextEnergyIconPath => AstolfoCardPool.InlineEnergyIcon;
    public override Color LabOutlineColor => Astolfo.Color;
}
