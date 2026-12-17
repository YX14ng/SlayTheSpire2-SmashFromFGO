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
    r'override\s+string\??\s+(?P<kind>Big|Text)EnergyIconPath\s*=>\s*"(?P<path>[^"]+)"\.ImagePath\(\)'
)
CARDS_JSON_RE = re.compile(r"[\\/]localization[\\/]eng[\\/]cards\.json$")
BIN_OBJ_RE = re.compile(r"[\\/](?:bin|obj)[\\/]")
CS_NON_CODE_RE = re.compile(
    r'//[^\r\n]*|/\*.*?\*/|@"(?:""|[^"])*"|\$?"(?:\\.|[^"\\])*"|\'(?:\\.|[^\'\\])*\'',
    re.DOTALL,
)
CLASS_RE = re.compile(r"\bclass\s+(?P<name>[A-Za-z_]\w*)[^{};]*\{")
# These empty subclasses only persist a numeric bonus. FgoPowerMagnitude hides
# them from the UI. Keep the normal icon check for classes with their own body.
MAGNITUDE_RE = re.compile(r"\bsealed\s+class\s+(\w+)\s*:\s*FgoPowerMagnitude\s*;")
POWER_ICON_RE = re.compile(
    r'\boverride\s+string\??\s+Custom(?P<kind>Packed|Big)IconPath\s*=>\s*'
    r'"(?P<path>[^"\\]+)"\s*\.\s*(?P<helper>Power|BigPower)ImagePath\s*\(\s*\)\s*;'
)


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
    # A table also contains UI.NP.title and other tooltip fragments. Only top-level
    # model entries name assets; dotted subkeys do not represent additional cards.
    model_title = re.compile("^" + re.escape(prefix) + r"-([A-Z0-9_]+)\.title$", re.IGNORECASE)
    names = {
        match.group(1).lower()
        for key in data
        if (match := model_title.fullmatch(key))
    }
    return sorted(names)


def model_name(name: str) -> str:
    # Model IDs split consecutive capitals too (e.g. QP -> Q_P).
    return re.sub(r"(?<=[A-Za-z0-9])(?=[A-Z])", "_", name).lower()


