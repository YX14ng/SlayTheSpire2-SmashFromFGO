"""Exercise the CLI/process boundary with a controlled renderer, not a Godot simulation.

Real FBX import and visual rendering are verified separately with MegaDot.
"""

import contextlib
import io
import hashlib
import json
import os
from pathlib import Path
import tempfile
import unittest
from unittest.mock import patch

from PIL import Image

import render_fgo


FAKE_ENGINE = '''#!/usr/bin/env python3
import os,sys,time
from pathlib import Path
from PIL import Image
args=sys.argv[1:]
root=Path(args[args.index('--path')+1])
behavior=os.environ.get('FGO_RENDER_TEST_BEHAVIOR','')
expected = '{"4000120": {}}' if behavior=='check-uolga-import' else '{"fixture": true}'
assert (root/'uolga_selectors.json').read_text() == expected, 'renderer data was not staged'
if behavior=='timeout': time.sleep(5)
if '--import' in args:
    if behavior=='check-uolga-import':
        options=(root/'chr.fbx.import').read_text()
        assert '"optimizer/enabled": false' in options
        assert '"compression/enabled": false' in options
        assert 'fbx/importer=0' in options
    if behavior=='check-oberon-import':
        for source in root.glob('*.fbx'):
            options=source.with_suffix('.fbx.import').read_text()
            assert '"optimizer/enabled": false' in options
            assert '"compression/enabled": false' in options
            assert 'fbx/importer=0' in options
    if behavior=='import-failure': sys.exit(7)
    for p in [*root.glob('*.fbx'),*root.glob('*.png')]:
        p.with_suffix(p.suffix+'.import').write_text('valid=false' if behavior=='invalid-import' else 'valid=true')
    sys.exit(0)
mode=next(a.split('=',1)[1] for a in args if a.startswith('--pass='))
if behavior=='exit-zero-without-completion': sys.exit(0)
if behavior=='script-error': print('SCRIPT ERROR: failed to load animation')
if behavior=='engine-error': print('ERROR: Failed saving image')
textures=list(root.glob('*.png'))
assert len(textures)==1, 'a previous form contaminated this project'
if mode=='list':
    if behavior!='empty-list': print('CLIP: wait len=1 frames=30')
elif mode=='measure':
    (root/'crop_union.txt').write_text('10 20 100 120\\n')
elif mode=='save':
    assert (root/'crop_union.txt').read_text().strip()
    for line in (root/'crop_union.txt').read_text().splitlines(): assert len(line.split(' '))==4
    folder=root/'frames/idle'; folder.mkdir(parents=True)
    image=Image.new('RGBA',(100,120),(255,0,0,180))
    image.save(folder/'000.webp',lossless=True)
    if behavior!='partial-frames': image.save(folder/'001.webp',lossless=True)
    print('  idle : 2 frames')
elif mode=='debug':
    image=Image.new('RGBA',(100,120),(255,0,0,180))
    image.save(root/'debug_wait_000.webp',lossless=True)
    if behavior!='partial-frames': image.save(root/'debug_wait_005.webp',lossless=True)
    print('DEBUG wait: [0, 5]')
    if behavior=='empty-debug-selection': print('DEBUG damage_01: []')
print('=== DONE ===')
'''


