from pathlib import Path
import re
import unittest

from skills_ref import validate

ROOT = Path(__file__).resolve().parents[1]
SKILL = ROOT / "skills" / "aero-compass"
REFS = SKILL / "references"
ENTRY = SKILL / "SKILL.md"
SOURCE_PAGES = 882


class PackageTests(unittest.TestCase):
    def test_agent_skills(self):
        self.assertEqual(validate(SKILL), [])

    def test_portable(self):
        self.assertEqual((ROOT / "LICENSE").read_bytes(), (SKILL / "LICENSE").read_bytes())
        for path in SKILL.rglob("*"):
            if path.is_file() and "__pycache__" not in path.parts and path.name != "Converter.exe":
                text = path.read_text(encoding="utf-8")
                self.assertNotRegex(text, r"(?i)(?:[a-z]:[\\/]+users[\\/]|/home/|/Users/|\x00|\ufffd)")
                self.assertFalse(path.is_symlink())

    def test_direct_routes(self):
        entry = ENTRY.read_text(encoding="utf-8")
        self.assertLess(len(entry.splitlines()), 500)
        targets = set(re.findall(r"references/[a-z0-9-]+\.md", entry))
        actual = {p.relative_to(SKILL).as_posix() for p in REFS.glob("*.md")}
        self.assertTrue(actual)
        self.assertEqual(targets, actual)

    def test_local_links(self):
        for path in [ROOT / "README.md", *ROOT.glob("docs/*.md"), *SKILL.rglob("*.md")]:
            for link in re.findall(r"\]\(([^)# ]+)", path.read_text(encoding="utf-8")):
                if link.startswith(("https://", "http://")):
                    continue
                target = (path.parent / link).resolve()
                base = SKILL if path.is_relative_to(SKILL) else ROOT
                self.assertTrue(target.is_relative_to(base) and target.exists(), (path, link))

    def test_page_bounds(self):
        for path in REFS.glob("*.md"):
            pages = re.findall(r"\bpp?\.\s*(\d+)(?:\s*[-–]\s*(\d+))?", path.read_text(encoding="utf-8"))
            self.assertTrue(pages, path)
            for first, last in pages:
                self.assertTrue(1 <= int(first) <= int(last or first) <= SOURCE_PAGES, (path, first, last))

    def test_coverage_partition(self):
        index = (ROOT / "docs/coverage.md").read_text(encoding="utf-8")
        rows = re.findall(r"^\| (\d+)(?:[–-](\d+))? \|", index, re.MULTILINE)
        self.assertEqual(len(rows), 90)
        pages = [i for start, end in rows for i in range(int(start), int(end or start) + 1)]
        self.assertEqual(pages, list(range(1, SOURCE_PAGES + 1)))


if __name__ == "__main__":
    unittest.main()
