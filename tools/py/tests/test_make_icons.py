"""The exported extension must match the content, including CDN format negotiation."""

from pathlib import Path
import tempfile
import unittest

from PIL import Image

from fgoart.make_icons import install_icon


class InstallIconTests(unittest.TestCase):
    def test_png_is_preserved_and_webp_is_encoded_without_pixel_changes(self):
        for source_format in ("PNG", "WEBP"):
            with self.subTest(source_format=source_format), tempfile.TemporaryDirectory() as tmp:
                root = Path(tmp)
                source = root / "download.png"
                image = Image.new("RGBA", (2, 2))
                image.putdata([(10, 20, 30, 0), (40, 50, 60, 16),
                               (70, 80, 90, 128), (100, 110, 120, 255)])
                image.save(source, format=source_format, lossless=True)
                original_bytes = source.read_bytes()
                with Image.open(source) as decoded:
                    expected_pixels = decoded.convert("RGBA").tobytes()

                install_icon(source, root / "relics", "test_icon")

                self.assertEqual(source.read_bytes(), original_bytes)
                for output in (root / "relics/test_icon.png", root / "relics/big/test_icon.png"):
                    with Image.open(output) as actual:
                        self.assertEqual(actual.format, "PNG")
                        self.assertEqual(actual.size, (2, 2))
                        self.assertEqual(actual.convert("RGBA").tobytes(), expected_pixels)
                    if source_format == "PNG":
                        self.assertEqual(output.read_bytes(), original_bytes)


if __name__ == "__main__":
    unittest.main()
