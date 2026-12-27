## Community authorization matrix coverage · 2026-12-14

- Added explicit anonymous-denial probes for all four authenticated direct-dialog routes and refreshed the Community endpoint inventory assertion from 73 to 81 after reviewing current route declarations.
- A standalone route inventory verifier now checks all 81 Community and 67 Program method/path routes against exactly one explicit authorization/public probe in GitHub Quality. The verifier and PowerShell syntax checks passed. Release solution build, ServerChecks, Desktop Smoke, and `git diff --check` passed. No production service or data changed.


## Arsenal screen-reader names · 2026-12-11

- Исправлено отсутствие доступного имени у фильтра Arsenal: UI Automation теперь объявляет «Фильтр отображения инструментов»; категории и выбранный инструмент также получили локализованные имена.
- Добавлена Smoke-регрессия. Изолированная Release-сборка прошла без предупреждений/ошибок; Desktop Smoke и ServerChecks завершились с кодом 0. Живое дерево UI Automation тестового окна подтвердило имя фильтра. Проверка реального озвучивания Narrator не подтверждена.
- Публичные 17 URL и оба health endpoint ранее прошли preflight. Изменения касаются только Desktop; production-сайт/API не изменялись. Открыты обязательные TPM/MFA/VPS/приёмочные gates.# 2026-12-07 · Production API release URL validation

- The complete Community API/PostgreSQL integration harness passed on a fresh isolated clone, including unsafe Owner release URL rejection and persistence checks. The test fixtures were cleaned and verified absent; only the cloned loopback database was started and stopped.
- Deployed API DLL SHA-256 `C0F05C077E7708CBDA6C679465FDDD76D031B417BE1D4EC771B60FF3A6B3E68E` to `/opt/astatradon/releases/api-20261207-release-url-policy-r1`. Active symlink and rollback target were verified. A root-only backup passed its SHA-256 manifest.
- API health returned `ready` with the deployed hash, Nginx syntax passed, and the homepage, Workspace, Control Center, API release catalog, and download manifest returned HTTP 200. Catalog and manifest bytes, Website files, account data, and database schema were unchanged. Full paired release and Desktop visual acceptance remain open.

# 2026-12-07 · Rebuilt paired Website/API release candidate

- Rebuilt the Website candidate from current Website sources and Desktop r3. The 12 download chunks match the Desktop archive size and SHA-256. Website ZIP: 148,862,041 bytes, SHA-256 `490B2E0BAC34C1819E90E65DED33FFA8D602B99AD346C171D92BC0E2084B7D39`.
- Published the Server API for Linux x64 and prepared a new bundle: 158,907,227 bytes, SHA-256 `AFACF76AA63AF001F236B6471C44A3C0653FE0FBAC37540E0ED7E86255202A23`. Cross-bundle verification passed for all 70 API, 74 Website, and 11 notice/license files; the archive has no PDBs or packaged secrets.
- Candidates remain local because the Desktop archive exceeds current VPS free space. No full package or Website candidate was published; the separate, tested API DLL hotfix remains active in production. Visual Desktop acceptance remains pending.

# 2026-12-07 · Полная связка кандидата AstatRadon 0.5.0 r3

- Portable Windows x64 Desktop: `artifacts/AstatRadon-0.5.0-overhaul-20261207-r3-win-x64.zip`, 149,550,256 байт, SHA-256 `DABBF0606AF5C440179EC113738E210B00545547E48CDD207996571ABF6C33B2`.
- Website-кандидат r4: `artifacts/candidates/AstatRadon-Website-0.5.0-overhaul-20261207-r4-candidate.zip`, 148,847,475 байт, SHA-256 `40F84D4A1BE4FBFC8AF1A86A84799023FB628F9A4BD8FD4FCA4CEB2017E8A94B`; все 12 частей реконструируют Desktop-пакет по точному размеру и SHA-256.
- Server preparation r5: `artifacts/AstatRadon-Server-Release-0.5.0-paired-20261207-r5-preparation.zip`, 208,777,118 байт, SHA-256 `8680E93E00DB98AB16F67314CDFED1825986FE292B628AB76807CCACE0B998A2`. Проверены 396 API и 72 Website файла; `secretsIncluded=false`, PDB отсутствуют.
- Release build завершился без предупреждений/ошибок; Desktop Smoke, ServerChecks и все 24 Website regressions прошли; проверен синтаксис 23 Website JS-файлов. Bundle verifier подтвердил 821 Desktop-запись, Website chunks и server-preparation manifest. Кандидаты локальные: production не менялся; экранная приёмка и ограничение свободного места VPS остаются открытыми.

# 2026-12-07 · Consolidated Desktop color tokens

- Moved the remaining inline color literals in Desktop `MainWindow` brushes into named palette tokens, keeping every existing color value unchanged. The Smoke check now fails if a six-digit color literal is added directly to a brush again.
- Release solution build succeeded with 0 warnings and 0 errors; Desktop Smoke and ServerChecks passed; `git diff --check` passed. This is a source-level Desktop cleanup; no public site assets or production release package were changed. Visual review remains deferred until screen use resumes.

# 2026-12-07 · Полная связка кандидата AstatRadon 0.5.0 r1

- Выполнена Release-сборка решения: 0 предупреждений, 0 ошибок. Website-регрессии: 24/24; Desktop Smoke: все проверки пройдены; ServerChecks: все проверки пройдены, включая RFC 6238, проверку Device Trust и закрытый отказ при недоступности БД.
- Portable Windows x64: artifacts/AstatRadon-0.5.0-overhaul-20261207-r1-win-x64.zip, 149,063,046 байт, SHA-256 1C7EAEB2C199A5CD650F4078D5BC31D4BDC5F3C00D34D9F19B54993CBC42FB43.
- Website-кандидат: artifacts/AstatRadon-Website-0.5.0-overhaul-20261207-r1-candidate.zip, 148,557,093 байт, SHA-256 21E50FC9B704E8B3363117AEA87724BA710519168FF6D0DB55DCF5DC6DE8CE0F. Публичное имя пакета в manifest нейтральное (AstatRadon-0.5.0-Beta-win-x64.zip); 12 частей проверены потоковой реконструкцией, размер и SHA совпадают с Desktop архивом.
- Server preparation: artifacts/AstatRadon-Server-Release-0.5.0-overhaul-20261207-r1-preparation.zip, 208,416,120 байт, SHA-256 B9BF4C9651716932578172B974E7E08BCF9AFE269B9855DADCCD75BFC1102A2F. Manifest связывает Desktop и Website SHA-256, перечисляет 396 API и 72 Website файла; secretsIncluded=false, PDB отсутствуют.
- API AstatRadon.Server.dll: SHA-256 C324DFFA8D3C0D1C47D101E3385EC63012A0062EA26BFE32EA2F056661CC4B1A. Эти пакеты — локальные кандидаты, production не менялся. Экранный acceptance и внешняя release approval остаются открытыми.
# 2026-12-06 · Собрана связка кандидата 0.5.0 support-priority-r1

- Website-архив `artifacts/candidates/AstatRadon-Website-0.5.0-r42-support-priority-candidate.zip`: 148,557,194 байт; SHA-256 `3AC40C697F3FF8C8196FF0B6DD5B727EE489FC45A47E590B976528A58365B762`. Его download manifest и 12 частей содержат Desktop `support-priority-r1` без расхождений.
- Server preparation `artifacts/AstatRadon-Server-Release-0.5.0-support-priority-r1-preparation.zip`: 158,483,028 байт; SHA-256 `CCCC98B624CC47C0999370ED7B1A28293A88AE586A9B75A7C3E87DAE4EDD6939`. Связаны Desktop, Website и API support-priority-r1; сверены 69 API и 72 Website файла с нулём несовпадений; `secretsIncluded=false`, PDB отсутствуют.
- Это локальная связка кандидата, не production-релиз. GUI-приёмка и остальные release gates остаются открытыми.

# 2026-12-06 · Portable Desktop 0.5.0 — support-priority-r1 кандидат

- Собран portable Desktop архив `artifacts/AstatRadon-0.5.0-support-priority-r1-win-x64.zip` (149,063,069 байт; SHA-256 `8AE79A53F7D428A8F813E2FB7BB20AECCCD6AB382B3C88868BBE2140B17423AE`).
- Проверка 543 записей SHA-256 манифеста внутри ZIP завершилась с нулём несовпадений; PDB-файлов нет. Визуальная приёмка ещё не выполнена, поэтому пакет остаётся кандидатом и не включён в публичный каталог загрузок.

# 2026-12-06 · Проверка входа тестового аккаунта через API

- Проверен разрешённый тестовый вход через production API: login HTTP 200, профиль HTTP 200, logout HTTP 204; повторное использование refresh token после выхода отклонено HTTP 401. Секреты и данные профиля не записывались в отчёт. Серверная история входов фиксирует сам факт этого теста.
- Проверка проведена без UI; визуальная проверка Desktop Gateway и публичный выпуск Desktop-кандидата остаются открытыми.

# 2026-12-06 · Logout возвращает ASTAT Gateway · кандидат r40

- Выход из аккаунта теперь очищает guestMode перед возвратом на Overview; при отсутствии авторизации экран снова направляет в Gateway. Smoke проверяет порядок logout → guest reset → Overview; Release-сборка и весь Smoke прошли.
- Desktop x64 r40: artifacts/AstatRadon-0.5.0-overhaul-20261206-r40-logout-gateway-win-x64.zip · 149062690 байт · SHA-256 ADCECCE5A635EAE362245680A6C3E88569016EABDA82FE8648170572711B47AD.
- Website кандидат r40: artifacts/AstatRadon-Website-0.5.0-r40-logout-gateway-candidate.zip · SHA-256 1C58E377819471CA51CE71A57743D85A0A1A8E143EFE62C0EC85E5443B8F6EB9.
- Linux server preparation r42: artifacts/AstatRadon-Server-Release-0.5.0-r42-logout-gateway-preparation.zip · 208406264 байт · SHA-256 440F19C228CE60B3B860446D3E0A1125B0D813342A4242DEFA8FF8E60C73C1AC. Проверены 12 частей Desktop, 468 API/Website file hashes, привязки Desktop/Website и secretsIncluded=false.
- Live read-only HTTP check: homepage 200, /api/health ready. Production не обновлён: на VPS около 115 MiB свободно, а полный набор загрузки около 149 MiB; staging и прежний релиз нельзя сохранить безопасно в текущем объёме. GUI acceptance остаётся отложенным.
# 2026-12-06 · Потокобезопасное чтение кода TOTP · кандидат r39

- Код TOTP теперь считывается из поля Gateway в UI-потоке до Task.Run; фоновая задача больше не обращается к WinForms-контролу. Release Smoke build и полный Smoke прошли, Startup --inspect прошёл.
- Desktop x64 r39: artifacts/AstatRadon-0.5.0-overhaul-20261206-r39-gateway-threadsafe-win-x64.zip · 149062679 байт · SHA-256 2C416ACC107141CD71EE03907516422B31459010BD6D8D8CC76AAC27F52EB848.
- Website кандидат r39: artifacts/AstatRadon-Website-0.5.0-r39-gateway-threadsafe-candidate.zip · SHA-256 8F9B6E7BE33209F681F364C55D9CCD3AD82AE77D67E10448174858363E9EFB47.
- Linux server preparation r41: artifacts/AstatRadon-Server-Release-0.5.0-r41-gateway-threadsafe-preparation.zip · 208406262 байт · SHA-256 B52346D0E83A2B3A77F9D25196233EC3F05882E6888C63D20DBEEFF5B1ACE08A. Все 468 API/Website хешей, 12 частей Desktop и обе архивные привязки проверены; secretsIncluded=false.
- Production не менялся. Экранный acceptance отложен.
# 2026-12-06 · Доступные подписи полей ASTAT Gateway · кандидат r38

- Поля Gateway получили AccessibleName по видимой подписи и AccessibleDescription для защищённых полей пароля. Это улучшает объявление полей средствами экранного доступа.
- Release Smoke build и все проверки прошли; Startup --inspect прошёл без интерактивного окна.
- Desktop x64 r38: artifacts/AstatRadon-0.5.0-overhaul-20261206-r38-gateway-a11y-win-x64.zip · 149062635 байт · SHA-256 35C5A165CB24EBC8155E541315E14BF9697DAA115183C603775B0E56163BBA0C.
- Website кандидат r38: artifacts/AstatRadon-Website-0.5.0-r38-gateway-a11y-candidate.zip · SHA-256 110BAB6AAB631E7B05414BDF4D73FCCEF41E0EAFA8277BDAD92EC88223E2450E.
- Linux server preparation r40: artifacts/AstatRadon-Server-Release-0.5.0-r40-gateway-a11y-preparation.zip · 208406180 байт · SHA-256 971A8A78B1BF3BE6688377D27778AF1DC599FB7902D59D97C8355176B9E0559B. Проверены 12 частей Desktop, 468 API/Website file hashes и обе привязки; secretsIncluded=false.
- Production не менялся; визуальный тест отложен.
# 2026-12-06 · Исправлена повторная отправка письма в ASTAT Gateway · кандидат r37

- Повторная отправка письма теперь берёт адрес из активной вкладки Gateway. Из формы восстановления больше не используется устаревший адрес, ранее введённый на вкладке входа. Smoke-регрессия, Release-сборка и Startup --inspect прошли.
- Desktop x64 r37: artifacts/AstatRadon-0.5.0-overhaul-20261206-r37-gateway-resend-win-x64.zip · 149062638 байт · SHA-256 11B69129C5F2F95705F3A93431A318EF0A760CD1C5C5BDC40CFA7565BDDA0B1D.
- Website кандидат r37: artifacts/AstatRadon-Website-0.5.0-r37-gateway-resend-candidate.zip · SHA-256 BD0F31D793C333C4147F3FD948542E206254080DC657CB3B722B729F3B046AF7.
- Linux server preparation r39: artifacts/AstatRadon-Server-Release-0.5.0-r39-gateway-resend-preparation.zip · 208406265 байт · SHA-256 06B93EE53AD8D5B017314A2649E1009D716118B6E490074577D9A3A15D90F57E. Проверены 12 частей Desktop, 468 хешей API/Website и обе архивные привязки; secretsIncluded=false.
- Production не менялся; интерактивный тест ждёт возвращения пользователя.
# 2026-12-06 · ASTAT Gateway submit по Enter · кандидат r36

- Кнопка отправки текущей формы входа, регистрации или восстановления теперь назначается клавишей Enter. Проверка Startup --inspect прошла без показа окна; Release-сборка Smoke и все проверки прошли, включая регрессию на маршрутизацию Enter к активной форме.
- Desktop x64 r36: artifacts/AstatRadon-0.5.0-overhaul-20261206-r36-gateway-enter-win-x64.zip · 149062644 байт · SHA-256 741751313D1C92E6C0B6DE6FD6128EBA8749ECD10F2F7630B5C8366BC79451CF.
- Website кандидат r36: artifacts/AstatRadon-Website-0.5.0-r36-gateway-enter-candidate.zip · SHA-256 168276B4409576F5ED8B4385B0D1A764DAE3D98873A404DEC4247537C684951D.
- Linux server preparation r38: artifacts/AstatRadon-Server-Release-0.5.0-r38-gateway-enter-preparation.zip · 208406279 байт · SHA-256 F09BF44AF5904F2339C5D75717053E11177F8D050CB2A173CE6041F423848D26. 12 частей Website совпали с Desktop; хеши всех 468 API/Website файлов совпали с манифестом, archive bindings проверены, secretsIncluded=false.
- Production не менялся. Тест через экран отложен по просьбе пользователя.
# 2026-12-06 · Доступный skeleton для загрузки Overview · кандидат r35

- Desktop Overview теперь сразу показывает доступное состояние загрузки с live status, пока читаются локальные настройки виджетов; после загрузки оно заменяется данными. Смена страницы очищает placeholder, а поколение рендера защищает от устаревших async-результатов.
- Desktop Smoke Release build и все Smoke-проверки прошли. Нативная проверка в приложении отложена по просьбе пользователя; экран не использовался.
- Desktop x64 r35: `artifacts/AstatRadon-0.5.0-overhaul-20261206-r35-overview-skeleton-win-x64.zip` · 149052511 байт · SHA-256 `E9BF3C2249D9C95DC0C9BF15323FB8BC95E0521F72549C0B960C0BB72E28374D`.
- Website кандидат r35: `artifacts/AstatRadon-Website-0.5.0-r35-overview-skeleton-candidate.zip` · SHA-256 `1132B1120C37D866FDBE98B02CBE6E8F9741116B3897446CDC26DE38514A0DFC`. 12 частей загрузки в серверном bundle дают точные размер и SHA-256 Desktop r35.
- Linux server preparation r37: `artifacts/AstatRadon-Server-Release-0.5.0-r37-overview-skeleton-preparation.zip` · 208397823 байт · SHA-256 `8F6FED2DF9C86E7093F72BABDDB521435B8C85EFF732263C8AED06E613DEE820`. Перепроверены 396 API и 72 Website файла; Desktop/Website связаны манифестом, `secretsIncluded=false`.
- Кандидаты локальные; production-сайт и API не менялись. Полная приемка 0.5.0 и визуальный тест остаются открытыми.
# 2026-12-06 · Явная граница доверия reverse proxy

- Forwarded client metadata теперь принимается только от одного loopback proxy hop (IPv4 или IPv6); список trusted networks очищается, а лимит цепочки зафиксирован явно. Это соответствует текущему Nginx upstream на `127.0.0.1` и снижает зависимость от framework defaults.
- ServerChecks прогоняет реальный ASP.NET forwarded-header middleware в TestServer: принимает один заголовок от loopback, игнорирует более глубокий spoofed chain и полностью игнорирует XFF/XFP от внешнего IP. Release-сборка и ServerChecks прошли без предупреждений/ошибок.
- Новый Linux x64 server bundle `artifacts/AstatRadon-Server-Release-0.5.0-r36-proxy-trust-preparation.zip`: 208,397,497 байт, SHA-256 `B0CF4157A31C9930AC9A84F92137EEB87FED56AB1738FAF2F33FD50703171647`. Все 396 API и 72 Website файлов совпали с манифестом; привязка Desktop/Website r34 верна, `secretsIncluded=false`. Production не менялся.
- Полный Community API/PostgreSQL набор в этом checkout не запускался: локальная директория `.tools/services` отсутствует. Production-БД не использовалась.

# 2026-12-06 · Website XSS sink regression guard

- Добавлена проверка 23 канонических Website JavaScript-файлов: присваивания `innerHTML` должны содержать только строковый литерал. Текущие шесть sink-ов статические; динамических вставок HTML пользовательских/API-значений в просмотренном Website-коде не найдено.
- Все 23 Website regression checks прошли. Это точечный статический аудит DOM sinks; он не заменяет полный XSS/penetration review.

# 2026-12-06 · Ужесточена проверка Device Trust

- Сервер теперь отклоняет отсутствующие/пустые ключ и подпись при регистрации доверенного устройства до Base64-декодирования, предотвращая ошибку 500 на некорректном запросе.
- Подписи Device Trust проверяются только ключами P-256; проверяются полное потребление SPKI-буфера и SHA-256-подпись. Проверки одинаково применяются при enrollment и trusted login.
- ServerChecks подтвердили принятие корректного P-256 доказательства и отказ для P-384, данных после SPKI и повреждённого ключа. Release-сборка API прошла без предупреждений и ошибок; полный ServerChecks завершился успешно.
- Подготовлен Linux x64 server bundle `artifacts/AstatRadon-Server-Release-0.5.0-r35-device-trust-preparation.zip` (208,397,282 байта; SHA-256 `639DD4A39510535719ACEDD839507971AD62092230ADB2D051474E9C32941D35`). Манифест сверен по всем 396 API и 72 Website файлам и привязывает Desktop r34/Website r34 по SHA-256; `secretsIncluded=false`.
- UI и публичный API не обновлялись, production не затрагивался. Это локальная release-подготовка, не публикация.

# 2026-12-06 · Защита Overview от запоздавших ответов

- Анализ локального crash dump self-contained Desktop показал падение в `BuildOverviewAsync` при добавлении индикатора прогресса после ответа API. Overview теперь проверяет поколение текущего рендера после асинхронных обращений и прекращает обновление UI после перехода на другую страницу.
- Desktop Release собрался без предупреждений и ошибок; все Smoke-проверки прошли, включая отдельную проверку инвалидирования старого поколения и guard асинхронного UI-маршрута. Повторный запуск UI для подтверждения исправления отложен до разрешения использовать экран; причину исходного сбоя окончательно не считаю закрытой.
- Подготовлены локальные paired-кандидаты: Desktop r34 `artifacts/AstatRadon-0.5.0-overhaul-20261206-r34-overview-render-guard-win-x64.zip` (SHA-256 `6DE31463DCC467DF22BC911B34C07BF806DE65DD9DEF0775E4B0E6B9B848000A`) и Website r34 `artifacts/AstatRadon-Website-0.5.0-r34-overview-render-guard-candidate.zip` (SHA-256 `0E0D38705E855E3A75AFA8BB2149E4F73B7C121354713BED872D01F325D152A1`). Website-манифест проверен на 12 частях и совпадает с Desktop-архивом; кандидаты не опубликованы.
- Подготовлен Linux API bundle r34 `artifacts/AstatRadon-Server-Release-0.5.0-r34-overview-render-guard-preparation.zip` (SHA-256 `67B1FDB2E26C20C7091DECF5E109FD9375CF1EB1AC30E7AE932CAD0FE786D6AD`). Все 396 API и 72 Website-файла сверены по размеру и SHA-256; bundle ссылается на точные Desktop и Website-кандидаты, объявляет `secretsIncluded=false` и остаётся локальной подготовкой.

# 2026-12-06 · Безопасная диагностика Desktop

- Локальный SafeLogProvider сохраняет ограниченный стек необработанного исключения, чтобы определить место сбоя, но по-прежнему не записывает текст исключения и форматированное состояние с вводом пользователя. Асинхронные построители страниц Desktop направлены через общий UI-обработчик ошибок; Smoke проверяет все эти маршруты.
- Поток событий Nexus теперь завершает повторное подключение штатно при отмене во время задержки backoff; отдельная Smoke-проверка воспроизводит сетевую ошибку и отмену.
- После этих изменений полная Release-сборка всех восьми проектов завершилась без предупреждений и ошибок; повторный NuGet-аудит не выявил уязвимых пакетов.
- Desktop Release собрался без предупреждений и ошибок. Smoke-проверка подтвердила наличие стека и отсутствие обеих контрольных строк с секретными данными. Самодостаточный вход всё ещё падал с `0xc000027b` в предыдущем UI-прогоне; причина пока не установлена, сборка не принята и в production не публиковалась.

# 2026-12-06 · Website r33 public awards and profile update

- Published eight canonical Workspace/profile/achievements assets in immutable site root `site-20261206-r33-static-r1`, then cache-busted the updated achievements stylesheet in `site-20261206-r33-static-r2`. Each switch used a root-only copy of the exact prior assets and retained a rollback symlink. The r1 backup is `/srv/astatradon/backups/site-r33-static-20261206`; r2 is `/srv/astatradon/backups/site-r33-static-r2-20261206`.
- Production HTTPS returned 200 for `/`, `/achievements/`, `/profile/`, `/workspace/`, and all updated cache-versioned resources. Live SHA-256 values match the canonical assets. API health remains `ready`; the public API currently returns 64 awards. A 1440×1600 live screenshot confirmed the catalog layout and rarity colors: `artifacts/website-achievements-live-r33.png`.
- All 21 Website regression scripts passed. Refreshed Website candidate `artifacts/candidates/AstatRadon-Website-0.5.0-r33-rarity-username-cache-r2-candidate.zip` (SHA-256 `BE6EFEAA7FF29DEACE2065E15814041E221590B334D6F38430EF80F87F0F392E`) and server preparation `artifacts/AstatRadon-Server-Release-0.5.0-r33-rarity-username-cache-r2-preparation.zip` (SHA-256 `7D247744DE09CF3E1B5968D5A46152616451CE671585D9571C997444E48A1DAD`). All 12 Website chunks reconstruct the exact 149,051,690-byte Desktop r33 archive; the server manifest verifies 396 API and 72 Website files and declares `secretsIncluded=false`.
- This was a static Website update only. Public Desktop download/release metadata, API binaries, PostgreSQL, and user records were unchanged; Desktop r33 remains a candidate and full release gates are open. VPS root had 122,384,384 bytes free after publication. Earlier same-day notes claiming 69 current awards are corrected: live catalog and ServerChecks report 64.
# 2026-12-06 · Русские подписи Desktop · кандидат r33

- Уточнены русские фразы в сводке стабильных обновлений и подсказках/результатах поиска профиля в Arsenal; переведены отсутствующие значения Firewall-профиля. Добавлены Smoke-проверки текста.
- Desktop Smoke прошёл после изменения; автономный пакет `artifacts/AstatRadon-0.5.0-overhaul-20261206-r33-localized-copy-win-x64.zip` (149,051,690 байт; SHA-256 `C106148F4E2109358A700467626C73D2CF09EBA34E6A627C394A6DE975CBC184`) и Website-кандидат `artifacts/AstatRadon-Website-0.5.0-r33-localized-copy-candidate.zip` (SHA-256 `F01DD9C35CB6736D6A0EB912EAC603370648766C3F852350D20545B989A2829E`) собраны.
- Все 12 Website-частей восстановлены и совпали с точными размером и SHA-256 Desktop-пакета. Упакованный запускатель `--inspect` завершился с кодом 0; session-файл до и после проверки отсутствовал. Production не изменялся.
- Подготовлен Linux x64 server bundle `artifacts/AstatRadon-Server-Release-0.5.0-r33-paired-copy-preparation.zip` (208,391,859 байт; SHA-256 `3ECDCD4DA77B57E39FC5D51E5D4F6A9A7E9E98182015E578DFD4D7FE11C87C6A`). Все 396 API и 72 Website файла совпали с манифестом; он привязывает именно Desktop/Website r33, `secretsIncluded=false`, запрещённых файлов в ZIP нет. Только локальный кандидат.

# 2026-12-06 · Русские подписи Desktop · кандидат r32

- Собраны автономный Desktop-пакет `artifacts/AstatRadon-0.5.0-overhaul-20261206-r32-status-copy-win-x64.zip` (149,051,725 байт; SHA-256 `9202E64E421F7C9272D3614721B63BAC07DB14BC13A2C531B410518085B0A2A5`) и связанный Website-кандидат `artifacts/AstatRadon-Website-0.5.0-r32-status-copy-candidate.zip` (SHA-256 `FA0F2F9FF6B28FE6BB6C1213CEB8567A3668A19F0AC79E07F3CB373DB58A537E`).
- Проверка 778 записей архива: PDB-файлов нет, запускатель и runtime-конфигурация на месте, стартовая инструкция присутствует. Все 12 Website-частей восстановлены и совпали с точными размером и SHA-256 Desktop-пакета.
- Запущенный из распакованного r32 Gateway проверен на экране 1920×1080: русская форма входа отображается полностью, поля пустые; данные аккаунта не вводились. Изолированный процесс после осмотра закрыт.
- Кандидаты локальные. Production Website/API и каталог загрузок не менялись; выпуск по-прежнему требует закрыть аппаратные и парные acceptance-гейты.

# 2026-12-06 · Русские подписи Desktop

- Заменены оставшиеся смешанные англо-русские подписи в релизах, дорожной карте, планах, сессиях, доверенном устройстве и административном каталоге пользователей. Внутренние API-ключи и названия маршрутов не менялись.
- Release-сборка решения завершилась без предупреждений и ошибок; Desktop Smoke прошёл. Изменения пока локальные; выпуск и публикация сайта не выполнялись.

# 2026-12-06 · Login email length bound · API candidate

- Limited `/auth/login` email input to 254 characters, matching account creation and password recovery, and reject oversized input before the account lookup without changing the generic HTTP 401 response.
- Release API build passed with zero warnings/errors. The full isolated Community API/PostgreSQL suite passed, including the new oversized-email case. Cleanup found zero generated accounts and support attachments; PostgreSQL, Mailpit, and API listeners were stopped.
- Refreshed the local Linux x64 server candidate as r35, bound to existing Desktop r31 and Website r34. All 468 API/site manifest files matched; no PDB/secrets were included. This API candidate is not deployed; the live Website/API remain unchanged.

# 2026-12-06 · Desktop window-size preference

- Desktop now remembers and restores the last window size on the same device, stores dimensions in device-independent units, and clamps restoration to the active display's work area. The preference can be disabled in Appearance settings.
- Full Release solution build passed with 0 warnings and 0 errors; `AstatRadon.ServerChecks` and `AstatRadon.Smoke` passed. Desktop candidate `artifacts/AstatRadon-0.5.0-overhaul-20261206-r29-window-size-win-x64.zip` is 149,051,121 bytes (SHA-256 `A2D159334C7C26398BBBBF4867E1BD731CB754E7FB0ACC9E7BA24691D31D951E`). Website candidate `artifacts/candidates/AstatRadon-Website-0.5.0-r29-window-size-candidate.zip` is 148,511,123 bytes (SHA-256 `AE3ADC61CFB83EBF80FFA951DC1E2367C4D4A07A42C96471FE4EE9209A390656`); independently reconstructed all 12 download parts and verified size/hash against the Desktop archive. These are local candidates only; production Website/API were not changed.

# 2026-12-06 · Dependency and rendering security spot checks

- NuGet reported no vulnerable packages across all eight solution projects. Targeted Website review found user-controlled display values inserted as text; remaining `innerHTML` assignments use fixed markup.
- This is focused audit evidence and does not claim complete dependency or XSS coverage.

# 2026-12-06 · Desktop keyboard and assistive-technology access

- Desktop action buttons now expose their Russian labels to assistive technology and explicitly retain the Windows system keyboard-focus indicator.
- Refreshed the paired 0.5.0 Beta candidates as r30; production has not been switched.

# 2026-12-06 · Community API authorization inventory

- Added anonymous-denial checks for 33 authenticated Community feature routes and a one-to-one access classification assertion for all 68 Community endpoint declarations.
- The full isolated Community API/PostgreSQL integration suite passed against a fresh PostgreSQL 18.6 cluster on loopback, including the Moderator audit-log denial (HTTP 403). Fixture cleanup completed and local test services were stopped; production was not used.

# 2026-12-05 · Website test guard maintenance

- Changed the Arsenal/Workspace Website regression check to require a non-empty cache-busting query version instead of one historical tag.
- All 19 Website regression scripts now pass. No production files or data changed in this follow-up.
# 2026-12-05 · Public CTF catalog synchronization · Website

- Synced all five server-supported CTF challenges into the main site's public catalog. This fixes two missing cards on the Website; API challenge IDs and grading were already present.
- Website static JSON check and `test-ctf-five-tiers.cjs` passed. Production backup and post-publish SHA-256 were verified; public catalog returned HTTP 200 with five challenge IDs, and API health remained `ready`.
- Full Website suite: 18/19 passed. The existing Arsenal help test fails because it expects a superseded Workspace script cache key, unrelated to this catalog-only update.
# 2026-12-05 · Russian public-intelligence validation messages · API candidate

- Localized the shared API's bounded-JSON and public-DNS validation errors used by DNS, RIPE, RDAP, and certificate lookups. Response shape and HTTP status contracts are unchanged.
- API Release build passed with 0 warnings/errors. The complete isolated Community API/PostgreSQL suite passed, including explicit checks for Russian malformed-JSON and invalid-domain messages. Production API was not deployed; paired 0.5.0 acceptance gates remain open.

# 2026-12-05 · Trusted-device and password-reset security · API candidate

- Strict-IP trusted-device sign-in now compares canonical IP addresses so returning to the bound address restores trusted login while address changes still require password sign-in.
- Successful email password reset now revokes active trusted devices and sessions atomically with the password update.
- Full Release solution build and complete isolated Community API/PostgreSQL suite passed. This API change is not deployed; production remains on the previously accepted service until the paired 0.5.0 release gates are complete.

# 2026-12-05 · Workspace dashboard notifications · r27

- Completed the Workspace widgets from specification section 7: account, rank/XP, achievements, local investigations/active cases, recent/favorite Arsenal tools, news, forum topics, login-security notifications, public Stable update status, and API status. Preferences are configurable and saved locally. Default is all visible, while the greeting and quick links remain available. Disabled widgets skip their data requests where applicable; guest and empty states are explicit.
- Desktop Smoke passed, Release Desktop build succeeded with 0 warnings/errors. Portable Desktop candidate: `artifacts/AstatRadon-0.5.0-overhaul-20261205-r27-workspace-notifications-win-x64.zip` (149,048,727 bytes; SHA-256 `D3CA6918169C03EB9BB80594A02097047A5962055B444DD1753EB98A64E42762`). Paired website candidate: `artifacts/candidates/AstatRadon-Website-0.5.0-r27-workspace-notifications-candidate.zip` (SHA-256 `CE578CCB5D433CF6A0A78E302112F932953633909B4026C4EF9C0AE1912BA8BC`); all 12 parts independently match the Desktop manifest.
- Production remains unchanged: API health is `ready`, `/releases` lists Beta 0.4.83, and `/download/release.json` serves 0.5.0 r10e. The VPS root has 118,222,848 bytes free and no separate release volume; the new archive is larger. The current Windows app window is r21 Gateway, so the signed-in r27 dashboard could not be visually reviewed without credentials.
# 2026-12-05 · Workspace dashboard widgets and release status · r26

- Completed the configurable Workspace dashboard set from the specification: local investigation/case summaries, recent and favorite Arsenal tools, account prompt, rank/XP, recent awards, news, forum topics, release status, and API status. Widget preferences persist in local SQLite; default remains all visible. The release card uses the public API catalogue and reports Stable availability or the exact unavailable/catalog state. It does not claim that a Beta package is a newer Stable release.
- Desktop Smoke passed with guards for saved widgets, local data sources and release checks. Desktop Release build succeeded with 0 warnings and 0 errors.
- Desktop candidate: `artifacts/AstatRadon-0.5.0-overhaul-20261205-r26-workspace-dashboard-win-x64.zip` (149,048,333 bytes; SHA-256 `0956CC596F98B466F07AC0D50DB5BBC48A001D2E9D9801EAE0C1621DF9F103C1`). Paired website candidate: `artifacts/candidates/AstatRadon-Website-0.5.0-r26-workspace-dashboard-candidate.zip` (SHA-256 `AF8748BC4525989CFF14EA4E830FC9FEB94ACE39EB6468B22CEF3C2B1013AEB7`). Independently streamed all 12 candidate download parts; combined size and SHA-256 match the Desktop archive and manifest exactly.
- Production was not changed. The live API is ready, but release catalog and package metadata still disagree; `/releases` advertises Beta 0.4.83 while the website manifest serves 0.5.0 r10e. VPS root has 118,222,848 bytes free, below the new 149,048,333-byte archive. The paired candidate is staged locally until release reconciliation and server capacity are resolved.
# 2026-12-05 · Configurable Workspace widgets · r23

- Desktop Overview now lets each user show or hide local investigations, account status, rank/progress, achievements, news, forum topics, and API status. The selected widgets are stored in the local SQLite settings table; all widgets stay enabled for existing users until they choose otherwise.
- Desktop Smoke passed with the new persistence/wiring guard. Release Desktop build succeeded with 0 warnings and 0 errors. Desktop candidate: `artifacts/AstatRadon-0.5.0-overhaul-20261205-r23-workspace-widgets-win-x64.zip` (149,046,246 bytes; SHA-256 `578DE5408B2F223AF79F64FEA4A02D0311FEC3A5BDC8D914251B8D4D4FBB9071`). Paired website candidate: `artifacts/candidates/AstatRadon-Website-0.5.0-r23-workspace-widgets-candidate.zip` (SHA-256 `B86181CB8D0177141A5C997D331524E93EC46AB9DC251C284A124B19CD7D844B`), with 12 verified download parts. The candidate website updates its download manifest to this Desktop package; it was not activated because the VPS has 118,222,848 bytes free, below the package size.
# 2026-12-05 · Settings search indexes checkbox labels · r22

