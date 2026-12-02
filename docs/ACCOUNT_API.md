# Маршруты аккаунта в AstatRadon 0.5.0

Клиент ожидает HTTPS. Закрытые маршруты получают access token через Authorization Bearer. Источником DTO служат модели Core, а источником вызовов — AccountClient в Infrastructure.

| Метод | Маршруты |
| --- | --- |
| POST | auth/register, auth/login, auth/refresh, auth/logout, auth/forgot, auth/resend |
| GET | account/profile, account/sessions, account/security/login-history, account/admin/users?query=… |
| POST | account/rename, account/change-password, account/change-email, account/delete |
| POST | account/revoke-session, account/revoke-all |
| GET | account/mfa/status |
| POST | account/mfa/enroll, account/mfa/confirm, account/mfa/disable |
| GET | account/device-trust — список устройств текущего аккаунта |
| POST | account/device-trust/challenges/enroll, account/device-trust/enroll |
| POST | account/device-trust/revoke, account/device-trust/revoke-all |
| POST | auth/device/challenge, auth/device/login — вход с доказательством владения ключом |
| PUT | account/security/login-history/{id}/read |
| POST | account/admin/roles, account/admin/profile/rename, account/admin/moderation |
| GET | account/admin/overview, account/admin/users?query=…, account/admin/audit, account/admin/history?userName=… |
| POST | account/admin/moderation, account/admin/reset, account/admin/delete |
| GET | platform/settings — безопасное чтение официальных контактов |
| PUT | account/admin/platform-settings — изменение только Owner |
| GET | /control/ — закрытая административная панель; /health — проверка API и PostgreSQL |
| POST | auth/reset — одноразовый сброс пароля по ссылке и коду из почты |

Административные API повторно проверяют сессию и роль в PostgreSQL. Ролевые действия доступны только Admin/Owner; Moderator ограничен модерацией обычных пользователей. Удаление аккаунта требует точного username и причины, а данные анонимизируются с сохранением постоянного ASTAT ID и истории аудита. Секреты и сбросные коды не возвращаются в административный API.

Сессии имеют отдельное семейство и ограниченный срок refresh (30 дней). `GET /account/sessions` показывает сессии текущего аккаунта; `POST /account/revoke-session` отзывает выбранное семейство, `POST /account/revoke-all` завершает все сессии. Refresh-токены хранятся в PostgreSQL только как SHA-256-хеши. При нормальной ротации старый токен помечается использованным; повтор его использования отзывает все сессии этого семейства. История хешей очищается сервером через 90 дней. `GET /account/security/login-history` показывает до 50 последних входов этого аккаунта, а `PUT .../{id}/read` меняет статус прочтения только принадлежащей аккаунту записи. Журнал автоматически очищается через 180 дней.

Device Trust — отдельная добровольная функция Desktop. Регистрация устройства требует текущей сессии, повторной проверки пароля и подписи одноразового challenge ключом ECDSA P-256. Challenge действует три минуты; доверенный токен хранится на сервере только в виде SHA-256-хеша, ротируется при каждом успешном входе и истекает через 90 дней бездействия. Клиент хранит закрытый ключ с защитой TPM, если она доступна, иначе — DPAPI CurrentUser. Проверяются идентификатор установки и псевдоним Windows SID; владелец может дополнительно включить строгую привязку к IP. Изменение контекста требует обычного входа. У аккаунта с TOTP сохраняется второй фактор. Повторное предъявление уже ротированного токена отзывает доверенное устройство и связанные с ним сессии. Отзыв одного или всех устройств требует повторного ввода пароля. Если Device Trust выключен, Desktop требует обычный вход при каждом запуске.

MFA использует TOTP (6 цифр, шаг 30 секунд). `GET /account/mfa/status` возвращает состояние и число оставшихся recovery-кодов. `POST /account/mfa/enroll` создаёт временную привязку на 10 минут и возвращает секрет и `otpauthUri` для показа пользователю. Только `POST /account/mfa/confirm` с действующим кодом завершает включение и возвращает recovery-коды; храните их вне приложения, сервер сохраняет только их хеши. Повторное использование TOTP шага или recovery-кода отклоняется. `POST /account/mfa/disable` требует пароль и текущий TOTP либо ещё не использованный recovery-код; успешное отключение отзывает все активные сессии.

Для работы MFA в production серверу необходим `Security:TotpEncryptionKey`; при отсутствии ключа операции с зашифрованным TOTP-секретом закрываются с ошибкой сервиса. Ключ должен быть сохранён в защищённой конфигурации и включён в резервное копирование секретов развёртывания.

Публичные контакты хранятся в singleton-строке `astatradon.platform_settings`. Пустые поля означают «Не указано». GitHub URL допускает только HTTPS `github.com/{owner}/{repo}`, веб-сайт — HTTPS без userinfo, email проверяется через общую валидацию аккаунтов. Изменение пишет в аудит имена полей, не сохраняя старые/новые значения в причине.

Подтверждение email и сброс пароля выполняются через серверные HTTPS-страницы `/confirm` и `/reset`; одноразовые коды проверяются API. Состояние публичного production-сервера не выводится из этого документа.
