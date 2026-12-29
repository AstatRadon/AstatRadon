"""Validate the shipped per-service journal retention configuration."""
import configparser
from pathlib import Path
import unittest

ROOT = Path(__file__).resolve().parents[1]


def read_unit(path):
    parser = configparser.ConfigParser(interpolation=None)
    with path.open(encoding="utf-8-sig") as stream:
        parser.read_file(stream)
    return parser


class JournalRetentionTests(unittest.TestCase):
    def test_api_uses_dedicated_journal_namespace(self):
        unit = read_unit(ROOT / "docs/systemd/astatradon-api.service.d/log-namespace.conf")
        self.assertEqual(unit["Service"]["LogNamespace"], "astatradon")

    def test_namespace_has_thirty_day_retention_and_daily_rotation(self):
        journal = read_unit(ROOT / "docs/systemd/journald@astatradon.conf.d/retention.conf")["Journal"]
        self.assertEqual(journal["Storage"], "persistent")
        self.assertEqual(journal["MaxRetentionSec"], "30day")
        self.assertEqual(journal["MaxFileSec"], "1day")


if __name__ == "__main__":
    unittest.main()