- Settings search now reads labels from checkbox content rendered as `TextBlock`, so options such as automatic security-notification refresh can be found by their visible wording. No settings values or backend data change.
- Release solution and the affected Desktop project built with 0 warnings and 0 errors; Desktop Smoke passed, including the settings-search guard.
- Desktop candidate: `artifacts/AstatRadon-0.5.0-overhaul-20261205-r22-settings-search-win-x64.zip` (149,044,050 bytes; SHA-256 `BBB63A3283FDAB29E32FA8A0365687EC2C299D0FA0FD7AAF96E10329D162A2AE`). Paired Website candidate: `artifacts/candidates/AstatRadon-Website-0.5.0-r22-settings-search-candidate.zip` (SHA-256 `70ABD88988E5C2DD0AFDE345975916E3471D51C9356A008DD88ACB0C29CE2FC6`); its 12 download parts reconstruct the Desktop archive with the manifest's exact size and hash.
- Website and Desktop candidates are prepared together. Production remains on the verified r10e download; the r22 archive exceeds the VPS's approximately 114 MiB free space, so the public download was not switched.

# 2026-12-05 · Local investigation archive and synchronized release candidates

- Desktop backup now exports `.arvbackup` archives containing the SQLite database and DPAPI-encrypted Evidence Vault files. Export verifies each referenced evidence hash; import bounds archive size, rejects unsafe ZIP paths/reparse points, validates evidence before merging, remaps restored files to fresh local paths, and retains existing records/settings on ID conflicts. The UI explains that the SQLite portion is not encrypted as a whole and DPAPI restore is limited to the same Windows account. Legacy `.db` import remains available.
- Website CTF difficulty now uses the shared Russian localization map. Updated the localization regression to accept cache-busted locale script URLs; all six Website checks passed.
- Full Release solution build succeeded with 0 warnings/errors and Desktop Smoke passed, including archive export/import and evidence integrity. Desktop package `artifacts/AstatRadon-0.5.0-overhaul-20261205-r21-investigation-archive-win-x64.zip` (149,043,984 bytes; SHA-256 `72DA2AEAB73C8ECFBAA0364466747C01CAF9186273BCBE123E30537A75CF211C`). Paired Website candidate `artifacts/candidates/AstatRadon-Website-0.5.0-20261205-r21-investigation-archive-candidate.zip` (SHA-256 `46038F9D0813CA0705E033C6A6C985D0B5AA665A08083DEC8A8657090E33780C`); its 12 download parts reconstruct the Desktop archive exactly.
- Published the small Academy localization change with a verified root-only backup and named rollback target. Homepage/Academy return HTTP 200, the served script hash matches source, and API health remains ready. The full 0.5.0 release package remains staging-only because Website/API release metadata differs and VPS free space is about 162 MiB.
- On the authorized VPS cleanup check, all five approved staging paths were already absent. No deletion was performed; the unsuffixed and `d` directories were left untouched.

# 2026-12-05 · Gateway window title

- The startup window now identifies itself as `AstatRadon · ASTAT Gateway` when the sign-in screen is shown, instead of keeping the startup-only “Загрузка” title. Added a Desktop Smoke regression guard.
- Full Release solution build succeeded with 0 warnings and 0 errors; Desktop Smoke passed. Built launcher r19 with `--inspect`, then visually verified the packaged Gateway title and sign-in layout at 1920×1080 without entering credentials.
- Desktop candidate: `artifacts/AstatRadon-0.5.0-overhaul-20261205-r19-gateway-title-win-x64.zip` (149,034,270 bytes; SHA-256 `03EB21F9AF43099E2E5103D70206582E386312967BEE30D84DA37C5E72B8E96B`). Website candidate: `artifacts/AstatRadon-Website-0.5.0-r19-gateway-title-candidate.zip` (SHA-256 `769C81E00D51CE0322FB51512BB839AF69E36C08A442D40351DB276CF0A7A7C0`); all 12 parts reconstruct the Desktop archive with its exact size and hash.
- The public Website/API release pair was not activated because the API catalog and Website package metadata remain inconsistent. Multi-resolution/DPI review and production release acceptance remain open.

# 2026-12-05 · Configured Owner authorization path

- Extended `scripts/Test-CommunityApi.ps1` to verify both sides of the Owner boundary: a role-only, unconfigured Owner remains denied, while a confirmed configured Owner receives server-derived capabilities and reaches Owner-only operations.
- The success probes are state-neutral: an invalid incident payload stops at validation (HTTP 400), and saving the current platform settings returns HTTP 204 without changing them. The test restarts only its isolated API around Owner discovery and restores the fixture role before continuing.
- The full isolated Community API/PostgreSQL suite passed (exit 0). Post-run SQL found no generated fixture accounts or incident; the loopback PostgreSQL and Mailpit processes were stopped. Production was not used.

# 2026-12-05 · Portable release launcher discovery

- Fixed `Build-PortableRelease.ps1` defaulting to a removed launcher path. It now resolves the newest launcher directory containing both `AstatRadon.exe` and its runtime config before creating build output; callers can still select a specific launcher explicitly, which is validated before publishing.
- PowerShell parsing and Desktop Smoke passed. A real portable build with no `LauncherVersion` selected `overhaul-20261205-r14-gateway-retry`; the packaged launcher hash matched its source. Desktop archive `artifacts/AstatRadon-0.5.0-overhaul-20261205-r18-dynamic-launcher-win-x64.zip` (149,034,024 bytes; SHA-256 `ef3885271e9c810ecca6429c9996d5ff18160caa46b8b1037448ba1dbada96f5`).
- Paired Website candidate `artifacts/AstatRadon-Website-0.5.0-20261205-r18-dynamic-launcher-candidate.zip` (SHA-256 `bcbdc58deb605f4ea0420f1b0ee4372ccd67125116e20b3e1b87ee09424d26cb`) has 12 download parts that reconstruct the Desktop archive with its exact size and hash. It remains local; the VPS capacity and release-catalog gates are unchanged.

# 2026-12-05 · Desktop responsive context pane

- The Desktop shell now hides the 236-DIP context pane below 1280 effective pixels and restores it when the window grows. This gives the main workspace its width back on compact windows and high-DPI displays without changing the saved navigation preference.
- Desktop Smoke passed, and the full Release solution built with 0 warnings and 0 errors. Runtime multi-DPI/resize visual acceptance remains open.
- Built Desktop candidate `artifacts/AstatRadon-0.5.0-overhaul-20261205-r17-responsive-context-win-x64.zip` (149,034,048 bytes; SHA-256 `e32defaba67ff0236b2e9e424757f55ee9ad0fd34ed72f423d6c34c1bebde772`) and paired Website candidate `artifacts/AstatRadon-Website-0.5.0-20261205-r17-responsive-context-candidate.zip` (SHA-256 `04c308ad909d7d8429c943ba8a9c40803690f3deefa69a7ce3802990165f88f6`). All 12 packaged Website parts reconstruct the Desktop archive with the manifest's exact size and SHA-256. No Website source changed; the candidates remain local because the VPS has 164 MB free and its API catalog still advertises 0.4.83.

# 2026-12-05 · Unconfigured Owner authorization matrix

- Extended `scripts/Test-CommunityApi.ps1` to exercise the fake `Owner` role against every declared administrative endpoint. Each of the 16 reads and 26 writes returned HTTP 403; the profile exposed neither owner nor administrative capabilities. The fixture refuses to run this identity-spoof matrix if the isolated database contains a configured Owner account.
- The complete Community API suite passed again on the dedicated loopback PostgreSQL 16.16 cluster. Post-run fixture counts were zero, and both test services were stopped. No Website behavior or production state changed.

# 2026-12-05 · Full isolated Community API integration rerun

- Corrected the refresh-expiry fixture in `scripts/Test-CommunityApi.ps1`: the API's startup cleanup may remove already-expired sessions before the endpoint probe. The test now accepts either a retained expired row or a row already swept, and still requires the expired credential to receive HTTP 401.
- The complete Community API/PostgreSQL suite passed on a fresh UTF-8 PostgreSQL 16.16 cluster bound to loopback. It covered all 42 administrative route mappings, anonymous and Member denial across 16 reads and 26 writes, all 20 private account routes, MFA key-loss recovery, Device Trust, ownership/privacy, Support ratings, CTF tiers, achievements, profile media, and rate limiting.
- Post-run checks found zero fixture accounts, sessions, tickets, forum topics, messages, custom roles, or Dispatch entries. The API and dedicated PostgreSQL process were stopped. Production and Website content were unchanged; this test-harness-only correction does not change public website behavior.

# 2026-12-05 · Control Center localization and API asset parity

