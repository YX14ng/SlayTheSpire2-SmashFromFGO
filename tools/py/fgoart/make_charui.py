"""Generalización de tools/make_astolfo_charui.ps1 para cualquier servant.

Genera la pantalla de selección y los iconos de cara de un mod a partir de un CharaGraph y
del retrato de command card de Atlas Academy:

* ``images/charui/char_select_char_name.png``          = copia del CharaGraph
* ``character/<select-bg-name>``                        = copia del CharaGraph
* ``images/charui/char_select_char_name_locked.png``   = CharaGraph en gris (luma 601)
* ``images/charui/character_icon_char_name.png`` (128) = retrato de command card estirado a cuadrado
* ``images/charui/map_marker_char_name.png`` (128)      = ídem
* ``mod_image.png`` (256)                                = ídem

Con los defaults reproduce make_astolfo_charui.ps1 (svt 400400, chara 400400b@2, AstolfoRider).
"""

from __future__ import annotations

import re

import argparse
import shutil
from pathlib import Path

from . import common
from .common import ATLAS, log

ICON_SPECS = (
    (128, "images/charui/character_icon_char_name.png"),
    (128, "images/charui/map_marker_char_name.png"),
    (256, "mod_image.png"),
)


def parse_args(argv: list[str] | None = None) -> argparse.Namespace:
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("--svt-id", default="400400", help="id de servant (retrato Servants/Commands/<id>/card_servant_1.png)")
    parser.add_argument("--chara", default="400400b@2", help="CharaGraph, ej. 400400b@2 → CharaGraph/400400/400400b@2.png")
    parser.add_argument(
        "--mod-dir",
        default="AstolfoRider/AstolfoRider",
        help="carpeta de recursos del mod, relativa a --root o absoluta (default: AstolfoRider/AstolfoRider)",
    )
    parser.add_argument(
        "--select-bg-name",
        help="nombre del PNG en character/ (default: select_bg_astolfo.png con los defaults; "
        "si no, select_bg_<mod en minúsculas>.png)",
    )
    parser.add_argument("--root", help="raíz del repo (default: la del script)")
    parser.add_argument("--cache-dir", help="caché de descargas (default: <root>/assets/reference/ce/art)")
    return parser.parse_args(argv)


def select_bg_name(args: argparse.Namespace, mod_dir: Path) -> str:
    if args.select_bg_name:
        return args.select_bg_name
    if mod_dir.name == "AstolfoRider":
        return "select_bg_astolfo.png"
    return f"select_bg_{mod_dir.name.lower()}.png"


def main(argv: list[str] | None = None) -> int:
    args = parse_args(argv)
    root = common.resolve_root(args.root)
    cache = Path(args.cache_dir) if args.cache_dir else root / "assets/reference/ce/art"
    mod_dir = Path(args.mod_dir)
    if not mod_dir.is_absolute():
        mod_dir = root / mod_dir
    charui = mod_dir / "images/charui"
    character = mod_dir / "character"
    for folder in (cache, charui, character):
        folder.mkdir(parents=True, exist_ok=True)

    svt = re.match(r"\d+", args.chara).group(0)  # prefijo numérico: 6 o 7 dígitos
    select_source = common.cached_download(
        f"{ATLAS}/CharaGraph/{svt}/{args.chara}.png",
        cache / f"chara_{args.chara.replace('@', '_')}.png",
    )
    face_source = common.cached_download(
        f"{ATLAS}/Servants/Commands/{args.svt_id}/card_servant_1.png",
        cache / f"command_{args.svt_id}.png",
    )

    shutil.copyfile(select_source, charui / "char_select_char_name.png")
    shutil.copyfile(select_source, character / select_bg_name(args, mod_dir))
    common.save_png(common.grayscale_601(common.open_rgba(select_source)), charui / "char_select_char_name_locked.png")

    face = common.open_rgba(face_source)
    for size, rel in ICON_SPECS:
        # DrawImage sin PixelOffsetMode en el .ps1 → corrimiento de GdiPlus
        common.save_png(common.resize(face, size, size, gdi_offset=True), mod_dir / rel)
    log(f"{mod_dir.name} charui: listo")
    return 0
