#!/usr/bin/env python3
"""Run the existing MegaDot renderer in isolated projects on Linux or Windows.

Outputs and logs go to staging. Character assets and render.gd are never overwritten.
See docs/TOOLCHAIN-LINUX.md for extraction, rendering and import requirements.
"""

import argparse
from datetime import datetime
import hashlib
import json
import os
from pathlib import Path
import re
import shutil
import subprocess
import sys
import tempfile

from PIL import Image
from fgo_fbx_selectors import linearize_binary_scale_selectors

ROOT = Path(__file__).resolve().parent.parent
PRESETS = {
    "mash": ["800100", "800150", "800200"],
    "morgan": ["704020", "505320", "704030"],
    "artoria": ["504520", "704710", "704720"],
    "new": ["100800", "100900", "200200", "102700", "2800100", "2800110", "2800120"],
    "tiamat": ["9935400", "9935410"],
    "kagetora": ["303800", "901820"],
    "shuten": ["602100", "504000"],
    "astolfo": ["400400"],
    "uolga": ["4000100", "4000120"],
}
MODES = ("list", "listdeep", "probe", "check", "render", "measure", "save", "debug")
RENDER_FILES = ("project.godot", "render.tscn", "render.gd", "uolga_selectors.json")
WIDE_CANVAS_MODELS = {"400400", "4000100", "4000120"}
PRECISE_ANIMATION_MODELS = {"4000100", "4000120", "2800100", "2800110"}


def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def find_engine(explicit, root):
    if explicit:
        candidate = Path(explicit).expanduser()
        if candidate.is_file():
            return candidate.resolve()
        resolved = shutil.which(explicit)
        if resolved:
            return Path(resolved)
        raise ValueError(f"MegaDot no existe: {explicit}")
    relative = ("MegaDot/MegaDot_v4.5.1-stable_mono_win64_console.exe" if os.name == "nt"
                else "MegaDotLinux/MegaDot_v4.5.1-stable_mono_linux.x86_64")
    return find_engine(str(root / relative), root)


def resolve_fbx(model, extracted):
    base = extracted / f"{model}_anim"
    candidates = [base / group / node / f"{node}.fbx"
                  for group in ("Animator", "FBX_Animator") for node in ("chr", "model")]
    fbx = next((p for p in candidates if p.is_file()), None)
    if fbx is None:
        raise ValueError(f"Falta el FBX animado de {model} bajo {base}")
    return fbx


def resolve_model(model, extracted, bundles):
    base = extracted / f"{model}_anim"
    fbx = resolve_fbx(model, extracted)
    # Preserve original atlas names, including the multi-atlas Tiamat rig. A single
    # atlas can live beside the FBX, at the extraction root, or in the bundle cache.
    textures = {}
    for folder in (bundles, base, fbx.parent):
        for p in sorted(folder.glob(f"{model}*.png")):
            if re.fullmatch(rf"{model}(?:_\d+)?\.png", p.name):
                textures[p.name] = p
    if not textures:
        raise ValueError(f"Faltan atlas de {model}")
    driver = None
    if model in ("2800110", "2800120"):
        driver = resolve_fbx("2800100", extracted)
    return dict(id=model, fbx=fbx, textures=textures, driver=driver)


def crop_text(path, canvas=(2048, 2048)):
    text = path.read_text()
    rows = [line.split() for line in text.splitlines() if line.strip()]
    if not rows:
        raise ValueError(f"Crop vacío: {path}")
    normalized = []
    for row in rows:
        if len(row) != 4:
            raise ValueError(f"Crop inválido: {path}")
        x, y, w, h = map(int, row)
        if min(x, y) < 0 or min(w, h) <= 0 or x + w > canvas[0] or y + h > canvas[1]:
            raise ValueError(f"Crop fuera del lienzo: {path}")
        normalized.append(f"{x} {y} {w} {h}\n")
    return "".join(normalized)


