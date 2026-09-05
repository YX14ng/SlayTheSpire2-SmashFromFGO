"""Port de tools/make_card_art.ps1.

Descarga arte de Craft Essences / CharaGraphs (Atlas Academy) y lo recorta a los formatos de
carta de StS2. Entrada: CSV con columnas ``file,assetId`` y opcionales ``cropX,cropY``
(``assetId`` = id interno del CE, ej. 9400970, o ``CHARA:504500a@1`` para un charagraph).
Salida: ``<out-dir>/<file>.png`` (500x380) y ``<out-dir>/big/<file>.png`` (1000x760).
"""

from __future__ import annotations

import re

import argparse
import csv
from pathlib import Path

from . import common
from .common import ATLAS, log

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


def render_row(row: dict[str, str], out_dir: Path, cache: Path) -> None:
    if not (row.get("file") or "").strip():
        # el .ps1 escribiría "<out>\.png"; acá es un fallo contado en "de N"
        raise ValueError("fila sin 'file'")
    url, cached = source_for(row["assetId"], cache)
    common.cached_download(url, cached)
    focus_x = parse_focus(row.get("cropX"), DEFAULT_FOCUS_X)
    focus_y = parse_focus(row.get("cropY"), DEFAULT_FOCUS_Y)
    src = common.open_rgba(cached)
    name = row["file"]
    # el .ps1 no toca PixelOffsetMode → corrimiento de GdiPlus (ver common.resample_region)
    common.save_png(common.crop_card(src, *CARD, focus_x, focus_y, gdi_offset=True), out_dir / f"{name}.png")
    common.save_png(common.crop_card(src, *CARD_BIG, focus_x, focus_y, gdi_offset=True), out_dir / "big" / f"{name}.png")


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
    ok = 0
    failures: list[str] = []
    for row in rows:
        try:
            render_row(row, out_dir, cache)
            ok += 1
        except Exception as exc:  # noqa: BLE001 - el .ps1 acumula cualquier error por fila
            failures.append(f"{row.get('file')} ({row.get('assetId')}): {exc}")
    log(f"OK: {ok} de {len(rows)}")
    if failures:
        log("FALLOS:")
        for line in failures:
            log(line)
    return 1 if failures else 0