- Localized support ticket categories, statuses, and priorities in the website Control Center while preserving API keys and submitted values.
- Updated Server builds to embed the canonical Website Control Center script and Russian locale. Added a release-preparation sync step and deterministic gzip/Brotli regeneration with decompression/hash verification; Website regression checks now enforce parity across source, API static files, and compressed variants.
- API Release build passed with 0 warnings and 0 errors; all 19 Website regression scripts and PowerShell parser checks passed. Website candidate `artifacts/AstatRadon-Website-0.5.0-support-status-l10n-r18-candidate.zip` is 148,490,515 bytes (SHA-256 `176DACC46DCBAED02960CAEBD8502645D4E9F6AD235FB5F352782A0936E95875`). Its 12 package parts independently reconstruct Desktop r16 exactly (149,033,813 bytes; SHA-256 `869F2324D4F5BE5F83D92E45CB8BCDC593793E87577AEF79CFF6CD10C478B86B`).
- Published only the Control Center's versioned HTML, script, and Russian locale as `/srv/astatradon/releases/site-20261205-support-status-l10n-r18/root`; the old target remains at `/srv/astatradon/releases/site-20261205-arsenal-guidance-r1/root` and through `/srv/astatradon/current.rollback-support-status-l10n-r18`. Before switching, a root-only full-site recovery archive at `/srv/astatradon/backups/site-support-status-l10n-r18-20261205/site-root.tar.gz` passed SHA-256 and tar integrity checks (SHA-256 `e62e37569a6643edb250fd61d7b8a5856948ad1ff178fc47e3164fba0730c565`). Nginx config was unchanged; `nginx -t` and active Nginx/API/PostgreSQL checks passed.
- Post-deploy public HTTPS smoke checks returned 200 for `/`, `/control/`, both versioned assets, `/download/release.json`, and `/api/health`; the API reports `ready`. HSTS and CSP are present. The existing release manifest remains unchanged at Desktop r10e (SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`); API binaries, PostgreSQL, account data, Nginx configuration, and download parts were not modified. The five owner-approved cleanup paths were absent, so nothing was deleted. VPS free space is about 165 MB (99% used).
- This site-only publication does not accept or publish the complete 0.5.0 Desktop/API release. Exhaustive authorization review, hardware TPM validation, production MFA-key recovery verification, capacity, and full release acceptance remain open.

# 2026-12-05 · Support queue labels localized in Russian

- Localized the Website Control Center's support ticket statuses and priorities (`Open`, `In Progress`, `Waiting for User`, `Resolved`, `Closed`, and priority levels) while preserving the original option values sent to the API.
- All 19 Website regression scripts passed, including explicit checks that visible option labels are Russian and API status values remain unchanged.
- Built Website candidate `artifacts/AstatRadon-Website-0.5.0-support-status-l10n-r17-candidate.zip` (148,490,410 bytes; SHA-256 `D4165CAD18549B70EAC55BB677CCBA33E8E6FA756893B0FBEA8930F26FB546DB`). Its 12 download parts match Desktop r16 exactly (149,033,813 bytes; SHA-256 `869F2324D4F5BE5F83D92E45CB8BCDC593793E87577AEF79CFF6CD10C478B86B`).
- The live Website was not changed: the latest SSH inspection found the five approved cleanup paths absent, but no client key is configured for a fresh server check. Release and production gates remain open.

# 2026-12-05 · Isolated CTF now covers all five requested tiers

- Added Beginner and Expert offline challenges alongside Easy, Medium, and Hard. Correct answers stay in the API; per-tier XP awards (50/100/250/500/750) are written only after server validation and unique completion. Added server-side Beginner/Expert progress achievements and moved the all-labs milestone to five completions.
- Added an additive PostgreSQL migration that replaces legacy CTF constraints with an exact tier-to-XP constraint while preserving existing rows. Updated Website and Desktop localization and the API regression suites.
- Full Release solution build succeeded with 0 warnings and 0 errors; Desktop Smoke, ServerChecks, all 19 Website regression scripts, JavaScript syntax checks, and PowerShell parsing passed. The full Community API/PostgreSQL integration suite and the standalone achievement API suite also passed against a disposable clone of the UTF-8 PostgreSQL 18.6 test cluster. The migration preserved an intentionally seeded legacy CTF completion row, installed a validated five-tier constraint, rejected an invalid tier/XP pair, and awarded each tier exactly once. Generated account and Dispatch fixtures were absent after cleanup; test API/PostgreSQL processes were stopped. `dotnet list package --vulnerable --include-transitive` reported no vulnerable NuGet packages across all 8 solution projects; the repository has no npm dependency manifest. Production and the original test database were not used.
- Opened the packaged r16 Desktop candidate and visually checked its Russian Gateway at the current 1920×1080 display size. The complete sign-in panel fit and the platform connection was confirmed; no credentials were entered. This does not cover other resolutions/DPI scales or signed-in pages.
- Desktop candidate: `artifacts/AstatRadon-0.5.0-overhaul-20261205-r16-ctf-five-tiers-win-x64.zip` (149,033,813 bytes; SHA-256 `869F2324D4F5BE5F83D92E45CB8BCDC593793E87577AEF79CFF6CD10C478B86B`). Website candidate: `artifacts/AstatRadon-Website-0.5.0-r16-ctf-five-tiers-candidate.zip` (SHA-256 `5FE914734C4B6B3854DA006C4062C2FC458BCC525B76A6CED670B7FF9A68E34F`); its 12 package parts carry the Desktop archive with exact size and hash. Server preparation: `artifacts/AstatRadon-Server-Release-0.5.0-ctf-five-tiers-r16-preparation.zip` (SHA-256 `6535C1C3CCF6AC497FA82DB85C718C775A214B2C5CB028302F3E2CD44E58982A`).
- Production was not changed: the public API currently advertises 0.4.83 while the package feed is 0.5.0, and the Website must not expose new CTF submissions before the matching API is deployed. VPS capacity and release reconciliation remain open.

# 2026-12-05 · Startup manifest handles optional Server output

- `Build-StartupManifest.ps1` now skips an absent optional Server staging directory, while failing early with a clear message if required Desktop output is missing. Added `tests/Test-StartupManifest.ps1` for both cases.
- The targeted test passed, including expected rejection of missing Desktop output; `Build-Startup.ps1 -Inspect` then completed successfully. This is a local build-tool improvement and does not change Website source or production services.

# 2026-12-05 · Gateway retry after transient sign-in failures

- The Gateway now retains the entered password when sign-in fails due to a network error, timeout, HTTP 408, or HTTP 5xx, so the user can retry after temporary API errors such as the reported HTTP 502. It always clears the one-time TOTP code; rejected credentials and other failures still clear the password.
- Full Release solution build passed with 0 warnings and 0 errors; Desktop Smoke passed, including the new retry/secret-clearing guard. Rebuilt portable candidate `artifacts/AstatRadon-0.5.0-overhaul-20261205-r14-gateway-retry-win-x64.zip` (149,033,095 bytes; SHA-256 `1AE888A29AA2FDD7CC1766989A422A456928BC7CFBB4F25AB94214FEBCE975A1`). Refreshed paired Website candidate `artifacts/AstatRadon-Website-0.5.0-r14-gateway-retry-candidate.zip` (SHA-256 `6C13E19760368546C396835EB71C6A114637D10AF3B6A7502FA44785DC04C0A0`); its 12 parts reconstruct the Desktop archive with the exact size and hash.
- Website source did not change. Both artifacts are candidates only: production was not changed because its release catalog still advertises 0.4.83 while the candidate package is 0.5.0, and VPS disk space remains constrained.

# 2026-12-05 · Desktop security notification preference

- Added a persistent Desktop setting for the automatic 30-second refresh of the unread login counter. Disabling it stops background polling and clears the displayed count; users can still open and review login history manually. Failed preference saves restore the prior control state.
- Rebuilt the paired portable 0.5.0 Desktop candidate: `artifacts/AstatRadon-0.5.0-overhaul-20261205-r13-notifications-win-x64.zip` (149,025,816 bytes; SHA-256 `2C1573DD3EF3C24371AAAA4B485B5F9091D1F360C78BC0E4980380629658B5A6`). Refreshed the Website candidate at `artifacts/AstatRadon-Website-0.5.0-r13-notifications-candidate.zip` (SHA-256 `2778A108F891DFEB52D518330CBCFCA09B496BD76D360903787B55065DFE529D`); its 12 download chunks reconstruct the Desktop archive with the exact size and hash.
- Release build passed with 0 warnings and 0 errors; Desktop Smoke passed, as did all 18 Website regression scripts and syntax checks for 23 JavaScript files. The Website source did not change. Production homepage and Workspace returned HTTP 200, API health reported `ready`, and an empty login probe returned the expected 401. The screenshot's 502 was not reproducible; production was not changed because the release catalog and package metadata still disagree.
- Visually opened the packaged Gateway with `--gateway-only` at 1920×1080. The sign-in card and all fields fit; no credentials were entered. The local Gateway log records three login HTTP 502 responses at 2026-12-04 21:59 UTC, followed by HTTP 401 at 22:12 UTC, consistent with temporary upstream unavailability and subsequent recovery. Other Windows DPI scales remain unreviewed.

# 2026-12-05 · Email-account lifecycle integration coverage

- `Test-EmailLogin.ps1` now tests registration, unverified-login denial, invalid/valid/replayed email confirmation, sign-in/sign-out, password-recovery mail, invalid/valid/replayed reset, revocation of a pre-reset session, old-password denial, and new-password sign-in through a disposable Mailpit sink.
- `Run-LocalEmailIntegration.ps1` accepts an external test-services directory and cleans only the exact GUID-named account created by that run. It no longer deletes every account matching a broad `qa_%` SQL pattern.
- PowerShell parsing and the end-to-end local API/PostgreSQL/Mailpit flow passed on loopback. The disposable PostgreSQL cluster was stopped afterward; production was not used. No Website source changed in this update.

# 2026-12-05 · Проверка истечения сессий

- Расширен изолированный API integration suite: access-токен с истекшим сроком отклоняется (`401`), действующий refresh-токен продлевает такую сессию (`200`), новый access-токен работает (`200`), а истёкший refresh-токен отклоняется (`401`). Временные сессии удаляются до продолжения остальных проверок.
- Полный Community API/PostgreSQL suite завершился с кодом 0 на отдельной loopback-БД; тестовая БД остановлена. Production не использовался и не изменялся.

# 2026-12-05 · Desktop global search navigation · candidate r11

- Extended Desktop's shared search to include only navigation destinations currently visible to the signed-in account. Search results navigate directly to the section; server-hidden administration entries are excluded. Existing authorized community queries and local-note search remain available.
- Full Release solution build succeeded with 0 warnings and 0 errors. Desktop Smoke passed with the new visibility guard and all existing checks.
- Portable Desktop candidate: `artifacts/AstatRadon-0.5.0-overhaul-20261205-r11-win-x64.zip` · 149,022,394 bytes · SHA-256 `00D8DBF294F06B6610E8BA23EBE56BE4A7BF26D64E93A3F379AAB4BEE3AF17B6`. Packaged launcher `--inspect` exited 0; its report found all bundled components and HTTPS health available.
- Paired Website candidate: `artifacts/candidates/AstatRadon-Website-0.5.0-r12-global-search-candidate.zip` · SHA-256 `F4DAE60F64B66491890C2774871E078C107CE99F34DEBA5784CF8F789427C57B`; its 12 download parts reconstruct the Desktop archive with exact size and SHA-256. No website source changed in this step; the live site already carries the latest website update.
- Candidate only. Production download metadata remains behind the 0.4.83/0.5.0 catalog consistency gate; no release manifest, API, database or production user data was changed.
# 2026-12-05 · Desktop navigation taxonomy

- Reorganized the existing grouped Desktop navigation to match the overhaul specification: Identity moved under Account; Releases and GitHub moved under System; community and development sections now contain only their matching destinations. Role-gated administration is unchanged.
- Added a focused Desktop Smoke assertion for the group assignments; Desktop Smoke passed.
- Built Desktop candidate `artifacts/AstatRadon-0.5.0-overhaul-20261205-r8-win-x64.zip` (149,021,466 bytes; SHA-256 `5B945901983C24FE008DF2AFC964EAAD5578BEEA69D745FA8C1A2577D802CCE8`) and paired Website candidate `artifacts/AstatRadon-Website-0.5.0-overhaul-20261205-r8-nav1-candidate.zip` (148,471,257 bytes; SHA-256 `0D1E5AF8407EE94A73B346E36DD7AB40964DCA474F99AD7B99FAF41F244D7375`). All 12 website chunks reconstruct the Desktop archive with matching size and SHA-256; 23 JavaScript syntax checks and all 14 Website regression scripts passed.
- Candidates only; production remains on the existing fail-closed catalog gate while the API advertises 0.4.83.

# 2026-12-05 · TPM availability check

- Windows `Get-Tpm` reports `TpmPresent=False`; this machine cannot exercise the hardware-protected Device Trust path. The DPAPI software fallback remains covered by Desktop Smoke. No TPM settings or production services were changed.
- The production `Security__TotpEncryptionKey` provisioning and recovery gate remains open; this check did not inspect or disclose key material.

# 2026-12-05 · Production API availability recheck

- The sign-in screenshot showed an HTTP 502 from the API gateway. A fresh read-only check now returns HTTP 200 from the homepage, `/api/health` (`status: ready`), and `/releases`. An empty `{}` login-route probe without credentials returned HTTP 401, not 502; an authenticated sign-in was not attempted. The earlier 502 is not currently reproducible, and no production configuration was changed.
- The production release catalog still advertises `0.4.83 Beta`; the public 0.5.0 package remains gated until catalog metadata is reconciled.
- Rechecked the previously authorized cleanup targets on the VPS: all five exact staging directory names are absent, while the API, Nginx, and PostgreSQL services are active. No directories were removed.

# 2026-12-05 · Full isolated verification and Website candidate r12

- Full Release solution rebuild completed with 0 warnings and 0 errors. Desktop Smoke, ServerChecks, all 14 Website regression scripts, and syntax checks for all 23 packaged JavaScript files passed. The NuGet advisory scan found no vulnerable packages in the eight projects.
- The full Community API/PostgreSQL suite passed against a fresh loopback-only UTF-8 test cluster with local Mailpit. The suite verified 16 admin-read, 26 admin-write, and 20 private-account route guards, MFA and Device Trust lifecycle, role/capability boundaries, ownership isolation, community/support, progression, privacy, uploads, and rate limiting. Post-run fixture counts for test accounts, Dispatch entries, and custom roles were zero; the API, database, and Mailpit listeners were stopped.
- Website candidate `artifacts/AstatRadon-Website-0.5.0-overhaul-20261205-r12-candidate.zip` · 148,471,123 bytes · SHA-256 `35E5C4E5BDD3C494CDBC8F933851832920A14A75E73EB3C426BA1692AF91FC29`. Its 12 chunks reconstruct Desktop r7 exactly: 149,021,447 bytes, SHA-256 `C558C79B0E20E7D8D40ED2C8ADC280EF33721834AC5500736BCC3F8136F5BE2C`. This is a local candidate; production release metadata remains mismatched and gated.
- The isolated test database files remain at `A:\AstatRadon-artifacts\communityapi-isolated-20261205-0122` after the shell's recursive-cleanup safety gate rejected deletion. Its services are stopped; no production or personal database was used.
# 2026-12-05 · Production release catalog safety gate · site hotfix r11

- Published the homepage and Releases-page catalog checks to the main site. Downloads and local archive verification remain disabled unless API catalog and package metadata match by version, channel, size, and SHA-256.
- Published with an immutable site-release clone and atomic symlink switch. The prior active release and its SHA-256 recovery manifest still verify; API files, release metadata, database, and Nginx configuration were not changed.
- Live checks: homepage, Releases, their JavaScript/CSS, package manifest, release API, and API health return HTTP 200; Nginx, API, and PostgreSQL are active. An empty `{}` login request returns the expected HTTP 401; the screenshot's HTTP 502 was not reproducible during the check.
- Production metadata remains mismatched (`/releases` reports 0.4.83; `/download/release.json` reports 0.5.0), so the disabled download is the expected fail-closed state. All 14 Website regression scripts pass.
# 2026-12-05 · Website release catalog safety gate · candidate r10

- The homepage download button now starts disabled and requires a fresh match between `/releases` and `/download/release.json` by version, channel, archive size, and SHA-256; a failed check keeps it disabled. The Releases page applies the same checks to each listed release, enabling download and file verification only for a matching version. Status is accessible to screen readers.
- Added executable regression coverage for matching metadata, mismatched hashes, missing API versions, API outage, and the Releases download/verification gate; the homepage comparison is guarded for all four fields. All 14 Website regression scripts pass; all 23 packaged JavaScript files pass `node --check`; all 12 candidate chunks reconstruct Desktop r7 exactly (149,021,447 bytes, SHA-256 `C558C79B0E20E7D8D40ED2C8ADC280EF33721834AC5500736BCC3F8136F5BE2C`).
- Website candidate `artifacts/AstatRadon-Website-0.5.0-overhaul-20261205-r10-candidate.zip` · 148,471,072 bytes · SHA-256 `BCB2EA33A6D3F8DA791B9A61155AB1ADDE3CE771C1EFAFF127787D9AB71C27D4`. Production was not changed; API catalog and package metadata still need reconciliation before publication.

# 2026-12-05 · Verified Desktop release downloads · candidate r7

- Added progress, cancellation, collision-safe download names, and a download-folder shortcut to Desktop Releases. Parts stream to a temporary file and become a ZIP only after exact size and SHA-256 checks; unsafe paths, skipped parts, and redirects are rejected. The UI clearly keeps unsigned packages manual.
- Release solution build: 0 warnings/errors. Desktop Smoke, all 13 Website regression scripts, and 18 ServerChecks passed.
- Desktop: `artifacts/AstatRadon-0.5.0-overhaul-20261205-r7-win-x64.zip` · 149,021,447 bytes · SHA-256 `C558C79B0E20E7D8D40ED2C8ADC280EF33721834AC5500736BCC3F8136F5BE2C`. Website: `artifacts/AstatRadon-Website-0.5.0-overhaul-20261205-r7-candidate.zip` · SHA-256 `C9D3E3F53BAEF9D152FE5FD8528B572E6364B2963F167C1BCCAF58F4E7D31389`; 12 parts match the Desktop archive, 23 JavaScript files parse, and launcher inspection passed without changing session data.
- Production API catalog currently says `0.4.83 Beta`, while the Website download manifest says `0.5.0 Beta`. The client now warns when those differ. Production remains unchanged pending the client SSH key; publisher signing infrastructure is still absent, so automatic installation stays disabled.

# 2026-12-05 · Desktop toast accessibility · candidate r4

- Added a polite UI Automation live region and accessible name to the Desktop async-error toast. The message remains transient and non-modal while the status line retains its text.
- Release candidate build succeeded; Desktop Smoke, all 13 Website regression scripts, and ServerChecks passed.
- Desktop candidate: `artifacts/AstatRadon-0.5.0-overhaul-20261205-r4-win-x64.zip` · 149,012,129 bytes · SHA-256 `8814754716E014DAB811F72055ADC6B8D100663C48C016C1061C9AB937F58848`. Website candidate: `artifacts/AstatRadon-Website-0.5.0-overhaul-20261205-r4-candidate.zip` · SHA-256 `05A7E7EA12BAC912D96617097029BDB8EEAB92840FC8F9A10CD20E0B2C283CBD`; 12 chunks match the Desktop archive, 23 JavaScript files parse, and launcher `--inspect` exits 0 without changing local session data.
- Production unchanged. Homepage, Workspace, and API health currently return HTTP 200; an empty login request returns expected HTTP 401. The screenshot's 502 was not reproducible. Live publication remains pending client-key availability for PuTTY/Pageant.

## 2026-12-05 · Desktop transient action feedback · candidate r3

- Added a non-modal, six-second Desktop toast for asynchronous button failures while retaining the persistent status message. Added a smoke regression assertion.
- Release solution build: 0 warnings, 0 errors. Desktop Smoke passed.
- Portable archive `AstatRadon-0.5.0-overhaul-20261205-r3-win-x64.zip`: 149,012,117 bytes, SHA-256 `ACB9DB9FAD383EC2BFE2BE9E8BE9FC5EA3970A4905B7043CE7CFD94CC58A27B1`. Paired Website candidate `AstatRadon-Website-0.5.0-overhaul-20261205-r3-candidate.zip`: SHA-256 `4D2F52C4A56E4B6D8AC863BA4282A1FF8401D612371A7F5FF460A79FA089A248`; its 12 chunks match the Desktop archive exactly, all 23 JavaScript files parse, and packaged launcher `--inspect` exits 0 without creating an auth session.
- Production unchanged pending PuTTY/Pageant client-key availability.

## 2026-12-05 · Desktop theme tokens and paired candidate r2

- Consolidated repeated Desktop surface, text, accent, status, and border colors into named palette tokens, preserving the existing rendered values. Added a regression guard for shared token usage.
- Release solution build: 0 warnings, 0 errors. Desktop Smoke passed, including the new token guard.
- Refreshed portable Desktop archive: `AstatRadon-0.5.0-overhaul-20261205-r2-win-x64.zip`, 149,012,073 bytes, SHA-256 `3D5E5BAA1013646DC58338C4D0C83F5768402AEA1584D98168F78A816FB6DC1C`. Paired Website candidate: `AstatRadon-Website-0.5.0-overhaul-20261205-r2-candidate.zip`, SHA-256 `B9B35BA71B48B00F996B8A37DDF2DB2E916941626EE0C24A69DE0C0A9FD68F67`; 12 chunks match the Desktop archive exactly, all 23 JavaScript files parse, and packaged launcher `--inspect` exits 0 without creating an auth session.
- Production unchanged. Fingerprint-pinned SSH deployment remains pending a client key in PuTTY/Pageant.

## 2026-12-05 · Desktop action errors and paired 0.5.0 candidates

- Desktop asynchronous button failures now appear in the shared status line with a concise explanation instead of being silently swallowed. The new smoke assertion passes.
- Release solution build completed with 0 warnings and 0 errors; all 13 Website regression checks, ServerChecks, and Desktop Smoke passed.
- Built a self-contained portable Windows x64 Desktop candidate (149,011,488 bytes, SHA-256 `D7B04CD6797316BF52BD6AC41D7BB99C77AB7A952ED95C37DF781E9BD44444BE`) and paired Website candidate (`AstatRadon-Website-0.5.0-overhaul-20261205-r1-candidate.zip`, SHA-256 `4A8334078419051F14E224716A60DFF21F64C3D42AEEF9B7766F0A7356B24D36`). The 12 Website chunks reconstruct the Desktop archive exactly; 23 packaged JavaScript files pass syntax checks. The packaged launcher `--inspect` exits 0 without creating an auth session file.
- Public checks returned HTTP 200 for the homepage, Workspace, and API health. Production files and services were not changed; the pinned SSH attempt failed public-key authentication because no client key was available to PuTTY, so the candidates remain unpublished pending access and a fresh server capacity check.

## 2026-12-04 · Forum compact profile preview · 0.5.0 overhaul

- Web Forum author links now open an accessible compact profile dialog with visibility-filtered data from the public profile API, safe text rendering, permitted avatar/banner and selected achievements, plus a full-profile fallback. Modified-clicks keep normal link behavior.
- Added `tests/Website/test-forum-profile-preview.cjs`; all 13 Website regression checks passed, including profile preview, API outage messaging, and Russian localization.
- Website r19: `artifacts/AstatRadon-Website-0.5.0-r19-profile-preview-candidate.zip` · 148,459,724 bytes · SHA-256 `178277F8C80BD17F181F9C3F879F508FE49A6258B3418C0CA839202319EDD2B1`. Candidate only; production unchanged. Server preparation was not refreshed because the Linux API publish directory is unavailable in this checkout.

## 2026-12-04 · Синхронизация веб-версии Control Center · 0.5.0 overhaul

- Сохранена отдельная разметка веб-версии Control Center; её форма специальных наград теперь проверяет UUID, обработчик читает то же поле, показывает браузерную проверку и блокирует повторную отправку до ответа API.
- Проверка Website расширена на оба источника Control Center — API-served и веб-сайт. Все 12 регрессионных проверок прошли; обе версии JS проходят `node --check`.
- Website r18: `artifacts/AstatRadon-Website-0.5.0-overhaul-20261204-r18-candidate.zip` · 148,458,542 bytes · SHA-256 `6FF1E2E3FB2528672799A77A40A8B26D07040EB6DCBA45625B137B12524B0DB1`. Its 12 download chunks match Desktop r10e exactly.
- Server prep r19: `artifacts/AstatRadon-Server-Release-0.5.0-overhaul-20261204-r19-preparation.zip` · 208,228,599 bytes · SHA-256 `50DE08657F41ECEF2F0071A27299388CB905673D18AF18AA50B6C81013519F73`. All 466 API/site manifest entries match; the distinct Website and API Control Center pages are preserved; no PDB, environment, key, or database-dump files are present.
- Production unchanged. Homepage and download manifest return HTTP 200; API health returns HTTP 502; the release manifest route returns HTTP 404.

## 2026-12-04 · Исправлена выдача специальных достижений · 0.5.0 overhaul

- Исправлены несовпадающие имена поля формы и ожиданий обработчика в Control Center. Форма теперь запрашивает UUID аккаунта, соответствующий API-маршруту, проверяет его формат и блокирует повторную отправку до завершения запроса.
- Добавлены Website regression assertions для поля UUID и отправляемого API-маршрута. Изменены API-served Control Center и его копия в Website candidate, включая сжатые API-копии HTML/JS.
- Сборка `AstatRadon.sln` прошла без предупреждений и ошибок; Desktop Smoke, ServerChecks и все 12 Website regression checks прошли.
- Desktop r10e: `artifacts/AstatRadon-0.5.0-overhaul-20261204-r10e-win-x64.zip` · 149,011,451 bytes · SHA-256 `DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669`.
- Website r17: `artifacts/AstatRadon-Website-0.5.0-overhaul-20261204-r17-candidate.zip` · 148,457,310 bytes · SHA-256 `59FCAD987B34ADD27A6FA07C65D20383D86C1DFE705D1C623858E3046417341B`. All 12 download chunks reconstruct the Desktop archive with the declared size and SHA-256.
- Server prep r18: `artifacts/AstatRadon-Server-Release-0.5.0-overhaul-20261204-r18-preparation.zip` · 208,227,270 bytes · SHA-256 `72E4A1F2DA8625DD8234ED1BD70D52227EB1C9C078C9A5B1312ECAD3D55B8C8C`. All 466 API/site manifest entries match; 4 compressed Control Center assets are present; `secretsIncluded=false`; no PDB, environment, key, credential, or database-dump files were packaged.
- Local candidates only. Production was not changed; API health remains HTTP 502 and VPS storage is insufficient for staging this site package.

## 2026-12-04 · Responsive Desktop Arsenal categories · 0.5.0 overhaul

- Replaced the horizontally scrolling Arsenal category strip with a responsive wrapping panel. Category buttons choose their column count from the available width and wrap long Russian labels; the catalog no longer requires horizontal scrolling.
- Release solution build passed with 0 warnings and 0 errors. Desktop Smoke passed, including a source guard for responsive category layout. All 12 Website regression checks passed.
- Desktop r10e: `AstatRadon-0.5.0-overhaul-20261204-r10e-win-x64.zip` · 149,011,451 bytes · SHA-256 `DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669`.
- Website r16: `AstatRadon-Website-0.5.0-overhaul-20261204-r16-candidate.zip` · 148,458,428 bytes · SHA-256 `A5EBF3ED1079BDFADC7494381B6F435BA921F24191A024DD863468676477F1BE`. Its 12 chunks reconstruct the Desktop archive with an exact size and SHA-256 match.
- Server preparation r17: `AstatRadon-Server-Release-0.5.0-overhaul-20261204-r17-preparation.zip` · 208,167,165 bytes · SHA-256 `A93E605C94A304D735186CE2092862A80C7F574CDF06BC4834B9F2A6B4317A66`. All 459 API/site manifest entries match; no unexpected API/site entries, secret-like entries, or Desktop PDB files were found. `secretsIncluded=false`.
- Local candidates only. The public homepage and download manifest return HTTP 200, but `/api/health` is HTTP 502 and `/releases/desktop/release.json` is HTTP 404. Production was not changed; visual confirmation of this build remains pending.

## 2026-12-04 · Cross-client API outage messages · 0.5.0 overhaul

- Rebuilt the Linux x64 API from current source and prepared a matching server bundle with Desktop r6 and Website r9: `AstatRadon-Server-Release-0.5.0-overhaul-20261204-r8-preparation.zip` (208,155,449 bytes; SHA-256 `046CB22E37876EF5B713B32CA1F0E79E571F99AEBF4C8076F4FDDF07E58AB52A`). Verified all 389 API and 70 Website files, both embedded package hashes, and the absence of PDB/secret/key/environment/database-dump files. No production service or data changed.
- Localized the threat-map provider requirement/loading labels and clarified URLhaus/ThreatFox server-key requirements in Russian. Website candidate r9 SHA-256: `97B214BE1595113C4F2B1D69A75FEF27ACF3410F94FEF48820295847D6690D7C`; all nine website checks passed.
- Workspace, Control Center, Forum and Support now distinguish input validation from API/server availability failures for HTTP 400, 408 and 500/502/503/504. The API-served Workspace and Control Center variants use the same status wording as the website clients.
- Added `tests/Website/test-api-error-messages.cjs`; all six website/API-served clients passed its checks, and JavaScript syntax checks passed for all modified files. Production was not changed.
- Refreshed local Desktop r6 (SHA-256 `0839B7F85F4DD225F9104C44D754C03F1674E6D3FF96233630D314A7AD913C5B`) and Website r8 (SHA-256 `15BE004B8968F32E889F8BA51682E3BE566B52E135DD97EFD6885E69644E9D74`) candidates. All 12 website chunks reconstruct the Desktop archive with an exact size/hash match; its manifest has 543 entries, zero mismatches, and no PDB files. All nine Website regression scripts and Desktop Smoke passed. Production remains unchanged because `/api/health` is HTTP 502 and the VPS API is inactive with insufficient free disk space.

## 2026-12-04 · Honest Desktop API outage messages · 0.5.0 overhaul

- Replaced the generic invalid-input message for HTTP 500/502/503/504 responses with clear server-availability text; HTTP 408 now reports a server timeout, and HTTP 400 keeps a concise input-validation message.
- Added ServerChecks regression coverage for HTTP 500, 502, 503, and 504. The Release solution build passed with 0 warnings/errors and ServerChecks passed. Production website/API were not changed.

## 2026-12-04 · Forum vote ownership regression

- Extended the isolated Community API suite to verify a topic author cannot remove another account's helpful vote by sending a removal request for the shared topic. The API returned 204 and the original voter's view still showed one helpful vote. The complete suite passed on loopback API port `17049`, a fresh UTF-8 PostgreSQL cluster on `127.0.0.1:55437`, and disposable Mailpit; post-run fixture counts were zero and all test listeners were stopped. Production was not used.

## 2026-12-04 · Forum parent-resource authorization regression

- Extended the isolated Community API suite to attempt editing a reply through a different topic's URL using the same account. The API returned 404 and the reply under its real topic remained unchanged. The full suite passed against a fresh loopback-only UTF-8 PostgreSQL cluster (`127.0.0.1:55436`) and API test port `17048`; zero generated fixture accounts, Dispatch announcements, or custom roles remained afterward. API, PostgreSQL, and Mailpit test processes were stopped. Production was not used.

## 2026-12-04 · Cross-account session revocation regression

- Strengthened the isolated Community API suite to verify a denied attempt to revoke another account's session family leaves both accounts' session families unchanged. The full suite passed against a fresh loopback-only UTF-8 PostgreSQL cluster (`127.0.0.1:55435`) and API test port `17047`; fixture cleanup was verified, and the cluster was stopped. Production was not used.

## 2026-12-04 · Rebuilt 0.5.0 server preparation package

- Regenerated the Linux x64 self-contained API publish and server-preparation archive after the prior r2 package was found missing from the current artifact directory. New archive: `artifacts/AstatRadon-Server-Release-0.5.0-overhaul-20261204-r5-preparation.zip` · SHA-256 `FF191A68431C1B12FB602A7745027DA0557D1131465FCFD825B2B0C5EC3DFA11` · 208,152,484 bytes.
- Independently verified all 389 API and 70 Website manifest entries for path, size, and SHA-256; both embedded Desktop/Website package hashes match; no PDB, secret, key, environment, or database entries. Production was not contacted or changed.

## 2026-12-03 · Public achievement localization · 0.5.0 overhaul

- The public achievement catalog and profile now display Russian achievement titles and rarity labels. Public profiles also display localized role and rank names while preserving server/API values.
- Website syntax and behavior checks passed. This source update is a local candidate; no production site or API deployment was made.

## 2026-12-02 · Control Center controls and CISA KEV cache · 0.5.0 overhaul

- GitHub PR #26 merged as `59878cf6f01a237890a270a1d4720578867a1489`: the API candidate now retains one normalized CISA KEV catalog for 15 minutes and filters queries locally. ServerChecks covers normalization, query filtering, and ordering. The production API was not changed.
- GitHub PR #27 merged as `db1c4e111b883e6a6d5451131e1505f9654e85ad`: the Control Center styles dynamically-created form controls and keyboard focus rings consistently.
- GitHub PR #28 merged as `2504357d2aecde367c710598c3ad579045cae59b`: the same control styles are synchronized into the API's packaged `wwwroot` copy for the next server candidate. Production API was not deployed.
- Published only `/control/control.css` at `/srv/astatradon/releases/site-20261202-control-css-r1/root`; SHA-256 `D33578DDB048F49944AD63DEC44F36829D7508481A46768C2EE5531CFD70CD99`. Recovery copy: `/srv/astatradon/backups/site-control-css-20261202-r1`; rollback target `/srv/astatradon/releases/site-20261202-demo-hotfix-r1/root`.
- HTTPS returned 200 for `/`, `/workspace/`, `/control/`, `/control/control.css`, `/health`, and `/api/health`. The served CSS hash matches the candidate. Existing homepage and Control Center HTML hashes match the preceding release. No API binary, database, environment, or Nginx changes were made.

## 2026-12-02 · Homepage demo browser compatibility · 0.5.0 overhaul

- Reproduced a production browser error in `/demo.js`: the top-level `const location` collided with the browser's built-in `window.location`, preventing the interactive homepage preview from initializing. Renamed the binding to `demoLocation`; verified the preview rendered without JavaScript errors on the local candidate.
- Merged GitHub PR #24 as `d4ef37694f4e4e88f2eedb9d1de7987734248f9c`.
- Published the static fix at `/srv/astatradon/releases/site-20261202-demo-hotfix-r1/root`; only `demo.js` differs from the preceding immutable release. SHA-256: `CB3749EF7744F768832CB91BC2515F6958EF26D949041C4B06D8A382963E4F9B`. Recovery snapshot: `/root/astatradon/backups/site-demo-hotfix-20261201T224815Z`; all captured files and the PostgreSQL dump passed checksum verification.
- Post-deploy HTTPS checks returned 200 for `/`, `/demo.js`, `/health`, `/workspace/`, and `/control/`. The public `/demo.js` hash matches the staged file. The API binary, environment, Nginx, and database were not changed. Browser automation timed out during the final live-browser recheck; production bytes and HTTP checks were verified independently.

## 2026-12-01 · Workspace certificate intelligence compatibility · 0.5.0 overhaul

- Live production certificate API currently rejects POST with HTTP 405 while its same-origin GET route responds (invalid-domain probe: HTTP 400). The Workspace now retries only certificate lookup through same-origin GET after POST 405; other operations and errors are unchanged.
- GitHub PR #23 was merged to main as `d1ee6c47879e7d350327ada328f5387d4321414a`. It restores the corrupted main-branch `website/tools/tools.js`, restores the missing Workspace certificate catalog handler, and applies the bounded compatibility fallback. `Test-IntelRouting.cjs`, JavaScript syntax checks, and `git diff --check` passed.
- Site candidate `AstatRadon-Website-0.5.0-cert405-r1-candidate.zip`: 148,449,765 bytes; SHA-256 `9A19F3EEB4322EEEC50271FE3061601A60D1CCCEEE8AC6326B5EAF53BC514653`. Its 12 release chunks match the Desktop archive in size and hash.
- Release verification also passed: `dotnet build AstatRadon.sln -c Release --no-restore` (0 warnings/errors), Desktop smoke suite, and ServerChecks (TOTP protection/role policy/authentication failure paths). Candidate only; production was not changed. Deployment remains gated on locating the SSH private-key file, checking candidate-wide live API compatibility, and taking a fresh recovery snapshot.
## 2026-12-01 · External intelligence test resilience · 0.5.0 overhaul

- The isolated Community API integration suite no longer treats a temporary upstream 429/502/503/504 as an application regression. It validates response contracts when public intelligence providers return 200 and clearly reports provider outages as degraded checks; it never substitutes fixture data. The full suite then passed with RIPE IP, RIPE ASN and RDAP live responses, and a post-run query confirmed zero generated test accounts and zero fixture announcements remain.
- Updated the GitHub implementation PR with this regression-harness change.

## 2026-12-01 · External email confirmation script · 0.5.0 overhaul

- Moved the email confirmation JavaScript out of the `/confirm` HTML into same-origin `/confirm.js`, avoiding the production CSP inline-script exception. Added API packaging and integration guards; the new checks passed within the isolated API suite. The suite later stopped at a public RIPEstat ASN request after HTTP 504, so the complete integration rerun is incomplete.
- Refreshed the public static site at `/srv/astatradon/releases/site-20261201-confirm-r1/root`. Candidate ZIP SHA-256 `ACBC24CB50D8D1E251A59FDAB91552404F416E0E1695F2F7ED25BE3FE69A70FF`; all 70 files were verified against a per-file manifest before the atomic switch. Root-only recovery snapshot: `/srv/astatradon/backups/site-deploy-20261201-confirm-r1`. Public `/confirm.js`, release manifest, and API health returned 200/ready. Production API binary, environment, Nginx, and PostgreSQL were not changed.

## 2026-12-01 · Email confirmation CSP compatibility · 0.5.0 overhaul

- Reviewed the live `/confirm` HTML after deploying strict CSP and found its single inline email-confirmation script. Added only the exact SHA-256 script hash to the static/API CSP; arbitrary inline scripts remain blocked. Live script hash matches CSP, headless Chrome rendered `/confirm` without a CSP violation, Nginx configuration test/reload passed, and the confirmation route plus nine representative public/API routes returned 200. No account data, API binary, secrets, or database were changed.
## 2026-12-01 · Production static-site security headers · 0.5.0 overhaul

- Read-only review found static pages were not covered by the API security middleware. Updated the active TLS virtual host to send HSTS (one year), `nosniff`, frame denial, `no-referrer`, a restrictive Permissions Policy and CSP for static responses. The CSP permits same-origin connections and blob workers used by the local regex tool. Nginx configuration test passed and was reloaded; homepage and Workspace return 200 with all six headers, and `/api/health` remains ready. API, environment, database, TLS certificate configuration and static assets were unchanged. Root-only rollback copy: `/root/astatradon-nginx-pre-security-headers-d2f3c398f05a.conf`.
- GitHub default branch updated with this production security review and changelog entry.
## 2026-12-01 · Desktop owner-settings localization · 0.5.0 Beta candidate

- Localized the four owner-only prompts for editing support email, GitHub URL, official site URL, and platform name. Forum-report closure now writes a Russian audit reason. Added a smoke regression check for the owner contact prompts.
- Release build completed with 0 warnings and 0 errors; Desktop smoke suite passed. Portable archive: `artifacts/AstatRadon-0.5.0-win-x64-localization-r1.zip`, 149,006,415 bytes, SHA-256 `421B6D6092C665A8A38FACCEF9DC39447DFCBB81DA735DAAA8216ED3EDE3EBC7`; no PDB files. Website candidate: 69 files, SHA-256 `AA9A88EF027B5ADB366B660951CF4BCC6869C00FD99E8E232D4F7F7A3A773ECC`; its 12 download parts reconstruct the Desktop archive size and match its hash.
- Published at `/srv/astatradon/releases/site-20261201-localization-r1/root`; the root-only rollback record is `/srv/astatradon/backups/site-deploy-20261201-localization-r1`, previous target r13. A first staging switch exposed directory permissions that blocked Nginx reads; it was rolled back immediately, permissions were corrected before reactivation, and public HTTPS checks then returned 200 for core pages, API health, and all 12 parts. API, Nginx configuration, environment, and PostgreSQL were not changed.

## 2026-12-01 · API suite rerun and fixture cleanup · 0.5.0 overhaul

- Re-ran the complete isolated Community API integration suite after the r13 refresh; it exited 0 against loopback PostgreSQL and the isolated API port. A post-run query confirmed zero generated test accounts and zero Dispatch fixture announcements remain. Production was not used.
- GitHub PR #20 merged as `1485da13b935bd734db0dce99e0bf93a3284c0a0`. Production MFA key provisioning/backup, TPM hardware validation (TPM unavailable on this host), remaining audit coverage, and 0.5.0 release acceptance remain open.

## 2026-12-01 · API ownership regression coverage · Device Trust boundary · 0.5.0 Beta candidate

- Added and passed a cross-account Device Trust revoke check: the non-owner receives 404 even with a valid password, and the device remains active in the actual owner's inventory. The full isolated API suite passed; production was not used.

## 2026-12-01 · API ownership regression coverage · Dispatch read state · 0.5.0 Beta candidate

- Added and passed a two-account Dispatch read-state test: one account marks a fixture announcement read while the other still sees it as unread. Fixed suite cleanup to remove its fixture announcement before deleting its generated accounts. Full API suite passed; post-run checks found no `nexustest_`/`nexusother_` accounts or fixture announcements. Production was not used.

## 2026-12-01 · API ownership regression coverage · notification isolation · 0.5.0 Beta candidate

- Added and passed cross-account support-notification and login-history read-state checks. A second account cannot read another user's notification or login event; denied attempts leave the event unread, and the owner can mark it read. Full isolated API integration suite passed; production was not used.

## 2026-12-01 · API ownership regression coverage · 0.5.0 Beta candidate

- Added and passed isolated API regression cases for cross-account Nexus message edit/delete denial and per-account forum subscription isolation. Raised the general request limit in the test harness so the expanded full suite can finish while retaining the separate authentication throttle check. Production was not used.
- GitHub PR #9 was merged as `19b45a08024c62fc88a834ff6f4ef54be2c64da5`.

## 2026-12-01 · Gateway usability update · 0.5.0 Beta candidate

- Desktop sign-in, registration, and password recovery were reviewed visually in the packaged app. Added password show/hide controls to sign-in and both registration password fields, plus a local strength hint aligned with the existing 8–256 character server policy. No credentials were entered during the UI review.
- Startup Release build completed with 0 warnings and 0 errors. Rebuilt portable Windows x64 archive: 98,612,339 bytes, 550 entries, zero PDB files; SHA-256 `05C246746719BBC5A722FA5A021B5994D3D34A2F06EAD0C9B313B3BF4D918303`.
- Refreshed the Website candidate to serve the rebuilt Desktop archive in 8 chunks; Website ZIP SHA-256 `644194819A3B199DF44A08346309FCA03D1355AAF84BA9CCF885B1C68F2B862F`. Deployed to `/srv/astatradon/releases/site-20261201-gateway-pass-ui-r1/root`; manifest and reconstructed Desktop archive hashes match. Homepage, Workspace, Control Center and all eight parts returned HTTPS 200; API health returned `ready`. API, Nginx configuration, environment and PostgreSQL were not changed.
- GitHub PR #5 was merged as `5eb4fd95ede8e8f6257ed357433804d41f5c3bbc`, carrying the Gateway controls and current candidate checksums.

## 2026-12-01 · Website Beta candidate published · 0.5.0 local candidate

- Published the prepared static site candidate to `/srv/astatradon/releases/site-20261201-overhaul-pdbclean-r1`; the website now advertises the 0.5.0 Beta Desktop archive with its 12 verified download chunks. Candidate website ZIP SHA-256 `207E8976804E31DB12E087D3791A688567EFF6382B4451546A9C4676D0756CE3`; Desktop ZIP SHA-256 `68A9D29E5E654062CB7CE48E2F273A160327AB235BCB53B9D738E9B56CFB30DA`.
- Before switching, the exact active site, Nginx vhost, API target/unit were captured in root-only `/root/astatradon-site-update-20261201-pdbclean`; backup hashes verified. The website ZIP and all 12 reconstructed Desktop chunks were verified before activation.
- The first upload to VPS `/tmp` filled its tmpfs and triggered OOM kills, including Nginx. The incomplete upload was removed, the ZIP was transferred to the disk-backed release directory, `nginx -t` passed, and Nginx was restarted. External HTTPS now returns 200 for `/`, `/workspace/`, `/control/`, `/download/release.json`, and `/api/health`; all 12 chunk URLs return 200. API remains `api-20261130-0483g`; no API, Nginx configuration, environment, or database release was applied. Broad account UI acceptance remains open.
- GitHub PR #3 merged as `58bf9623bd3fd6270e0b6c9613ad2b03abfb8eb0`, adding the PDB exclusion/archive guard and candidate checksums to the main repository.
- Refreshed the API+Website preparation bundle with the publication and recovery note in its guide: SHA-256 `DB71BDAF2EAE56A6CA9930290F9973E3BDD8197896D1054AE89F7C9A79D623E1` (130 entries, zero PDB files; staging only).

## 2026-12-01 · Portable package symbol cleanup · 0.5.0 local candidate

- The Windows portable packager now excludes PDB files from the Desktop, launcher, and diagnostic probe payloads, then inspects the finished ZIP and fails if any symbol file remains. Source/build symbols are kept for local debugging.
- Smoke suite passed after adding a source guard for package symbol exclusion. Rebuilt the self-contained candidate: 778 ZIP entries, zero `.pdb` files, SHA-256 `68A9D29E5E654062CB7CE48E2F273A160327AB235BCB53B9D738E9B56CFB30DA`.
- Refreshed the Website candidate to serve that archive in 12 chunks: SHA-256 `207E8976804E31DB12E087D3791A688567EFF6382B4451546A9C4676D0756CE3`.
- Refreshed the server preparation package from the current site candidate and release guide: SHA-256 `DB71BDAF2EAE56A6CA9930290F9973E3BDD8197896D1054AE89F7C9A79D623E1`. The 130-entry archive contains no PDB files; it remains staging only and production API/database were not modified.

## 2026-12-01 · Server package with profile image decoder · 0.5.0 local work

- Added SkiaSharp 4.158.0 image decoding and runtime-specific native assets. The Windows integration suite passed PNG, JPEG, and WebP profile upload, visibility, malformed input, and dimension-limit cases; the Linux x64 API publish includes its matching native library.
- Prepared a separately labelled server archive `artifacts/AstatRadon-Server-Release-0.5.0-imgdecode2-preparation.zip`: SHA-256 `5ACCF0B8DDD189AFED5B476D7046FE7D92832E8F96F84238D054E78B187FA505`.
- Extracted and verified all 37 API and 67 site manifest entries (108 files total), confirmed the embedded guide names this candidate, and found no PDBs or secret-looking files. Previous preparation archives were preserved; no production service or data was changed.

## Локальный кандидат 0.5.0 · 2026-12-01 · build66

- Изолированная Community API suite прошла на loopback PostgreSQL, включая тесты запрета чужого ответа/вложения, привязки attachment к ticket и отсутствия изменений после отклонённых записей.
- Исправлен режим Startup `--inspect`/`--gateway-only`: диагностический запуск больше не удаляет legacy `session.dat`; обычный интерактивный запуск по-прежнему очищает старую сессию и требует новый вход.
- `dotnet run --project tests/AstatRadon.Smoke -c Release` прошёл все проверки; `dotnet build AstatRadon.sln -c Release --no-restore` завершился с 0 предупреждений и 0 ошибок.
- Упакованный build66 / launcher r12 Gateway проверен визуально в режиме `--gateway-only`; `session.dat` отсутствовал до и после проверки. `--inspect` завершился с кодом 0 и не создал файл сессии.
- Self-contained Windows x64 ZIP, build66 / launcher `overhaul-20261201-r12`: SHA-256 `99A6D12D4C0C1B58333E395B779EE0BEBF6A8CB6E14FEC544B5F8E40FBF9EF23`.
- Website candidate с обновлёнными 12 частями Desktop ZIP: SHA-256 `09B144B694085BC08EEE61AB8CEDEFAFC01F9DA0D77A0B8B3D01E894BDF5E57D`.
- Server preparation ZIP пересобран с build66 Desktop/site и обновлённым Deployment Guide: SHA-256 `F7D47A4CEA7C2AE03FB59C9C858F8515FF0980B3EBDBD40057EC7895F20330C4`. Production не изменён.

## Исторический локальный кандидат 0.5.0 · 2026-12-01 · build65 (заменён build66)

- Интеграционная матрица авторизации покрывает 42 административных маршрута (401 без сессии; 403 для Member) и все 20 недоступных анонимно маршрутов `/account/*` (401); контроль полноты сверяет матрицу с объявлениями маршрутов в исходниках.
- Server preparation ZIP пересобран после обновления Deployment Guide: `artifacts/AstatRadon-Server-Release-0.5.0-preparation.zip`, SHA-256 `482FC071CDF4C9D84BBD03EA5AD10C9289C010ECEAEBCDA9C659DDE202DD43F6`. Архив содержит 107 файлов, руководство и manifest; PDB и секретов нет.
- Desktop: подпись навигации Nexus и начальные причины модерации переведены на русский; внутренний ключ маршрута и отправляемые значения API не изменены. Smoke-проверки проходят.
- Self-contained Windows x64 ZIP, build65 / launcher `overhaul-20261201-r11`: SHA-256 `06C5C2FD8437290C70F38DA3B9C8DF0AF8C6803E659C34C4D060EC15E2B3B1F1`.
- Website candidate с обновлёнными 12 частями Desktop ZIP: SHA-256 `85F1F0555338D7F9185C6480E6D9450C3B61D24D17B129EE90178050EF80432A`.
- Server preparation ZIP пересобран из Linux x64 API publish и этого Website candidate: SHA-256 `482FC071CDF4C9D84BBD03EA5AD10C9289C010ECEAEBCDA9C659DDE202DD43F6`. Проверены манифест, руководство, отсутствие PDB и секретов. Production не изменён.

## Локальный кандидат 0.5.0 · 2026-12-01 · overhaul-r11

- В «Настройки → Конфиденциальность» добавлено управление локальной историей Arsenal. При отключении список названий недавних инструментов очищается; введённые данные и результаты не сохраняются.
- Self-contained Windows x64 ZIP: 787 файлов, SHA-256 `A8764A7454015A044FDBB98D276F9AE41C2A520CD66F8A31649FC4398E97AA9E`. Проверка launcher `--inspect` прошла; Server DLL в пакет не входит.
- Website candidate: `artifacts/AstatRadon-Website-0.5.0-candidate.zip`, SHA-256 `143E34D8EF0F044351F98362BE5AEBF592528D72DF95DB73608255894BC892D1`. Academy/CTF have Russian labels; localization regression scans static labels on all 14 entry pages. Workspace Evidence Vault encrypts/decrypts local files in authenticated AES-GCM `.arve` containers; Workspace logout also revokes the backend refresh session. The packager changes only isolated candidate staging.
- API отклоняет известные запросы больше 3 МиБ как структурированную ошибку `payload_too_large` с HTTP 413. Последний полный интеграционный запуск прошёл 255 проверок на loopback-only PostgreSQL test service (порт 55432): все 16 административных GET- и 26 изменяющих маршрутов вернули 401 без сессии и 403 для роли Member; 20 пользовательских `/account/*` маршрутов вернули 401 без сессии.
- Server preparation: `artifacts/AstatRadon-Server-Release-0.5.0-preparation.zip`, SHA-256 `17D191D5A96E7B0D9E7EECF6ED9F4DE566EEC12A0BBCD0564A6C038C02173662`; archive includes the release guide and was checked for secrets and debug symbols.
- Workspace regression checks cover server-side refresh-session revocation on logout and clearing both client credentials. Evidence Vault checks pass encryption/decryption round trip, wrong password, ciphertext tampering, filename privacy, and catalog wiring. The passphrase and files are not posted to the server or persisted by the tool.
- Entity Manager, Timeline Builder, and Link Graph now use a separate browser-local investigation store. Entity search/edit/delete, explicit relation editing and SVG zoomable graph, chronological event editing, JSON backup export, and add-only merge import are implemented. The graph makes no inferred causal claims; tests cover persistence, validation, cascade behavior, and preservation of existing same-ID records.
- Это локальные кандидаты, не production-релиз. Полный аудит, принятие критериев и production-секреты остаются открытыми; production не изменён.

## Выпуск 0.4.83 · 2026-11-30 · опубликован

- Новая WinUI x64-сборка установлена в `Desktop\AstatRadon-0.4.83`; ярлык `AstatRadon.lnk` перенаправлен на неё. Автоматическое закрепление на панели задач Windows недоступно из shell-сеанса.
- Сайт и API развернуты на `astatradon.online`: сайт `site-20261130-0483g`, API `api-20261130-0483g`. `nginx -t`, systemd, health, download manifest, публичная запись релиза, DNS lookup и маршрут входа проверены после переключения.
- На production применена additive-миграция; новая запись 0.4.83 опубликована в Release Catalog, действие записано в Audit Log.
- Резервная копия и SHA-256 проверены: `/srv/astatradon/backups/release-20261130T091357Z`.
- Интеграционные сценарии API прошли на отдельной PostgreSQL базе; email-регистрация, код, login, refresh/logout прошли с локальным Mailpit.
- Windows x64 ZIP SHA-256: `A72B9FB8793C73123C723607A438A697E0E44B5818A154962025CECEB905DD4B`; сайт SHA-256: `34C193800CFC16C3A0F0416E14C60819A0BF71F3CBE47F33D310BCB0902F0027`; server ZIP SHA-256: `33D348320B2762EE20534CD720EBCA80BDA5F71B70D688AAD8EA5A1200976F32`.
- GitHub `AstatRadon/AstatRadon`: release commit `3048d654065a844fcecfd7a1f7b93f2717c727bf`, README `77e8c66c5ae76003b7074f172b5da2dc9b695241`, changelog `9693c1e49e6c48ea0728edffa78cfdfd0adecb27`.
- Осталась физическая UI-проверка владельцем; в конце чата указан краткий список.
## Локальный кандидат 0.4.82 · 2026-11-30

- Запросы DNS, RIPE IP/ASN и RDAP из Desktop, Website Tools и браузерного Workspace переведены на JSON POST без значений поиска в URL. Backend ограничивает тело поиска 4 КиБ, сохраняет проверку и кеш; GET оставлен для старых клиентов. Встроенный `/auth/` и `/account/` route candidate остаётся только в локальной подготовке.
- Desktop/API SHA-256: `FC66C7F8440089D0D59E01058B404058BD054FF395DD3960FE3105AC5827066D`.
- Website SHA-256: `F583C93679B9A102581479E64A2B960658554E04BDEFBA8BA7CA8FC24D5C2A73`.
- Server preparation ZIP SHA-256: `65DD1A36DE260C127928605CA341CB04CD82286D1E851EC7C5A635D1728B558E`.
- Сборки завершены, функциональные проверки не выполнялись. Ярлык указывает на 0.4.82; закрепление на панели задач требует ручного действия. Production не изменён.
## Локальный кандидат 0.4.81 · 2026-11-30

- В нативном ASTAT Arsenal выбранная категория теперь отображается заданным цветовым акцентом; при выборе инструмента показывается описание назначения, источника и ограничений. Существующие поиск, избранное, недавние, статусы и проверки разрешений сохранены.
- Desktop/API SHA-256: `9B3C820AC65376D509BC9F4B1ADD9EFD5AC4AA09180C7C81217E11CD5787F285`.
- Website SHA-256: `4E9B1136945159750A86000667507562129882AC33F5CC9D57BBF9243C52AB0E`.
- Server preparation ZIP SHA-256: `8063BEEFCDF9274B6259C43DE7388281C4C407EFC3B5FA6B51875F74BCEB9DE3`.
- Сборка и упаковка завершены. Ярлык указывает на 0.4.81; закрепление на панели задач требует ручного действия Windows. Функциональные проверки не запускались, production не изменён.
## Локальный кандидат 0.4.80 · 2026-11-30

- Общий DNS API поддерживает A, AAAA, CNAME, MX, NS и TXT; типы проверяются по allowlist, ограничены шестью значениями и включены в ключ кеша. Desktop, Website Tools и Workspace запрашивают один и тот же набор записей.
- Desktop/API SHA-256: `0DCC3F78963FDB5EAAA1EC14577EA24839FAF2A776981CA21E39BA3C4CF1E155`.
- Website SHA-256: `ABA0EFA1227743602FDD474A817F1A6594A51215AC11C9A8B0285A502E363EAA`.
- Server preparation ZIP SHA-256: `A129E94169FCFD9A43429E94BE0A48BDF29A0894F23600C2811A5EA50AF6ADFC`.
- Сборка и упаковка завершены. Ярлык обновлён; закрепление на панели задач требует ручного действия Windows. Проверки функций не запускались; production не изменён, release gates открыты.
## Локальный кандидат 0.4.79 · 2026-11-30

- Desktop и Website переведены на единые backend-маршруты для DNS, RIPEstat IP/ASN и доменного RDAP. Запросы валидируются, кешируются; применяется общий серверный лимит запросов. Доменные записи RDAP берутся из IANA bootstrap, персональные контактные поля не возвращаются. Nginx-кандидат направляет auth/account/settings и health-маршруты в API, что устраняет обнаруженный пробел маршрутизации для входа при установке этого фрагмента.
- Desktop/API SHA-256: `05A7CC0429491A5BA41F685E7D72450D8FB2AC473C5085D07F0AF68FBF07052E`.
- Website SHA-256: `456D0EF4C196E52332340B0C91C5D82D7893E443F5246C16106C436DB46EAD80`.
- Server preparation ZIP SHA-256: `9418617EB53800790ACC4AB2265A1918428E8701E6164205E573249CC0180E99`.
- Desktop shortcut обновлён; закрепление на панели задач осталось ручным действием Windows. Сборка прошла; функциональные проверки не запускались. Production не изменялся. Изолированная интеграционная проверка и согласование перед публикацией остаются обязательными.
# Changelog

## 2026-12-01 · Profile image dimension validation · 0.5.0 local work

- Server-side avatar and banner checks now parse PNG, JPEG, and WebP dimension headers and reject dimensions above 4096 px per side or 8,388,608 total pixels, limiting oversized decode allocations while retaining the existing byte caps.
- Server-side SkiaSharp decoding now rejects malformed images before profile storage. Native assets are selected by runtime identifier (Win32 for local Windows builds, Linux x64 for the server candidate) to avoid shipping unrelated platform binaries.
- Isolated API coverage passed for PNG/JPEG/WebP decoding, valid avatar/banner persistence and public rendering, hidden image privacy with owner access, malformed-image rejection, and rejection of an oversized PNG dimension declaration. Server Release build and Linux x64 publish completed with 0 warnings and 0 errors; the server package has no vulnerable dependencies in the current NuGet advisory source. No production service or data was changed.

## 2026-11-30 · Role catalog and custom RBAC API · 0.5.0 local work

- PostgreSQL now stores built-in and custom role metadata, explicit permissions, assignment policy, and a durable change history. The existing account role restriction is replaced with a validated foreign key after the catalog is seeded, preserving current role assignments.
- Added protected custom-role create, edit, assignment, delete, and history flows. Privileges are limited to the acting administrator's permissions; Owner-only platform powers remain unavailable to custom roles. Assigned roles cannot be deleted, and priority can only be reduced during edits.
- Account capabilities, server administration, community moderation, channel policy, and support staff access now use explicit server permissions instead of granting administrative actions from role priority alone.
- Connected the Desktop Roles & Permissions page to the server catalog for custom role create/edit/delete, permission selection, assignment, and history review.
- Release build: 0 warnings, 0 errors. The isolated PostgreSQL/API integration suite passed, including custom role permission, hierarchy, and history checks. No production database or deployment was changed.

## 2026-11-30 · Uniform Website password generation · 0.4.78 local only

- Website Arsenal now uses rejection sampling so every symbol in the password alphabet has equal selection probability. Length must be an integer from 8 to 128; blank input defaults to 32.
- Desktop/API archive SHA-256 `F4FB69FD3F19BD6756DF69812723FE0F32B9E21845A46E9D0583F3873652B843`; Website candidate SHA-256 `9F58E298851636C1826A9401458778EE690EB30F7CB0CFC9DE61AE3C0226EE1F`; server-preparation ZIP SHA-256 `591F98D49DECEDA8C03770B6EC8285609C682D5B582F01A719E9A4E2E3A47BC1`.
- Portable build and deployment preparation completed. Shortcut targets 0.4.78; Windows taskbar pin remains manual. No functional tests/runtime checks or production update.

## 2026-11-30 · Base64 Encoder/Decoder · 0.4.77 local only

- Website Arsenal Base64 tool now has explicit encode/decode modes. UTF-8 decoding is strict; text and decoded content are limited to 1 MiB, with a 2 MiB encoded-input ceiling. Processing stays in the browser.
- Desktop/API archive SHA-256 `0119299E21193B1C103010BCEF29EFD40D514310D6A2F74526FB77AE3A647673`; Website candidate SHA-256 `E03F8586964D18038C841BD50945D27B3FDE5E09B8EA6A7F6BB341A34D3698C6`; server-preparation ZIP SHA-256 `28AADF7B01CB60926151AFF8BF0ABBBF8274940E9039E8D7823A123802E88738`.
- Portable build and deployment preparation completed. Shortcut targets 0.4.77; taskbar pin remains manual. No functional tests/runtime checks or production update.

## Superseded · 0.4.75 launcher packaging

- Do not publish the 0.4.75 archive: it used the previously compiled launcher, so the Gateway source change was absent from that ZIP. The corrected launcher and package are in 0.4.76 below. Earlier generated artifacts are retained for traceability.

## 2026-11-30 · Native Gateway routing · 0.4.76 local only

- Removed the Gateway button that opened Community in an external browser. Nexus, Dispatch and Arsenal remain available through native WinUI navigation. The package includes a launcher compiled from the updated Startup source.
- Desktop/API archive SHA-256 `6A116FE39EF6EA9274AD9557A30A6F9C743C24E0844FD48F02201AD566BBC901`; Website candidate SHA-256 `5F66F706BECDFF854BF00F6D010DFF00B1C4DA908D8B1226A48419EE6EDAE43E`; server-preparation ZIP SHA-256 `71EA160B2E92FA229E10B5890E6787A86B60B581C3B89936F3D5F177587A1FC3`.
- Portable build, site package and server-preparation bundle completed. Desktop shortcut targets 0.4.76; Windows did not expose the taskbar pin action, so pinning remains manual. No functional tests/runtime verification or production update.

## 2026-11-30 · Website EXIF Inspector · 0.4.74-exif

- Browser Arsenal now parses common JPEG EXIF fields locally, with a 20 MiB input limit and malformed-offset bounds checks. It reports only whether a GPS block exists; coordinates are never extracted or displayed, and the image is not uploaded.
- Website candidate archive: `artifacts/AstatRadon-Website-0.4.74-exif-candidate.zip` (SHA-256 `30D0800DC6C5D8D2D00ABC1CDFA53DCD5EFB618ADAD16CE5DCE638B944C9B735`). Existing Desktop release metadata/download remain at 0.4.74.
- Source mirrored to the server's static workspace directory. No tests/runtime checks or production update.

### Follow-up · Metadata Inspector integration · 0.4.74-exif2

- The general browser Metadata Inspector now includes the local JPEG EXIF summary as well as file metadata. Non-JPEG files retain the existing file metadata output.
- Superseding website candidate: `artifacts/AstatRadon-Website-0.4.74-exif2-candidate.zip` (SHA-256 `1F50596DA35F36BA98DA3C0122ABE91716E027BFD41E35A338CE0D4C647BD021`). The earlier `exif` archive is retained as a prior candidate.

### Follow-up · Isolated Regex Tester · 0.4.74-regex

- Browser Regex Tester now runs in a disposable Web Worker, caps expressions at 256 characters and input at 100,000 characters, returns at most 100 matches and terminates work after 500 ms.
- Website candidate archive: `artifacts/AstatRadon-Website-0.4.74-regex-candidate.zip` (SHA-256 `B60A30FD64750F18369B70E62648733B772873CC4C3E05B2C42DC8D10D235BC9`).
- No tests/runtime checks or production update.

## 2026-11-30 · Scheduled maintenance visibility · 0.4.63 local only

- Public System Status now separates future, unresolved `Maintenance` records from the recent incident journal and sorts planned work by start time. Owner Control Center labels upcoming items, explains how to schedule them, and provides an audited cancellation action using the existing endpoint/schema.
- Desktop/API archive SHA-256 `EE7EA7CCF782F34B4782FB6DB356EE5B3694D16F18EDC95F90BC9AD60C5E2E59`; Website candidate SHA-256 `A205C2BA193F33C05C79DA92868733AA263557DD002297906E83BF2A4B45A386`; final server-preparation ZIP SHA-256 `D104BB4DC44F6554868604E4A79F20126314876CADA6AEFC69F6E02C2E74B48B`.
- Build and packaging completed. No tests, screen or runtime verification; production unchanged. Desktop shortcut targets 0.4.63; taskbar pin requires manual Windows UI action.

## 2026-11-30 · Consistent public-address filtering · 0.4.62 local only

- Native Desktop public lookups and RDAP now require global-unicast IPv6 addresses, reject IPv6 scope IDs and special ranges (`2001::/23`, Teredo, benchmarking, ORCHID, 6to4 and `3fff::/20`), and reject the IPv4 `192.88.99.0/24` special-purpose range.
- Desktop/API archive SHA-256 `BA49707331072501C9040C5BC627D940913F17AAB9850B84056A5B074FCFCA8D`; Website candidate SHA-256 `C2309DBBA8A8A1D879B3B9A537710E8E4BDC444581753220CF43E87264BF549C`; server-preparation ZIP SHA-256 `23F6F47F54645B65CFAAD77936ACAF7AA4E8443AF7E977D7FC63E8024A2DD67A`.
- Candidate builds completed. No tests, screen or runtime lookups; production remains unchanged. Desktop shortcut targets 0.4.62; Windows taskbar pin requires a manual UI action.

## 2026-11-30 · Global IPv6 special-range filtering · 0.4.61 local only

- Website RIPEstat IP Intelligence now parses IPv6 literals and rejects non-global, documentation, benchmarking, Teredo, 6to4 and reserved special-purpose ranges before sending the query. Backend RDAP lookup also rejects the IANA documentation prefix `3fff::/20`.
- Desktop/API archive SHA-256 `4DA6BCADB387856ECC648C404954A522CABB75A456D070E4F210DB94D07E2F47`; Website candidate SHA-256 `B4770F8130C231A39E2B7884477E57EF3AE7F65C653F4CDED0BA1F90FA7F6829`; server-preparation ZIP SHA-256 `FDE11E46C38FAF03D2CDFCCF89EC7C18A54DCAB3B8A59D60B272594A0CF04F6B`.
- Builds and local packages completed. No tests, screen, runtime calls or production changes. Desktop shortcut now points to 0.4.61; taskbar pin still requires manual Windows UI action.

## 2026-11-30 · RDAP hardening and release candidate · 0.4.60 local only

- Tightened the IANA RDAP bootstrap and redirect validation: HTTPS URLs with credentials, query strings or fragments are rejected; redirects must remain on bootstrap-listed HTTPS hosts and cannot contain userinfo.
- Rebuilt the WinUI Desktop/API package, Website candidate and server-preparation bundle from the current source. Desktop/API archive SHA-256 `F549877F1F0F1FFAC82879D17D2BF4709173ABF7002DD7CBE199593E5B4D9235`; Website candidate SHA-256 `701C1A0CD50B476D41E0D23115C0306CF2705E425CD71F29B5F78DAD60C9F8EC`; final server-preparation ZIP SHA-256 `855912C26B5BE8A53F5CA086447BEE1E8979500E2BEB467AC75A3CA39BCFA30D`.
- Desktop/API publish and all three packaging steps completed. No tests, UI or runtime/API verification were run; production was not contacted or changed. Desktop shortcut now points at the 0.4.60 launcher; Windows did not expose the taskbar pin action, so the existing pin could not be updated without manual UI interaction.

## 2026-11-29 · Consent-based RDAP registration-country map · 0.4.59 local candidate

- Added `POST /intel/registration-country`: public IPv4/IPv6 literals only, IANA bootstrap selection, HTTPS RDAP host allow-listing, bounded responses, rate limiting and 12-hour cache. Response returns only the address, valid country code and RDAP source URL; contact details are not exposed.
- The Website sends an IP only after the user checks a visible consent box. Natural Earth maps the RDAP registration country to a country label point. The UI states that this is the range's registry country, not a precise server or threat-actor location. Unavailable or unmappable data produces no marker.
- Desktop/API archive SHA-256: `607929F17181BAEBB41338CD6D5E406F57BD7E3DC165E9249375A56F6FF3B0C1`.
- Website candidate SHA-256: `BC8368DF160715DF84E5322E7FD6B4292DE9522D5316E3F30ED98B86D39AA76E`.
- Server preparation ZIP SHA-256: `5773F29573BBA717063E577B387122D04243871EAD867C5107A3BCC855D3686F`.
- Desktop/API compilation and candidate packaging succeeded. Automated tests, browser screen and production deployment were not performed; API runtime, RDAP interoperability and user consent flow remain unverified.

## 2026-11-29 · Intelligence World Map · 0.4.58 local candidate

- Added a built-in Natural Earth country-outline layer, responsive zoom controls, and a keyboard-accessible marker/detail interface to the public Intelligence page. Markers require validated coordinates and an HTTPS geodata reference from a provider response.
- Existing CISA KEV, NIST NVD, URLhaus and ThreatFox feed responses currently provide no geolocation metadata; the page clearly reports that no points are available instead of fabricating locations. All map details explicitly refer to infrastructure, never threat actors.
- Added a dependency-free Node.js shapefile-to-SVG generator and credited Natural Earth Admin-0 Countries 1:110m v5.1.1 (public domain).
- Desktop/API archive SHA-256: `7393F78A38FF614DAAB6846659744C367CAE7FE1C3EFEFE44FDBDB90C7B5D82E`.
- Website candidate SHA-256: `1AEB51472083D6BBB8E6C55958D648DCED705AEA4979230BAADB41B34332F090`.
- Server preparation ZIP SHA-256: `2241F2F9C1C6699D58B3A4666EC2036B1F1FA559C0D24B6B6492C02985B6DCBA`.
- Desktop/API publish and packaging completed. Tests, browser screen, database migration and production deployment were not performed; production is unchanged.

## 2026-11-29 · Interactive homepage workspace demo · 0.4.57

- Replaced the static homepage workspace mock with interactive previews for Workspace, Arsenal, Investigations, Nexus, Dispatch, Identity and Academy. Sample cards are labeled as demo examples. Arsenal runs JSON formatting, SHA-256, Base64 and URL parsing locally in the browser; input is capped and no data is sent or stored.
- Desktop/API archive SHA-256 `906AB624A8EDC15E3072653769F1DDD2A59FD98636A8F43C3D7891795C85DC72`; Website candidate SHA-256 `A0A59202B21944C88BF2C51D9883C746927AB5BEC030675CA10975C6FA70D26D`; server-preparation ZIP SHA-256 `85D60A191F9CC0C763ED96A2F405BA3FAC927F0B01F9AB3A3C45379BAA608D50`.
- Desktop and taskbar shortcuts target 0.4.57. Release build completed; no tests/screens were run. Production remains unchanged.

## 2026-11-29 · Unique SVG Achievement badges · 0.4.56

- Replaced the shared initials badge art in the Website Achievements catalog with individual SVG marks for all ten server catalog codes: trace, network, code, shield, ghost, early access, bug, investigation, veteran, and founder. Hexagon silhouette, rarity color, accessible SVG labels and the authoritative server catalog remain in place.
- Desktop/API archive SHA-256 `F7BD1ADA0A6F59DFAA7E1C934861778BD9B5FAE57C33682AA7FF1E41C45D89B8`; Website candidate SHA-256 `C1FC6893EA3FF9F64DD01BC6C1ABC72C1FB88A19F565C4FF77ABB0F1409888B2`; server-preparation ZIP SHA-256 `D65C678D8E0C5AC6764CEBD9F1D717F51B7CEEED9E237D2BF0F70950B9061149`.
- Desktop and taskbar shortcuts target 0.4.56. Build completed; tests/screens were not run. Production remains unchanged.

## 2026-11-29 · Native Identity profile editor · 0.4.55

- Replaced sequential profile prompts and comma-separated privacy input with one scrollable native Identity editor. Profile data uses labeled fields; visibility is controlled per field with explicit switches. Username and ASTAT ID are displayed as immutable account identifiers. Updates continue through the existing privacy-aware profile API.
- Desktop/API archive SHA-256 `C203ABBABEF172B910E6981D5E121713AF59C89B3FF64B981561FE0C4CF4E5F9`; Website candidate SHA-256 `141226BAE79D7BE119EE8F9A5CA317F156E4E168EEE58625F17F9FBDE4DAD9D5`; server-preparation ZIP SHA-256 `859FC7A36CB8B57EDA85FFE331E2487D9800DBA5B6F7BE4003E2715809A10252`.
- Desktop and taskbar shortcuts target 0.4.55. Build completed; tests/screens were not run. Production remains unchanged.

## 2026-11-29 · Native Forum participant profiles · 0.4.54

- In native Forum topic cards and discussion replies, author names are now interactive and open the shared ASTAT Identity card. The 15-digit ASTAT ID remains visible beside each author, using the existing privacy-aware profile endpoint.
- Desktop/API archive SHA-256 `53C45450F6E496ADEB2F5849429BE84C3675A2C0C3E8CFDD9D9D27D529C2406C`; Website candidate SHA-256 `76487DB2728F9FC9BAAC41EF93F977F0823CB9E42AEC9A9D51B440D293ED8EE8`; server-preparation ZIP SHA-256 `11DE26F95ED004D93A2C5582AEF6EC988A41A9BDF3C154E9C7150EC4F5A0E651`.
- Desktop shortcut and existing taskbar pin target 0.4.54. Release candidates built; tests/screens were not run. Read-only VPS layout and backup caveats are in `docs/PRODUCTION_RELEASE_0.4.54.md`; production remains unchanged.

## 2026-11-29 · Website release integrity check · 0.4.53

- Website Releases now lets users select a downloaded package and verify the published size and SHA-256 locally in the browser. Files are never uploaded. The UI explains that matching a catalog hash verifies integrity against that catalog but does not authenticate the publisher. Files over 256 MiB are directed to Desktop verification to avoid large browser memory allocations.
- Desktop/API archive SHA-256 `D95C93742D49458DF6E461A7C92CF293E7A699EFD18BF05C63BFFEB678C8AC66`; Website candidate SHA-256 `816951522AEC0A1636D288C07B05C1AD030D2142804983A01128276220B41479`.
- Server preparation bundle SHA-256 `BA99EDB81FDF1DF91407851A034E80D24A0DFB6B4DE4A731FDF6BCC809BB69A3`; it includes a version-specific rollback guide and per-file manifests.
- A read-only SSH snapshot confirmed the current live API/site symlink layout and active services; the observed targets and the unverified state of historical backups are documented in `docs/PRODUCTION_RELEASE_0.4.53.md`. No server files were changed.
- Desktop shortcut and existing taskbar pin now target 0.4.53. Both release candidates were built; no tests or screen review were run. Production remains unchanged.

## 2026-11-29 · Desktop release integrity check · 0.4.52

- Native Releases now lets a user select a downloaded artifact and compares its byte size (when published) and SHA-256 against the existing release catalog. Hash comparison is fixed-time; mismatches and unreadable files are reported. The UI explains that a catalog hash confirms integrity only and does not replace a publisher signature; automatic installation stays disabled.
- Portable Desktop/API archive: `artifacts/AstatRadon-0.4.52-win-x64.zip`, SHA-256 `60570EB5AF1D3EA858E6CCB6A813FE1B4C9EE72273083CB7C0C95CB1E3D23ED5`. Desktop shortcut and existing taskbar pin target build62 in the 0.4.52 package.
- Release build completed. Tests and screen review were not run per instruction; production remains unchanged.

## 2026-11-29 · Nexus history and reconnect · 0.4.31

- Native Desktop live polling now preserves history loaded with the older-messages control, merges server updates by ID, pauses while search results are shown and increases retry delay up to 30 seconds after failures. The shared message feed uses chronological ordering for stable ID-based pagination. Desktop SHA-256 8C1672993C6FEBE4724E08C863C15F7568EA155A52B2FF99F537F592998AE677; Website candidate SHA-256 AA910B80C9EB4C855C2E5164AD3879384FF2EE9B94D4E7AFE8F0B883F3A9F4A5. Build succeeded; tests/screen review not run; production unchanged.

## 2026-11-29 · System Status health and history · 0.4.30

- Added safe server-side checks for account/session schema, Community schema, database connectivity and SMTP connect/authenticate. The API records five-minute sampled states for 30 days in an additive table; the public status page renders measured states and a per-day sample history without treating missing samples as uptime. Added health routes to the proposed Nginx config. Built API/Desktop and website candidates; production unchanged and tests were not run.

## 2026-11-29 · Native Identity media removal · 0.4.29

- Added Owner-of-profile avatar and banner removal controls to WinUI Identity. The confirmation dialog precedes an update through the existing profile endpoint, preserving the other media and privacy settings. Desktop SHA-256 D4CBA41C3F48BD53AAF97F790C4E5312E180EC833BF25475E18A133BA77FBB09; Website candidate SHA-256 117C8F74B6ECEF1B16CD6136EFB6A5458485B844385135B0CB82AC0D5B81AC10. Shortcut/taskbar pin target build62.
- Release build succeeded. Tests/screen review not run; production unchanged.

## 2026-11-29 · Web profile upload limit · 0.4.28

- Set the web banner file limit to 1 MB to account for base64 expansion within the existing server limit (1.4 MB encoded). This matches Desktop's cap and prevents uploads accepted by the picker but rejected by the API. Updated website candidate SHA-256 5DBCAD35E5C5D0626392FA1347A1E96CFC49404E7A064F0D7EF29000D6712074. No tests or screen review; production unchanged.

## 2026-11-29 · Profile image removal · 0.4.28 website candidate

- Community Identity now supports clearing either the avatar or banner through the existing profile endpoint; leaving both controls off preserves current media. Candidate rebuilt; SHA-256 5DBCAD35E5C5D0626392FA1347A1E96CFC49404E7A064F0D7EF29000D6712074. No tests or screen review; production unchanged.

## 2026-11-29 · API address normalization · 0.4.28

- API address entered in Settings and the saved setting both normalize the official host's legacy /api suffix to the live root route. HTTP 404 now gives an actionable endpoint message. Desktop SHA-256: 15A303E52C90280CDD5CA2B6D5CA21452F9203D17F3BDC62D71459F73383F78A; Website candidate SHA-256: 5DBCAD35E5C5D0626392FA1347A1E96CFC49404E7A064F0D7EF29000D6712074. Shortcut/taskbar pin target build62.
- Release builds succeeded; tests/screen review not run; production unchanged.


## 2026-11-29 · API route recovery · 0.4.27

- The saved official API endpoint ending in /api is normalized to the domain root on startup so existing account sessions use the current /auth/... routes. HTTP 404 errors now identify the missing route/address issue. Desktop ZIP SHA-256: C4CAE6227FBB69727904CE9DB90164CDBF8CDAF94AE4D2437EA9AD5C3BD6527E. Website candidate SHA-256: 4FBE79BC475CF97F659FAEA7ED18DA8CB7F11E41F511B831B68FD9826D35376E. Shortcut and existing taskbar pin target build62.
- Build succeeded. No tests/screen review; production unchanged.


## 2026-11-29 · Community Identity banner · 0.4.26 Website candidate

- Added banner upload and editing to the existing web Identity form, honoring the server's 1.4 MB image cap and existing visibility controls. The workspace preview displays a privacy-filtered public banner. Website candidate SHA-256: 8AF023240E1BB4521402001CFEDC57D98FBED31368FB33BE5A9538E50C559481.
- No tests or screen review per current direction. Production unchanged.

## 2026-11-29 · Forensics catalog alignment · 0.4.26 draft

- Added a dedicated local File Inspector entry under Digital Forensics and mapped Log Analyzer to the bounded local log reader. Existing local file processing is reused; file contents stay on device.
- Fixed the homepage feed loader so an empty Roadmap no longer skips the separate live Intelligence Map source status. Built Desktop `artifacts/AstatRadon-0.4.26-win-x64.zip` (SHA-256 `346833E7FF7986E11BB68B8A1A2CE3C9777F71C86A2CBD867B5D2EF9F7730C24`) and Website candidate `artifacts/AstatRadon-Website-0.4.26-candidate.zip` (SHA-256 `7D3B9EBAAD70714E8F4D283E6C34E0E6CD5B2857017125990AE27BFF4085462D`). Shortcut and taskbar pin target build62. Release build succeeded; tests and screen review not run; production unchanged.

## 2026-11-29 · RIPEstat ASN lookup · 0.4.25 draft

- Replaced the misleading Desktop ASN Lookup alias with a real AS-number query to RIPEstat AS Overview; added the same function to the browser Arsenal. Results disclose registry holder/announcement observations and avoid interpreting them as IP ownership or geolocation. This endpoint is documented by [RIPE NCC](https://stat.ripe.net/docs/data-api/api-endpoints/as-overview).
- Built Desktop `artifacts/AstatRadon-0.4.25-win-x64.zip` (SHA-256 `63AC158EDA6104F3CB7C6F53B63C294FCCE9E2AAE307E3E0EFBA0F0AAA35F4DA`) and Website candidate `artifacts/AstatRadon-Website-0.4.25-candidate.zip` (SHA-256 `7DEC2E2106A8486626B3FB1672DB93C49A33F1418DC668C288ABD1FCA88260BD`). Shortcut and taskbar pin target build61. Build succeeded; no tests/screen review; production unchanged.

## 2026-11-29 · Native user moderation · 0.4.24 draft

- WinUI Moderation now searches the shared user directory and presents server-backed role and account state, warning/suspend/block/mute controls, unblocking and session revocation. Role assignment is shown to Owner/Admin; all authorization remains enforced by the existing API.
- Built Desktop `artifacts/AstatRadon-0.4.24-win-x64.zip` (SHA-256 `FB58CAFC08A6066D6539CEB2844ADFF8C4E035E37FE204A5EA875BEBCDB92590`) and Website candidate `artifacts/AstatRadon-Website-0.4.24-candidate.zip` (SHA-256 `3930CE1081326C1C7470E06D0C481EF34CFAB9BAF13D255C68824C44EF1763CE`). Desktop shortcut and existing taskbar pin target build60. Release build succeeded; no tests or screen review; production unchanged.

## 2026-11-29 · Role-aware Nexus search · 0.4.23 draft

- Nexus search now applies the active role filter on the server and returns the same role/avatar/ownership/pin/reply fields used by native message cards. The website Community source now provides all eight requested filters and applies the same filter while searching. The homepage footer loads actual public platform contacts from `/platform/settings` and links documentation. Desktop build59 succeeded: `artifacts/AstatRadon-0.4.23-win-x64.zip` SHA-256 `3F4E8557CBFB2C49194B52D055B1071BDD2920C1EF5F353487F1D4F9CE3A13D2`; website candidate `artifacts/AstatRadon-Website-0.4.23-candidate.zip` SHA-256 `8FC577E299BDE6DA20818FD771CB97FEC13A7E828CCADB3119749D7036F9E2DE`. Shortcut and taskbar pin target build59. Tests and screen review were not run; production unchanged.

## 2026-11-29 · System Status and release controls · 0.4.22 draft

- Added Owner-only Control Center incident publishing and resolution backed by the existing public Status API. Added authenticated release inventory and withdrawal; Roadmap removal and release withdrawal both write to Audit Logs.
- Built Desktop `artifacts/AstatRadon-0.4.22-win-x64.zip` (SHA-256 `B0F30DC40AC4695AB4FC9E7592162A151EA70DAE83E2ADB2371F3793C40AAB0A`) and Website candidate `artifacts/AstatRadon-Website-0.4.22-candidate.zip` (SHA-256 `62CAA404BB7EF346C4D9D56C18AC09B812F0C390E85C4BAC329F97FC214B9BE5`). Support attachments now download through the authenticated endpoint. Shortcut and existing taskbar pin target build58. Build completed; tests and screen review were not run; production unchanged.

## 2026-11-29 · Support notifications and Control Center administration · 0.4.21 draft

- Added additive account-scoped ticket notifications, triggered by new requests, replies/attachments, and ticket status changes; Desktop Support and Website Support surface unread notifications from the shared backend.
- Expanded the existing Control Center source with support triage/replies, Owner Academy progression lookup, audited manual achievements, release publishing, and audited Roadmap management. Existing server authorization remains authoritative.
- Built Desktop `artifacts/AstatRadon-0.4.21-win-x64.zip` (SHA-256 `5F9D67C9DA854510B21929B4A09EA3A3CC02E5A851AEBE9E4DD3EA418ABEB897`) and Website candidate `artifacts/AstatRadon-Website-0.4.21-candidate.zip` (SHA-256 `13EB9493296613DFE7CE0D53639BD35CC985FD15A374B59461EFE64D91CC0462`). Desktop shortcut and existing taskbar pin now target build57. Build completed. No tests or screen review were run; no production deployment was made.

## 2026-11-29 · Moderation report resolution UI · 0.4.19 draft

- Promoted the existing Control Center asset set from the preserved deployment tree into tracked website source, without changing `dist/`. The candidate now renders chat and Forum reports together, supports closing each with a moderator decision, refreshes the queue and reports audit visibility. Built Desktop `artifacts/AstatRadon-0.4.19-win-x64.zip` (SHA-256 `E45097327EA05B4C85E379564395F2B4FD9D13A1A30FE82106D68A878447B47F`) and Website candidate `artifacts/AstatRadon-Website-0.4.19-candidate.zip` (SHA-256 `F120B027B860AA73A228B2208F1267BE0965A70574ECA2FAAFDEBDA4370DE438`). Shortcut/taskbar pin target build55. Release build completed; no tests or screen review; production unchanged.
## 2026-11-29 · Chat report resolution · 0.4.18 draft

- Added additive fields to preserve chat-report resolution state and moderator decision. Moderator/Admin/Owner can resolve an open chat report with a reason; the API uses the existing role hierarchy, stores resolver/time/decision, and writes the resolution to Audit Logs. Desktop moderation now includes a close action; the queue omits resolved reports. Built Desktop `artifacts/AstatRadon-0.4.18-win-x64.zip` (SHA-256 `35FDE24EADE0A4C0CE9FEDF28E7F25BCA5812FA838F655E99A40450E15FA6C63`) and Website candidate `artifacts/AstatRadon-Website-0.4.18-candidate.zip` (SHA-256 `77E4E385F6C695AC9EBAEEC612D765438679E478F92671E29F87052C464A69F0`). Shortcut/taskbar pin target build54. Build succeeded; no tests or screen review; production unchanged.
## 2026-11-29 · XP award integrity · 0.4.17 draft

- Forum contribution XP rejects self-votes; only distinct helpful votes from confirmed, non-deleted, non-blocked, non-suspended accounts count. The author account is locked while enforcing a five-award daily cap across concurrent topics. XP event insertion and balance update are transactional. Built Desktop `artifacts/AstatRadon-0.4.17-win-x64.zip` (SHA-256 `D15DC90F768731F001D6DA00EA9705FAAFB2A00DA68EED374D1221A6C31DD488`) and Website candidate `artifacts/AstatRadon-Website-0.4.17-candidate.zip` (SHA-256 `3C13B2F0FA147D8CBF7EE9FC9E754BE445DDB500F54B1EFCDCEF2924E5C0284A`). Shortcut and taskbar pin point to build53. Build succeeded; tests and screen review were not run; production is unchanged.

## 2026-11-29 · Confirmed Forum contribution XP · 0.4.16 draft

- Forum topics award 25 XP once three distinct confirmed accounts find a topic helpful. Self-votes do not count; a unique XP ledger event prevents repeats; no more than five such awards are given per account per 24 hours. Packaged Desktop `artifacts/AstatRadon-0.4.16-win-x64.zip` (SHA-256 `4B4717C5F87754A7A201DE6704EE88DB697C49329EED934F6424A61A68B9F9DC`) and Website candidate `artifacts/AstatRadon-Website-0.4.16-candidate.zip` (SHA-256 `49174F89CDF15A75684168715CB73EF7662020221A817476608ADCEAEA7EA5DC`). Build succeeded; tests and screen review were not run; production is unchanged.

## 2026-11-29 · Public Source Verification in Desktop · 0.4.15 draft

- Added one-request HTTPS source review for public hosts: the destination IP is validated and pinned after DNS resolution, redirects are disabled, response content is not read, and certificate/header metadata is reported. Explicit authorization and request pacing are required. Packaged Desktop `artifacts/AstatRadon-0.4.15-win-x64.zip` (SHA-256 `EA9A55C7935331FD28314E1C734B17EE2AFF639FA1320D9CAFFEBECFC48A1D41`) and Website candidate `artifacts/AstatRadon-Website-0.4.15-candidate.zip` (SHA-256 `11B89D84A8310E1CCAD99DFEDDBCA44709F7B37AB3D50382AD932ABE963F629D`). Build succeeded; tests and screen review were not run; production is unchanged.

## 2026-11-29 · Public Profile Research in Desktop · 0.4.14 draft

- Added exact-username lookup through the existing privacy-filtered public profile endpoint. No account enumeration or profile changes are exposed. Packaged Desktop `artifacts/AstatRadon-0.4.14-win-x64.zip` (SHA-256 `700A6395F8E81F180FEECC01DBB7B99D9E4528E97307E64D5C767DEE2B26D934`) and Website candidate `artifacts/AstatRadon-Website-0.4.14-candidate.zip` (SHA-256 `755DD9DA102BCCAFAF41A96119724CDCA813A3DE08F25A9550B3DF5D9C9E7F9B`). Build succeeded; tests and screen review were not run; production is unchanged.

## 2026-11-29 · Local Windows Security Audit · 0.4.13 draft

- Added a read-only local Defender and Windows Firewall status audit using a fixed hidden PowerShell command, capped at 10 seconds and 16 KiB of output. It reports unavailable OS providers rather than assuming a secure state. Packaged Desktop `artifacts/AstatRadon-0.4.13-win-x64.zip` (SHA-256 `C3FCC358DE252DA4D569DFCA61D15D718A94C6E239BACE1218141DC0A010ED4B`) and Website candidate `artifacts/AstatRadon-Website-0.4.13-candidate.zip` (SHA-256 `5D3F7005371F863B6D9B9F8B741CEA6B846A6153FEB84FBCDF4DF21EF596FADA`). Build succeeded; tests and screen review were not run; production is unchanged.
## 2026-11-29 · Native + Website Intelligence feeds · 0.4.6 draft

- Added local-first browser tools for DNS over HTTPS (Cloudflare), public IP routing/ASN intelligence (RIPEstat), privacy-filtered RDAP domain lookup, best-effort fixed-host Certificate Transparency search (DNS names only), and NIST NVD CVE search through a fixed-host backend proxy.
- Added a separate Intelligence Map feed combining NIST NVD and official CISA KEV, with source and severity filters, bounded search, cache/status indicators, and no inferred geolocation.
- Added native WinUI RDAP, crt.sh Certificate Transparency, and CISA KEV lookups; personal contact fields are excluded and CT output is restricted to DNS names matching the queried domain.
- Case Manager and Research Notes now route to the existing local SQLite-backed Investigations workspace from Arsenal.
- Public profiles display server-earned achievements with distinct SVG hex badges and rarity colors.
- Public NVD, CISA, crt.sh and RDAP responses now have hard streaming byte limits even when upstream omits Content-Length. Added a local Evidence Vault that preserves a bounded file copy and records its SHA-256 in existing local case storage, with a verifier that compares saved copies against those recorded hashes and restricts reads to the vault directory. Added an offline Link Graph, a manually dated Timeline Builder, and a local Entity Manager over existing investigation notes; these do not transmit notes or infer event time. Added bounded four-probe Ping, IPv4 traceroute (20-hop maximum), and an explicit-port TCP audit with a per-run authorization confirmation and bounded concurrency to native Network Security. Added Windows Credential Locker fields for local URLhaus/ThreatFox Auth-Keys and native IOC queries against both official APIs; API keys never enter website/account storage. Added scoped HTTP header inspection, TLS certificate review and a combined HTTPS configuration audit using the existing two-line authorized-host boundary. Gateway now opens without the app side panels, migrates the legacy `astatradon.control` API address to `astatradon.online` while preserving other local settings and shows an animated constellation with a saved reduced-motion setting. Added a Plans view that reports the absence of a backend billing catalog without inventing prices or suggesting unsupported payment flows. Prepared the 0.4.6 portable (`747FB0CA9725041C9CDEB0622DFDD0112A1AC1C46921496C6D1F939ADC58F3FA`) and website (`D7CCCC638C9CD00F5F35CA2E8E0FB958118211B34FDC40ECC7E0EAC5E4B5F8FC`) candidates locally; the existing Desktop and taskbar shortcuts point to build40. No tests or UI checks were run. Production remains untouched.

## 2026-11-29 · Isolated CTF challenges · 0.3.9 draft

- Added three simulation-only challenges (Easy/Medium/Hard) using RFC example IPs and embedded text artifacts, with server-verified answers and one-time awards of 100/250/500 XP.
- Added additive CTF completion storage, account progression sync and XP ledger events. Duplicate submissions do not award XP again. Both native WinUI and Website Academy offer the same challenge JSON and submit through the existing account backend.
- Updated the isolated PostgreSQL API integration script to cover wrong answers, all difficulty awards, duplication, Rank boundary, account history and privacy. It was not run for this implementation.
- Built `artifacts/AstatRadon-0.3.9-win-x64.zip`, SHA-256 `6A60903901FCE82936A97C306667908B8EB86497A51DE23AE680C4676C15D55D`; Desktop and existing taskbar shortcuts target the launcher.
- No production site, API or database change. New CTF/XP routes and schema are available only after the backend migration/release.

## 2026-11-29 · Rank and XP ledger · 0.3.8 draft

- Unified the shared Academy Rank scale: 100 XP per level, Recruit through Legend ranks, and 25 XP lesson + 50 XP verified quiz awards. Course award and completion remain transactional/idempotent.
- Added additive XP event ledger, authenticated account history, and privacy-aware authenticated leaderboard. A one-time migration adjusts historical course XP to the new scale and backfills ledger rows without removing course completions or badges.
- Website Academy and native Desktop show rank, level, leaderboard and XP history using the shared PostgreSQL API. Public profiles expose rank only when the user permits achievement visibility.
- Built Windows x64 package `artifacts/AstatRadon-0.3.8-win-x64.zip`; SHA-256 `D130F73B47C8D4E0CF0E86AA226A9D0B2A6D9CF823AA377B509DEB17CA34D176`. Desktop and existing taskbar shortcuts point to 0.3.8.
- Build succeeded with existing recovered-source warnings. Integration suite was not run for this change. Production site/API/database remain unchanged; the new routes and additive migration must be deployed before live Rank sync works.

## 2026-11-29 · NVD CVE lookup · 0.3.6 draft

- Added on-demand CVE ID and keyword lookup through the official NIST NVD CVE API; displays up to eight records with source links. Requests are HTTPS-only, time-bounded, and include no account/session data.
- Built the self-contained Windows x64 draft. Desktop shortcut and existing taskbar pin target 0.3.6. ZIP SHA-256: `961CE60114B60954D000A7DC423A803D872D2624A9D0A91A4DDD02CE6804F6D1`.
- Production site, API and database remain unchanged.

## 2026-11-29 · Native Web and EXIF utilities · 0.3.5 draft

- Added local URL parsing (query values hidden), pasted HTTP security-header review, and Set-Cookie flag analysis (cookie value hidden); these tools make no network requests.
- Added local JPEG EXIF reader for common camera/date/orientation fields and file-size/offset validation. GPS coordinates are withheld; the presence of GPS metadata is reported.
- Built the self-contained Windows x64 draft. Desktop and existing taskbar shortcuts now point to 0.3.5. ZIP SHA-256: `9D25DAF25DF1B8D524FB3A553E4C0D4A66AE327273F7E715DBF15B47B4603139`.
- Production site, API and database remain unchanged.

## 2026-11-29 · Native Arsenal local operations · 0.3.4 draft

- Enabled local DNS resolution, system inventory, process list, bounded regex, Unix/ISO timestamp conversion, file metadata, file signature inspection, and SHA-256 evidence hashing in WinUI Arsenal.
- File analysis is capped at 100 MiB; regex input is bounded and times out after 250 ms. External intelligence sources remain clearly unavailable until actually integrated.
- Built the self-contained Windows x64 draft. Desktop and existing taskbar shortcuts now point to the 0.3.4 launcher. ZIP SHA-256: `2083BB5E0ECA7A8679AFEF7780434B61412A1CD68864643688ADC31F7FB55DAF`.
- Production website, API and database remain unchanged.

## 2026-11-29 · Status incident history · 0.3.3 draft

- Added shared public incident/maintenance history backed by PostgreSQL. Owner can publish and resolve incident records from the existing Control Center; each action enters Audit Logs.
- Public System Status now renders real active and recent incident entries. API permissions verified; integration suite: 57 checks pass.
- Production remains unchanged.

## 2026-11-29 · Safe public health check · 0.3.2 draft

- Added `/api/health` with a real PostgreSQL connectivity check and no build/environment details for the public System Status page.
- Isolated API suite: 55 checks pass; production remains unchanged.

## 2026-11-29 · Releases, Roadmap and Control Center · 0.3.1 draft

- Added shared PostgreSQL Release catalog and Owner-only publication/withdrawal; added Owner-managed Roadmap items and audit records.
- Expanded the existing HTTPS Control Center with Academy progress lookup, manual achievements, Support queue, Releases/Roadmap management, and Forum report triage.
- Public Roadmap and Releases pages use backend data and show truthful empty/error states. Release metadata includes a validated SHA-256 and HTTPS/download URL.
- Isolated PostgreSQL API suite: 54/54 pass. Website routes and JavaScript parsed. Production remains unchanged.

## 2026-11-29 · Shared Forum · 0.3.0 draft

- Added PostgreSQL backed Forum topics, replies, search, subscriptions, user reports and moderator actions with Audit Logs.
- Connected the same Forum to the website and native Desktop through the shared API.
- Added isolated PostgreSQL integration coverage (49/49 API checks pass); production remains unchanged.
- Added a browser-local Intelligence Map for user-supplied entities and evidence links.

## 2026-11-29 · Shared progression and support attachments · 0.2.9 draft

- Added server-backed Academy XP, levels, validated completion, achievements and achievement privacy, shared by website and Desktop.
- Added safe private text attachments to Support in the API, native app and website.
- Connected the Arsenal Password Generator to the existing cryptographically secure generator with bounded length input.
- Verified 36 API integration checks against isolated PostgreSQL; Desktop Release build succeeded (0 errors); packaged portable x64 draft and updated the existing shortcut and taskbar link.
- Production remains unchanged; deployment is gated on production backup/rollback preparation, verification and owner approval.

## 2026-11-29 · Native Academy · 0.2.6 draft

- Moved the authored eight-course Academy curriculum into `sites/astatradon/src/academy/courses.json`; both Website and native Desktop read the same data.
- Added native WinUI course cards, lesson sections, quiz choices and local course progress. XP and achievement syncing are clearly not represented until server support is added.
- Built `artifacts/AstatRadon-0.2.6-win-x64.zip`, SHA-256 `C810BA8228701D98456965BE915A76766125B4C247A35ED4140852CC87989F37`; updated the sole Desktop shortcut and existing taskbar shortcut.
- Launched 0.2.6 and verified the restored Owner session, Academy catalogue and lesson/quiz view without changing progress.
- Website preview: Homepage, Academy, eight-course JSON and Support returned HTTP 200. Nexus/Support backend integration remains 19/19 on isolated local PostgreSQL. Production remains unchanged.

## 2026-11-29 · Shared Support and Nexus hardening · 0.2.5 draft

- Fixed Nexus role access and replaced unsupported `Results.Forbid()` responses with explicit HTTP 403s, addressing the production exception observed in the VPS journal.
- Owner-only news and platform settings now check the stable Owner UUID together with the Owner role; invalid Owner-role sessions receive no Owner channel bypass.
- Added additive PostgreSQL ticket/message storage, private per-account ticket visibility, staff status/priority updates and Audit Logs.
- Connected native WinUI Support and website `/support/` to the same backend and account system; website credentials/session tokens are limited to the current browser session.
- Built local portable draft `AstatRadon-0.2.5-win-x64.zip`; updated the sole desktop shortcut and existing taskbar pin. Not deployed to production.
- Verified source server build (0 warnings), Desktop build (0 errors), Nexus/Support HTTP integration (19/19 on isolated PostgreSQL) and support JavaScript syntax.

## 2026-11-29 · Intelligence Evolution local checkpoint

- Switched portable packaging to publish the native self-contained WinUI 3 x64 client from source; created local draft `artifacts/AstatRadon-0.2.2-win-x64.zip` with a manifest matching its actual package files.
- Added the guest path to local Arsenal tools and local Investigations notes/cases using the existing SQLite store.
- Added persistent Arsenal favorites and recent-tool filters without sending local data to the server.
- Reworked the public-site source hero for ASTAT Intelligence Network and added draft `/tools/`, `/status/`, and `/roadmap/` pages. Browser tools operate locally; health checks show only published real checks, while hidden components remain Unknown.
- Verified native Gateway/session restore, Dispatch, Identity, local Investigations and Arsenal in the packaged app. Nexus exposes a live backend blocker: `/community/channels` returns HTTP 500.
- Verification: Release solution build succeeded with 0 errors; Smoke 5/5; ServerChecks 5/5; website JavaScript syntax checks passed. Compiler warnings remain for follow-up.
- Not deployed: the site drafts are source-only; production website and VPS remain unchanged. Nexus server-side failure and remaining Academy, support, forum, achievements, release administration, and website data-backed sections stay open.

## 2026-11-29 · Website source evolution

- Expanded the existing home page with a live 78-node constellation canvas, reduced-motion behavior, a native client preview, nine Arsenal categories, a transparent Intelligence Map connection state, Academy, Roadmap and draft-release labeling.
- Added `/academy/` with eight original safety-focused introductory lessons, one isolated log-analysis exercise, quizzes, and local progress storage. It does not award server XP or imply account sync.
- Started a loopback-only static preview helper. Homepage and six source routes return HTTP 200, all website JavaScript passes `node --check`, all eight lessons are present, and encoded traversal returns 404.
- Website source is still unpublished; existing `dist` and live VPS remain untouched. Next work is backend diagnosis and additive shared-data APIs, followed by integration checks.
- Added an optional profile banner through an additive server migration, privacy-gated public serialization, bounded image file selection in native Identity, and website banner rendering. The migration was applied only to the isolated local PostgreSQL test database; Release build succeeds with zero errors.
- Restored the missing self-service password-reset request route used by the existing Gateway flow, with one-minute per-account throttling, hashed short-lived codes, generic responses for unknown email addresses, and mail delivery through the configured existing SMTP service. Gateway now allows correcting its HTTPS API base before sign-in.
- Verification rerun after the Gateway changes: full Release solution build succeeded with 0 errors; Smoke 5/5, ServerChecks 6/6, and `node --check` for every website JavaScript file. Compiler warnings remain for follow-up.
- Diagnosed the production Nexus HTTP 500 from read-only VPS journal: role-denied requests called `Results.Forbid()` without an `IAuthenticationService` registration. Replaced server-wide `Forbid()` results with explicit 403 responses, corrected channel and search visibility hierarchy, and added an isolated PostgreSQL HTTP integration script. All 14 checks passed; production remained unchanged.
- Built portable draft 0.2.4 from the corrected server and native client; SHA-256 `793CF3DCDF21903BA4C80578218459F2A601421B590A5CA9C5CD5D3189AD4109`. Updated the single Desktop shortcut and the existing Taskbar pin target. The draft has not been interactively launched; the old running app was left open.

## 2026-11-28

- Проверены и сохранены portable-архивы.
- Проверена структура приложения и сохранены исходные portable-архивы.
- Собраны Core, Application и Infrastructure. Пройдены пять smoke-проверок.

## 2026-11-29

- Зафиксирована архитектура и состояние перед Community & Intelligence.
- Обнаружены незавершённые Owner привязка и числовой ASTAT ID.


## 2026-11-29

- Добавлена серверная основа BIGINT ASTAT ID и bootstrap Owner по защищённому UUID.
- Сохранена совместимость существующего UUID в аккаунтах.
- Подключено иерархическое назначение ролей для подтверждённых сессий.
- Добавлен транзакционный аудит назначения ролей.
- Сервер Release собран: 0 ошибок; остались 6 nullable warnings в Core.

- Добавлен локальный ASTAT Control Center с ролевым входом, обзором, поиском аккаунтов и аудитом.
- Подключены санкции с причинами, защитой Owner, отзывом сессий, безопасным сбросом пароля и анонимизацией аккаунта.
- Обновлена миграция схемы для аудита, модерации, анонимизации и одноразовых сбросов пароля.
- Полная сборка решения прошла без ошибок; остались nullable warnings в Core и Infrastructure.

- Добавлены серверные официальные контакты платформы и публичный API чтения.
- Изменение настроек ограничено Owner и аудируется по именам полей.
- В Control Center добавлена форма настроек; AccountClient умеет получать и обновлять настройки.

## 2026-11-29 — Desktop Intelligence P0 checkpoint

- Добавлен самостоятельный WinUI 3 проект `src/AstatRadon.Desktop` в solution с использованием сервисов существующего клиента.
- В нативном клиенте подключены Gateway login/register/recovery, локальная DPAPI-сессия, Nexus, Dispatch, Identity, platform settings и очередь moderation к текущему backend.
- Nexus использует общий серверный чат, поиск, роль-фильтры включая Member и всю администрацию, 5-секундное обновление и постраничную загрузку истории.
- Dispatch использует серверные категории, публикации, поиск/фильтр, отметку прочтения и Owner editor; запись защищена backend Owner-ролью.
- Identity показывает постоянный ASTAT ID, копирование ID, аватар, теги профиля и редактирование поддерживаемых полей с настройками приватности. Username/ID не предлагаются для редактирования.
- Arsenal показывает существующие локальные ToolEngine операции, а пока недоступные функции — как `API Required` или `Coming Soon`.
- Проверено: полная сборка solution успешна (0 ошибок), Smoke 5/5, ServerChecks 5/5. Предупреждения компилятора требуют отдельной проверки.
- Не завершено: интерактивный UI smoke test с реальной авторизованной тестовой сессией, portable release/desktop shortcut, недостающие профильные серверные поля и оставшиеся Website пункты. Production не обновлялся.
- Исправлен предпросмотр Control Center при открытии HTML-файла: относительные CSS/JS пути и предупреждение, что file:// не поддерживает авторизацию.
- Основной сайт astatradon.online переведён на проверяемую по SHA-256 загрузку ZIP из 8 частей; HTTPS и все части проверены после выкладки.
- Опубликованы ASTAT Control Center и API на `https://astatradon.online/control/`; добавлены PostgreSQL 18, systemd-служба и проксирование HTTPS через Nginx.
- Существующий подтверждённый аккаунт `_RoMaNtIk_` перенесён с ролью Owner и ASTAT ID `1`; активные локальные сессии не переносились.
- Внешние API-маршруты и защищённый ответ 401 проверены по HTTPS. Gmail SMTP настроен, но исходящие порты VPS 587 и 465 истекают по тайм-ауту; для регистрации с отправкой кодов нужно разблокировать SMTP у хостинга.
- После изменения входящего правила UpCloud Firewall SMTP TLS/auth на 587 и 465 проходит успешно; UFW на VPS продолжает ограничивать входящий доступ. Реальное письмо не отправлялось.
- Сквозная тестовая регистрация вернула HTTP 202 после принятия письма SMTP; тестовая запись удалена из PostgreSQL, секреты и код подтверждения не сохранялись.

- В Application добавлен GatewayViewModel и контракты аккаунта/защищённого хранилища сессий: вход, регистрация, повторное письмо, восстановление пароля, выход и проверка профиля перед авторизованным состоянием.
- Запускатель открывает ASTAT Gateway после заставки: вход, регистрация, повторная отправка письма подтверждения и восстановление пароля через общий backend.
- Вход проверяет профиль с сервера; remember-сессия передаётся основной сборке совместимым DPAPI-файлом, адрес API сохраняется в LocalStore. Добавлены 64 анимированных узла и оранжевое свечение.
- Release-сборка и публикация запускателя прошли без ошибок; старый бинарник сохранён, ярлык AstatRadon обновлён. Закрепление панели задач Windows требует ручного действия.
## 2026-11-29 · Community & Intelligence 0.1.6

- Added authenticated ASTAT Nexus channels, persistent messages, role-based publishing controls, filtered channel views, replies, editing, moderation delete/pin, search and report queue.
- Added Owner-only ASTAT Dispatch news CRUD with categories, pins and unread receipts.
- Added privacy-aware Identity profiles, public D15 ASTAT cards, non-editable usernames/IDs and server-side profile validation.
- Added the browser Community & Intelligence workspace reachable from ASTAT Gateway and the public site.
- Added ASTAT Arsenal catalog with eight categories, search, local favorites/recent history, safe local operations and explicit `API Required` / `Coming Soon` availability.
- Added additive PostgreSQL migration and production API routes; current VPS releases were switched after site/API/Nginx/PostgreSQL backups.
- Built and published a side-by-side Windows launcher, updated the sole desktop shortcut, and prepared/downloaded portable 0.1.6 with SHA-256 chunk metadata.
- No feature tests were run per owner instruction. Desktop UI source remains unavailable; new community pages are web-based and launched from Gateway.

## 2026-11-29 · Gateway API route fix 0.1.7

- Fixed the Gateway API base URL to match the production Nginx routes: authentication is served from /auth/, while only the health endpoint uses /api/health.
- Published a new portable package and updated the website download manifest.


## 2026-11-29 · Gateway API route fix 0.1.7

- Fixed Gateway API base URL to match the production reverse proxy: auth uses /auth/; only health uses /api/health.
- Rebuilt the launcher, regenerated the portable release and website download manifest.

















## 0.4.6 · Intelligence Map continuation

- Added existing-backend fixed-source IOC routes for URLhaus and ThreatFox with server-only API-key configuration, exact-match IOC search, response bounds, short caching, and truthful `API Required` states.
- Added a native-source Website `/intelligence/` route for IOC lookup, source configuration status, public CVE filters, and the existing local evidence graph; `/map/` redirects to the canonical path.
- Added an unauthenticated, read-only `/dispatch/public` projection for latest published news and connected the homepage to real dispatch/roadmap data when the backend exposes it.
- Updated the Nginx candidate route snippet and documented required server environment-variable names. No key values were added to source.
- No production publication or deployment was performed. No user data or migrations were applied. Local build41 SHA-256: `99033FFDBCD210277C916D0003D643A4BF3BFE820E368C727ACB5FC38C7A9012`; Website candidate SHA-256: `F2D8BD7B64E5EB64AB9E4D285EC936E28340E81428D63C63FAAF96B60CED293B`.

## 0.4.7 · local candidate

- Carried the Intelligence Map IOC provider and homepage dispatch/Roadmap integrations into a separately versioned release. Added `/intelligence/` as the canonical page path.
- Desktop package: `artifacts/AstatRadon-0.4.7-win-x64.zip`, SHA-256 `2D87C8D96B493E0EB3E00382668D84FC182F3AE03CD98EE4EC07899790C0CC2F`. Website candidate: `artifacts/AstatRadon-Website-0.4.7-candidate.zip`, SHA-256 `28C90CDE47FE1EBAFD71A18A4BE16D089EE8BCC5B50D0D9133D0A1668D6E3DCC`. Build42 succeeded.
- The build40 archive was reconstructed from its preserved package folder; the new 0.4.6 build41 package is preserved under a distinct filename. The single Desktop shortcut and existing taskbar pin now target build42.
- No tests, screen interaction or production deployment were performed.

## 0.4.8 · local candidate

- Expanded the existing shared Forum: added the nine requested categories while preserving legacy-category reads, bounded topic tags, per-account helpful/not-helpful votes, quote insertion and safe Markdown rendering that builds DOM nodes instead of interpreting HTML.
- Added additive PostgreSQL columns/table for tags and votes and migration logic that retains existing topic rows. Added `/achievements/catalog` and an SVG hexagon achievement catalogue page at `/achievements/`; award granting remains tied to existing server events and audited Owner tools.
- Desktop archive: `artifacts/AstatRadon-0.4.8-win-x64.zip`, SHA-256 `F9EBF9EAEBA66094516BBA9635DDB9D4702703271C44CC36B2C67CD99C683F07`. Website candidate: `artifacts/AstatRadon-Website-0.4.8-candidate.zip`, SHA-256 `F1D03B5E20F8E8F724D89361FC367E6D97B20B3141BDD99A4F7C33221A536E9F`. Build43 succeeded; the Desktop shortcut and current taskbar pin point to the build43 launcher.
- Production and user data were not changed. Tests and screen interaction were not run.

## 0.4.9 · local candidate

- Release catalog now supports Stable, Beta and Experimental in the backend migration and Owner Control Center. Website can filter channels. Native WinUI adds a release page that lists real published metadata, checks whether a newer Stable exists, shows SHA-256 and opens HTTPS downloads; no automatic installation occurs before signed-package verification exists.
- Desktop: `artifacts/AstatRadon-0.4.9-win-x64.zip`, SHA-256 `520E7C1150EC21BE82421CBC38A4929A7DA9DD3AAE58FCE17672EE2F28567F7D`. Website: `artifacts/AstatRadon-Website-0.4.9-candidate.zip`, SHA-256 `7E72DFF09A788BAA6DD64B537B9575E6D3FC28C587BADCE2BBA6F6D8C4C49F77`. Build45 completed; the one Desktop shortcut and current taskbar pin target this launcher.
- No tests, screen interaction, database migration or production publication were performed.

## 0.4.10 · local candidate

- Native OSINT adds IP prefix/announcing ASN lookup via RIPEstat Network Info. The app validates public IPv4/IPv6 targets, bounds response size, returns only prefix/ASN fields, and explicitly labels the result as routing evidence rather than geolocation or attribution. See [RIPE NCC Network Info](https://stat.ripe.net/docs/data-api/api-endpoints/network-info.html).
- Native System Security adds local `.log`, `.txt`, and `.csv` severity counts (5 MiB cap; no log lines displayed or uploaded). Network Security adds an explicit-port service inspector that requires per-run authorization and reads at most a small greeting without sending protocol payloads.
- Desktop `artifacts/AstatRadon-0.4.10-win-x64.zip`, SHA-256 `25C1A27C567D886FC163AD470A1D4C8ACF523860B498DAC040F25FC1C7D02AFA`; website candidate `artifacts/AstatRadon-Website-0.4.10-candidate.zip`, SHA-256 `8FB0775AB21B79EBB189AC3FCCACFC0C714119FFFFE86AE922DAD77609AE4EE2`. Build46 completed; Desktop shortcut and taskbar pin target the new launcher.
- No tests, screen interaction or production deployment.

## 0.4.11 · local candidate

- Native Forum now uses the nine current categories, shared tags and per-account helpful ratings, supports quote replies, and exposes pin/lock/delete controls for authorized staff through the existing audited backend.
- Desktop archive `artifacts/AstatRadon-0.4.11-win-x64.zip`, SHA-256 `24045E660C9EE16E3FE4B18C0EAD73A2721797A1E46E1E0D63D4BEB8848AA71D`; website candidate `artifacts/AstatRadon-Website-0.4.11-candidate.zip`, SHA-256 `E2A3B4B47B1C48EE87ACB8614AA07EFB82E451BF79C4FFA65F2C00449D8B2907`. Build47 completed; the one Desktop shortcut and existing taskbar pin target the build47 launcher.
- No tests, screen interaction, production migration or deployment.

- Public identity URLs now accept `/u/{username}` through the staged Nginx rewrite and existing profile renderer. Forum author links use the canonical path; legacy `/profile/?username=` remains supported.

## 0.4.33 · local Status candidate

- Status health now checks the configured HTTPS homepage and bounded release manifest from the backend. Their five-minute samples are saved to the existing 30-day history alongside API, Authentication, Community, Database and Email Service. Website UI avoids duplicate cards and uses browser checks only as fallback.
- Desktop/API archive SHA-256 `E1C57CD1A8CF826C4D544B8FE1E8C8B7FB264210EC5F824DAD8E511772923935`; Website candidate SHA-256 `6FD71EA2C9ECDEDAD8034AA1ED4BA14A2C4F9320ADB0AFD1E5A6F574DB58E271`. Builds completed. Shortcut and current taskbar pin target the 0.4.33 launcher.
- No tests/screens, production migration or deployment. Production remains unchanged.

## 0.4.34 · local Control Center health candidate

- Control Center System Health now displays the same backend-reported component states as the public Status view, with text-safe rendering and a clear unavailable state if `/status/health` is not routed on the active server. The existing API/database/build summary remains.
- Desktop/API SHA-256 `B00235B226172253DBAA63B1CCFDEA5C4D8063F9220E95EEC28B99D4C1DAF35C`; Website candidate SHA-256 `19E804909CCA0EBED94141EDEF6344AA9D05E07DF31FC07B1572799D0BF6F969`. Builds completed; shortcut and taskbar target the 0.4.34 launcher.
- No tests/screens or production deployment.

## 0.4.35 · local Academy catalog candidate

- Added the Owner-only audited Academy JSON editor and additive PostgreSQL shared catalog. Website and Desktop read the same backend catalog; answer indexes are omitted from public content and checked server-side before completion/XP. Course IDs are stable for local progress migration.
- Nginx candidate routes cover public catalog/quiz verification and Owner-only catalog management.
- Desktop/API archive SHA-256 `48CF62EB7B7FCAB9BD80441299EC9E9B3B0ECCB3C9746F80A6DEC2701647AF1D`; Website candidate SHA-256 `A3F8F4DEEE07F95A8D05029641BD30FC06B5130A6C76DCDE2727DE113438FC8D`. Builds completed; shortcut and taskbar pin target 0.4.35.
- No tests/screens, production migration or deployment.

## 0.4.36 · shared Academy release candidate

- Preserves every required Academy course ID in server validation, supports additive courses, and sends `no-store`/`nosniff` headers for catalog content.
- Desktop/API archive SHA-256 `E893308E7B2F9D6B0ECAE4E1F1BA075BEA6949F85C1716A20FD7520A0A21E625`; Website candidate SHA-256 `870BF95F436DE5CB8ACE210DDB9F2CD9A03338826539C4D0F2DB1F25A7984C3E`. Builds completed; shortcuts target 0.4.36.
- Tests/screens and production migration/deployment were not performed.

## 0.4.37 · Support assignment · локальный кандидат

- В native WinUI и web Control Center добавлены выбор и снятие ответственного для тикета, изменение приоритета и показ текущего ответственного сотрудникам поддержки.
- API выдаёт список только подтверждённых Moderator/Admin/Owner, проверяет назначение на сервере, записывает изменения в audit log и уведомляет назначенного сотрудника, прежнего ответственного и владельца тикета.
- Desktop/API archive SHA-256 `5499CCB85681BD9C10FDBD9117962B20031DC43DF6D07BC756C768907A8CCFC2`; Website candidate SHA-256 `7D80F4B7C68EC4F803F8A39919A9247FB2419E82FCA5E08C472755F272423D1F`. Desktop shortcut and existing taskbar pin target 0.4.37.
- No tests/screen interaction or production migration/deployment. Production remains unchanged; new API routes still need isolated verification and release gate.

## 0.4.38 · privacy-controlled public profile activity · local candidate

- Website public profiles now show up to 20 authored, non-deleted Forum topics/replies only when the profile owner enables `activity` visibility. The response contains titles, categories, dates and topic IDs; no post bodies, private email, IP or chat-channel content is exposed. Website and Desktop privacy editors can enable/disable the field.
- Desktop/API archive SHA-256 `9EFBE0D2258B08C9D8397E92CBEFEA49715502997AD02AB0C8B88915C806CAD7`; Website candidate SHA-256 `E4EBDCEBD8871B41560118E0E184D3AF101E3BE7F5DF41B3F3EAC931C86695EE`. Desktop shortcut and taskbar pin now target 0.4.38.
- Release build completed. Test suites and screen use were not performed. No production changes; public profile API change must pass the existing isolated release gate before production deployment.

## 0.4.39 · Desktop Identity activity · local candidate

- Native Identity now renders the same opt-in public Forum activity returned by the shared profile API, matching Website public profiles. The privacy control is available in both editors; unavailable/disabled activity is not fabricated.
- Desktop/API archive SHA-256 `F1DBF2848BAE0E058539E40BC16B8DAA267A9AB0B5DE0BB632618B5BEC258980`; Website candidate SHA-256 `680F12765901E39FF82E5A66F1C87CE14A6E165628BDE00911C42E3B2B34D64F`. Desktop shortcut/taskbar now target 0.4.39.
- Release build completed. Tests and screen interaction were not performed. Production remains unchanged; the new profile projection still needs isolated API verification before deployment.

- Website 0.4.39 privacy defaults: optional profile fields now start private for new profiles; existing explicit visibility choices are preserved. Updated candidate SHA-256: 680F12765901E39FF82E5A66F1C87CE14A6E165628BDE00911C42E3B2B34D64F.


## 0.4.40 · privacy-safe profile responses · local candidate

- The public profile API now sends `Cache-Control: no-store` and `X-Content-Type-Options: nosniff` on profile responses, including unavailable-backend responses. This complements opt-in field visibility and reduces stale exposure through intermediaries.
- Desktop/API archive SHA-256 `ED7E4385887ED36DAF750155FE3BA58D873420B7C753C743152D197F7A25A826`; Website candidate SHA-256 `2AF68505EE7E2E2EF7F648EDC8BE852A879C3F53BFC39945D3DB14CD5B5EF880`. Desktop shortcut/taskbar target 0.4.40.
- Build completed. Test suites/screens were not used. Production remains unchanged; isolated API verification and production release approval remain required.

## 0.4.41 · audited Owner Dispatch · local candidate

- Owner-only Dispatch create/edit/delete now records `dispatch.created`, `dispatch.updated` and `dispatch.deleted` in the existing Admin Audit Logs. News mutations and audit entries share a PostgreSQL transaction, so failed audit writes roll back the content mutation.
- Desktop/API archive SHA-256 `68B760D072BABDF57CAC1491F850FC2331E9AE552199B1B6AF4658C6DB44EB8C`; Website candidate SHA-256 `EB015F5E13AF3D4C2B00046E7CC31F4333BE2EB8479D939C0FA1902750693ED1`. Desktop shortcut/taskbar now target 0.4.41.
- Release build completed. No tests/screens were run per instruction. Production remains unchanged; isolated Owner CRUD/API and migration verification remains a release prerequisite.

## 0.4.41 · server release preparation · local only

- Added the missing candidate Nginx proxy for `/profiles/` with `no-store` and `nosniff` so the opt-in profile projection reaches the shared API.
- Added `scripts/Prepare-ServerRelease.ps1` to assemble matching API/site candidate files, candidate Nginx routes and per-file checksums. It excludes PDBs and refuses sensitive-looking credentials, keys or database dumps. It does not connect to production.
- Local server release-preparation package: `artifacts/AstatRadon-Server-Release-0.4.41-preparation.zip`, SHA-256 `8E99F89C66B3A7DF43E72DB3CAD61F72EDFA8ECCBD4217731CF2744E22250285`.
- Isolated integration, exact VPS backup and explicit production approval remain mandatory before deployment.

- Updated deployment-preparation bundle to include the version-specific runbook: docs/PRODUCTION_RELEASE_0.4.41.md. Final bundle SHA-256: 8E99F89C66B3A7DF43E72DB3CAD61F72EDFA8ECCBD4217731CF2744E22250285.


- Release manifest now includes per-file SHA-256/size for the complete API and Website trees plus the Nginx snippet. Final preparation bundle SHA-256: 8E99F89C66B3A7DF43E72DB3CAD61F72EDFA8ECCBD4217731CF2744E22250285.


## 0.4.42 · live Moderation queue · local candidate

- Added a distinct Control Center Moderation view with a role-filtered queue of confirmed accounts that have active blocks, suspensions, chat restrictions, review flags or warnings. The queue omits email and UUID, displays the account ASTAT ID and relevant status/reason, and limits results to 100.
- Added `GET /account/admin/moderation/queue`, which requires Moderator+ and returns `no-store`; available actions are additionally constrained by the UI, while the existing server moderation endpoint remains authoritative and writes audit records.
- Added the exact Nginx candidate route. Desktop/API archive SHA-256 `87299754E91F22B9C25FF87D3B6838200572313808ED6CC15065266D839D8774`; Website candidate SHA-256 `0F5691084A5CDE5C3A69CB58748A0579417B54B7912F116FA053DCD93F2B272E`; server preparation bundle SHA-256 `8645357AED74453C4279D5CB912A860A9298AC1C1339080F5F179DE9A5DE11F4`.
- Release build completed. Tests/screens were not run per instruction. Shortcuts target 0.4.42; production remains unchanged.

## 0.4.43 · native Moderation queue · local candidate

- Native WinUI now loads the shared, role-protected moderation queue and shows active blocks, suspensions, chat restrictions, review flags and warnings with reason and ASTAT ID. “Открыть действия” leads to the existing server-authorized user moderation controls; the server remains authoritative and audit-logs mutations.
- Desktop/API archive `artifacts/AstatRadon-0.4.43-win-x64.zip`, SHA-256 `F5EA671A803D0EDBC8EC86110EFDDC2DED8F7D79D1148E5FB8D3E84F9DE52A88`; Website candidate `artifacts/AstatRadon-Website-0.4.43-candidate.zip`, SHA-256 `F08C57429645A925C5EC2BFF08724E84A33B89EF977525F2A817D65181645C6F`; server preparation bundle `artifacts/AstatRadon-Server-Release-0.4.43-preparation.zip`, SHA-256 `840C0855F3D263EDFC77B987233B8D63796F09C70784A033989D028D0AEE647B`.
- Desktop release build completed; Desktop shortcut and taskbar target the 0.4.43 launcher. Tests and screen interaction were not performed. No production migration, publication or deployment was performed.

## 0.4.45 · native Nexus push candidate · local only

- Added an authenticated Server-Sent Events stream for each authorized Nexus channel. It emits message invalidations only; the desktop reloads the canonical role-filtered message history from the existing API. New messages, edits, deletes and pin changes notify connected clients.
- The stream sends keepalives, disables Nginx response buffering with `X-Accel-Buffering: no`, reconnects with bounded exponential backoff, and the desktop retains a 30-second polling fallback for recovery and missed events.
- Desktop/API archive `artifacts/AstatRadon-0.4.45-win-x64.zip`, SHA-256 `0D1DF2B6B6D5DF02D94F6FE123C0FF2AA30AB76EB454956FEC937F61BFEDD130`; Website candidate `artifacts/AstatRadon-Website-0.4.45-candidate.zip`, SHA-256 `57BA69F0B0C81CB97C889491FB60B0BBF76A4AA16F98B57E3F8476DB1226ED0C`; server preparation bundle `artifacts/AstatRadon-Server-Release-0.4.45-preparation.zip`, SHA-256 `662AB32BD8492602EB3B43FE729DCC575A4C3BA7B5236B7DB606D400622F111D`.
- Desktop and API release builds completed. Existing Desktop shortcut and taskbar pin target 0.4.45. Tests and screen interaction were not run. Production was not contacted or changed; the current production API therefore does not yet expose this local SSE route.


## 0.4.46 · session-aware Nexus stream · local candidate

- Hardened the 0.4.45 Nexus SSE stream: the backend revalidates the account session and current channel permission before delivering every message invalidation and every 15-second keepalive. Revoked or downgraded sessions are disconnected; no message bodies or private account fields are pushed.
- Desktop/API archive SHA-256 `B2A9F0D282E548E4DFB4EA950D778C0677054511E099CF59AA13A1CD5D10998E`; Website candidate SHA-256 `9F57D8EB149F8A5CCC441B52A12241D52CD3B56FAA33CD9851B8C559743A4E72`; server-preparation package SHA-256 `92BAC34E67D9FA81B8793A5DCC482592866EFBD6AA459252E0B44ACD45A1CC37`.
- Build completed; Desktop shortcut and taskbar pin now target 0.4.46. No tests/screens or production changes. The production API has not received this stream route.

## 0.4.48 · shared Nexus live updates · local candidate

- Website Community now consumes the same authorized per-channel SSE events as native Desktop. It uses its existing short-lived session, refreshes it through the established auth API after expiry, cancels the previous stream on channel change/logout, and reloads messages from the shared backend.
- Website batches bursts of events for two seconds before refreshing history, reducing request pressure while keeping updates near real time.
- Desktop/API archive SHA-256 `9E1021DA9D909BAC60ECB7F82A6397522C310146A0EC7875561D939CC1D1266B`; Website candidate SHA-256 `8DC610485546B2F0CED44C251C2BE32B40941218E28E3927CD65243F6B4C52F8`; server-preparation package SHA-256 `5A525467509375A524376C57644E95FABF22AC1194A9AB0E0013EC12072BCFD1`.
- Build completed; Desktop shortcut/taskbar pin target 0.4.48. Tests/screens and production changes were not performed.

## 0.4.49 · release version accuracy · local candidate

- Desktop Releases now reads the installed version from the WinUI assembly metadata instead of the stale hard-coded 0.4.26 value. The portable build script stamps the requested semantic version into Desktop and API assembly/file/informational metadata.
- Published assembly metadata reads `0.4.49.0`. Desktop/API archive SHA-256 `87FA69AEABD4EC53D24FB1F3333BA0FF10BC5A1D349C5967303BCECAA6D5B2FF`; Website candidate SHA-256 `CBA65070147993E95990607AFE22D16D50AA9822BF3F89A5B5FC0D9EF84F0CF1`; server-preparation ZIP SHA-256 `93C739759C55528CF56779C6111A7BDC92A3148BD864D24DF48516AE8438131A`.
- Release build completed; shortcut/taskbar pin target 0.4.49. Tests/screens and production deployment were not performed.

## 0.4.50 · current-version public-source requests · local candidate

- Desktop and API public-intelligence HTTP User-Agent values now use the assembly version stamped by the release packager instead of stale hard-coded 0.4.6–0.4.24 strings. This applies to RIPEstat, RDAP/CT, CISA KEV, NVD, ThreatFox and URLhaus clients.
- Desktop/API archive SHA-256 `699599A28F9541C2756AB344F5FC164BF262D6A524A99E6D11A6C8265703C4CA`; Website candidate SHA-256 `CD539C0F2D0EBD56145A4472EC243D1FD1F07DDD4CCF9E8B1718975383377E6E`; server-preparation package SHA-256 `8217E842BEA8FF088069E601F979507B6F940B4E3F255A9BF0015B6AD5F09573`.
- Release build completed; shortcuts target 0.4.50. Tests/screens and production deployment were not performed.
`Build-PortableRelease.ps1` now requires an explicit semantic version, preventing accidental fallback to the obsolete 0.4.6 package number.

## 0.4.51 · Nexus history fallback · local candidate

- Website Community now refreshes the open channel's canonical message history every 30 seconds as a recovery fallback while SSE remains the immediate update path. The timer runs only while the authenticated chat page is visible and is cleared on logout.
- Desktop/API archive SHA-256 `C4F3535BFC09DB295560481E743822D39D0431F5BD4193AC1AB2D5AA12C2A8A5`; Website candidate SHA-256 `044AF6E7CE5EBF10BB40052C76F90B920A8FB4C65630CADF09AEE386F4C0685D`; server-preparation ZIP SHA-256 `B95BF9503568585083ECE4F5E3711CDCBC0E35375ADADA3A1F67263F3059ABA3`.
- Build completed; Desktop shortcut/taskbar pin target 0.4.51. Tests/screens and production deployment were not performed.

## 0.4.47 · Website Nexus live event stream · local candidate

- Community workspace now listens to the same authenticated per-channel SSE stream as native Desktop. It uses the existing short-lived access token and refresh API, cancels the prior channel stream on navigation, and reloads messages from the shared backend.
- Desktop/API archive SHA-256 `BDC026586C5540234FF11FA2B86595C020811A9C839E1863BC75CF46D4C3FCDE`; Website candidate SHA-256 `28EC638B9A2598B88EB107E1FE0149808088280D37855C45CFF103090499B383`; server-preparation ZIP SHA-256 `FA04B164A0645B72F81D860CE9105557421EE99BCB6FC0BE35775D72334EEE66`.
- Release build completed. Tests/screens and production changes were not performed; burst coalescing and fallback refresh followed in 0.4.48/0.4.51.
## 2026-11-30 · Scheduled maintenance health overlay · 0.4.64 local only

- Active scheduled Maintenance is now reflected in public component health snapshots; a measured Outage remains visible and takes priority. The status page separates future work from incidents, and Owner cancellation remains audited. No database migration.
- Desktop/API archive SHA-256 `15AAB975B39739DA31B9D17419FA2539FD45B68548A6402293E8AA98FD45D6D3`; Website candidate SHA-256 `7F27F7BAEE1BC3B879FC55DBC329AF5C0FE58382394603FFA8FC0DF531390EA3`; server-preparation ZIP SHA-256 `3199D7A3788DB60C19E7517C9286BE0EDEFDBC5560C946561D9E2C32AFCF8FD6`.
- Local candidates packaged; no tests, runtime verification or production changes. Desktop shortcut targets 0.4.64; taskbar pin requires a manual Windows UI action.


## 2026-11-30 · Native Roadmap and System Status · 0.4.65 local only

- Added native WinUI Roadmap and System Status views. They consume the existing public API routes and display shared published data; component states use distinct status colors. No new backend routes or schema changes.
- Desktop/API archive SHA-256 `273E58382417EA062EDDB90B02148D3DDE5BBA0476F332A5E9DB8476F13C0F8A`; Website candidate SHA-256 `BAC22AF253E9EECD022AB47B5A15A687CD7E53A12F098EEBDE1D4A4348A7AB49`; server-preparation ZIP SHA-256 `66CCFC9BF8E82E6140124BD64CD765C78A1E5338C3EC371E9400AE7EB60438DF`.
- Local candidates packaged; no tests, screen or runtime verification; production unchanged. Desktop shortcut targets 0.4.65; taskbar pin requires manual Windows UI action.


## 2026-11-30 · Native System Status history · 0.4.66 local only

- Native System Status now lists up to five newest saved component measurements from the public seven-day history endpoint. The UI labels them as samples and does not infer uptime percentages.
- Desktop/API archive SHA-256 `6B508F1E96F305162515FA72ABF3CF9E0BD85EBEAB4437C6E96E52D719D18455`; Website candidate SHA-256 `71DA59EF33DA6AC8A3B25DE0EB2B54A3AFC056930F2590472F67C5433944D1F0`; server-preparation ZIP SHA-256 `5A6A100DAD591E41881DD542A6E58C32A7AC4FD81E9FF285E87A0473F3B6CA35`.
- Local candidates packaged; no tests or runtime verification; production unchanged. Desktop shortcut targets 0.4.66; taskbar pin requires manual Windows UI action.


## 2026-11-30 · Public Desktop data without sign-in · 0.4.67 local only

- Added a distinct HTTPS public GET helper with path validation. Roadmap, System Status and saved history use it so public views work without creating an account session; protected calls remain on the authorized API path.
- Desktop/API archive SHA-256 `0EB7AE64A021606EFFC751BCC9D764BBEAFA106CEF733D640CDAAE736D6129CC`; Website candidate SHA-256 `F2C7401418351571CF3CCDD05706028FFA3A446EB4C33EC09535345346B4E129`; server-preparation ZIP SHA-256 `C82E8628238DFAB0AB8861F52B25B9787A4B93D1BF7B8455A1DB8B48D07D5BFE`.
- Local candidates packaged; no tests/runtime verification or production changes. Desktop shortcut targets 0.4.67; taskbar pin requires manual Windows UI action.


## 2026-11-30 · Native Intelligence Map · 0.4.68 local only

- Desktop now shares the current public NVD and CISA KEV feeds with search, source/severity filters, and the existing IOC provider routes. Provider inputs are sent only after explicit consent; API keys remain server-side. The RDAP map plots only a Natural Earth registration-country point after separate IP consent and validates the returned country code and HTTPS provenance.
- Packager accepts an optional build label to retain partial failed outputs without overwriting them; default package path is unchanged.
- Desktop/API archive SHA-256 `35938DDC35E61095A1810CEE6E434CCE12459B292820A7744566D70DA32254BB`; Website candidate SHA-256 `B16EA18E704BBB7E05ED07AD9D38179D37630ACEA5ADCC4E1D9C1BDBD925F88E`; server-preparation ZIP SHA-256 `26051BEFB03E19B1C0E9ED0C39F5436D7F038A326275E1EDB3E792FC2603E91A`.
- Local candidates packaged; no tests/runtime verification or production changes. Desktop shortcut targets 0.4.68; taskbar pin requires manual Windows UI action.


## 2026-11-30 · Intelligence source details · 0.4.69 local only

- Native CVE cards now label missing severity as Unknown and provide validated HTTPS links to NIST NVD or CISA KEV. RDAP detail exposes the full HTTPS provenance URL alongside the registration-country explanation.
- Build/prepare scripts accept an optional safe build label so a failed partial package can be retained without blocking the next output.
- Desktop/API archive SHA-256 `A2A94F55614F90DF516FCB965FEC391943C352AFA594DCC00C8DFDDB705B8714`; Website candidate SHA-256 `012D67521EADF6EBE6CA66D0ED9ED0E965BCA3566628AEA16FBDB4E7082D2268`; server-preparation ZIP SHA-256 `2DCAA51D14075B1FE4510F2A5CF1DDBCAE9ADD8A7ABA9DA5013EF34EA49E3C54`.
- Local candidates only; no tests/runtime verification or production changes. Desktop shortcut targets 0.4.69; taskbar pin needs manual UI.


## 2026-11-30 · Intelligence filters and feed timestamps · 0.4.70 local only

- Native IOC results now have a threat-type filter populated from actual provider responses. NVD and CISA feed update timestamps are displayed from backend metadata; filtering is local and does not make extra provider queries.
- Desktop/API archive SHA-256 `B8B9E1DC53016D3B8D2D424BB84CB7B375F4F5252592766836D45C4BDC077783`; Website candidate SHA-256 `8C910DB1B93309562C572D4E683F69A1D1CF2F220F01450E0D9E650A7B0323DB`; server-preparation ZIP SHA-256 `57B4880CF55B603579A35BFACE458B77835BEDF50BBD7C2838725B7DB5F6B286`.
- Local candidates only; no tests/runtime verification or production changes. Desktop shortcut targets 0.4.70; taskbar pin requires manual Windows UI action.


## 2026-11-30 · Website IOC filters and source timestamps · 0.4.71 local only

- Website Intelligence now filters rendered IOC cards by the actual threat/type label returned by the selected provider. CVE feed status shows NVD and CISA update timestamps from backend metadata rather than the page's local render time.
- Desktop/API archive SHA-256 `B254D4612CA9697C8E0CF6A2D075189705E732885550140001093F320426534B`; Website candidate SHA-256 `CAAD04577B2CA77084CA753B6CBE6106B12FF2CC376A3CAC30946CD0F3BA7D99`; server-preparation ZIP SHA-256 `2EF9BA7745E8AB4C0398D6BB84F4B7EBA7E27BEC619E17377973EB4089B73C1A`.
- Candidates local only; no tests/runtime verification or production changes. Desktop shortcut targets 0.4.71; taskbar pin still needs manual UI action.


## 2026-11-30 · URLhaus record presentation · 0.4.72 local only

- Website Intelligence now adapts URLhaus's top-level response shape into a real IOC card and reports a result count when a URL record is returned. ThreatFox array responses remain filtered by provider-returned type.
- Desktop/API archive SHA-256 `D7B96FF367CE8037E63CF6B28DC9ABE80C453790551DFD4A936E19DA304C5454`; Website candidate SHA-256 `A4341DC55C123541BFA2B8812DB565B10A5A229071997E59BFEE1CA9CE7D3324`; server-preparation ZIP SHA-256 `741015F7CD9229221B024ED5CDB660BDC92BC48138EF381D3B79B113AA1FB4A4`.
- Local candidate only; no runtime verification or production changes. Desktop shortcut targets 0.4.72; taskbar pin remains a manual Windows action.


## 2026-11-30 · Shared IOC card and map type filter · 0.4.73 local only

- Website threat-type filtering now applies to both IOC cards and the geolocation markers, keeping map observations aligned with the selected response type.
- Desktop/API archive SHA-256 `59F55AFF5642785BA667E940273056B5133ED5FC3DD430B87686F86F4844E4FC`; Website candidate SHA-256 `88358C0134EA5FBE5A70132DECA93524E9CE7F723ECC9D0563763BA9E4ECC590`; server-preparation ZIP SHA-256 `5045E79A28E8E5F119F5CEEDCF3C474DAB0A73A573117D77312A540918B482F0`.
- Local candidate only; no tests/runtime verification or production changes. Desktop shortcut targets 0.4.73; taskbar pin needs manual Windows UI action.


## 2026-11-30 · Reset previous IOC markers · 0.4.74 local only

- A new provider query now clears the prior IOC type selection and markers before sending the request, so stale geo observations cannot reappear while a request is pending or fails.
- Desktop/API archive SHA-256 `D9DA47D52A8F2C0291E9BE26CD4AE126D3586CE168E4EA6A5AD861006BBEB1BF`; Website candidate SHA-256 `9AF62BEC1EC30655959CEC6CB699A403B985F4A6E97F04447F68DC96EEFC9DDC`; server-preparation ZIP SHA-256 `DC80C94373A27023333C2296A6084A647517C2CD76663A6C8E4DD70C01F69AD2`.
- Local candidate only; no runtime verification or production changes. Desktop shortcut targets 0.4.74; taskbar pin requires manual Windows UI.


## Локальный кандидат 0.5.0 · 2026-12-01 · portable overhaul-r10

- Portable Windows x64 ZIP пересобран из текущего исходного дерева: `F:\AstatRadon-Overhaul-Work\artifacts\AstatRadon-0.5.0-win-x64.zip`. Включает централизованные русские состояния доступности Arsenal. В архиве 787 файлов, launcher и Desktop self-contained, Linux Server DLL отсутствует.
- SHA-256 ZIP: `C6F58F4C86A3CC25F4BF014F47C79425B402FEFB43FF01A983B44285DE1D5E76`; размер 149,219,707 байт. Launcher `--inspect` завершился с кодом 0. Desktop managed DLL SHA-256: `19B279D1557E6C14E085144858878DAD0243B0C084B118AF8CF41606B68ACC06`; Core DLL: `718C4CB46568679D58A82C51A02E46CE5F233F3F9FA6F4B816ADFC5B4EBEA0CF`.
- Полная Release-сборка прошла без предупреждений и ошибок; smoke-набор прошёл 52 проверки. Кандидат не развёрнут и не принят как завершённый релиз 0.5.0; проверка всех страниц, производственных конфигураций и остальных требований спецификации продолжается.

## Локальный кандидат 0.5.0 · 2026-12-01 · подготовка portable ZIP

- Подготовлен отдельный Windows x64 ZIP `F:\AstatRadon-0.5.0-win-x64-r9b.zip` на основе проверенного self-contained payload r8; README пакета уточняет минимальную версию Windows (10 1809 x64). Пакет содержит 786 файлов и не включает Linux Server DLL.
- SHA-256 ZIP: `C4BDC04D7911B259CD408EAAE059721BB371E63174FBDA02EDC2638A9B2F0D0D`; размер 149,219,892 байта. Исполняемые файлы и DLL сверены со staging-каталогом; `--inspect` завершился с кодом 0 и подтвердил соединение с публичным `/health`.
- Это отдельный локальный кандидат, собранный из r8 payload без перекомпиляции исходников. Основная сборка r9 на C: не завершилась из-за исчерпания свободного места. Производство не менялось; кандидат не следует считать принятым релизом.


## 0.5.0 local candidate · Workspace Web Configuration Audit

- Replaced the Workspace placeholder with local analysis of pasted HTTP response headers or a JSON header object. The bounded parser accepts up to 64 KiB, 200 header values, and 8192 characters per value.
- Checks include common response-header omissions, limited CSP patterns, wildcard credentialed CORS, Set-Cookie attributes, duplicate headers, and `Referrer-Policy: unsafe-url`. It never requests the target site and discloses that TLS, live server behavior, and full CSP correctness are not assessed.
- `sites/astatradon/tools/test-web-config-audit.cjs` passes parsing, bounds, findings, catalog/script wiring, and no-network checks. Visual browser QA remains open.

## 2026-12-01 · Workspace RDAP routing · 0.5.0 local candidate

- Workspace Domain Intelligence now sends the domain in a JSON POST to the shared `/intel/rdap/domain` API instead of putting it into a direct third-party browser URL. This reuses the backend IANA bootstrap, redaction, and cached result path.
- All five Website regression scripts pass, including the new RDAP routing guard. Full Release rebuild: 0 warnings and 0 errors; Desktop smoke suite and isolated Community API/PostgreSQL suite pass.
- Refreshed Website candidate: `artifacts/AstatRadon-Website-0.5.0-candidate.zip`, SHA-256 `98825573D4C7E921D453BA10A819476DEE10FB2B7D8392AA9856ED5836D36611`. Prior candidate preserved as `artifacts/AstatRadon-Website-0.5.0-pre-rdap.zip`.
- Refreshed Server preparation candidate: `artifacts/AstatRadon-Server-Release-0.5.0-rdap1-preparation.zip`, SHA-256 `97A269D4C37B2792546DED60DB7F8CB12B796132DD46AFFAC887063C87992AAF`. All 125 API/site manifest entries match; no PDB or secret-looking files were found. No production service or data was touched.
## 2026-12-01 · Workspace Certificate Intelligence · 0.5.0 local work

- Connected the Workspace Certificate Intelligence tool to the shared `/intel/certificates` API using a bounded JSON POST body; retained the API's GET compatibility. Added routing regression assertions. Website scripts and the Release solution build pass; the Community API integration suite passed against the isolated local PostgreSQL service.
- Refreshed `artifacts/AstatRadon-Website-0.5.0-candidate.zip` after fixing public Tools/Map runtime errors (SHA-256 `E1AB344AD2DBE18AF26CC7A02CDEEA1F7DA3BD1D7D2EC12A52BF7AC6FF2130F2`, 148,661,837 bytes). All 21 JavaScript files in the candidate pass `node --check`.
- GitHub PR [#1](https://github.com/AstatRadon/AstatRadon/pull/1) was merged to `main` as `53c613f6dd8f88876d6be9686b66269fee81321c`, updating the certificate POST route, public Tools/Map scripts, server catalog asset path, and integration checks. This does not update the production VPS.
- Production deployment remains pending: a read-only request to the live API returned HTTP 405 for certificate JSON POST. A read-only SSH connection could not proceed because the VPS host key is not cached and no independently verified fingerprint is recorded locally. No production service or data changed.


## 2026-12-01 · Website compatibility update · 0.5.0

- Added a same-origin GET fallback for Certificate Intelligence only when the older production API responds 405 to JSON POST; the fallback still uses the shared API, never a third-party host. CVE requests retain their normal error path.
- Rebuilt the Website candidate: SHA-256 `43B83F9215C824E609F4E1A0E291013F1F882F18F8EE0F1526101EE06C9E75DE` (148,661,902 bytes). All five website regression scripts and all candidate JavaScript syntax checks pass.
- Refreshed the verified API+Website preparation bundle: SHA-256 `7BB611503EE26632DCDB6B3F96EF4A38525B41D1CC0908FFC6D120AA8C3A36C5`. Production not changed in this preparation step.

## Production static site update · 2026-12-01

- Deployed `tools/tools.js` and `intelligence/map.js` to `/srv/astatradon/releases/site-20261201-tool-runtime-r1`, switched `/srv/astatradon/current` atomically, and verified both HTTPS asset hashes against the candidate.
- API health endpoint and `astatradon-api.service` remained healthy. API release, Nginx config, environment file, and database were not changed.
- Root-only backup: `/root/astatradon-site-update-20261201-01` (active site/API archives, Nginx sites-enabled snapshot, service unit, PostgreSQL custom dump, and checksums). Rollback target is `/srv/astatradon/releases/site-20261130-authfix1`.
- GitHub PR #2 was merged to `main` (`0c19875b91bd21f2fdc9caf372e9969ef01a8534`); website candidate SHA-256 `43B83F9215C824E609F4E1A0E291013F1F882F18F8EE0F1526101EE06C9E75DE`; server preparation ZIP SHA-256 `7BB611503EE26632DCDB6B3F96EF4A38525B41D1CC0908FFC6D120AA8C3A36C5`.
## 2026-12-01 · Website password reset usability · 0.5.0 Beta candidate

- Added accessible show/hide control and local password-length guidance to the reset page; its browser minimum now matches API validation at 8 characters (maximum 256). Password values are never used by the hint logic or sent until the user submits the form.
- Mirrored `/reset/` into the versioned website source and the API static source. Website candidate SHA-256 `65D1230CD8F9065F52624DCC65C9848CD03FC61ACC2F3B68CCB77F55D3F1405F`; the 8-part manifest still matches the unchanged Desktop ZIP. Deployed at `/srv/astatradon/releases/site-20261201-reset-pass-ui-r1/root`; public HTTPS returned 200 for `/`, `/reset/`, `/reset/reset.js`, `/download/release.json`, and `/api/health`. Root-only active-site backup: `/root/astatradon-site-update-20261201-reset-pass-ui`. API release, Nginx config, environment, and PostgreSQL were not changed.
# 2026-12-01 · Production MFA release gate · 0.5.0

- A read-only check confirmed the active production API service has no `Security__TotpEncryptionKey`; no secret contents were exposed and no production configuration was changed. Production MFA remains fail-closed until secure provisioning and backup/restore verification.


## 2026-12-01 · Website localization guard · 0.5.0 Beta candidate

- Updated the website localization regression guard to enumerate the exact 15 public entry pages. The new `/reset/` page now loads the shared Russian localization resource; all five website checks pass.
- Rebuilt and deployed the 65-file static site to `/srv/astatradon/releases/site-20261201-reset-localization-r1` after archiving the previous release and Nginx configuration in root-only `/srv/astatradon/backups/site-deploy-20261201-localization1`. Website archive SHA-256: `524BADC862C6981F90603457B689FE868CEE68FEFA86CCB0E00DFF2C45D0CF5E`.
- Public HTTPS checks passed for the homepage, Workspace, Control Center, reset page, locale file, reset script, release manifest, API health, and all eight Desktop chunks. The Desktop archive remains `05C246746719BBC5A722FA5A021B5994D3D34A2F06EAD0C9B313B3BF4D918303`. API, Nginx configuration, environment, and PostgreSQL were not modified.
- GitHub PR #14 merged as `14a88821ffdc9d4ee98ee3541465be01f7971e4b`.

## 2026-12-01 · Reset localization load-order correction · 0.5.0 Beta candidate

- Updated the reset page to load the shared locale with `defer`; this ensures the localization runtime sees a parsed `document.body`. The 15-page inventory guard now checks that ordering, and all five website checks pass.
- Rebuilt the 65-file Website candidate. SHA-256: `1746D911984524835806A9FAA9100ED92E9BDD289DECEE183484B4AAEA2DE919`. Every candidate file hash was checked against the staged release before activation. The unchanged Desktop archive still has SHA-256 `05C246746719BBC5A722FA5A021B5994D3D34A2F06EAD0C9B313B3BF4D918303` across eight chunks.
- Active site: `/srv/astatradon/releases/site-20261201-reset-localization-r2`. The prior release and Nginx config were archived under root-only `/srv/astatradon/backups/site-deploy-20261201-localization2`; checksums were verified. HTTPS checks passed for the homepage, Workspace, Control Center, reset page, locale file, reset script, release manifest, API health, and all chunks. Backend, Nginx configuration, environment, and database were not changed.
- GitHub PR #15 merged as `b1b244f55c3fa521cef5d992d2d691967aa2fd8e`.
## 2026-12-01 · Release candidate metadata correction · 0.5.0

- Corrected the Website archive SHA-256 in `docs/PRODUCTION_RELEASE_0.5.0.md` to match the verified 65-file candidate (`1746D911984524835806A9FAA9100ED92E9BDD289DECEE183484B4AAEA2DE919`).
- Published the current Server API from source to a fresh Linux x64 directory and prepared `artifacts/AstatRadon-Server-Release-0.5.0-overhaul-r2-preparation.zip`. SHA-256: `F70002C29229A71382BC336BD8300640B49DA0534F17C0A2F7433E46489232DE`. Its manifest covers 58 API and 65 Website files; all manifest hashes and the Desktop/Website archive hashes match, and no PDB or secret-looking files are present. This remains a local preparation artifact; production API/database were not changed.


## 2026-12-01 · Gateway r13 site and desktop refresh

- Rebuilt the self-contained Windows x64 Desktop package with Launcher `overhaul-20261201-r13`; sign-in and registration password visibility controls were inspected in the packaged app.
- Desktop `artifacts/AstatRadon-0.5.0-win-x64.zip`: 149,006,436 bytes, SHA-256 `C5B62F035ED7B3B7FDC4D70FA06A3EF446D872DE9BA85512C0CFDDCD2AF07D03`.
- Website candidate: 69 files, SHA-256 `B424C65181F6840DAFC20402292A99D2DB21F89176CB542581BE5DB966767DC1`; its 12 parts total 149,006,436 bytes and its manifest matches the Desktop SHA-256.
- Deployed static release `/srv/astatradon/releases/site-20261201-gateway-r13/root`; all 69 file hashes verified before atomic activation. Root-only backup: `/srv/astatradon/backups/site-deploy-20261201-gateway-r13`.
- HTTPS checks returned 200 for homepage, Workspace, Control Center, reset page, reset/localization assets, release manifest, API health, and all 12 download parts. Production API, Nginx configuration, environment, and PostgreSQL were not changed.
- Website localization, evidence vault, Intel routing, investigation tools, and web configuration audit checks passed. Broad release audit remains open.
- Server preparation: `AstatRadon-Server-Release-0.5.0-gateway-r13-preparation.zip` · SHA-256 `102A0E15806FEB7D28C093794CD6C83CE416011010F35C2AC661DA8B795D34E8` (58 API files; 69 Website files; per-file manifest verified; no PDB/secret entries).

## 2026-12-01 · 0.5.0 overhaul64 local candidates

- Rebuilt the portable Windows Desktop with the current source and existing Launcher r13. Release build completed with 0 warnings/errors, the Desktop smoke suite passed, and packaged Launcher `--inspect` exited 0. Desktop ZIP SHA-256: `C240E12929F9B87A459ABBD438A903D5CAD8D423079A09B7EE3F14C378DA9C21` (149,006,429 bytes).
- Built the matching 12-part Website candidate; all five website behavior checks and JavaScript syntax checks passed. Website ZIP SHA-256: `036A2798742F3E603B87B4A534BF5D14B31124E55E7D168357FC63CCFC5A1D17`. The 12 parts match the Desktop archive size and checksum.
- Prepared a Linux x64 API + Website + Desktop release bundle with a verified per-file manifest and no PDB/secret-looking entries. Server preparation ZIP SHA-256: `75604478B4888C6AA043DCA91CD13AB92A776EC9A17F8EF5AC1DA9CE737B7E64`.
- Local candidates only. Production still serves `0.5.0-confirm-r1`; this update did not contact or change the API server, environment, Nginx, or PostgreSQL. Remaining UI/security, hardware TPM, production MFA-key backup/restore and release-acceptance gates remain open.

## 2026-12-01 · Workspace certificate intelligence compatibility · 0.5.0 Beta

- Confirmed the live API returns HTTP 405 for certificate-search JSON POST and accepts the legacy same-origin GET form (invalid test domain returns structured HTTP 400). Workspace and public Tools now retry as GET only after POST returns 405; other failures keep their original error handling.
- Restored valid JavaScript in the GitHub `website/tools/tools.js` source after finding captured console truncation text committed at its start and mid-function. Added a mocked same-origin fallback regression check. `scripts/Test-IntelRouting.cjs` and Node syntax checks pass.
- Built a new Website candidate with 12 Desktop chunks matching `AstatRadon-0.5.0-win-x64-overhaul64.zip` (149,006,429 bytes; SHA-256 `C240E12929F9B87A459ABBD438A903D5CAD8D423079A09B7EE3F14C378DA9C21`). Website ZIP SHA-256 `9A19F3EEB4322EEEC50271FE3061601A60D1CCCEEE8AC6326B5EAF53BC514653`. This is a local candidate pending the required compatibility/recovery checks; production has not been changed.

## 2026-12-01 · Nonlinear ASTAT progression and twelve ranks · 0.5.0 overhaul

- Replaced the fixed 100-XP level step with a cumulative nonlinear schedule. Existing XP totals are retained; level, rank, remaining XP, public profile, leaderboard, Academy, and CTF responses now share one server-side calculation.
- Added the full 12-rank progression from Recruit through Legend and Russian display labels for Desktop and website. Administrative permissions remain role-based and rank-independent.
- Release solution build passed with 0 warnings/errors. ServerChecks, Desktop Smoke, Website localization, and the complete isolated Community API/PostgreSQL suite passed; the API suite verified course/CTF awards, public profile, leaderboard, history, and fixture cleanup.


## 2026-12-01 · Nonlinear ASTAT progression · 0.5.0 candidate

- Added progressive XP thresholds and twelve server-authoritative ASTAT ranks; XP balances remain unchanged. Desktop, Website, public/private API profiles and tests use the shared rank model.
- Release build, ServerChecks, Desktop Smoke, website localization checks, and isolated Community API integration passed. Desktop archive SHA-256: `82D94BBBD7A9EEF34F418E3F147BEE0D902D7A179A4EA0E14333621A7C119902`; Website candidate SHA-256: `8854488BAB8BC8DC4D8E9A2FEE6DA0CBB315B485A3E03FD5E819320BB7687482`.
- Local candidates only; no production deployment.
# 2026-12-05 · Reduced motion accessibility

- Extended `prefers-reduced-motion` support across the public site, Control Center, and Community workspace. Repeated animations, transitions, and smooth scrolling are reduced for visitors who request less motion; API-served CSS copies are covered too.
- Added `tests/Website/test-reduced-motion.cjs`. All 15 Website regression scripts pass, and `git diff --check` passes. Published as site release `site-20261205-reduced-motion-r1` after backing up and verifying the prior CSS files; `/`, `/control/`, `/workspace/`, the three CSS assets, and `/api/health` passed live checks.
- Website candidate: `artifacts/AstatRadon-Website-0.5.0-20261205-motion1-candidate.zip` · 148,471,523 bytes · SHA-256 `11D40A02580D1E1A87760396AEE8283987D5FBAF255F1FEE5153B1E3991CD761`.
- Reconstructed the candidate's 12 download chunks and verified byte-for-byte size and SHA-256 against Desktop r8 (149,021,466 bytes; `5B945901983C24FE008DF2AFC964EAAD5578BEEA69D745FA8C1A2577D802CCE8`).
- Desktop Smoke now guards the existing Gateway reduced-motion preference: it loads and saves the persistent setting and stops the background timer when enabled. The full Desktop Smoke suite passed on Windows; the physical TPM branch remains unavailable on this host.
# 2026-12-05 · Owner-controlled support ticket reopening

- Added an owner-only API action that reopens resolved/closed support tickets, locks and updates the ticket in one transaction, returns 404 for another account's ticket, and notifies support staff. Website and Desktop clients expose the action only to the ticket owner.
- Corrected Desktop support assignment/status controls to use `ManageSupport`, so SupportAgent access no longer depends on the unrelated community-moderation permission.
- Added static contract checks and database-backed integration coverage for the owner/foreign-account boundary and status transition. The full Release build completed with zero warnings/errors; Desktop Smoke, ServerChecks, all 18 Website regression tests, JavaScript syntax validation, PowerShell parsing, and `git diff --check` pass. The database-backed test was added but has not yet been run against an isolated PostgreSQL cluster.
- ServerChecks also confirms the new endpoint is mapped and fails closed with HTTP 503 when no database is configured.
- Desktop candidate: `artifacts/AstatRadon-0.5.0-overhaul-20261205-r12-support-reopen-win-x64.zip` · 149,022,759 bytes · SHA-256 `4F84AADC914235F6BDB7E21B099877036F041B3C28847683E3AF291FD60FAE53`.
- Paired Website candidate: `artifacts/candidates/AstatRadon-Website-0.5.0-support-reopen-r13-candidate.zip` · 148,478,548 bytes · SHA-256 `95B6333F4D405DAEDC18BBB4763D7AE7FB33BEEB5AB02A02B1CF8470CBBAB681`. The 12 download parts reconstruct Desktop r12 at the exact size and hash, and the packaged support client matches canonical Website source. This remains a candidate; production Website/API deployment waits for isolated database verification and the existing release gates.

# 2026-12-05 · Support ticket satisfaction rating

- Added an optional owner rating (1–5) for resolved or closed support tickets, with a constrained nullable database column and an authenticated, owner-scoped API update. Open tickets return 409, other owners receive 404, and invalid ratings return 400. Website and Desktop show rating controls only after completion.
- The additive migration and endpoint were covered by the full isolated Community API/PostgreSQL suite, including anonymous denial, status/range validation, cross-account isolation, update, and persistence. The suite completed successfully against PostgreSQL 16.16 on loopback; the archive SHA-256 matched EDB's published checksum. Full Release build, Desktop Smoke, ServerChecks, all Website regression scripts, JavaScript syntax checks, PowerShell parsing, and `git diff --check` pass.
- Candidate source only. The live API does not expose the related support routes and release catalog metadata remains inconsistent, so production Website/API were not changed.

## 2026-12-05 · Support rating paired release candidates

- Built a versioned Desktop candidate from the rating-enabled source: `artifacts/candidates/AstatRadon-0.5.0-support-rating-r1-win-x64.zip` · 149,024,048 bytes · SHA-256 `D95CE4F98A6A0E17E9B5A0EBE877CD4BFF2863AE48DAE664FBC2C03FDC5CAFFC` (778 ZIP entries; no PDB files).
- Built `artifacts/candidates/AstatRadon-Website-0.5.0-support-rating-r1-candidate.zip` · 148,480,036 bytes · SHA-256 `E5CDD49A15751FD3593E6C572E95EAC01B81B6D85BCDC79B4F2CCBE74C0596FB`. Its support client matches canonical Website source, and its 12 download parts reconstruct the Desktop archive byte-for-byte, matching size and SHA-256.
- Published the current API source for Linux x64 and prepared `artifacts/AstatRadon-Server-Release-0.5.0-support-rating-r1-preparation.zip` · 158,243,428 bytes · SHA-256 `97203909ADC8D3D2780443942609AEEC79096CD3D052F915AAFF46F3C7DD8542`. All 60 API and 70 Website file entries match their size/SHA-256 manifest; `secretsIncluded=false`, with no forbidden secret-looking paths or PDBs.
- These are unaccepted local candidates. Production remains unchanged pending the API deployment/recovery gates and release-catalog reconciliation.

# 2026-12-05 · RDAP SSRF connection guard

- Added connection-time IP validation for IANA-selected RDAP registries: outbound connections are pinned to resolved global addresses, restricted to HTTPS port 443, and do not follow redirects or use proxies/cookies. TLS certificate validation still uses the original registry hostname.
- ServerChecks now covers private/public address classifications, DNS-to-loopback rejection, and alternate-port rejection. Release build, ServerChecks, Desktop Smoke, and full isolated Community API/PostgreSQL integration (including IANA RDAP lookup) passed. Linux API preparation paired with the current Desktop/Website candidates: `artifacts/AstatRadon-Server-Release-0.5.0-rdap-r1-preparation.zip`, 208,204,549 bytes, SHA-256 `9FC70B3573897764771A3778DDA6AC51D41E104EEE909EB7ACCEFA69041239A1`; 389 API and 70 Website file records, no PDBs or secrets. Production was not changed.
# 2026-12-05 · Quarterly seasonal leaderboard window

- Changed the API seasonal rank window from a rolling calendar-month boundary to the start of the current UTC calendar quarter. Overall rank history is unchanged; category-specific seasonal totals use the same quarter boundary.
- Full Release solution build succeeded with 0 warnings and 0 errors. Published a complete Linux x64 API directory (no PDBs), switched `/opt/astatradon/current` to `api-20261205-quarter`, and preserved the prior release. API health returned `ready` (HTTP 200); homepage and Workspace returned HTTP 200; API, Nginx, and PostgreSQL are active.
- A first single-DLL trial failed because the deployment requires the complete published dependency set; the previous DLL was immediately restored and health returned to HTTP 200 before the complete release was staged. The current API is healthy on the complete release.
- Applied the complete API's additive production schema migration after creating and verifying a root-only PostgreSQL backup. MFA and Device Trust tables now exist; roles remain Owner=1 and Admin=1. Provisioned the TOTP encryption key in the root-only API environment and confirmed the live process loaded the matching fingerprint; API health returned `ready`. No user has enrolled MFA or Device Trust. A DPAPI-encrypted backup was round-trip verified under the current Windows profile; it cannot be restored without that profile, so an independent protected backup remains a recovery requirement.

## 2026-12-05 · Revoke active sessions with trusted-device removal

- Single-device trust revocation now removes all active sessions associated with that device within the same database transaction. This closes the gap where a revoked device could keep using an already-issued access/refresh session.
- Added an isolated PostgreSQL integration assertion for trusted login → explicit revoke → session HTTP 401. It was not run because this worktree lacks the isolated PostgreSQL binaries, credentials, and data directory. No production account was used.
- Release solution build passed with 0 warnings and 0 errors; ServerChecks and Desktop Smoke passed. No schema migration was required.
- Published API archive `artifacts/candidates/api-device-revoke-20261205.zip` (9,783,909 bytes; SHA-256 `A2F6DAB9A8D26394EE7042BBB513BAD65B1066871CB19DCFAE072596DAE692C7`). Production health is HTTP 200 (`ready`); homepage and Workspace are HTTP 200, and API/Nginx/PostgreSQL are active. Previous API release and rollback symlink were preserved.
# 2026-12-05 · Production release catalog synchronized

- Reconciled the production API release catalog with the active public download manifest: `0.5.0 Beta` now points to the exact r10e Desktop archive currently served in 12 website parts (149,011,451 bytes; SHA-256 `DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669`). The older `0.4.83` entry remains available.
- Verified `/api/releases` returns both entries and the new 0.5.0 hash/size. Newer Desktop r21 remains a local candidate; the VPS has only about 114 MiB free, below the archive size. No production files were deleted: all five approved staging paths were already absent.
# 2026-12-05 · Workspace active cases and Arsenal widgets · r24

- Extended the configurable Desktop Overview with active local cases and the existing Arsenal recent/favorites lists. Case titles/statuses and tool labels come from the local database/settings; hidden widgets are not fetched. Empty, disabled-history, and unavailable-storage states are explicit.
- Desktop Smoke passed, including guards for both persisted Arsenal lists and active-case wiring. Desktop Release build succeeded with 0 warnings and 0 errors.
- Desktop candidate: `artifacts/AstatRadon-0.5.0-overhaul-20261205-r24-workspace-widgets-win-x64.zip` (149,047,218 bytes; SHA-256 `2D906A58165B0D1CA47307B26099260800DA10394627B19335E8E7C35764FB29`). Paired website candidate: `artifacts/candidates/AstatRadon-Website-0.5.0-r24-workspace-widgets-candidate.zip` (SHA-256 `30C6A9A883D0A99E61CD4C6C1D437EDA9FDF6E3312BB8901201783910FD41E73`); contains 12 parts for the exact Desktop archive. Production still serves r10e; VPS capacity is below the new archive size.

# 2026-12-05 · Workspace case manager and research notes

- Replaced the web Arsenal's placeholder Case Manager and Research Notes text dumps with structured browser-local records. Cases support title, summary, open/paused/closed status, edits and confirmed deletion; notes support edits, deletion, and optional case linkage. Removing a case detaches its notes rather than deleting them.
- Extended the existing `astat.local.investigations.v1` store additively. Older v1 records and backups without the new collections still load/import; case and note records are bounded, validated on import, and included in the existing non-destructive JSON backup/merge flow. No network request or server-side account store was added.
- Synchronized the two Workspace scripts and cache-busted entry point into the API's canonical `wwwroot` mirror.
- All 19 Website regression scripts passed; 23 Website JavaScript files passed `node --check`; the new storage tests cover case/note CRUD behavior, legacy data, backup merge, and safe note detachment. Candidate: `artifacts/candidates/AstatRadon-Website-0.5.0-case-manager-r1-candidate.zip`, 148,506,338 bytes, SHA-256 `D0DF91E24F2D1E3124286C39B5524A55FD76F7AC45B33AB95990ABE559554D3D`. Its 12 Desktop download chunks reconstruct r27 exactly (149,048,727 bytes; SHA-256 `D3CA6918169C03EB9BB80594A02097047A5962055B444DD1753EB98A64E42762`).
- Publication is tracked in `docs/SITE_DEPLOYMENT.md`; the public release manifest remains on its previously published archive until a separately accepted Desktop release is ready.
# 2026-12-05 · Workspace: русские сообщения об ошибках · сайт

- Опубликован проверенный статический hotfix: Workspace теперь показывает локализованные сообщения только для известных ошибок валидации; неизвестные backend-ошибки остаются обобщёнными.
- Изменения опубликованы с root-only резервной копией `/srv/astatradon/backups/site-api-errors-r1-before-20261205` и SHA-256-проверкой payload и исходного набора файлов.
- Главная, Workspace, карта, локализация, Workspace JS и API health ответили HTTP 200. API и Desktop релиз не менялись.
- Проверка одобренной очистки VPS: пять ранее названных каталогов `release-0.4.83-20261130{b,c,e,f,g}` уже отсутствуют в `/srv/astatradon` и `/opt/astatradon`; удаление не выполнялось. Другие каталоги сохранены.
# 2026-12-06 · Paired 0.5.0 candidate refresh · r28

- Rebuilt the portable Desktop package from the current Release source and regenerated the Website Beta download manifest/chunks so both artifacts refer to the same Desktop archive. No production files or data changed.
- Desktop archive: `artifacts/AstatRadon-0.5.0-overhaul-20261205-r28-desktop-status-localization-win-x64.zip` (149,048,753 bytes; SHA-256 `FF2393F7E3F7A38C6EA5FD9738F308358CA6319615F1C079CF16F295A88CF066`). Website candidate: `artifacts/candidates/AstatRadon-Website-0.5.0-r28-desktop-status-localization-candidate.zip` (148,507,143 bytes; SHA-256 `FB920E0F2E83422B993B50F75D40347CEBA322D6F900011469F7DD89CD301B35`).
- The Website release manifest has 12 parts; independently streaming them in order reproduced the Desktop archive SHA-256 exactly. Desktop Smoke passed, and all 19 Website regression scripts passed. This refreshes candidate evidence only; production release gates and the paired 0.5.0 acceptance remain open.
- After the owner supplied the PuTTY key location, a fresh fingerprint-pinned SSH check on December 6 confirmed all five specifically approved staging paths were still absent; no deletion was needed or performed.

# 2026-12-06 · r28 Gateway visual review

- Reviewed sign-in, registration, and password recovery in the local r28 Desktop candidate at the captured 1920×1080 viewport. Forms were centered and unclipped, and registration showed its initial password guidance. No credentials were entered or forms submitted.
- Standard window controls did not reduce the captured app surface below 1920×1080; smaller-window and alternate-DPI verification remain open.
# 2026-12-06 · Arsenal Tools Russian localization · Website candidate r32

- Published Russian navigation and labels for all 15 tools at `/tools/`; stable tool keys and deep-link routing are unchanged. The cache-busted `tools.js` URL is `20261206-tools-localization-r1`.
- Built `artifacts/candidates/AstatRadon-Website-0.5.0-r32-tools-localization-candidate.zip` (SHA-256 `4CF48D6B98AB9CF3AE3CE8787A20D85D35E82D7DB7061E9F095538A8CD8D5A3E`) paired with Desktop r31. Reconstructed all 12 package chunks: 149,051,601 bytes, SHA-256 `B86D292479FB366BE262FFC7BD6C7B1F28483134135BEA400DAC4D7C090FBB83`, matching the Desktop archive. Candidate manifest contains the localized page and current script cache key.
- All 21 Website regressions pass. Live `/`, `/tools/`, cache-versioned script, and `/api/health` returned HTTP 200; API reports `ready`, CSP/HSTS remain enabled. Production update was static Website content only; API, database, release catalog and user data were unchanged.
- Ran `dotnet list AstatRadon.sln package --vulnerable --include-transitive`; none of the eight solution projects reported packages with known NuGet advisories. This does not replace a broader security audit.
- Refreshed the current Linux x64 API candidate from source and prepared `artifacts/AstatRadon-Server-Release-0.5.0-20261206-r32-tools-localization-preparation.zip` (208,313,638 bytes, SHA-256 `7F7A5A1E90F44D466B9A88A53B9F1BB14AB3EC31294274B5E1728495BB62E757`). Its 393 API and 70 Website file entries match their SHA-256 manifest; `secretsIncluded=false`, with no PDB, key, environment, or database-dump files. The manifest binds it to Desktop r31 and Website r32.
- Full Release solution build succeeded with 0 warnings/errors. `AstatRadon.ServerChecks`, Desktop Smoke, all 21 Website regressions, and the isolated Community API/PostgreSQL suite passed. This is local release preparation only; production API/database and release catalog remain unchanged.
- Post-deployment route smoke-check returned HTTP 200 for `/`, `/tools/`, `/workspace/`, `/control/`, `/status/`, `/api/releases`, and `/download/release.json`; `/api/health` remains `ready`, and CSP/HSTS are present. A computer-use visual capture timed out during helper startup, so the rendering check remains open.
- Read-only SSH with the user-provided key confirmed that the five specifically approved staging directories are already absent. VPS root has 84,615,168 bytes free, so the paired Desktop candidate cannot be staged; no server files were deleted or uploaded.
- Follow-up live visual review used Chrome device emulation at 390, 600, 768, 1280, and 1920 CSS px (DPR 1). The document and main content do not exceed the viewport; at 390 px the title wraps and navigation/form controls fit. Live `/tools/tools.css` matches source SHA-256 `791415E02F1CEF238EE5A3B7D8F631F38CF3B527FD7E6B7185DBD5E0C167C383`. This supersedes the earlier unverified capture note for this page only; no site source changed.
- Expanded live responsive checks to 15 public routes at 390 and 1280 CSS px (30 route/width checks, zero horizontal overflow). Visually inspected the unauthenticated Workspace and Control Center login forms at 390 px; both fit, with no credentials entered. This does not cover authenticated screens or interaction flows.

# 2026-12-06 · Moderator audit-log denial regression

- Added an isolated Community API authorization assertion that a Moderator receives HTTP 403 from `/account/admin/audit` because the role lacks `ViewAuditLogs`.
- The complete isolated Community API/PostgreSQL integration suite passed against PostgreSQL 18.6, including this HTTP 403 assertion. Test fixtures were cleaned and local services were stopped. Production was not used or changed.

# 2026-12-06 · Approved staging path recheck

- Using the user-provided PuTTY key and the previously confirmed host fingerprint, a fresh read-only SSH check found all five approved staging paths (`release-0.4.83-20261130b/c/e/f/g`) absent under `/srv/astatradon/staging`. No deletion was needed; no other paths were touched.

# 2026-12-06 · Achievement catalog coverage guard

- ServerChecks now inspects the runtime achievement catalog and requires at least 60 unique definitions with non-empty titles, descriptions, categories, conditions, icons, and one of the seven supported rarities. The current catalog reports 64 entries.
- `dotnet run --project tests/AstatRadon.ServerChecks -c Release` passed, including existing permission, MFA, RDAP, rank, and fail-closed checks. This is local verification; production was not changed.

# 2026-12-06 · Public achievements page localization

- Replaced the English achievements heading, navigation labels, rank eyebrow, footer label, and Owner reference with Russian copy. Added explicit source-level localization regression assertions.
- All 21 Website regression scripts passed. The paired Website r33 candidate uses Desktop r31, has 12 download chunks, and archives to 148,511,863 bytes with SHA-256 `11D0F71B8F4FE77A9DC8C9560F89E709A3CE6244CA0E5BD787BF608907330F7F`.
- Published only `/achievements/index.html` to the main site after creating an exact rollback copy at `/srv/astatradon/backups/site-achievements-russian-f792103/achievements/index.html`. Live backup SHA-256 `803245F0A97D898C872206D93AB0A2719255B96AFB0A6B309274736A88E29338`; live file SHA-256 `03337A6ABD1E388C269EA329DECABB7BFAE6E7D4ACEA14D3D179CC169B3E00B6`.
- HTTPS verification: achievements page and homepage returned 200, page showed the Russian heading and no old English heading, API health returned `ready`, and CSP/HSTS remained present. This is a narrow static-page update; 0.5.0 Desktop/API release gates remain open.


# 2026-12-06 · Paired candidate integrity refresh

- Rebuilt the Website candidate r34 against Desktop r31 after the public-copy update. Its 12 package parts reconstruct the exact 149,051,601-byte Desktop archive (SHA-256 `B86D292479FB366BE262FFC7BD6C7B1F28483134135BEA400DAC4D7C090FBB83`). Website archive SHA-256: `93880A16878AC74F06670D10EE28CFE845A1E75EC1D966F4153D78D520219349`.
- Re-prepared the paired Linux x64 API/site bundle: `artifacts/AstatRadon-Server-Release-0.5.0-rolecap-r2-public-copy-r34-preparation.zip`, SHA-256 `4E40A2A4BBDE02F70A56635637A3D7F4E8DDDA7C27FCA07FC32CD41374CE342D`. The embedded manifest binds Desktop r31 and Website r34. All 396 API and 72 Website file entries match their declared size and SHA-256; no forbidden secret/key/environment/database-dump/PDB entries were found and `secretsIncluded=false`.
- These remain local candidates. No production release metadata or API was changed; documented capacity and acceptance gates remain open.

# 2026-12-06 · Administrative route authorization audit

- Current server source declares 42 `/account/admin/*` routes. The isolated API suite derives that count, requires a one-to-one mapping from every route/method to an authorization probe, and asserts unauthenticated denial plus 403 for Member and unconfigured Owner on every route.
- Reviewed Owner-only release, roadmap, incident, and cross-account Academy progression handlers: each authenticates and verifies the configured Owner identity. Delegated handlers use explicit capability checks; role priority alone is not authorization.
- The isolated PostgreSQL tooling/data are absent from this checkout, so no live suite run was made in this audit turn. Previously recorded full integration results remain the runtime evidence. Broader P0 review and runtime gates remain open.

# 2026-12-06 · Full verification on rebuilt Release solution

- `dotnet build AstatRadon.sln -c Release --no-restore` succeeded with 0 warnings and 0 errors (12m 36s). `AstatRadon.Smoke`, `AstatRadon.ServerChecks`, and all 21 `tests/Website/test-*.cjs` scripts passed.
- Re-ran `scripts/Test-CommunityApi.ps1` against the freshly rebuilt API and the isolated PostgreSQL 18.6 cluster on loopback. Exit code 0. The suite verified migrations and existing CTF-row preservation; one-to-one classification of 42 admin routes, 68 Community routes, and 67 Program routes; capability/ownership boundaries; MFA and Device Trust replay, rotation, revocation, strict-IP and reset behavior; Support attachments/reopen/ratings; Nexus/Forum; achievements, rank, Academy/CTF; profile image validation/privacy; public intelligence input bounds; security headers; and authentication throttling.
- Post-run SQL found zero test-prefixed accounts and zero matching support attachment fixtures. The isolated PostgreSQL cluster was stopped. Production was not used or changed.
- This runtime verification does not close TPM-backed startup validation on TPM hardware, independent off-profile recovery of the production TOTP key, authenticated desktop visual review, or final paired release acceptance.
# 2026-12-06 · Read-only production reconciliation

- Confirmed SSH access with the previously pinned host fingerprint. The five specifically authorized 2026-11-30 staging paths are already absent; no production files were deleted.
- Read-only checks: public homepage and `/api/health` return HTTP 200; API, Nginx, and PostgreSQL are active. The public release catalog still advertises 0.5.0 Beta r10e. VPS root has only 131,977,216 bytes available, so no release was deployed or catalog changed.
- The local r33 Desktop, Website, and server candidates remain unpublished pending full release acceptance and adequate production storage.

# 2026-12-06 · r33 Desktop visual spot-check

- Launched the exact local r33 portable candidate and visually inspected its ASTAT Gateway at the available 1920×1080 desktop size. The login panel, labels, fields, and actions fit within the screen; the fields were empty and no clipping or visible error was present.
- This verifies only the unauthenticated startup view at the current display configuration. It does not verify authenticated screens, keyboard traversal, smaller windows, or another physical DPI setting. No credentials were entered and no production state changed.

# 2026-12-06 · Canonical Website checks and public profile awards

- Redirected Website regression checks from the archival `website/` copy to the maintained `sites/astatradon/src/` tree. Workspace checks now compare the exact API-served copies, closing a false-green path.
- Restored Username Research as a manual, opt-in link builder for GitHub, GitLab, and Reddit. The app validates and encodes the query, does not fetch provider results, and states that opening a link sends the query to that provider.
- Added distinct colors for all seven achievement rarities, explicit seasonal/limited expiry labels, UTC award dates on public profile badges, and enough profile slots for catalog growth; the live API currently returns 64 awards.
- All 21 Website regression scripts passed. The r33 website candidate was rebuilt and streamed into 12 parts; reconstruction matched the 149,051,690-byte Desktop r33 archive SHA-256 `C106148F4E2109358A700467626C73D2CF09EBA34E6A627C394A6DE975CBC184`.
- Website candidate SHA-256 `AED9B24E6F33D4B4E7BAB1A1BB5A7847FA07517E712DFAF66D0720C7F43B4D8F`; paired server preparation SHA-256 `A28D3CAFE983566C51DC1901C855665ADC13A910D9410F9FA6879F5240EF923A`. Its manifest verifies 396 API files and 72 Website files, matching Desktop/Website hashes, and `secretsIncluded=false`. These remain local candidates; production was not changed.


## Website r33 auth form credential clearing · 2026-12-06

- Workspace now clears the password input immediately after a successful login response and again on logout. Added a regression check for both transitions and parity between canonical Website and API-served Workspace assets. All 22 Website regression scripts passed.
- Published the two Workspace assets in immutable root `/srv/astatradon/releases/site-20261206-r33-auth-clear-r1/root`, preserving the previous root as `/srv/astatradon/current.rollback-r33-auth-clear-r1` and exact asset backup at `/srv/astatradon/backups/site-r33-auth-clear-20261206`. Nginx configuration check passed before and after the atomic switch.
- Live manual check with the authorized test account: sign-in succeeded, password field was empty while authenticated, logout reported server session revoked, and password field remained empty afterward. No profile or community data was changed and no messages were sent. HTTPS Workspace, versioned script, and API health returned 200.
- Website candidate SHA-256 `7675D5FD369CD6EE755D23FBB7BB628A9899EA61FDB851055EB64B27D5B5335B`; paired server preparation SHA-256 `88C7027C15EEF90CB7A5BFF47634AD87C2DADAF06C5D2188B194CD1A8E7DDA4B`. Website parts reconstruct the exact Desktop r33 archive; server manifest verifies 396 API and 72 Website files and declares `secretsIncluded=false`. These remain candidates; release catalog/API/database were not changed.

### Публикация Website кандидата r40 · 2026-12-06

- После очистки восстанавливаемого APT download cache опубликованы Website-страницы кандидата r40. Чтобы сохранить согласованность с API release catalog, активный сайт теперь использует root `/srv/astatradon/releases/site-20261206-0.5.0-r41-release-catalog-align-r1/root`: страницы r40 сохранены, а static manifest и 12 частей загрузки соответствуют принятому API Beta r10e. Полный r40 Website root сохранён.
- Все 72 Website-файла r40 были проверены по SHA-256 до переключения; восстановленные 13 release-файлов сверены с сохранённым прежним сайтом. `nginx -t` прошёл. Внешние проверки: `/` — 200, `/api/health` — `ready`, static manifest точно совпадает с API release entry r10e по SHA-256 и размеру, все 12 частей — 200 с ожидаемым размером.
- API release catalog и API/БД не менялись. Экранный acceptance r40 отложен до возвращения пользователя; общая приёмка платформы не завершена.

# 2026-12-06 · Реализованы URL Encoder и IOC Lookup в Workspace

- Исправлены два инструмента каталога, помеченные Ready, но фактически не имевшие обработчика: URL Encoder теперь кодирует/декодирует компонент через encodeURIComponent/decodeURIComponent; IOC Lookup локально извлекает кандидаты URL, доменов, IPv4 и hex-хэшей. Оба ограничивают ввод 1 МиБ; IOC Lookup явно сообщает, что репутация не проверяется и сетевые источники не запрашиваются.
- Все 34 инструмента со статусом Ready имеют реальное действие. Полный набор из 23 Website regression checks прошёл; `node --check` прошёл для canonical и API-served Workspace JS; Release solution build завершился с 0 предупреждений и 0 ошибок, ServerChecks и Desktop Smoke прошли.
- Website candidate `artifacts/AstatRadon-Website-0.5.0-r41-workspace-tools-candidate.zip`, SHA-256 `6882AB1801B627173B16CFD457EE96E39767390E0BD5A2F7D8D6629F5E82F09D`; он остаётся привязан к API-listed Desktop Beta r10e и его манифесту.
- Опубликованы только Workspace HTML/JS: активный root `/srv/astatradon/releases/site-20261206-0.5.0-r42-workspace-tools-r1/root`; root-only backup `/srv/astatradon/backups/site-r42-workspace-tools-20261206`. Live Workspace и JS вернули 200, SHA-256 JS совпал с кандидатом, API health — `ready`; HSTS/CSP присутствуют. API и PostgreSQL не менялись; GUI acceptance отложен.
# 2026-12-06 · Русские подписи каталога Workspace · r43

- В веб Workspace локализованы подписи всех восьми категорий и 51 названия инструмента. Стабильные английские внутренние ключи сохранены для запуска, подсказок и глубоких ссылок; поиск принимает русские и английские названия.
- Зеркало Workspace в API совпадает с каноническими файлами сайта. Все 23 веб-регрессионных теста прошли.
- Публикация: `site-20261206-0.5.0-r43-russian-workspace-r1`; снимок прежних файлов с проверенной SHA-256 ведомостью: `/srv/astatradon/backups/site-r43-russian-workspace-20261206`; откат: `site-20261206-0.5.0-r42-workspace-tools-r1`.
- Live `/workspace/` и версия скрипта вернули HTTP 200; SHA-256 скрипта совпадает с исходником; API health — `ready`; HSTS/CSP присутствуют. API, база данных, каталог выпусков и пользовательские данные не менялись.

## Support ticket priority selection · 2026-12-06

- Website and Desktop ticket creation now offer Normal, Low, High, and Urgent. The API validates the allowlist, defaults older clients to Normal, and persists the requested priority.
- Full Community API/PostgreSQL integration passed on the isolated loopback cluster (451 assertions), including invalid-priority rejection, saved High priority, and Normal default for older requests. The full Release build completed with 0 warnings/errors; ServerChecks, Desktop Smoke, and all 24 Website scripts passed.
- Production is live at `/srv/astatradon/releases/site-20261206-support-priority-r1/root` and `/opt/astatradon/releases/api-20261206-support-priority-r1`; rollback targets are retained. The API reports `ready` with build hash `80C3C7CAA9CCAAB7AE1AF5A5B85C3EBD8534E0CA86DB8083B40307959ED61A4F`; live Support HTML/JS SHA-256 match source.
- Root-only snapshots at `/srv/astatradon/backups/support-priority-20261206-r1` and `/opt/astatradon/backups/support-priority-20261206-r1` passed SHA-256 checks; the PostgreSQL dump is 274,131 bytes (`66BBB7DA1482593D977907C3F6676FEC30E9CDC515C8FFF7908B1127A6058736`) and `pg_restore -l` passed. No database rows were used for tests; migration markers and release manifest/catalog remain unchanged.
- Source and release records are published on the GitHub development branch. The portable Desktop download was not replaced; visual Desktop acceptance remains pending while screen use is paused.
# 2026-12-06 · Изолированная CORS/CSRF boundary-проверка API

- Полный Community API/PostgreSQL integration suite прошёл на изолированной loopback-базе. Добавлена проверка, что preflight с постороннего origin не получает CORS-разрешения, bearer-токены в cookies не аутентифицируют запрос и проба не меняет сессию.
- Production не использовался; PostgreSQL и тестовый API после прогона остановлены. Это HTTP-проверка браузерной границы, не визуальная приёмка и не penetration test.
# 2026-12-06 · Обновлённая связка кандидата Website/API/Desktop

- Пересобран Website-кандидат из актуального maintained source после r43: `artifacts/candidates/AstatRadon-Website-0.5.0-r43-current-20261206-candidate.zip`, 148,557,194 байт, SHA-256 `E7FAF78D7CCE3342D2F3A81DFA28868038CD1E625352B474F171AFAAB90F9EAA`. Все 12 частей по-прежнему восстанавливают Desktop `support-priority-r1` (149,063,069 байт; SHA-256 `8AE79A53F7D428A8F813E2FB7BB20AECCCD6AB382B3C88868BBE2140B17423AE`).
- Пересобрана server preparation `artifacts/AstatRadon-Server-Release-0.5.0-r43-current-20261206-preparation.zip`, 158,483,360 байт, SHA-256 `F2B95C890E5E2E0A88763F86A6448ACAAC53CDE32940C926FA53B7E790A8DA10`. Связаны Desktop/Website архивы и API build `80C3C7CAA9CCAAB7AE1AF5A5B85C3EBD8534E0CA86DB8083B40307959ED61A4F`; 69 API и 72 Website hash/size-записей, `secretsIncluded=false`, PDB отсутствуют.
- Обновлены release-досье и общий чек-лист. Это локальная связка кандидата; production и публичный download catalog не менялись, визуальная и прочие release-приёмки остаются открытыми.
- Read-only HTTPS-проверка подтвердила 200 для главной, Workspace, Control Center, API health и release endpoints. SHA-256 трёх live JS-файлов совпадает с исходниками; API health — `ready`. Production API catalog и `download/release.json` согласованы между собой на старом r10e (149,011,451 байт; SHA-256 `DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669`), поэтому r43-кандидат с новым архивом намеренно не публиковался.

# 2026-12-07 · Production capacity recheck

- Read-only VPS check: API, Nginx, and PostgreSQL are active; health is ready. Root has 135,700,480 bytes free, below the 149,063,046-byte Desktop package size before staging or rollback overhead. The fresh candidate was not deployed; production remains on the verified existing release pending storage capacity and visual acceptance.

## Owner release metadata editor · 2026-12-07

- Added an Owner-only `PUT /account/admin/releases/{id}` API operation with parameterized SQL, transactionally coupled `release.updated` audit records, 404 handling for missing/withdrawn rows, and 409 handling for duplicate versions. The existing unique version constraint remains the final concurrency guard.
- During schema review, corrected the audit write to keep `admin_audit.target` NULL (it is a UUID account FK) and store `release:<id>` in the audit reason, matching existing event conventions. Expanded integration coverage to verify duplicate conflicts do not modify release metadata and to clean up audit fixtures using that schema.
- Added edit/cancel controls to the Control Center release catalog. Withdrawn rows cannot be edited; form limits now match server validation. The Server project now copies the canonical Control Center HTML as well as JavaScript before build, preventing its API-served page from drifting from the website source.
- Release solution build passed with 0 warnings/errors; all 24 Website regressions, ServerChecks, Desktop Smoke, and PowerShell harness syntax validation passed. Control Center gzip/Brotli outputs were regenerated and hash-verified. The PostgreSQL integration harness could not run because this checkout has no `.tools/services` local test cluster or credentials file; no production API was used for this test.
- Website candidate `artifacts/candidates/AstatRadon-Website-0.5.0-owner-release-edit-20261207-r1-candidate.zip`: 148,848,333 bytes, SHA-256 `4F4C6B54FE6F39665A941FC38F80F75202E019314BC1FF32067FCE2CA8BDDF6C`. The first server prep r1 was invalidated before publication after the UUID audit-target mismatch was found. Corrected server preparation r2 `artifacts/AstatRadon-Server-Release-0.5.0-owner-release-edit-20261207-r2-preparation.zip`: 158,873,501 bytes, SHA-256 `AD4D1EECD5954D6065622EC3A22FB1503C995F1178B4DB003FF6396BAAF1BFD9`; bundle verification passed for all 68 API, 72 Website, 11 notice/license payload files and all 12 Desktop chunks. API DLL SHA-256 `9872A52B285C6191054F22C7A76D8AAADD596A35731129E98853B9124F0BF992`.
- These are local candidates only. Production remains unchanged pending isolated PostgreSQL integration, user-authorized visual review, and enough VPS disk headroom for a backed-up paired publication.
- The user-provided test account completed an API sign-in (HTTP 200), logout (204), and post-logout refresh denial (401); credentials were not copied into logs or documentation.
## Control Center release URL hardening · 2026-12-07

- The Owner release editor now validates stored download URLs before setting a link destination. Same-origin `/download/` paths and HTTPS URLs without embedded credentials are accepted. Invalid schemes, credentialed URLs, and path traversal render as disabled text.
- Added executable regression checks for allowed and rejected URL classes. All 24 Website test scripts passed. Source and API-served copies plus gzip/Brotli variants are synchronized.
- Published Website-only immutable root `site-20261207-control-release-url-r1` with a verified root-only backup and rollback target. Live route, API health/catalog, manifest, served JavaScript hash, Nginx syntax, and security headers passed. No API binary, database, account data, Nginx configuration, or release package changed. GitHub commit: `9b6219b`.
## Intelligence map reference URL hardening · 2026-12-07

- Validated third-party RDAP and threat-feed reference URLs with the browser URL parser before storing them as map destinations. HTTPS, a hostname, and absence of embedded credentials/control/whitespace are required; invalid records are skipped. Advanced the script cache key.
- Added behavioral regression cases for invalid schemes, protocol-relative URLs, credential-based host masking, whitespace, and valid HTTPS. All 24 Website regression scripts and the JavaScript syntax check passed.
- Published Website-only immutable root `site-20261207-intel-safe-ref-r1` with a SHA-256 verified prior-file backup and rollback target. Live map HTML/JS, API health, and security headers passed. GitHub commit: `11b04eb`.
## Server-side release URL validation · 2026-12-07

- Extracted release download URL validation into `ReleaseDownloadUrlPolicy` and reject encoded local paths, traversal segments, ambiguous empty segments, backslashes, and credential-masked/non-HTTPS authorities.
- Added executable ServerChecks for allowed/rejected URL classes and unsafe URL POST probes to the isolated Community API integration harness. Release solution build passed with 0 warnings/errors; ServerChecks passed; integration script parsed successfully.
- The current checkout does not contain `.tools/services/local-pg.xml`, `pg_ctl`, or `psql`, so the route integration probes could not be run and the API DLL was not yet deployed. The public website already enforces its client-side link guard. Server publication remains outstanding.
# Nexus account blocking · 2026-12-07

- Added authenticated per-user community block/unblock APIs and additive `chat_user_blocks` storage. Channel history and search reciprocally filter blocked participants. Workspace Identity now lists and unblocks participants, and message cards offer block controls. New script and stylesheet URLs are cache-busted.
- Validation: Release solution build (0 warnings/errors), ServerChecks (including all four routes returning 503 without a database), all 25 Website checks, and 482 PASS assertions in the isolated Community API/PostgreSQL run. Block self/duplicate handling, reciprocal filtering, search, and unblock restoration passed. Five external DNS/RDAP checks were marked degraded on provider HTTP 504; no fabricated result was counted. Test fixtures were removed and the loopback test database stopped.
- Published Website/API roots `site-20261207-nexus-blocks-r1` and `api-20261207-nexus-blocks-r1`; rollback roots and a verified PostgreSQL dump are recorded in `docs/PRODUCTION_RELEASE_0.5.0.md`. API is healthy at build `F4C2D415397D6F212DEAF386A29404F07414CB6BF3A3EB14A2433D3BF10B4CD7`. Public release metadata and Desktop package are unchanged. GitHub commits: `7589574`, `2102725`.
- Refreshed Website and Linux API preparation candidates against Desktop r3. Cross-archive verification passed for all 821 Desktop entries, 12 exact Website chunks, and 70 API/74 Website/11 notice manifest entries. The local candidate hashes and 4,063,121,408-byte current VPS free-space reading are recorded in the release log; the public Desktop package remains unchanged.

# TOTP secret length validation · 2026-12-09

- Require the RFC 6238 20-byte secret size at both AES-GCM protection boundaries. Authenticated but malformed ciphertext with a shorter plaintext now fails closed and clears the decrypted bytes.
- Added direct regressions for invalid input and a valid tag over a non-standard plaintext length. `AstatRadon.ServerChecks` passed; production was unchanged and a static Website refresh was unnecessary because no Website assets changed.

## Featured achievement ownership validation · 2026-12-10

- The profile update endpoint now checks each requested featured achievement against the authenticated account's server-earned records. A client cannot claim an unearned badge by sending a valid catalog code; null codes receive HTTP 400 instead of throwing. Rejected updates leave saved profile data intact.
- Release solution build passed with 0 warnings/errors. `AstatRadon.ServerChecks`, `AstatRadon.Smoke`, and the full isolated Community API/PostgreSQL suite passed. Regression probes verified unearned and null codes are rejected and pre-existing featured badges remain unchanged; generated fixtures were absent after cleanup, and test API, PostgreSQL, and Mailpit listeners were stopped.
- This change modifies the shared API only; Website source and production services were not changed. Production deployment remains gated by the VPS memory threshold.

## Device Trust revoke cleanup · 2026-12-09

- Fixed local credential cleanup on Device Trust revocation: revoking the current device or all devices now removes any persisted Remember Me refresh session before turning the trust setting off.
- Desktop Smoke and Release build passed (0 warnings/errors). Refreshed local paired Desktop, Website, and server-preparation archives; bundle checks verified manifests, 12 exact download chunks, complete notices, and no secrets/PDBs. Candidate hashes and the production publish gate are recorded in `docs/PRODUCTION_RELEASE_0.5.0.md`.
- Fresh candidate showed the Gateway and confirmed API connectivity on the secondary display. The authorized test-account sign-in succeeded with an Administrator role, then sign-out returned to Gateway; no profile data changed and no trusted device was enrolled. Production Website/API were not modified because VPS capacity is still below the API deployment guard.

# 2026-12-10 · Workspace result actions

- Added copy, text-download, and explicit local-investigation save actions to web Arsenal tool dialogs. Actions enable only for a successful current result; a new run clears prior actions. Notes above the local 4,000-character limit are refused without truncation.
- Website and API-served Workspace bundles remain byte-identical; Workspace cache key refreshed. New regression guards the actions and stale-result handling.
- Verification: all 39 Website and Control Center scripts passed; Node syntax check and whitespace check passed. Candidate Website archive was built from the current paired Desktop package. Publication/live verification is recorded in the release log.

## 2026-12-10 · Workspace result actions published

Static Workspace result actions are live. The active root, rollback target, verified backup, live asset hash, browser acceptance, session revocation, and API capacity gate are recorded in the platform and release logs. GitHub Quality run 163 passed all configured checks. No API restart or release-catalog change occurred.

## Two-display desktop QA · 2026-12-10

- Used both available 1920×1080 displays for QA: Desktop Gateway on DISPLAY2 and Chrome on DISPLAY1. Test-account login returned Administrator; sign-out cleared the session. Desktop System Health showed all seven components available. Public website and health routes remained responsive.
- Found that a direct, unstamped Desktop QA build displayed the .NET default version `1.0.0` even though the shipped 0.5.0 package was correctly stamped `0.5.0.0`. Set the Desktop project default version to `0.5.0` and added a smoke regression while preserving the explicit version override used by release packaging.
- Verification: Desktop Release build succeeded with 0 warnings/errors and emitted assembly version `0.5.0.0`; full Desktop Smoke passed, including the new version regression. No production service or data changed. The live public site already reports `0.5.0 Beta`, so this local metadata correction requires no website content change.

## Arsenal errors and stale-result handling · 2026-12-10

- Fresh Desktop QA exposed two user-facing defects in tool execution: parser exceptions surfaced raw English implementation details, and an earlier successful result could remain visible while a subsequent run was in progress or after it failed. Arsenal now clears the output at the start of every run and uses concise Russian guidance for JSON/XML, file, format, argument, and network failures without displaying exception internals.
- Desktop Smoke passed with new regressions for safe localized JSON/XML and unknown-error messages plus stale-result clearing. Release Desktop build passed with 0 warnings/errors. The new packaged app was opened in Windows guest mode; local JSON formatting succeeded, then an invalid rerun cleared the prior output and showed the expected Russian validation message.
- Paired candidates: Desktop `artifacts/AstatRadon-0.5.0-tool-errors-20261210r1.zip` (149,558,367 bytes; SHA-256 `d630a5e27308abb1971111701cce09ff685724b7dbd0ef2f4d9c592bbc58e0e5`), Website `artifacts/candidates/AstatRadon-Website-0.5.0-tool-errors-20261210r1-candidate.zip` (SHA-256 `21AEFAACDBCC72DE9EF5FAEB4D395E2909935D775EECFA2EAC9D54BAF1167637`), and server preparation `artifacts/AstatRadon-Server-Release-0.5.0-tool-errors-20261210r1-preparation.zip` (SHA-256 `BBE6C33AE0113748DE773654DE732D17BC8FB677B971BE83555C37644D9BE683`). `Prepare-ServerRelease.ps1` passed the bundle verifier: 821 Desktop entries, 398 API files, 74 Website files; manifests match, no secrets or PDBs.
- This is a local paired candidate only. Website source/API behavior is unchanged by the Desktop-only fix; no production Website/API, release catalog, database, or account data changed.

## Arsenal responsive layout · 2026-12-10

- Fixed narrow-window overflow in Arsenal: category cards now flow into readable columns, long labels wrap, and action buttons move to another row when needed. Website and API-served CSS are byte-identical; the stylesheet cache key is refreshed.
- Added a regression guard for CSS parity, grid sizing, wrapping, button bounds and cache key. All 40 Website/Control Center scripts, Release build, ServerChecks, Desktop Smoke, public read-only preflight and whitespace check passed. Visual checks at 1920×1080 and 501 px showed no horizontal scrolling.
- Website candidate SHA-256: `748822F45075298B5709CC233158DCAF2494404100FE77309DD23C470F940A54`. Static publication awaits a fresh SSH host-key check; API and account data are untouched.

## Arsenal narrow shell follow-up · 2026-12-11

- Browser QA on the first static update found that 501 px viewports still expanded the mobile shell to 557 px because the single `1fr` track retained its intrinsic minimum. The isolated first-pass layout harness did not include that shell.
- Changed the mobile track to `minmax(0,1fr)` and constrained the sidebar/navigation width. Both Website and API-served copies are byte-identical; cache key and regression assertion advanced to r2. Candidate ZIP SHA-256: `000529802C56BD8398B30F77039D4514B3B92EAAB1B1C486FEB27C9AF990E231`.
- r2 is live at `/srv/astatradon/releases/site-20261210-arsenal-wrap-r2/root`; rollback retains r1 and the prior Workspace files have a verified snapshot. GitHub Actions Quality runs 168–170 passed all jobs. Authenticated browser checks at 320, 375, 501, 768, 800, 801, and 1280 px confirm one/two columns respectively, no horizontal overflow, and buttons within cards; the test session was revoked. Public preflight passed all 19 checks, Nginx syntax is valid, API remains ready with restart count 0, and API/catalog/account data are unchanged.

- 2026-12-11 Workspace storage separation: Case Manager retains `astat.local.cases`; Research Notes now uses `astat.local.research-notes`, preventing local records from mixing. Added runtime regression for the real handler and legacy case preservation; updated Website/API Workspace cache key. All 40 Website/Control Center regressions and GitHub Actions Quality run 191 passed. Static-only Website update was published with a verified rollback snapshot; no API or database restart/change and no release metadata change. VPS RAM remains below the 352 MiB API deployment guard. Remaining 0.5.0 acceptance gates are documented in `docs/PLATFORM_OVERHAUL_0.5.0.md`.

# 2026-12-11 · Desktop responsive resize checkpoint

- Fixed the Desktop shell context pane recalculation on window size changes and added a smoke regression for the live `Grid.SizeChanged` handler.
- Release solution build passed with 0 warnings/errors; Desktop Smoke passed 126 checks and ServerChecks passed 51 checks. Manual Guest-mode resize on both displays verified the context pane hides below and returns above the 1280-DIP breakpoint.
- Portable Windows x64 candidate: `artifacts/AstatRadon-0.5.0-overhaul-20261211-responsive-r1-win-x64.zip`, 149,558,769 bytes, SHA-256 `1D59D2AB1C363506E7E6891212B4FCBE95ABE4329FF4B09DC5F8E0450F077AA3`; 821 entries, no PDB files. Candidate remains local and unpublished.
- Website/API sources were not changed. No production service, release catalog, user record, or site asset was modified. Narrator, TPM-backed runtime, independent MFA key recovery, VPS capacity ≥352 MiB, and final owner acceptance remain open.

## Desktop resize on DISPLAY2 · 2026-12-11

- Successfully changed the running test window from 1100×780 to 1700×900 on DISPLAY2 using the native Windows window-position/size API. UI Automation tree confirmed the right context column was absent at the narrow width and returned at the wide width; the Arsenal navigation, cards, and named filter remained available.
- GitHub Actions Quality run #205 passed for commit `1c9c966bba65fef8f952f2329f86f9c810d8ddca`. Desktop Smoke passed 127 checks locally; ServerChecks exited 0.
- Narrator was stopped after inspection; UI Automation naming is verified, spoken output remains unconfirmed. TPM, independent MFA key recovery, VPS memory guard, and final acceptance remain open.
## Current gate correction · 2026-12-11

- Earlier dated notes correctly record resize attempts that timed out at that time. A later test on DISPLAY2 successfully resized the live test window to 1100×780 and 1700×900. UI Automation confirmed that the context column hid at the narrow width and returned at the wide width. Desktop resize is therefore closed as a gate; Narrator speech, TPM, independent MFA-key recovery, VPS memory, and final owner acceptance remain open.
## Website Arsenal search accessibility · 2026-12-11

- Added `type="search"` and the explicit accessible name «Поиск инструмента» to the Workspace Arsenal search field, in both the canonical Website source and API-served static copy.
- Added regression assertions for the accessible name and source/API HTML parity. The 40-script Website/Control Center suite passed; local browser runtime reported the label through `getByLabel` (one matching field).
- Prepared a static page candidate at `artifacts/site-arsenal-search-a11y-20261211/workspace/index.html`, SHA-256 `24C9C1803833F0E866EA9C8CE6C265C01762631DB603B4388ECBB74C1BEEFAD5`. It was derived from the live public page and differs only by the input accessibility attributes. Production publication follows successful CI and static recovery checks.
## Paired 0.5.0 candidate refresh · 2026-12-11

- Rebuilt Website and Server preparation candidates after the Forum/Support logout and static cache revalidation updates. Website SHA-256: `8A8E999E183BD2453141D6D8F4CC5DE6336D9E6B15A0A0DE257BDD2FF7AE0C67`; Server preparation SHA-256: `5F7DBC078815F3A0B8F2FFA741886934A71CD573AF7ADD437DF332E334C4E195`. Cross-bundle validation and all 35 Website regressions passed. The candidates remain local; production API remains gated by VPS memory below 352 MiB.

## Desktop Gateway visual/accessibility recheck · 2026-12-11

- Opened the current packaged 0.5.0 Desktop candidate on a 1920×1080 display. The Russian Gateway login panel and all fields/buttons fit in the window without clipping; UI Automation exposed named Russian controls and reported the email field as focused in the initial view.
- This was a non-authenticated, read-only UI check. No password was entered and no login form was submitted. It verifies the first-run visual/accessibility surface only, not the authenticated account flow.
- GitHub Actions Quality run 261 passed for the refreshed candidate documentation commit `72efb469e6fc933fc3b58073d0272db34a700f5c`. Exact package hashes and remaining release gates are recorded in `docs/PRODUCTION_RELEASE_0.5.0.md`.

## Full local Release verification · 2026-12-11

- `dotnet build AstatRadon.sln -c Release` succeeded with 0 warnings and 0 errors.
- `AstatRadon.ServerChecks` passed all 51 checks. `AstatRadon.Smoke` passed all 134 checks, including authentication/session handling, Device Trust fallback behavior, role/capability gates, accessible labels, resize behavior, WSL package consent/path safety, local backup preservation, and encrypted Evidence Vault checks.
- All 35 Website regression scripts passed, and the Website/Server preparation archive cross-bundle verifier passed. These checks used local/in-process or isolated data.
- No production service, release catalog, user record, account, or live database was modified. Remaining external gates are TPM-ready hardware, a configured WSL distribution, independent production MFA-key recovery, VPS availability of at least 352 MiB before API restart/deployment, and final owner acceptance.

## VPS staging cleanup · 2026-12-11

- Under the owner's request to remove unnecessary VPS files, inspected the active targets and API staging tree. `/opt/astatradon/current` resolves to `api-0.5.0-cve-count-robustness-20261209r1`; systemd uses `/opt/astatradon/current`. The two stale `api-cve-latest-20261209r1/r2` staging directories were not symlinks, were outside the active path, and their API payloads matched the corresponding immutable release directories byte-for-byte.
- Removed only those two duplicate staging directories. Both immutable release directories, all rollback backups, the current API, website roots, PostgreSQL, and user data were retained. This freed 48,331,840 bytes (~46.1 MiB); `/opt/astatradon/staging` is now empty apart from its directory entry.
- Post-cleanup read-only check: API, Nginx and PostgreSQL active; API restart count 0; current target unchanged; `/` has 2,155,388,928 bytes free. Available memory is 221,404 kB (~216 MiB), with no swap, still below the 352 MiB API deployment/restart guard. The cleanup did not upgrade RAM or make an API restart safe.
- No production code, release catalog, database, or account data changed. Full API deployment remains gated.

## Desktop global search accessibility · 2026-12-14

The global-search dialog now moves keyboard focus to its query field when it opens, and the field exposes a descriptive Automation name to screen readers. Desktop Smoke asserts both behaviors alongside the existing source coverage checks for visible routes and real authorized API/local sources. `dotnet build AstatRadon.sln -c Release --no-restore` passed with 0 warnings and 0 errors; the Desktop Smoke suite passed. This Desktop-only change does not alter the published static Website or paired 0.5.0 package; the latter remains gated by the open acceptance checklist.

### Global search Enter shortcut · 2026-12-14

The Desktop global-search field now runs the same validated search action when Enter is pressed, while keeping the explicit button available. The key event is handled to prevent unintended form behavior. The full Release solution build passed with 0 warnings and 0 errors; Desktop Smoke passed with checks for initial focus, accessible name, and Enter activation. Desktop-only source; no public-site or release-package files changed.

### Release download inactivity timeout · 2026-12-14

The release package downloader now limits the wait for response headers and each individual body read to 30 seconds by default. The read timer resets whenever bytes arrive, so large packages may take longer overall while stalled connections fail promptly. Cancellation remains distinct, and partial `.download` files are deleted on timeout. Desktop Smoke passed the new stalled-stream cleanup regression and the full existing suite; no production site, API, or release catalog changed.

### Workspace tool-dialog accessibility · 2026-12-14

Workspace local-investigation tool dialogs now expose their heading and privacy description as the dialog's accessible name and description. Opening a dialog moves focus to the heading; native modal behavior continues to contain focus and restore it to the invoker when closed. The script cache key was refreshed and the API-served HTML/JavaScript mirrors match Website source. The targeted Workspace regression and all Website/Control Center regression scripts passed. This is a static-site and mirrored-asset change only; production publication is pending CI and a verified root-only backup.

Production static Website deployment completed for Workspace dialog accessibility (2026-12-14). Details, hashes, rollback target, and release boundary are recorded in docs/SITE_DEPLOYMENT.md. GitHub Quality CI #475 passed.

### Release download source visibility · 2026-12-14

Desktop now refuses HTTPS download URLs containing embedded credentials and labels the external download button with the canonical IDN host. This helps users see which site the browser will open while preserving manual installation and SHA-256 verification; it does not claim publisher-signature verification. The full Release solution build completed with zero warnings and zero errors, and the Desktop Smoke suite passed, including the Release-flow regression. This is a Desktop-only source change; the live Website and API were not changed because no Website/API asset or contract needed modification. Production release remains gated on TPM, independent MFA-key recovery, Narrator acceptance, and owner acceptance.

Desktop Releases channel labels now use Russian display names in the introductory card while retaining the Stable/Beta/Alpha values for API and persisted settings. The added localization guard passed in the full Desktop Smoke suite (exit 0).

### Official contact link transparency · 2026-12-14

Homepage contact links now reject invalid, non-HTTPS, credential-bearing, overlong, or raw-whitespace URLs. GitHub links must use `github.com` and identify a repository. Accepted external links display their canonical hostname. All 42 Website/Control Center regression scripts passed; GitHub Quality CI #483 passed; static Website publication and live preflight succeeded with a root-only backup and rollback target. No API, database, account, release-catalog, or Desktop-package state changed.

### Intelligence map link transparency · 2026-12-14

Geolocation popups now show the canonical hostname for each validated HTTPS reference, alongside the source label. All 50 Website and Website-tool regressions passed, GitHub Quality CI #486 passed, and the static Website was published with a verified root-only backup and rollback pointer. Live route, health, security-header, and release-catalog preflight succeeded; API restart count stayed at zero.

Published the Intelligence IOC destination disclosure update (2026-12-14). Provider references now use the shared bounded HTTPS validator and visibly show the destination host; all 48 Website/Control Center regressions and the 20-route live preflight passed. Backup, rollback, and asset hashes are in docs/SITE_DEPLOYMENT.md.

Published Forum Markdown link hardening (2026-12-14). Unsafe or credential-bearing URLs remain inert; valid HTTPS links show their canonical host. All 49 web regressions and the live preflight passed. Backup, rollback, and hashes are recorded in docs/SITE_DEPLOYMENT.md.

### Release download destination validation · 2026-12-14

The public Releases page now validates each API-provided download destination independently of the version/size/hash manifest comparison. Same-origin downloads are restricted to the `/download/` path; external HTTPS links reject credentials and disclose the complete host, including a non-default port. Invalid URLs render disabled, and external links open with `noopener noreferrer`. The page script cache key was refreshed. All 50 Website and Website-tool regression scripts passed, including URL traversal, encoded separator, scheme, credential, length, hostname-disclosure, and external-link isolation cases. Production publication is pending GitHub CI and the root-only backup/rollback preflight; no API, database, or release metadata changed.

Production publication completed for the public Releases download destination validation (2026-12-14). All 50 local Website/Website-tool regressions and GitHub Quality CI #488 passed. The current static root, root-only backup manifest, and rollback pointer were verified; 17 public route/security/health/catalog checks and live asset hashes passed. The static-only change did not touch API/database/account/release metadata or restart the API. Overall security review and paired-release acceptance remain in progress.

### Control Center release destination disclosure · 2026-12-14

Owner release-management links now show the validated destination host, including a non-default port, before opening the download in a new tab. Website and API-served Control Center source and compressed representations were synchronized, and the script cache key was refreshed. All 50 Website and Website-tool regressions passed, including raw/gzip/brotli mirror checks and destination disclosure. GitHub CI and static publication are pending.

Production publication completed: GitHub Quality CI #490 passed; the root-only backup and rollback target were verified; all 17 public route, health, security-header, and API/Website catalog parity checks passed; live HTML/JavaScript and raw/gzip/Brotli mirror checks passed. No API process, database, account data, release metadata, or Desktop package changed. API restart count remained zero. The paired 0.5.0 release gates remain open.

### Workspace tool input resource bounds · 2026-12-14

Workspace local text tools now enforce a 1 MiB input cap, with a 2 MiB allowance for Base64, and show that limit in the dialog before use. The execution path rechecks the size before parsing, hashing, or processing. Website and API-served Workspace sources match. All 50 Website/Control Center regressions passed; GitHub Quality CI #492 passed PostgreSQL integration and all Windows build/security/smoke/website jobs. Static publication passed root-only backup and rollback verification, `nginx -t`, 17-route live preflight, and direct Workspace page/script checks. API restart count remained zero. This targeted fix does not close the full 0.5.0 audit or acceptance gates.

### Workspace legacy local record bounds · 2026-12-14

Bounded append-only Case Manager and Research Notes storage to 1,000 entries, 2,000 characters per entry, and 1 MB per local list. Checks run before writes and reject malformed stored data without overwriting it. Regression tests cover entry, count and aggregate byte overflow and verify prior local records remain byte-for-byte unchanged. The Website and API-served Workspace copies are synchronized; production publication waits for the paired server release gates.

### Intelligence Map local storage safeguards · 2026-12-14

The local Intelligence Map now rejects maps above 500 entities, 1,500 links, or 1 MB before writing. Failed writes leave the previous map intact; invalid stored state remains untouched until the user confirms an import or clear action. All 43 Website regression scripts passed locally, including new count, size, corrupt-data recovery, and storage-quota checks. GitHub CI and static publication are pending; production data and site have not been changed.

## Administrative overhaul engineering notes — 2026-12-18

# AstatRadon 0.5.0 — Platform Overhaul

## 0.5.0 — Dynamic Nexus role filters

- Added an authenticated community role catalog that exposes only safe display metadata and no permissions.
- Website and native Desktop now populate individual Nexus filters from the shared backend catalog; custom roles work for history and search, while group filters remain available.
- Role filters validate custom role keys on the server and keep professional status filtering separate from administrative roles. Added integration coverage for assigned custom roles.

## 0.5.0 — Audit log immutability regression guard

- ServerChecks now rejects ordinary API code that updates, deletes or truncates administrative audit events.
## 0.5.0 — Refreshed Website regression checks

- Brought the Website regression fixtures in line with the current reauthentication UI, asset cache key and page inventory; made the safe-text rendering assertion tolerate formatting whitespace.
- All 10 Website test scripts passed; all 31 Website JavaScript files passed syntax checks. Desktop Smoke passed.
## 0.5.0 — Transaction-locked support administration

- Support ticket updates now authorize the staff member and validate the assignee from transaction-locked role/account rows.
- Ticket changes, audit records and notifications commit together; added a ServerChecks regression guard. ServerChecks and API/Desktop Release win-x64 builds passed with zero warnings and errors.
## 0.5.0 — Transaction-locked achievement grants

- Manual achievement grants now recheck the configured Owner and lock the confirmed target account inside the award/audit transaction.
- Duplicate awards return a conflict response; added a ServerChecks regression guard. ServerChecks and API/Desktop Release win-x64 builds passed with zero warnings and errors.
## 0.5.0 — Transaction-locked official news

- Official news create/edit/delete now check `PublishNews` from the current locked role snapshot inside the mutation transaction.
- Password/MFA reauthentication and audit writes remain in that transaction; added ServerChecks regression guards. ServerChecks and API/Desktop Release win-x64 builds passed with zero warnings and errors.
## 0.5.0 — Transaction-locked Academy catalog

- Academy catalog updates now check `ManageAcademy` from locked current role data inside the catalog/audit transaction.
- Added a ServerChecks regression guard against authorization outside the transaction. ServerChecks and API/Desktop Release win-x64 builds passed with zero warnings and errors.
## 0.5.0 — Transaction-locked release administration

- Release publish/edit/withdraw now verify the configured Owner from the locked account row inside the mutation transaction.
- Release catalog changes and audit records commit together; version-conflict handling remains intact. Added ServerChecks regression guards. ServerChecks and API/Desktop Release win-x64 builds passed with zero warnings and errors.
## 0.5.0 — Transaction-locked Roadmap administration

- Roadmap create/edit/delete now recheck the configured Owner from the locked account row inside the mutation transaction.
- Roadmap changes and audit records commit together; added ServerChecks regression guards for all three routes. ServerChecks and API/Desktop Release win-x64 builds passed with zero warnings and errors.
## 0.5.0 — Transaction-locked public status incidents

- Incident creation and resolution now recheck the configured Owner from the locked account row inside the mutation transaction.
- Public status changes and their audit records commit together; added ServerChecks regression guards. ServerChecks and API/Desktop Release win-x64 builds passed with zero warnings and errors.
## 0.5.0 — Transaction-locked community channel administration

- Channel membership grants/removals and posting-policy changes now check `ManageCommunitySettings` from locked current role data inside their database transaction.
- Channel changes and audit records commit together; channel/target rows are locked for coordinated updates.
- Added ServerChecks regression guards for all three routes. ServerChecks and API/Desktop Release win-x64 builds passed with zero warnings and errors.
## 0.5.0 — Transaction-locked private admin notes

- Private user-note creation now authorizes `ManageAccounts` from the current locked role snapshot within the same transaction as the target check, note and audit record.
- Added a ServerChecks regression guard against out-of-transaction permission reads. ServerChecks and API/Desktop Release win-x64 builds passed with zero warnings and errors.
## 0.5.0 — Transaction-locked community moderation

- Forum and community report resolution now lock the current actor and authorize from role data read inside the mutation/audit transaction.
- Forum topic moderation locks the author and topic, blocks self/Owner actions, and enforces moderator/admin hierarchy from the locked role snapshot.
- Added regression guards for all three routes. ServerChecks and API/Desktop Release win-x64 builds passed with zero warnings and errors; no live PostgreSQL concurrency test was performed.
## 0.5.0 — Transaction-locked professional-status permissions

- Custom status catalog create/edit/delete and user status assignment now authenticate and authorize against the actor's current role while role permissions are locked in the same transaction as the mutation/audit.
- User status assignment locks the target account before locking role rows, keeping the actor/target/role lock order consistent with account-role administration.
- Added ServerChecks coverage for all four mutation routes.
- ServerChecks passed; API and Desktop Release win-x64 builds passed with zero warnings and errors. No live PostgreSQL concurrency test was performed.

## 0.5.0 — Transaction-locked moderation authorization

- Moderation actions now lock the current role catalog entries for the actor, target and Member role, then authorize permissions and hierarchy from that single transaction snapshot.
- Missing target/Member role definitions fail closed; an account with an Owner role label receives Owner authority only when its ID matches the configured Owner identity.
- Added ServerChecks coverage against out-of-transaction permission and priority lookups for moderation actions.
- ServerChecks passed; API and Desktop Release win-x64 builds passed with zero warnings and errors. No live PostgreSQL concurrency test was performed.

## 0.5.0 — Release publisher signature verification

- Added optional RSA-PSS/SHA-256 verification for release manifests. The signed payload is deterministic and covers version, channel, archive name, size, SHA-256, and ordered package parts.
- When a trusted publisher public key is configured, missing or invalid signatures reject the package before it is moved into the download folder. A signed manifest is rejected if the client has no trusted key configured.
- No publisher key is configured in this build and automatic installation remains disabled. Existing HTTPS/SHA-256 manual downloads remain available only for unsigned manifests until the trust key is provisioned.
- Added smoke coverage for valid signatures, modified signatures, missing signatures, absent trust configuration, public-key-only PEM configuration, and rejected-file cleanup.
- Website 61/61, ServerChecks, Desktop Smoke, API and Desktop Release win-x64 builds passed; build warnings/errors: 0. No live PostgreSQL integration test or production deployment.

## 0.5.0 — Step-up authentication for role administration

- Custom role creation, editing and deletion, plus user role assignment, now require the current password and fresh MFA proof when MFA is enabled. Verification shares the mutation transaction; role deletion uses a POST action route so credentials never appear in URLs.
- Permanent block/unblock actions and revoking a user’s sessions also require the same step-up verification; routine warnings and temporary sanctions retain their existing audited flow.
- Administrative password resets and account anonymization now require password and MFA proof, with account-management rights and target-role hierarchy checked inside the same transaction.
- Moderation appeal decisions now recheck the locked administrator role inside the transaction and require fresh password/MFA proof. The target role hierarchy is read from the same transactional snapshot.
- Website Control Center and native Desktop collect this proof. Website and API-served assets use refreshed cache keys and verified compressed variants. Website suite 61/61, ServerChecks, Desktop Smoke, API x64 Release, and Desktop x64 Release passed; both builds had 0 warnings and 0 errors. No live PostgreSQL integration test or database migration was performed.

## 0.5.0 — Step-up authentication for official administration

- Official platform settings and official news create/edit/delete now require the administrator's current password. If MFA is enabled, the operation also requires a fresh TOTP code or unused recovery code.
- Password and MFA proof are checked in the same database transaction as each critical change. TOTP steps and recovery codes are single-use; credential values are not written to the audit log.
- Website Control Center and native Desktop prompt for the required proof. Website and API-served dialog assets are kept in sync by the server build.

## 0.5.0 — Owner-only critical permissions

- Restricted official news publishing and critical platform controls to the verified Owner account. Other role definitions no longer expose these permissions, including stale grants.
- Removed the duplicate hardcoded server permission matrix; authorization now reads the shared database role catalog.
- Role assignment now rechecks management rights against the role rows locked by the assignment transaction, so a concurrent permission revocation cannot leave a stale authorization.
- Creating, editing and deleting custom roles now recheck the current administrator and locked role permissions in one transaction; deletion also enforces role hierarchy.

## 0.5.0 — Moderation appeals

- Added a password- and MFA-verified appeals portal for restricted users. It returns current sanction details and appeal decisions without issuing a general account session; requests are rate limited and credentials are cleared client-side.
- Added a server-authorized appeal queue and review flow to Website Control Center and native Desktop. Decisions are hierarchy-checked, audited, and an accepted appeal clears only the still-current sanction it references.
- Added structured storage for appeals and links from the public site and Desktop sign-in.

## 0.5.0 — Audit event details

- The Website Audit Center now opens an accessible details dialog for each event, including source category, actor, target, reason, before/after values and the successful server-recorded result. The existing permission gate, `no-store` responses, search, filters, pagination, and CSV/JSON export remain in place.
- Website and API-served Control Center assets are synchronized with verified gzip/Brotli copies and fresh cache keys. Focused checks and the complete 59-check Website suite pass.

## 0.5.0 — Audited custom professional status catalog

- Added backend-authorized create, edit, delete and history operations for `custom_` professional statuses. Built-in statuses cannot be changed; assigned statuses cannot be deleted. Catalog changes are recorded with before/after snapshots and appear in the central Audit Center.
- Website and native Desktop now manage the shared catalog, review status history and retain the existing audited assignment flow. Custom status labels remain separate from administrative permissions.
- All 59 Website checks, ServerChecks and Desktop Smoke passed. Server and x64 Desktop Release builds completed with zero warnings/errors. The Windows x64 package has 821 entries, no PDB files, size 149,611,696 bytes, SHA-256 `096B63F9C6D274BC3FF75CEBF3C6C8B4DD13A19D5745591729C23B2D8456BEA`.
- Source and API-served Control Center assets are synchronized. Public site release remains gated by the unapproved legal documents.

## 0.5.0 — Expanded professional status catalog

- Added the requested OSINT, penetration testing, forensics, malware analysis, reverse engineering, network engineering, Red/Blue/Purple Team, bug bounty, instructor, and verified expert statuses to the shared catalog used by Website and Desktop. They remain professional labels and do not grant administrative permissions.
- Startup catalog synchronization updates built-in entries only and preserves custom status rows.
- Added catalog regression coverage; existing assignment and status history continue to use the dedicated `ManageProfessionalStatuses` permission.

## 0.5.0 — Searchable Audit Center

- The Website and native Desktop Audit Centers now search and filter server audit events with bounded server-side pagination. Role changes include their previous and new role values; private audit responses stay `no-store` and require `ViewAuditLogs`.
- Website exports the current authorized results page as CSV or JSON. CSV quoting and spreadsheet-formula prefixes are sanitized to prevent formulas from running when opened in spreadsheet software.
- Added Website, ServerChecks, and Desktop Smoke coverage. All 58 Website checks passed, ServerChecks and Desktop Smoke passed, and Release x64 built with zero warnings/errors.

## 0.5.0 — Permission-scoped user detail cards

- Desktop and Website admin directories now open a full account card with account identifiers, administrative and professional status, moderated state, authorized session summary, role/status/moderation history, and MFA state for account managers.
- Added private administrator notes visible only to `ManageAccounts`; notes are append-only and their creation is recorded in admin audit without copying the note text into the audit reason. Session credentials and IP addresses are never returned by the detail endpoint.
- Role changes now preserve old and new role keys through an additive PostgreSQL migration. Added Website, Smoke and ServerChecks regression coverage.

## 0.5.0 — Searchable admin user directory

- The admin user list now supports account-state and role filters, server-side sorting, bounded 50-row pagination and total/page metadata. Requests use the existing permission-checked API; private responses remain `no-store`.
- Website and API-served Control Center assets are synchronized with refreshed cache keys and validated gzip/Brotli variants. Added regression checks for the controls and pagination metadata.


## 0.5.0 — Permission-scoped Command Center

- Expanded the administrative dashboard with live open-report, support, moderation, warning, service-health and recent-audit summaries. Each private metric is returned only when the account has its matching server permission; dashboard responses are marked `no-store`.
- Desktop dashboard access now follows the server's `ManageUsers` gate, displays queue totals only to permitted moderators/support managers, and renders service and audit details only from their authorized sources.
- Added regression checks for server permissions, Desktop capability gating, Website/API asset parity and truthful service status rendering.

## 0.5.0 — Server-driven administration roles

- Desktop user moderation and Website Control Center now use the server role catalog and live role priorities instead of stale built-in role lists. Assignment options follow server assignability, and moderation controls follow explicit server capability flags.
- Added an authenticated, no-store role hierarchy endpoint for authorized account managers and moderators. Profile capabilities now expose `CanManageAccounts`; backend authorization remains authoritative for every change.
- Added Desktop, Website and ServerChecks regression coverage.

## 0.5.0 — Achievement icon rendering

- Desktop achievement progress and public web profiles now render the icon assigned by the verified server catalog instead of replacing it with a generic outline or initials.
- ServerChecks verifies that each catalog icon has a renderer in both clients and that both surfaces actually consume the icon value.

## 0.5.0 — Historical seasonal achievement claims

- Winter Learner and Launch Cohort eligibility now uses the verified completion/account history only. Eligible users can claim after the limited window closes, without extending the qualifying event period.
- Added a ServerChecks regression guard for post-window claimability. Full ServerChecks passed with 64 catalog entries and Russian title coverage.


## 0.5.0 — Forum interactions and private-state caching

- Added per-account forum bookmarks, saved-topic filtering, unique-account topic view totals, and validated emoji reactions across Desktop, Website, and the shared API.
- Explicitly mark personalized topic and post lists `no-store`; PostgreSQL integration checks verify the response policy and existing account-specific behavior.

## 0.5.0 — Trusted-device strict IP checks

- Centralized strict trusted-device IP comparison and added regression coverage for challenge issuance and login. IPv4-mapped IPv6 addresses normalize to IPv4, while invalid or missing addresses fail closed. The full ServerChecks suite passed.

## 0.5.0 — Arsenal cancellation reaches Windows Security audit

- The Windows Defender and Firewall read-only audit now receives the Arsenal run cancellation token. Cancelling the tool terminates its PowerShell child process, verifies exit within two seconds, and clears cancelled output; if the child does not exit, the UI reports that failure. The independent 10-second timeout remains.

## 0.5.0 — Russian Settings labels

- Localized the URLhaus and ThreatFox API key field names in Settings so Russian users see the same language in the form and its screen-reader labels.

## 0.5.0 — CTF подсказка без раскрытия ответа

- Подсказка к упражнению по классификации попыток входа направляет ученика сравнить отпечатки и аккаунты, не подсказывая готовую классификацию. Каталог Desktop и Website остаётся синхронным.
- Добавлена проверка, запрещающая возвращать ответ в тексте подсказки; все 54 Website/Control Center регрессионные проверки, ServerChecks, Desktop Smoke и Release-сборка прошли.
- Исправленный каталог опубликован на основном сайте отдельным статическим обновлением с резервной копией и проверенным откатом; API и база данных не менялись.

## 0.5.0 — Dedicated account security page

- Added a standalone, sign-in-gated Security page in the account navigation. It brings login history, trusted-device management, active sessions, and security-notification controls together; actions keep the user on the Security page.

## 0.5.0 — Dedicated user leaderboard navigation

- Added a standalone, sign-in-gated Desktop page for user rankings. Period, current-season, and direction filters, personal rank progress, and XP history remain available; the achievements page now focuses on achievement progress.
- Desktop Release build completed with zero warnings and errors; the Desktop Smoke suite passed.

## 0.5.0 — Direct message authorship

- Corrected the `own` marker in private-message history so each participant sees authorship relative to their own account.

## 0.5.0 — Verified support attachments

- Desktop now limits support attachment downloads to 128 KiB and checks the response SHA-256 before saving. Oversized, empty, or altered attachments are rejected; temporary content buffers are cleared after use.

## 0.5.0 — Bounded protected local files

- Device Trust credentials, remembered sessions, and one-use login handoffs are now read with a strict 1 MiB ceiling before decryption. Oversized or invalid stored credentials are discarded; handoffs remain one-use and are removed after a failed read.
- Installation identifiers are read with a 64-byte ceiling and regenerated if the local file is oversized or invalid.
- Windows Desktop Smoke passed, including oversized Device Trust/session file regressions. Website code was not affected.

## 0.5.0 — Bounded local file analysis

- Desktop file hashing and signature inspection stream SHA-256 without loading whole files into memory; signature checks read only the file prefix. EXIF rejects files over 20 MiB before allocation, and selected-file/log reads enforce their limits throughout streaming to handle files that change after selection. Log summaries avoid allocating arrays of lines or all regex matches.
- Workspace forensic tools validate file count and total/per-file size before reading; selected files remain local.
- Release verification now rejects Linux API bundles that omit the self-contained .NET runtime.

## 0.5.0 — Closed Nexus channels

- Added additive PostgreSQL state for closed channels and explicit member grants. Server authorization now checks membership for channel discovery, history, live events, message mutations, and search; revoking membership takes effect on the next request/event check.
- Added permission-checked, audited Control Center controls for closing channels and adding or removing members by ASTAT ID. Administrative channel and member lists use `no-store` responses. Desktop and Workspace label closed channels.
- Message sends and edits, deletes, pins, reactions, and reports recheck channel access under a channel-row lock. Membership revocation takes the same lock so it cannot race those operations.
- Existing channels remain open after migration.
## 0.5.0 — Russian investigation labels

- Local investigation record prefixes, types, statuses, and priorities now use Russian display labels in the Desktop list, relationship graph, overview, search results, delete confirmations, and exported text reports. Existing SQLite keys and titles remain unchanged.

## 0.5.0 — Safer RDAP IPv6 routing

- Block the deprecated `2001:10::/28` ORCHIDv1 IPv6 range as an outbound RDAP destination. Server checks cover addresses at both ends of the prefix.

## 0.5.0 — Accessible Website Arsenal search

- The Workspace Arsenal search field has a descriptive Russian accessible name for screen readers.
## 0.5.0 — Arsenal accessibility and responsive shell

- Arsenal category, tool, and view filters expose descriptive Russian screen-reader names. Responsive context layout updates when the window is resized. Desktop Smoke verifies the accessibility names and resize handler.
## 0.5.0 — Server-verified featured achievements

- The profile API now allows users to feature only achievements already earned by their own account. Unknown, null, and unearned achievement codes are rejected without overwriting existing profile selections.

## 0.5.0 — Trusted-device recovery

- If a trusted-device login succeeds on the server but the rotated local credential cannot be saved, clear local trust material and the in-memory session, then best-effort revoke the newly issued refresh token.
- Add a Windows integration regression that forces credential-storage failure after server token rotation and verifies session cleanup and the logout request.

AstatRadon 0.5.0 Beta brings the desktop application and website together around one account and shared platform services.

- Sign in with an AstatRadon account, confirm an email address, recover access, and use optional two-factor authentication.
- Work across the shared community, official announcements, public identity profiles, learning courses, achievements, and support.
- Use Arsenal tools for local analysis and supported public lookups, with source and data-sharing information shown where relevant.
- Keep investigations and sensitive evidence on the device; manage profile and community information through the shared account.
- Use account-scoped moderation and administration controls, with server-side permissions and audit records for privileged actions.
- Navigate the Windows application with Russian labels, keyboard access, scalable layouts, and reduced-motion settings.
- Keep all Russian Arsenal category labels readable across compact and maximized windows.

A current portable Windows x64 package and its verified SHA-256 are listed on the AstatRadon download page. Unsigned packages require manual installation.
- Choose Stable, Beta, or Alpha updates in Desktop Settings. Release history uses the selected channel, and channel names are shown in Russian.

## 0.5.0 — Public status load reduction

- Cache the public health snapshot for 30 seconds so repeated status-page visits share database and external-service checks and do not write duplicate history samples on every request.
- Keep the check timestamp tied to the cached snapshot so the status page shows when those checks actually ran.
- Add an isolated server check proving repeat requests reuse the same snapshot and upstream calls.

## 0.5.0 — Desktop release downloads

- Match the selected update channel to the public package before enabling a download. Verify channel, version, size, and SHA-256 across the API catalog and Website manifest.

## 0.5.0 — Account security

- Strengthened rate limits for multi-factor authentication setup and management to reduce repeated verification attempts.
## 0.5.0 — Device Trust challenge throttling

- Apply the stricter authentication rate limit to trusted-device enrollment challenge creation as well as device enrollment, reducing unauthenticated challenge probing and temporary challenge-record churn.
- Add source-level and isolated PostgreSQL/API regressions for the rate-limit configuration and HTTP 429 behavior.

## 0.5.0 — Community search bounds

- Limit Forum and Nexus search terms to the API-supported maximum of 100 characters across Desktop and Website; Workspace also keeps the two-character minimum.
- Reject overlong Website queries before sending a request and refresh the Forum/Workspace script cache keys so clients load the updated validation.
