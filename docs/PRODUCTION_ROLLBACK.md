# Production rollback reference · 2026-11-29

Current Community release:

- Site: `/srv/astatradon/releases/site-20261129-community`
- API: `/opt/astatradon/releases/api-20261129-community`
- Database and configuration backup: `/srv/astatradon/backups/community-before-20261129/`

To roll the site and API back together, reconnect as root and run:

```sh
ln -sfn /srv/astatradon/releases/site-20261129-control /srv/astatradon/current.rollback
mv -Tf /srv/astatradon/current.rollback /srv/astatradon/current
ln -sfn /opt/astatradon/releases/api-20261129-control /opt/astatradon/current.rollback
mv -Tf /opt/astatradon/current.rollback /opt/astatradon/current
cp -a /srv/astatradon/backups/community-before-20261129/nginx/sites-available/astatradon.online /etc/nginx/sites-available/astatradon.online
systemctl restart astatradon-api.service
systemctl reload nginx
```

Community tables are additive and remain in PostgreSQL if the code is rolled back. The backup dump is available for a database restore if explicitly needed; the application rollback does not drop user data.
