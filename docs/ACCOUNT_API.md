# API аккаунта AstatRadon

Клиент ожидает HTTPS. Закрытые маршруты получают access token через Authorization Bearer. Источником DTO служат модели Core, а источником вызовов — AccountClient в Infrastructure.

| Метод | Маршруты |
| --- | --- |
| POST | auth/register, auth/login, auth/refresh, auth/logout, auth/forgot, auth/resend |
| GET | account/profile, account/sessions, account/mfa/status, account/admin/users?query=…, account/admin/professional-statuses/users?query=… |
| POST | account/rename, account/change-password, account/change-email, account/delete |
| POST | account/revoke-session, account/revoke-all |
| POST | account/mfa/enroll, account/mfa/confirm, account/mfa/disable |
| POST | account/admin/roles, account/admin/profile/rename, account/admin/moderation |
| GET | account/admin/role-catalog, account/admin/role-definitions/{roleKey}/history, account/admin/professional-statuses, account/admin/professional-statuses/users?query=…, account/admin/users/{accountId}/professional-status-history |
| POST | account/admin/role-definitions |
| PUT, DELETE | account/admin/role-definitions/{roleKey} |
| PUT | account/admin/users/{accountId}/professional-status |
| GET | account/admin/overview, account/admin/users?query=…, account/admin/audit, account/admin/history?userName=… |
| POST | account/admin/moderation, account/admin/reset, account/admin/delete |
| GET | platform/settings — безопасное чтение официальных контактов |
| PUT | account/admin/platform-settings — изменение только Owner |
| GET | /control/ — закрытая административная панель; /health — проверка API и PostgreSQL |
| POST | auth/reset — одноразовый сброс пароля по ссылке и коду из почты |

`GET /account/sessions` возвращает действующие refresh-сессии только текущего аккаунта: family ID, отметку текущей сессии, имя устройства, IP и даты создания/истечения. Удалённые или истёкшие записи не возвращаются. `POST /account/revoke-session` принимает `{ "family": "<uuid>" }` и отзывает только сессию этого же аккаунта; для уже отозванной/чужой family возвращается 401. `POST /account/revoke-all` отзывает все сессии аккаунта, включая текущую. После этого клиенту потребуется войти снова. Поле IP является сетевыми метаданными и доступно только самому авторизованному аккаунту через этот список.

Сессии хранят только дайджесты access/refresh токенов. Обновление refresh токена заменяет обе пары в одной операции; повторное использование старого токена не проходит. Добавленные поля `family`, `device_hash`, `device_name`, `last_ip`, `created_at`, `last_seen_at` и индексы применяются аддитивной серверной миграцией. `device_hash` сейчас содержит только хеш локального install ID и сам по себе не является проверенным доказательством доверенного устройства.

TOTP включается через `POST /account/mfa/enroll`, показывающий секрет только один раз в ответе с `otpauth://` URI. Привязка ожидает одноразовый код через `POST /account/mfa/confirm` в течение 10 минут; этот ответ показывает 10 recovery codes один раз. На сервере TOTP-секрет шифруется AES-GCM, recovery codes хранятся в виде SHA-256 дайджестов, а повторно использованный TOTP time-step отклоняется. При входе пароль остаётся обязательным; для MFA-аккаунта передаётся `totpCode` (TOTP или recovery code). Ответ без второго фактора имеет HTTP 401 и `code: "totp_required"`. Отключение (`POST /account/mfa/disable`) требует текущий пароль и неиспользованный фактор, после чего отзывает все сессии.

Для включения enrollment серверу необходим `Security__TotpEncryptionKey`: Base64-представление случайного ключа ровно из 32 байт. Храните его в защищённом хранилище секретов, резервируйте отдельно и не меняйте без процедуры повторного шифрования сохранённых TOTP-секретов. Если ключ не настроен, enrollment/login с MFA fail closed и возвращают 503. Автоматический вход Desktop по умолчанию отключён; пользователь может отдельно включить Device Trust с ключом P-256, защищённым Windows Platform Crypto Provider или DPAPI software fallback, и серверной ротацией доверенного токена. TPM-backed runtime branch still requires verification on TPM-equipped hardware.

Административные API повторно проверяют сессию и разрешение в PostgreSQL. `GET /account/admin/role-catalog` возвращает каталог системных и пользовательских ролей только обладателю `ManageRoles`. Пользовательские роли создаются через `POST /account/admin/role-definitions` с ключом `custom_...`, названием, описанием, цветом, иконкой, приоритетом, разрешениями и признаком назначения; `PUT` изменяет метаданные/разрешения, `DELETE` удаляет роль только когда на неё не назначен аккаунт. Системные роли неизменяемы, Owner нельзя назначить. Разрешения пользовательской роли должны входить в права текущего администратора; `ManagePlatform` и `PublishNews` нельзя назначить пользовательской роли. Приоритет новой роли должен быть ниже приоритета автора, а при редактировании может только сохраняться или понижаться. Назначение аккаунту сверяет приоритет, assignable и иерархию по актуальным данным PostgreSQL. История доступна по `GET .../{roleKey}/history`, включая снимки до/после изменения и сохранённый UUID автора.

Профили и административные, модераторские и support staff API оценивают сохранённые разрешения административной роли. Её приоритет используется для порядка и ограниченных уровней доступа Nexus, но сам по себе не предоставляет административные разрешения. Профессиональный статус хранится отдельно от `accounts.role` и не участвует в административных проверках. Для сохранения прежней политики чтения каналов legacy статус Analyst сохраняет прежний уровень видимости Nexus; это не даёт права модерации или управления аккаунтами. `GET /account/admin/professional-statuses` возвращает каталог обладателю `ManageProfessionalStatuses`; назначение через `PUT /account/admin/users/{accountId}/professional-status` требует существующий статус и основание длиной 3–500 символов, а `/professional-status-history` возвращает до 100 последних записей. Существовавшие аккаунты с ролью Analyst автоматически получают роль аккаунта Member и профессиональный статус Analyst, с записью миграции в историю статусов; права администратора не меняются. Остальные role assignments сохраняются. Удаление аккаунта не стирает историю определения роли или статуса.

Административные `POST /account/admin/reset` и `POST /account/admin/delete` требуют свежий пароль вошедшего администратора в поле `password`, помимо действующей сессии, разрешения `ManageAccounts` и причины для аудита. Неверный пароль возвращает 401 до поиска цели или изменения данных. UI Control Center запрашивает пароль непосредственно перед действием и не сохраняет его. Удаление аккаунта дополнительно требует точный username; данные анонимизируются с сохранением постоянного ASTAT ID и истории аудита. Секреты и сбросные коды не возвращаются в административный API.

Публичные контакты хранятся в singleton-строке `astatradon.platform_settings`. Пустые поля означают «Не указано». GitHub URL допускает только HTTPS `github.com/{owner}/{repo}`, веб-сайт — HTTPS без userinfo, email проверяется через общую валидацию аккаунтов. Изменение пишет в аудит имена полей, не сохраняя старые/новые значения в причине.

Подтверждение email и сброс пароля по данным оригинального README выполняются на HTTPS-страницах сервера. Реальное поведение прежнего сервера не проверено.
