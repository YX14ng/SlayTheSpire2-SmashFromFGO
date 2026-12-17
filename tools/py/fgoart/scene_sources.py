"""Explicit provenance for original FGO story assets and recorded game frames.

Frames remain distinguishable from assets downloaded from Atlas: a gameplay recording
does not become an official-channel upload just because its pixels come from FGO.
"""

from __future__ import annotations

import json
from pathlib import Path

from . import common

CATALOG = Path("assets/reference/card_scene_sources.json")
PREFIXES = ("SCENE:", "CAPTURE:")


def load_sources(root: Path) -> dict[str, dict]:
    path = root / CATALOG
    if not path.exists():
        return {}
    data = json.loads(path.read_text(encoding="utf-8"))
    if data.get("version") != 1:
        raise ValueError(f"Unsupported scene catalog version: {path}")
    return data["sources"]


def source_path(asset_id: str, root: Path, sources: dict[str, dict]) -> Path:
    source = sources.get(asset_id)
    if not source or not asset_id.startswith(PREFIXES):
        raise ValueError(f"Uncatalogued FGO scene/capture: {asset_id}")
    expected_kind = "story" if asset_id.startswith("SCENE:") else "capture"
    if source.get("kind") != expected_kind or not source.get("url", "").startswith("https://"):
        raise ValueError(f"Incomplete source provenance: {asset_id}")
    if expected_kind == "capture" and (
        not source.get("uploader") or not isinstance(source.get("timestamp_seconds"), (int, float))
        or source["timestamp_seconds"] < 0
    ):
        raise ValueError(f"Capture requires recording attribution and timestamp: {asset_id}")
    path = (root / source["file"]).resolve()
    if not path.is_relative_to(root.resolve()):
        raise ValueError(f"Source outside the repository: {asset_id}")
    if not path.is_file() or common.sha256(path).lower() != source.get("sha256", "").lower():
        raise ValueError(f"Missing or altered source: {asset_id}")
    return path


def crop_rect(value: str, source_size: tuple[int, int]) -> tuple[int, int, int, int]:
    """Pixel rectangle; reject padding or stretching instead of hiding a wrong crop."""
    try:
        x, y, width, height = map(int, value.split())
    except (ValueError, TypeError) as exc:
        raise ValueError("cropRect must be 'x y width height' in source pixels") from exc
    if min(x, y) < 0 or min(width, height) <= 0 or x + width > source_size[0] or y + height > source_size[1]:
        raise ValueError(f"cropRect outside {source_size}: {value}")
    if width * 380 != height * 500:
        raise ValueError(f"cropRect must have the card's 500:380 aspect ratio: {value}")
    return x, y, width, height
