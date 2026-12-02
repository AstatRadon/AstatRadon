# Маршруты аккаунта в Desktop 0.1.5

Клиент ожидает HTTPS. Закрытые маршруты получают access token через Authorization Bearer. Источником DTO служат модели Core, а источником вызовов — AccountClient в Infrastructure.

| Метод | Маршруты |
| --- | --- |
| POST | auth/register, auth/login, auth/refresh, auth/logout, auth/forgot, auth/resend |
| GET | account/profile, account/sessions, account/security/login-history, account/admin/users?query=… |
| POST | account/rename, account/change-password, account/change-email, account/delete |
| POST | account/revoke-session, account/revoke-all |
| PUT | account/security/login-history/{id}/read |
| POST | account/admin/roles, account/admin/profile/rename, account/admin/moderation |
| GET | account/admin/overview, account/admin/users?query=…, account/admin/audit, account/admin/history?userName=… |
| POST | account/admin/moderation, account/admin/reset, account/admin/delete |
| GET | platform/settings — безопасное чтение официальных контактов |
| PUT | account/admin/platform-settings — изменение только Owner |
| GET | /control/ — закрытая административная панель; /health — проверка API и PostgreSQL |
| POST | auth/reset — одноразовый сброс пароля по ссылке и коду из почты |

Административные API повторно проверяют сессию и роль в PostgreSQL. Ролевые действия доступны только Admin/Owner; Moderator ограничен модерацией обычных пользователей. Удаление аккаунта требует точного username и причины, а данные анонимизируются с сохранением постоянного ASTAT ID и истории аудита. Секреты и сбросные коды не возвращаются в административный API.

Сессии имеют отдельное семейство и ограниченный срок refresh (30 дней). `GET /account/sessions` показывает сессии текущего аккаунта; `POST /account/revoke-session` отзывает выбранное семейство, `POST /account/revoke-all` завершает все сессии. Refresh-токены хранятся в PostgreSQL только как SHA-256-хеши. При нормальной ротации старый токен помечается использованным; повтор его использования отзывает все сессии этого семейства. История хешей очищается сервером через 90 дней. `GET /account/security/login-history` показывает до 50 последних входов этого аккаунта, а `PUT .../{id}/read` меняет статус прочтения только принадлежащей аккаунту записи. Журнал автоматически очищается через 180 дней. Device Trust и автологин пока не реализованы в текущей ветке.

Публичные контакты хранятся в singleton-строке `astatradon.platform_settings`. Пустые поля означают «Не указано». GitHub URL допускает только HTTPS `github.com/{owner}/{repo}`, веб-сайт — HTTPS без userinfo, email проверяется через общую валидацию аккаунтов. Изменение пишет в аудит имена полей, не сохраняя старые/новые значения в причине.

Подтверждение email и сброс пароля по данным оригинального README выполняются на HTTPS-страницах сервера. Реальное поведение прежнего сервера не проверено.
