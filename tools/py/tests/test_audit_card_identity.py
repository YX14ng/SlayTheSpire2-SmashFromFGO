"""Accepted art remains checked; inventory errors must not rewrite curated portraits."""

import csv
import hashlib
from contextlib import redirect_stderr, redirect_stdout
import io
import json
from pathlib import Path
import tempfile
import unittest

from PIL import Image

from fgoart.audit_card_identity import Audit, main


class CardIdentityTests(unittest.TestCase):
    def setUp(self):
        self.tmp = tempfile.TemporaryDirectory()
        self.addCleanup(self.tmp.cleanup)
        self.root = Path(self.tmp.name)
        catalog = self.root / "assets/reference/card_art_exceptions.csv"
        catalog.parent.mkdir(parents=True)
        catalog.write_text("Project,Card,AssetId\nMorganBerserker,fairy_queen_form,CHARA:704000a@2\nShutenDouji,oni_claw,CHARA:602100b@1\n")

    def png(self, path, size=(500, 380), color="red"):
        path.parent.mkdir(parents=True, exist_ok=True)
        Image.new("RGBA", size, color).save(path)

    def row(self, result, asset):
        return {"Project": "MorganBerserker", "Card": "fairy_queen_form",
                "Result": result, "AssetId": asset, "Backdrop": ""}

    def portraits(self, row):
        audit = Audit(self.root)
        normal = audit.portrait_root(row["Project"]) / (row["Card"] + ".png")
        reference = self.root / "assets/reference/card_backgrounds" / row["Project"] / normal.name
        for part, size in (("", (500, 380)), ("big", (1000, 760))):
            self.png(normal.parent / part / normal.name, size)
            self.png(reference.parent / part / normal.name, size)
        return audit, normal

    def test_quick_fallbacks_use_accepted_source_and_still_reject_changes(self):
        for project in ("AstolfoRider", "KagetoraLancer", "ShutenDouji"):
            with self.subTest(project=project):
                audit = Audit(self.root)
                folder = audit.portrait_root(project)
                for part, size in (("", (500, 380)), ("big", (1000, 760))):
                    self.png(folder / part / "aaa_skill.png", size, "blue")
                    self.png(folder / part / "quick.png", size)
                    self.png(folder / part / "card.png", size)
                audit.check_fallback(project)
                self.assertEqual(audit.bad_fallback, [])
                self.png(folder / "big/card.png", (1000, 760), "blue")
                audit.check_fallback(project)
                self.assertEqual(len(audit.bad_fallback), 1)
                (folder / "quick.png").unlink()
                missing = Audit(self.root)
                missing.check_fallback(project)
                self.assertTrue(any("missing source" in error for error in missing.bad_fallback))

    def test_curated_charagraph_keeps_reference_check_and_exception_is_exact(self):
        row = self.row("official direct CharaGraph", "CHARA:704000a@2")
        audit, normal = self.portraits(row)
        audit.check_row(row)
        self.assertEqual(audit.bad_source, [])
        self.png(normal, color="blue")
        audit.check_row(row)
        self.assertEqual(len(audit.mapped_mismatches), 1)
        wrong = dict(row, AssetId="CHARA:704000a@1")
        audit.check_row(wrong)
        self.assertTrue(audit.bad_source)

    def test_illustration_checks_both_approved_original_and_exports(self):
        path = Path("assets/reference/illustrations/MorganBerserker/fairy_queen_form.png")
        self.png(self.root / path)
        digest = hashlib.sha256((self.root / path).read_bytes()).hexdigest()
        row = dict(self.row("AI-generated illustration", "ILLUSTRATION:" + digest), Backdrop=path.as_posix())
        audit, normal = self.portraits(row)
        audit.check_row(row)
        self.assertEqual(audit.bad_source, [])
        self.png(normal, color="blue")
        audit.check_row(row)
        self.assertEqual(len(audit.mapped_mismatches), 1)
        self.png(self.root / path, color="blue")
        audit.check_row(row)
        self.assertTrue(audit.bad_source)

    def test_painting_requires_catalog_entry_and_clean_reference(self):
        row = dict(self.row("public domain painting", "PD:Accepted painting.jpg"), Card="queens_gaze")
        catalog = self.root / "assets/reference/paintings_morgan.csv"
        catalog.parent.mkdir(parents=True, exist_ok=True)
        with catalog.open("w", newline="") as stream:
            writer = csv.DictWriter(stream, fieldnames=["file", "commons_file"])
            writer.writeheader()
            writer.writerow({"file": "queens_gaze", "commons_file": "File:Accepted painting.jpg"})
        audit, normal = self.portraits(row)
        audit.check_row(row)
        self.assertEqual(audit.bad_source, [])
        self.png(normal, color="blue")
        audit.check_row(row)
        self.assertEqual(len(audit.mapped_mismatches), 1)
        audit.check_row(dict(row, AssetId="PD:Unregistered painting.jpg"))
        self.assertTrue(audit.bad_source)

    def test_missing_mapped_portrait_reports_failure_without_crashing(self):
        row = self.row("official mapped artwork", "9308590")
        audit, normal = self.portraits(row)
        normal.unlink()
        audit.check_row(row)
        self.assertEqual(len(audit.missing), 1)

    def test_inventory_rejects_missing_duplicate_and_retired_localized_cards(self):
        row = self.row("official mapped artwork", "9308590")
        audit, normal = self.portraits(row)
        folder = normal.parent
        (folder / "card.png").write_bytes(normal.read_bytes())
        (folder / "big/card.png").write_bytes((folder / "big" / normal.name).read_bytes())
        project = self.root / "MorganBerserker"
        (project / "MorganBerserker.csproj").write_text("<Project/>")
        (project / "MorganBerserker.json").write_text('{"id":"MorganBerserker"}')
        loc = project / "MorganBerserker/localization/eng/cards.json"
        loc.parent.mkdir(parents=True)
        inventory = self.root / "docs/ART-CARD-IDENTITY.csv"
        inventory.parent.mkdir()
        cases = [
            ("complete", [row], ["fairy_queen_form"], 0),
            ("missing", [row], ["fairy_queen_form", "new_card"], 1),
            ("duplicate", [row, row], ["fairy_queen_form"], 1),
            ("retired", [row], [], 1),
        ]
        for name, rows, localized, expected in cases:
            with self.subTest(name=name):
                loc.write_text(json.dumps({f"MORGANBERSERKER-{card.upper()}.title":card for card in localized}))
                with inventory.open('w', newline='') as stream:
                    writer = csv.DictWriter(stream, fieldnames=list(row))
                    writer.writeheader()
                    writer.writerows(rows)
                with redirect_stdout(io.StringIO()), redirect_stderr(io.StringIO()):
                    self.assertEqual(main(["--root", str(self.root)]), expected)

    def test_command_portrait_keeps_the_same_reference_protection(self):
        row = self.row("official command card", "COMMAND")
        audit, normal = self.portraits(row)
        self.png(normal, color="blue")
        audit.check_row(row)
        self.assertEqual(len(audit.mapped_mismatches), 1)

    def test_unknown_result_cannot_skip_reference_validation(self):
        row = self.row("offical mapped artwork", "9308590")
        audit, normal = self.portraits(row)
        self.png(normal, color="blue")
        audit.check_row(row)
        self.assertTrue(audit.bad_source)
        self.assertEqual(len(audit.mapped_mismatches), 1)

    def test_character_source_requires_its_exact_recorded_exception(self):
        row = dict(self.row("official direct CharaGraph", "CHARA:602100b@1"), Project="ShutenDouji", Card="oni_claw")
        audit, _ = self.portraits(row)
        audit.check_row(row)
        self.assertEqual(audit.bad_source, [])
        audit.check_row(dict(row, AssetId="CHARA:602100b@2"))
        self.assertTrue(audit.bad_source)
        (self.root / "assets/reference/card_art_exceptions.csv").unlink()
        without_catalog = Audit(self.root)
        without_catalog.check_row(row)
        self.assertTrue(without_catalog.bad_source)

    def test_source_classification_agrees_with_recorded_asset(self):
        for result, asset in [("official mapped artwork", "CHARA:704000a@2"),
                              ("official mapped artwork", "COMMAND"),
                              ("official command card", "9308590")]:
            with self.subTest(result=result, asset=asset):
                row = self.row(result, asset)
                audit, _ = self.portraits(row)
                audit.check_row(row)
                self.assertTrue(audit.bad_source)


if __name__ == "__main__":
    unittest.main()
