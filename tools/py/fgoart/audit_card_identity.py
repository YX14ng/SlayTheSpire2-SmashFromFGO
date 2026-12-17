"""Port de tools/audit_card_identity.ps1 (con la lista COMPLETA de mods: 12 personajes + U-Olga).

Lee ``docs/ART-CARD-IDENTITY.csv`` y verifica por carta: par normal/big presente y con
tamaño 500x380 / 1000x760, ``Backdrop`` registrado existente, que todas las categorías
coincidan (SHA256) con la referencia limpia de ``assets/reference/card_backgrounds`` y que
``card.png`` conserve el fallback del personaje. Admite las pinturas catalogadas y las
excepciones CharaGraph explícitas; también compara sus referencias. Exige exactamente una
fila por carta localizada actual. Lista duplicados entre personajes (informativo).
"""

from __future__ import annotations

import argparse
import csv
import re
from collections import Counter, defaultdict
from pathlib import Path

from . import common
from . import scene_sources
from .common import log
from .audit_asset_coverage import Audit as CoverageAudit, CARDS_JSON_RE, first_manifest, load_json, localized_names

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
# These characters shipped Quick as their generic portrait and have no Strike card.
FALLBACK_SOURCES = {name: "quick" for name in ("AstolfoRider", "KagetoraLancer", "ShutenDouji")}
PAINTING_CATALOGS = {"MorganBerserker": "paintings_morgan.csv", "KagetoraLancer": "paintings_kagetora.csv"}
RESULTS = {"official mapped artwork", "official command card", "official direct charagraph", "public domain painting",
           "official game scene", "original game capture", "ai-generated illustration"}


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
        self.inventory_errors: list[str] = []
        self.localized_cards = 0
        self.paintings = {}
        self.scene_sources = scene_sources.load_sources(root)
        for project, filename in PAINTING_CATALOGS.items():
            path = root / "assets/reference" / filename
            if path.is_file():
                self.paintings.update({(project, r["file"]): r for r in read_rows(path)})
        exceptions = root / "assets/reference/card_art_exceptions.csv"
        self.model2d_exceptions = {(r["Project"], r["Card"], r["AssetId"])
                                   for r in read_rows(exceptions)} if exceptions.is_file() else set()

    def is_allowed_model2d_source(self, row: dict[str, str]) -> bool:
        return (row.get("Project"), row.get("Card"), row.get("AssetId")) in self.model2d_exceptions

    def check_inventory(self, rows: list[dict[str, str]]) -> None:
        counts = Counter((row["Project"], row["Card"]) for row in rows)
        for (project, card), count in sorted(counts.items()):
            if count > 1:
                self.inventory_errors.append(f"{project}/{card}: {count} duplicate rows")
        expected = set()
        projects = CoverageAudit(self.root).projects()
        if not projects:
            self.inventory_errors.append("No gameplay projects found")
        for project in projects:
            files = sorted(p for p in project.rglob("cards.json") if CARDS_JSON_RE.search(str(p)))
            if not files:
                self.inventory_errors.append(f"{project.name}: missing localization/eng/cards.json")
                continue
            prefix = str(load_json(first_manifest(project))["id"]).upper()
            expected.update((project.name, card) for card in localized_names(files[0], prefix))
        self.localized_cards = len(expected)
        self.inventory_errors.extend(f"{project}/{card}: missing provenance row" for project, card in sorted(expected - counts.keys()))
        self.inventory_errors.extend(f"{project}/{card}: row absent from current localization" for project, card in sorted(counts.keys() - expected))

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

        result = (row.get("Result") or "").lower()
        asset = row.get("AssetId") or ""
        if result not in RESULTS:
            self.bad_source.append(f"{project}/{card}: unknown source classification {row.get('Result')!r}")
        expected_result = ("official direct charagraph" if asset.startswith("CHARA:")
                           else "public domain painting" if asset.startswith("PD:")
                           else "official game scene" if asset.startswith("SCENE:")
                           else "original game capture" if asset.startswith("CAPTURE:")
                           else "ai-generated illustration" if asset.startswith("ILLUSTRATION:")
                           else "official command card" if asset == "COMMAND"
                           else "official mapped artwork")
        if result in RESULTS and result != expected_result:
            self.bad_source.append(f"{project}/{card}: source classification differs from AssetId {asset!r}")
        if is_model2d_source(row) and not self.is_allowed_model2d_source(row):
            self.bad_source.append(f"{project}/{card}: unapproved CharaGraph/model source")
        if asset.startswith("ILLUSTRATION:"):
            original = Path("assets/reference/illustrations") / project / f"{card}.png"
            if (backdrop != original.as_posix() or not (self.root / original).is_file()
                    or asset != "ILLUSTRATION:" + common.sha256(self.root / original).lower()):
                self.bad_source.append(f"{project}/{card}: missing or changed approved illustration")
        if asset.startswith(scene_sources.PREFIXES):
            try:
                source = scene_sources.source_path(asset, self.root, self.scene_sources)
                if not backdrop or source != (self.root / common.from_windows_path(backdrop)).resolve():
                    raise ValueError("Backdrop differs from the catalogued original source")
            except (ValueError, KeyError) as exc:
                self.bad_source.append(f"{project}/{card}: {exc}")
        if result == "public domain painting" or (row.get("AssetId") or "").startswith("PD:"):
            painting = self.paintings.get((project, card))
            expected_asset = "PD:" + painting["commons_file"].removeprefix("File:") if painting else None
            if not painting or row.get("AssetId") != expected_asset:
                self.bad_source.append(f"{project}/{card}: painting absent from its character catalog or mismatched source")

        # Every classification, including command cards and exceptions, keeps the same
        # reference check. A typo in Result cannot silently remove this protection.
        reference_dir = self.root / "assets" / "reference" / "card_backgrounds" / BACKUP_NAMES[project]
        for actual, reference in ((normal, reference_dir / f"{card}.png"), (big, reference_dir / "big" / f"{card}.png")):
            if not reference.exists():
                self.mapped_mismatches.append(f"missing reference: {reference}")
            elif actual.exists() and common.sha256(actual) != common.sha256(reference):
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
        source = (portrait_root / f"{FALLBACK_SOURCES[project]}.png" if project in FALLBACK_SOURCES
                  else next((p for p in cards if STRIKE_RE.search(p.stem)), cards[0]))
        for expected, actual in (
            (source, portrait_root / "card.png"),
            (portrait_root / "big" / source.name, portrait_root / "big" / "card.png"),
        ):
            if not expected.exists():
                self.bad_fallback.append(f"{project} missing source {expected}")
            elif not actual.exists():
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
    disallowed_model2d = [r for r in model2d_sources if not audit.is_allowed_model2d_source(r)]
    try:
        audit.check_inventory(rows)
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
        "LocalizedCards": audit.localized_cards,
        "InventoryErrors": len(audit.inventory_errors),
        "ProvenanceProjects": len({r["Project"] for r in rows}),
        "FallbackProjects": len(RESOURCES),
        "MissingPairs": len(audit.missing),
        "WrongDimensions": len(audit.bad_size),
        "MissingSources": len(audit.bad_source),
        "InvalidFallbacks": len(audit.bad_fallback),
        "Model2DCardSources": len(model2d_sources),
        "DisallowedModel2DCardSources": len(disallowed_model2d),
        "MappedArtworkMismatches": len(audit.mapped_mismatches),
        "CrossCharacterDuplicateGroups": len(duplicates),
        "ResultCounts": "; ".join(f"{name}={count}" for name, count in result_counts.items()),
    }
    width = max(len(k) for k in summary)
    log("")
    for key, value in summary.items():
        log(f"{key.ljust(width)} : {value}")
    log("")

    failed = any((audit.inventory_errors, audit.missing, audit.bad_size, audit.bad_source, audit.bad_fallback, disallowed_model2d, audit.mapped_mismatches))
    if not failed:
        return 0

    def section(title: str, lines: list[str]) -> None:
        if lines:
            log(title)
            for line in lines:
                log(line)

    section("Inventory:", audit.inventory_errors)
    section("Missing:", audit.missing)
    section("Wrong dimensions:", audit.bad_size)
    section("Missing sources:", audit.bad_source)
    section("Invalid fallbacks:", audit.bad_fallback)
    if disallowed_model2d:
        section("Disallowed 2D model / CharaGraph card sources:", format_table(disallowed_model2d, ("Project", "Card", "Result", "AssetId")))
    section("Artwork differs from its approved reference:", audit.mapped_mismatches)
    if duplicates:
        log("Informational cross-character duplicates (allowed when mappings intentionally reuse official art):")
        for members in duplicates:
            for line in format_table([{"Project": p, "Card": c} for p, c in members], ("Project", "Card")):
                log(line)
            log("")
    return 1
