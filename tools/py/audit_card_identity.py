#!/usr/bin/env python3
"""Wrapper fino: python3 tools/py/audit_card_identity.py --help"""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent))

from fgoart.audit_card_identity import main  # noqa: E402

if __name__ == "__main__":
    sys.exit(main())
