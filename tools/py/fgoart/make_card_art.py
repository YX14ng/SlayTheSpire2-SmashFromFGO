"""Port de tools/make_card_art.ps1.

Descarga arte de Craft Essences / CharaGraphs (Atlas Academy) y lo recorta a los formatos de
carta de StS2. Entrada: CSV con columnas ``file,assetId`` y opcionales ``cropX,cropY``
(``assetId`` = id interno del CE, ej. 9400970, o ``CHARA:504500a@1`` para un charagraph).
Escenas ``SCENE:`` y capturas ``CAPTURE:`` requieren el catálogo de procedencia
``assets/reference/card_scene_sources.json``. ``cropRect`` fija el recorte en píxeles
``x y width height``; ``backgroundAssetId`` permite un fondo oficial para inserts con alfa.
Salida: ``<out-dir>/<file>.png`` (500x380) y ``<out-dir>/big/<file>.png`` (1000x760).
"""

from __future__ import annotations

import re

import argparse
import csv
from pathlib import Path

from . import common
from .common import ATLAS, log
from . import scene_sources

CARD = (500, 380)
CARD_BIG = (1000, 760)
DEFAULT_FOCUS_X = 0.5
DEFAULT_FOCUS_Y = 0.28


def parse_args(argv: list[str] | None = None) -> argparse.Namespace:
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("--mapping-csv", required=True, help="CSV file,assetId[,cropX,cropY]")
    parser.add_argument(
        "--out-dir",
        help="carpeta card_portraits destino (default: <root>/MashShielder/MashShielder/images/card_portraits)",
    )
    parser.add_argument("--root", help="raíz del repo (default: la del script)")
    parser.add_argument("--cache-dir", help="caché de descargas (default: <root>/assets/reference/ce/art)")
    return parser.parse_args(argv)


def source_for(asset_id: str, cache: Path) -> tuple[str, Path]:
    """Resuelve URL y ruta cacheada de un assetId (CE o ``CHARA:<cid>``)."""
    if asset_id.upper().startswith("CHARA:"):
        # charagraph de servant: CHARA:504500a@1 -> CharaGraph/504500/504500a@1.png
        cid = asset_id[6:]
        svt = re.match(r"\d+", cid).group(0)  # id de servant = prefijo numérico (6 o 7 dígitos)
        return f"{ATLAS}/CharaGraph/{svt}/{cid}.png", cache / f"chara_{cid.replace('@', '_')}.png"
    return f"{ATLAS}/CharaGraph/{asset_id}/{asset_id}a.png", cache / f"{asset_id}.png"


def parse_focus(value: str | None, default: float) -> float:
    if value is None or value.strip() == "":
        return default
    return float(value.strip())


def render_row(row: dict[str, str], out_dir: Path, cache: Path,
               root: Path, sources: dict[str, dict]) -> None:
    if not (row.get("file") or "").strip():
        # el .ps1 escribiría "<out>\.png"; acá es un fallo contado en "de N"
        raise ValueError("fila sin 'file'")
    asset_id = row["assetId"]
    if asset_id.startswith(scene_sources.PREFIXES):
        cached = scene_sources.source_path(asset_id, root, sources)
    else:
        url, cached = source_for(asset_id, cache)
        common.cached_download(url, cached)
    focus_x = parse_focus(row.get("cropX"), DEFAULT_FOCUS_X)
    focus_y = parse_focus(row.get("cropY"), DEFAULT_FOCUS_Y)
    src = common.open_rgba(cached)
    name = row["file"]
    rect = scene_sources.crop_rect(row["cropRect"], src.size) if row.get("cropRect") else None
    background = None
    if row.get("backgroundAssetId"):
        background = common.open_rgba(scene_sources.source_path(row["backgroundAssetId"], root, sources))
    for folder, size in ((out_dir, CARD), (out_dir / "big", CARD_BIG)):
        # Legacy CE crops preserve the established GDI offset. Explicit scene crops
        # use integer source pixels and render both sizes directly from that source.
        rendered = (common.resample_region(src, rect, *size, gdi_offset=False) if rect else
                    common.crop_card(src, *size, focus_x, focus_y, gdi_offset=True))
        if background is not None:
            layer = common.crop_card(background, *size, 0.5, 0.5, gdi_offset=False)
            layer.alpha_composite(rendered)
            rendered = layer
        common.save_png(rendered, folder / f"{name}.png")


def read_mapping(path: Path) -> list[dict[str, str]]:
    """Todas las filas, como ``Import-Csv``: no se descarta ninguna para que el conteo
    ``OK: n de N`` sea el mismo que el del .ps1 (las inválidas caen en FALLOS)."""
    with open(path, encoding="utf-8-sig", newline="") as fh:
        return list(csv.DictReader(fh))


def main(argv: list[str] | None = None) -> int:
    args = parse_args(argv)
    root = common.resolve_root(args.root)
    out_dir = Path(args.out_dir) if args.out_dir else root / "MashShielder/MashShielder/images/card_portraits"
    cache = Path(args.cache_dir) if args.cache_dir else root / "assets/reference/ce/art"
    (out_dir / "big").mkdir(parents=True, exist_ok=True)
    cache.mkdir(parents=True, exist_ok=True)

    rows = read_mapping(Path(args.mapping_csv))
    sources = scene_sources.load_sources(root)
    ok = 0
    failures: list[str] = []
    for row in rows:
        try:
            render_row(row, out_dir, cache, root, sources)
            ok += 1
        except Exception as exc:  # noqa: BLE001 - el .ps1 acumula cualquier error por fila
            failures.append(f"{row.get('file')} ({row.get('assetId')}): {exc}")
    log(f"OK: {ok} de {len(rows)}")
    if failures:
        log("FALLOS:")
        for line in failures:
            log(line)
    return 1 if failures else 0