def explicit_power_icons(source: str, images: Path) -> dict[str, dict[str, Path]]:
    """Resolve direct literal icon aliases, not the generic runtime fallback.

    Keep conventional asset checks for other expressions. Mask comments/strings while
    locating class bodies so a neighboring class or a commented override cannot waive
    a model's own icon. The alias target still passes the normal image validation.
    """
    code = CS_NON_CODE_RE.sub(lambda match: " " * len(match[0]), source)
    classes = []
    for match in CLASS_RE.finditer(code):
        start = match.end()
        depth, end = 1, start
        while depth and end < len(code):
            depth += (code[end] == "{") - (code[end] == "}")
            end += 1
        if depth == 0:
            name = model_name(match["name"])
            classes.append((start, end, name))

    aliases: dict[str, dict[str, Path]] = {}
    for match in POWER_ICON_RE.finditer(source):
        if code[match.start():match.start() + len("override")] != "override":
            continue
        owners = [item for item in classes if item[0] <= match.start() < item[1]]
        if not owners:
            continue
        _, _, name = min(owners, key=lambda item: item[1] - item[0])
        folder = images / "powers"
        if match["helper"] == "BigPower":
            folder /= "big"
        aliases.setdefault(name, {})[match["kind"]] = folder / match["path"]
    return aliases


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

    def assert_energy_icon(self, path: Path, size: int, resource_root: Path) -> None:
        if path.suffix.lower() != ".tres":
            self.assert_image(path, 0, 0)
            return
        if not path.is_file():
            self.missing.append(common.relative(path, self.root))
            return
        try:
            text = path.read_text(encoding="utf-8-sig")
            if not re.search(r'^\[gd_resource\s+[^\]\r\n]*\btype="AtlasTexture"', text, re.MULTILINE):
                raise ValueError("se esperaba un recurso AtlasTexture")
            region = re.search(r'^\s*region\s*=\s*Rect2\(([^)]+)\)\s*$', text, re.MULTILINE)
            if region is None or tuple(float(n.strip()) for n in region[1].split(",")) != (0, 0, size, size):
                raise ValueError(f"region debe ser Rect2(0, 0, {size}, {size})")
            atlas_ref = re.search(r'^\s*atlas\s*=\s*ExtResource\("([^"]+)"\)\s*$', text, re.MULTILINE)
            resources = [dict(re.findall(r'(\w+)="([^"]*)"', entry))
                         for entry in re.findall(r'^\[ext_resource\s+([^\]\r\n]+)\]', text, re.MULTILINE)]
            atlas_entry = next((entry for entry in resources
                                if atlas_ref and entry.get("id") == atlas_ref[1]), None)
            if atlas_entry is None or atlas_entry.get("type") != "Texture2D":
                raise ValueError("atlas debe referenciar una Texture2D externa")
            atlas_path = atlas_entry.get("path", "")
            if not atlas_path.startswith("res://"):
                raise ValueError("el atlas debe declarar su ruta res://")
            atlas = resource_root.parent / atlas_path.removeprefix("res://")
            if not atlas.is_file():
                self.missing.append(common.relative(atlas, self.root))
                return
            try:
                with common.open_rgba(atlas) as image:
                    atlas_width, atlas_height = image.size
            except (OSError, ValueError) as exc:
                raise ValueError(f"atlas {common.relative(atlas, self.root)} no es una imagen válida: {exc}") from exc
            import_path = Path(str(atlas) + ".import")
            if not import_path.is_file():
                self.missing.append(common.relative(import_path, self.root))
                return
            imported = import_path.read_text(encoding="utf-8-sig")
            limit = re.search(r'^\s*process/size_limit\s*=\s*(\d+)\s*$', imported, re.MULTILINE)
            # The energy AtlasTexture uses the top-left cell of a 2x2 FGO sheet.
            # A generic 1024 limit leaves the fixed 74/24 region cropping only a corner.
            expected_limit = size * 2
            if limit is None or int(limit[1]) != expected_limit:
                raise ValueError(f"process/size_limit del atlas debe ser {expected_limit}")
            if atlas_width != atlas_height or atlas_width < expected_limit:
                raise ValueError(
                    f"atlas {atlas_width}x{atlas_height}: se esperaba una hoja 2x2 cuadrada "
                    f"de al menos {expected_limit}x{expected_limit} para la region"
                )
        except (OSError, ValueError) as exc:
            self.wrong_size.append(f"{common.relative(path, self.root)}: {exc}")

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
        sources = [source_file.read_text(encoding="utf-8-sig", errors="replace")
                   for source_file in sorted(project.rglob("*.cs"))
                   if not BIN_OBJ_RE.search(str(source_file))]
        power_icons: dict[str, dict[str, Path]] = {}
        hidden = set()
        for source in sources:
            if "FgoPowerMagnitude" in source:
                code = CS_NON_CODE_RE.sub(" ", source)
                hidden.update(model_name(name) for name in MAGNITUDE_RE.findall(code))
            for name, icons in explicit_power_icons(source, images).items():
                power_icons.setdefault(name, {}).update(icons)
        for name in powers:
            if name in hidden:
                continue
            icons = power_icons.get(name, {})
            self.assert_image(icons.get("Packed", images / "powers" / f"{name}.png"), 0, 0)
            self.assert_image(icons.get("Big", images / "powers" / "big" / f"{name}.png"), 0, 0)

        relics = localized_names(cards_file.parent / "relics.json", prefix)
        self.totals["Relics"] += len(relics)
        for name in relics:
            self.assert_image(images / "relics" / f"{name}.png", 0, 0)
            self.assert_image(images / "relics" / "big" / f"{name}.png", 0, 0)
            self.assert_image(images / "relics" / f"{name}_outline.png", 0, 0)

        complete_charui = any(all((images / "charui" / f).exists() for f in charui_set) for charui_set in CHARUI_SETS)
        if not complete_charui:
            self.missing.append(f"{project.name}: set completo images/charui")

        for source in sources:
            for match in ENERGY_PATH_RE.finditer(source):
                size = 74 if match.group("kind") == "Big" else 24
                self.assert_energy_icon(images / Path(match.group("path")), size, resource_root)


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
