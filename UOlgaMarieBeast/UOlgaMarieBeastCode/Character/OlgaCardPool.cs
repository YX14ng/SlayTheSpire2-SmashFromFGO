using BaseLib.Abstracts;
using Godot;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Extensions;

namespace UOlgaMarieBeast.UOlgaMarieBeastCode.Character;

public class OlgaCardPool : CustomCardPoolModel,
    STS2RitsuLib.Scaffolding.Characters.IModColorfulPhilosophersCardPool
{
    public override string Title => Olga.CharacterId;

    public override string BigEnergyIconPath => "charui/energy/female_command_seal_card.tres".ImagePath();
    public override string TextEnergyIconPath => "charui/energy/female_command_seal_text.tres".ImagePath();

    public override float H => 1f;
    public override float S => 1f;
    public override float V => 1f;

    public override Color DeckEntryCardColor => new("ffffff");

    public override bool IsColorless => false;
}
