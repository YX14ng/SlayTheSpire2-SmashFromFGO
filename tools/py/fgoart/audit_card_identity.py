"""Port de tools/audit_card_identity.ps1 (con la lista COMPLETA de mods: 12 personajes + U-Olga).

Lee ``docs/ART-CARD-IDENTITY.csv`` y verifica por carta: par normal/big presente y con
tamaño 500x380 / 1000x760, ``Backdrop`` existente, que el arte "official mapped artwork"
coincida (SHA256) con la referencia limpia de ``assets/reference/card_backgrounds``, que
``card.png`` sea copia del primer ``strike*`` (o de la primera carta), que no haya fuentes
CharaGraph / modelo 2D, y lista duplicados entre personajes (informativo). Sale con 1 si
hay problemas.
"""

from __future__ import annotations

import argparse
import csv
import re
from collections import Counter, defaultdict
from pathlib import Path

from . import common
from .common import log

# Proyecto → carpeta de recursos (relativa al root). audit_card_identity.ps1 sólo listaba 9.
RESOURCES: dict[str, str] = {
    "MashShielder": "MashShielder/MashShielder",
    "MorganBerserker": "MorganBerserker/MorganBerserker",
    "ArtoriaCaster": "ArtoriaCaster/ArtoriaCaster",
    "MordredSaber": "MordredSaber/MordredSaber",
    "GilgameshArcher": "GilgameshArcher/GilgameshArcher",
    "OkitaSaber": "OkitaSaber/OkitaSaber",
    "OberonPretender": "OberonPretender/OberonPretender",
    "SiegfriedSaber": "SiegfriedSaber/SiegfriedSaber",
    "Tiamat": "Tiamat/TiamatBeast",
    "AstolfoRider": "AstolfoRider/AstolfoRider",
    "KagetoraLancer": "KagetoraLancer/KagetoraLancer",
    "ShutenDouji": "ShutenDouji/ShutenDouji",
    "UOlgaMarieBeast": "UOlgaMarieBeast/UOlgaMarieBeast",
}
# Proyecto → subcarpeta en assets/reference/card_backgrounds (la referencia limpia).
BACKUP_NAMES: dict[str, str] = {name: Path(path).name for name, path in RESOURCES.items()}

MODEL2D_RESULTS = {"official direct charagraph", "official character fallback"}
STRIKE_RE = re.compile(r"^strike(?:_|$)")
SIZES = ((500, 380), (1000, 760))


def parse_args(argv: list[str] | None = None) -> argparse.Namespace:
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("--root", help="raíz del repo (default: la del script)")
    return parser.parse_args(argv)


def read_rows(path: Path) -> list[dict[str, str]]:
    with open(path, encoding="utf-8-sig", newline="") as fh:
        return list(csv.DictReader(fh))


def is_model2d_source(row: dict[str, str]) -> bool:
    asset = (row.get("AssetId") or "").lower()
    result = (row.get("Result") or "").lower()
    return asset.startswith("chara:") or result in MODEL2D_RESULTS


def format_table(rows: list[dict[str, str]], columns: tuple[str, ...]) -> list[str]:
    """Aproxima ``Format-Table -AutoSize``: encabezado, subrayado y filas alineadas."""
    widths = {c: max(len(c), *(len(r.get(c) or "") for r in rows)) for c in columns}
    lines = ["  ".join(c.ljust(widths[c]) for c in columns)]
    lines.append("  ".join("-" * widths[c] for c in columns))
    lines.extend("  ".join((r.get(c) or "").ljust(widths[c]) for c in columns) for r in rows)
    return lines


