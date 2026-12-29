"""Check that the Nginx retention template matches the site's log paths."""
from pathlib import Path
import unittest

ROOT = Path(__file__).resolve().parents[1]


class NginxRetentionTests(unittest.TestCase):
    def test_only_site_logs_are_rotated(self):
        site = (ROOT / "docs/nginx/astatradon.online.conf").read_text(encoding="utf-8-sig")
        rotation = (ROOT / "docs/nginx/astatradon-logrotate.conf").read_text(encoding="utf-8-sig")
        paths = {"/var/log/nginx/astatradon.access.log", "/var/log/nginx/astatradon.error.log"}
        for path in paths:
            self.assertIn(path, site)
        self.assertEqual(set(rotation.split("{", 1)[0].split()), paths)
        self.assertEqual(rotation.count("{"), 1)

    def test_daily_rotation_and_reopen(self):
        rotation = (ROOT / "docs/nginx/astatradon-logrotate.conf").read_text(encoding="utf-8-sig")
        directives = {line.strip() for line in rotation.splitlines()}
        for directive in ("daily", "rotate 30", "maxage 30", "compress",
                          "missingok", "notifempty", "sharedscripts",
                          "/usr/sbin/nginx -s reopen", "endscript"):
            self.assertIn(directive, directives)


if __name__ == "__main__":
    unittest.main()
