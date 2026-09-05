"""Port de tools/make_command_cards.ps1.

Compone las command cards oficiales de FGO (capas del visor de Atlas Academy: ``card_bg`` +
retrato ``card_servant`` + ``card_icon`` + ``card_txt``) y las recorta a los formatos de carta
de StS2 (carta completa centrada con relleno difuminado).

Las capas ``card_bg_<tipo>.png``, ``card_icon_<tipo>.png`` y ``card_txt_<tipo>.png`` viven en
``<cache-dir>/cmdcard/``; si faltan se bajan (con el mismo rate-limit) del repo público del visor
de Atlas Academy (``LAYERS_BASE``: no están en static.atlasacademy.io, el .ps1 exigía tenerlas a
mano). El retrato se baja de ``Servants/Commands/<svt-id>/card_servant_1.png`` si falta.
"""

from __future__ import annotations

import argparse
import tempfile
from pathlib import Path

from PIL import Image

from . import common
from .common import ATLAS, log, ps_int

TYPES = ("buster", "arts", "quick")
LAYERS = ("bg", "icon", "txt")
# packages/db/src/Component/CommandCard.tsx importa ../Assets/card_{bg,icon,txt}_<tipo>.png
LAYERS_BASE = "https://raw.githubusercontent.com/atlasacademy/apps/master/packages/db/src/Assets"
CARD = (500, 380)
CARD_BIG = (1000, 760)


def parse_args(argv: list[str] | None = None) -> argparse.Namespace:
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("--svt-id", required=True)
    parser.add_argument("--out-dir", required=True, help="carpeta card_portraits destino")
    parser.add_argument("--suffix", required=True, help="sufijo del archivo: <tipo>_<suffix>.png")
    parser.add_argument("--icon-scale", type=float, default=1.1)
    parser.add_argument("--txt-scale", type=float, default=0.78)
    parser.add_argument("--root", help="raíz del repo (default: la del script)")
    parser.add_argument("--cache-dir", help="caché (default: <root>/assets/reference/ce/art)")
    parser.add_argument("--temp-dir", help="dónde dejar la carta completa compuesta (default: temp del sistema)")
    return parser.parse_args(argv)


def fetch_layers(cmd: Path) -> list[str]:
    """Asegura ``<cmd>/card_{bg,icon,txt}_{tipo}.png``; devuelve los que no se pudieron bajar."""
    failed: list[str] = []
    for t in TYPES:
        for layer in LAYERS:
            name = f"card_{layer}_{t}.png"
            try:
                common.cached_download(f"{LAYERS_BASE}/{name}", cmd / name)
            except RuntimeError as exc:
                failed.append(f"{cmd / name}: {exc}")
    return failed


def compose_card(
    card_type: str,
    cmd: Path,
    portrait: Path,
    icon_scale: float,
    txt_scale: float,
) -> Image.Image:
    bg = common.open_rgba(cmd / f"card_bg_{card_type}.png")
    por = common.open_rgba(portrait)
    icon = common.open_rgba(cmd / f"card_icon_{card_type}.png")
    txt = common.open_rgba(cmd / f"card_txt_{card_type}.png")
    # ningún DrawImage del .ps1 fija PixelOffsetMode: corrimiento de GdiPlus capa por capa
    h = 875
    w = ps_int(133 / 170 * h)
    canvas = common.new_canvas(w, h)
    common.draw_image(canvas, bg, 0, 0, w, h, gdi_offset=True)
    pw = ps_int(512 / 875 * h * 0.96)
    ph = ps_int(h * 0.96)
    common.draw_image(canvas, por, ps_int((w - pw) / 2), ps_int((h - ph) / 2), pw, ph, gdi_offset=True)
    iw = ps_int(w * icon_scale)
    ih = ps_int(133 / 185 * iw)
    common.draw_image(canvas, icon, ps_int((w - iw) / 2), h - ih, iw, ih, gdi_offset=True)
    tw = ps_int(w * txt_scale)
    th = ps_int(73 / 150 * tw)
    common.draw_image(canvas, txt, ps_int((w - tw) / 2), ps_int(h - th * 1.15), tw, th, gdi_offset=True)
    return canvas


def letter_box(src: Image.Image, out_w: int, out_h: int) -> Image.Image:
    """Carta completa centrada; los lados se rellenan con la misma carta ampliada y oscurecida."""
    canvas = common.new_canvas(out_w, out_h)
    # fondo: zoom central oscurecido
    zw = out_w
    zh = ps_int(src.height * (out_w / src.width))
    common.draw_image(canvas, src, 0, ps_int((out_h - zh) / 2), zw, zh, gdi_offset=True)
    common.fill_rect(canvas, (0, 0, 0, 150))
    # carta completa al frente
    ch = out_h
    cw = ps_int(src.width * (out_h / src.height))
    common.draw_image(canvas, src, ps_int((out_w - cw) / 2), 0, cw, ch, gdi_offset=True)
    return canvas


def main(argv: list[str] | None = None) -> int:
    args = parse_args(argv)
    root = common.resolve_root(args.root)
    cache = Path(args.cache_dir) if args.cache_dir else root / "assets/reference/ce/art"
    cmd = cache / "cmdcard"
    out_dir = Path(args.out_dir)
    temp_dir = Path(args.temp_dir) if args.temp_dir else Path(tempfile.gettempdir())

    if (failed := fetch_layers(cmd)):
        common.warn("no se pudieron obtener las capas de command card:")
        for line in failed:
            common.warn(f"  {line}")
        return 2

    portrait = common.cached_download(
        f"{ATLAS}/Servants/Commands/{args.svt_id}/card_servant_1.png",
        cache / f"command_{args.svt_id}.png",
    )
    (out_dir / "big").mkdir(parents=True, exist_ok=True)
    for t in TYPES:
        full = compose_card(t, cmd, portrait, args.icon_scale, args.txt_scale)
        common.save_png(full, temp_dir / f"cmdcard_full_{t}_{args.svt_id}.png")
        common.save_png(letter_box(full, *CARD), out_dir / f"{t}_{args.suffix}.png")
        common.save_png(letter_box(full, *CARD_BIG), out_dir / "big" / f"{t}_{args.suffix}.png")
        log(f"{t}_{args.suffix} ok")
    return 0
