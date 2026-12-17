"""Original scene crops must remain reproducible and fail on stale provenance."""

import hashlib
import json
from pathlib import Path
import tempfile
import unittest

from PIL import Image

from fgoart import scene_sources
from fgoart.audit_card_identity import Audit
from fgoart.audit_asset_coverage import localized_names
from fgoart.make_card_art import render_row


class SceneCardArtTests(unittest.TestCase):
    def setUp(self):
        self.temp = tempfile.TemporaryDirectory()
        self.addCleanup(self.temp.cleanup)
        self.root = Path(self.temp.name)
        self.sources = {}
        self.out = self.root / "out"

    def test_inventory_distinguishes_models_from_tooltip_titles(self):
        table = self.root / "cards.json"
        table.write_text(json.dumps({
            "UOLGAMARIEBEAST-DECREE_BUFF_CHOICE.title": "Reinforce",
            "UOLGAMARIEBEAST-UI.NP.title": "NP Charge",
            "UOLGAMARIEBEAST-UI.STARS.title": "Critical Stars",
            "UOLGAMARIEBEAST-DECREE.description": "Choose an effect.",
        }))
        self.assertEqual(localized_names(table, "UOLGAMARIEBEAST"), ["decree_buff_choice"])

    def source(self, asset, image, **metadata):
        path = self.root / (asset.replace(":", "_") + ".png")
        image.save(path)
        self.sources[asset] = {
            "kind": "capture" if asset.startswith("CAPTURE:") else "story",
            "file": path.name, "url": "https://example.com/original.png",
            "sha256": hashlib.sha256(path.read_bytes()).hexdigest(), **metadata,
        }
        return path

    def render(self, **row):
        render_row({"file": "card", "assetId": "SCENE:test", "cropRect": "100 100 500 380", **row},
                   self.out, self.root / "unused-cache", self.root, self.sources)

    def test_explicit_crop_excludes_outer_pixels_and_composes_original_background(self):
        image = Image.new("RGBA", (800, 600), "red")
        image.paste((0, 0, 0, 0), (100, 100, 600, 480))
        image.paste((0, 255, 0, 255), (200, 200, 400, 300))
        self.source("SCENE:test", image)
        self.source("SCENE:background", Image.new("RGBA", (500, 380), "blue"))
        self.render(backgroundAssetId="SCENE:background")
        for part, size in (("", (500, 380)), ("big", (1000, 760))):
            with Image.open(self.out / part / "card.png") as actual:
                self.assertEqual(actual.size, size)
                self.assertEqual(actual.getpixel((10, 10)), (0, 0, 255, 255))
                scale = size[0] // 500
                self.assertEqual(actual.getpixel((150 * scale, 150 * scale)), (0, 255, 0, 255))

    def test_stale_source_hash_is_rejected_before_writing_portraits(self):
        path = self.source("SCENE:test", Image.new("RGBA", (800, 600), "red"))
        Image.new("RGBA", (800, 600), "blue").save(path)
        with self.assertRaisesRegex(ValueError, "altered source"):
            self.render()
        self.assertFalse(self.out.exists())

    def test_missing_capture_attribution_is_not_treated_as_an_official_upload(self):
        self.source("CAPTURE:test", Image.new("RGBA", (800, 600), "red"))
        with self.assertRaisesRegex(ValueError, "attribution and timestamp"):
            self.render(assetId="CAPTURE:test")
        self.sources["CAPTURE:test"].update(uploader="Recording author", timestamp_seconds=2.5)
        self.render(assetId="CAPTURE:test")
        self.assertTrue((self.out / "card.png").is_file())

    def test_invalid_crop_does_not_pad_or_stretch_the_source(self):
        self.source("SCENE:test", Image.new("RGBA", (800, 600), "red"))
        for crop in ("-1 0 500 380", "400 400 500 380", "0 0 500 500", "0 0 0 0", "typo"):
            with self.subTest(crop=crop), self.assertRaises(ValueError):
                self.render(cropRect=crop)
        self.assertFalse(self.out.exists())

    def test_uncatalogued_asset_and_background_are_rejected(self):
        with self.assertRaisesRegex(ValueError, "Uncatalogued"):
            self.render()
        self.source("SCENE:test", Image.new("RGBA", (800, 600), "red"))
        with self.assertRaisesRegex(ValueError, "Uncatalogued"):
            self.render(backgroundAssetId="SCENE:missing")

    def test_identity_audit_requires_registered_source_and_still_checks_clean_reference(self):
        path = self.source("SCENE:test", Image.new("RGBA", (800, 600), "red"))
        catalog = self.root / scene_sources.CATALOG
        catalog.parent.mkdir(parents=True)
        catalog.write_text(json.dumps({"version": 1, "sources": self.sources}))
        row = {"Project": "UOlgaMarieBeast", "Card": "defender", "Result": "official game scene",
               "AssetId": "SCENE:test", "Backdrop": path.name}
        audit = Audit(self.root)
        audit.check_row(row)
        self.assertEqual(audit.bad_source, [])
        self.assertEqual(len(audit.mapped_mismatches), 2)
        audit.check_row(dict(row, Backdrop="incorrect.png"))
        self.assertTrue(any("differs" in error for error in audit.bad_source))
        audit.check_row(dict(row, Result="official mapped artwork"))
        self.assertTrue(any("classification differs" in error for error in audit.bad_source))


if __name__ == "__main__":
    unittest.main()