def verify_frames(folder, log, mode):
    files = sorted(folder.rglob("*.webp"))
    if not files:
        raise ValueError(f"{mode} no produjo fotogramas: {folder}")
    if mode == "save":
        counts = {name: int(n) for name, n in re.findall(r"^\s+(\w+)\s*:\s*(\d+) frames\s*$", log, re.M)}
        if not counts or any(n < 1 for n in counts.values()):
            raise ValueError("El renderer no confirmó las secuencias completas")
        actual = {p.name: len(list(p.glob("*.webp"))) for p in folder.iterdir() if p.is_dir()}
        if actual != counts:
            raise ValueError(f"Fotogramas incompletos: esperado {counts}, obtenido {actual}")
    elif mode == "debug":
        selections = re.findall(r"^DEBUG (.+?): (\[[^\n]*\])\s*$", log, re.M)
        if not selections:
            raise ValueError("El renderer no confirmó los snapshots seleccionados")
        expected = set()
        for name, serialized in selections:
            picks = json.loads(serialized)
            if not picks:
                raise ValueError(f"La selección de snapshots de {name} está vacía")
            expected.update(f"debug_{name}_{i:03d}.webp" for i in picks)
        if {p.name for p in files} != expected:
            raise ValueError("Snapshots incompletos respecto de la selección del renderer")
    elif mode == "check" and [p.name for p in files] != ["debug_check.webp"]:
        raise ValueError("Falta el snapshot de check")
    inventory = []
    for path in files:
        with Image.open(path) as image:
            image.load()
            if image.format != "WEBP" or min(image.size) <= 0:
                raise ValueError(f"Fotograma inválido: {path}")
            inventory.append(dict(path=str(path.relative_to(folder)), size=image.size,
                                  visible=image.convert("RGBA").getchannel("A").getbbox() is not None,
                                  sha256=sha(path)))
    if not any(row["visible"] for row in inventory):
        raise ValueError("Todos los fotogramas están vacíos")
    if mode == "save" and len({tuple(row["size"]) for row in inventory}) != 1:
        raise ValueError("Las secuencias no comparten el lienzo recortado")
    return inventory


def run_engine(engine, project, output, label, extra, timeout, records, expect_done=False):
    cmd = [str(engine), "--path", str(project), "--audio-driver", "Dummy", "--log-file", str(output / f"{label}.engine.log"), *extra]
    log_path = output / f"{label}.log"
    with log_path.open("w") as log:
        try:
            result = subprocess.run(cmd, stdout=log, stderr=subprocess.STDOUT, timeout=timeout)
            code = result.returncode
        except subprocess.TimeoutExpired:
            code = 124
    records.append(dict(command=cmd, exit_code=code, log=str(log_path)))
    (output.parent / "commands.json").write_text(json.dumps(records, indent=2))
    text = log_path.read_text(errors="replace")
    if code or (expect_done and ("=== DONE ===" not in text or re.search(r"^(?:SCRIPT )?ERROR:", text, re.M))):
        raise RuntimeError(f"MegaDot falló en {label} (exit {code}); ver {log_path}")
    print(f"{label}: OK", flush=True)
    return text


