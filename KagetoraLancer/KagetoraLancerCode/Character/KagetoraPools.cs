using BaseLib.Abstracts;
using Godot;
using MegaCrit.Sts2.Core.Helpers;

namespace KagetoraLancer.KagetoraLancerCode.Character;

public sealed class KagetoraCardPool : CustomCardPoolModel,
    STS2RitsuLib.Scaffolding.Characters.IModColorfulPhilosophersCardPool
{
    // Colorful Philosophers uses the pool prefix for its option text. Only override the artwork.
    internal const string InlineEnergyIcon = "res://images/packed/sprite_fonts/ironclad_energy_icon.png";

    public override string Title => Kagetora.CharacterId;
    public override string BigEnergyIconPath => EnergyIconHelper.GetPath("ironclad");
    public override string TextEnergyIconPath => InlineEnergyIcon;
    public override float H => 0.55f;
    public override float S => 0.45f;
    public override float V => 1f;
    public override Color DeckEntryCardColor => Kagetora.Color;
    public override bool IsColorless => false;
}

public sealed class KagetoraRelicPool : CustomRelicPoolModel
{
    public override string BigEnergyIconPath => EnergyIconHelper.GetPath("ironclad");
    public override string TextEnergyIconPath => KagetoraCardPool.InlineEnergyIcon;
    public override Color LabOutlineColor => Kagetora.Color;
}

public sealed class KagetoraPotionPool : CustomPotionPoolModel
{
    public override string BigEnergyIconPath => EnergyIconHelper.GetPath("ironclad");
    public override string TextEnergyIconPath => KagetoraCardPool.InlineEnergyIcon;
    public override Color LabOutlineColor => Kagetora.Color;
}
