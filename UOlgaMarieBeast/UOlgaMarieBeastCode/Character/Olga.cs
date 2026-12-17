using BaseLib.Abstracts;
using BaseLib.Utils.NodeFactories;
using Godot;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Combat;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Cards.Basic;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Extensions;
using UOlgaMarieBeast.UOlgaMarieBeastCode.Relics;

namespace UOlgaMarieBeast.UOlgaMarieBeastCode.Character;

/// <summary>
/// U-Olga Marie (Ｕ－オルガマリー, UnBeast) — la Directora que decreta. HP 70 (banda 70-72 del roster
/// para un kit explosivo y expuesto, DESIGN-UOLGA §8). Mazo inicial QAABB sesgado a Arts/presupuesto:
/// 2 Buster + 2 Arts + 1 Quick + 3 Defensa + Grand Order (firma) + Cálculo Correcto.
/// </summary>
public sealed class Olga : PlaceholderCharacterModel
{
    public const string CharacterId = "Olga";

    // Lavanda del planeta Olga Marie sobre el blanco de su pelo.
    public static readonly Color Color = new("a99bf0");
    public override Color NameColor => Color;
    public override CharacterGender Gender => CharacterGender.Feminine;
    public override int StartingHp => 70;
    public override int StartingGold => 99;

    public override IEnumerable<CardModel> StartingDeck =>
    [
        ModelDb.Card<Buster>(), ModelDb.Card<Buster>(),
        ModelDb.Card<Arts>(), ModelDb.Card<Arts>(),
        ModelDb.Card<Quick>(),
        ModelDb.Card<Defender>(), ModelDb.Card<Defender>(), ModelDb.Card<Defender>(),
        ModelDb.Card<GrandOrder>(),
        ModelDb.Card<TheCalculationChecksOut>()
    ];

    // Índice 0 = starter mecánica (contrato Orobas de DECISIONS).
    public override IReadOnlyList<RelicModel> StartingRelics =>
    [
        ModelDb.Relic<ManaReactorCore>(),
        ModelDb.Relic<ProofOfAStargazerNowPast>(),
        ModelDb.Relic<TrismegistusLog>()
    ];

    public override CardPoolModel CardPool => ModelDb.CardPool<OlgaCardPool>();
    public override RelicPoolModel RelicPool => ModelDb.RelicPool<OlgaRelicPool>();
    public override PotionPoolModel PotionPool => ModelDb.PotionPool<OlgaPotionPool>();

    public override string CustomVisualPath => $"{MainFile.ResPath}/character/olga_visuals.tscn";
    public override NCreatureVisuals? CreateCustomVisuals() =>
        NodeFactory<NCreatureVisuals>.CreateFromScene(CustomVisualPath);
    // Las escenas sólo precargan un fotograma de arranque. OlgaVisuals selecciona la forma de
    // cada jugador y FormVisuals carga sus animaciones bajo demanda, incluida la variante HD.
    public override string CustomCharacterSelectBg => $"{MainFile.ResPath}/character/olga_select_bg.tscn";
    public override string CustomMerchantAnimPath => $"{MainFile.ResPath}/character/olga_merchant.tscn";
    public override string CustomRestSiteAnimPath => $"{MainFile.ResPath}/character/olga_rest.tscn";
    public override string CustomEnergyCounterPath => $"{MainFile.ResPath}/character/olga_energy_counter.tscn";
    public override Color EnergyLabelOutlineColor => new("260b10");

    public override Control CustomIcon
    {
        get
        {
            var icon = NodeFactory<Control>.CreateFromResource(CustomIconTexturePath);
            icon.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
            return icon;
        }
    }

    public override string CustomIconTexturePath => "character_icon_char_name.png".CharacterUiPath();
    public override string CustomCharacterSelectIconPath => "char_select_char_name.png".CharacterUiPath();
    public override string CustomCharacterSelectLockedIconPath => "char_select_char_name_locked.png".CharacterUiPath();
    public override string CustomMapMarkerPath => "map_marker_char_name.png".CharacterUiPath();
}
