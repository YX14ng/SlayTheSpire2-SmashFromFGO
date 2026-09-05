"""Helpers compartidos por los ports de tools/*.ps1 (descarga, recorte, resize, outline, PNG).

Decisiones de fidelidad (ver tools/py/README.md):

* ``ps_int``: PowerShell castea ``[int]`` sobre un double con redondeo bancario
  (``Math.Round`` a par), NO con truncamiento. Python ``round()`` hace exactamente lo mismo,
  así que todos los cálculos de tamaños/offsets de los .ps1 pasan por ``ps_int``.
* Resize: los .ps1 usan ``InterpolationMode.HighQualityBicubic``. Es un filtro bicúbico de
  convolución que ensancha el kernel al reducir (prefiltrado). Pillow ``BICUBIC`` es también
  una convolución bicúbica con soporte que escala al reducir; ``LANCZOS`` es más nítido y no
  es lo que hace GdiPlus. Por eso usamos ``BICUBIC``. No es bit a bit idéntico a GdiPlus.
* Corrimiento de medio píxel (``gdi_offset``): con ``PixelOffsetMode`` por defecto GdiPlus mapea
  el píxel destino ``i`` a la coordenada fuente ``i*escala`` (esquina), mientras que Pillow (y
  ``PixelOffsetMode.HighQuality``) usan ``(i+0.5)*escala-0.5`` (centro). La diferencia es un
  corrimiento de ``0.5*(1-escala)`` px fuente por eje: nulo al reducir 512→500, +0.244 al ampliar
  512→1000 y ≈0.4 por capa en las command cards (cada una se amplía ×5). Se compensa pasando a
  ``Image.resize`` un ``box`` corrido sobre un lienzo con margen, porque el kernel de GdiPlus
  además lee los píxeles vecinos del bitmap fuera del ``srcRect`` (y transparente fuera del
  bitmap). Los scripts que fijan ``PixelOffsetMode.HighQuality`` (make_face_icons) NO llevan el
  corrimiento.
* Outline: silueta blanca del alpha, pixel a pixel: ``A > 16`` → ``(255,255,255,A)``, si no
  queda transparente ``(0,0,0,0)`` (igual que el Bitmap vacío de GdiPlus).
* Descargas: rate-limit global de 800 ms entre pedidos y caché en disco (no se vuelve a
  bajar lo que ya existe), igual que el ``Test-Path`` + ``Invoke-WebRequest`` de los .ps1.
"""

from __future__ import annotations

import hashlib
import math
import os
import sys
import time
import urllib.error
import urllib.request
from pathlib import Path

from PIL import Image

# tools/py/fgoart/common.py → parents[3] es la raíz del repo.
REPO_ROOT = Path(__file__).resolve().parents[3]

ATLAS = "https://static.atlasacademy.io/JP"
RATE_LIMIT_SECONDS = 0.8
USER_AGENT = "SlayTheSpire2-SmashFromFGO/fgoart (+tools/py)"

# Filtro de resize equivalente a HighQualityBicubic (ver docstring del módulo).
RESAMPLE = Image.Resampling.BICUBIC

_last_download = 0.0


def ps_int(value: float) -> int:
    """Equivalente a ``[int]$double`` de PowerShell: redondeo a par (bancario)."""
    return int(round(value))


def log(message: str) -> None:
    print(message, flush=True)


def warn(message: str) -> None:
    print(message, file=sys.stderr, flush=True)


# --------------------------------------------------------------------------- descarga / caché

def download(url: str, dest: Path) -> Path:
    """Descarga ``url`` a ``dest`` respetando el rate-limit global. Devuelve ``dest``."""
    global _last_download
    dest.parent.mkdir(parents=True, exist_ok=True)
    wait = RATE_LIMIT_SECONDS - (time.monotonic() - _last_download)
    if wait > 0:
        time.sleep(wait)
    request = urllib.request.Request(url, headers={"User-Agent": USER_AGENT})
    tmp = dest.with_name(dest.name + ".part")
    try:
        with urllib.request.urlopen(request, timeout=60) as response, open(tmp, "wb") as fh:
            fh.write(response.read())
    except urllib.error.HTTPError as exc:
        tmp.unlink(missing_ok=True)
        raise RuntimeError(f"HTTP {exc.code} al bajar {url}") from exc
    except (urllib.error.URLError, OSError) as exc:
        tmp.unlink(missing_ok=True)
        raise RuntimeError(f"no se pudo bajar {url}: {exc}") from exc
    finally:
        _last_download = time.monotonic()
    os.replace(tmp, dest)
    return dest


