"""Port de tools/make_icons.ps1.

Descarga iconos oficiales de FGO (skills para powers, items para reliquias) y los instala en
``<images-dir>/powers`` y ``<images-dir>/relics`` (más ``big/``). Genera los ``_outline`` de
reliquias (silueta blanca del alpha). Sin ``--mapping-csv`` usa las tablas de Mash del .ps1.

El CSV opcional tiene columnas ``kind,name,url`` con ``kind`` = ``power`` o ``relic``.
"""

from __future__ import annotations

import argparse
import csv
import shutil
from pathlib import Path

from PIL import Image

from . import common
from .common import ATLAS, log

SKILL = f"{ATLAS}/SkillIcons"
ITEMS = f"{ATLAS}/Items"

# Tablas originales de make_icons.ps1 (Mash Shielder).
POWERS: dict[str, str] = {
    "np_charge_power": f"{SKILL}/skill_00601.png",
    "bulwark_power": f"{SKILL}/skill_00419.png",
    "shielder_form_power": f"{SKILL}/skill_00400.png",
    "ortinax_form_power": f"{SKILL}/skill_00306.png",
    "paladin_form_power": f"{SKILL}/skill_00300.png",
    "form_shifted_power": f"{SKILL}/skill_00303.png",
    "intercept_power": f"{SKILL}/skill_00700.png",
    "provoke_power": f"{SKILL}/skill_00700.png",
    "mobile_wall_power": f"{SKILL}/skill_00311.png",
    "defensive_formation_power": f"{SKILL}/skill_00604.png",
    "iron_will_power": f"{SKILL}/skill_00400.png",
    "wall_doctrine_power": f"{SKILL}/skill_00602.png",
    "conceptual_ammo_power": f"{SKILL}/skill_00506.png",
    "ortinax_servos_power": f"{SKILL}/skill_00306.png",
    "chaldea_library_power": f"{SKILL}/skill_00605.png",
    "demi_servant_power": f"{SKILL}/skill_00403.png",
    "distant_utopia_castle_power": f"{SKILL}/skill_00419.png",
    "homunculus_heart_power": f"{SKILL}/skill_00305.png",
    "senpai_promise_power": f"{SKILL}/skill_00601.png",
    "pioneer_of_the_stars_power": f"{SKILL}/skill_00603.png",
    "fou_miracle_power": f"{SKILL}/skill_00305.png",
    "absolute_wall_power": f"{SKILL}/skill_00403.png",
    "cover_power": f"{SKILL}/skill_00700.png",
    "camelot_manifested_power": f"{SKILL}/skill_00508.png",
}

RELICS: dict[str, str] = {
    # Icono de clase Shielder (wiki fandom; ya cacheado como Shieldergold.png)
    "round_table_fragment": "https://static.wikia.nocookie.net/fategrandorder/images/e/e3/Shieldergold.png",
    "lord_camelot_restored": f"{ITEMS}/7999.png",
    "fou_amulet": f"{ITEMS}/6501.png",
    "spare_glasses": f"{ITEMS}/6999.png",
    "ortinax_core": f"{ITEMS}/6510.png",
    "a_team_diary": f"{ITEMS}/6531.png",
    "mash_bond": f"{ITEMS}/94006404.png",
    "summon_ticket": f"{ITEMS}/4001.png",
    "holy_grail": f"{ITEMS}/7998.png",
}


def parse_args(argv: list[str] | None = None) -> argparse.Namespace:
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("--images-dir", help="carpeta images del mod (default: <root>/MashShielder/MashShielder/images)")
    parser.add_argument("--root", help="raíz del repo (default: la del script)")
    parser.add_argument("--cache-dir", help="caché de descargas (default: <root>/assets/reference/ce/icons)")
    parser.add_argument("--mapping-csv", help="CSV kind,name,url para reemplazar las tablas de Mash")
    return parser.parse_args(argv)


def read_mapping(path: Path) -> tuple[dict[str, str], dict[str, str]]:
    powers: dict[str, str] = {}
    relics: dict[str, str] = {}
    with open(path, encoding="utf-8-sig", newline="") as fh:
        for row in csv.DictReader(fh):
            kind = (row.get("kind") or "").strip().lower()
            name = (row.get("name") or "").strip()
            url = (row.get("url") or "").strip()
            if not name or not url:
                continue
            if kind == "power":
                powers[name] = url
            elif kind == "relic":
                relics[name] = url
            else:
                raise ValueError(f"kind desconocido en {path}: {kind!r} (esperado power|relic)")
    return powers, relics


def install_icon(cached: Path, folder: Path, name: str) -> None:
    (folder / "big").mkdir(parents=True, exist_ok=True)
    target = folder / f"{name}.png"
    # Some CDNs serve WebP bytes even at a .png URL. Godot selects its decoder
    # by extension, so preserve genuine PNGs and encode other formats as PNG.
    with Image.open(cached) as image:
        if image.format == "PNG":
            shutil.copyfile(cached, target)
        else:
            common.save_png(image.convert("RGBA"), target)
    shutil.copyfile(target, folder / "big" / f"{name}.png")


def main(argv: list[str] | None = None) -> int:
    args = parse_args(argv)
    root = common.resolve_root(args.root)
    images = Path(args.images_dir) if args.images_dir else root / "MashShielder/MashShielder/images"
    cache = Path(args.cache_dir) if args.cache_dir else root / "assets/reference/ce/icons"
    cache.mkdir(parents=True, exist_ok=True)
    powers, relics = read_mapping(Path(args.mapping_csv)) if args.mapping_csv else (POWERS, RELICS)

    n = 0
    for name, url in powers.items():
        install_icon(common.cached_by_name(url, cache), images / "powers", name)
        n += 1
    log(f"powers: {n}")

    n = 0
    for name, url in relics.items():
        cached = common.cached_by_name(url, cache)
        install_icon(cached, images / "relics", name)
        common.save_png(common.make_outline(common.open_rgba(cached)), images / "relics" / f"{name}_outline.png")
        n += 1
    log(f"relics: {n}")
    log("LISTO")
    return 0
