"""Port de tools/make_face_icons.ps1.

Recorta la cara del charagraph para el icono del panel superior y el marcador de mapa.
``--face-x/--face-y`` = centro de la cara en px del charagraph; ``--side`` = lado del cuadrado
de recorte; salida ``character_icon_char_name.png`` y ``map_marker_char_name.png`` de
``--out-size`` px.
"""

from __future__ import annotations

import argparse
from pathlib import Path

from . import common
from .common import log, ps_int

OUTPUT_NAMES = ("character_icon_char_name.png", "map_marker_char_name.png")


def parse_args(argv: list[str] | None = None) -> argparse.Namespace:
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("--source", help="charagraph fuente (default: <root>/assets/reference/charagraph/mash_base_final.png)")
    parser.add_argument("--out-dir", help="carpeta charui destino (default: <root>/MashShielder/MashShielder/images/charui)")
    parser.add_argument("--face-x", type=int, default=210)
    parser.add_argument("--face-y", type=int, default=95)
    parser.add_argument("--side", type=int, default=180)
    parser.add_argument("--out-size", type=int, default=128)
    parser.add_argument("--root", help="raíz del repo (default: la del script)")
    return parser.parse_args(argv)


def crop_face(src, face_x: int, face_y: int, side: int, out_size: int):
    x = max(0, min(src.width - side, face_x - ps_int(side / 2)))
    y = max(0, min(src.height - side, face_y - ps_int(side / 2)))
    log(f"crop: x={x} y={y} side={side} (centro {face_x},{face_y}) de {src.width}x{src.height}")
    region = src.crop((x, y, x + side, y + side))
    # make_face_icons.ps1 fija PixelOffsetMode.HighQuality: centro de píxel, igual que Pillow
    return common.resize(region, out_size, out_size, gdi_offset=False)


def main(argv: list[str] | None = None) -> int:
    args = parse_args(argv)
    root = common.resolve_root(args.root)
    source = Path(args.source) if args.source else root / "assets/reference/charagraph/mash_base_final.png"
    out_dir = Path(args.out_dir) if args.out_dir else root / "MashShielder/MashShielder/images/charui"

    out = crop_face(common.open_rgba(source), args.face_x, args.face_y, args.side, args.out_size)
    for name in OUTPUT_NAMES:
        common.save_png(out, out_dir / name)
        log(f"OK {name}")
    log("LISTO")
    return 0