def execute(args):
    root = args.root.resolve()
    engine = find_engine(args.megadot, root)
    models = PRESETS[args.preset] if args.preset else [args.model]
    if args.only:
        models = [m for m in models if m == args.only]
    if not models or any(not re.fullmatch(r"\d+", m) for m in models):
        raise ValueError("La selección no contiene modelos válidos")
    extracted = (args.extracted_dir or root / "assets/reference/extracted").resolve()
    bundles = (args.bundles_dir or root / "assets/reference/bundles").resolve()
    forms = [resolve_model(m, extracted, bundles) for m in models]
    renderer = root / "tools/render_project"
    for name in RENDER_FILES:
        if not (renderer / name).is_file():
            raise ValueError(f"Falta {renderer / name}")
    canvas = (3072, 2048) if models[0] in WIDE_CANVAS_MODELS else (2048, 2048)
    crop = crop_text(args.crop_file, canvas) if args.mode == "save" else ""
    output = (args.output or root / "dist/animation-renders" /
              f"{args.preset or args.model}-{datetime.now():%Y%m%d-%H%M%S-%f}").resolve()
    if output.exists() and any(output.iterdir()):
        raise ValueError(f"La salida debe estar vacía para evitar mezclar ejecuciones: {output}")
    output.mkdir(parents=True, exist_ok=True)
    records = []
    report = dict(status="running", mode=args.mode, engine=str(engine), engine_sha256=sha(engine),
                  renderer_sha256=sha(renderer / "render.gd"), canvas=canvas,
                  renderer_files_sha256={name: sha(renderer / name) for name in RENDER_FILES}, models=[])
    try:
        with tempfile.TemporaryDirectory(prefix="fgo-render-") as temporary:
            work = Path(temporary)
            for form in forms:
                model = form["id"]
                project = work / model
                project.mkdir()
                out = output / model
                out.mkdir()
                for name in RENDER_FILES:
                    shutil.copyfile(renderer / name, project / name)
                shutil.copyfile(form["fbx"], project / "chr.fbx")
                if form["driver"]:
                    shutil.copyfile(form["driver"], project / "anim.fbx")
                for name, source in form["textures"].items():
                    shutil.copyfile(source, project / name)
                entry = dict(id=model, fbx=str(form["fbx"]), fbx_sha256=sha(form["fbx"]),
                             textures={name: sha(p) for name, p in form["textures"].items()})
                report["models"].append(entry)
                if form["driver"]:
                    entry["driver"] = dict(path=str(form["driver"]), sha256=sha(form["driver"]))
                if model in PRECISE_ANIMATION_MODELS:
                    # Winter Oberon uses the base rig as its animation driver. Verify
                    # the animated source, not the unanimated mesh export.
                    animation_source = form["driver"] or form["fbx"]
                    export_metadata = animation_source.with_suffix(".export.json")
                    if args.mode in ("render", "save"):
                        metadata = json.loads(export_metadata.read_text()) if export_metadata.exists() else {}
                        if (metadata.get("streamed_curves_baked") is not True or
                                metadata.get("fbx_sha256") != sha(animation_source)):
                            raise ValueError(f"El modelo {model} requiere export_fgo_animator.py --bake-streamed-curves "
                                             "para conservar las uniones del rig")
                        entry["export_metadata"] = metadata
                    # The source rig is centimeters tall before normalization. Godot's
                    # default animation optimizer rounds away small attachment motions.
                    # Set node import options before the first import, including debug.
                    for fbx_name in ("chr.fbx", "anim.fbx"):
                        if (project / fbx_name).exists():
                            (project / (fbx_name + ".import")).write_text(
                                '[remap]\nimporter="scene"\n\n[params]\nfbx/importer=0\n'
                                '_subresources={"nodes": {"PATH:AnimationPlayer": '
                                '{"optimizer/enabled": false, "compression/enabled": false}}}\n')
                    entry["animation_optimizer_enabled"] = False
                if model in ("4000100", "4000120"):
                    # Work only on the staged copy: keep the official export byte-exact.
                    correction = linearize_binary_scale_selectors(project / "chr.fbx")
                    declared = json.loads((renderer / "uolga_selectors.json").read_text())[model]
                    if correction.pop("selectors") != declared:
                        raise ValueError(f"Los selectores de {model} no coinciden con el rig verificado")
                    entry["fbx_selector_correction"] = dict(
                        **correction, staged_fbx_sha256=sha(project / "chr.fbx"),
                        tool_sha256=sha(Path(__file__).with_name("fgo_fbx_selectors.py")))
                run_engine(engine, project, out, "import", ["--headless", "--editor", "--import"],
                           args.timeout, records)
                for source in [*project.glob("*.fbx"), *project.glob("*.png")]:
                    imported = source.with_suffix(source.suffix + ".import")
                    if not imported.exists() or "valid=false" in imported.read_text():
                        raise RuntimeError(f"Import inválido: {source}; ver {out / 'import.log'}")
                if args.mode in ("render", "measure"):
                    run_pass = "measure"
                else:
                    run_pass = args.mode
                if run_pass != "save":
                    extra = ["--headless"] if run_pass == "list" else ["--rendering-method", "gl_compatibility"]
                    extra += ["--", f"--pass={run_pass}", f"--debug-from={args.debug_from}",
                              f"--debug-to={args.debug_to}", f"--debug-step={args.debug_step}"]
                    if args.debug_clips:
                        extra.append(f"--debug-clips={args.debug_clips}")
                    if args.force_retarget:
                        extra.append("--force-retarget")
                    log = run_engine(engine, project, out, run_pass, extra, args.timeout, records, True)
                    if run_pass == "list" and "CLIP:" not in log:
                        raise RuntimeError(f"El modelo {model} no tiene clips: {out / 'list.log'}")
                    if run_pass == "measure":
                        crop += crop_text(project / "crop_union.txt", canvas)
                    elif run_pass in ("debug", "check"):
                        snapshots = out / "snapshots"
                        snapshots.mkdir()
                        for p in project.glob("debug_*.webp"):
                            shutil.copyfile(p, snapshots / p.name)
                        entry["frames"] = verify_frames(snapshots, log, run_pass)
            if crop:
                (output / "crop_union.txt").write_text(crop)
            if args.mode in ("render", "save"):
                for form, entry in zip(forms, report["models"]):
                    project = work / form["id"]
                    out = output / form["id"]
                    (project / "crop_union.txt").write_text(crop)
                    extra = ["--rendering-method", "gl_compatibility", "--", "--pass=save"]
                    if args.force_retarget:
                        extra.append("--force-retarget")
                    log = run_engine(engine, project, out, "save", extra, args.timeout, records, True)
                    entry["frames"] = verify_frames(project / "frames", log, "save")
                    shutil.copytree(project / "frames", out / "frames")
        report["status"] = "complete"
    except (OSError, ValueError, RuntimeError) as exc:
        report["status"] = "failed"
        report["error"] = str(exc)
        raise
    finally:
        (output / "result.json").write_text(json.dumps(report, indent=2))
    print(f"RENDER_OUTPUT={output}")


