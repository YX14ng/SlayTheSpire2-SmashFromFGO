#!/usr/bin/env python3
"""Exporta Animator + AnimationClips en Linux x86_64 con AssetStudioMod 0.19.0.

Instalación y dependencias: docs/TOOLCHAIN-LINUX.md. No descarga herramientas.
El helper se compila fuera del repo; LD_LIBRARY_PATH sólo cambia para su proceso.
"""

from pathlib import Path
import argparse
import hashlib
import json
import os
import platform
import shutil
import subprocess
import sys


def main(argv: list[str] | None = None) -> int:
    data = Path(os.environ.get("XDG_DATA_HOME", Path.home() / ".local/share"))
    tool_root = data / "sts2-tools"
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("bundle", type=Path)
    parser.add_argument("output", type=Path, help="carpeta que recibirá Animator/<nombre>/")
    parser.add_argument("--animator", default="chr")
    parser.add_argument("--bake-streamed-curves", action="store_true",
                        help="muestrea las curvas originales antes de exportar (validado con U-Olga)")
    parser.add_argument("--assetstudio-dir", type=Path, default=tool_root /
                        "assetstudiomod-0.19.0/AssetStudioModCLI_net9_portable")
    parser.add_argument("--native-library-dir", type=Path,
                        help="carpeta con libxml2.so.2 si no está instalada en el sistema")
    parser.add_argument("--artifacts-dir", type=Path,
                        default=tool_root / "assetstudio-animator-build")
    args = parser.parse_args(argv)
    if platform.system() != "Linux" or platform.machine().lower() not in ("x86_64", "amd64"):
        parser.error("este comando está validado para Linux x86_64; ver el csproj para otros sistemas")
    if not args.bundle.is_file():
        parser.error(f"no existe el bundle: {args.bundle}")
    dotnet = shutil.which("dotnet")
    if dotnet is None:
        parser.error("falta dotnet en PATH (SDK y runtime .NET 9, o SDK compatible)")
    studio = args.assetstudio_dir.expanduser().resolve()
    required = ["AssetStudio.dll", "AssetStudioUtility.dll", "AssetStudioFBXWrapper.dll",
                "runtimes/linux-x64/native/libAssetStudioFBXNative.so"]
    missing = [name for name in required if not (studio / name).is_file()]
    if missing:
        parser.error(f"distribución portable incompleta en {studio}: {', '.join(missing)}; "
                     "ver docs/TOOLCHAIN-LINUX.md")
    native = args.native_library_dir
    local_xml = tool_root / "libxml2-2.9.14"
    if native is None and (local_xml / "libxml2.so.2").is_file():
        native = local_xml
    if native is not None and not (native.expanduser() / "libxml2.so.2").is_file():
        parser.error(f"falta libxml2.so.2 en {native}")

    project = Path(__file__).resolve().parent / "AssetStudioAnimatorExport/AssetStudioAnimatorExport.csproj"
    artifacts = args.artifacts_dir.expanduser().resolve()
    build = [dotnet, "build", str(project), "-c", "Release", "--artifacts-path", str(artifacts),
             "--ignore-failed-sources", "-p:NuGetAudit=false", f"-p:AssetStudioDir={studio}",
             "-p:AssetStudioRuntimeIdentifier=linux-x64"]
    result = subprocess.run(build)
    if result.returncode:
        return result.returncode
    helper = artifacts / "bin/AssetStudioAnimatorExport/release/AssetStudioAnimatorExport.dll"
    if not helper.is_file():
        print(f"no se generó el helper: {helper}", file=sys.stderr)
        return 1
    env = os.environ.copy()
    if native is not None:
        paths = [str(native.expanduser().resolve()), env.get("LD_LIBRARY_PATH", "")]
        env["LD_LIBRARY_PATH"] = os.pathsep.join(p for p in paths if p)
    command = [dotnet, str(helper), str(args.bundle.expanduser().resolve()),
               str(args.output.expanduser().resolve()), args.animator]
    if args.bake_streamed_curves:
        command.append("--bake-streamed-curves")
    result = subprocess.run(command, env=env)
    if result.returncode == 0:
        fbx = args.output.expanduser().resolve() / "Animator" / args.animator / f"{args.animator}.fbx"
        metadata = dict(
            schema=1,
            bundle_sha256=hashlib.sha256(args.bundle.read_bytes()).hexdigest(),
            fbx_sha256=hashlib.sha256(fbx.read_bytes()).hexdigest(),
            streamed_curves_baked=args.bake_streamed_curves,
        )
        fbx.with_suffix(".export.json").write_text(json.dumps(metadata, indent=2) + "\n")
    return result.returncode if result.returncode >= 0 else 128 - result.returncode


if __name__ == "__main__":
    raise SystemExit(main())
