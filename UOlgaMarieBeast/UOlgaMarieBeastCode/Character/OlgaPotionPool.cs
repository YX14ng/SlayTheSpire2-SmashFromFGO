using BaseLib.Abstracts;
using Godot;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Extensions;

namespace UOlgaMarieBeast.UOlgaMarieBeastCode.Character;

public class OlgaPotionPool : CustomPotionPoolModel
{
    public override Color LabOutlineColor => Olga.Color;

    public override string BigEnergyIconPath => "charui/big_energy.png".ImagePath();
    public override string TextEnergyIconPath => "charui/text_energy.png".ImagePath();
}
