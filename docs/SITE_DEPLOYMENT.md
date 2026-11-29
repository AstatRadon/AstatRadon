# Публикация основного сайта

Владелец разрешил выкладывать изменения главного сайта на VPS после проверки и создания точки отката. Секреты и PPK-файл не хранить в репозитории.

## Текущая схема

- Домен: `astatradon.online` и `www.astatradon.online`.
- Nginx serving root: `/srv/astatradon/current`.
- Каждый релиз хранится отдельно в `/srv/astatradon/releases/`.
- Текущий сайт: `/srv/astatradon/releases/site-20261129-download`.
- Предыдущий сайт: `/srv/astatradon/releases/site-20261128-231322`.
- Резервная копия конфигурации до переключения на стабильный root: `/srv/astatradon/backups/astatradon.online.nginx-before-download-update`.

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

Control Center API, PostgreSQL и миграции пока не развёрнуты на VPS. Наличие статических файлов панели не является работающим административным входом.
