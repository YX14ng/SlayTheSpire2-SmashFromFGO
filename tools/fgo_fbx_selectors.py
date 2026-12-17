"""Preserve binary scale selectors when importing AssetStudio FBX 7300.

AssetStudio exports selector keys (0.001 = hidden, 1 = shown) with cubic-auto
flags. Godot bakes their overshoot into negative scales, producing inverted
body fragments. Change only verified XYZ binary scale curves to linear before
import. Call this on the temporary render project's COPY, never the source FBX.
"""

from dataclasses import dataclass
from pathlib import Path
import struct
import zlib


_MAGIC = b"Kaydara FBX Binary  \x00\x1a\x00"
_KEEP = {
    "Objects", "Connections", "C", "Model", "AnimationCurveNode",
    "AnimationCurve", "AnimationLayer", "AnimationStack", "KeyValueFloat",
    "KeyAttrFlags",
}


@dataclass
class _Node:
    name: str
    properties: list
    children: list
    property_offset: int


class _Reader:
    def __init__(self, data: bytes):
        self.data = data

    def _property(self, offset: int):
        kind = chr(self.data[offset])
        offset += 1
        scalar = {"Y": "h", "C": "b", "I": "i", "L": "q", "F": "f", "D": "d"}
        if kind in scalar:
            fmt = "<" + scalar[kind]
            return struct.unpack_from(fmt, self.data, offset)[0], offset + struct.calcsize(fmt)
        if kind in "SR":
            size = struct.unpack_from("<I", self.data, offset)[0]
            offset += 4
            end = offset + size
            if end > len(self.data):
                raise ValueError("Truncated FBX string or raw property")
            value = self.data[offset:end].decode("utf-8") if kind == "S" else None
            return value, end
        if kind in "fdlibc":
            count, encoding, size = struct.unpack_from("<III", self.data, offset)
            offset += 12
            end = offset + size
            if end > len(self.data) or encoding not in (0, 1):
                raise ValueError("Unsupported or truncated FBX array")
            raw = self.data[offset:end]
            if encoding == 1:
                raw = zlib.decompress(raw)
            fmt = "<" + {"f": "f", "d": "d", "l": "q", "i": "i", "b": "b", "c": "b"}[kind] * count
            return list(struct.unpack(fmt, raw)), end
        raise ValueError(f"Unsupported FBX property type: {kind!r}")

    def node(self, offset: int):
        start = offset
        end, count, properties_size, name_size = struct.unpack_from("<IIIB", self.data, offset)
        offset += 13
        if end == 0:
            return None, offset
        if end <= start or end > len(self.data):
            raise ValueError("Invalid FBX node end offset")
        name = self.data[offset:offset + name_size].decode("utf-8")
        offset += name_size
        if name not in _KEEP:
            return None, end
        property_offset = offset
        properties = []
        for _ in range(count):
            value, offset = self._property(offset)
            properties.append(value)
        if offset != property_offset + properties_size or offset > end:
            raise ValueError(f"Invalid property bounds in FBX {name}")
        children = []
        while offset < end:
            if self.data[offset:offset + 13] == bytes(13):
                offset += 13
                break
            child, offset = self.node(offset)
            if child is not None:
                children.append(child)
        if offset != end:
            raise ValueError(f"Invalid child bounds in FBX {name}")
        return _Node(name, properties, children, property_offset), end


def linearize_binary_scale_selectors(fbx_path: Path) -> dict:
    """Patch a staged FBX copy in place; unsupported input fails before writing.

    Supports the binary FBX 7300 layout observed in the official U-Olga exports.
    Only interpolation flags change; node offsets, file length, key times,
    values, animation connections, materials and geometry retain their bytes.
    """
    data = fbx_path.read_bytes()
    if not data.startswith(_MAGIC) or len(data) < 27 or struct.unpack_from("<I", data, 23)[0] != 7300:
        raise ValueError("Selector correction requires binary FBX version 7300")
    reader = _Reader(data)
    roots = {}
    offset = 27
    while offset + 13 <= len(data) and data[offset:offset + 13] != bytes(13):
        node, offset = reader.node(offset)
        if node is not None:
            roots[node.name] = node
    if "Objects" not in roots or "Connections" not in roots:
        raise ValueError("FBX is missing Objects or Connections")
    objects = {node.properties[0]: node for node in roots["Objects"].children if node.properties}
    connections = [node.properties for node in roots["Connections"].children if node.name == "C"]
    scaling_nodes = {}
    parents = {}
    for link in connections:
        if len(link) == 4 and link[0] == "OP" and link[3] == "Lcl Scaling":
            model = objects.get(link[2])
            if model is not None and model.name == "Model":
                scaling_nodes[link[1]] = model.properties[1].split("\x00")[0]
        if len(link) == 3 and link[0] == "OO" and link[1] in objects and link[2] in objects:
            if objects[link[1]].name in ("AnimationCurveNode", "AnimationLayer"):
                parents[link[1]] = link[2]

    groups = {}
    for link in connections:
        if len(link) != 4 or link[0] != "OP" or link[2] not in scaling_nodes:
            continue
        curve = objects.get(link[1])
        if curve is None or curve.name != "AnimationCurve":
            continue
        layer = parents.get(link[2])
        stack = objects.get(parents.get(layer))
        if stack is None or stack.name != "AnimationStack":
            raise ValueError("Binary scale curve has no animation stack")
        clip = stack.properties[1].split("\x00")[0]
        key = (clip, scaling_nodes[link[2]])
        groups.setdefault(key, []).append((link[3], curve))

    patched = bytearray(data)
    selectors = {}
    curve_count = flag_count = 0
    for (clip, bone), curves in groups.items():
        if len(curves) != 3 or {axis for axis, _ in curves} != {"d|X", "d|Y", "d|Z"}:
            continue
        values = [value for _, curve in curves for child in curve.children
                  if child.name == "KeyValueFloat" for value in child.properties[0]]
        if not values or not any(abs(value - 0.001) < 0.00001 for value in values):
            continue
        if not all(abs(value - 0.001) < 0.00001 or abs(value - 1.0) < 0.00001 for value in values):
            continue
        selectors.setdefault(clip, []).append(bone)
        for _, curve in curves:
            flags = next((child for child in curve.children if child.name == "KeyAttrFlags"), None)
            if flags is None or data[flags.property_offset] != ord("i"):
                raise ValueError("Selector curve is missing integer KeyAttrFlags")
            at = flags.property_offset
            count, encoding, size = struct.unpack_from("<III", data, at + 1)
            if encoding != 0 or size != count * 4:
                raise ValueError("Compressed selector flags require an FBX node rewriter")
            for index in range(count):
                location = at + 13 + index * 4
                current = struct.unpack_from("<i", data, location)[0]
                if current not in (8456, 4):
                    raise ValueError(f"Unsupported selector interpolation flag: {current}")
                if current != 4:
                    struct.pack_into("<i", patched, location, 4)
                    flag_count += 1
            curve_count += 1
    if not selectors:
        raise ValueError("FBX contains no verified binary XYZ scale selectors")
    if flag_count:
        fbx_path.write_bytes(patched)
    return {
        "fbx_version": 7300,
        "selector_curves": curve_count,
        "flags_changed": flag_count,
        "selectors": {clip: sorted(bones) for clip, bones in sorted(selectors.items())},
    }
