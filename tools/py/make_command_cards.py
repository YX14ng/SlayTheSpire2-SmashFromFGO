#!/usr/bin/env python3
"""Wrapper fino: python3 tools/py/make_command_cards.py --help"""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent))

from fgoart.make_command_cards import main  # noqa: E402

if __name__ == "__main__":
    sys.exit(main())
