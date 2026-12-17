using BaseLib.Abstracts;
using Godot;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Extensions;

namespace UOlgaMarieBeast.UOlgaMarieBeastCode.Character;

public class OlgaPotionPool : CustomPotionPoolModel
{
    public override Color LabOutlineColor => Olga.Color;

    public override string BigEnergyIconPath => "charui/energy/female_command_seal_card.tres".ImagePath();
    public override string TextEnergyIconPath => "charui/energy/female_command_seal_text.tres".ImagePath();
}
