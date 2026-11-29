# Публикация основного сайта

Владелец разрешил выкладывать изменения главного сайта на VPS после проверки и создания точки отката. Секреты и PPK-файл не хранить в репозитории.

## Текущая схема

- Домен: `astatradon.online` и `www.astatradon.online`.
- Nginx serving root: `/srv/astatradon/current`.
- Каждый релиз хранится отдельно в `/srv/astatradon/releases/`.
- Текущий сайт: `/srv/astatradon/releases/site-20261129-control`.
- Предыдущий сайт: `/srv/astatradon/releases/site-20261128-231322`.
- Резервная копия конфигурации до переключения на стабильный root: `/srv/astatradon/backups/astatradon.online.nginx-before-download-update`.
- Backup перед Control Center: `/srv/astatradon/backups/control-before-20261129/` (старый Nginx config и target симлинка).
- Защищённый backup PostgreSQL: `/srv/astatradon/backups/control-before-20261129/astatradon_accounts.dump` (root-only).
- Текущий API: `/opt/astatradon/releases/api-20261129-control`, стабильная ссылка `/opt/astatradon/current`.
- PostgreSQL 18 работает локально на VPS; API запускается как `astatradon-api.service` на `127.0.0.1:7043`.
- Секреты хранятся только в `/etc/astatradon/api.env` с правами root-only.
- База `astatradon_accounts` содержит аккаунт `_RoMaNtIk_` с ролью Owner и ASTAT ID `1`; сессии с компьютера разработчика не переносились.

## Проверка сайта перед выкладкой

1. Собрать `sites/astatradon/src` в отдельный новый каталог `sites/astatradon/dist`.
2. Для ZIP-пакета пересчитать SHA-256 и размер, затем проверить последовательную сборку частей. Не подменять контрольную сумму ожидаемым значением без проверки.
3. Перед публикацией проверить главную, CSS, JavaScript, логотип, манифест и каждый chunk через HTTPS.
4. На VPS создать новый неизменяемый каталог релиза, загрузить его и проверить SHA-256 всех частей.
5. До переключения сохранить каталог текущего релиза и конфигурацию Nginx.
6. Переключать только символьную ссылку `/srv/astatradon/current` через `current.next` и атомарный `mv -T`.
7. Проверить внешние HTTPS URL и начать откат, если любая проверка не прошла.

## Откат сайта

```bash
ln -s /srv/astatradon/releases/site-20261128-231322 /srv/astatradon/current.rollback
mv -Tf /srv/astatradon/current.rollback /srv/astatradon/current
curl -fsS https://astatradon.online/ -o /dev/null
```

## Проверка опубликованной панели

- `https://astatradon.online/control/` отдаёт страницу панели.
- `/api/health` возвращает `status: ready` от API и PostgreSQL.
- `/account/admin/overview` без авторизации возвращает HTTP 401.
- Сервис и логи: `systemctl status astatradon-api`, `journalctl -u astatradon-api`.
- PostgreSQL слушает только локально; API не опубликован отдельным внешним портом.

Исходящий TCP-доступ с VPS к `smtp.gmail.com:587` и `:465` истекает по тайм-ауту; это повторно проверено после сообщения владельца о завершённом платеже. Проверены IPv4 и IPv6; UFW сервера разрешает исходящие соединения, HTTPS работает. PTR VPS указывает на `upcloud.host`. В [FAQ UpCloud](https://upcloud.com/docs/products/networking/faq/) сказано, что во время trial некоторые порты блокируются, а после первого платежа разблокируются все, кроме порта 25. Так как 465/587 остаются недоступны после платежа, нужно попросить UpCloud проверить статус account/network policy и снять ограничение для этих портов. Регистрация и отправка кодов по email пока не работают; SMTP-аутентификация не завершилась, письмо не отправлялось. После изменения сетевых правил проверить SMTP и регистрацию без вывода или фиксации секрета.

## Откат API и панели

Вернуть старый статический сайт, который не содержит Control Center:

```bash
cp -a /srv/astatradon/backups/control-before-20261129/nginx-site.conf /etc/nginx/sites-available/astatradon.online
nginx -t && systemctl reload nginx
ln -sfn /srv/astatradon/releases/site-20261129-download /srv/astatradon/current.rollback
mv -Tf /srv/astatradon/current.rollback /srv/astatradon/current
```

API можно остановить командой `systemctl disable --now astatradon-api`. Секретный env-файл и базу не удалять при откате сайта.