def cached_download(url: str, dest: Path) -> Path:
    """``if (-not (Test-Path $cached)) { Invoke-WebRequest $url -OutFile $cached }``."""
    if not dest.exists():
        download(url, dest)
    return dest


def cached_by_name(url: str, cache_dir: Path) -> Path:
    """Get-Cached de make_icons.ps1: el nombre del archivo es el último segmento de la URL."""
    return cached_download(url, cache_dir / url.rsplit("/", 1)[-1])


# --------------------------------------------------------------------------- imágenes

def open_rgba(path: Path | str) -> Image.Image:
    """Abre como RGBA (equivale al Bitmap 32bppArgb que GdiPlus usa al dibujar)."""
    with Image.open(path) as im:
        return im.convert("RGBA")


def image_size(path: Path | str) -> tuple[int, int]:
    with Image.open(path) as im:
        return im.size


def save_png(image: Image.Image, path: Path | str) -> Path:
    path = Path(path)
    path.parent.mkdir(parents=True, exist_ok=True)
    image.save(path, "PNG")
    return path


def resize(image: Image.Image, width: int, height: int, gdi_offset: bool = False) -> Image.Image:
    """Escala la imagen entera. ``gdi_offset=True`` reproduce ``PixelOffsetMode`` por defecto de
    GdiPlus (ver docstring del módulo); ``False`` equivale a ``PixelOffsetMode.HighQuality``."""
    if image.size == (width, height) and not gdi_offset:
        return image.copy()
    return resample_region(image, (0, 0, image.width, image.height), width, height, gdi_offset)


def resample_region(
    src: Image.Image,
    region: tuple[int, int, int, int],
    out_w: int,
    out_h: int,
    gdi_offset: bool,
) -> Image.Image:
    """``Graphics.DrawImage(src, dstRect, srcRect)``: escala ``region`` = (x, y, w, h) de ``src``
    a ``out_w``×``out_h``.

    Con ``gdi_offset`` se arma un lienzo con margen alrededor del recorte (los vecinos reales del
    bitmap donde los hay, transparente fuera de él, como muestrea GdiPlus) y se pasa a
    ``Image.resize`` el ``box`` corrido ``0.5*(1-escala)`` px por eje. Sin ``gdi_offset`` es un
    crop + resize común (convención de centro de píxel, igual que ``PixelOffsetMode.HighQuality``).
    """
    x, y, w, h = region
    if not gdi_offset:
        return src.crop((x, y, x + w, y + h)).resize((out_w, out_h), RESAMPLE)
    scale_x, scale_y = w / out_w, h / out_h
    shift_x, shift_y = 0.5 * (1.0 - scale_x), 0.5 * (1.0 - scale_y)
    # margen ≥ soporte del kernel bicúbico (2·max(1, escala)) y ≥ |corrimiento|
    pad = int(math.ceil(2.0 * max(1.0, scale_x, scale_y))) + 1
    canvas = Image.new("RGBA", (w + 2 * pad, h + 2 * pad), (0, 0, 0, 0))
    ctx_left, ctx_top = max(0, x - pad), max(0, y - pad)
    ctx_right, ctx_bottom = min(src.width, x + w + pad), min(src.height, y + h + pad)
    if ctx_right > ctx_left and ctx_bottom > ctx_top:
        canvas.paste(src.crop((ctx_left, ctx_top, ctx_right, ctx_bottom)), (pad - (x - ctx_left), pad - (y - ctx_top)))
    box = (pad + shift_x, pad + shift_y, pad + w + shift_x, pad + h + shift_y)
    return canvas.resize((out_w, out_h), RESAMPLE, box=box)


