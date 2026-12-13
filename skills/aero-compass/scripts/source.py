"""Read a short passage from the user's local copy of the indexed edition."""

import argparse
import hashlib
import re
import sys
from pathlib import Path

SHA256 = "4615a2f61d5e00459f824b85a037cfd16208ca838a7260b0717ff39d9017b41c"


def page_range(value: str) -> range:
    if not re.fullmatch(r"[0-9]{1,3}([-–][0-9]{1,3})?", value):
        raise argparse.ArgumentTypeError("Use a page or range, e.g. 569-570.")
    numbers = [int(s) for s in re.split("[-–]", value)]
    start, end = numbers[0], numbers[-1]
    if not (1 <= start <= end <= 882 and end - start < 8):
        raise argparse.ArgumentTypeError("Select 1 to 8 consecutive pages within 1–882.")
    return range(start, end + 1)


def verify(stream):
    digest = hashlib.sha256()
    for block in iter(lambda: stream.read(1024 * 1024), b""):
        digest.update(block)
    if digest.hexdigest() != SHA256:
        raise ValueError("File differs from the indexed edition. Verify pagination manually.")
    stream.seek(0)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("pdf", type=Path)
    parser.add_argument("pages", type=page_range)
    args = parser.parse_args()
    try:
        with args.pdf.open("rb") as stream:
            verify(stream)
            from pypdf import PdfReader

            reader = PdfReader(stream)
            sys.stdout.reconfigure(encoding="utf-8")
            for number in args.pages:
                print(f"\n--- Source page {number} · text only · inspect figures in PDF ---")
                print(reader.pages[number - 1].extract_text().replace("\x00", " "))
    except ImportError:
        parser.error("Install the optional reader with python -m pip install pypdf")
    except (OSError, ValueError) as error:
        parser.error(str(error))


if __name__ == "__main__":
    main()
