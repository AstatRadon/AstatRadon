# Маршруты аккаунта в Desktop 0.1.5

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

Административные API повторно проверяют сессию и роль в PostgreSQL. Ролевые действия доступны только Admin и серверно настроенному Owner; роль Owner без совпадения с подтверждённой `OwnerBootstrap__AccountId` не даёт доступ. Moderator ограничен модерацией обычных пользователей. `POST /account/admin/reset` и `/account/admin/delete` требуют свежий пароль вошедшего администратора в поле `password`, помимо действующей сессии, разрешённой роли и причины для аудита. Неверный пароль возвращает 401 до поиска цели или изменения данных. Control Center запрашивает пароль при выполнении действия и не сохраняет его. Удаление аккаунта дополнительно требует точный username; данные анонимизируются с сохранением постоянного ASTAT ID и истории аудита. Секреты и сбросные коды не возвращаются в административный API.

Публичные контакты хранятся в singleton-строке `astatradon.platform_settings`. Пустые поля означают «Не указано». GitHub URL допускает только HTTPS `github.com/{owner}/{repo}`, веб-сайт — HTTPS без userinfo, email проверяется через общую валидацию аккаунтов. Изменение пишет в аудит имена полей, не сохраняя старые/новые значения в причине.

Подтверждение email и сброс пароля по данным оригинального README выполняются на HTTPS-страницах сервера. Реальное поведение прежнего сервера не проверено.
