"""Check package metadata and source contract without pretending to launch Unity."""
import json
import re
import unittest
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]


class PackageContract(unittest.TestCase):
    def setUp(self):
        self.component = json.loads((ROOT / "config/component.json").read_text())
        self.package = ROOT / self.component["source_paths"][0]
        self.manifest = json.loads((self.package / "package.json").read_text())

    def test_identity_matches_contract(self):
        api = json.loads((ROOT / "config/api.json").read_text())
        self.assertEqual(self.component["version"], self.manifest["version"])
        self.assertEqual(api["name"], self.manifest["name"])
        self.assertEqual(api["api_version"], self.manifest["version"])
        self.assertEqual(self.component["package_identifier"], self.manifest["name"])
        self.assertEqual(self.manifest["dependencies"],
                         {d["name"]: d["version"] for d in self.component["dependencies"]})
        self.assertIn("Pomianek", self.manifest["author"]["name"])

    def test_assembly_boundaries_and_metas(self):
        guids = set()
        for meta in self.package.rglob("*.meta"):
            guid = re.search(r"^guid: ([a-f0-9]{32})$", meta.read_text(), re.M).group(1)
            self.assertNotIn(guid, guids)
            guids.add(guid)
        for file in self.package.rglob("*.cs"):
            self.assertTrue(file.with_name(file.name + ".meta").is_file())
            if "Runtime" in file.parts:
                self.assertNotIn("using UnityEditor", file.read_text())
        for file in self.package.rglob("*.asmdef"):
            definition = json.loads(file.read_text())
            if "Editor" in file.parts:
                self.assertEqual(["Editor"], definition["includePlatforms"])
        self.assertTrue((self.package / "LICENSE.md").is_file())

    def test_recorder_wildcard_is_not_a_filesystem_path_segment(self):
        source = (self.package / "Editor/QueueRunner.cs").read_text()
        self.assertIn('Path.Combine(attempt, "frame_")', source)
        self.assertIn('+ DefaultWildcard.Frame;', source)
        self.assertIn('imageSettings.OutputFile = FrameOutputTemplate(Get("attempt"));', source)
        self.assertNotIn('"frame_" + DefaultWildcard.Frame)', source)

    def test_documentation_is_bounded(self):
        self.assertLessEqual(len((self.package / "README.md").read_text()), 10000)
        self.assertTrue((self.package / "Tests/Editor/CinematicTests.cs").is_file())


if __name__ == "__main__":
    unittest.main()