def crop_card(
    src: Image.Image,
    out_w: int,
    out_h: int,
    focus_x: float = 0.5,
    focus_y: float = 0.28,
    gdi_offset: bool = True,
) -> Image.Image:
    """Crop-Card de make_card_art.ps1: franja con ratio out_w:out_h, centrada según el foco.

    Reproduce la aritmética del .ps1 paso a paso (incluido el redondeo bancario de ``[int]``).
    El .ps1 no toca ``PixelOffsetMode``, de ahí ``gdi_offset=True`` por defecto.
    """
    src_w, src_h = src.size
    crop_w = src_w
    crop_h = ps_int(float(src_w) * out_h / out_w)
    if crop_h > src_h:
        crop_h = src_h
        crop_w = ps_int(float(src_h) * out_w / out_h)
    focus_x = max(0.0, min(1.0, focus_x))
    focus_y = max(0.0, min(1.0, focus_y))
    crop_x = ps_int((src_w - crop_w) * focus_x)
    crop_y = ps_int((src_h - crop_h) * focus_y)
    return resample_region(src, (crop_x, crop_y, crop_w, crop_h), out_w, out_h, gdi_offset)


def make_outline(src: Image.Image) -> Image.Image:
    """Make-Outline de make_icons.ps1: silueta blanca donde el alpha supera 16."""
    src = src.convert("RGBA")
    alpha = src.getchannel("A")
    kept = alpha.point(lambda a: a if a > 16 else 0)
    white = alpha.point(lambda a: 255 if a > 16 else 0)
    return Image.merge("RGBA", (white, white, white, kept))


def grayscale_601(src: Image.Image) -> Image.Image:
    """ColorMatrix de make_astolfo_charui.ps1: R=G=B = 0.299R + 0.587G + 0.114B, alpha intacto.

    Pillow ``convert("L")`` usa exactamente ITU-R 601-2 (299/587/114), los mismos pesos.
    """
    src = src.convert("RGBA")
    luma = src.convert("L")
    return Image.merge("RGBA", (luma, luma, luma, src.getchannel("A")))


def draw_image(
    canvas: Image.Image,
    image: Image.Image,
    x: int,
    y: int,
    width: int | None = None,
    height: int | None = None,
    gdi_offset: bool = True,
) -> None:
    """``Graphics.DrawImage(img, x, y, w, h)`` con SourceOver: escala y compone recortando
    lo que quede fuera del lienzo (GdiPlus acepta offsets negativos; Pillow no, así que
    recortamos a mano). ``gdi_offset`` aplica el corrimiento de GdiPlus por capa (cada
    DrawImage escala por separado, así que se compone capa a capa)."""
    layer = image.convert("RGBA")
    if width is not None and height is not None:
        layer = resize(layer, width, height, gdi_offset)
    src_left = max(0, -x)
    src_top = max(0, -y)
    dst_left = max(0, x)
    dst_top = max(0, y)
    src_right = min(layer.width, canvas.width - x)
    src_bottom = min(layer.height, canvas.height - y)
    if src_right <= src_left or src_bottom <= src_top:
        return
    canvas.alpha_composite(layer, (dst_left, dst_top), (src_left, src_top, src_right, src_bottom))


def fill_rect(canvas: Image.Image, rgba: tuple[int, int, int, int]) -> None:
    """``Graphics.FillRectangle(brush, 0, 0, W, H)`` con un pincel sólido semitransparente."""
    canvas.alpha_composite(Image.new("RGBA", canvas.size, rgba))


def new_canvas(width: int, height: int) -> Image.Image:
    """``New-Object System.Drawing.Bitmap($w, $h)``: 32bppArgb, todo transparente."""
    return Image.new("RGBA", (width, height), (0, 0, 0, 0))


# --------------------------------------------------------------------------- varios

def sha256(path: Path | str) -> str:
    digest = hashlib.sha256()
    with open(path, "rb") as fh:
        for chunk in iter(lambda: fh.read(1 << 20), b""):
            digest.update(chunk)
    return digest.hexdigest().upper()


def relative(path: Path, root: Path) -> str:
    """Relative de audit_asset_coverage.ps1: quita el prefijo del root si lo tiene."""
    try:
        return str(path.relative_to(root))
    except ValueError:
        return str(path)


def resolve_root(root: str | None) -> Path:
    return Path(root).resolve() if root else REPO_ROOT


def from_windows_path(value: str) -> Path:
    """Los CSV/manifests del repo guardan rutas con ``\\``; las normalizamos al SO actual."""
    return Path(value.replace("\\", "/"))
