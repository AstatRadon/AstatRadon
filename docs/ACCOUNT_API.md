# API аккаунта AstatRadon

Клиент ожидает HTTPS. Закрытые маршруты получают access token через Authorization Bearer. Источником DTO служат модели Core, а источником вызовов — AccountClient в Infrastructure.

| Метод | Маршруты |
| --- | --- |
| POST | auth/register, auth/login, auth/refresh, auth/logout, auth/forgot, auth/resend |
| GET | account/profile, account/sessions, account/admin/users?query=… |
| POST | account/rename, account/change-password, account/change-email, account/delete |
| POST | account/revoke-session, account/revoke-all |
| POST | account/admin/roles, account/admin/profile/rename, account/admin/moderation |
| GET | account/admin/overview, account/admin/users?query=…, account/admin/audit, account/admin/history?userName=… |
| POST | account/admin/moderation, account/admin/reset, account/admin/delete |
| GET | platform/settings — безопасное чтение официальных контактов |
| PUT | account/admin/platform-settings — изменение только Owner |
| GET | /control/ — закрытая административная панель; /health — проверка API и PostgreSQL |
| POST | auth/reset — одноразовый сброс пароля по ссылке и коду из почты |

`GET /account/sessions` возвращает действующие refresh-сессии только текущего аккаунта: family ID, отметку текущей сессии, имя устройства, IP и даты создания/истечения. Удалённые или истёкшие записи не возвращаются. `POST /account/revoke-session` принимает `{ "family": "<uuid>" }` и отзывает только сессию этого же аккаунта; для уже отозванной/чужой family возвращается 401. `POST /account/revoke-all` отзывает все сессии аккаунта, включая текущую. После этого клиенту потребуется войти снова. Поле IP является сетевыми метаданными и доступно только самому авторизованному аккаунту через этот список.

Сессии хранят только дайджесты access/refresh токенов. Обновление refresh токена заменяет обе пары в одной операции; повторное использование старого токена не проходит. Добавленные поля `family`, `device_hash`, `device_name`, `last_ip`, `created_at`, `last_seen_at` и индексы применяются аддитивной серверной миграцией. `device_hash` сейчас содержит только хеш локального install ID и сам по себе не является проверенным доказательством доверенного устройства. TOTP и коды восстановления пока не реализованы, поэтому автоматический вход Desktop остаётся отключённым.

Административные API повторно проверяют сессию и роль в PostgreSQL. Ролевые действия доступны только Admin/Owner; Moderator ограничен модерацией обычных пользователей. Удаление аккаунта требует точного username и причины, а данные анонимизируются с сохранением постоянного ASTAT ID и истории аудита. Секреты и сбросные коды не возвращаются в административный API.

Публичные контакты хранятся в singleton-строке `astatradon.platform_settings`. Пустые поля означают «Не указано». GitHub URL допускает только HTTPS `github.com/{owner}/{repo}`, веб-сайт — HTTPS без userinfo, email проверяется через общую валидацию аккаунтов. Изменение пишет в аудит имена полей, не сохраняя старые/новые значения в причине.

Подтверждение email и сброс пароля по данным оригинального README выполняются на HTTPS-страницах сервера. Реальное поведение прежнего сервера не проверено.