class Audit:
    def __init__(self, root: Path) -> None:
        self.root = root
        self.missing: list[str] = []
        self.bad_size: list[str] = []
        self.bad_source: list[str] = []
        self.mapped_mismatches: list[str] = []
        self.bad_fallback: list[str] = []
        self.hash_rows: list[tuple[str, str, str]] = []

    def portrait_root(self, project: str) -> Path:
        if project not in RESOURCES:
            raise KeyError(f"proyecto desconocido en ART-CARD-IDENTITY.csv: {project!r} (agregarlo a RESOURCES)")
        return self.root / RESOURCES[project] / "images" / "card_portraits"

    def check_row(self, row: dict[str, str]) -> None:
        project, card = row["Project"], row["Card"]
        portrait_root = self.portrait_root(project)
        normal = portrait_root / f"{card}.png"
        big = portrait_root / "big" / f"{card}.png"

        for path, (width, height) in zip((normal, big), SIZES):
            if not path.exists():
                self.missing.append(str(path))
                continue
            actual_w, actual_h = common.image_size(path)
            if actual_w != width or actual_h != height:
                self.bad_size.append(f"{path}: {actual_w}x{actual_h}")

        backdrop = row.get("Backdrop") or ""
        if backdrop and not (self.root / common.from_windows_path(backdrop)).exists():
            self.bad_source.append(f"{project}/{card}: {backdrop}")

        if (row.get("Result") or "").lower() == "official mapped artwork":
            reference_dir = self.root / "assets" / "reference" / "card_backgrounds" / BACKUP_NAMES[project]
            for actual, reference in ((normal, reference_dir / f"{card}.png"), (big, reference_dir / "big" / f"{card}.png")):
                if not reference.exists():
                    self.mapped_mismatches.append(f"missing reference: {reference}")
                elif common.sha256(actual) != common.sha256(reference):
                    self.mapped_mismatches.append(f"{project}/{card}: {actual}")

        if normal.exists():
            self.hash_rows.append((project, card, common.sha256(normal)))

    def check_fallback(self, project: str) -> None:
        portrait_root = self.portrait_root(project)
        if not portrait_root.is_dir():
            common.warn(f"aviso: {project} sin {common.relative(portrait_root, self.root)}, se omite")
            return
        cards = sorted(
            (p for p in portrait_root.glob("*.png") if p.is_file() and p.stem != "card"),
            key=lambda p: p.name.lower(),
        )
        if not cards:
            return
        source = next((p for p in cards if STRIKE_RE.search(p.stem)), cards[0])
        for expected, actual in (
            (source, portrait_root / "card.png"),
            (portrait_root / "big" / source.name, portrait_root / "big" / "card.png"),
        ):
            if not actual.exists():
                self.bad_fallback.append(f"{project} missing {actual}")
            elif common.sha256(expected) != common.sha256(actual):
                self.bad_fallback.append(f"{project} fallback differs: {actual}")

    def cross_duplicates(self) -> list[list[tuple[str, str]]]:
        groups: dict[str, list[tuple[str, str]]] = defaultdict(list)
        for project, card, digest in self.hash_rows:
            groups[digest].append((project, card))
        return [members for members in groups.values() if len({p for p, _ in members}) > 1]


def main(argv: list[str] | None = None) -> int:
    args = parse_args(argv)
    root = common.resolve_root(args.root)
    audit = Audit(root)

    rows = read_rows(root / "docs" / "ART-CARD-IDENTITY.csv")
    model2d_sources = [r for r in rows if is_model2d_source(r)]
    try:
        for row in rows:
            audit.check_row(row)
    except KeyError as exc:
        # portrait_root: Project del CSV que no está en RESOURCES (el .ps1 armaría una ruta
        # inexistente en silencio; acá cortamos con mensaje y exit 2)
        common.warn(f"error: {exc.args[0]}")
        return 2
    for project in RESOURCES:
        audit.check_fallback(project)
    duplicates = audit.cross_duplicates()

    result_counts = Counter(r.get("Result") or "" for r in rows)
    summary = {
        "ReportRows": len(rows),
        "MissingPairs": len(audit.missing),
        "WrongDimensions": len(audit.bad_size),
        "MissingSources": len(audit.bad_source),
        "InvalidFallbacks": len(audit.bad_fallback),
        "Model2DCardSources": len(model2d_sources),
        "MappedArtworkMismatches": len(audit.mapped_mismatches),
        "CrossCharacterDuplicateGroups": len(duplicates),
        "ResultCounts": "; ".join(f"{name}={count}" for name, count in result_counts.items()),
    }
    width = max(len(k) for k in summary)
    log("")
    for key, value in summary.items():
        log(f"{key.ljust(width)} : {value}")
    log("")

    failed = any((audit.missing, audit.bad_size, audit.bad_source, audit.bad_fallback, model2d_sources, audit.mapped_mismatches))
    if not failed:
        return 0

    def section(title: str, lines: list[str]) -> None:
        if lines:
            log(title)
            for line in lines:
                log(line)

    section("Missing:", audit.missing)
    section("Wrong dimensions:", audit.bad_size)
    section("Missing sources:", audit.bad_source)
    section("Invalid fallbacks:", audit.bad_fallback)
    if model2d_sources:
        section("Disallowed 2D model / CharaGraph card sources:", format_table(model2d_sources, ("Project", "Card", "Result", "AssetId")))
    section("Mapped artwork differs from its clean official reference:", audit.mapped_mismatches)
    if duplicates:
        log("Informational cross-character duplicates (allowed when mappings intentionally reuse official art):")
        for members in duplicates:
            for line in format_table([{"Project": p, "Card": c} for p, c in members], ("Project", "Card")):
                log(line)
            log("")
    return 1
