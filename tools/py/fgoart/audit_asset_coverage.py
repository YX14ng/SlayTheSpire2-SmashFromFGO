"""Port de tools/audit_asset_coverage.ps1.

Recorre cada proyecto de personaje (carpeta con .csproj, sin ``decompiled``/``FGOCore``, con
``affects_gameplay`` distinto de false en su manifest) y verifica que existan, con el tamaño
correcto, los retratos de carta, iconos de powers/reliquias (+``_outline``), el set de charui
y los iconos de energía referenciados desde C#. Sale con 1 si falta algo.
"""

from __future__ import annotations

import argparse
import json
import re
from pathlib import Path

from . import common
from .common import log

EXCLUDED_PROJECTS = {"decompiled", "FGOCore"}
CHARUI_SETS = (
    ("character_icon_char_name.png", "char_select_char_name.png", "char_select_char_name_locked.png", "map_marker_char_name.png"),
    ("char_icon.png", "char_select.png", "char_select_locked.png", "map_marker.png"),
)
ENERGY_PATH_RE = re.compile(
    r'override\s+string\??\s+(?:BigEnergyIconPath|TextEnergyIconPath)\s*=>\s*"(?P<path>[^"]+)"\.ImagePath\(\)'
)
CARDS_JSON_RE = re.compile(r"[\\/]localization[\\/]eng[\\/]cards\.json$")
BIN_OBJ_RE = re.compile(r"[\\/](?:bin|obj)[\\/]")


def parse_args(argv: list[str] | None = None) -> argparse.Namespace:
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("--root", help="raíz del repo (default: la del script)")
    return parser.parse_args(argv)


def load_json(path: Path):
    with open(path, encoding="utf-8-sig") as fh:
        return json.load(fh)


def first_manifest(project: Path) -> Path | None:
    files = sorted(p for p in project.glob("*.json") if p.is_file())
    return files[0] if files else None


def is_gameplay_project(project: Path) -> bool:
    manifest_file = first_manifest(project)
    if manifest_file is None:
        return True
    manifest = load_json(manifest_file)
    if "affects_gameplay" not in manifest:
        return True
    return bool(manifest["affects_gameplay"])


def localized_names(file: Path, prefix: str) -> list[str]:
    if not file.exists():
        return []
    data = load_json(file)
    strip_prefix = re.compile("^" + re.escape(prefix) + "-", re.IGNORECASE)
    names = {
        strip_prefix.sub("", re.sub(r"\.title$", "", key)).lower()
        for key in data
        if re.search(r"\.title$", key)
    }
    return sorted(names)


class Audit:
    def __init__(self, root: Path) -> None:
        self.root = root
        self.missing: list[str] = []
        self.wrong_size: list[str] = []
        self.totals = {"Projects": 0, "Cards": 0, "Powers": 0, "Relics": 0}

    def assert_image(self, path: Path, width: int, height: int) -> None:
        if not path.exists():
            self.missing.append(common.relative(path, self.root))
            return
        try:
            actual_w, actual_h = common.image_size(path)
        except Exception as exc:  # noqa: BLE001
            self.wrong_size.append(f"{common.relative(path, self.root)}: no se pudo abrir ({exc})")
            return
        if width > 0 and height > 0 and (actual_w != width or actual_h != height):
            self.wrong_size.append(
                f"{common.relative(path, self.root)}: {actual_w}x{actual_h}, esperado {width}x{height}"
            )

    def projects(self) -> list[Path]:
        return [
            d
            for d in sorted(self.root.iterdir())
            if d.is_dir()
            and d.name not in EXCLUDED_PROJECTS
            and any(d.glob("*.csproj"))
            and is_gameplay_project(d)
        ]

    def audit_project(self, project: Path) -> None:
        candidates = sorted(p for p in project.rglob("cards.json") if CARDS_JSON_RE.search(str(p)))
        if not candidates:
            self.missing.append(f"{project.name}: localization/eng/cards.json")
            return
        cards_file = candidates[0]
        resource_root = cards_file.parent.parent.parent
        prefix = str(load_json(first_manifest(project))["id"]).upper()
        images = resource_root / "images"
        self.totals["Projects"] += 1

        cards = localized_names(cards_file, prefix)
        self.totals["Cards"] += len(cards)
        for name in cards:
            self.assert_image(images / "card_portraits" / f"{name}.png", 500, 380)
            self.assert_image(images / "card_portraits" / "big" / f"{name}.png", 1000, 760)
        self.assert_image(images / "card_portraits" / "card.png", 500, 380)
        self.assert_image(images / "card_portraits" / "big" / "card.png", 1000, 760)

        powers = localized_names(cards_file.parent / "powers.json", prefix)
        self.totals["Powers"] += len(powers)
        for name in powers:
            self.assert_image(images / "powers" / f"{name}.png", 0, 0)
            self.assert_image(images / "powers" / "big" / f"{name}.png", 0, 0)

        relics = localized_names(cards_file.parent / "relics.json", prefix)
        self.totals["Relics"] += len(relics)
        for name in relics:
            self.assert_image(images / "relics" / f"{name}.png", 0, 0)
            self.assert_image(images / "relics" / "big" / f"{name}.png", 0, 0)
            self.assert_image(images / "relics" / f"{name}_outline.png", 0, 0)

        complete_charui = any(all((images / "charui" / f).exists() for f in charui_set) for charui_set in CHARUI_SETS)
        if not complete_charui:
            self.missing.append(f"{project.name}: set completo images/charui")

        for source_file in sorted(project.rglob("*.cs")):
            if BIN_OBJ_RE.search(str(source_file)):
                continue
            source = source_file.read_text(encoding="utf-8-sig", errors="replace")
            for match in ENERGY_PATH_RE.finditer(source):
                self.assert_image(images / Path(match.group("path")), 0, 0)


def main(argv: list[str] | None = None) -> int:
    args = parse_args(argv)
    audit = Audit(common.resolve_root(args.root))
    for project in audit.projects():
        audit.audit_project(project)

    if audit.missing or audit.wrong_size:
        if audit.missing:
            log("Recursos faltantes:")
            for line in audit.missing:
                log(line)
        if audit.wrong_size:
            log("Dimensiones incorrectas:")
            for line in audit.wrong_size:
                log(line)
        return 1

    t = audit.totals
    log(f"Assets: OK ({t['Projects']} personajes, {t['Cards']} cartas, {t['Powers']} poderes, {t['Relics']} reliquias)")
    return 0