def main(argv=None):
    parser = argparse.ArgumentParser(description=__doc__)
    selector = parser.add_mutually_exclusive_group(required=True)
    selector.add_argument("--preset", choices=PRESETS)
    selector.add_argument("--model")
    parser.add_argument("--only", help="filtra un modelo del preset; error si no coincide")
    parser.add_argument("--mode", choices=MODES, default="list")
    parser.add_argument("--root", type=Path, default=ROOT)
    parser.add_argument("--extracted-dir", type=Path)
    parser.add_argument("--bundles-dir", type=Path)
    parser.add_argument("--megadot")
    parser.add_argument("--output", type=Path)
    parser.add_argument("--crop-file", type=Path, help="requerido para save; render mide antes de guardar")
    parser.add_argument("--debug-clips", default="")
    parser.add_argument("--debug-from", type=int, default=0)
    parser.add_argument("--debug-to", type=int, default=-1)
    parser.add_argument("--debug-step", type=int, default=5)
    parser.add_argument("--force-retarget", action="store_true")
    parser.add_argument("--timeout", type=int, default=600, help="segundos por proceso de MegaDot")
    args = parser.parse_args(argv)
    if args.mode == "save" and args.crop_file is None:
        parser.error("save requiere --crop-file; usar --mode render para medir y guardar")
    if args.debug_step < 1 or args.timeout < 1 or args.debug_from < 0 or args.debug_to < -1:
        parser.error("step/timeout deben ser positivos y los índices de frames válidos")
    if args.debug_to >= 0 and args.debug_to < args.debug_from:
        parser.error("debug-to no puede ser menor que debug-from")
    try:
        execute(args)
    except (OSError, ValueError, RuntimeError) as exc:
        print(f"ERROR: {exc}", file=sys.stderr)
        return 1
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
