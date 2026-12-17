"""Energy resources must be validated through the same routes used by the asset audit."""

import json
from pathlib import Path
import tempfile
import unittest

from PIL import Image

from fgoart.audit_asset_coverage import Audit


class EnergyAtlasAuditTests(unittest.TestCase):
    def setUp(self):
        self.temp = tempfile.TemporaryDirectory()
        self.addCleanup(self.temp.cleanup)
        self.root = Path(self.temp.name)
        self.project = self.root / "Fixture"
        self.resources = self.project / "Fixture"
        self.images = self.resources / "images"
        loc = self.resources / "localization/eng"
        loc.mkdir(parents=True)
        (self.project / "Fixture.json").write_text(json.dumps({"id": "Fixture"}))
        (loc / "cards.json").write_text(json.dumps({"FIXTURE-CARD.title": "Card"}))
        for name in ("powers", "relics"):
            (loc / f"{name}.json").write_text("{}")
        self.image("card_portraits/card.png", (500, 380))
        self.image("card_portraits/big/card.png", (1000, 760))
        for name in ("char_icon", "char_select", "char_select_locked", "map_marker"):
            self.image(f"charui/{name}.png", (1, 1))
        (self.project / "Pool.cs").write_text(
            'public override string BigEnergyIconPath => "charui/energy/card.tres".ImagePath();\n'
            'public override string TextEnergyIconPath => "charui/energy/text.tres".ImagePath();\n'
        )
        self.atlas("card", 74)
        self.atlas("text", 24)

    def image(self, path, size):
        dest = self.images / path
        dest.parent.mkdir(parents=True, exist_ok=True)
        Image.new("RGBA", size, "red").save(dest)
        return dest

    def atlas(self, name, size):
        atlas = self.image(f"charui/energy/{name}/atlas.png", (256, 256))
        Path(str(atlas) + ".import").write_text(f"[params]\nprocess/size_limit={size * 2}\n")
        texture = self.images / f"charui/energy/{name}.tres"
        texture.write_text(
            '[gd_resource type="AtlasTexture" load_steps=2 format=3]\n'
            f'[ext_resource type="Texture2D" path="res://Fixture/images/charui/energy/{name}/atlas.png" id="1"]\n'
            '[resource]\natlas = ExtResource("1")\n'
            f'region = Rect2(0, 0, {size}, {size})\nfilter_clip = true\n'
        )

    def audit(self):
        audit = Audit(self.root)
        audit.audit_project(self.project)
        return audit

    def test_only_hidden_magnitude_markers_need_no_icon(self):
        (self.resources / "localization/eng/powers.json").write_text('{"FIXTURE-BONUS_STARS_POWER.title":"Bonus"}')
        path = self.project / "Power.cs"
        declaration = "public sealed class BonusStarsPower : FgoPowerMagnitude;"
        path.write_text(declaration)
        self.assertEqual(self.audit().missing, [])
        for source in ("// " + declaration, declaration.replace(";", " {}"), declaration.replace("FgoPowerMagnitude", "FGOCorePower")):
            path.write_text(source)
            self.assertEqual(len(self.audit().missing), 2)

    def test_card_and_text_atlases_pass_the_real_project_audit(self):
        audit = self.audit()
        self.assertEqual(audit.missing, [])
        self.assertEqual(audit.wrong_size, [])
        self.assertEqual(audit.totals["Cards"], 1)

    def test_png_energy_icons_keep_the_existing_audit_path(self):
        (self.project / "Pool.cs").write_text(
            'public override string BigEnergyIconPath => "charui/big_energy.png".ImagePath();\n'
            'public override string TextEnergyIconPath => "charui/text_energy.png".ImagePath();\n'
        )
        self.image("charui/big_energy.png", (74, 74))
        self.image("charui/text_energy.png", (24, 24))
        audit = self.audit()
        self.assertEqual(audit.missing + audit.wrong_size, [])

    def test_wrong_region_size_or_origin_is_rejected(self):
        path = self.images / "charui/energy/card.tres"
        original = path.read_text()
        for region in ("0, 0, 24, 24", "74, 0, 74, 74", "0, 0, 75, 74", "0, 0, -74, 74"):
            with self.subTest(region=region):
                path.write_text(original.replace("0, 0, 74, 74", region))
                self.assertTrue(any("region" in error for error in self.audit().wrong_size))

    def test_import_limit_cannot_be_normalized_to_an_unrelated_size(self):
        path = self.images / "charui/energy/text/atlas.png.import"
        for limit in (0, 24, 49, 1024):
            with self.subTest(limit=limit):
                path.write_text(f"[params]\nprocess/size_limit={limit}\n")
                self.assertTrue(any("size_limit" in error for error in self.audit().wrong_size))

    def test_missing_or_incomplete_import_is_rejected(self):
        path = self.images / "charui/energy/card/atlas.png.import"
        path.unlink()
        self.assertTrue(any("atlas.png.import" in error for error in self.audit().missing))
        path.write_text("[params]\n")
        self.assertTrue(any("size_limit" in error for error in self.audit().wrong_size))

    def test_atlas_must_exist_and_be_a_decodable_image(self):
        path = self.images / "charui/energy/card/atlas.png"
        path.unlink()
        self.assertTrue(any("card/atlas.png" in error for error in self.audit().missing))
        path.write_text("This file is not an image.")
        self.assertTrue(any("atlas.png" in error for error in self.audit().wrong_size))

    def test_source_must_contain_the_full_two_by_two_sheet_after_import(self):
        for size in ((64, 64), (256, 128)):
            with self.subTest(size=size):
                self.image("charui/energy/card/atlas.png", size)
                self.assertTrue(any("atlas" in error.lower() for error in self.audit().wrong_size))

    def test_resource_type_and_referenced_external_texture_are_checked(self):
        path = self.images / "charui/energy/card.tres"
        original = path.read_text()
        for invalid in (
            original.replace('type="AtlasTexture"', 'type="GradientTexture2D"'),
            original.replace('atlas = ExtResource("1")', 'atlas = ExtResource("missing")'),
            original.replace('type="Texture2D"', 'type="Shader"'),
        ):
            with self.subTest(resource=invalid):
                path.write_text(invalid)
                self.assertTrue(self.audit().wrong_size)


if __name__ == "__main__":
    unittest.main()
