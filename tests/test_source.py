import argparse
import io
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parents[1] / "skills/aero-compass/scripts"))
from source import page_range, verify


class SourceTests(unittest.TestCase):
    def test_inclusive_ranges(self):
        self.assertEqual(list(page_range("1")), [1])
        self.assertEqual(list(page_range("569–570")), [569, 570])
        self.assertEqual(list(page_range("875-882")), list(range(875, 883)))

    def test_reject_invalid_or_large_requests(self):
        for value in ("0", "883", "2-1", "1-9", "-1", "1,3", "all", ""):
            with self.subTest(value=value), self.assertRaises(argparse.ArgumentTypeError):
                page_range(value)

    def test_unknown_edition(self):
        with self.assertRaises(ValueError):
            verify(io.BytesIO(b"unrecognized document"))