@unittest.skipIf(os.name == "nt", "POSIX executable fixture; Windows adapters have separate checks")
class RenderCliTests(unittest.TestCase):
    def setUp(self):
        self.tmp = tempfile.TemporaryDirectory(prefix="fgo tests with spaces ")
        self.addCleanup(self.tmp.cleanup)
        self.root = Path(self.tmp.name)
        self.renderer = self.root / "tools/render_project"
        self.renderer.mkdir(parents=True)
        for name in ("project.godot", "render.tscn", "render.gd"):
            (self.renderer / name).write_text("renderer source must remain unchanged")
        (self.renderer / "uolga_selectors.json").write_text('{"fixture": true}')
        self.inputs = self.root / "inputs"
        for model in ("800100", "800150", "800200"):
            folder = self.inputs / f"{model}_anim/Animator/chr"
            folder.mkdir(parents=True)
            (folder / "chr.fbx").write_bytes(b"controlled renderer fixture")
            Image.new("RGBA", (2, 2), "red").save(folder / f"{model}.png")
        self.engine = self.root / "MegaDot fixture"
        self.engine.write_text(FAKE_ENGINE)
        self.engine.chmod(0o755)
        self.output = self.root / "output"

    def run_cli(self, *args, behavior=""):
        argv = ["--preset", "mash", "--root", str(self.root), "--megadot", str(self.engine),
                "--extracted-dir", str(self.inputs), "--output", str(self.output), *args]
        with patch.dict(os.environ, {"FGO_RENDER_TEST_BEHAVIOR": behavior}), \
                contextlib.redirect_stdout(io.StringIO()), contextlib.redirect_stderr(io.StringIO()):
            return render_fgo.main(argv)

    def test_render_groups_forms_without_editing_the_renderer(self):
        original = {p: p.read_bytes() for p in self.renderer.iterdir()}
        self.assertEqual(self.run_cli("--mode", "render"), 0)
        result = json.loads((self.output / "result.json").read_text())
        self.assertEqual(result["status"], "complete")
        self.assertEqual(len(result["models"]), 3)
        self.assertEqual(len((self.output / "crop_union.txt").read_text().splitlines()), 3)
        for model in result["models"]:
            self.assertEqual(len(model["frames"]), 2)
        self.assertEqual({p: p.read_bytes() for p in self.renderer.iterdir()}, original)

    def test_nonzero_import_and_invalid_import_are_not_success(self):
        for behavior in ("import-failure", "invalid-import"):
            with self.subTest(behavior=behavior):
                self.output = self.root / behavior
                self.assertEqual(self.run_cli("--mode", "render", behavior=behavior), 1)
                self.assertEqual(json.loads((self.output / "result.json").read_text())["status"], "failed")
                self.assertFalse(list(self.output.rglob("*.webp")))

    def test_zero_exit_without_completion_or_with_script_error_fails(self):
        for behavior in ("exit-zero-without-completion", "script-error", "engine-error", "empty-list"):
            with self.subTest(behavior=behavior):
                self.output = self.root / behavior
                self.assertEqual(self.run_cli("--mode", "list", behavior=behavior), 1)

    def test_partial_frames_are_not_delivered(self):
        self.assertEqual(self.run_cli("--mode", "render", behavior="partial-frames"), 1)
        self.assertFalse(list(self.output.rglob("*.webp")))

    def test_debug_requires_every_selected_snapshot(self):
        self.assertEqual(self.run_cli("--mode", "debug", "--only", "800100", behavior="partial-frames"), 1)
        self.assertEqual(json.loads((self.output / "result.json").read_text())["status"], "failed")
        self.output = self.root / "complete-debug"
        self.assertEqual(self.run_cli("--mode", "debug", "--only", "800100"), 0)
        self.assertEqual(len(list(self.output.rglob("*.webp"))), 2)
        self.output = self.root / "empty-debug-selection"
        self.assertEqual(self.run_cli("--mode", "debug", "--only", "800100", behavior="empty-debug-selection"), 1)

    def test_external_crop_is_normalized_for_godot(self):
        crop = self.root / "tab-separated-crop.txt"
        crop.write_text("10\t20\t100\t120\n")
        self.assertEqual(self.run_cli("--mode", "save", "--crop-file", str(crop)), 0)
        self.assertEqual((self.output / "crop_union.txt").read_text(), "10 20 100 120\n")

    def test_crop_respects_the_selected_canvas(self):
        crop = self.root / "wide-crop.txt"
        crop.write_text("961 534 1440 1164\n")
        with self.assertRaises(ValueError):
            render_fgo.crop_text(crop)
        self.assertEqual(render_fgo.crop_text(crop, (3072, 2048)), crop.read_text())
        crop.write_text("2900 10 200 120\n")
        with self.assertRaises(ValueError):
            render_fgo.crop_text(crop, (3072, 2048))

    def test_animation_driver_does_not_need_its_unused_texture(self):
        for model in ("2800100", "2800110"):
            folder = self.inputs / f"{model}_anim/Animator/chr"
            folder.mkdir(parents=True)
            (folder / "chr.fbx").write_bytes(b"rig")
        atlas = self.inputs / "2800110_anim/Animator/chr/2800110.png"
        Image.new("RGBA", (2, 2), "red").save(atlas)
        form = render_fgo.resolve_model("2800110", self.inputs, self.root / "absent-cache")
        self.assertEqual(form["driver"], self.inputs / "2800100_anim/Animator/chr/chr.fbx")
        self.assertEqual(list(form["textures"]), ["2800110.png"])

    def test_existing_output_is_preserved(self):
        self.output.mkdir()
        sentinel = self.output / "existing.webp"
        sentinel.write_bytes(b"previous user output")
        self.assertEqual(self.run_cli("--mode", "render"), 1)
        self.assertEqual(sentinel.read_bytes(), b"previous user output")

    def test_empty_selection_and_missing_bundle_stop_before_launch(self):
        self.assertEqual(self.run_cli("--only", "999999"), 1)
        (self.inputs / "800100_anim/Animator/chr/chr.fbx").unlink()
        self.assertEqual(self.run_cli("--only", "800100"), 1)
        self.assertFalse(self.output.exists())

    def test_timeout_marks_the_run_failed(self):
        self.assertEqual(self.run_cli("--mode", "list", "--timeout", "1", behavior="timeout"), 1)
        commands = json.loads((self.output / "commands.json").read_text())
        self.assertEqual(commands[0]["exit_code"], 124)

    def test_uolga_requires_verified_baking_and_preserves_import_precision(self):
        model = "4000120"
        folder = self.inputs / f"{model}_anim/Animator/chr"
        folder.mkdir(parents=True)
        source = folder / "chr.fbx"
        source.write_bytes(b"controlled baked rig")
        Image.new("RGBA", (2, 2), "red").save(folder / f"{model}.png")
        (self.renderer / "uolga_selectors.json").write_text(json.dumps({model: {}}))
        args = ("--preset", "uolga", "--only", model, "--mode", "render")
        with patch.object(render_fgo, "linearize_binary_scale_selectors", return_value={"selectors": {}}):
            self.assertEqual(self.run_cli(*args), 1)
            self.output = self.root / "stale-baked-proof"
            metadata = source.with_suffix(".export.json")
            metadata.write_text(json.dumps({"streamed_curves_baked": True, "fbx_sha256": "stale"}))
            self.assertEqual(self.run_cli(*args), 1)
            self.output = self.root / "baked-verified"
            metadata.write_text(json.dumps({"streamed_curves_baked": True,
                                           "fbx_sha256": hashlib.sha256(source.read_bytes()).hexdigest()}))
            self.assertEqual(self.run_cli(*args, behavior="check-uolga-import"), 0)
        result = json.loads((self.output / "result.json").read_text())
        self.assertIs(result["models"][0]["animation_optimizer_enabled"], False)
        self.assertEqual(source.read_bytes(), b"controlled baked rig")

    def test_oberon_validates_the_animated_source_including_winter_driver(self):
        for model in ("2800100", "2800110"):
            folder = self.inputs / f"{model}_anim/Animator/chr"
            folder.mkdir(parents=True)
            (folder / "chr.fbx").write_bytes(model.encode())
            Image.new("RGBA", (2, 2), "red").save(folder / f"{model}.png")
        source = self.inputs / "2800100_anim/Animator/chr/chr.fbx"
        metadata = source.with_suffix(".export.json")
        for model in ("2800100", "2800110"):
            args = ("--preset", "new", "--only", model, "--mode", "render")
            for label, proof in [("missing", None), ("stale", "wrong"),
                                 ("valid", hashlib.sha256(source.read_bytes()).hexdigest())]:
                with self.subTest(model=model, proof=label):
                    self.output = self.root / (model + "-" + label)
                    metadata.unlink(missing_ok=True)
                    if proof is not None:
                        metadata.write_text(json.dumps({"streamed_curves_baked": True, "fbx_sha256": proof}))
                    result = self.run_cli(*args, behavior="check-oberon-import" if label == "valid" else "")
                    self.assertEqual(result, 0 if label == "valid" else 1)
                    if label != "valid":
                        self.assertFalse(list(self.output.rglob("*.webp")))


if __name__ == "__main__":
    unittest.main()
