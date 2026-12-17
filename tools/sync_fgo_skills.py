"""Check or copy the repository's FGO skills to local agent installations.

By default this only checks ~/.codex/skills and ~/.claude/skills. Use --apply to
copy changed source files. Extra destination files are preserved. --target-root
can be repeated to check a different installation or an isolated test directory.
"""

from __future__ import annotations

import argparse
import sys
from pathlib import Path


SKILLS = ("sts2-fgo-mod-development", "sts2-deckbuilder-design")


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--apply", action="store_true", help="copy changed files")
    parser.add_argument("--target-root", type=Path, action="append")
    args = parser.parse_args()
    source_root = Path(__file__).resolve().parent.parent / "skills"
    targets = args.target_root or [Path.home() / ".codex/skills", Path.home() / ".claude/skills"]

    # Load all sources before writing: a missing skill must not leave one installed
    # skill updated and the other silently skipped.
    sources: dict[Path, bytes] = {}
    try:
        for name in SKILLS:
            skill = source_root / name
            if not (skill / "SKILL.md").is_file():
                raise FileNotFoundError(f"Missing source skill: {skill}")
            for source in sorted(skill.rglob("*")):
                if source.is_file():
                    sources[source.relative_to(source_root)] = source.read_bytes()

        changed = 0
        for target in targets:
            target = target.expanduser()
            for relative, content in sources.items():
                destination = target / relative
                if destination.is_file() and destination.read_bytes() == content:
                    continue
                changed += 1
                if args.apply:
                    destination.parent.mkdir(parents=True, exist_ok=True)
                    destination.write_bytes(content)
                print(f"{'COPIED' if args.apply else 'DIFF'} {destination}")
    except OSError as error:
        print(f"Skill sync failed: {error}", file=sys.stderr)
        return 2

    print(f"{len(sources)} source files, {len(targets)} target(s), {changed} difference(s)")
    return 0 if args.apply or changed == 0 else 1


if __name__ == "__main__":
    raise SystemExit(main())
