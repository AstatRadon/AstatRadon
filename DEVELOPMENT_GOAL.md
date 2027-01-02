## HYDRA — публичное описание сравнения

RU/EN страницы и документация описывают экспорт сравнения и проверку исходных оценок. Проверки публичных страниц прошли.

## Portable Windows x64 — снимок 3450097

Чистый исходный снимок 3450097 собран на E:. Проверка структуры ZIP и отсутствия приватных файлов прошла. SHA-256 архива 847108FE9B775FE88EC2AFAA46BA1C70910C39C1BF354BA95739E3E2CDECE920. Локальный архив находится в E:\AstatRadon-Portable-source-3450097\artifacts\portable-ci. Снимок предшествует этой записи документации.

## HYDRA — экспорт сравнения

Сравнение оценок экспортируется в Markdown с отпечатками сценария и обеих оценок. Сохранённый файл сверяется с исходными данными.

## Operation Workflow — версии зависимостей

Добавление и удаление предпосылок проверяют версию задачи и обновляют её в той же транзакции. Desktop передаёт версию из загруженной задачи.

## Operation Workflow — обязательная версия задачи

Изменение статуса требует актуальную версию задачи. Клиент проверяет наличие версии перед отправкой запроса.

## Хронология — безопасный CSV

Экспорт хронологии отклоняет управляющие символы, скрытое форматирование и переносы строк в полях. Добавлены проверки недопустимых значений.

## BLACK OPS — исходный текст обоснования

Сервер проверяет управляющие символы и переносы строк в исходной причине до удаления пробелов. Добавлены проверки завершающих переносов и табуляции.

## Отчёты — разделители строк

Проверка структуры отчёта одинаково обрабатывает переносы Unicode и обычные переносы строк. Добавлен тест повторных заголовков.

## NEMESIS — просмотр проверенного пакета

Предпросмотр пакета показывает результат и срок повторной проверки плана перед экспортом.

## NEMESIS — сравнение повторных проверок

Сравнение отдельно показывает изменение времени, результата и пояснения повторной проверки. Добавлена проверка каждого поля.

## NEMESIS — проверка файла сравнения

Чтение экспортированного сравнения ограничено 1 000 000 байтами. Некорректный UTF-8 отклоняется. Добавлены проверки слишком большого и повреждённого потока.

## BLACK OPS — интеграционная проверка оснований

В изолированный API-тест добавлены запросы с короткими, многострочными и скрытыми управляющими символами в причинах проверки материалов и матрицы. Требуется тестовый PostgreSQL.

## BLACK OPS — основания независимой проверки

Сервер проверяет безопасный однострочный текст обоснования для материалов, сущностей и связей. Desktop применяет ту же проверку к материалам.

## Intelligence Transfer — время и основания

История проверяет UTC, порядок времени решения и передачи, а также корректность причин. Неполные записи отклоняются.

## Intelligence Transfer — проверка статуса передачи

Desktop проверяет идентификаторы, статус, время и обоснование решения перед показом истории передач. Неполные решения отклоняются.

## Operation Workflow — отсутствующие зависимости

Граф Desktop показывает ID отсутствующих предварительных задач и предупреждает о необходимости проверить полноту загрузки.

## Black Vault — квитанция операции

Квитанция сравнения v2 включает ID операции и проверяется по двум исходным экспортам. Старые квитанции v1 не подтверждают выбранную операцию.

## Black Vault — привязка сравнения к операции

Desktop требует совпадения ID выбранной операции в обоих экспортах цепочки хранения. Метаданные операции не входят в хеш события и сами по себе не подтверждают происхождение экспорта.

## Black Vault — проверка списка перед открытием файлов

Пакетная проверка отклоняет повторные и некорректные ID, а также списки свыше 10 000 записей до открытия файлов. Целевые проверки прошли.

## BLACK OPS — экспорт хронологии CSV

Хронология операции доступна в CSV с сортировкой по UTC, экранированием ячеек и проверкой контрольной суммы сохранённого файла. Экспорт ограничен 10 000 событиями.

## Отчёты — разделители Unicode

При экспорте полей отчёта Unicode next-line заменяется пробелом, сохраняя границу слов. Сборка Core и целевая проверка прошли.

## Ротация резервных копий — время

Ротация прекращается до проверки и удаления при дате последней копии в будущем. 12 тестов прошли.

## Ротация резервных копий — входные пути

Проверка и ротация отклоняют символические ссылки на каталог и ключ. 11 тестов прошли.

## Восстановление — интеграционные проверки

В CI добавлены сценарии отказа при символических ссылках на ключ и архив. Полный тест восстановления выполняется в PostgreSQL integration job.

## Восстановление — проверенная копия

Восстановление использует закрытый временный каталог для архива, контрольной суммы и ключа. Проверка и восстановление читают одну копию. Синтаксис Bash и 6 тестов прошли; полное восстановление требует PostgreSQL и age.

## Резервные копии — проверка входных файлов

Проверка резервной копии отклоняет отсутствующий ключ, символическую ссылку на ключ и некорректное имя архива до запуска расшифровки.

## BLACK OPS — матрица разрешений ссылок

ServerChecks проверяют разрешение каждого типа ссылки отчёта. Пустые и составные идентификаторы отклоняются.

## BLACK OPS — неизвестные типы ссылок

Сервер отклоняет ссылки отчёта с неизвестным типом или отсутствующим идентификатором до проверки разрешений. ServerChecks прошли.

## Portable Windows x64 — d3cac0d

Сборка и проверка структуры ZIP прошли. Архив: E:\AstatRadon-Portable-d3cac0d\artifacts\portable-ci\AstatRadon-0.5.0-win-x64.zip. SHA-256 9B285BCA94444A445F6FCB712E2DB01680FFA7F1879CA3490C05E64FBA18BF2B. Запуск на отдельной машине не проверялся.

## Portable — проверка ZIP

Проверка архива нормализует разделители Windows и ZIP. Проверены контрольные суммы файлов клиента и YARA на архиве b92e5ce.

## Portable — проверка структуры манифеста

Загрузчик проверяет тип компонента, SHA-256, уникальность и пути записей до проверки файлов.

## Portable — проверка путей запуска

Загрузчик отклоняет абсолютные пути, переходы между каталогами и управляющие символы в путях манифеста.

## Portable Windows x64 — локальная проверка

Из исходного коммита 281089c собран portable 0.5.0. Проверены структура архива, CRC и SHA-256 27F5734EF8F25DB27ED2B5CD57D332646DFB046143BB871495469EB275B8AF3F. Архив содержит 1064 записи. Запуск на отдельной машине и публикация выпуска не выполнялись.

## Black Vault — редактор срока хранения

Desktop проверяет дату и однострочную причину до закрытия диалога пересмотра.

## Black Vault — причины пересмотра хранения

Сервер отклоняет скрытые управляющие символы в причине изменения плана хранения.

## BLACK OPS — комментарии материалов

Сервер отклоняет скрытые управляющие символы в комментариях материалов.

## BLACK OPS — проверка редактора операций

Desktop проверяет поля создания и редактирования черновика перед отправкой. При ошибке диалог остаётся открытым для исправления.

## BLACK OPS — авторизация потоков

Удалён неиспользуемый метод проверки потока только по аккаунту. Проверка ServerChecks защищает привязку потокового доступа к сессии и операции.

## BLACK OPS — порядок согласований

История согласований использует тот же порядок при совпадении времени, что и проверка активации.

## BLACK OPS — повторная активация

При активации операции сервер помечает использованное согласование недействительным в той же транзакции. Для повторной активации после паузы требуется новое согласование.

## BLACK OPS — основания согласования

Сервер отклоняет скрытые управляющие символы в причинах согласования, решения и смены статуса.

## BLACK OPS — проверка текста операции

Создание и редактирование отклоняют скрытые управляющие символы. Описания допускают переносы строк, название и причина изменения остаются однострочными.

## CERBERUS — отмена импорта

Импорт проверяет отмену после окончания чтения и после вычисления контрольной суммы.

## ASTAT BLACK OPS — история тактических комнат

## CERBERUS — состояние наблюдения

При импорте Desktop показывает отменённый или неудачный запуск и отсутствие отметки завершения. Состояние определяется по записям предоставленного журнала.

## Локальные рецепты — отмена импорта

Импорт повторно проверяет отмену после чтения и разбора JSON. Отменённый импорт не возвращает рецепт.

## CyberChef — проверка входа

Импорт рецепта ограничен 8192 байтами UTF-8 и отклоняет скрытые управляющие символы.

## TShark — отмена импорта

Импорт TSV использует общий индикатор, отмену и двухминутный лимит операций Desktop. Отмена учитывается при чтении и анализе строк.

## Operation Report — итоговая проверка

При закрытии активной операции сервер проверяет наличие неповторяющихся заполненных разделов и ссылок в строках выводов. Проверка структуры не удостоверяет достоверность выводов.

## Operation Report — ссылки в выводах

API и просмотр версий показывают число строк выводов без синтаксически корректной ссылки. Кодовые блоки исключены, проверка ограничена 2000 строками и не подтверждает содержание выводов.

## Operation Report — проверка структуры на сервере

API возвращает отметки о пустых и повторяющихся разделах при сохранении и чтении версии. Проверка рекомендательная и не подтверждает достоверность выводов.

## SPECTRE — ограничения сборки TCP

Сводка и сравнение захватов отмечают ограничения сборки TCP-префиксов при достижении лимитов или конфликтующих сегментах. Для PCAP-NG отметка сохраняется между секциями.

## HYDRA — сравнение пакетов

Desktop сравнивает ручные оценки двух проверенных пакетов одного сценария. Разные сценарии отклоняются. Текущий сценарий остаётся без изменений.

Desktop сохраняет загруженные страницы комнаты в памяти при обновлении, объединяет сообщения по ID и ограничивает кеш 1000 записями на комнату.

## ASTAT BLACK OPS — новые сообщения комнаты

При обновлении открытой комнаты Desktop показывает число сообщений, появившихся после последнего просмотра в текущем сеансе. Состояние не сохраняется между открытиями раздела. Выборка ограничена 100 последними сообщениями.

## ASTAT BLACK OPS — отмена запросов комнат

При выгрузке комнаты отменяются запросы сообщений и останавливается таймер обновления. Устаревшие ответы не отображаются.

## ASTAT BLACK OPS — обновление тактических комнат

Desktop позволяет вручную обновить сообщения комнаты или включить опрос каждые 30 секунд. При закрытии раздела опрос прекращается. Ошибка доступа останавливает опрос.

## ASTAT BLACK OPS — проверка конструктора

Перед созданием процесса форма показывает ошибки по конкретным шагам и сводку зависимостей. Сервер использует ту же проверку.

## ASTAT BLACK OPS — интеграционные проверки процессов

Добавлены проверки прав руководителя, отказа при цикле, сохранения защищённых зависимостей, независимой проверки и аудита пользовательского процесса в PostgreSQL.

## ASTAT BLACK OPS — публичное описание Operation Workflow

Страницы и документация RU/EN описывают пользовательские процессы, визуальный редактор, локальные черновики и ограничения графа. Публикация на production выполняется отдельно.

## ASTAT BLACK OPS — черновики процессов

Редактор сохраняет и загружает локальный JSON шагов. Импорт проверяет размер, структуру и зависимости до замены черновика. Создание операции выполняется отдельно.

## ASTAT BLACK OPS — форма конструктора процессов

Шаги, приоритеты, независимая проверка и зависимости редактируются в форме. При удалении шага ссылки на него удаляются, остальные индексы пересчитываются.

## ASTAT BLACK OPS — пользовательские процессы

Руководитель с разрешением ManageTasks может создать процесс из 2–20 шагов с приоритетами, зависимостями и независимой проверкой. Сервер проверяет структуру и атомарно записывает задачи и защищённые связи в аудит.

## ASTAT BLACK OPS — производительность графа

Анализ зависимостей выполняется один раз при загрузке. Число последующих задач вычисляется только при выборе узла.

## ASTAT BLACK OPS — загрузка графа задач

Desktop загружает страницы задач до 1000 записей, удаляет повторы и предупреждает о неполной выборке. Сервер самостоятельно проверяет зависимости при изменении задач.

## ASTAT BLACK OPS — влияние задач

Выбор задачи в графе показывает число уникальных незавершённых последующих задач по загруженным зависимостям.

## ASTAT BLACK OPS — анализ зависимостей задач

Граф показывает готовность задач, блокирующие предпосылки и самую длинную цепочку по доступным данным. Независимая проверка учитывается при оценке готовности.

## ASTAT BLACK OPS — проверка сравнения отчётов

Desktop проверяет экспортированный JSON по выбранным серверным версиям, их SHA-256 и повторно вычисленным изменениям. Проверка не удостоверяет происхождение отчёта.


## ASTAT BLACK OPS — экспорт сравнения отчётов

Desktop экспортирует изменения двух проверенных серверных версий в JSON с номерами, SHA-256 и отметкой времени. Сравнение не удостоверяет происхождение отчёта.

## ASTAT BLACK OPS — предварительная проверка архива

Desktop проверяет структуру, манифест и SHA-256 зашифрованных доказательств архива без импорта в локальную базу. Для проверки DPAPI требуется исходная учётная запись Windows.

## ASTAT BLACK OPS — проверка архива

При восстановлении проверяются обязательные поля и уникальность ссылок на файлы Evidence. Чтение манифеста ограничено фактическим объёмом распакованных данных.

## ASTAT BLACK OPS — portable 01f75c8

Локальная сборка для коммита 01f75c8509701bf06cb51568fb2650c431ef2719 находится в C:\AstatRadon-ReleaseStaging\git-r98\artifacts\portable-ci\AstatRadon-0.5.0-win-x64.zip. Размер 190 768 003 байта, SHA-256 3C23FB7C8E25EA8A736747BE986CD1BD566D01BA83A754A747C3D4751FEBDBFC. В архиве 1063 элемента, один запускатель, один манифест, PDB нет. Проверка запускателя --inspect завершилась с кодом 0. Production не изменялся.

## ASTAT BLACK OPS — сравнение манифестов

Evidence Vault сравнивает экспортированный JSON с локальными метаданными по ID, имени, ожидаемой SHA-256 и размеру. Проверяются формат и дубликаты. Сравнение не открывает файлы и не удостоверяет происхождение.

## ASTAT BLACK OPS — материалы без плана

Добавлен постраничный список материалов без плана хранения с проверкой членства и права чтения. Desktop показывает названия и ID для последующего назначения плана.

## ASTAT BLACK OPS — покрытие планами хранения

Очередь пересмотра показывает число материалов без плана хранения в доступной операции. Счётчик вычисляет сервер с проверкой членства. Автоматическое удаление не выполняется.

## ASTAT BLACK OPS — размеры JPEG

Локальный EXIF Inspector показывает размеры кадра из заголовка JPEG даже без EXIF и SHA-256 исходных байтов. Проверяются границы сегментов. Координаты GPS не извлекаются.

## ASTAT BLACK OPS — преобразование CSV

Tool Engine преобразует локальный CSV с заголовками в JSON, сохраняя значения строками. Поддерживаются кавычки и многострочные поля, проверяются структура и ограничения размера. Добавлены проверки корректных и повреждённых таблиц.

## ASTAT BLACK OPS — исходящие передачи · 2026-12-25

Добавлен просмотр состояния передачи с проверкой доступа к обеим операциям. Полная приёмка Intelligence Transfer остаётся открытой.


## ASTAT BLACK OPS — сегменты ELF · 2026-12-25

Добавлен разбор LOAD-сегментов ELF с проверкой границ и тестом. Полная приёмка Reverse Engineering Lab остаётся открытой.


## ASTAT BLACK OPS — сегменты ELF · 2026-12-25

Добавлен разбор LOAD-сегментов ELF с проверкой границ и тестом. Полная приёмка Reverse Engineering Lab остаётся открытой.


## ASTAT BLACK OPS — флаги секций · 2026-12-25

Добавлены флаги секций PE и ELF и проверки синтетических файлов. Полная приёмка модуля остаётся открытой.


## ASTAT BLACK OPS — точка входа PE · 2026-12-25

Добавлена проверка расположения точки входа PE. Полная приёмка модуля остаётся открытой.


## ASTAT BLACK OPS — привязка хеша к снимку · 2026-12-25

SHA-256 и размер структурного отчёта теперь относятся к анализируемым байтам. Добавлена проверка привязки в исходном коде Desktop.


## ASTAT BLACK OPS — энтропия секций ELF · 2026-12-25

Расчёт энтропии распространён на ELF с ограничением обработки. Полная приёмка модуля остаётся открытой.


## ASTAT BLACK OPS — энтропия секций PE · 2026-12-25

Добавлен расчёт энтропии секций PE с ограничением объёма обработки и тестами известных значений. Полная приёмка Reverse Engineering Lab остаётся открытой.


## ASTAT BLACK OPS — проверка динамических записей ELF · 2026-12-25

Исправлено чтение повреждённых динамических записей ELF в Reverse Engineering Lab. Полная приёмка модуля остаётся открытой.


## ASTAT BLACK OPS — восстановление задач · 2026-12-25

Добавлено возвращение отменённых обычных задач в очередь руководителем операции с обязательной причиной и записью в журнал. Полная приёмка Operation Center остаётся открытой.

## ASTAT BLACK OPS — ASTAT Terminal: потоковые пределы чтения · 2026-12-24

## ASTAT BLACK OPS — схема Operation Workflow · 2026-12-24

Desktop показывает зависимости первых 60 задач и детали выбранного шага с предпосылками и следующими задачами. Неразрешённые зависимости остаются в списке задач. Release прошёл без предупреждений и ошибок, Smoke — 242, 12 проверок сайта и проверка публичного раскрытия прошли. Portable x64 `artifacts/AstatRadon-0.5.0-blackops-workflow-graph-20261224-r16-win-x64.zip` содержит 151014387 байт, SHA-256 `3C9706D237ABE1C23CE0C510AFF3E3796E8C3307EDD971C8059C692B28E1A37B`. В архиве 825 элементов, один запускатель и манифест, PDB нет, `--inspect` прошёл. GitHub CI ожидает отправки. Production не обновлялся.

## ASTAT BLACK OPS — подсветка Target Matrix · 2026-12-24

При выборе узла Desktop подсвечивает соседние узлы и направленные связи, показывает пояснения, статус проверки и источники узлов. Кнопка возвращает полный отображаемый граф. Связи за пределами первых 60 узлов в подсветку не входят. Release прошёл без предупреждений и ошибок, Desktop Smoke — 242, 12 проверок сайта и проверка публичного раскрытия прошли. Portable x64 `artifacts/AstatRadon-0.5.0-blackops-matrix-focus-20261224-r15-win-x64.zip` содержит 151011996 байт, SHA-256 `276C331BAD210E68C1E745DB1EC3DF1E9EEFF95EF53DB93777ABBC17F84D9E0F`. В архиве 825 элементов, один запускатель и манифест, PDB нет, `--inspect` прошёл. GitHub CI ожидает отправки. Production не обновлялся.

Чтение UTF-8 и SHA-256 в ASTAT Terminal теперь ограничивает объём по фактически прочитанным байтам во время самого потока. Текст имеет предел 64 КиБ, SHA-256 — 100 МиБ; один дополнительный байт приводит к отказу. Это закрывает обход лимита при изменении размера файла после предварительной проверки и не требует загрузки больших файлов целиком в память.

Проверки: Release solution build — 0 предупреждений и ошибок; ServerChecks — 124; Desktop Smoke — 242, включая границу 64 КиБ и отказ на 64 КиБ + 1; публичный BLACK OPS test и public-disclosure gate прошли. Portable x64 `artifacts/AstatRadon-0.5.0-blackops-terminal-streaming-limits-20261224-r11-win-x64.zip`: 151 009 780 байт, SHA-256 `242A69D9FC7BD47A9A28F2656D8343A676D8FA1BA3D9F4CA8F5ABD9318E51281`; 825 элементов, один запускатель, один `files.tsv`, PDB нет; `--inspect` завершился с кодом 0. Все 12 доступных Website/site-tool regression scripts прошли на изменённой странице; GitHub Quality [GitHub Quality](https://github.com/AstatRadon/AstatRadon/actions/runs/51505737338) успешно прошёл Windows Release/regression и PostgreSQL API-интеграцию.
## ASTAT BLACK OPS — ASTAT Terminal повторно проверяет корень лаборатории · 2026-12-24

ASTAT Terminal теперь перед каждой командой перепроверяет, что выбранная корневая папка существует и не стала ссылкой/reparse point после выбора. Если каталог исчез, выполнение команды отклоняется. Это уменьшает риск подмены корня между действиями, но не устраняет все возможные локальные гонки файловой системы и не доказывает владение каталогом.

Проверки: Release solution build — 0 предупреждений и ошибок; ServerChecks — 124; Desktop Smoke — 241, включая исчезнувший корень; все 12 доступных Website/site-tool regression scripts прошли; `git diff --check` прошёл. Portable x64 `artifacts/AstatRadon-0.5.0-blackops-terminal-root-recheck-20261224-r10-win-x64.zip`: 151 009 522 байта, SHA-256 `A8B03E9C3C0F42F07B21A54A4B33BF3F9E03EFCF2AE6682C0AC2AFA39E20CEE9`; 825 элементов, один запускатель, один `files.tsv`, PDB нет; `--inspect` завершился с кодом 0. GitHub Quality [#1558](https://github.com/AstatRadon/AstatRadon/actions/runs/51502233653) успешно прошёл Windows Release/regression и PostgreSQL API-интеграцию. Обновлены публичные русская/английская страницы и документация в исходниках; production не развёртывался.
## ASTAT BLACK OPS — ASTAT Terminal: утверждённая область локальной папки · 2026-12-24

ASTAT Terminal связывает каждую локальную read-only команду с отпечатком папки, явно включённым в утверждённую область операции. Desktop вычисляет и предлагает скопировать `local-folder-sha256:<SHA-256 пути выбранной папки>`; сервер сравнивает токен под блокировкой операции и членства и отказывает, если совпадения нет. В аудит попадают только ключ команды и токен. Хеш пути не доказывает владение папкой или содержимое файлов.

Проверки: Release-сборка — 0 предупреждений и ошибок; ServerChecks — 124 проверки; Desktop Smoke — 240; все 78 Website/site-tool регрессий, public legal gate и синтаксис PostgreSQL-интеграционного скрипта прошли. Portable x64 `artifacts/AstatRadon-0.5.0-blackops-terminal-approved-scope-20261224-r9-win-x64.zip`: 151 009 457 байт, SHA-256 `F5D2197D81919574163A63636582F01497BEA9B88E0C42900D1AAD40F926F15A`; 825 элементов, один запускатель, один манифест, PDB нет; запускатель `--inspect` завершился с кодом 0. Локальный изолированный PostgreSQL fixture отсутствует, поэтому новый end-to-end кейс ожидает GitHub CI.  GitHub Quality [#1529](https://github.com/AstatRadon/AstatRadon/actions/runs/51497373281) прошёл Windows Release/regressions и полную PostgreSQL-интеграцию, включая отказ ASTAT Terminal при отпечатке вне scope.

## ASTAT BLACK OPS — Подтверждённое происхождение YARA · 2026-12-24

Сверен текущий YARA 4.6.0 с официальным подписанным релизом VirusTotal `v4.6.0`. Архив Windows x64 `yara-4.6.0-2443-win64.zip` (2 238 893 байта) совпал с опубликованным SHA-256 `5E7124F173ED442458429AC0F79A4DB2C024CC183C595737D477A7575D81E6DC`. SHA-256 извлечённого `yara64.exe` совпал с уже включённым бинарным файлом: `6B4897B945F408080645EC06E2D2540F067A57A68D5E5830781CDC1D88FC41E2`. Это подтверждает соответствие файла именно этому релизу; проверки остальных зависимостей и условий полного пакета по-прежнему требуются. Публичные RU/EN BLACK OPS страницы и регрессия сайта обновлены. Проверена Release-сборка: 0 предупреждений и ошибок; ServerChecks — 124 успешных проверки, Desktop Smoke — 240, все 78 регрессий сайта прошли. Portable x64 `artifacts/AstatRadon-0.5.0-blackops-yara-provenance-20261224-r7-win-x64.zip`: 151 009 110 байт, SHA-256 `F9FAAF2EB0DE1C7079AEE6385A4EE1ABD6D93EE4560616A1E48CF4C95014F757`; 825 элементов, один запускатель, один манифест, один бинарный файл YARA, PDB нет. GitHub Quality [#1526](https://github.com/AstatRadon/AstatRadon/actions/runs/51491189010) прошёл Windows Release/regressions и полную PostgreSQL-интеграцию.


## ASTAT BLACK OPS — Tactical Review response structure check · 2026-12-23

Module 17 now accepts a manually pasted external response for local structural checks only. The user selects 1–25 allowed records; validation checks the five required section headings and flags GUID references outside that selected set. It does not confirm claims, evidence quality, or hypothesis validity, and response text is not transmitted or saved. Bilingual public project and Website descriptions are updated. Release build (0 warnings/errors), Desktop Smoke, ServerChecks, all 12 available Website/site-tool regressions, public disclosure gate, and diff checks passed. Portable x64 r3 is 150,999,758 bytes, SHA-256 `087AF2FF5A7CE5BDD8925CEFBD9AEE23E44537BBE8FF6E10EF28A8BDFF320FFD`, with 825 entries, launcher and startup manifest, and no PDB. GitHub Quality #1505 passed Windows Release/security/Smoke/legal/site regressions and full PostgreSQL integration.

## ASTAT BLACK OPS — Tactical Review explicit material selection · 2026-12-23

Module 17 now lets the user explicitly choose up to 25 independently accepted operation text records from the bounded operation list, preview the complete prompt, then separately choose whether to copy it. Attachments and rejected/pending records remain excluded. Prompt instructions require source-linked contradictions and hypotheses, separate supplied claims from inferences/unknowns, and treat evidence as untrusted text. No model is called and no data is sent automatically; human verification remains mandatory. Model integration, automated analysis, answer import and hypothesis validation remain open. Public Russian/English descriptions are updated. Release build passed with 0 warnings/errors; Desktop Smoke, ServerChecks, all 12 Website/site-tool regressions and diff checks passed. Portable x64 package r2 is 150,995,532 bytes (SHA-256 `63250D992A41C4F13DB0337666A1BF870FCAEDC11F01190C90BD727033E201D3`) and passed the package script's no-PDB check. GitHub Quality #1503 passed Windows Release, security, Smoke, legal/site regressions and full PostgreSQL integration. Website source is updated; production site remains unchanged.

## ASTAT BLACK OPS — Ответственная передача инцидента · 2026-12-23

Добавлен lead-only шаблон `responsible_handoff_v1`: пять последовательно зависимых и аудируемых задач для проверки полномочий и адресата, фиксации проверяемой хронологии и хешей, разделения фактов и гипотез, минимизации персональных данных и независимой проверки пакета. Шаблон не отправляет сообщения, не экспортирует материалы и не собирает данные с устройств. Desktop показывает запуск только в активной операции; серверная проверка роли, разрешения и аудита остаётся обязательной. Release-сборка прошла без предупреждений и ошибок; ServerChecks, Desktop Smoke, все 78 Website/site-tool регрессий, проверка синтаксиса API-интеграции и `git diff --check` прошли. Portable x64: `artifacts/AstatRadon-0.5.0-blackops-responsible-handoff-20261223-r1-win-x64.zip`, 150,964,417 байт, SHA-256 `C8594BD09A3EA33E796DD80ECE23673D9722A3D2505B0CD874608ADECE9D36E6`, 825 элементов, манифест и launcher присутствуют, PDB нет; launcher `--inspect` завершился успешно. GitHub Quality #1460 прошёл Windows Release/regression и полную PostgreSQL-интеграцию, включая новый шаблон. Источники русского и английского сайта и README обновлены; production API и опубликованный сайт не менялись.## ASTAT BLACK OPS — YARA static-scan increment · 2026-12-23

Добавлен локальный YARA 4.6.0 в Arsenal из официального Windows x64 архива, проверенного SHA-256 `5E7124F173ED442458429AC0F79A4DB2C024CC183C595737D477A7575D81E6DC`; уведомление BSD-3-Clause включено в поставку. Инструмент принимает один образец до 100 МиБ и один самостоятельный исходный UTF-8 `.yar/.yara` файл до 1 МиБ, ограничивает движок 15 секундами, весь процесс — 20 секундами, вывод — 1000 совпавшими правилами; запрещены `include` и compiled rules. Отчёт содержит SHA-256 образца и исходного rules-файла, оба файла открываются read-only во время анализа. Образец не запускается и не отправляется. Match отображается как результат правила, а не как verdict. Полный Desktop Smoke прошёл: 219 проверок, включая синтетический positive/no-match, hash verification и отказ от include; Website 66 и site-tool 12 регрессий прошли. Portable x64 архив `artifacts/AstatRadon-0.5.0-blackops-yara-20261223-r6-win-x64.zip`: 150962120 байт, SHA-256 `A20F7A68555584EAC96D2805DDA8AEC39DFC71272672D1243215E91AB0AE7C55`, 825 элементов, YARA и лицензия включены, launcher/manifest на месте, PDB нет. GitHub Quality #1453/#1454 для предыдущих инкрементов прошёл; новый hash-report CI ожидается. YARA внутри Black Operations с записью в audit, обновляемый ruleset и изолированная динамическая лаборатория остаются отдельными этапами.

## ASTAT BLACK OPS — Vulnerability Hunter CISA KEV enrichment · 2026-12-23

Продолжается развитие модуля 05: scoped NVD CPE lookup проверяет найденные CVE по CISA KEV наряду с FIRST EPSS. Согласие называет NVD, FIRST и CISA; отсутствие CVE в каталоге не означает безопасность. Результат ограничен 20 CVE и использует общий 15-минутный кеш каталога. При недоступности CISA сохраняются NVD и EPSS результаты с отдельным статусом KEV. Полная Release-сборка, ServerChecks, Desktop Smoke, Website/site-tool regressions, portable x64 package и GitHub Quality #1448 прошли; production не развёртывался.

## Administration Overhaul — Audit category filtering · 2026-12-23

Added a source-category filter to the Website Control Center Audit Center and readable category names in both the table and event details. The backend accepts only bounded source keys and applies the selection as a parameterized filter before pagination; Website and API-served assets and compressed variants are synchronized. Added regression checks for all three audit sources and a PostgreSQL integration assertion for role-change-only results and oversized-key rejection. All 79 Website/Control Center regressions pass; the PowerShell API integration script parses. Release solution build completed with 0 warnings/errors, ServerChecks and Desktop Smoke passed. Portable x64 archive artifacts/AstatRadon-0.5.0-audit-category-20261223-r3-win-x64.zip (149,762,386 bytes, SHA-256 0AC988036B6C60D4C30ABAE3D2C234711CDB008B657B834AFC01CF8846567C03; 821 entries, launcher present, no PDB). GitHub Quality run [#51332285400](https://github.com/AstatRadon/AstatRadon/actions/runs/51332285400) passed Windows Release/regression and PostgreSQL integration. Live website and production API remain unchanged.

## ASTAT BLACK OPS — Forensic acquisition workflow · 2026-12-23

Added the fifth lead-only server workflow template `forensic_acquisition_v1`: five dependent tasks cover authority/scope, initial state, original/copy SHA-256 comparison, transfer records, and independent review. It does not collect device data; a matching hash proves byte equality only, not provenance or time. Release build (0 warnings/errors), ServerChecks, Desktop Smoke, 66 Website regressions, 13 site-tool regressions, API script syntax, and diff checks passed. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-forensic-acquisition-20261223-r1-win-x64.zip` (149,762,586 bytes; SHA-256 `5AB955F064F09225C82C97DD9D1BA14A458FCB00E0991E802485B14BF62051AD`; 821 entries, launcher and manifest present, no PDB). GitHub Quality [#51335260215](https://github.com/AstatRadon/AstatRadon/actions/runs/51335260215) passed Windows Release/regressions and PostgreSQL integration. Production and live website remain unchanged.

## Administration Overhaul progress · 2026-12-23

Improved the Audit Center export by retaining event IDs and categories in CSV and clarifying that CSV/JSON include the current authorized result page. The focused regression and all 66 Website checks pass. Release solution build (0 warnings/errors), ServerChecks and Desktop Smoke pass. A portable x64 archive was rebuilt and verified (821 entries, launcher present, no PDB; SHA-256 `06CF8696DB6FCC3A93D5A28A849A09D153936A5955C6B8EFAAE33EB382F170EC`). Production publication remains gated.

## BLACK OPS checkpoint · Target Matrix independent review for links · 2026-12-23

Extended the existing one-time ReviewMatrix flow to directed links: the author cannot review their own link; a different operation member with the capability can accept or reject a pending link with an 8–1000 character reason; completed review state and append-only audit event are written transactionally. Desktop shows link review state separately from the author classification. Added PostgreSQL migration, API route classification (86 Community / 129 Program), integration assertions, UI/client guards, and updated RU/EN public source descriptions. Release solution build (0 warnings/errors), ServerChecks, Desktop Smoke, all 12 site tool regressions, route inventory, and disclosure regression passed. PostgreSQL integration passed in GitHub Quality [#1372](https://github.com/AstatRadon/AstatRadon/actions/runs/51253010557), including self-review denial, independent review persistence, repeat-review denial, cross-operation link-ID denial, and audit history. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-matrix-link-review-20261223-r1-win-x64.zip` (149,719,326 bytes; SHA-256 `0FA7A498696D0F91E6C888C0DF08E5D8F769CAFCC5EB046BC91BBD2B3E3BF468`; 821 entries, launcher and `files.tsv` manifest present, no PDB). Website live publication remains gated by unapproved Terms/Privacy; production is unchanged.

Added a separate `ReviewMatrix` capability and a one-time review of another member's pending entity. The route requires operation membership, an active operation and an 8–1000 character reason; it records reviewer, decision, time and reason transactionally with operation history. Self-review and re-review are denied. Desktop shows review state separately from the author's original classification. Links are still not independently reviewed. Release solution build passed with 0 warnings/errors; ServerChecks and Desktop Smoke passed; all 78 Website regressions passed; route inventory (86 Community / 128 Program), API integration-script syntax and git diff --check passed. GitHub Quality [#1369](https://github.com/AstatRadon/AstatRadon/actions/runs/51250941714) passed Windows Release/security/Smoke/legal/Website checks and the complete PostgreSQL API integration, including self-review denial, independent approval persistence, repeat-review denial, and audit history. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-target-matrix-review-20261223-r1-win-x64.zip` (149,718,408 bytes; SHA-256 `4F6BC27E2980D9DBEAA6BDAC0393C20370D88A11D6F85D9332DCF6D84385FD0C`; 821 entries, launcher and startup manifest present, no PDB). Website live publication remains gated by unapproved Terms/Privacy; no gate was bypassed. Production is unchanged.

## BLACK OPS checkpoint · Vulnerability-triage workflow template · 2026-12-23

Added the second reusable Operation Workflow checklist, `vulnerability_triage_v1`. A lead can add five sequential tasks to record scope and asset, exact CPE/version provenance, CVE applicability conditions, CVSS/KEV/EPSS context, and independent review. The API is designed to persist tasks, dependency edges and audit events together; Desktop and RU/EN public descriptions include the workflow and its limits. Local Release solution build succeeded with 0 warnings/errors; ServerChecks and Desktop Smoke passed; all 78 Website regressions passed; route inventory (86 Community / 127 Program), PowerShell parse, and diff checks passed. GitHub Quality [#1366](https://github.com/AstatRadon/AstatRadon/actions/runs/51248535012) passed Windows Release/security/Smoke/legal/Website checks and the complete PostgreSQL API integration, including the new five-task dependency and audit assertions. Portable x64 archive $archive (149717342 bytes, SHA-256 $h, 821 entries, launcher and startup manifest present, no PDB). Website live publication remains blocked by the current Terms/Privacy legal approval gate; no gate was bypassed. Production remains unchanged.

## CI follow-up · Public release title and clean Windows build · 2026-12-23

GitHub Quality #1347 passed the PostgreSQL integration job, including the full API suite, but the Windows job rejected the public changelog because the product release title was no longer the first line. Restored that required title and moved this increment below it. The clean local Release rebuild now has 0 warnings/errors; this also resolves two CsWinRT1032 warnings from fixed-shape user table columns. The public disclosure test, all Website/site-tool regressions, ServerChecks, Desktop Smoke, API route inventory (86/127), and `git diff --check` pass locally. GitHub Quality #1348 passed both Windows release/regression and PostgreSQL integration jobs. No production service or live site was changed. GitHub Quality [#1354](https://github.com/AstatRadon/AstatRadon/actions/runs/51235590211) passed Windows Release/security/Smoke/legal/Website checks and the PostgreSQL integration job.
## BLACK OPS checkpoint · Intelligence Transfer discussion · 2026-12-23

## BLACK OPS checkpoint · Capability revocation race · 2026-12-23

Fixed a PostgreSQL TOCTOU race in which a BLACK OPS request could pass its capability check before an Owner's revocation committed and then mutate state afterward. Authorization now evaluates role, account, MFA, and capability together while retaining shared locks through response completion. A deterministic integration test holds the revocation transaction, confirms the protected task request waits on its authorization lock, then confirms it receives 403 after revocation commits and leaves the task unchanged. Requests already authorized finish before revocation can commit. Request-lease cleanup now disposes the connection even if transaction start or finalization fails. RU/EN repository and public page copy explains these ordering guarantees. Full PostgreSQL integration passed, including the race and cross-operation object checks; Release build had 0 warnings/errors; ServerChecks, Desktop Smoke, all 78 Website/site-tool regressions, and `git diff --check` passed. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-access-revocation-20261223-r4-win-x64.zip`: 149,713,392 bytes, SHA-256 `2DF7D6DC779D6104DA8476116FE1050D1E9C9EF976538DA5C3C1655442E19B3D`, 821 entries, one launcher, startup manifest present, no PDB files. Full independent IDOR/BOLA route matrix remains open. No production service or live site was changed.

## BLACK OPS checkpoint · Cross-operation object isolation · 2026-12-23

Extended PostgreSQL integration with 13 negative checks using two real operations and foreign records, including an encrypted attachment: task status, assignment, deadline and dependency; material comments, custody, file upload/download/rekey and review; matrix entity links; and approval decisions. Each rebound identifier is denied or not found under the other operation, and SQL assertions confirm foreign task, material, attachment, review, dependency, matrix, and approval records are unchanged. The full API integration suite passed. These targeted checks do not replace the full independent IDOR/BOLA route matrix. No server implementation or production data changed in this test-only increment.

Added operation-member discussion to each material. The append-only comments API requires ReadMaterials plus current operation membership to read, and SubmitMaterials plus membership and an open operation to write; writes lock the operation and commit the comment and metadata-only audit entry together. Blank and over-3000-character comments are rejected. Desktop shows a material discussion feed and comment composer. RU/EN BLACK OPS pages and GitHub descriptions now accurately distinguish comments from the evidence custody chain and disclose the existing single encrypted attachment limit. Full PostgreSQL integration passed (member read/write, nonmember 403, blank 400, audit record); Release build had 0 warnings/errors, ServerChecks, Desktop Smoke, all website/site regressions and API route inventory (86 Community / 127 Program) passed.  Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-material-comments-20261223-r2-win-x64.zip`: 149,715,310 bytes, SHA-256 `5BE156B98800E3718E05F4BA17C298D6DF48652C0E4A204B9C881C138C19F034`, 821 entries, one launcher, startup manifest present, no PDB files. Live Website candidate preflight refused publication because Terms/Privacy is still marked unapproved; source edits are ready but the live site is unchanged. No production service was changed.
# ASTATRADON 0.5.0 — COMPLETE PLATFORM OVERHAUL

Updated: 2026-12-23

## ASTAT BLACK OPS — Safe malware static-triage workflow · 2026-12-23

Продолжается реализация модуля 10: добавлен доступный руководителю операции пятишаговый серверный шаблон статического разбора образца. Он фиксирует полномочия и источник, размер и SHA-256, согласованный пассивный осмотр, контекст сигнатурных/репутационных совпадений и независимую оценку. Создание задач, последовательных зависимостей и audit-событий использует существующий транзакционный маршрут. Образец не исполняется и не передаётся наружу; интеграция YARA, анализ в изолированной лаборатории и автоматическое вынесение вердикта остаются открытыми. Сборка Desktop и ServerChecks прошла без предупреждений и ошибок; Desktop Smoke, ServerChecks и все 12 Website/site-tool regressions прошли. Portable x64 архив `artifacts/AstatRadon-0.5.0-blackops-malware-static-triage-20261223-r1-win-x64.zip`: 149764035 байт, SHA-256 `532C885BF67BA981B68BABBA609FD378FA3516836F04CEB143CB86E1AAF4EC77`, 821 элемент, launcher и Desktop EXE на месте, PDB отсутствуют. PostgreSQL integration probe добавлен, но в этой локальной среде не запускался; live Website и production API не изменялись.

## ASTAT BLACK OPS — Operation Report read-time integrity · 2026-12-23

The server recomputes SHA-256 for every numbered report version before returning it, compares digests in constant time, and rejects the whole history with HTTP 409 if any content no longer matches its saved hash. A PostgreSQL regression deliberately alters one disposable version, verifies that content is withheld, restores it, and checks successful verification. This detects content/hash divergence; report completeness and certified external evidence preservation remain open. Release build (0 warnings/errors), ServerChecks, Desktop Smoke, 66 Website regressions, 13 site-tool regressions, API script syntax, public disclosure regression, and diff checks pass. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-report-read-integrity-20261223-r1-win-x64.zip` (149,762,647 bytes, SHA-256 `310489707756CB7CA9AF9D7E0D9344B316310CD4248C6310294AA1AAE59E0C3B`; 821 entries, launcher and manifest present, no PDB). GitHub PostgreSQL tamper/restore integration is pending.

## BLACK OPS checkpoint · Black Vault declared digest binding · 2026-12-23

Digital Forensics / Black Vault now binds a material's optional declared SHA-256 to its attachment: the server's atomic attachment insert accepts only the matching digest. A mismatch returns conflict without storing an encrypted file or adding a custody event. The PostgreSQL integration test verifies both the denial and unchanged storage/history, then uploads the matching fixture. Release build passed with 0 warnings/errors; ServerChecks, Desktop Smoke, all 78 Website/site-tool regressions, API route inventory (86 Community / 133 Program), PowerShell syntax, and public disclosure checks passed. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-vault-digest-bind-20261223-r1-win-x64.zip`: 149724142 bytes, SHA-256 `7F96C9E016D0084E5022CFF34E262CF620A1980477E06FCC15E6987D7A02222D` (821 entries, launcher and startup manifest present, no PDB). GitHub CI pending. No production change.

## BLACK OPS checkpoint · Scope-bound PTR reverse DNS · 2026-12-23

Network Recon adds a passive reverse-DNS lookup for a public IP address. The API requires the exact address to be present in an active operation's authorized scope, operation membership, and `UseTools` before querying DNS over HTTPS. Responses are bounded and successful requests are recorded in operation history. Desktop uses the existing public-IP field and states that a PTR name is a DNS association, not proof of ownership, service availability, or attribution. Added pure IPv4/IPv6 reverse-name checks, ServerChecks guards, an integration probe for out-of-scope denial, and bilingual public source descriptions. Release build (0 warnings/errors), ServerChecks, Desktop Smoke, all 78 Website/site-tool regressions, API route inventory (86 Community / 133 Program), API integration-script syntax, and diff checks passed. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-ptr-20261223-r1-win-x64.zip`: 149724087 bytes, SHA-256 `83098EA31B0578624E612F2E841ECE77B1ED0102CC70DA1DCAB2A865EB4D388C` (821 entries, one launcher, startup manifest present, no PDB). GitHub Quality [#1383](https://github.com/AstatRadon/AstatRadon/actions/runs/51264809874) passed both Windows release/regression and PostgreSQL integration jobs. No production service or live website change.

## BLACK OPS checkpoint · Explicit task-list membership denial · 2026-12-23

GitHub Quality #1362/#1363 exposed an inconsistency in `GET /black-ops/operations/{id}/tasks`: nonmembers received HTTP 200 with an empty list, unlike the other operation-scoped collections which return 403. Added an explicit server membership check before querying tasks and a ServerChecks guard to preserve it. This makes the operation membership boundary consistent and prevents a successful response for an unauthorized operation. Local Release build passed with 0 warnings/errors; ServerChecks, Desktop Smoke, all 12 Website/site-tool checks, API route inventory (86/127), and diff checks passed. GitHub Quality [#1364](https://github.com/AstatRadon/AstatRadon/actions/runs/51245351958) passed Windows Release/security/Smoke/legal/Website checks and the complete PostgreSQL integration suite, including all nine collection denial probes and three cross-operation material read probes. Production remains unchanged.

## BLACK OPS checkpoint · Cross-operation read isolation · 2026-12-23

Extended the independent two-operation integration fixture to verify object-level read isolation for material comments, custody history, and encrypted attachment bytes. The caller is deliberately a member of both operations, so each request must be denied because the material UUID belongs to the other operation, rather than because the caller lacks membership. The endpoints are expected to return 404 without disclosing whether the foreign object exists. PowerShell syntax and `git diff --check` passed. Full PostgreSQL integration could not run in this checkout because its isolated PostgreSQL tools, credentials, and data directory are absent; run GitHub Quality before treating these new assertions as verified. No production service or data changed.

Extended the same fixture with denial checks for the nine operation-scoped collection reads (communications, members, materials, matrix, surface, tasks, history, report versions, and approvals) using a valid BLACK OPS specialist assigned only to the other operation. This separates membership isolation from resource-ID binding. These new assertions require the PostgreSQL CI run for runtime verification.

Local verification after both test additions: full Release solution build succeeded with 0 warnings/errors; ServerChecks passed; Desktop Smoke passed; all 12 Website/site-tool checks passed; all 86 Community and 127 Program routes map one-to-one to authorization probes; PowerShell syntax and `git diff --check` passed. The PostgreSQL integration assertions remain unexecuted locally, and GitHub currently reports no Actions run/status checks for commits `d6812e8` or `eff18d0`.

## BLACK OPS checkpoint · Evidence-intake workflow template · 2026-12-23

Added the first reusable Operation Workflow checklist, `evidence_intake_v1`. A lead can add four server-created tasks in order: verify basis/scope, record provenance, verify copy and SHA-256, then perform an independent review. The API serializes creation under the operation lock and commits tasks, three prerequisite edges, and seven audit entries together; unknown templates, non-leads, and closed operations are rejected. Desktop exposes the action, and RU/EN public pages describe the single available template and remaining limits. Release build (0 warnings/errors), ServerChecks, Desktop Smoke, all website regressions, and API route inventory (86 Community / 125 Program) passed. Full PostgreSQL integration passed, including template persistence, exact dependency edges, audit count, role checks, and closed-operation denial. GitHub Quality [#1345](https://github.com/AstatRadon/AstatRadon/actions/runs/51226037258) passed Windows Release/regressions and PostgreSQL integration. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-operation-template-20261223-r1-win-x64.zip`: 149,714,522 bytes, SHA-256 `24D4075F639585F64D1B1826655461E63EE864052DAB2B7FDF4D043B65F03AD0`, 821 entries, launcher and startup manifest present, no PDB files. The Website candidate preflight still refuses publication because Terms/Privacy approval is marked unapproved; source changes remain local and the live site is unchanged. No production service was changed.

## BLACK OPS checkpoint · Isolated Tactical Communications rooms · 2026-12-22

Extended operation messaging into four server-isolated rooms: `general`, `intelligence`, `coordination`, and `reporting`. Room names are allow-listed and messages are filtered by both operation and room; member/capability checks and the operation-close lock remain in force. Desktop lets the member select a Russian-labelled room. Release build (0 warnings/errors), ServerChecks, Desktop Smoke, all Website regressions, public route inventory (86 Community / 119 Program), and public disclosure checks passed locally. The integration script verifies room separation and rejects unknown rooms. GitHub Quality #1303 passed Windows Release/regressions and PostgreSQL integration, including the room isolation checks. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-communications-rooms-20261222-r1-win-x64.zip` (149706823 bytes; SHA-256 `CBD8A2FCCAFB0B66F84E74B420BF844812E6C96A418A883BBE076B4B737D0139`; 821 entries, startup manifest present, no PDB). Production remains untouched.

## BLACK OPS checkpoint · Tactical Communications · 2026-12-22

Added a first operation-scoped text channel. Both read and send require the separate Communicate capability and current operation membership; reads return the latest 100 messages in chronological order with author/time. Messages are bounded to 4000 characters, stored server-side and audited without copying message content into the audit detail. Sending takes an operation row lock and is denied after closure. Desktop shows the operation feed and composer. RU/EN BLACK OPS public module descriptions now say Partial and disclose that rooms, realtime delivery and attachments are not implemented. Release solution build passed with 0 warnings/errors; ServerChecks, Desktop Smoke, all 15 website regressions, API integration script parse, and route inventory (86 Community / 119 Program) passed. GitHub Quality #1300 passed Windows Release/regressions and PostgreSQL integration, including nonmember denial, capability enforcement, invalid-message rejection and closed-operation write lockout. Portable x64: `artifacts/AstatRadon-0.5.0-blackops-communications-20261222-r1-win-x64.zip` (149705880 bytes; SHA-256 `19CE9720AD4848DD9EE457F4CF6A054B7A9BA1EA9F749812C39B6D9E9616B0D0`; 821 entries, 543 non-empty Desktop payload files, no PDB). Production remains untouched.

## BLACK OPS checkpoint · IOC Hunter adds URLhaus · 2026-12-22

Added operation-scoped URLhaus exact lookup for public HTTP(S) URLs and SHA-256 values. The route requires the same active operation, exact scope match, `UseTools`, and external-query confirmation as ThreatFox; values stay in JSON POST bodies. URL responses are validated before provider access, response fields and hashes are bounded/sanitized, and successful cache hits and provider queries are audited. Desktop lets the member select ThreatFox or URLhaus, confirm external submission, review bounded results and explicitly save a low-confidence hypothesis summary. Local Release build, ServerChecks, Desktop Smoke (207), all 15 website regressions, 86 Community/117 Program route inventory, API script syntax and diff checks passed. GitHub Quality #1296 passed for commit `f6c4dbbd06cf6d59b91400c64c835c69ab5f157c`: Windows Release/regressions and PostgreSQL community authorization integration. Portable archive: `artifacts/AstatRadon-0.5.0-blackops-ioc-providers-20261222-r6-win-x64.zip` (149,704,561 bytes; SHA-256 `8D777261DBD89A3220BBE60D9C60AC1A82788FD09D73961B88AA6D2EE74A2545`; 821 entries, 543 Desktop payload files, no PDB). Production remains untouched.

## BLACK OPS checkpoint · IOC Hunter Desktop workflow · 2026-12-22

The operation UI requires explicit consent before sending an in-scope IOC to ThreatFox; the server also requires a confirmation flag. It renders at most 30 bounded results as text, warns that zero matches do not establish absence and that external reports do not establish attribution, and offers a separate user action to submit a short hypothesis summary to operation materials. The material uses low confidence and retains a SHA-256 only when the IOC itself is a 64-character hash. No provider response is saved automatically. Solution Release build, Desktop Smoke (207 assertions), ServerChecks, all 15 website regressions, route inventory and portable artifact verification passed. PostgreSQL API integration remains pending.

## BLACK OPS checkpoint · Scoped IOC Hunter first integration · 2026-12-22

Added an operation-scoped ThreatFox lookup endpoint. It requires a signed-in BLACK OPS account with `UseTools`, explicit external-query confirmation, active operation membership, an active operation, and exact case-insensitive IOC membership in declared scope before any provider request. Results are bounded and sanitized, cached only in server memory for five minutes, returned with `no-store`, and every successful lookup including cache hits is audited. Desktop requires explicit consent, renders the bounded result as text, warns against treating no matches as proof of absence or external reports as attribution, and offers a separate action to save a low-confidence hypothesis summary as an operation material. Nothing is auto-saved. Solution Release build, ServerChecks, Desktop Smoke (207 assertions), all 15 website regressions, route inventory (86 Community/116 Program), PowerShell parse, and diff checks passed. PostgreSQL end-to-end integration was not run locally; provider responses need a server ThreatFox key and material submission needs `SubmitMaterials`. Operation-scoped URLhaus remains open. RU/EN BLACK OPS source pages and GitHub docs state the partial status. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-ioc-consent-20261222-r5-win-x64.zip` is 149,703,513 bytes (SHA-256 `7DBD9FA29A05E621ECC36A640F4FB475BD0D061E2CE31C4B6CD4E70AF1B10DD6`, 821 entries, 543 non-empty Desktop payload files, 0 PDB). Production and deployed website assets remain untouched.

## BLACK OPS checkpoint · Separate account capabilities · 2026-12-22

Added a server catalog of separate account capabilities for operation/member management, materials, matrix, attack surface, tasks, approvals, and `UseTools`. Owner-only capability changes require step-up password/MFA, eligible active membership, an 8–500 character reason, auditing, and revocation of all target sessions. Revoking BLACK OPS membership clears capabilities and records before/after arrays. Module API routes enforce their matching capability in addition to protected specialist membership, MFA, account state, operation membership, and existing lead/assignee checks. Desktop now shows and edits each member's capability set. No actual BLACK OPS tool execution or tool-run auditing exists yet; `UseTools` is a grantable boundary only. Local Release build passed; ServerChecks passed (including the new authorization inventory); isolated PostgreSQL integration is unavailable in this checkout. RU/EN BLACK OPS documentation and source website were updated; deployed `dist/` and production remain untouched. Verification complete: Desktop Smoke passed, all 65 Website tests passed, ServerChecks passed, and git diff --check passed. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-capabilities-20261222-r1-win-x64.zip` is 149684263 bytes (SHA-256 `9372428A80163ED3D0B02C61172A20AA5F10EC75487FA323E1B961D9A6298F3A`, 821 entries, 543 Desktop payload files, manifest hashes all match, launcher included, no PDB). A temporary Windows PowerShell 5 invocation could not parse the existing UTF-8 no-BOM release script; rerunning the same build with PowerShell 7 succeeded without editing that script. PostgreSQL integration is not available locally. Production was not touched.
## Current development checkpoint · Attack Surface Analyzer inventory increment

Active operations can hold a manual inventory of domains, technologies, services, certificates, and configurations. The server requires BLACK OPS access and operation membership, an active operation (which itself requires independent approval), and exact case-insensitive equality between the supplied scope reference and one comma/semicolon/newline-separated item in the operation's declared authorized scope. Inventory entries retain their source, classification, confidence, and actor/time audit. Desktop supports viewing and adding entries. No active scanning or asset verification runs. Release build, ServerChecks, Desktop Smoke, API script syntax, Website regressions (76), and route inventory (86 Community/103 Program) passed locally. PostgreSQL integration CI is pending. No production deployment was made.

## Previous development checkpoint · Target Matrix first increment

Operation members can create typed entities (domain, IP, URL, email, hash, account, other) and directed links inside an operation. Entities and links carry explicit fact/hypothesis/lead classification, confidence, and source context. Server checks operation membership, keeps both endpoints within the same operation, blocks writes after closure, and audits each write. Desktop presents entity and link creation and the member-scoped graph. This is manual data and does not verify claims or query external systems. Release build, ServerChecks, Desktop Smoke, Website regressions, API script syntax, and route inventory (86 Community/101 Program) pass locally. GitHub Quality run [#1222](https://github.com/AstatRadon/AstatRadon/actions/runs/51064832568) passed the complete PostgreSQL integration and Windows Release/security/Smoke/legal gate/Website regression suite. Portable x64 archive built and inspected: `artifacts/AstatRadon-0.5.0-blackops-target-matrix-20261222-r2-win-x64.zip` (149,664,639 bytes; SHA-256 `34F7D0859288C8EC38D2AF69CDE41C5C2B84C81AFE6CE8AF6347AAD38D9D1263`, 821 entries, 544 Desktop payload files, launcher present, no PDBs). Production was not deployed.

## Previous checkpoint · Intelligence Transfer metadata records

Operation members can submit operation-scoped text records with a source label/reference, summary, confidence, fact/hypothesis/lead classification and optional SHA-256. A lead reviews pending records with a reason; the submitter cannot review their own item. Records and decisions are audited. Desktop presents the submission and review flow. The format does not upload files or fetch source references, and no secure file transfer or per-tool authorization exists. Release build, ServerChecks, Desktop Smoke, all 66 Website regressions, route inventory (86 Community/98 Program), API integration-script syntax, and diff checks pass locally. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-materials-20261222-r2-win-x64.zip` is built (149,655,721 bytes; SHA-256 `5EB175E78145B951B87EA8BDC7172A228BEE97F759D0BB1D56146FACF453CEA5`, 821 entries, 544 Desktop payload files, launcher present, no PDBs). GitHub Quality run [#1217](https://github.com/AstatRadon/AstatRadon/actions/runs/51059662196) passed Windows Release/security/Smoke/legal gate/Website regressions and complete PostgreSQL integration. No production deployment was made.

## Previous development checkpoint · Operation Center approvals

Operation leads can request reasoned review of a draft; a separate non-lead member can approve or reject it, and leads cannot self-approve. Draft-to-active requires an approved request. Request, decision and transition are audited. Desktop presents the workflow. Release build, ServerChecks, Desktop Smoke and route inventory (86 Community/95 Program) pass locally. GitHub Quality run [#1214](https://github.com/AstatRadon/AstatRadon/actions/runs/51056045692) passed the complete PostgreSQL integration and Windows Release/regression suite. Production remains untouched.

## Previous checkpoint · Operation Center tasks

Operation leads can assign an already-active BLACK OPS specialist with MFA to an open operation by ASTAT ID or UUID. Leads can create operation tasks, optionally assign each only to a member of that operation, and record creation and status changes in operation history. Members see tasks only inside assigned operations; only the lead or task assignee can change status, and closed operations reject task edits. A separate member approval is required to activate a draft; request, decision and transition are audited. GitHub Quality run #1214 passed PostgreSQL integration for approvals and operation authorization. Production remains untouched.

## Current development checkpoint · 2026-12-22

Operation Center supports member-scoped drafts/listing, lead-only validated lifecycle transitions, reasoned audit entries, member-visible history, lead-controlled assignment of eligible BLACK OPS specialists with MFA, lead-created tasks assigned only to members, and task status transitions by the lead or assignee with audit records. Closed operations reject task edits. Draft activation now requires separate member approval. The protected functional role `BlackOperationsSpecialist` is separately cataloged with only `AccessBlackOperations`; access also requires MFA and an eligible account state. It is not an administrative role. Scope and authorization basis remain user-entered claims and do not authorize actions or run checks. Tool/material permissions, rooms, and the remaining modules are open. RU/EN public descriptions state this partial status. Do not deploy production without the release approval described below.

## Active objective

## BLACK OPS checkpoint · SPECTRE transport header validation · 2026-12-23

SPECTRE packet summaries now reject UDP segments shorter than the minimum header or declaring an invalid datagram length, and reject TCP segments without a complete minimum header or with an invalid/truncated data offset. Smoke fixtures cover short declared UDP data and invalid TCP offsets. Public RU/EN BLACK OPS module descriptions, both README variants, and change logs were updated. The module remains partial: no TCP stream reassembly, full decoding, visualizations, filters, or traffic capture. Verification: `dotnet build AstatRadon.sln -c Release --no-restore` passed with 0 warnings/errors; Desktop Smoke and ServerChecks passed; all 66 Website regressions and 12 site-tool checks passed; PowerShell API integration script parsed and `git diff --check` passed. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-spectre-transport-20261223-r1-win-x64.zip` is 149,762,993 bytes, SHA-256 `DE87D6464614D59C16491EA41BF10091BBCF4C5AD745CB5AA6885660F341A3F1`, with 821 entries, one launcher, startup manifest, no PDB; packaged launcher `--inspect` passed. GitHub CI is pending push. Production and the hosted site are unchanged.

Complete the user-provided “ASTATRADON — GLOBAL DEVELOPMENT TASK, Version 0.5.0 — Platform Overhaul” while preserving existing data and avoiding unapproved destructive production changes. The specification covers the Desktop app, public Website, API, PostgreSQL/local storage, authentication and roles, user-facing modules, security, accessibility, localization, performance, documentation, release packaging, and verification. The detailed implementation record is in [docs/PLATFORM_OVERHAUL_0.5.0.md](docs/PLATFORM_OVERHAUL_0.5.0.md); the attached specification remains the source of the full requirement list.

The section-by-section acceptance status for all 31 specification sections is tracked in [docs/PLATFORM_OVERHAUL_ACCEPTANCE_0.5.0.md](docs/PLATFORM_OVERHAUL_ACCEPTANCE_0.5.0.md); completion remains unproven while any listed acceptance gate is open.

The user has also supplied the separate “ASTATRADON — BLACK OPS EXPERIMENT” objective. Its public description is in [BLACK_OPS.md](BLACK_OPS.md), with stage gates in the attached specification. The protected specialist role is now established, but the closed BLACK OPS workspace and modules are still incomplete. No module should be described as complete without its server, UI, authorization, safety, and verification paths. Public deployment remains subject to existing legal/release gates; do not touch production without the required approval.

## Current verified state

- 2026-12-22 BLACK OPS Operation Center now supports member-scoped tasks and independent approval before draft activation. A lead requests review; a different non-lead member approves or rejects with a reason; the lead cannot self-approve. Activation is denied until approval. Changes are audited, and Desktop plus RU/EN public descriptions include the workflow. Local Release build, ServerChecks, Desktop Smoke, all 65 Website regression scripts, route inventory (86 Community/95 Program), PowerShell parse, and diff checks passed. Portable archive: `artifacts/AstatRadon-0.5.0-blackops-approvals-20261222-r2-win-x64.zip` (149,655,264 bytes, SHA-256 `B0EA4866F4CA54D174EE5371DBB6C651881962001F0766C7DDAA540F4DF9A358`, 821 entries, no PDB). Commits `c9d1e8e85baeaf33766e9ff147e81409516d920e` and `f63ac23` (moderation-state enforcement for review actors) are pushed. PostgreSQL CI workflow run is pending/unavailable in the current GitHub run lookup; local DB fixture is absent. Other BLACK OPS modules and production publication remain open.

- 2026-12-15 achievement icon rendering: commit `f3848144f5575ac8b83d801ece923fe4c0403e2f` pushes the server catalog's icon to Desktop progress and both Web profile sources. ServerChecks verifies all 64 catalog icons are mapped/rendered; Desktop Release build and Smoke, the focused Website achievement test, full ServerChecks, and GitHub Quality run #1015 passed. A fresh Desktop package `artifacts/AstatRadon-0.5.0-achievement-icons-20261215-win-x64.zip` (149,601,501 bytes; SHA-256 `88F160F2FFC00CCFC97CE00DCBDBC38368179853B04E08EFE4CF6F2996AFA070`) has 543/543 manifest hashes, no PDB symbols, and packaged Startup `--inspect` exits 0. Production website and paired release remain gated; no production state changed.
- 2026-12-15 Guest Dispatch update: commit `9de01374e35529f338126fc96c292572be7fa81a` is pushed to the working branch. Guests can see bounded public announcement summaries in Desktop; full bodies, read receipts, and archive still require authentication. The fresh portable package is `artifacts/AstatRadon-0.5.0-dispatch-public-qa3-20261215-win-x64.zip` (149,600,663 bytes; SHA-256 `4399ACA82D59FF0A838351129F37A482B800C5076CE5378C74F285E897DB3E3A`), with 543/543 manifest hashes verified. GitHub Quality run #940 (`49529908424`) passed both Windows release/security/Smoke/Website/legal-gate and PostgreSQL community integration jobs.
- 2026-12-15 current-HEAD package refresh: rebuilt `artifacts/AstatRadon-0.5.0-qa415-20261215-win-x64.zip` from HEAD `4b700baf39603b4b589d4956409068a8122398f7` (149,600,655 bytes; SHA-256 `83499DC40DE0D3EB92AA30EF8F19D2F5B4F556BACFDC2A5F785A7DCAC89D3439`). All 543 Desktop manifest hashes match; no PDBs are present; Startup `--inspect` exits 0. Quality run #946 passed for the documentation commit; product sources are unchanged from the Dispatch update covered by #940.
- 2026-12-15 read-only live preflight: all required nonlegal public pages, readiness endpoints, release API, and download manifest return HTTP 200; API and Website manifest agree at 149,011,451 bytes with SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`. `/terms/` and `/privacy/` return 404, so production publication remains gated. No production service, content, release metadata, account, or user data changed.
- 2026-12-15 Forum coverage update: added per-account topic reactions and bookmarks plus distinct-account view totals to PostgreSQL, the authenticated API, Website, and Desktop. The topic list exposes reaction state, bookmark filtering, and view counts; request handlers validate reactions and keep saved topics private to each account. Release solution build (0 warnings/errors), Desktop Smoke, all Website/Control Center regressions, and the 84-route Community inventory pass locally. The API/PostgreSQL integration assertions cover idempotent views, bookmark privacy/filtering, reaction state/counts, invalid emoji, and anonymous denial. GitHub Quality run #916 passed both PostgreSQL integration and Windows release/security/Smoke/Website checks. No production service or account was changed.
- 2026-12-15 production recheck: `scripts/Test-PublicSiteRelease.ps1` confirmed all 17 nonlegal routes, ready health endpoints, required checked security headers, and API/Website Beta 0.5.0 manifest parity (149,011,451 bytes; SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`). Live Workspace HTML and audit UI script also matched local source hashes exactly. Terms and Privacy still return 404, so the complete preflight remains gated. This was read-only; no production state changed.
- 2026-12-15 current-source Website recheck: all 47 `tests/Website/*.cjs` regressions and all 10 `sites/astatradon/tools/test-*.cjs` checks passed locally. The public disclosure scan covered 505 available public text files. This was not a production deployment or independent CI run; website/API product files and production data were unchanged.
- 2026-12-15 QA evidence correction: a read-only snapshot of a process under the `guest-global-search-qa-20261215` package path showed an authenticated Administrator state and primary-display origin X=163. No interaction or data mutation occurred. Desktop data is shared under `%LOCALAPPDATA%\AstatRadon`, so the folder name does not provide an isolated guest profile. This run is excluded from guest and secondary-display acceptance. Avoid foregrounding that window while the primary display is in use; continue independent source/release checks or use a freshly confirmed guest session on the secondary QA display.

- Refreshed the current-source Windows x64 Desktop candidate from commit `eef4cae3f1c6853a65a39b975a743a140293bd4d`: `artifacts/AstatRadon-0.5.0-overhaul-refresh-20261214-r1-win-x64.zip`, 149,588,889 bytes, SHA-256 `D2720EFC3A63B4477A19506D63B13A829B5C87F2B73B0E46803732F2EF7F54E1`. ZIP validation found 818 entries, 543 Desktop manifest rows, zero hash mismatches, and no PDB files; the packaged launcher's `--inspect` exited 0 without starting an account session. It is a local Desktop candidate only; the Site candidate builder correctly remains gated by unapproved Terms/Privacy pages, so no unpaired package is being presented as a complete release.
- Fresh read-only preflight on 2026-12-14: all 13 nonlegal public pages, `/health`, `/api/health`, `/api/releases`, and `/download/release.json` returned HTTP 200; both health endpoints are `ready`, and the API catalog exactly matches the Website manifest (149,011,451 bytes; SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`). `/terms/` and `/privacy/` still return 404, so preflight exits with those two known legal publication gates. Fingerprint-pinned read-only SSH reports 1,894,020 kB RAM, 1,169,936 kB available, 0 swap, 40,895,299,584 bytes root free; API/Nginx/PostgreSQL are active and API `NRestarts=0`. Memory now exceeds the documented 352 MiB deployment guard, but no production change was made.
- Added a Desktop Smoke regression that extracts all Arsenal catalog operation IDs and verifies each maps to either an explicit Desktop dispatcher or a shared local-tool handler. The full Smoke suite passed locally, including the new assertion. Commit `f51b4d96ff22ea6bf03d4b00a8dc9c8158ee10af` is pushed to PR #59; GitHub Quality run #667 (`49408392387`) passed both Windows release/security/Smoke/Website checks and PostgreSQL community authorization integration. No Website assets or production services were changed.
- Pushed documentation checkpoint `70e04c958679e39ba1c07daa988609dd3c723cbe`; GitHub Quality run #665 (`49405192582`) passed both Windows Release/security/Smoke/Website regressions and PostgreSQL community authorization integration. On the isolated 0.5.0 QA package, moved its window to the adjacent display, observed the available capture expand from 960×1032 to 1904×1032, and confirmed the wide Arsenal layout plus working sidebar navigation. A local text-analysis fixture returned the expected 16 code points, 3 words, and `alpha: 2` / `beta: 1`; the fixture was cleared and the package returned to Overview. This is a focused multi-display and local-tool spot check, not full DPI/Narrator or feature acceptance.
- Draft PR #59 is open for review at https://github.com/AstatRadon/AstatRadon/pull/59. GitHub Quality run #663 (`49404251914`) passed for commit `b827da11e7e4665ebb9929b3f647126d076cf195`: Windows Release/security/Smoke/Website checks and PostgreSQL community authorization integration both succeeded. The PR is not merged and nothing was deployed by opening it; release gates below remain open.
- The current source includes a strict trusted-device IP regression gate covering both challenge issuance and session creation, including IPv4-mapped IPv6 and invalid inputs. Release ServerChecks and Desktop Smoke pass.
- GitHub Quality run #643 (`49372861094`) passed for source commit `ace48fba7f6cf18a0d03d5a8080b82abe4d5ce44`, including Windows Release/security/Smoke/Website regression checks and Linux PostgreSQL authorization integration.
- Hardened Overview layout selection so negative and non-finite widths fall back to one column, and moved row/column index mapping into the pure policy for direct Smoke coverage. Smoke passed with the edge cases and 1/2/3-column position checks; isolated Desktop Release built with 0 warnings and 0 errors. Current-source guest windows visually confirmed all three card layouts on the secondary display. Quick actions now stack vertically below 820 DIP, and the compact state was rechecked after the fix; broader resize/DPI acceptance remains open.
- The current-head comprehensive `scripts/Test-CommunityApi.ps1` run passed against a fresh PostgreSQL 16 cluster bound to loopback on port 55432. It covered database migrations and authorization matrices, authentication/session rotation, MFA and recovery, strict trusted-device/IP checks, community/Nexus, Forum, Dispatch, Support and attachments, Academy/CTF/XP, achievements, profile privacy/uploads, rate limits, and bounded public intelligence routes. The isolated test database was stopped after the run. No production service or account was used.
- The full Release solution build passed with 0 warnings/errors using an isolated output directory because QA Desktop windows lock normal build outputs. The local QA archive is not the public download and has not been paired with a publishable Website candidate.
- The read-only public preflight passed 17 non-legal routes and health/release-manifest checks. `/terms/` and `/privacy/` return 404; local legal copy is explicitly unapproved, so the release builder correctly refuses publication.
- A fresh read-only public preflight on 2026-12-14 again confirmed the home page and 17 required non-legal routes, both health endpoints (`ready`), security headers, and exact API/catalog-to-download-manifest parity (149,011,451 bytes; SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`). It exits with only the known `/terms/` and `/privacy/` HTTP 404s; no site/API content or release metadata was changed.
- Fixed the Intelligence local graph at mobile widths: its SVG no longer forces a 700 px minimum, and the stylesheet uses a fresh cache key. Headless Chrome confirmed no overflow at 375, 500, and 768 px. All Website/Website-tool regressions passed locally; GitHub Quality run #655 (`49388334996`) passed. The static-only Website update is live at `/srv/astatradon/releases/site-20261214-intelligence-graph-responsive-r1/root`; live page/CSS hashes match the source, only those two files differ from the previous immutable root, and the root-only backup manifest and rollback link verify. Nginx syntax, HTTPS/CSP/HSTS, public route 200, API `ready`, and API restart count 0 were confirmed. API, PostgreSQL, account data, and release catalog were not changed.
- Extended the local Intelligence graph with accessible zoom/pan, keyboard controls, cursor-anchored Ctrl+wheel, and responsive layout retaining 13 px labels. A headless browser with nine local fixture entities passed at 375/500/768 CSS px without horizontal overflow; zoom, reset, pan, and click suppression all passed. All 57 Website and Control Center regression scripts passed. Commit `f9047c453f4e1c14d42a7fd345bd3a9a355824f4` is pushed; GitHub Quality run #657 (`49393653476`) passed. The static-only update is live at `/srv/astatradon/releases/site-20261214-intelligence-graph-zoom-r1/root`, with verified exact four-file diff, matching live hashes, protected backup manifest, and rollback root. API health is `ready`, API restart count 0. Full 0.5.0 objective remains open.
- On the isolated Guest QA copy on the 1904×1032 secondary display, Tab visibly focused a navigation item and Enter opened Investigations; UI Automation exposed its headings, local-only storage notice, search, and case actions. Returned the window to Settings; no case, account, or user data changed. Narrator speech and broader DPI acceptance remain open.
- On the isolated Guest QA copy at 1904×1032, ran the local Arsenal text analyzer with the fixture `alpha beta alpha`; it returned 16 code points, 3 words, and frequencies `alpha: 2`, `beta: 1`. The tool was marked local, and the window was returned to Settings. No network request, login, history entry, or record change occurred. Other monitors are now also available for further QA at the user's direction.
- Community sync now has a regression that compares every Website source asset with the API-served copy byte-for-byte, not only the HTML and stylesheet. All 12 current files matched, and all 46 Website regression scripts passed.
- Recent work also verified the Windows Release build, Desktop Smoke, Website regressions, startup manifest, third-party notices, and dependency audit. These checks cover only their stated scope and do not establish full product acceptance.
- Production Website and API were not changed by the latest QA/documentation update.
- Improved Desktop Overview density: dashboard cards now reflow to one column below 640 px, two columns at 640–1119 px, and three columns at 1120 px or wider; the grid recalculates when the window changes size. The isolated Release build and Desktop Smoke passed, and the current guest Overview was visually checked on the secondary 1904×1032 QA monitor. No sign-in, production request with a mutation, Website/API deployment, or user-data change occurred. See the latest entry in `docs/PLATFORM_OVERHAUL_0.5.0.md`.
- Follow-up visual resize QA confirmed the 2-column state on the same QA monitor after reducing the content width. The 1-column state has since been visually confirmed in the current-source guest window; full resize/DPI acceptance remains open.
- Extracted the Overview column breakpoint choice into `OverviewCardLayoutPolicy` so the Desktop Smoke suite can exercise it directly. Runtime checks pass at 0, 639.99, 640, 1119.99, and 1120 DIP; Smoke passes, and the isolated Desktop Release build completes with 0 warnings/errors. The one-column visual check is now recorded below.
- GitHub Quality run #640 (`49368398127`) passed for commit `fff21f461cbe471518363fb12041a05e3b10f42d`: Windows Release/security/Smoke/Website regressions and Linux PostgreSQL authorization integration all succeeded.
- GitHub Quality run #643 (`49372861094`) passed for the exact-breakpoint-policy commit `ace48fba7f6cf18a0d03d5a8080b82abe4d5ce44`, covering Windows Release/security/Smoke/Website regressions and Linux PostgreSQL authorization integration.

## Comprehensive API suite on current HEAD · 2026-12-14

- Ran the current `scripts/Test-CommunityApi.ps1` against a newly initialized, local-only PostgreSQL 16 test cluster on `127.0.0.1:55432`; the suite exited successfully. It verified additive migrations, migration constraints, all declared route classifications and auth denial matrices, RBAC and custom-role hierarchy, password reset and session revocation, MFA encryption/recovery/replay behavior, strict trusted-device binding and IP checks, closed-channel and direct-message privacy, reports, support attachments and ratings, Academy/CTF/XP, all 64 achievements, profile privacy/image validation, throttling, and external-intelligence response contracts.
- The older test cluster was PostgreSQL 18 data and the available local server binary was PostgreSQL 16, so it was left untouched. A separate fresh test directory was used and its database process was cleanly stopped after the run. No production database, account, API, or Website was used or changed.
- GitHub Quality run #611 (`49332935476`) passed for the earlier current HEAD. Later CI work expanded the same coverage to Linux; it exposed platform-specific issues that are being fixed below.

## Comprehensive API suite added to CI · 2026-12-14

- Extended `scripts/Test-CommunityApi.ps1` to accept a dedicated external test database and find PostgreSQL/.NET tools on Windows or Linux. Added it to the isolated GitHub PostgreSQL integration job with a disposable test-only role; no production credentials or services are used.
- Re-ran the expanded script locally against the stopped-after-use loopback test cluster; it exited successfully. One external RIPE ASN request returned 504 in the first run and was reported as provider degradation without fabricated data; the repeated run completed that request successfully.
- GitHub run #613 passed its Windows job but exposed a Linux-only URL-policy bug: `/download/...` was interpreted as an absolute file URI before the relative download path was checked, so an otherwise valid Owner release request received HTTP 400. Reordered the checks to validate root-relative downloads before absolute HTTPS URLs.
- GitHub run #615 passed that release-URL case and then exposed Windows-only `ECDsaCng` usage in the test harness. Replaced it with the portable .NET P-256 API. The full comprehensive suite then passed locally again against a fresh PostgreSQL 16 loopback cluster; it shut down cleanly. One RIPE ASN call returned 504 and was correctly reported as provider degradation. The updated cross-platform test harness still needs a new GitHub run.
- GitHub run #616 then reached the image-validation API route and found the Linux server build omitted SkiaSharp's Linux native runtime assets when built without an explicit RuntimeIdentifier. Updated the server project to include those assets for ordinary Linux builds as well as `linux-x64` publishes. GitHub Quality run #617 passed both the Windows regression job and the full Linux PostgreSQL integration job, including image validation and device-trust checks. The production/legal/hardware acceptance gates below remain open.
- The workstation reports no TPM (`TpmPresent=False`, `TpmReady=False`), so Device Trust hardware acceptance remains open pending a TPM-capable device.
- On the current-source Desktop, the user-designated QA account signed in successfully against `https://astatradon.online`; the app reported the account name “Admins” and Administrator role. No admin section or action was opened. The session was signed out immediately and the app returned to guest mode with blank login fields. Authentication created the normal server-side sign-in/session records; no account, profile, settings, or other application data was changed.
- That authenticated Overview exposed untranslated server achievement titles in the “Последние достижения” widget. Desktop now passes those titles through the existing Russian display map; Smoke covers the dashboard mapping and the observed “Launch Cohort”/“First Week” values. The full Desktop Smoke suite passed after the change. Website assets and production API/site state were not changed.
- The achievement catalog also exposed internal course slugs in four public conditions (for example, `Курс ethical-hacking`). Course-ID localization now lives in the shared Core Academy display map; unknown IDs use a generic Russian condition rather than exposing internal keys. ServerChecks assert all four public conditions, while Desktop Smoke covers all nine course IDs and the unknown-ID fallback. Both Release checks passed locally. Production Website/API state is unchanged pending the remaining 0.5.0 release gates.
- The Forum's compact public-profile preview was missing the full-profile achievement localization: featured badge titles and rarities appeared in English. The preview now uses the shared Website Russian text map, its script URL has a cache-busted version, and the behavior is covered by `test-forum-profile-preview.cjs`. The first CI run caught two older tests pinning the prior asset URL; updated both and reran the full Website/Control Center regression set successfully. GitHub Quality run #632 passed. The static change is now live at `/srv/astatradon/releases/site-20261214-forum-profile-preview-localization-r1/root`; live HTML/script hashes, health, security headers, API restart count, root-only backup, and rollback target are recorded in `docs/SITE_DEPLOYMENT.md`. The public release preflight still reports only the known unapproved `/terms/` and `/privacy/` routes. No API, database, or release-catalog changes were made.

## Acceptance work still open

- Obtain owner-approved Terms and Privacy content, publish both routes, and pass the shared legal release gate.
- Prepared a code-backed internal review memo at [docs/LEGAL_REVIEW_FACTS_0.5.0.md](docs/LEGAL_REVIEW_FACTS_0.5.0.md) with observed data categories, disclosures, retention behavior, and decisions requiring the owner/legal reviewer. It does not approve or publish the draft legal pages.
- Verify Device Trust on TPM-equipped hardware and independently recover the production MFA encryption key without exposing it in logs or chat.
- Confirm spoken output with Narrator, and complete remaining keyboard, resize/DPI, multi-display, and user-flow acceptance.
- Finish the full Desktop/Website/API feature and role audit against the attached specification; verify every available action and ensure results are real and safely bounded.
- Build and verify the matched Desktop, Website, and API 0.5.0 release set, including hashes, upgrade/rollback instructions, live health and manifest parity.
- Obtain final owner release acceptance before publishing a paired release or making production API/database changes.

Do not mark this objective complete until each specification requirement has current evidence and all applicable release gates are closed. If a gate depends on owner input or unavailable hardware/infrastructure, keep it open and continue with independent technical work.

---

## Evidence Vault hardening published · 2026-12-14

- Published immutable Website root `/srv/astatradon/releases/site-20261214-evidence-vault-buffer-wipe-r1/root`; `/srv/astatradon/current` resolves there. Rollback `/srv/astatradon/current.rollback-evidence-vault-buffer-wipe-20261214r1` targets `/srv/astatradon/releases/site-20261214-support-login-guard-r1/root`.
- Root-only snapshot `/srv/astatradon/backups/site-evidence-vault-buffer-wipe-20261214r1` passed SHA-256 verification before and after the switch. The release differs from its predecessor only in `workspace/index.html`, `workspace/evidence-vault.js`, and `workspace/evidence-vault-ui.js`. Live hashes match source: HTML `B01171ED769C81899AACA2F349BF49B9CB9D5BCC1F7BF63A183E55010712535B`, JS `F8B64D991EDE1C716990A4BCF3773DA659C5E3EDAF437E2BD40E57802F084023`, UI `8A4722295F934C40FC81FB4AF4FB1BC6ABB032FE54F0CBBD233A33C4EC777B19`.
- GitHub Quality run #596 (`49313770767`) passed Windows Release/regressions and PostgreSQL community authorization integration. Public preflight passed all 17 nonlegal routes; `/health` and `/api/health` report `ready`, CSP/HSTS are present, Nginx/API/PostgreSQL are active, and API restart count is 0. `/terms/` and `/privacy/` remain HTTP 404 pending approved legal copy. No API binary, database, account data, or release metadata changed.
- Local API Release build and all 46 Website regressions passed. Broader 0.5.0 acceptance remains open, including legal approval, TPM runtime, independent MFA key recovery, spoken Narrator output, wider UI/role acceptance, and final owner release acceptance.

## Desktop settings accessibility labels · 2026-12-14

- Added explicit Automation names for the settings category filter, search field, and update channel; local Release build and Desktop Smoke checks passed.
- Verified the exact current-source executable in guest mode. Windows UI Automation exposes «Категория настроек», «Поиск по настройкам», and «Канал обновлений». No login, settings mutation, or server/data change occurred. GitHub Quality run `49317798118` is in progress; the PostgreSQL authorization job passed and the Windows job is still running.
- Website assets are unchanged because this is a Desktop-only accessibility update. Full 0.5.0 acceptance remains open.

## Desktop credential-field localization · 2026-12-14

- Localized the URLhaus and ThreatFox API-key field headers; added a Smoke regression covering both Russian names. Desktop Smoke passed, and the Release build passed with 0 warnings/errors in an isolated output directory because the open QA app locks the normal one.
- GitHub Quality run #600 (`49318340560`) passed for the preceding documentation commit. Website assets, production services, and user data were not changed; broader 0.5.0 acceptance remains open.

## Guest-mode Investigations and Settings visual pass · 2026-12-14

- On the isolated `portable-community-0-5-0-registration-layout-final-20261214` Desktop package, inspected the 1920×1080 Guest Arsenal, Investigations, and Settings views. The local-only notice clearly says investigations and new Evidence Vault copies are stored on-device and identifies DPAPI's same-Windows-profile recovery boundary.
- Opened and cancelled the New Case dialog; the empty local list remained unchanged. Settings navigation and Russian search for “резервная копия” returned the backup-information card; cleared the search afterward. Read-only inspection confirmed guest gates for account security, trusted devices, sessions, and notifications. No credentials were entered, no settings changed, and no backup was created/imported.
- This adds a visual and UI Automation check for these guest paths only. It does not close authenticated/non-admin acceptance, full role/page review, accessibility speech, DPI, or final release gates.

## Gateway focus verified with Windows UI Automation · 2026-12-14

- Rechecked the current isolated Desktop 0.5.0.0 executable (SHA-256 `5AF204DA21CAC12AE4CB18FCE9893B978E98305BB5D124FC530E1D4F3F85CE51`) on DISPLAY2, the 24-inch secondary monitor. The visible keyboard sequence and Windows `AutomationElement.FocusedElement` agreed: Email → Password → «Показать пароль» → «Войти»; each queried control reported `HasKeyboardFocus=true`.
- The earlier Email-after-Tab mismatch came from the `sky` screen snapshot's stale focused-element text, not the Windows UI Automation focus provider. Registration exposed username, email, password, confirmation, and both consent controls; Recovery exposed email and its send action. No credentials were entered, no form was submitted, and no account or production data changed.
- Narrator speech was not independently heard or verified and remains open. This corrects the previous accessibility-provider diagnosis; broader UI, TPM, independent MFA-key recovery, legal approval, and final owner acceptance gates remain open.

## Achievement catalog verification · 2026-12-14

- Re-ran the existing local ServerChecks suite in Release mode with its database-unavailable test configuration. It passed and reported 64 unique achievement definitions, with complete metadata and Russian titles for all 64. Corrected two historical documentation counts that said 62.

## Website Control Center compression parity · 2026-12-14

- Rebuilt the stale gzip/Brotli variants for Control Center HTML and JavaScript from canonical Website sources. Added regression assertions for the Website copies; targeted localization check and all 46 Website regressions pass.
- Live read-only HTTPS checks confirm the public Control Center HTML and script already match the canonical source, so no production site switch was needed. No server/API/database or user data changed.

## Fresh guest Settings visual acceptance · 2026-12-14

- Built and opened the current-source portable candidate `artifacts/AstatRadon-0.5.0-guest-settings-current-20261214-win-x64.zip` (149,585,638 bytes; SHA-256 `EF10ADE7E846FC4B64550B060F2FC28434CF5B02277FA550517B065B1384ACE8`). The Settings screen visibly exposes local preferences, data, API-key, backup, update-channel, and About sections in guest mode; server-backed security, device, session, and notification settings correctly require sign-in.
- This updates the previous stale-package check from “visual confirmation pending” to fresh runtime evidence. No login, setting save, network operation, production service, or account data mutation occurred. Website source was unaffected; paired release gates remain open.

## Dependency and public preflight recheck · 2026-12-14

- NuGet vulnerability audit passed across all 8 solution projects, including transitive dependencies. Read-only public preflight passed every non-legal website route, readiness endpoint, and API/Website release catalog parity check.
- The only public preflight failures remain `/terms/` and `/privacy/` (HTTP 404). Local pages are explicit legal drafts with unresolved owner details, so they remain unpublished pending approved copy.
- All 46 Website regression scripts passed locally, including the legal publication guard and UI/security regression coverage.

## Gateway initial keyboard focus · 2026-12-14

- The fresh packaged Desktop showed its email field as focused in the automation snapshot, but no visible focus ring appeared until Tab moved focus to a different control. Set the Gateway email field to receive keyboard focus when loaded, so the first focus is visible and predictable.
- Added a Desktop Smoke regression for the explicit keyboard-focus setup. `AstatRadon.Smoke` passed; the full Release solution build passed with 0 warnings and 0 errors; `git diff --check` passed.
- Built isolated Desktop package `artifacts/AstatRadon-0.5.0-gateway-focus-20261214-win-x64.zip` (149,583,341 bytes; SHA-256 `9C6E5402C4D7379C1AE179DDAAF572B65373CA88907F689EF8EF20B4EA434A0E`). Live visual QA confirmed the initial outline is on Email and Tab moves it to Password. The Windows UI Automation snapshot still reports Email after that transition, so Narrator and assistive-technology focus announcements remain unverified.
- This change is Desktop-only and does not change Website assets or API behavior; the production Website/API and user data were not touched. Full 0.5.0 release gates remain open.

## Gateway focus GitHub CI · 2026-12-14

- GitHub Actions Quality run #544 (`49254603500`) passed both Windows release build/regression checks and PostgreSQL community authorization integration for commit `02d4715b3f52553947fa3950d805de5dd22feb9b`.
- The run verifies the committed source and automated checks; it does not verify Narrator speech or close the remaining 0.5.0 release gates.

## Gateway and guest visual regression recheck · 2026-12-14

- On the isolated test package, visual QA confirmed the initial email focus, Tab movement to Password, and Guest navigation into the local Arsenal without signing in or submitting data.
- After Tab, the visible focus outline is on Password while the UI Automation snapshot still reports Email. This is a repeatable accessibility-provider/focus-report mismatch; spoken Narrator output remains unverified. No production service, account, or user data was touched.
- GitHub Actions Quality run #546 (`49255625532`) passed Windows release build/regression checks and PostgreSQL community authorization integration for commit `0fec6e0343e8c16f0aec9ad07fe4eacfd0be3810`.

## Bounded protected local files · 2026-12-13

- Added bounded streaming reads for the DPAPI-protected Device Trust credential and one-use login handoff (1 MiB maximum). Oversized Device Trust data is discarded, and the one-use claim cleanup still removes oversized handoffs.
- Desktop remembered-session reads now use the same 1 MiB ceiling and remove oversized files before returning to sign-in. Installation identifiers are limited to 64 bytes and repaired when malformed or oversized.
- Local file hash, signature, EXIF, metadata, and log inspection enforce file-size ceilings while streaming, so a selected file cannot bypass the limit by changing during the read. Hash and metadata inspection use bounded streaming SHA-256, signature inspection reads only the prefix before hashing, and log summaries avoid per-line string and retained match allocations.
- Windows `AstatRadon.Smoke` passed, including new oversized install-ID, credential, and session regressions; `git diff --check` passed. Website source was unaffected. Production services and user data were unchanged.

## Nexus personal messaging · 2026-12-13

- Added additive PostgreSQL storage and authenticated API routes for idempotent one-to-one dialogs, bounded message history, and sending. Reads and writes require participant membership; either-direction user blocks hide the dialog and deny history/send. Responses use `no-store`; control characters and bodies over 4,000 characters are rejected. No existing records are rewritten.
- Added Desktop API/UI support and a responsive Workspace UI that appears only when the shared API supports direct dialogs. Both clients use the same backend records; private content is rendered as text and channel-only actions are suppressed.
- Added Website regressions and isolated API integration assertions for self-dialog rejection, duplicate creation, participant delivery, outsider IDOR denial, reciprocal blocking, body bounds, and cache policy. The database-degraded ServerChecks pass for all new routes. Server and Desktop Release builds completed with zero warnings/errors; all 39 Website regressions passed.
- Full PostgreSQL integration could not run in this worktree because `.tools/services/local-pg.xml` is absent. No production database/API was used or changed; no UI was opened. Deploying the paired API/UI remains gated until isolated DB integration, release recovery/preflight, and the required owner release approval.

## Desktop global-search bound · 2026-12-13

- The global search form now caps terms at 100 characters and reports the supported 2–100 range. This matches the limits of the authenticated Forum and Nexus search APIs, avoiding predictable partial-result errors on overlong input.
- Added a Desktop Smoke regression for the input bound and validation. The Release Smoke run passed locally using an isolated artifacts directory; the initially attempted run lacked `ASTATRADON_REPO_ROOT`, then passed after setting the documented repository-root variable.
## CI verification · 2026-12-13 20:10 UTC

- GitHub Actions Quality run `49157708659` passed for commit `53971867228af592549c21b1236b3ef6230c449f`: Release build, server security checks, Desktop Smoke, and Website/Control Center regressions all succeeded.
- The documentation-only release-checklist correction did not change Website source, production Website/API files, package metadata, or user data.
## Release integrity and CI refresh · 2026-12-13 20:04 UTC

- Streamed the published Beta 0.5.0 package from the live public HTTPS chunk endpoints without saving an archive. The reconstructed byte stream is 149,011,451 bytes and hashes to SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`, exactly matching both the public Website manifest and API release catalog. This verifies the actual published bytes; no production files were changed.
- GitHub Quality run `49156959146` for commit `c3ca1039e4492451d304ee31a3237e8a97ce822b` completed successfully, including Release build, server security, Desktop smoke, and Website/Control Center regression checks.
- The 0.5.0 release remains gated on TPM-backed runtime acceptance, independent recovery of the production MFA encryption key, spoken Narrator confirmation, and final owner acceptance.
# AstatRadon 0.5.0 — Complete Platform Overhaul

## Bounded Desktop crash diagnostics · 2026-12-14

- Closed an unbounded local log-growth path: crash diagnostics now use a synchronized 128,000-byte rotation limit and retain only two segments. Smoke coverage passed.
- Website/API assets were unaffected. The source change is local until GitHub CI passes; it will be included in the next verified Desktop package refresh.

## Intelligence Map storage recovery · 2026-12-14

- Fixed a data-loss path for oversized or damaged local maps: bounded transactional saves preserve the previous map on validation, quota, or storage-read failures. Explicit restore/export paths preserve recoverability.
- GitHub Quality CI #497 passed all jobs. The static Website update is published with verified hashes, root-only backup and rollback target; all 17 public routes, health, headers, and release catalog parity passed. API restart count stayed 0.
- Continue the cross-component security and localization review. Full paired-release acceptance still needs TPM-backed hardware verification, independent MFA-key recovery, spoken Narrator confirmation, and final owner acceptance.

## Support attachment integrity · 2026-12-14

- Desktop ticket attachment downloads are streamed with a 128 KiB ceiling, require a single valid SHA-256 response header, and verify content in constant time before persistence. Empty, oversized, or changed responses fail closed; transient buffers are zeroed.
- Release build, Desktop Smoke, ServerChecks, the matched release-bundle verifier, and the read-only public preflight passed. The paired package hashes are recorded in the QA journal.
- The Website source did not change; its refreshed release candidate embeds the new Desktop package. Production files and release metadata remain unchanged pending the documented 0.5.0 acceptance gates.

## Matched release package refresh · 2026-12-14

- Commit `618ea0345c130ef1eae7997e8da7479b300f542b` passed GitHub Actions Quality run #440, including Windows Release build, ServerChecks, Desktop Smoke, Website/Control Center regressions, and isolated PostgreSQL integration.
- Built a matched Desktop, Website-download, and server-preparation set for the latest bounded local-file changes. Exact archive hashes and bundle verification are recorded in `docs/QA_0.5.0_2026-12-13.md`.
- The Website source was unaffected, so no production site deployment was needed. No production API, database, account, or release-catalog change occurred. Remaining external acceptance gates are TPM-backed runtime testing, independent recovery of the MFA key, spoken Narrator confirmation, and final owner release acceptance.

## VPS capacity expanded · 2026-12-13 15:13 UTC

- Fingerprint-pinned read-only SSH after the owner's capacity update reports `MemTotal=1,894,020 kB`, `MemAvailable=1,356,280 kB` (~1.29 GiB), no swap, and 42,570,252,288 bytes free on `/` (~39.7 GiB). The 352 MiB RAM and 1 GiB disk deployment preflight thresholds are now met.
- API, Nginx, and PostgreSQL are active; API restart count is 0 and `MemoryCurrent=150,044,672` bytes. No production service or data changed.
- The public 19-route preflight still passes; both health routes are `ready`, and API/Website release catalog parity remains exact (149,011,451 bytes; SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`).
- The capacity gate is cleared, but this is not release authorization: TPM runtime acceptance, independent MFA key recovery, spoken Narrator confirmation, and final release acceptance remain open. No candidate was deployed or published.

## Full verification refresh · 2026-12-13 07:08 UTC

- Rechecked the public release preflight: all 19 routes returned HTTP 200, both health routes were `ready`, required security headers were present, and the API catalog matched the Website manifest (149,011,451 bytes; SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`).
- All 37 Website regressions, 8 Control Center regressions, ServerChecks, Desktop Smoke, Startup Manifest, Third-Party Notices, and matched release-bundle validation passed. The full eight-project Release build completed with 0 warnings and 0 errors; NuGet reported no vulnerable packages in the current configured source.
- Visually rechecked the public homepage and status page. No broken homepage images were found. A browser viewport override did not take effect, so live narrow-viewport rendering remains unverified; the mobile-layout regression passed.
- No Website source changed in this verification pass; no separate static-site publication was needed. Production API, database, accounts, and release catalog were not changed. Remaining external acceptance and VPS capacity gates stay open.

## Packaged Gateway UI verified · 2026-12-13 06:45 UTC

- Opened the matched `20261213-notes-ru-r1` packaged Desktop on both 1920×1080 displays. The empty login page fit each work area. On the secondary display, Login, Registration, and Recovery modes exposed their expected fields and controls; no credentials were entered and no forms were submitted.
- Remaining acceptance barriers are external: VPS memory below 352 MiB, absent TPM hardware, independent production MFA-key recovery, spoken Narrator confirmation, and final owner acceptance.

## VPS release gate rechecked · 2026-12-13 06:38 UTC

- Fingerprint-pinned, read-only VPS sample still shows only 159 MiB available RAM (no swap), below the 352 MiB restart/deploy guard; API, Nginx, and PostgreSQL are active with zero API restarts. Public 19-route preflight and current Website/API catalog parity pass.
- Keep the newly matched Desktop/Website/API release set unpublished until VPS capacity clears the guard and other acceptance gates close. Do not restart or switch production for this candidate.

## Latest matched candidate · 2026-12-13 · Desktop local-record labels

- Desktop, Website-download, and server-preparation candidates now match. Archive hashes, bundle counts, passing checks, and publication boundary are recorded in `docs/QA_0.5.0_2026-12-13.md`.
- Website candidate includes the exact new Desktop archive in 12 reconstructable download chunks. `Test-ReleaseBundle.ps1` verified all 821 Desktop entries, all 398 API and 74 Website files, licenses, and the no-secret/no-PDB conditions.
- Source and candidates are pushed/available on the working branch; do not switch production site/API pointers or public release metadata until the 352 MiB VPS capacity guard and remaining owner acceptance gates are met. TPM hardware test, independently restorable MFA key, Narrator speech confirmation, and final release acceptance remain open.

## Static Website publication · 2026-12-13

- Published the Roadmap legacy-category display safeguard as a static-only update at `/srv/astatradon/releases/site-20261213-roadmap-category-fallback-r1/root`. `/srv/astatradon/current` now points there; rollback link `/srv/astatradon/current.rollback-roadmap-category-fallback-20261213r1` targets `/srv/astatradon/releases/site-20261212-support-file-only-r1/root`.
- Root-only backup: `/srv/astatradon/backups/site-roadmap-category-fallback-20261213r1`; all 11 prior files passed the backup `SHA256SUMS` check. Only Homepage/Roadmap/Control Center/localization assets and compressed Control Center copies were updated. No API binary/process, database, account data, release catalog, or Nginx configuration was changed; no service was restarted.
- `nginx -t` passed before and after the switch. Post-publication `Test-PublicSiteRelease.ps1` passed all 19 route, health, security, and API/Website release catalog parity checks. Browser review confirmed the existing stored `Tipes` Roadmap value now displays as «Неизвестная категория» on Roadmap and the homepage preview; the source record remains unchanged.
- GitHub Actions Quality runs #396 (`9aabfa2`), #397 (`82e4b73`), and #399 (`7a5cf57`) passed Release build, ServerChecks, Desktop Smoke, and Website/Control Center regressions.
- API deployment/restart remains gated: available VPS memory is below the 352 MiB guard. API, Nginx, and PostgreSQL remained active.

## Candidate UI and CI verification · 2026-12-13

- Opened matched Desktop candidate `roadmap-category-fallback-20261213r1` on the 24-inch secondary display. Gateway and guest transition succeeded; localized navigation, Arsenal catalog, session gate, and footer rendered. No credentials or data were submitted. On the secondary-display candidate, opened Roadmap in guest mode and confirmed the live record renders «Неизвестная категория» with its existing status and priority. No login or data change.
## Roadmap category contract and legacy display · 2026-12-13

- Added one nine-value category catalog shared by API validation, the Owner Control Center form, and Russian Desktop labels. API writes now reject new unsupported values; legacy stored values remain unchanged and visible in the Owner editor.
- Public Roadmap cards, the homepage preview, and Desktop show unsupported legacy values as «Неизвестная категория». Versioned the affected Website scripts and synchronized canonical Control Center assets with their API mirrors and gzip/Brotli variants.
- Added runtime Website regression assertions for both public category fallback functions, including an unknown legacy key and a supported localized key; all 45 Website/Control Center regressions pass locally.
- GitHub Actions Quality run #395 passed the Windows Release build, ServerChecks, Desktop Smoke, and all Website/Control Center regressions for `8cc7739`. Built matched Desktop, Website, and Linux server-preparation candidates and passed `Test-ReleaseBundle.ps1`; checksums are recorded in `docs/PRODUCTION_RELEASE_0.5.0.md`.
- Release solution build passed with 0 warnings and 0 errors; ServerChecks passed (59 checks), Desktop Smoke passed (143 checks), and all 45 Website/Control Center regressions passed. The UI was visually opened in a local static preview; it rendered correctly, while its Roadmap API request returned expected 404 because that preview does not proxy the API.
- Commits pushed to `codex/astatradon-investigations-layout-20261204`: `218a7b0`, `59e4c4f`, `d001cb1`, and `a9bafb7`. GitHub Actions Quality run #393 passed for checkpoint commit `bc2f8a7`, including the category validation, unknown-label fallback, cache-key updates, and checkpoint documentation.
- The public Roadmap item with unsupported category remains unchanged in storage. The Website display safeguard has since been published as a static-only update (see the publication entry above); API deployment remains gated because VPS available memory is below 352 MiB.

## RDAP IPv4 special-purpose address filter · 2026-12-13

- Audited the RDAP outbound address policy against the current IANA IPv4 Special-Purpose Address Registry. Corrected filtering for `192.0.0.0/24`: deny the protocol-assignment block except globally reachable anycast addresses `.9` and `.10`; keep documentation `192.0.2.0/24` blocked.
- Added negative and positive boundary tests. ServerChecks passed; full Release solution build passed with 0 warnings and 0 errors.
- The change was pushed to the GitHub working branch in commit `c100a33`. No Website source changed because this is an API-only change; production API was not deployed or restarted.
- GitHub Actions Quality run #383 passed. Refreshed the paired server preparation using the same verified Desktop/Website artifacts: `artifacts/AstatRadon-Server-Release-0.5.0-rdap-ipv4-20261213-r1-preparation.zip` (208,932,133 bytes; SHA-256 `0B87E1D08742BAC01A60651556F7ED0D25328A389C0B51ECC0E4B4A88AF10E51`). The API assembly hash is `3E7BDFC32E47B35D86C28D6111BFEB830C1B79FAF4D22C448F8A97BDFB67BCD2`.
- Continue with remaining technical audit and release checks. External acceptance gates remain TPM-backed testing, independent MFA key recovery, spoken Narrator confirmation, sufficient VPS memory (352 MiB available), and final release acceptance.

## VPS capacity recheck · 2026-12-12 04:54 UTC

- Fingerprint-pinned read-only SSH still reports 884,039,680 bytes total RAM, 170,987,520 bytes available (~163 MiB), and no swap. Root filesystem has 2,099,347,456 bytes free. `astatradon-api.service`, Nginx, and PostgreSQL are active; API restart count is 0 and API `MemoryCurrent` is 216,109,056 bytes.
- The expected 5 GiB RAM increase is not reflected in the VPS. Available memory remains below the 352 MiB deployment/restart guard, so the API candidate must remain unpublished and the API must not be restarted. This was a read-only check; no production files, services, accounts, or data changed.

## Desktop and release verification · 2026-12-12

- Full Release solution build passed from an isolated output directory with 0 warnings and 0 errors. Desktop Smoke, ServerChecks (standard invocation), all 36 Website regression scripts, and the read-only public-site preflight passed. The preflight confirmed all configured routes returned HTTP 200, both health endpoints were `ready`, and the API release catalog matched the public Website manifest at 149,011,451 bytes (`da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`).
- The signed-out QA Desktop was visually checked across both 1920×1040 displays. Overview, Investigations, Academy, Settings and Forum rendered; Settings and Forum showed the expected account gate, and the inspected content had no horizontal clipping. No credentials were submitted and no account or local records were changed.
- Windows `Get-Tpm` reports `TpmPresent=False` and `TpmReady=False`. Hardware-backed Device Trust acceptance cannot be performed on this workstation; software fallback behavior remains covered by Desktop Smoke.
- GitHub Actions Quality run #348 passed for the RDAP fix. No Website source changed in this follow-up, and no production deployment or release catalog change was made. Existing VPS memory and final acceptance gates still apply.

## Fresh validation and paired candidate · 2026-12-12

- Re-ran the Release solution build serially (0 warnings/errors), Desktop Smoke, ServerChecks, and all 36 Website regressions. The initial parallel build attempt hit a shared `obj` file lock; the serial verification passed.
- Verified the test login against the official API. It resolves to `Admins · Administrator`; no privileged pages or mutations were used. Signed out and confirmed the Gateway fields are empty.
- Prepared local Website/Desktop/Server candidates. `tests/Test-ReleaseBundle.ps1` passed with 70 API files, 74 Website files, 9 API packages, 11 notices/licenses, no PDB or secrets, and exact Website chunk reconstruction of the Desktop archive. Server preparation: 158,991,646 bytes, SHA-256 `5C49C962FE5912C50F090543BA15DB247EE45CB65C1DED2C2985F666482E93D8`.
- Startup-manifest and third-party notice checks passed; the vulnerability scan found no vulnerable packages across all eight solution projects.
- No production files or data changed. Website source did not change; the API candidate remains unpublished because VPS memory is below the deployment/restart guard. TPM-backed validation, independent MFA key recovery, spoken Narrator confirmation, broader acceptance, VPS capacity, and final release acceptance remain open.

## RDAP address filter follow-up · 2026-12-12

- The outbound RDAP resolver's IPv6 filter now rejects the deprecated `2001:10::/28` ORCHIDv1 prefix as well as the existing non-public ranges. The IANA registry lists this block as deprecated; the check covers both ends of the `/28` range.
- Added `2001:10::1` and `2001:1f:ffff::1` to the ServerChecks rejection set. `dotnet run --no-restore --project tests/AstatRadon.ServerChecks/AstatRadon.ServerChecks.csproj --configuration Release` completed successfully (exit 0), including the loopback DNS-resolution block and HTTPS-only checks.
- This is an API-only source change. No static Website, production API, release catalog, account, or user data was changed. Publish the paired API/Website release only after the documented VPS memory and acceptance gates are met.

## Verification continuation · 2026-12-12

- GitHub Actions Quality run #331 succeeded for the latest pushed documentation commit `f0f1e8a6ad3cf07d8416b627354f3a50c5271534`.
- Re-ran all 35 Website/Control Center regression scripts successfully. Public read-only preflight returned HTTP 200 on all 17 configured routes, both health endpoints reported `ready`, and the published API catalog/Website manifest still match at 149,011,451 bytes with SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`.
- Re-ran the cross-bundle verifier against Desktop `AstatRadon-0.5.0-win-x64-windowrestore-r1.zip` and the refreshed profile-status Website/Server candidates. It confirmed 821 Desktop entries, 37 NuGet packages, 40 notice/license files, 12 Website chunks reconstructing the exact 149,562,795-byte Desktop archive, and a Server prep with 398 API files, 74 Website files, 9 packages, 11 notices/licenses, no PDBs, and `secretsIncluded=false`.
- NuGet vulnerability scan reported no vulnerable packages in all eight solution projects.
- Read-only Desktop Gateway keyboard inspection: clicking the Password field and pressing Tab visibly moved the focus ring to Password then “Показать пароль”, while the Computer Use accessibility snapshot continued to report Email as focused. The same session contained three AstatRadon windows; selecting a different instance could return another instance's screenshot, so per-monitor screenshot attribution is unreliable. No credentials were entered, no form was submitted, and no application/account data changed. Narrator spoken output remains unverified; this finding is treated as an inconclusive capture/accessibility issue, not a confirmed application defect.
- No production API/site release catalog or user data changed during these checks. API restart/deployment remains blocked by the documented VPS memory guard; TPM-backed testing, independent MFA key recovery, spoken Narrator confirmation, and final owner acceptance remain open release gates.
- After CI #332 passed, the packaged 0.5.0 Desktop candidate successfully authenticated the owner-provided test account against the official API on the second-display test window. The account is an Admin; no admin action or account content was changed. Sign-out returned to the Gateway with both credential fields empty.

## Profile feedback accessibility · 2026-12-12

- Added polite, atomic `role="status"` announcements for Workspace profile save/error feedback in the canonical page and API-served mirror. Added regression checks for accessibility semantics and byte-for-byte source/mirror parity.
- All 35 Website/Control Center regressions passed locally. GitHub Actions Quality run #327 passed Release build, ServerChecks, Desktop Smoke, and Website regressions for commit `170b2d0c4b66bb019df217a91f50382a200a5f58`.
- Published the static Website update at `/srv/astatradon/releases/site-20261212-profile-status-a11y-r1/root`. Rollback symlink `/srv/astatradon/current.rollback-profile-status-a11y-r1` points to `/srv/astatradon/releases/site-20261211-ctf-support-session-r1/root`. Root-only backup `/srv/astatradon/backups/site-profile-status-a11y-r1-20261212` passed SHA-256 verification before switching.
- Live `/workspace/index.html` SHA-256 is `AB45E883CEC36E1C23B6878AAA354448D9053B9A2D6B5DBBD358DB672A512526`; gzip-decoded bytes match. All 17 public route checks passed, health endpoints report `ready`, and API catalog/Website manifest remain matched at 149,011,451 bytes (`da09570a…`). API, Nginx, and PostgreSQL are active; no API restart, catalog change, or database change was made.
- Refreshed the paired local 0.5.0 release candidate after the Website change. Website archive `artifacts/candidates/AstatRadon-Website-0.5.0-20261212-profile-status-a11y-r1-candidate.zip`: 148,877,163 bytes, SHA-256 `B6C93548C292D47A26E7378623FA0FD377B4908E173D67F0DA78EA1E84C28FD5`. Server preparation `artifacts/AstatRadon-Server-Release-0.5.0-20261212-profile-status-a11y-r1-preparation.zip`: 208,926,020 bytes, SHA-256 `89E3A4E5ABAD3EAC67C8D5285DBB0716F90A6A2F66C47188270CD7BA948D2D14`. Cross-bundle verification passed: 821 Desktop entries, 12 exact download chunks, 398 API files, 74 Website files, 9 API packages, 11 notice/license files, no PDB or secrets. Canonical, API-served, Website candidate, and Server candidate Workspace HTML hashes match.

## Profile feedback retry reset · 2026-12-12

- Cleared the previous profile error status at the start of each new submit, avoiding stale announcements on retries. Updated the Workspace script cache key and kept Website/API-served copies byte-identical. All 35 Website/Control Center regressions passed; GitHub Actions Quality run #330 passed Release build, ServerChecks, Desktop Smoke, and Website regressions for `b8c61195f9716ae71e77610e00e8b332c21be6c8`.
- Published static root `/srv/astatradon/releases/site-20261212-profile-status-clear-r1/root`; rollback symlink `/srv/astatradon/current.rollback-profile-status-clear-r1` targets `/srv/astatradon/releases/site-20261212-profile-status-a11y-r1/root`. Root-only snapshot `/srv/astatradon/backups/site-profile-status-clear-r1-20261212` protects the previous Workspace HTML and script; both checksums verified before switching.
- Live HTML SHA-256 is `AC279A0939134C3E61B2E2DC72BF9CFD94279E0F954D245EC22765707139B808`; gzip-decoded HTML matches. The versioned `workspace.js?v=20261212-profile-status-clear-r1` returns SHA-256 `E9DC6255193449FF4D6E2D0E4C1A0764634E48DD3BAEB439575058045F8FC67B`. All 17 public route checks passed; API, Nginx, and PostgreSQL are active; no service or account data changed.
- Refreshed Website candidate: 148,877,165 bytes, SHA-256 `79FB23905AC63A39519CCF999EA5342A885FAD859674B1524731DB84441EEFEC`. Refreshed Server prep: 208,926,361 bytes, SHA-256 `EDB1C9E8CB765E831B229C8D2575A54346749B095ED044B8F0C0A585DB314B3B`. Cross-bundle verification passed with 12 matching Desktop chunks, 398 API files, 74 Website files, 9 API NuGet packages, 11 notices/licenses, and no PDB or secrets.

## Paired release candidate sync · 2026-12-12

- Corrected `sites/astatradon/src/download/release.json`, which still referenced the older visual-category-width Desktop archive. It now matches the current window-restore Desktop candidate: 149,562,795 bytes, SHA-256 `3A4B89953510BEDBE41E01D2FFCDB547A938360E9F8712D83C4FAABD0954FC56`.
- Rebuilt the Website candidate from canonical source with all 12 download chunks and rebuilt its paired server package using the current RBAC API publish. Cross-bundle verifier passed: Desktop 821 entries/37 NuGet packages/40 notices/no PDB; Website chunks reconstruct the exact Desktop archive; Server prep has 398 API files, 74 Website files, 9 packages, 11 notices, matching manifests, no secrets and no PDB.
- Website candidate `artifacts/candidates/AstatRadon-Website-0.5.0-20261212-rbac-assign-r1-candidate.zip`: 148,877,145 bytes, SHA-256 `FEB0028E6210B332A5F64534438F180A05328BB013E28DF42CA4CECD0F701A12`. Server prep `artifacts/AstatRadon-Server-Release-0.5.0-20261212-rbac-assign-r2-preparation.zip`: 208,925,594 bytes, SHA-256 `CC0D2F0E7E5AE957891D9B9FF9A44DEA254F0E4A8CE5385E63B6BD89289E3895`.
- The release-catalog consistency regression passed. The candidate remains local because production API catalog still identifies the older published package and VPS RAM remains below the restart guard; no production files or services changed.

## Read-only production recheck · 2026-12-12

- `scripts/Test-PublicSiteRelease.ps1` passed all 17 public routes; `/health` and `/api/health` returned `ready`, and the Website release manifest matched API catalog (149,011,451 bytes; SHA-256 `DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669`). This was read-only.
- Fingerprint-pinned SSH read-only sample: `MemAvailable=190,772 kB` (~186 MiB), no swap, 2,101,202,944 bytes free on `/`; API/Nginx/PostgreSQL active, API `NRestarts=0`, `MemoryCurrent=191,766,528` bytes. Capacity remains below the 352 MiB deployment/restart guard; no VPS state changed.
- GitHub Actions Quality run #324 passed Release build, ServerChecks, Desktop Smoke, and Website/Control Center regressions for documentation commit `5ecae696ef43ef9ec25d3c412dd212ed5b6be74b`. No Website assets changed, so the existing matched public package remains in place.
- API restart/deployment remains gated by VPS memory; full release also awaits TPM-backed validation, independent MFA-key recovery, spoken Narrator confirmation, and final owner acceptance.

## Verification continuation · 2026-12-12

- Prepared a fresh self-contained Linux x64 API publish from the current RBAC source and a paired Server release archive. The bundle verifier passed: 398 API files, 74 Website files, 9 NuGet packages, 11 license/notice files; manifests match, `secretsIncluded=false`, and no PDB files. Archive `artifacts/AstatRadon-Server-Release-0.5.0-20261212-rbac-assign-r1-preparation.zip`: 208,925,050 bytes, SHA-256 `16079157AD5F696C3AF2DFBF290D60DAACF386365688E47FB870BF822E78B7D2`; API assembly SHA-256 `2FE9A2521A7DCDAFB3D5A04326E66D4D1AA6D6837C79F3238403AC81FE347518`. This is a local preparation package; no production host was contacted or changed.
- The RBAC source update is commit `e44a9b1398fc1144bb4a482596c22c4351088f8b`; GitHub Actions Quality run #320 passed. Follow-up server package evidence is recorded in documentation commit `217ada3b44f07baee4ff05a4dee3d5e8e70b7e01`; GitHub Actions Quality run #323 passed all four CI checks.
- Re-ran the complete Website and Control Center regression set locally: 43/43 scripts passed, including Evidence Vault encryption/integrity and release-catalog consistency checks.
- Public read-only checks returned HTTP 200 for `/`, `/workspace/`, `/status/`, `/control/`, `/health`, `/api/health`, and `/api/releases`. The live Website manifest and API catalog agree on Beta 0.5.0, 149,011,451 bytes, SHA-256 `DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669`.
- Visually inspected the open Desktop windows across both 1920×1080 monitors. Gateway forms were blank; no credentials or account changes were submitted. The Screen Narrator process is present, but spoken output is not independently verified.
- Fingerprint-pinned read-only SSH on 2026-12-12 found 863,320 kB total RAM and 185,680 kB available (~181 MiB), 2,101,600,256 bytes free on `/`, API/Nginx/PostgreSQL active, API restart count 0, and API memory current 193,335,296 bytes. The five specifically approved staging paths were absent; no deletion was needed. No production service or data changed. Available RAM remains below the 352 MiB API deployment/restart guard.
- The live `index.html`, Workspace, Control Center, Status, and Russian localization assets match current Website source. The local Website source and paired candidate now name the 149,562,795-byte Desktop archive (`3a4b8995…`), while the live Website manifest and API catalog still agree on the published 149,011,451-byte archive (`da09570a…`). Keep the candidate unpublished until the paired API catalog update and release gates are ready.
- Open acceptance items remain TPM-backed validation, independent MFA-key recovery, spoken Narrator confirmation, broader signed-in/accessibility acceptance, available VPS memory at or above 352 MiB, and final release acceptance.

## Role-assignment permission boundary · 2026-12-12

- Closed an RBAC escalation gap: a manager can assign a lower-ranked role only when every permission on that role is already held by the manager. This also covers built-in roles whose capability sets do not follow rank order.
- Added an isolated PostgreSQL/API regression proving `SuperAdministrator` receives HTTP 403 when assigning the broader `SecurityOfficer` role; the target role and success-audit log remain unchanged.
- Full Community API/PostgreSQL integration suite passed (exit 0); ServerChecks passed (exit 0); Desktop Smoke passed (exit 0); Website and Control Center regressions passed 43/43; the changed API project built Release with 0 warnings and 0 errors.
- The first default-path full solution build was blocked by Windows file locks from an already-open Desktop instance. A full Release solution build then passed from a separate ignored output path with 0 warnings and 0 errors; Desktop Smoke passed from that isolated build. A ServerChecks run from the nested output path exposed the harness's fixed source-path assumption, so ServerChecks was rerun from its standard output and passed (exit 0). The user's window was left open.
- Visually checked the signed-out QA Gateway on both connected monitors and returned its QA window to the prior display. No credentials were entered. The isolated test PostgreSQL service was stopped after the run.
- GitHub Actions Quality run #318 passed the full Release build, ServerChecks, Desktop Smoke, and all Website/Control Center regressions for this change.
- No production files or services were changed. The latest known VPS memory sample is below the 352 MiB deployment/restart guard, so production API rollout remains gated. The API fix and test evidence are synchronized to GitHub.

## Multi-monitor recovery and release candidate · 2026-12-11

- Fixed startup restoration so saved Desktop window coordinates stay within the nearest monitor work area. Added Smoke cases for overflow, negative coordinates, and invalid monitor geometry.
- Release solution build passed with 0 warnings/errors; Desktop Smoke and ServerChecks passed; GitHub Actions Quality run #312 passed. Tested the signed-out Gateway on both connected 1920×1080 monitors (origins 7,0 and 1927,0); moved the window back to DISPLAY2.
- Prepared portable Desktop candidate `artifacts/AstatRadon-0.5.0-win-x64-windowrestore-r1.zip` (149,562,795 bytes; SHA-256 `3A4B89953510BEDBE41E01D2FFCDB547A938360E9F8712D83C4FAABD0954FC56`) and matching Website download candidate `artifacts/candidates/AstatRadon-Website-0.5.0-windowrestore-r1-candidate.zip` (148,877,145 bytes; SHA-256 `692B751384CF82CA006B24F178A8710B2C56ED4944C5F2D78D959E940A73354A`).
- Reconstructed the 149,562,795-byte Desktop archive from the Website candidate's 12 parts; manifest size/hash matched exactly. The archive has 821 entries and no PDB files.
- Release-bundle verifier passed for Desktop, Website chunks, and 70-file API preparation; server prep SHA-256 `72DD93E68F92CE0232862309FE2043B886DB7FA5D37C8A6C2E372E7FE6782B88`, with `secretsIncluded=false` and no PDB. The API source did not change since the prior verified server package.
- Visually checked Gateway keyboard Tab focus through all sign-in and guest controls on DISPLAY2 without submitting data. Spoken Narrator output remains unverified.
- Added a Smoke guard for the actual `ResolvePixelPosition`/`MoveAndResize` startup integration; another isolated Release build and the updated Smoke suite passed.
- GitHub Actions Quality run #316 passed this latest source checkpoint (Release build, ServerChecks, Desktop Smoke, Website/Control Center regressions).
- No production content or service changed; the VPS memory deployment guard remains in effect. Spoken Narrator output, TPM readiness, independent MFA key recovery, broader acceptance, and owner release acceptance remain open.

## Latest QA continuation · 2026-12-11

- Rebuilt paired Desktop, Website-download, and server-preparation QA artifacts from source `96087e2`; recorded package sizes and SHA-256 values in `docs/PRODUCTION_RELEASE_0.5.0.md`.
- Release build, ServerChecks, Desktop Smoke, all 35 Website regressions, startup-manifest and notice checks, bundle reconstruction, and the 17-route public read-only preflight passed.
- GitHub Actions Quality run #298 passed after the QA checkpoint documentation commit.
- Fresh read-only production preflight passed all 17 configured routes, both health checks (`ready`), and API/site release-manifest parity: 149,011,451 bytes, SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`. The website is currently available; no production files or data were changed.
- Fresh fingerprint-pinned read-only VPS check: `MemTotal=863,320 kB`, `MemAvailable=220,352 kB` (~215 MiB), no swap, 2,104,049,664 bytes free on `/`; API/Nginx/PostgreSQL active, API `NRestarts=0`, `MemoryCurrent=175,030,272` bytes. Public TLS `/health` is `ready` on build `DAE366F62AAC97D8A19398D46CFEA31DB07E0416F7BF38034E1389D141ADDD70`. Available RAM remains below the 352 MiB deployment/restart guard; no production service or data changed.
- On the two available 1920×1080 monitors, verified the packaged Desktop login surface on the primary display and an authenticated sign-in → Overview → Arsenal code-template → sign-out flow on the secondary display. The provided test account is shown as an Admin; no admin operation or account data was changed.
- No production deployment was made. Current public release metadata remains matched; VPS memory is still below the 352 MiB deployment/restart guard. Spoken Narrator output, TPM readiness, independent MFA-key recovery, broader acceptance, and owner release acceptance remain open.

## Verification continuation · 2026-12-12

- Fixed the Academy CTF signed-out answer guidance to direct users to Support, where the tab-scoped session token is established. Node regressions `test-ctf-five-tiers.cjs` and `test-xp-history-labels.cjs` passed. Live public JavaScript and HTML hashes matched the published static candidate; a fresh Academy page and signed-out empty-answer submission visibly showed the corrected message. The earlier stale browser view was not representative of the fresh page.
- Static site deployment is recorded in `docs/SITE_DEPLOYMENT.md`, with immutable root, rollback target, and backup. Public preflight passed and the published release archive/catalog stayed unchanged; API/database were not restarted.
- GitHub Actions Quality run #291 passed for commit `72572aa69db49a1f6804a1bc592bb7cf4e096fdc` (Release build, ServerChecks, Desktop Smoke, Website/Control Center regressions). Fresh fingerprint-pinned read-only VPS check after the planned 10th-day RAM change: `MemTotal=863,320 kB`, `MemAvailable=197,456 kB` (~193 MiB), no swap, 2,105,270,272 bytes free on `/`; API/Nginx/PostgreSQL active, API restart count 0. Host memory still does not reflect the planned 5 GiB increase and remains below the 352 MiB deployment/restart guard; no service or data changes were made.

## Verification continuation · 2026-12-11 19:39 UTC

- On the 24-inch secondary monitor, signed into the official Desktop app with the owner-provided test account, confirmed the Overview session, filtered Arsenal for `DNS`, and completed a local lookup of `example.com` (two IPv4 answers). Opened Academy and Forum; Forum showed no topics. Opened and cancelled the Support request form without submitting. Signed out and confirmed return to Gateway. No account content, course progress, support tickets, MFA, or device-trust settings were changed.
- Public read-only checks: `/health` and `/api/health` reported `ready`; `/status/health` returned successfully.
- Fresh fingerprint-pinned, read-only SSH sample: `MemAvailable=196,732 kB` (~192 MiB), no swap, 2,114,256,896 bytes free on `/`; API, Nginx, and PostgreSQL are active; API restart count is 0 and current memory is 183,533,568 bytes. This remains below the 352 MiB deployment/restart guard; no production restart or deployment was attempted.
- Windows currently reports `TpmPresent=False` and `TpmReady=False`. The MFA key backup is DPAPI-bound to the current Windows profile; loss-independent restore is not yet verified. Narrator process presence does not verify spoken output. These acceptance gates remain open.
- Desktop UI testing found that Arsenal's DNS help text claimed a shared API/cache although the handler calls Windows `Dns.GetHostAddressesAsync`; corrected the help text and added a Smoke source regression. Release build passed with 0 warnings/errors and Desktop Smoke passed, including the new assertion. The Website DNS tool already uses the shared API as described, so its independent behavior was left intact. No paired release/catalog update was published because production release activation remains gated by VPS memory below 352 MiB.

## Current checkpoint · 2026-12-12

- Verification continuation: Release solution build passed with 0 warnings/errors; ServerChecks passed (authorization gates, role hierarchy, MFA/device trust, throttling, bounded resources, and database-degraded behavior); Desktop Smoke passed; all 34 Website/Control Center regressions and all 8 Website-tool checks passed. The first parallel ServerChecks build hit a shared compiler file lock; the sequential rerun passed.
- Isolated PostgreSQL integration run `scripts/Test-CommunityApi.ps1` passed end-to-end on a temporary copy of the stopped QA database, covering all 43 admin routes, private-account/community permissions, role delegation, session/device-token lifecycle, MFA, profile privacy/uploads, support, Nexus, Forum, Academy/CTF, and input bounds. The temporary server was stopped; the source QA database remains stopped and untouched.
- `scripts/Run-LocalEmailIntegration.ps1` passed registration, email confirmation, resend/reset-code behavior, password reset, session revocation, and fresh login on the isolated clone with Mailpit. The initial attempt had mismatched QA service credentials and failed before account creation; a direct query confirmed no fixture remained. The clone and service processes were stopped afterward.
- Stored paired release candidate recheck passed: Desktop ZIP has 821 entries, 37 NuGet packages, 40 license/notice files, no PDB; Website has 12 chunks that reconstruct the exact 149,558,787-byte Desktop archive; server prep manifests match 70 API and 74 Website files and 9 NuGet packages, with `secretsIncluded=false`, no PDB. Startup-manifest and third-party notice checks passed; current NuGet advisory scan found no vulnerable packages.
- Fresh Windows/VPS gate check: both monitors are 1920×1080 (DISPLAY2 at x=1920). Windows TPM readiness reports `TpmReady=False`. Fingerprint-pinned read-only VPS sample: 884,039,680 bytes RAM total, 198,316,032 bytes available (~189 MiB), no swap, 2,110,013,440 bytes free on `/`; API/Nginx/PostgreSQL active, API `NRestarts=0`, `MemoryCurrent=189,906,944` bytes. The planned 5 GiB increase is not reflected in host memory; the 352 MiB API deployment/restart guard remains unmet.
- On DISPLAY2, the official Desktop session was explicitly signed out after confirming the published Academy CTF evidence; the app returned to Gateway sign-in. No account/profile/content changes were made.
- GitHub Actions Quality run #227 passed for documentation commit `167c3804d74d0082662a143bdea5ebc4fd58dad4`; run #225 passed for the preceding QA record. Run #226 was superseded and cancelled when the next documentation commit was pushed. No source code or production state changed in this verification pass.
- Existing release gates remain: spoken Narrator confirmation, TPM hardware validation, independent MFA-key recovery, broader cross-component acceptance, VPS memory at or above the 352 MiB deployment threshold, and final owner acceptance.
- The stored candidate archives remain QA artifacts, not the current production package. Public read-only preflight still confirms the live Beta 0.5.0 package is 149,011,451 bytes with SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`.

## Previous checkpoint · 2026-12-11

- Website Arsenal search is live with the accessible name «Поиск инструмента». CI run #210 passed the source change; run #211 passed the publication-evidence documentation. Live sign-in, Arsenal navigation, `DNS` filtering, and sign-out/session revocation were verified.
- The live static root has a verified backup and rollback target. Production API is active and ready, with 203,144 kB available RAM (~198 MiB), no swap, and zero restarts; API deployment/restart remains gated below 352 MiB.
- Two 1920×1080 displays are available; Desktop responsive resizing has been verified on display 2. Remaining gates include spoken Narrator confirmation, TPM hardware validation, independent MFA-key recovery, broader cross-component UI/security acceptance, and final owner acceptance.

## Адаптивное окно Desktop · 2026-12-11

- Исправлен пересчёт правой контекстной колонки при изменении фактического размера окна: теперь он запускается по `Grid.SizeChanged`, а не только при перерисовке страницы.
- Добавлена Smoke-регрессия на динамический обработчик. Release-сборка прошла без предупреждений и ошибок; Desktop Smoke и ServerChecks завершились успешно.
- В гостевом Arsenal при размере окна 1034×759 контекстная колонка скрыта; при разворачивании на широкий экран появляется, при возврате в узкое окно снова скрывается. Проверена тестовая сборка, данные не вводились.
- Изменение только в Desktop и Smoke: production-сайт и API не менялись. GitHub Actions run #204 для коммита 1c9decc прошёл успешно; TPM, независимое восстановление MFA-ключа, порог памяти VPS и итоговая приёмка релиза остаются открытыми.
## Desktop focus contrast · 2026-12-11

- Fixed focused and pointer-over text input resources in the Desktop dark theme so Arsenal fields keep dark surfaces, readable text, and placeholders.
- Added a Desktop Smoke assertion for focused-state theme resources. Release build passed with 0 warnings and 0 errors; Desktop Smoke passed.
- Launched the candidate without submitting data and visually confirmed the focused Arsenal fields on DISPLAY1 and DISPLAY2. Moved and maximized the candidate on DISPLAY2; this does not close the separate native resize-acceptance gate.
- No Website/API source or production state changed. No deployment was made; existing production release gates remain open.

## Verification continuation · 2026-12-11

- GitHub Actions Quality run #199 passed for commit `7407ddff6b4f4539031236a4a5f079a77efec93b`: Release build, server security checks, Desktop Smoke, and Website/Control Center regressions all succeeded.
- On DISPLAY2 (1920×1080 at origin 1920,0), the portable Gateway login screen was visually checked; the user-provided test account signed in successfully and opened the authenticated Desktop overview. The account displayed the Administrator role and admin navigation. The test session was explicitly logged out and the app returned to an empty login form. No account settings, profile, platform content, or release metadata were changed; the expected authentication/session history may record the login and logout.
- Candidate UI was maximized on DISPLAY2 and verified at 1920×1040 capture size. This confirms multi-monitor placement and one full-size layout pass; it does not close the separate 125% DPI, Narrator speech, resize-acceptance, non-admin production UI, TPM, independent MFA key recovery, VPS capacity, or final owner-acceptance gates.
- After logout, guest entry opened the Desktop Arsenal with the account control disabled and no admin navigation. Local tools are labeled as local; no additional tool operation was submitted during this pass.
- Read-only public probes at 2026-12-11 04:04 UTC returned HTTP 200 for `/`, `/workspace/`, `/health`, `/api/health`, `/status/`, and `/download/release.json`; both health routes reported `ready`. Website manifest and API catalog agree on Beta 0.5.0, 149,011,451 bytes, SHA-256 `DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669`.
- The candidate remains unpublished. No Website/API production release or VPS change was made; preserve the 352 MiB deployment memory guard.

## Server/Desktop verification · 2026-12-10 19:44 UTC

- Locally ran `AstatRadon.ServerChecks` and `AstatRadon.Smoke` in Release configuration; both exited successfully. Coverage includes authorization/rate limits, MFA and Device Trust, degraded database behavior, download integrity, local data preservation, localization, and Desktop startup/accessibility guards.
- GitHub Actions Quality checks run 148 passed for commit `4c4dd0077081905a632067cd208b96d0caf60547`, including Release build, ServerChecks, Desktop Smoke, and all Website/Control Center regression scripts.
- No production deployment or account/data mutation was performed. Remaining hardware and production acceptance gates are still open.

## Verification continuation · 2026-12-10 19:39 UTC

- GitHub Actions Quality checks run 147 passed for commit `bda9bd86d002ca66ad5ca451e80b990d1a759515`: Release build, ServerChecks, Desktop Smoke, and Website/Control Center regressions.
- Ran the same Website and Control Center regression scripts locally; all 38 passed. `scripts/Test-PublicSiteRelease.ps1` passed all 17 routes, both health checks (`ready`), and API catalog/Website manifest agreement (149,011,451 bytes; SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`).
- Screen inventory found two 1920×1080 displays. The production website was reviewed on DISPLAY1; Desktop candidate windows were visible on both displays, including one on DISPLAY2. UI Automation exposed the Desktop login fields/buttons, but a keyboard traversal request hung and was reset without submitting a form. Keyboard/Narrator acceptance remains open.
- No application source or production data changed. Production memory was last measured at 171 MiB available at 19:31 UTC, below the 352 MiB deployment guard; the local candidate remains unpublished and all external release gates stay open.

## Current status · 2026-12-10 19:31 UTC

- Fresh public release preflight passed all 17 routes. `/health` and `/api/health` report `ready`; the API Release catalog matches the Website manifest at Beta 0.5.0, 149,011,451 bytes, SHA-256 `DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669`.
- Browser review on DISPLAY1 (1920×1080) confirmed the outage banner is cleared, news and roadmap load, and the download control is enabled with “Каталог API и пакет согласованы”. The local Arsenal JSON tool was manually exercised with valid/invalid input and Clear.
- Fingerprint-pinned read-only SSH at 19:31 UTC found API, Nginx, and PostgreSQL active; `MemTotal=863320 kB`, `MemAvailable=175556 kB` (~171 MiB), no swap, and 2,725,236,736 bytes available on `/`. systemd reports `NRestarts=0` for the currently loaded unit. Memory remains below the 352 MiB deployment guard. We did not restart or modify production.
- The outage recorded below is historical; the API recovered before this latest check. Keep deployments/restarts gated until capacity is sufficient and all release acceptance gates close.

## Outage diagnosis and recovery · 2026-12-10 (historical snapshots)

- Latest read-only VPS check at 17:07 UTC: API inactive; `/health` and `/api/health` return 502. Nginx and PostgreSQL are active; RAM remains 843 MiB total, about 233 MiB available, no swap, and ~2.9 GiB free disk. No API restart or production mutation was performed.
- Corrected the OOM incident account: the kernel killed the API during global memory pressure, and systemd automatically restarted it. The new process then received a clean stop at 06:42:46 UTC. An apt-driven systemd re-exec followed at 06:43:01, but the exact initiator of that clean API stop is not logged; do not attribute it to `OOMPolicy=stop` as a proven cause.
- Checked the live Gateway, main Website, and public `/status/` page on the available displays. They report the backend outage; public health cards show Website working, API unavailable, and hidden components unknown. The Website Arsenal's local JSON formatter worked without the API. Desktop local-tool access from the unauthenticated Gateway was not verified. Authenticated Member flow cannot be verified until API recovery.
- Production API is currently inactive after a kernel OOM kill; on the latest read-only check the VPS had 843 MiB RAM total, 230 MiB available, and no swap. Nginx and PostgreSQL are active. Do not restart the API before a fresh capacity preflight meets the documented memory guard.
- Published a static-only homepage availability notice at `/srv/astatradon/releases/site-20261210-api-outage-banner-r1/root`. The page checks `/health`, announces server-function downtime accessibly, links to System Status, and says local tools remain available. Release root was cloned from the previous active root; exact previous homepage assets and root pointer are preserved under `/srv/astatradon/backups/site-api-outage-banner-20261210r1`; rollback link is `/srv/astatradon/current.rollback-api-outage-banner-20261210r1`.
- Public checks: `/`, the versioned homepage JavaScript and CSS, and `/status/` returned HTTP 200; `/api/health` remains HTTP 502. Browser inspection confirmed the notice appears with API outage. A prior browser cache initially served old HTML; the new cache-busted address showed the new page. This is a notice only, not API recovery.
- All 37 Website and Website-tool regressions passed, including unavailable/ready/degraded status behavior and stale-cache-busting compatibility. Candidate ZIP SHA-256: `3BE029D41F7016BF451279C862004FCFC5B53524DCB8D8FB8971E8658473FAF1`.
- The latest GitHub Actions `Quality checks` run for commit `3004cf1b73f5bafdee9829bbbefcb5962640c6e2` completed successfully (run 111). A fresh NuGet vulnerability scan found no vulnerable packages in any of the eight solution projects, including transitive dependencies.

## Objective

Finish the supplied 0.5.0 platform-overhaul specification across Desktop, Website, API, security, usability, documentation, and release preparation. Preserve user data and keep production changes within already authorized scope.

## Working rules

- Continue implementation beyond any single completed section; carry this checklist forward between work sessions.
- For every software update, update the main Website and the GitHub working branch. Do not publish the full 0.5.0 release until all acceptance gates below are closed.
- Keep Website, Desktop, and API release artifacts compatible; record test and package evidence in `docs/PLATFORM_OVERHAUL_0.5.0.md` and `docs/PRODUCTION_RELEASE_0.5.0.md`.
- Use all available displays for testing when the user requests it; otherwise keep screen-based review on the designated second 24-inch display. Record the display and resolution for visual checks.
- Do not include credentials, tokens, private keys, or recovery material in source, logs, or reports.

## Completed technical milestones

- Core Desktop redesign and navigation, local investigations, Academy/CTF flows, account/security features, notifications, and Workspace dashboards have implementation and regression records in the platform-overhaul log.
- Website modules, localization, admin workflows, responsive behavior, release downloads, and content features have implementation and regression records in the platform-overhaul log.
- API authentication/session controls, role permissions, support/community ownership boundaries, SQL parameterization, release URL validation, and no-store handling for authenticated/account responses have implementation and test records.
- Paired Desktop, Website, and server candidates have been assembled and checksum-verified; full release publication remains gated.
- 2026-12-09 CI milestone: added a Windows Release build and regression workflow. Its first run exposed CRLF assumptions in Arsenal guidance and compressed-asset assertions; both checks now tolerate equivalent CRLF/LF text. The follow-up Actions run `48400970768` passed build (0 warnings/errors), ServerChecks, Desktop smoke, and all 36 Website/Control Center scripts. Changes are pushed on the overhaul branch; production was not changed.
- VPS capacity and memory vary; the latest 2026-12-09 static Website publication check found about 3.03 GiB free disk but only about 20 MiB available RAM and no swap. Recheck both immediately before a paired publication; do not restart/deploy the API while memory remains below its guard.
- Latest work: persistent Stable/Beta/Alpha selection and Russian channel labels in Desktop; Alpha is exposed on the public Website Releases filter. The site change is live with a root-only backup and rollback target; the API catalog still matches the public Beta 0.5.0 manifest. Full Desktop publication remains gated.

## Open acceptance gates

- Backend role/permission and cross-account ownership checks pass ServerChecks plus the full isolated Community API/PostgreSQL integration suite. Member-role signed-in Desktop and Website UI checks have passed on isolated local fixtures. Production identity/key recovery remains open.
- Display 2 at 125% scaling and the Gateway keyboard path have been reviewed. Desktop resize is now verified on DISPLAY2: at 1100×780 the context column is absent, and at 1700×900 it returns. Remaining visual/accessibility check: confirm Narrator speech.
- Verify TPM-backed device trust on a TPM-equipped Windows machine.
- Demonstrate independent recovery of the production MFA encryption key, including restore after loss of the original Windows profile.
- Production API catalog and Website manifest currently agree; refreshed candidate hashes are verified in the local paired bundle. Publish/reconcile the selected candidate only after remaining acceptance gates and owner approval.
- The latest VPS sample on 2026-12-11 reported 179,328 kB available RAM (~175 MiB), no swap, and about 2.54 GiB free on `/`. Recheck immediately before any package switch and keep API deployments/restarts gated until at least 352 MiB is available.
- Obtain final owner acceptance after the remaining visual, security, and runtime checks.

## Next work

1. Continue source-level security and authorization review; add focused regression coverage for each concrete gap found.
2. Keep the Website and GitHub branch synchronized with every software change; record exact checks and remaining gates.
3. Resume screen-based acceptance on the specified display when it is available, then close external hardware and production gates as infrastructure permits.

## Current checkpoint

- 2026-12-11 00:48 UTC read-only VPS capacity recheck: API/Nginx/PostgreSQL active, API restart count 0, `MemAvailable=167,694,336` bytes (~160 MiB), no swap, and 2,425,176,064 bytes free on `/`. The 352 MiB guard remains unmet; no restart/deployment was attempted. Evidence is in `docs/QA_0.5.0_2026-12-09.md`.

- 2026-12-11 00:44 UTC public read-only recheck: `/`, `/workspace/`, `/health`, `/api/health`, and `/status/` returned HTTP 200; both health routes were `ready` on build `DAE366F62AAC97D8A19398D46CFEA31DB07E0416F7BF38034E1389D141ADDD70`. HSTS/CSP/nosniff/no-referrer were present on homepage, Workspace, and Status. This is not a VPS memory check and does not close deployment gates.

- 2026-12-11 local Website Member UI acceptance: signed into the isolated HTTPS Website/API using a synthetic Member fixture in a cloned, loopback-only PostgreSQL database. Profile showed the Member role and hid email; navigation exposed only Member sections, and Arsenal showed no administrative controls. Logout reported server-session revocation. Test API and PostgreSQL are stopped; the isolated clone is retained for follow-up. No production account, data, or service was touched. Evidence is recorded in `docs/QA_0.5.0_2026-12-09.md` and the platform-overhaul/release logs.

- 2026-12-09 Nexus brand website update is live at `/srv/astatradon/releases/site-20261209-nexus-brand-r1/root`; rollback is `/srv/astatradon/current.rollback-nexus-brand-20261209r1`. The 18-asset static patch and unchanged r10e release manifest were hash-verified; Nginx syntax and public `/`, `/workspace/`, `/control/`, localization, and `/health` checks passed. No API/database/package change or service restart occurred. Production evidence is in `docs/PLATFORM_OVERHAUL_0.5.0.md`; commit `6df3aca` is pushed. Browser visual review was stopped by Escape and remains open.
- External acceptance remains open: TPM-equipped hardware is unavailable here; independent MFA-key recovery outside this Windows profile has not been demonstrated; signed-in non-admin/accessibility/DPI visual review and final paired-release acceptance are incomplete. Keep full release publication gated.
- Verification follow-up on 2026-12-09: all 28 canonical Website regressions and `AstatRadon.ServerChecks` passed. Live HTTPS `/`, `/control/`, `/health`, `/api/health`, and `/api/releases` returned 200; API health reports `ready`, and homepage/Control Center/API health have CSP and HSTS headers. `Get-Tpm` again reports no TPM present or ready on this host.
- Additional regression follow-up: all 8 Website-tool checks and the complete Desktop Smoke suite passed against the current source checkout; results and coverage areas are recorded in the platform-overhaul log.

- 2026-12-09 continuation: the complete Community API/PostgreSQL integration suite passed on an isolated local cluster, including MFA-protected Device Trust enrollment and recovery-code replay/consumption cases. Signed-in Desktop review on the second 24-inch display verified a public DNS lookup and opened Investigations, Nexus, Forum, and Settings; logout returned to Gateway. Settings exposed HTTP 502 responses for profile/security requests and platform settings; later public probes were healthy. The first Profile screenshot was taken immediately after navigation and was not checked again after loading. Read-only VPS journal inspection confirmed an API OOM restart during the review window, though it does not identify the request behind each 502. No manual production restart or change was made. Evidence is in `docs/PLATFORM_OVERHAUL_0.5.0.md`. The review does not close non-admin, accessibility/DPI, TPM, independent MFA-key recovery, or final acceptance gates.
- 2026-12-09 VPS follow-up: read-only SSH journal confirms the kernel OOM-killed the API at 15:50 UTC; systemd restarted it (restart counter 37). Host had 843 MiB RAM total, 51 MiB available, and no swap; API, PostgreSQL, and Nginx are active now. This confirms memory pressure as a live risk, though not the exact cause of each UI 502. No VPS changes were made. Keep API deployment/restart gated pending the planned RAM increase and fresh capacity check.

- 2026-12-09 production availability recovery: Nginx had stopped after the kernel OOM killer terminated a worker. Config syntax passed; API and PostgreSQL stayed active. Restarted only Nginx once; public `/`, `/health`, and `/control/` returned HTTP 200. Nginx used 5 MiB at the immediate sample; host still has no swap and about 37 MiB available RAM. No API/database/config/content change. Documented in the platform-overhaul log; continue monitoring and recheck after the planned RAM upgrade.

- 2026-12-09 MFA throttling hardening: MFA enroll/confirm/disable are now covered by the stricter 10-per-minute-per-IP-and-endpoint auth limiter. ServerChecks and API Release build passed (0 warnings/errors); the paired server bundle passed verification and its hashes are recorded in the platform-overhaul and production-release logs. No production API deployment while VPS memory is about 37 MiB available; backend-only change does not require a Website static update.

- 2026-12-09 dependency security audit: `dotnet list AstatRadon.sln package --vulnerable --include-transitive` reported no vulnerable packages across all eight projects using the live NuGet advisory source. No npm dependency manifests are present. Results are recorded in the platform-overhaul log.

- 2026-12-09 MFA limiter bypass fix: ASP.NET accepted mixed-case/trailing-slash forms that previously created a separate or absent rate-limit bucket. Paths are now normalized before membership checks and partitioning. Test-host regression, ServerChecks, API Release build (0 warnings/errors), and paired r2 bundle verification passed. Production API remains undeployed until VPS memory is increased.

- 2026-12-09 post-recovery release reconciliation: public Website, Control Center, health, API health, API release catalog, and download manifest all returned HTTP 200; API reports `ready`. Live Beta 0.5.0 catalog and manifest agree on the published archive size and SHA-256. Detailed values are in the platform-overhaul log.

- 2026-12-09 token/CORS audit: confirmation and password-reset tokens stay in URL fragments, are removed from browser history, and are POSTed in request bodies; canonical and API-served client copies match. No CORS middleware/header configuration was found. New targeted regression passed and evidence is in the platform-overhaul log.

- 2026-12-09 packaging scope review: the project builds a portable Windows x64 ZIP and has no supported MSI/MSIX installer project. Recorded the conditional installer requirement and supported format in the production release record.

- 2026-12-09 Desktop imported-tool downloader security follow-up: closed a DNS rebinding gap by validating and connecting to the exact same resolved public IP in `SocketsHttpHandler.ConnectCallback`; also rejects reserved/documentation IP ranges. Desktop Smoke, Release solution build (0 warnings/errors), all 27 Website tests, all 8 Website-tool tests, ServerChecks, and paired release-bundle verification passed. Desktop/Website/server candidates are staged at the exact paths and hashes in `docs/PRODUCTION_RELEASE_0.5.0.md`. The open Desktop process was not closed; the isolated build checkout avoided its file lock. Production Website/API/catalog/package remain unchanged pending the remaining acceptance gates.

- 2026-12-09 Control Center role-gating follow-up: kept the signed-in shell hidden until `/account/profile` capabilities are applied, and made Newsroom/Academy/Support visibility fail closed for absent or non-boolean grants. Updated canonical Website source and API static mirrors, including all six plain/gzip/Brotli assets and script cache key. All 27 Website and 8 Website-tool checks passed (35/35). Final immutable root is `site-20261209-role-gate-r2`, with a verified six-file root-only backup and rollback to the prior known-good site. Negotiated gzip response, live script, API readiness, and unchanged catalog/manifest were verified. GitHub evidence is pushed; broader release acceptance gates remain open.

- 2026-12-09 public-disclosure audit: `node tests/Website/test-public-development-disclosure.cjs` passed across 161 Website/Desktop user-facing text sources; no development-tool or source-recovery disclosures were found. No website change was needed.
- 2026-12-09 Desktop idle sample: source Release guest session used 140.3 MiB working set / 80.2 MiB private memory with 0.000 s CPU delta over five idle seconds. Treat as one snapshot only; startup and active-workload profiling remain unverified.
- 2026-12-09 DISPLAY2 responsive/keyboard check: the separate source Release build (assembly version 1.0.0, not the packaged 0.5.0 candidate) kept Gateway and guest Arsenal readable at 960×1040; cards wrapped and the context pane was hidden. Tab/Enter reached guest mode; local Academy/CTF opened without running tools or submitting answers. The visible focus moved, but captured UI Automation focus stayed on email, so screen-reader synchronization, signed-in narrow-width UI, and alternate DPI scales remain open. Window restored to 1920×1040.
- 2026-12-09 live release recheck: homepage, API health, API release catalog, and Website manifest returned HTTP 200; health reports `ready`. Beta 0.5.0 API catalog and Website manifest match at 149,011,451 bytes and SHA-256 `DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669`. The public package and metadata remain unchanged.

- 2026-12-09 Website DOM safety follow-up: replaced admin search loading/error HTML strings with text-node DOM construction; removed the remaining `details.innerHTML` static reset in the investigation map; and built the public-tools hash/Base64 option lists with DOM nodes. Added `sites/astatradon/tools/test-safe-dom-rendering.cjs` to guard the dynamic content paths. Published as immutable Website release `site-20261209-safe-dom-r1`; rollback target and verified backup are recorded in `docs/SITE_DEPLOYMENT.md`. API, database, release catalog, and Desktop package were unchanged.

- Working branch: `codex/astatradon-investigations-layout-20261204`.
- Latest pushed implementation checkpoint before the current change: `5fb388a` (`Record Website and Desktop acceptance checks`).
- Latest implementation: authenticated Nexus account block/unblock, reciprocal channel/search filtering, Identity management, and additive production migration. Validated by 482 isolated API/PostgreSQL PASS assertions, all 25 Website checks, ServerChecks, a zero-warning full Release solution build, and fresh paired candidate integrity checks. External DNS/RDAP providers returned HTTP 504 during five integration probes. Website/API delta is live with verified rollback targets; Desktop release catalog/package remains unchanged.
- The full 0.5.0 release is not accepted or published; the open gates above remain outstanding.

- 2026-12-07 follow-up: source review found blocked-account message IDs could still be emitted through an already-open Nexus event stream. Added per-event session/access/block checks. Release build (0 warnings/errors), ServerChecks, all 25 Website checks, and 483 isolated API/PostgreSQL PASS assertions completed; the SSE regression passed. Five external DNS/RDAP probes degraded on HTTP 504. Test fixtures were removed and PostgreSQL stopped. API deployed with a rollback target; Desktop release remains unchanged. Full 0.5.0 acceptance gates remain open.
- 2026-12-07 read-only release check: streamed all 12 currently published Website ZIP chunks (149,011,451 bytes; SHA-256 `DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669`). The hash and size match both the Website manifest and API Beta 0.5.0 catalogue row. This is the existing public package, not Desktop r3 (`149,550,256` bytes; SHA-256 `DABBF0606AF5C440179EC113738E210B00545547E48CDD207996571ABF6C33B2`); final candidate replacement remains gated.
- 2026-12-07 Desktop visual follow-up: launched the current portable candidate `portable-community-0-5-0-overhaul-20261207r3` and moved its window to DISPLAY2 (`24W_LCD_TV`, 1920×1080 at x=1920). The Gateway sign-in screen rendered with all three modes (sign-in, registration, recovery), password/TOTP inputs, resend-confirmation action, and a confirmed API connection; the temporary preview was closed afterward. No credentials were entered. This verifies only the unauthenticated Gateway screen; signed-in flows, keyboard traversal, resize/DPI behavior, and TPM hardware remain open.
- 2026-12-07 Gateway keyboard pass: on DISPLAY2 the unauthenticated sign-in screen accepted Tab navigation through the auth-mode buttons and form controls; visible focus was observed on Login, Recovery, the email field, and password-visibility toggle. No text was entered and no form was submitted. This is a narrow pass only; the WebView did not expose a usable accessibility tree in the desktop capture, and full keyboard traversal across signed-in screens remains open.
- 2026-12-08 Desktop security follow-up: fixed stale server-derived profile, role permissions, moderation notices, and admin search results remaining visible after API 401. The cleanup path is shared by session invalidation, moderation-status polling, and logout. Desktop Smoke passed all emitted checks; full Release solution build passed with 0 warnings/errors. Change is local until candidate package and remaining release gates are reconciled.

- 2026-12-08 XP history usability update: localized Academy, CTF, and forum XP event labels in Desktop and Website; replaced the obsolete Desktop “API update pending” message with a retryable availability message. All 26 Website regressions, Desktop Smoke, Release build (0 warnings/errors), candidate bundle integrity, and live Website/API catalog reconciliation passed. Published only the two Academy static assets to immutable site root `site-20261208-xp-history-labels-r1`; kept the current Desktop package/catalog unchanged and retained a verified rollback link to `site-20261207-nexus-blocks-r1`. The first static r1 deployment was superseded by r2 after review caught an unmapped beginner CTF source; r2 now maps all five CTF tiers. Authenticated Desktop review, independent MFA key recovery, TPM runtime, and final release acceptance remain open.

- 2026-12-08 XP history correction r2: mapped ctf_beginner (along with the other four CTF tiers) in the Website source, added a regression check, and republished the two Academy assets at /srv/astatradon/releases/site-20261208-xp-history-labels-r2/root; rollback points to r1. HTTPS checks returned 200 for homepage, Academy, cache-busted script, API health, API catalogue, and public manifest; served JS hash matches source. The public 0.5.0 Beta catalogue/manifest remains synchronized to the existing package (149,011,451 bytes; SHA-256 DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669), and the new 0.5.0 candidate remains unpublished. Website tests 26/26, Desktop Smoke, Release build 0 warnings/errors, and Test-ReleaseBundle.ps1 passed. r2 candidate hashes and production evidence are recorded in the release log. GitHub sync is pending this commit.

- 2026-12-08 authorization audit follow-up: closed a role-assignment edge case that allowed targeting a confirmed soft-deleted account. Added `deleted_at IS NULL`; a ServerChecks regression also verifies that deleted users remain excluded and the existing hierarchy/Owner protections stay in place. ServerChecks passed and the full Release build completed with 0 warnings/errors. Published the tested Linux API DLL to `/opt/astatradon/releases/api-20261208-role-deleted-target-r1`; root-only rollback DLL backup and `/opt/astatradon/current.rollback-role-deleted-target-r1` retain the prior build. First health probe during restart returned 502; retry returned `ready` with the exact candidate build hash. Public `/`, Academy, API health/catalog, and download manifest checks returned 200; anonymous role assignment returned 401; public release metadata remains matched and unchanged. Candidate server preparation: `artifacts/AstatRadon-Server-Release-0.5.0-role-deleted-target-r1-20261208-preparation.zip` · 208,853,275 bytes · SHA-256 `5BEC7CC02203CB01958195D9FD33DC3C7154D952DC6012804B838A7BF42CE173`. VPS free space after deployment: 3,703,234,560 bytes. Source and this deployment record are being committed and pushed.- 2026-12-09 Desktop Overview crash regression: reproduced WinUI `COMException` in `UIElementCollection.Add` while inserting the overview's multi-control loading skeleton. Replaced that risky placeholder with a lightweight accessible loading card and kept UI action failures inside the guarded error path. Rebuilt Release with 0 warnings/errors; Desktop Smoke passed; manually launched the new build, switched guest mode Arsenal → Overview → Arsenal → Overview, and confirmed the dashboard loaded each time without an error toast or process exit. This is a local source fix only; no package, website, API, production data, or public release catalog changed. Remaining 0.5.0 acceptance gates are still open.

- 2026-12-09 signed-in Desktop follow-up: cleared the stale guest-mode status on successful login and isolated the progression crash to WinUI `COMException 0x80004005` when appending the Overview `ProgressBar` to `UIElementCollection`. Removed that control; the rank card still shows XP and XP remaining. The account progression request succeeds and recent achievements render. Local diagnostics retain only request stages and sanitized failure categories/status codes/HRESULTs. Full Release build passed with 0 warnings/errors; Desktop Smoke and ServerChecks passed; rebuilt authenticated Overview was manually verified on the second display with rank, achievements, and connected session visible, with no error card. No Website/API/server/package/release catalog or account data changes were made.

- 2026-12-09 Website XSS/DOM review and release check: moved Control Center search states, Investigation Map reset content, and hash/Base64 selectors to DOM text construction; added a regression guard and updated asset cache keys. Eight Website tests, syntax checks for 23 JavaScript files, and `git diff --check` passed. Published site `site-20261209-safe-dom-r1`; root-only backup and rollback target are verified in `docs/SITE_DEPLOYMENT.md`. Public homepage, Control Center, map, tools, their versioned scripts, and API health all returned 200; API health reports `ready`. Website manifest and API Beta 0.5.0 catalog match on SHA-256 `DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669` and size 149,011,451 bytes. Current Desktop candidate reviewed on the second display: signed-in Overview and Arsenal rendered correctly; no admin catalogs were opened. GitHub implementation commits: `b613d0c`, `73c17db`, and `e6b4570`.

- 2026-12-09 final local verification refresh: `AstatRadon.ServerChecks` completed successfully, including admin authorization gates, soft-deleted role-target rejection, loopback-only proxy trust, strict P-256 Device Trust validation, all 64 unique achievement definitions, the role-permission catalog, and authentication failure behavior. `dotnet build AstatRadon.sln -c Release --no-restore` then passed with 0 warnings and 0 errors. The isolated Community/PostgreSQL suite was not rerun because this checkout does not contain its local service credentials/runtime (`.tools/services`); earlier isolated suite evidence remains in `docs/PLATFORM_OVERHAUL_0.5.0.md`. Acceptance gates remain open.

- 2026-12-09 asset parity follow-up: corrected stale cache-version assumptions in two Website regression checks and refreshed compressed API Control Center mirrors from canonical Website sources after decompression checks found drift. Website regression suites passed 26/26 and 8/8; Desktop Smoke and ServerChecks passed; Release solution build passed with 0 warnings/errors. No API deployment or public 0.5.0 release was made. Remaining acceptance gates are still open.

- Refreshed local paired release preparation after fixing API compressed asset drift: artifact DD560B54AC9DF1B9A2A4AB6B8EF044691B6A35A469AC91C7CCCB9DB7B0A5A0AE, 208,830,194 bytes. Cross-bundle verification passed (821 Desktop entries, 12 Website chunks, 398 API files, 74 Website files) and all four compressed API Control Center mirrors match canonical website sources after decompression. No release was published; acceptance gates remain open.

- Desktop screen review continuation: inspected the signed-in Arsenal on DISPLAY2 (`24W_LCD_TV`, 1920×1080) after maximizing; categories, search, cards, and context panel were visible without clipping. No admin catalogs opened. Visible keyboard focus advanced from search to the first action and favorite button with Tab, but the UI Automation tree reported a stale focus element; full traversal and screen-reader focus synchronization remain unverified. DPI-scale variation and TPM-backed device verification still need the right environment.

- Hardware gate evidence: Windows reports TpmPresent=False on this workstation, so TPM-backed device trust remains unverified pending access to a TPM-equipped test machine.

- 2026-12-09 full Community API/PostgreSQL integration suite passed on the verified isolated TestLab loopback cluster. Post-run checks confirmed zero temporary fixture accounts/sessions/support tickets and no test API listener. Read-only live reconciliation: API ready; Website manifest and API 0.5.0 Beta catalog match on SHA-256 DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669 and size 149,011,451 bytes. Existing published package only; refreshed candidate remains unpublished. Signed-in UI ownership review and hardware/owner gates remain open.

- 2026-12-09 production Control Center parity rechecked via HTTPS: /control/ and versioned script return 200; live JS hash F167DC0B6B5266A812DDDFE82B51A747715A33A4911ADD2CD88366B74134060E equals canonical source, and deployed HTML uses the safe-dom cache key. No deployment was needed. Backend ownership tests pass; signed-in non-admin UI review remains open.

- 2026-12-09 Workspace session expiry hardening: centralized session invalidation now clears both tokens and user capabilities, aborts the Nexus stream/timers, clears the password field, and hides the protected app after failed refresh or a retried 401. Concurrent API 401s share one refresh attempt. Website and API-served copies are byte-identical. Runtime regression verifies expiry cleanup and parallel refresh; all 34 Website/tool regression scripts passed, JavaScript syntax and diff checks passed. Published immutable static site `site-20261209-session-expiry-r1`; root-only snapshot and rollback are recorded in `docs/SITE_DEPLOYMENT.md`. Live homepage, Workspace, updated script, release catalog/manifest, and API health returned 200; live script SHA-256 matches source. API reports ready; release digest/size stayed unchanged. Full 0.5.0 acceptance gates remain open.

- 2026-12-09 Workspace accessibility update: tool dialog inputs and mode selectors now have explicit accessible names; the result panel is a polite atomic status region and announces when a tool starts. The API-served copy remains byte-identical. All 34 Website/tool regressions, Workspace syntax, and diff checks passed. Published immutable site `site-20261209-tool-a11y-r1`; root-only snapshot and rollback target are recorded in `docs/SITE_DEPLOYMENT.md`. Live homepage, Workspace, versioned script, API health/catalog, and download manifest returned 200; live JS SHA-256 matches source. API/Nginx/PostgreSQL are active and health is ready; release metadata and package hash are unchanged. This improves the Website only and does not close Desktop, TPM, recovery, or owner-acceptance gates.

## Paired candidate refresh · Workspace accessibility · 2026-12-09

- Rebuilt the Website candidate from the current site and the previously verified Desktop archive. Website archive: `artifacts/AstatRadon-Website-0.5.0-tool-a11y-20261209r1-candidate.zip` · 148,863,986 bytes · SHA-256 `8AAD737A49465AA321FED22483CAAE3853CE5E9A8B00BDF6D6043EC89DE76C09`.
- Refreshed server preparation: `artifacts/AstatRadon-Server-Release-0.5.0-tool-a11y-20261209r1-preparation.zip` · 208,831,698 bytes · SHA-256 `59DA038643A3208312F4BAB4C9D0D8576C25E46CCFED5EF348EF4F83EF12D8F1`.
- Bundle verifier passed: Desktop 821 entries, Website 12 chunks reconstructing the exact 149,551,225-byte Desktop candidate, and server prep 398 API plus 74 Website files; no secrets or PDBs. The API source was unchanged and reused from the previous verified preparation. This is local staging only; production release metadata and downloads remain unchanged.

## Regex Worker cleanup · 2026-12-09

- Regex Tester now revokes its temporary Blob URL when the browser refuses Worker construction, while preserving the existing timeout/termination cleanup. Added a runtime regression for both successful execution and blocked startup; all 35 Website/tool regressions, JavaScript syntax, and diff checks passed.
- Deployed static Website root `/srv/astatradon/releases/site-20261209-regex-worker-r1/root`; prior root is retained by `/srv/astatradon/current.rollback-regex-worker-20261209`. Root-only snapshot `/srv/astatradon/backups/site-regex-worker-20261209` verified. Candidate/live SHA-256: Workspace HTML `BAB9865BCCE94274A274B5BE5B61795847E51C374D7760305D854430E6D37408`; Workspace JS `65CE73032D0C97B18454748FC8BE4D50D58C804547C05E1DFA67BBA20EFC8D38`. Nginx syntax passed and API/Nginx/PostgreSQL are active. Main page, Workspace, cache-versioned JS, API health/catalog and release manifest returned HTTP 200; API health is `ready` and served JS hash matches source.
- Refreshed local paired preparation, verified 821 Desktop entries, 12 Website chunks reconstructing the unchanged 149,551,225-byte Desktop archive, and 398 API plus 74 Website files; no secrets/PDBs. Website candidate `artifacts/AstatRadon-Website-0.5.0-regex-worker-20261209r1-candidate.zip` · 148,864,019 bytes · SHA-256 `4B858CFBB7D850D73C21FF985D485C96C5C0918508A4114DDBFB9467384D36F1`. Server prep `artifacts/AstatRadon-Server-Release-0.5.0-regex-worker-20261209r1-preparation.zip` · 208,832,019 bytes · SHA-256 `47B8A75318116EAC97F5ECC0EB35948D0E737912323F3C61C79A15C9C393DF42`.
- Production release metadata/downloads, API binaries, database/account data and Desktop package were not changed. Full acceptance remains gated.

- 2026-12-09 Desktop responsive-shell follow-up: fixed a page-navigation path that restored the right context pane after the window had been resized below the 1280-DIP breakpoint. The shared layout now applies the current responsive width on each page render and keeps the pane hidden on ASTAT Gateway. Desktop Smoke passed with the new regression assertion; the full Release solution build passed with 0 warnings/errors. Portable Desktop, paired Website, and server-preparation candidates are refreshed and cross-verified; production release metadata remains gated.
- Candidate refresh completed: Desktop 149,549,889 bytes (`4BC974A46742CCA3FD34E6D841C4E366E50725857D6C7633F28436D4DDCCECBD`); paired Website 148,862,328 bytes (`18DFFEEAA5910C1B74D14747175AE411C0A5AE94D82AEE678CFCD85CB609C3A5`); server preparation 208,831,023 bytes (`4C11CB962FB49F963086358D0CE19865470602FE8F7948C82D3944C187AD1176`). Bundle verification passed; API was reused unchanged. Public Website download metadata and full release remain unchanged.

- 2026-12-09 Desktop update-channel follow-up: Settings now save Stable/Beta/Alpha locally; Releases filters history and version checks by the selected channel. Invalid stored values fall back to Stable; package installation remains manual until signature verification is supported. Full Release build passed (0 warnings/errors), all Desktop Smoke checks passed, and paired Desktop/Website/server candidates were refreshed and verified. Nothing was published to production. New checkpoint is recorded in `docs/PLATFORM_OVERHAUL_0.5.0.md` and `docs/PRODUCTION_RELEASE_0.5.0.md`.

- 2026-12-09 Website release filter follow-up: added the API-supported Alpha channel to the public Releases filter and regression-tested Alpha selection. All 27 Website checks passed; the live site was updated with a root-only backup and rollback target, and public routes/API checks returned HTTP 200. Paired Website/server candidate bundles were refreshed. Production release metadata stayed unchanged. Details: `docs/SITE_DEPLOYMENT.md` and `docs/PRODUCTION_RELEASE_0.5.0.md`.

- 2026-12-09 API resource-safety follow-up: profile image validation now serializes expensive Skia decodes and rejects concurrent image-bearing requests with a one-second retry hint, protecting the low-memory VPS from burst memory pressure. ServerChecks, all 28 Website checks, all 8 Website-tool checks, Linux x64 API publish, and cross-bundle verification passed. Candidate hash and non-deployment rationale are recorded in the release logs; production remains unchanged until VPS RAM is increased.

- 2026-12-09 login timing hardening: unknown/ineligible account attempts now verify against a randomly salted dummy password hash before returning the same generic 401, reducing email enumeration by timing. ServerChecks, API Release build (0 warnings/errors), Linux x64 publish, and cross-bundle verification passed. The isolated PostgreSQL integration environment was absent; no production API or static Website update was made because the VPS remains memory-constrained.

- 2026-12-09 confirmation-resend privacy: SMTP failure for an eligible account now returns the same generic 202 as unknown/ineligible addresses; failed delivery rolls back the pending token update. ServerChecks, API Release build, Linux publish, and candidate integrity checks passed. End-to-end SMTP failure test infrastructure was unavailable; production and static Website remain unchanged.

- 2026-12-09 registration mail-failure privacy: first-registration confirmation failures now also return the same generic 202 as duplicate-email outcomes while rolling back the uncommitted account. ServerChecks guards registration and resend response behavior; Release build and the superseding paired server candidate passed. Production API was not restarted due to low VPS memory.

- 2026-12-09 production availability recheck: public homepage and Control Center remain HTTP 200, but `/releases`, health routes, and API catalog return 502. A read-only VPS check found about 68 MB available RAM, no swap, and a recent OOM-killed PostgreSQL worker. No additional SSH sessions, service restart, database operation, or API deployment was attempted under this pressure. See the platform-overhaul incident entry; restore only after a safe memory/recovery path is available.

- 2026-12-09 Desktop release-channel localization: Stable/Beta/Alpha now display in Russian while internal channel keys remain unchanged. Selection is restored after options are populated. Full Release build and all Desktop Smoke assertions passed; refreshed local paired candidates and verified bundle contents. Production package metadata remains unchanged.

- 2026-12-09 Desktop release downloads now require selected-channel equality and API plus Website agreement on channel, version, size, and SHA-256; regression checks pass. Full Release build passed (0 warnings/errors), Desktop Smoke passed, and the paired Website/server bundles verified (821 Desktop entries, 12 reconstructed Website chunks, 398 API + 74 Website files; no secrets/PDBs). New candidates remain local staging; public metadata unchanged. See docs/PLATFORM_OVERHAUL_0.5.0.md.

- 2026-12-09 Cross-suite checkpoint: Release build (0 warnings/errors), Desktop Smoke, all 27 Website checks, ServerChecks, isolated PostgreSQL/API integration (488 PASS assertions, exit 0), and Mailpit account/email/recovery flows passed. Integration fixtures were cleaned by the harness; production mail/data were not used. Broader visual/hardware/security recovery and owner acceptance gates remain open.

- 2026-12-09 Rebuilt the channel-matched-download release after commit a29001 to align embedded Desktop product provenance with source. New r2 Desktop/Website/server candidate manifests verify (821 Desktop entries, 12 chunks, 398 API + 74 Website files; no secrets/PDBs). Public Beta catalog unchanged.

- 2026-12-09 Second-display smoke: on DISPLAY2 (1920×1080), Gateway → Profile → Releases navigation and test-account sign-in/sign-out worked. The window was a historical FinalCheck binary (1.0.0), not candidate 0.5.0; its Releases view reported catalog unavailable although public /releases and /api/releases each returned HTTP 200. Track current-candidate re-test as open; no user data or admin settings were modified.

- 2026-12-09 Gate recheck: homepage, Releases, API health/catalog, and download manifest all returned HTTP 200; Alpha remains in the live Releases filter. .NET JSON deserialization confirms the API's two records and exact Beta 0.5.0 manifest match. Dependency audit found no vulnerable packages across all eight projects. Host has no TPM, so hardware-backed Device Trust acceptance remains open; current candidate remains staged.

- 2026-12-09 Release-catalog regression: Desktop Smoke now verifies `AccountClient.GetPublicReleasesAsync()` requests `https://astatradon.online/releases` and parses a representative Beta 0.5.0 record including size and SHA-256. Desktop Smoke passed. This does not substitute for visual testing of the current candidate; that gate remains open.

- 2026-12-09 DISPLAY2 signed-in acceptance follow-up: current portable 0.5.0 candidate successfully signed in the test account and displayed the API/Website-matched Beta package. Stable channel selection correctly disabled the Beta download; restored local channel to Stable. On a separate source build, Settings and read-only Admin Overview, user lookup, role catalog, moderation queue, and audit history loaded; signed out afterward. Off-screen menu automation was unreliable, while visible/maximized navigation worked. Login audit records remain by design. TPM-equipped validation, independent MFA key recovery, full non-admin/accessibility/DPI review, and owner acceptance remain open; no production release was published.

## Admin-route authorization audit regression · 2026-12-09

- Source-level review found the ServerChecks route scanner treated any later `Authorization` string in Program.cs as proof that the final admin endpoint had authentication. Tightened route-boundary extraction, added an explicit trailing-helper fixture, and now recognize only in-handler actor/token retrieval plus a concrete permission/owner check. The platform-settings path now correctly counts `ReadLockedActor` and its configured-Owner identity check.
- `dotnet run --project tests/AstatRadon.ServerChecks/AstatRadon.ServerChecks.csproj --configuration Release` passed all checks, including the complete admin-route inventory, role hierarchy/Owner protections, TOTP/Device Trust policy, and fail-closed endpoint checks. `git diff --check` passed.
- The audit did not find an API authorization bypass. This changes only regression coverage; no Website, API runtime, database, or production service was changed.

## 2026-12-09 continuation checkpoint

- Reduced the server public-intelligence response cache from 64 MiB total/4 MiB per entry to 16 MiB/2 MiB. Responses over 2 MiB still return but are not retained. Smoke tests assert these limits; full Release build, Desktop Smoke, ServerChecks, and isolated Community API/PostgreSQL/Mailpit integration passed in this source state.
- Refreshed and bundle-verified `artifacts/AstatRadon-Server-Release-0.5.0-db-pool-20261209r4-preparation.zip` (158,901,236 bytes, SHA-256 `9DB45E9C63D8910ECA26E5AB88D890DE56A125C8B1D3BE117ADCE0E44B2A9CE8`). API DLL SHA-256 `86E61F6420A6DC362CEA9C9D9133066E728665A71ECE40FDC282613016E39265`. The verifier confirmed 69 API files, 74 Website files, 821 Desktop entries, matching manifests/hashes, and no secret/PDB entries.
- Current public HTTPS checks returned 200 for `/`, `/control/`, `/health`, `/api/health`, and `/api/releases`. This supersedes the older same-day 502 observation. No production service or data changed. The refreshed API candidate remains un-deployed pending release safety gates.
- Fresh NuGet vulnerability scan reported no vulnerable packages in all eight solution projects.
- GitHub branch contains `629bba1` for the cache cap and `3f7b6ba` for evidence. Static Website source did not change in this API-only update, so no unrelated Website publication was made.
- Continue: second-display signed-in visual/accessibility/DPI acceptance (only if the intended 24-inch display can be positively identified), TPM-backed Device Trust on suitable hardware, independent MFA key recovery outside this Windows profile, production resource recheck after the scheduled VPS RAM change, then final owner acceptance.
## Achievement localization coverage · 2026-12-09

- Cross-checked the server achievement catalog against exact keys in the Russian localization dictionary: 64 extracted English title candidates were all present; none lacked a translation. The Website source dictionary and API-served dictionary have identical SHA-256 hashes, keeping public-profile and API presentation aligned.
- ServerChecks independently enforces at least 60 unique achievement definitions and validates required metadata. No source change was needed for this audit.
## Achievement catalog localization regression · 2026-12-09

- Extended ServerChecks to require a Russian Desktop title for every server-defined achievement. It passed and reported 64 unique definitions with metadata and 64 translated titles.
- Extended the Website localization test to derive all achievement titles from the server catalog and require a Russian Website label for each. The targeted test passed; all 28 Website regression checks passed afterward.
- This adds a cross-component regression guard; no API, Website, or Desktop runtime behavior changed. Website deployment was not needed.
## VPS capacity recheck and localization guard · 2026-12-09

- Read-only SSH used the previously verified host fingerprint and the existing user-provided key. Website, API, PostgreSQL, and Nginx services were active. The server has 843 MiB RAM total, only 28 MiB available, and no swap; root filesystem has 2.9 GiB free. This confirms that API deployment/restart is still unsafe despite current public health checks returning HTTP 200. No production service, file, or database was changed.
- Added regression checks requiring every server achievement title to exist in both the Desktop Russian label map and Website localization map. `AstatRadon.ServerChecks` passed and reported 64 unique achievements/64 Russian Desktop titles. All 28 Website checks passed, including all 64 Website title mappings.
- The 0.5.0 candidate's Gateway was visibly confirmed on the identified 24-inch `DISPLAY2` and showed the expected required sign-in screen. Further sign-in interaction was interrupted by the user's Escape key; this remains a partial visual acceptance result.
## Profile image pixel budget · 2026-12-09

- Reduced the accepted profile-image decode cap from 8,388,608 to 2,097,152 pixels while retaining the existing 4096-pixel per-side ceiling and PNG/JPEG/WebP support. A maximum-size 32-bit bitmap now requires about 8 MiB of raw pixel memory rather than about 32 MiB, before decoder overhead.
- `AstatRadon.ServerChecks` validates a real small PNG and verifies an over-budget 2048×1025 PNG header is rejected before decode. Full Release solution build passed with zero warnings/errors; ServerChecks passed; all 28 Website regressions passed; Linux x64 server publish and cross-bundle verification passed.
- Prepared `artifacts/AstatRadon-Server-Release-0.5.0-profile-image-budget-20261209r1-preparation.zip`: 158,902,407 bytes; SHA-256 `26CF11E1D915B660CB0D31D539CA813EE125BBE1B1E950C93CF5EE5ACFBB3C6D`. API DLL SHA-256 `C9E6090C35E84B2F58533A636CD7EE2967139D622B1DD4829058E493D7C715D3`. Cross-bundle verification confirmed 69 API files, 74 Website files, 821 Desktop entries, matching manifests, and no secret/PDB entries.
- Not deployed: the last read-only VPS check found 28 MiB available RAM and no swap despite active services and healthy public endpoints. No Website assets changed in this API-only update.

## Profile image HTTP regression · 2026-12-09

- Extended `scripts/Test-CommunityApi.ps1` with an HTTP-level authenticated profile upload using a 2048×1025 PNG header. The API returned HTTP 400 under the 2,097,152-pixel budget before image decoding.
- The complete isolated Community API/PostgreSQL/Mailpit integration suite passed: 491 assertions, including valid PNG/JPEG/WebP uploads, malformed-image rejection, over-dimension and over-pixel-budget rejection, and authentication/session controls. The dedicated local PostgreSQL instance was stopped cleanly after the run.
- The test changes and this evidence update do not change runtime binaries. Production remains untouched; VPS memory limits still block deployment. Website source did not change.

## Public release consistency recheck · 2026-12-09

- Read-only HTTPS checks returned HTTP 200 for `/`, `/control/`, `/health`, `/api/health`, `/api/releases`, and `/download/release.json`; API health reports `ready`.
- The live Beta 0.5.0 API catalog and Website manifest agree on the 149,011,451-byte archive and SHA-256 `DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669`. No production files or data were changed.
- The 0.5.0 overhaul remains active; TPM, independent MFA-key recovery, signed-in non-admin/accessibility/DPI acceptance, and the final paired-release gates remain open.

## Desktop test-account flow · 2026-12-09

- Signed into the current Desktop candidate with the user-provided test account. The Gateway reached the authenticated dashboard, loaded server-backed profile data, and showed the account role as Administrator. Opened the account menu, signed out, and verified the app returned to its login screen.
- No settings or user data were changed. This validates the authenticated path for this account, but it does not count as non-admin authorization/UI acceptance; that gate remains open.

## Desktop admin-navigation policy · 2026-12-09

- Centralized Desktop administrative navigation visibility around server-computed `AccountCapabilities`; each admin page maps to its specific grant, no profile/capabilities fail closed, and logout clears the capability snapshot.
- Added direct policy regression coverage for all seven admin pages, guest/missing-capability states, unrelated grants, and unknown routes. Full Release solution build passed with 0 warnings/errors; Desktop Smoke passed 107 checks.
- Refreshed and cross-verified local candidates: Desktop `artifacts/AstatRadon-0.5.0-admin-nav-20261209r1-win-x64.zip` (149,552,996 bytes; SHA-256 `50C5E6DF88D0C8BA7DD20A9223229F8F4362D77DBF85934B830EAB4C019B5AD6`); Website `artifacts/candidates/admin-nav-20261209r1/AstatRadon-Website-0.5.0-admin-nav-20261209r1-candidate.zip` (148,866,299 bytes; SHA-256 `0E74C98C393129DA79BCED9D31BE112F6EFBA5A9A090855B237A365416BF157A`); server preparation `artifacts/AstatRadon-Server-Release-0.5.0-admin-nav-20261209r1-preparation.zip` (158,878,097 bytes; SHA-256 `9728ADF6E7890E62379FAE3A83FA00B294A329AD2474C63362A7BD1FE8EC95D0`). Cross-bundle verification passed (821 Desktop entries, 12 exact Website chunks, 69 API files, 74 Website files; no secrets/PDBs).
- This candidate is not deployed. The Website source did not change; its candidate package only carries the matching Desktop archive. Non-admin visual acceptance and the existing hardware/recovery/final-owner gates remain open.

## Latest continuation · 2026-12-09

- Control Center Newsroom/Support data loaders now fail closed on missing/non-boolean capability grants, matching their navigation gates. All 28 Website and 8 Website-tool regression checks passed. Published static root `site-20261209-capability-fetch-r1` with a hash-verified root-only snapshot and rollback to `site-20261209-nexus-brand-r1`; live HTML/JS matched the candidate and homepage/health/API health/download manifest returned 200. API and database were not changed. GitHub synchronization is the current step.
- Availability follow-up after the static site publication: public `/health`, `/api/health`, and `/api/releases` later returned HTTP 502 while `/`, `/control/`, and the download manifest returned 200. Read-only SSH confirmed ~45 MiB available RAM, zero swap, and kernel OOM evidence for the API worker; Nginx/API/PostgreSQL report active. No API restart/change was made; wait for the planned VPS memory increase before API deployment.

### Control Center session expiry · 2026-12-09

- Implemented and deployed fail-closed session expiration in the Control Center. Concurrent refreshes share one request; invalid renewals clear protected UI, session tokens, credential fields, and stale account identity. Initial capability loading cannot reveal the shell after expiry.
- All 28 Website and 8 Website-tool checks passed, including runtime expiry and concurrent-refresh tests. Static assets were published with a hash-verified root-only snapshot and rollback. Homepage, Control Center, and cache-versioned assets return HTTP 200.
- API availability remains an open production issue: `/health` timed out and `/api/health` plus `/api/releases` returned HTTP 502; the VPS reported 22 MiB available RAM and no swap. No API restart or data change was performed. Continue the 0.5.0 work while keeping API deployments gated.

### Support attachment session path · 2026-12-09

- Closed a direct-fetch bypass that left the Control Center UI visible when a Support attachment request received 401. Binary downloads now use the shared authenticated response handler, which refreshes once and clears protected state if the renewed request remains unauthorized.
- All 28 Website and 8 Website-tool checks passed, including the attachment refresh-and-retry runtime test. Published `site-20261209-control-expiry-r2` with an exact six-file snapshot and rollback to r1; live HTML/JavaScript hashes match the staged assets.
- API availability remains an open issue; no API restart or data change was made while the VPS has low memory and no swap. Full 0.5.0 TPM, external MFA-key recovery, signed-in role/UI acceptance, and owner-approval gates are still open.

- Post-publication read-only check later found `/`, `/control/`, the versioned Control Center script, `/api/health`, `/api/releases`, and `/download/release.json` all returning 200. Beta 0.5.0 API catalog and Website manifest still agree at 149,011,451 bytes and SHA-256 `DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669`. Nginx/API/PostgreSQL are active; VPS available RAM was about 30 MiB with no swap. No service restart or release change was made.

- Refreshed the paired local 0.5.0 candidates after the Website fix: the Website archive contains 12 chunks reconstructing the exact Desktop archive; the server preparation verifies 69 API and 74 Website files with no secrets/PDBs. `Test-ReleaseBundle.ps1` passed. Candidate hashes and sizes are in `docs/PRODUCTION_RELEASE_0.5.0.md`; nothing was published to the public release catalog.

### Device Trust MFA enrollment · 2026-12-09

- Device Trust enrollment now requires a fresh TOTP or one-use recovery code when MFA is enabled. Replayed TOTP steps are rejected; factor consumption and device creation commit together; the input is bounded and enrollment is under the stricter auth limiter. Desktop prompts for the optional factor and the server conditionally requires it.
- Release build: 0 warnings/errors. ServerChecks and Desktop Smoke passed. Public API health returned `ready`. Community API/PostgreSQL integration was not run because `.tools/services` is absent in this checkout; endpoint-level fixture coverage remains open.
- Matching Desktop, Website, and Server candidates are recorded in `docs/PRODUCTION_RELEASE_0.5.0.md`. Bundle verification passed (821 Desktop entries, 12 exact Website chunks, 70 API files, 74 Website files, no secrets/PDBs). Public release remains gated.
- Visual sign-in did not close the UI gate: the old review instance ended in guest mode, and the freshly launched candidate window did not expose an accessibility tree. Continue with a verifiable signed-in non-admin review, keyboard/DPI checks, and all outstanding TPM/recovery gates.
- 2026-12-09 Desktop Identity UX follow-up: added an accessible loading state and stale-navigation response guard. Release build, Desktop Smoke, ServerChecks, all 27 canonical Website regressions, all 8 Website-tool checks, and bundle verification passed. Refreshed local Desktop/Website/server candidates are recorded in `docs/PRODUCTION_RELEASE_0.5.0.md`; public files and VPS remain unchanged. Authenticated visual confirmation remains open; remaining TPM, independent MFA-key recovery, non-admin/accessibility/DPI, capacity, and owner-acceptance gates still prevent full publication.
- 2026-12-09 Desktop Russian localization follow-up: centralized shell, navigation, context, language guidance, and Arsenal display labels in a Desktop resource file; localized breadcrumbs while preserving internal route/catalog keys. Release build and Desktop Smoke passed; ServerChecks, 28 Website regressions, 8 Website-tool checks, and bundle verifier passed during this cycle. Local matching Desktop/Website/server candidates r5 and hashes are recorded in `docs/PRODUCTION_RELEASE_0.5.0.md`. Visual spot check covered Gateway, guest Arsenal, and Overview on the secondary display; other pages and accessibility/DPI acceptance remain open. Public site/API/VPS were not changed while release and memory gates remain open.

## Продолжение визуальной проверки · 2026-12-09

- На локальном Desktop r5 дополнительно просмотрена «Карта разведданных»: интерфейс и предупреждения об отправке данных отображаются по-русски, в гостевом режиме видны 30 публичных записей CISA/NVD. Описания CVE показаны на языке исходного внешнего каталога; они не являются строками интерфейса.
- В этом запуске CUA не смогла выполнить клики по навигации: для окна на дополнительном дисплее не разрешилась геометрия координат. Tab не позволил подтвердить перемещение фокуса. Это ограничение средства управления; полный визуальный/клавиатурный обход всех страниц остаётся незавершённым.

- 2026-12-09 API memory-hardening update: removed unbounded IP/path partition limiter caches in favor of fixed arrays of 4,096 buckets; collisions share limits and fail stricter. Added tests for 100,000 distinct identities, route normalization, reset, and concurrency. Full Release build (0 warnings/errors), Desktop Smoke, ServerChecks, 28 Website tests, 8 Website-tool checks, and paired release-bundle verification passed. New local server candidate and exact hashes are documented in `docs/PRODUCTION_RELEASE_0.5.0.md`. Inspected the current guest map plus existing Arsenal and admin Identity windows across the available monitors. Public Website/API were not altered; deployment remains blocked by the latest VPS low-memory/OOM evidence.
- 2026-12-09 visual follow-up: verified navigation on current r5 guest window on the secondary display by opening Overview and Arsenal from a fresh screenshot; Russian labels, guest state, catalog, and DNS tool description rendered. The map screen was also observed. Three AstatRadon windows were inspected across monitors; older authenticated/Arsenal windows were not counted as current-build acceptance. Full route, accessibility, DPI, and non-admin role review remain open.
- 2026-12-09 full guest-route smoke on current r5: navigated Overview, Arsenal, Investigations, Intelligence Map, Nexus, Forum, News, Academy, Achievements, Profile, Plans, Support, Releases, GitHub, Roadmap, System Status, and Settings. Local pages loaded; shared/account pages correctly showed the sign-in gate. Map loaded 42 public CVE records and displayed its source/data-sharing notice. Releases showed the Beta package while Stable had no matching release and downloads remained disabled. System Status displayed an operational snapshot at 19:01. The GitHub page reports that its official URL is not configured in platform settings; this is a production metadata item, not an accepted candidate change. This was guest-mode route testing only; no forms, tools, or account data were changed. Authenticated non-admin, keyboard/screen-reader, and alternate-DPI acceptance remain open.
- 2026-12-09 Gateway visual check on the same candidate: opened the login screen and verified Russian sign-in labels, the API endpoint disclosure, and Device Trust/MFA explanation. Initial focus was on the email field. No credentials were entered and the authentication flow was not submitted; keyboard traversal beyond the initial focus remains unverified.
- 2026-12-09 Achievement API end-to-end verification: made the fixture runner accept an explicit PostgreSQL data-directory path so it can safely target the isolated test cluster outside this checkout. The API returned 64 unique catalog entries with hidden metadata masked; the authenticated fixture earned the expected course/CTF/profile awards, progress stayed bounded, and repeat reads did not change XP or award history. Cleanup left accounts, sessions, profiles, XP events, course completions, CTF completions, and achievement rows at zero. The test API stopped and the isolated PostgreSQL service was left running. No production service or data changed.

## Desktop Arsenal live DNS smoke · 2026-12-09

- On the current r5 guest build on DISPLAY2 (1920×1080), navigated Overview → Arsenal and verified the visible Russian catalog and tool descriptions. Entered the public test hostname `example.com` and ran the selected DNS tool through the shared API; the result returned two IPv4 answers (`104.20.23.154`, `172.66.147.243`). This confirms the end-to-end guest UI → API → DNS result path for a public hostname only. No account data, local investigation, or production configuration was changed.
- The execution control is below the result/source area and requires scrolling to reach; it was visible at the bottom of the page after scrolling. Wider accessibility, keyboard traversal, alternate DPI, authenticated non-admin UI, TPM hardware, independent MFA recovery, and owner release acceptance remain open.
- Compact-window spot check on DISPLAY2: restored the r5 Desktop to approximately 1420×753 and inspected the scrolled Arsenal result section. Text fields and result actions fit the available width without horizontal overflow; the long tool catalog remains vertically scrollable. Returned the window to maximized Overview. This is a window-size spot check only; alternate DPI and full responsive/accessibility acceptance remain open.
- Read-only live service recheck after the UI smoke: homepage, `/api/health`, `/api/releases`, and `/download/release.json` each returned HTTP 200. No production service, configuration, or data was changed.

## Read-only release and VPS recheck · 2026-12-09

- The targeted Website Control Center capability-gating regression passed. Newsroom, Academy, and Support visibility require literal server grants; no Website source change was needed.
- Public homepage, Control Center, API health, API release catalog, and download manifest all returned HTTP 200; API health reported `ready`. Beta 0.5.0 catalog and manifest agree on 149,011,451 bytes and SHA-256 `DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669`.
- Read-only VPS inspection found Nginx, API, and PostgreSQL active, 2.7 GB disk available, 162 MiB available RAM, and no swap. Do not restart or deploy the API until added capacity is verified and stable.
- The five previously approved `release-0.4.83-20261130{b,c,e,f,g}` staging directories are already absent. No deletion was needed and no other server files were changed.
- The current r5 review on DISPLAY2 rechecked Overview, Arsenal, Investigations, and Forum. A later multi-route automation call timed out; prior full guest-route smoke evidence remains in the checkpoint above, but this attempt adds no route acceptance. Keyboard/screen-reader, full DPI/resize, signed-in non-admin, TPM, independent MFA-key recovery, and owner release acceptance remain open.

- 2026-12-09 quality continuation: Release solution build passed with 0 warnings/errors; ServerChecks, Desktop Smoke, all 28 canonical Website and 8 Website-tool/Control Center regressions, release-bundle verifier, Startup Manifest, and third-party notice checks passed. NuGet's current vulnerability feed reported no known vulnerable packages across all eight projects. Both displays enumerate at 1920×1080, with DISPLAY2 to the right. Reviewed the three open Desktop windows; current-build UI acceptance remains limited to the already-recorded r5 checks, while the older UIReview Arsenal window's scrolling and lower actions were merely observed. The isolated Community API/PostgreSQL fixture is absent from this checkout, so integration was not rerun. No production or Website assets changed. See `docs/PLATFORM_OVERHAUL_0.5.0.md`.

- 2026-12-09 CI supply-chain hardening: pinned checkout v4.2.2, setup-dotnet v4.3.1, and setup-node v4.4.0 to their official repository commit SHAs; checkout no longer persists its token in the worktree. No Website assets or production components changed.

- 2026-12-09 Device Trust cleanup: current-device and global trust revocation now also clear the separately persisted Remember Me session. Added Desktop Smoke regression; Smoke passed; Release solution build passed with 0 warnings/errors; GitHub Actions run 48411470845 passed all nine steps. Refreshed paired Desktop/Website/server-preparation candidates and verified manifests/chunks; exact hashes and remaining VPS publication gate are in `docs/PLATFORM_OVERHAUL_0.5.0.md`. Fresh candidate visually reached Gateway on the secondary display and confirmed API connectivity. Authorized test-account login succeeded (Administrator role); sign-out returned to Gateway. No profile data changed or trusted device enrolled. Production site/API unchanged because memory preflight remains below threshold.

## Live website smoke and docs CI · 2026-12-10

- Public GET smoke: `/`, `/tools/`, `/intelligence/`, `/forum/`, `/academy/`, `/profile/`, `/achievements/`, `/workspace/`, `/roadmap/`, `/releases/`, `/status/`, `/support/`, and `/control/` all returned HTTP 200. `/api/health` and `/api/releases` also returned HTTP 200; health reports `ready` with build hash `DAE366F62AAC97D8A19398D46CFEA31DB07E0416F7BF38034E1389D141ADDD70`.
- Browser accessibility snapshot on the public homepage confirmed 0.5.0 Beta download metadata, all primary routes, and the notice that catalog/package are aligned.
- GitHub Actions Quality run `48443045643` for docs commit `9da9955e962d36de60d94e12d889fd6ff5271307` passed Release build, ServerChecks, Desktop Smoke, and Website/Control Center regressions.
- No production code, content, API, or database was changed in this check. Website remains live and aligned with its published 0.5.0 Beta package. Further paired publication is still held by the VPS memory preflight.

## Arsenal category layout · 2026-12-10

- DISPLAY1 and DISPLAY2 are both 1920×1080. The portable 0.5.0 candidate was reviewed on both screens: at 1783×950 and 1920×1040 the Russian «Программирование» category stays on one line. The category panel now enforces a 185 px minimum card width with 13 px labels. Guest mode was used; no credentials or account forms were submitted.
- Release solution build passed with 0 warnings/errors, and Desktop Smoke passed with the new layout regression. All 28 Website regression scripts passed against the refreshed candidate manifest. The paired bundle verifier passed: Desktop has 821 entries/37 NuGet packages; Website has 12 exact chunks matching the Desktop ZIP; server prep has 70 API and 74 Website files, `secretsIncluded=false`, and no PDB.
- New local paired candidate r1: Desktop 149,556,936 bytes, SHA-256 `58E6E50F2EE3DB67A768FD57E6B44FAFA2847DCA33D1EBD45CB7A7BCE3E0D925`; Website 148,869,385 bytes, SHA-256 `B607C12EA25A1F8638C8C4FA6C8E6CC00490C2D9447912709B45E2DD1BEC820A`; server preparation 158,927,975 bytes, SHA-256 `0C067CB7A6AA851C35D5D9FC4A31F3E0C9C6E75BDF483C114A46851D4E549880`.
- Public Website and API were not changed. The current live Website remains aligned with its published 0.5.0 Beta package; the new paired candidate is local until all acceptance gates and the VPS memory preflight permit publication.

## API authorization rerun · 2026-12-10

- `scripts/Test-CommunityApi.ps1` completed successfully against the existing loopback TestLab PostgreSQL cluster. It validated explicit authorization classification for all 67 API method/path routes and all 73 Community endpoints, plus all 43 administrative routes, 20 private account routes, delegated roles, MFA/TOTP/recovery-code replay, Device Trust, session revocation, and cross-account ownership.
- Nexus, Forum, Dispatch, Support, Academy/CTF, Rank/achievements, profile privacy/media, DNS/RDAP, password reset, and authentication throttling checks passed. Post-run checks found no generated test accounts or Dispatch posts; temporary API port 17052 was closed and the pre-existing PostgreSQL service remained running.
- API authorization matrix is verified. Broader Desktop/Website/migration/update/tool-flow audit remains open; TPM hardware execution, independent production MFA-key recovery, alternate DPI/screen-reader acceptance, VPS memory preflight, and owner release acceptance remain open.

## Read-only public release gate · 2026-12-10

- Added `scripts/Test-PublicSiteRelease.ps1` for the repeatable credential-free live preflight. It passed all 17 public route checks; the homepage, Control Center and health endpoints supplied HSTS, CSP and `nosniff`; `/health` and `/api/health` were `ready`.
- The live API Beta 0.5.0 catalog exactly matched the Website manifest: 149,011,451 bytes, SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`. No production state changed.
- Full-release gates remain open: non-admin UI acceptance, Narrator and full DPI review, TPM hardware, independent MFA key recovery, VPS capacity, and owner release acceptance. Do not publish the unreleased candidate until those gates close.

## Local regression and Gateway accessibility checkpoint · 2026-12-10

- Re-ran the complete Windows workflow locally on the current checkout: `AstatRadon.ServerChecks` passed, `AstatRadon.Smoke` passed, and all 36 Website/Control Center regression scripts passed.
- GitHub Actions for current PR #57 head `6ab4433a85437d74ea839474ddd6a8513166d362` completed all three Windows jobs successfully with zero annotations.
- Checked the newly packaged `--gateway-only` window using UI Automation. Email, password, TOTP/recovery fields, login/register/recovery actions, and the accessible `Статус ASTAT Gateway` status bar are present. The no-credential UI was visually checked on both active 1920×1080 monitors; its layout stayed centered. The temporary test window was closed.
- Live-region announcement through Narrator is still unverified. Full-size and alternate-DPI acceptance, ordinary non-admin UI acceptance, TPM hardware, independent MFA recovery, production memory gate, and owner release acceptance remain open. No account credentials or server requests were used in this latest Gateway check; production state was not changed.

## Production API outage diagnosis · 2026-12-10

- Fresh visual and HTTP checks: `/`, `/control/`, and `/download/release.json` return HTTP 200; `/health`, `/api/health`, `/api/releases`, and `/releases` return HTTP 502. The homepage disables the release download and labels dynamic news/roadmap unavailable.
- Fingerprint-pinned read-only VPS inspection found Nginx and PostgreSQL active, `astatradon-api.service` inactive, and a failed localhost health connection. The unit restart count is 51. Journal evidence shows the kernel OOM-killed the API at 06:42 UTC; systemd started it again and the process then received a clean stop. A nearby apt-driven systemd re-exec provides context, but the log does not establish that `OOMPolicy=stop` caused this separate stop.
- At 15:09 UTC the VPS had 863320 kB total RAM, 237010944 bytes MemAvailable, no swap, and about 3.04 GB free on `/`. A later snapshot was 258856 kB MemAvailable. Both remain below the 352 MiB deployment/restart gate; 5 GB of added RAM is not reflected in the host snapshot.
- No production files, services, database, or release metadata were changed by us during diagnosis; the OOM/systemd actions were automatic. Do not start/restart API until capacity is above the existing guard and stable; recovery and current public route status remain open.

## Homepage outage notice follow-up · 2026-12-10

- The published static homepage now retries the API health check every 30 seconds. Its warning clears automatically when the API reports `ready`, so an already-open page recovers without a manual reload.
- Website behavior checks pass for outage, periodic retry, recovery, ready, and degraded responses. Live browser inspection confirmed the r2 page and visible outage notice. Website remains available; `/api/health` is still HTTP 502 and the API remains stopped pending the 352 MiB memory gate.
- Candidate bundle: `artifacts/candidates/AstatRadon-Website-0.5.0-api-outage-banner-20261210r2-candidate.zip`, SHA-256 `A32DA0689B98219794F351C28898B7B2646D40652BFBF55E7CC230DBE6B17CFE`. Active site root: `/srv/astatradon/releases/site-20261210-api-outage-banner-r2/root`; rollback symlink points to r1.
- Refreshed and verified the paired local preparation set: Desktop 149,556,936 bytes (`58E6E50F2EE3DB67A768FD57E6B44FAFA2847DCA33D1EBD45CB7A7BCE3E0D925`); Website 148,869,801 bytes (`A32DA0689B98219794F351C28898B7B2646D40652BFBF55E7CC230DBE6B17CFE`); Server prep 158,930,466 bytes (`51488F165E4F34083640E640B9FC066601FCB806C05DCEEED9345466D1BAC39`). Bundle verification passed: 821 Desktop entries, 12 exact Website chunks, 70 API files, 74 Website files, `secretsIncluded=false`, and no PDB.
- After the r2 commit, all three GitHub Actions Quality runs (IDs `48583829246`, `48583843044`, `48583861150`) passed Release build, ServerChecks, Desktop Smoke, and Website/Control Center regressions. All 29 canonical Website scripts also passed locally.
- Launched the latest portable Desktop candidate in guest mode. At 1920×1080, ASTAT Gateway rendered normally and accurately reported platform unavailability while retaining local-tool availability. No credentials were submitted. The API remains HTTP 502; fingerprint-pinned host inspection reports 242 MiB available RAM and no swap, below the 352 MiB restart guard.
- The five previously approved `release-0.4.83-20261130{b,c,e,f,g}` staging directory names were not present in the inspected VPS paths (`/srv`, `/var/www`, `/opt`, `/tmp`, `/root`). No removal was performed; continue cleanup only if their exact current locations can be verified.

## Local release and display verification · 2026-12-10

- Rebuilt the full solution in Release: 0 warnings, 0 errors. `AstatRadon.ServerChecks`, `AstatRadon.Smoke`, and all 37 Website/Control Center regression scripts passed.
- Windows reports two active 1920×1080 displays. The portable Desktop Gateway was launched in guest mode and rendered at 1920×1080; it reported the API as unavailable. No credentials were entered. Website `/tools/` also rendered and its JSON formatter successfully processed a local test object with the API down. Direct access to Desktop local tools from its unauthenticated Gateway was not verified. The CUA accessibility snapshot became unavailable for this window, so Narrator acceptance remains open.
- The live in-app browser viewport override did not change its 1105×901 viewport; mobile-width visual acceptance could not be completed through that surface. The automated narrow-layout regressions passed. Full resize and alternate-DPI acceptance remains open.
- Fresh public HTTPS checks: `/` and `/releases/` returned 200; `/health` and `/api/health` returned 502. No production service, release, or data was changed. API restart remains gated on a fresh host memory preflight above 352 MiB.

- 2026-12-10 VPS read-only follow-up: pinned SSH fingerprint confirmed; MemAvailable 215372 kB (~210 MiB), no swap, root filesystem has 3036397568 bytes free. Nginx and PostgreSQL are active; astatradon-api is inactive (NRestarts=51), and localhost port 7043 refuses connections. Public / returns 200 while /health and /api/health return 502. The 352 MiB capacity guard remains unmet; no restart, service, database, or file changes were made.

- A follow-up live accessibility check verified the production outage banner exposes `role=status` and `aria-live=polite`, provides the System Status link, and keeps the release ZIP download disabled while the API is unavailable. Gateway reports the outage on its sign-in screen; Desktop local-tool access from that unauthenticated state remains unverified. No credentials were entered. Narrator speech and signed-in Member review remain open.
- Read-only TPM preflight reports no TPM present on this workstation; TPM-backed runtime acceptance requires a TPM-equipped test host.
- Both push-triggered Quality checks for the synchronized branch commit `8d20624ed694f205d8e35806ef504fd297f39f3e` passed Release build, ServerChecks, Desktop Smoke, and Website/Control Center regressions.

## Повторный локальный прогон 0.5.0 · 2026-12-10

- На исходном коммите `3093c08f7d0ede0dd888d7357f65bee8d77ca394` завершён полный `Test-CommunityApi.ps1` против отдельной копии PostgreSQL на `A:`. Все 494 проверки прошли; ошибок и деградированных внешних ответов в журнале нет. Матрица участника подтвердила 403 на все 16 административных GET и 27 административных изменений; проверены MFA, Device Trust, сессии, владение данными, Nexus, Forum, Support, Academy, ограничения запросов и прочие API-контракты.
- `AstatRadon.ServerChecks`, `AstatRadon.Smoke` и все 37 регрессионных сценариев Website/Control Center завершились с кодом 0. Результаты сценариев сохранены на `A:\AstatRadon-TestLab\member-ui-qa-20261210-suite.log`.
- Тестовый API остановлен сценарием проверки; отдельный PostgreSQL-клон после проверки штатно остановлен. Клон и исходный QA-набор оставлены на `A:` для сохранения тестовых данных. Рабочая копия, публичная база и продакшен не менялись.
- Результат закрывает повторный автоматизированный API/security/regression прогон; он не заменяет визуальный вход в текущую сборку под ролью Member. Остаются открытыми signed-in UI/клавиатура и Narrator, физический тест TPM, независимое восстановление MFA-ключа, capacity gate VPS (352 MiB), развёртывание API и финальное принятие релиза.

## VPS capacity recheck after planned memory-upgrade date · 2026-12-10 15:49 UTC

- Fingerprint-pinned read-only SSH still reports `MemAvailable=206140 kB` (~201 MiB), no swap, ~2.83 GiB free disk, Nginx/PostgreSQL active, API inactive (`NRestarts=51`), and no listener on port 7043. The planned 5 GB memory increase is not reflected in the host snapshot.
- Fresh public GETs: homepage 200; `/api/health` and `/health` 502. Website remains available while dynamic server-backed features are unavailable.
- The 352 MiB memory guard remains unmet. No API restart, deploy, service, production file, database, or release metadata change was made.

## Детализация OOM на VPS · 2026-12-10 16:00 UTC

- Новое read-only чтение kernel/systemd journal: в 06:42 UTC `unattended-upgr` запустил global OOM killer; ядро завершило `AstatRadon.Server` с RSS около 95 MiB и shared memory около 34 MiB. В журнале systemd для той 12-часовой сессии указан peak 174.1 MiB.
- Unit ограничен `MemoryMax=314572800` байт (300 MiB), `Restart=on-failure`, эффективный `OOMPolicy=stop`; swap отсутствует. API ниже unit memory cap, но был выбран глобальным OOM на 843 MiB хосте. После OOM systemd автоматически перезапустил API; новый процесс завершился чисто в 06:42:46 UTC. Журнал не доказывает, что эту отдельную остановку вызвал `OOMPolicy`.
- В 06:43:01 systemd выполнил re-exec после запроса от `apt-daily-upgrade.service`; рядом перезапустились несколько системных служб. Это связывает остановку по времени с обновлением, но точный инициатор остановки API в 06:42:46 не записан. Текущий 502 вызван недоступностью API; исходный OOM произошёл из-за нехватки общей памяти хоста, а не подтверждённого превышения лимита API. Unit, хост или API нами не менялись; запуск остаётся закрыт до увеличения и повторной проверки памяти.

## Progress update · 2026-12-10

- Latest GitHub Actions Quality checks (run 126, commit `80baea792d29210ee9234b4954e82f73a107db68`) passed.
- Fresh public status-page review at 17:24 UTC confirmed the website and release manifest are available, while API-backed service status remains unavailable/unknown. VPS memory remains below the 352 MiB guard, so API recovery and production release remain gated.
- Open acceptance gates: signed-in Member review and assistive-technology/alternate-DPI checks, TPM runtime on suitable hardware, independent MFA recovery, VPS capacity recovery, and owner release acceptance.

## Desktop QA and VPS recheck · 2026-12-10

- Tested the isolated Desktop QA build across the available displays, including a maximized 1920×1040 view. Gateway Login, Registration, and Recovery modes showed the expected fields and controls. No account credentials were entered and no form was submitted.
- Keyboard focus was independently checked with Windows UI Automation: the focused control matched the visible selection when moving from the mode selector to the email field. The `sky` accessibility snapshot reported a stale focus target in this check; Narrator speech and full assistive-technology acceptance remain unverified.
- Read-only VPS recheck at 18:58 UTC: API, Nginx, and PostgreSQL active; API restart count 0; 181 MiB available RAM, no swap, and 2.6 GiB free disk. Public `/health`, `/api/health`, and `/status/` returned HTTP 200. No API restart/deploy was performed because available memory remains below the 352 MiB guard.
- Local Release build completed with 0 warnings and 0 errors; ServerChecks, Desktop Smoke, and all 38 Website/Control Center regression scripts passed. NuGet vulnerability scan found no vulnerable packages in the eight solution projects. GitHub Quality run 136 passed for commit `91a010ca8b4233c438eb3912547f2963aff4abfa`.

## Второй дисплей и VPS · 2026-12-10

- Публичный System Status осмотрен в Chrome на втором дисплее при ширине окна 931 px и высоте 1013 px: навигация, заголовок, семь карточек состояния и история не обрезаны по горизонтали. UI Automation показывает именованные карточки и отдельные элементы списка с датой, статусом и числом сохранённых проверок.
- Страница показывала актуальную проверку 19:44 по Europe/Budapest: сайт, API, аутентификация, сообщество, база данных, почта и загрузки отвечают. Read-only HTTPS GET главной страницы, `/health`, `/api/health` и `/status/` вернул HTTP 200.
- Fingerprint-pinned read-only VPS check в 19:12 UTC: 843 MiB RAM всего, 181 MiB доступно, swap нет, на `/` свободно 2.54 GiB; API/Nginx/PostgreSQL активны, API restart count 0, MemoryCurrent около 138 MiB. Порт 7043 слушается только на loopback. Увеличения RAM на хосте пока нет; порог 352 MiB не достигнут, API не перезапускался и не развёртывался.

## Локальный API и тестовый вход · 2026-12-10

- Повторно собран сервер Release и пройден полный `Test-CommunityApi.ps1` на отдельной копии PostgreSQL с loopback-портами 55433/17053: код 0, 494 PASS, 0 FAIL/ERROR. Оба тестовых процесса штатно остановлены; отчёт оставлен в `A:\AstatRadon-TestLab\api-current-head-qa-20261210-r3.log`, копия БД сохранена. Production API и рабочие данные не менялись.
- В Desktop QA выполнен вход и выход с предоставленной тестовой учётной записью. Вход успешен, сервер вернул роль Administrator. Сессию закрыл; проверка Member UI остаётся открытой, так как эта учётная запись не является Member.
- На странице публичного System Status в Chrome все семь компонентов отображались как работающие. В Desktop QA после Tab визуальная рамка переместилась с email на следующее поле, но accessibility snapshot продолжил сообщать email как сфокусированный элемент. Screen-reader проверка остаётся открытой; никаких административных действий не выполнялось.
- VPS не перезапускался и не обновлялся; прошлый read-only замер давал около 181 MiB доступной памяти, ниже 352 MiB guard. TPM, независимое восстановление MFA-ключа, Member UI, полная доступность и release-acceptance остаются открытыми.

## Повторная проверка сайта и экранов · 2026-12-10 19:47 CET

- Credential-free `scripts/Test-PublicSiteRelease.ps1`: все 17 публичных маршрутов вернули HTTP 200; `/health` и `/api/health` сообщили `ready`. Размер пакета Beta 0.5.0 и SHA-256 в API и Website manifest совпали (`149011451` байт; `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`). Проверка только читала публичные данные.
- Визуально на доступных экранах проверены Gateway и публичный сайт. Главная страница осмотрена в оконном представлении примерно 931×1013 и на полном экране 1920×1040; основная навигация и первый экран не обрезаны. Переход в `/workspace/` корректно показал форму входа, а UI Automation обнаружила подписанные поля электронной почты, пароля и кода TOTP/восстановления, кнопку входа и ссылку возврата на сайт. Вход не выполнялся.
- Это подтверждает доступность публичного сайта и health endpoints на время проверки, но не закрывает релизные ворота по обычному Member UI, Narrator/полной доступности, TPM, независимому восстановлению MFA, ёмкости VPS и приёмке владельца. Сайт и API не перезапускались и не публиковались.

## Проверка двух мониторов и фактического клавиатурного фокуса · 2026-12-10 19:51 CET

- Подтверждена конфигурация Windows: DISPLAY1 и DISPLAY2 — по 1920×1080. Тестовый Desktop Gateway переведён на DISPLAY2; Chrome с публичной страницей `/workspace/` оставлен на DISPLAY1. На обоих экранах формы и основной контент помещаются в окне.
- В тестовом Gateway клавиша Tab после клика в поле электронной почты перевела видимую рамку фокуса на поле пароля. Системный UI Automation для PID 8664 независимо подтвердил `Электронная почта: HasKeyboardFocus=False`, `Пароль: HasKeyboardFocus=True`. Snapshot инструмента `sky` ошибочно оставил в отчёте старое поле email; это расхождение средства захвата, а не фактического системного фокуса. Речь Narrator по-прежнему не проверена.
- GitHub Actions Quality checks run 140 для коммита `8893085f958641998d02b6294d0ccb7768154ca0` завершился успешно: Release build, ServerChecks, Desktop Smoke и Website/Control Center regressions.

## Проверка TPM и CI · 2026-12-10 19:55 CET

- GitHub Actions Quality checks run 141 для коммита `4536fddb9eb144ea37655628a237b31b5bdbb451` завершился успешно: Release build, ServerChecks, Desktop Smoke и Website/Control Center regressions.
- Локальная read-only проверка `Get-Tpm` сообщает `TpmPresent=False`, `TpmReady=False`. На этом компьютере нельзя выполнить требуемое подтверждение TPM/Hardware-backed key runtime; для этого нужен совместимый тестовый компьютер или корректно настроенная виртуальная TPM.
- Публичные маршруты и сайт проверены на обоих дисплеях, но Member UI ожидает отдельную обычную тестовую роль: имеющийся тестовый аккаунт — Admin. Narrator, независимое восстановление MFA, порог памяти VPS и итоговая приёмка релиза остаются открытыми.

## Клавиатурный проход по веб-форме · 2026-12-10 19:57 CET

- На DISPLAY1 проверен Tab-порядок формы `/workspace/`: электронная почта → пароль → код TOTP/восстановления → кнопка «Войти». На каждом шаге видимая рамка и Windows UI Automation `HasKeyboardFocus` совпадали; имена полей и кнопки доступны в UIA-дереве.
- Инструментальный снимок `sky` всё время ошибочно сообщал адресную строку Chrome как focused element, хотя системная UIA и экран подтверждали реальный фокус страницы. Форма оставлена пустой, запрос входа не отправлялся. Narrator speech остаётся не проверенным.

## Два дисплея и версия Desktop QA · 2026-12-10

- Для проверки использованы оба дисплея 1920×1080: Desktop Gateway на DISPLAY2, Chrome на DISPLAY1. Вход тестовым аккаунтом вернул роль Administrator, выход закрыл сессию. Desktop System Health показал доступность всех семи компонентов. Публичный сайт и health-маршруты отвечали.
- Обнаружено, что прямая Desktop QA-сборка без release-параметров показывала стандартную .NET-версию `1.0.0`, хотя опубликованный архив 0.5.0 был корректно помечен `0.5.0.0`. Задана версия проекта `0.5.0` и добавлена smoke-регрессия; явная передача версии при сборке релиза сохранена.
- Проверка: Desktop Release собран без предупреждений и ошибок, версия сборки `0.5.0.0`; полный Desktop Smoke прошёл, включая новую проверку. Production-сервисы и данные не менялись. Главный сайт уже показывает `0.5.0 Beta`, поэтому отдельная правка его содержимого для этой локальной метаинформации не нужна.

## Исправление ошибок инструментов Arsenal · 2026-12-10

- В свежей Desktop QA-сборке обнаружены две проблемы интерфейса: при ошибке парсера показывались необработанные английские технические сведения, а предыдущий результат мог оставаться видимым во время нового запуска или после его ошибки. Теперь результат очищается перед каждым запуском; ошибки JSON/XML, локальных файлов, формата и сети отображаются кратко по-русски без внутренних деталей исключения.
- Desktop Smoke прошёл с новыми регрессиями для русских сообщений и очистки старого результата. Release-сборка Desktop успешна без предупреждений и ошибок. Новый пакет был открыт в гостевом режиме Windows: форматирование JSON прошло, а невалидный повторный запуск очистил предыдущий вывод и показал ожидаемую русскую подсказку.
- Созданы парные локальные кандидаты: Desktop `artifacts/AstatRadon-0.5.0-tool-errors-20261210r1.zip` (149 558 367 байт; SHA-256 `d630a5e27308abb1971111701cce09ff685724b7dbd0ef2f4d9c592bbc58e0e5`), Website `artifacts/candidates/AstatRadon-Website-0.5.0-tool-errors-20261210r1-candidate.zip` (SHA-256 `21AEFAACDBCC72DE9EF5FAEB4D395E2909935D775EECFA2EAC9D54BAF1167637`), server preparation `artifacts/AstatRadon-Server-Release-0.5.0-tool-errors-20261210r1-preparation.zip` (SHA-256 `BBE6C33AE0113748DE773654DE732D17BC8FB677B971BE83555C37644D9BE683`). Проверка комплекта прошла: 821 запись Desktop, 398 API-файлов, 74 Website-файла; манифесты совпадают, секретов и PDB нет.
- Это только локальная парная подготовка. Исходники Website и поведение API не менялись; production-сайт/API, каталог релизов, база и данные аккаунтов не изменялись.

## 2026-12-10 · Arsenal responsive layout

- Исправлено переполнение Arsenal на узком окне: карточки используют адаптивные колонки, текст переносится, кнопки не выходят за границы. Website CSS и копия API идентичны; cache key обновлён.
- Проверки: 40 Website/Control Center regression scripts, Release build, ServerChecks, Desktop Smoke, публичный read-only preflight и `git diff --check` прошли. Визуально проверены 1920×1080 и 501 px, горизонтальной прокрутки нет. Сейчас доступен только один физический монитор.
- Подготовлен Website ZIP-кандидат r1 SHA-256 `748822F45075298B5709CC233158DCAF2494404100FE77309DD23C470F940A54`; его статическая публикация выполнена с backup и rollback-ссылкой. API не перезапускался.

## 2026-12-11 · Arsenal shell overflow follow-up

- Уже после публикации первого варианта browser viewport 501 px показал, что оболочка сохраняет ширину 557 px из-за min-content grid track. Исправление карточек само по себе этого не ловило.
- Заменил mobile track на `minmax(0,1fr)`, ограничил sidebar/navigation, обновил cache key и regression assertion. Website и API-served CSS идентичны; кандидат r2 SHA-256 `000529802C56BD8398B30F77039D4514B3B92EAAB1B1C486FEB27C9AF990E231`.
- r2 опубликован после зелёных CI run 168–170. Live viewport проверки на 320, 375, 501, 768, 800, 801 и 1280 px подтвердили отсутствие горизонтального overflow, одну колонку до 801 px, две при 1280 px и кнопки внутри карточек. Предыдущий r1 сохранён для отката, резервная копия и манифест проверены, тестовая сессия завершена. 19 публичных preflight-проверок прошли, Nginx и API здоровы, API restart count 0; каталог и пользовательские данные не менялись.

## Проверка двух дисплеев и CI · 2026-12-11

- Windows перечисляет два дисплея: DISPLAY1 и DISPLAY2, оба 1920×1080. Скриншот тестового окна AstatRadon Desktop захвачен на DISPLAY2 (рабочий прямоугольник экрана начинается с X=1920); отдельно проверено окно на DISPLAY1. Предыдущая запись «второго физического монитора нет» была снимком иной сессии и больше не описывает текущую конфигурацию.
- На DISPLAY2 видны Arsenal, карточки локальных инструментов и корректная строка состояния «Требуется вход»; локальный анализёр остаётся доступен без авторизованной серверной сессии. На DISPLAY1 присутствовали Gateway и форма авторизации; никаких данных входа не вводилось и запрос не отправлялся. Неразрешённые проверки Narrator и не-admin аккаунта остаются открытыми.
- GitHub Actions Quality checks run 171 для `f269143b28fe19956755049d1cafb5ba7d97c759` завершился успешно: Release build, ServerChecks, Desktop Smoke и Website/Control Center regressions.
- Этот этап изменил только документацию. Сайт уже содержит актуальную сборку Arsenal wrap r2; никаких дополнительных production-файлов, сервисов, базы данных, аккаунтов или release manifest не меняли.

## Проверка изменения размера окна · 2026-12-11

- На DISPLAY2 инициирована проверка Desktop window-resize через системное меню окна. В момент проверки приложение отображало локальные Arsenal-карточки и строку «Требуется вход».
- Вызов захвата после клавиатурного изменения размера завис; компьютерный помощник сообщил, что уже выполняется активный запрос. Повторный захват и безопасное восстановление окна через этот помощник недоступны, поэтому результат responsive-проверки окна не засчитывается. Никаких дополнительных действий с приложением или production не выполнялось.
- GitHub Actions Quality checks run 172 для `7a68e796346c837323d54ecf34d692b4a656e744` прошёл Release build, ServerChecks, Desktop Smoke и Website/Control Center regressions. Код приложения не изменялся.

## Повторный аудит NuGet · 2026-12-11

- Выполнена проверка `dotnet list AstatRadon.sln package --vulnerable --include-transitive` с источником advisory `https://api.nuget.org/v3/index.json`.
- Во всех восьми проектах решения (`Core`, `Application`, `Infrastructure`, `Desktop`, `Server`, `ServerChecks`, `Smoke`, `Startup`) уязвимых прямых и транзитивных пакетов не обнаружено. Это снимок advisory на момент проверки, не гарантия отсутствия будущих уязвимостей.
- Рабочие файлы пользователя в recovery/ не менялись; проверка приложения и production не выполняла.

## API profile visibility hardening · 2026-12-11

- Added a bounded allowlist for the public profile visibility map; unknown fields are rejected before database persistence.
- Release build and all local ServerChecks, Desktop Smoke, Website regression scripts, PowerShell parsing, and isolated Community API integration checks passed. The integration case confirmed HTTP 400 for an unknown key while preserving existing featured badges and public links. Temporary test API/PostgreSQL services were stopped.
- No production API or static site deployment was performed. Static Website content was unchanged, and the VPS API restart remains gated by available memory.

## Проверка тестового входа и двух дисплеев · 2026-12-11

- Вход на основной сайт тестовой записью прошёл; интерфейс показывает роль Admin. Административные операции не выполнялись. Выход подтвердил отзыв серверной сессии; пароль очищен из формы.
- На узком окне Chrome около 500 px в Nexus наблюдалась горизонтальная прокрутка всей страницы; в полноэкранном режиме 1920 px она исчезла. Эмулятор viewport не применил заданную ширину, поэтому первопричина пока не подтверждена и исправление не сделано.
- На втором дисплее Desktop проверены гостевой Arsenal, локальный JSON-форматтер и отсутствие авторизованной сессии. Дополнительный CSS сайт не требовал; production API по-прежнему защищён порогом памяти VPS.

## Продолжение overhaul: Nexus и двух дисплеев · 2026-12-11

- Исправлено реальное горизонтальное переполнение Nexus на мобильной ширине. Фикс опубликован в immutable Website release `site-20261211-nexus-mobile-r1`, проверен на узком окне Chrome: viewport/client/document = 500/500/500 px. Сайт доступен; rollback и root-only snapshot описаны в `docs/SITE_DEPLOYMENT.md`.
- GitHub branch `codex/astatradon-investigations-layout-20261204` обновлена commit `f068246a1356413c259b16ffda0533de81366b48`. Quality checks run 177 запущен; дождаться результата.
- Проверки этого этапа: Release build (0 warnings/errors), ServerChecks, Desktop Smoke, все 32 Website-регрессии, изолированная Community API/PostgreSQL интеграция на QA-копии, все 17 публичных маршрутов и production catalog/manifest alignment. API не перезапускался, `NRestarts=0`; память VPS 179,328 kB ниже порога 352 MiB, поэтому API release/restart не выполнять.
- На DISPLAY2 видны гостевой Desktop Arsenal и результат локального JSON форматирования. Попытка повторить изменение размера не дала подтверждённого изменения габаритов; resize acceptance остаётся открытой. На DISPLAY1 выполнена проверка браузерного Nexus при 500 px. Тестовая учётная запись не входила в Desktop; production data не менялись.
- Следующие доступные пункты после run 177: отдельный доступностный проход с подтверждённой речью Narrator; повторная проверка изменения размера окна после таймаута управления экраном; TPM runtime на TPM-ready Windows; независимое восстановление production MFA encryption key; дождаться минимум 352 MiB доступной RAM до любого API deployment/restart; paired-release и финальная owner acceptance.
- Run 177 завершился успешно: Release build, ServerChecks, Desktop Smoke и Website/Control Center regressions прошли.
- Member-role UI gate закрыт: отдельная тестовая запись прошла Desktop sign-in и проверку ограниченной навигации на изолированных локальных API/PostgreSQL 2026-12-10; временная запись и локальная сессия удалены. Подробности — `docs/QA_0.5.0_2026-12-09.md`, «Member-role Desktop acceptance · 2026-12-10».
- Два дисплея 1920×1080 задействованы; Nexus mobile CSS уже опубликован. Текущая проверенная VPS-память — 179,328 kB, ниже порога 352 MiB; API не перезапускать и не развёртывать.

- 2026-12-11 01:03 UTC verification refresh: Release build passed with 0 warnings/errors; ServerChecks, Desktop Smoke, all 32 Website regressions, and all 8 Arsenal tool regressions passed. The read-only public preflight passed all 13 routes, both ready health endpoints, and matching Beta 0.5.0 API/Website manifests (149,011,451 bytes; SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`). Evidence is recorded in `docs/QA_0.5.0_2026-12-09.md`; production was not changed. Remaining external acceptance gates are still open.

- 2026-12-11 01:09 UTC release preflight refresh: the selected Desktop/Website/server candidate passed `tests/Test-ReleaseBundle.ps1`; startup-manifest and third-party-license tests passed; GitHub Actions run 184 succeeded. The pinned read-only VPS sample showed 153,012 kB available (~149 MiB), no swap, and all services active; the five owner-approved staging paths were already absent. No production changes were made. See `docs/QA_0.5.0_2026-12-09.md` for exact archive and manifest evidence.

- 2026-12-11 01:13 UTC: NuGet vulnerability scan found no vulnerable direct or transitive packages across all eight solution projects. GitHub Actions run 185 passed all quality jobs for the preceding QA update. See `docs/QA_0.5.0_2026-12-09.md`.

- 2026-12-11 01:17 UTC: public availability preflight passed all 13 Website routes, both ready health endpoints, and matching published API/Website Beta 0.5.0 metadata. The fingerprint-pinned VPS sample shows 186,420 kB available (~182 MiB), below the 352 MiB restart/deployment guard; all services are active and API restart count is 0. No production changes were made. See `docs/QA_0.5.0_2026-12-09.md`.

- 2026-12-11 01:31 UTC: repeated public preflight passed; API and Website release metadata still match. Fingerprint-pinned VPS follow-up showed 196,001,792 bytes available (~196 MiB), no swap, 2,424,709,120 bytes free on `/`, and all services active with API restart count 0. Removed inspected, unused project artifacts older than two days from `/tmp` only; preserved the latest staging assets and all release, rollback, backup, log, API, database, and website data. This reclaimed about 45 MiB; available RAM remains below the 352 MiB guard. Targeted review found no unguarded candidate among 43 administrative API routes. Two 1920×1080 displays are present, but UI capture is currently bound to the user's active game, so no visual acceptance was claimed. See `docs/QA_0.5.0_2026-12-09.md`.

## Verification continuation · 2026-12-11 01:37 UTC

- Quality run 188 for the current overhaul commit passed Release build, ServerChecks, Desktop Smoke, and Website/Control Center regressions.
- Two displays are attached. A Desktop resize attempt was interrupted by physical Escape before any changed window dimensions could be confirmed. This is not a passing resize check; Narrator speech and the resize acceptance gate remain open.
- Targeted Workspace catalog review confirmed that a tool lacking an action handler is marked unavailable and disabled. No source or production change was made.

## Production availability and memory recheck · 2026-12-11 01:39 UTC

- The read-only public preflight passed all 13 Website routes, both health routes (`ready`), API releases, and the download manifest. Website/API Beta 0.5.0 metadata still agrees on 149,011,451 bytes and SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`.
- VPS currently has 204,872 kB (~200 MiB) available, no swap, and about 2.26 GiB free on `/`; API/Nginx/PostgreSQL are active and API restart count is 0. The expected memory increase is not reflected yet. API restart/deployment remains gated below 352 MiB.

## Progress update · 2026-12-11

- Separated Workspace Research Notes from Case Manager local storage, preserving existing cases; added runtime regression and refreshed the Website/API Workspace cache key.
- All 40 Website/Control Center regressions passed. GitHub Actions Quality run 191 passed Release build, ServerChecks, Desktop Smoke, and Website/Control Center regressions. Code commit `ddc80fb8c11230d39660aa862b0cdc1f73e368c2` is pushed.
- Published a static-only Website root with a verified root backup and rollback target. Live hashes match candidates; public routes and health/catalog/manifest checks passed. API/database/account/release metadata were untouched. VPS RAM remains below the 352 MiB API restart/deployment guard.
- The broad overhaul remains in progress: Narrator speech confirmation, TPM-backed runtime, independent MFA recovery, sufficient VPS RAM before API deployment/restart, and final owner acceptance remain open. Desktop resize was subsequently verified on DISPLAY2 at 1100×780 and 1700×900.

## Fresh verification · 2026-12-11 02:05 UTC

- Public release preflight passed all 17 Website, health, API catalog, and download-manifest endpoints; health was `ready` and published Beta 0.5.0 metadata stayed aligned.
- `Get-Tpm` reports `TpmPresent=False` on this host; TPM-backed runtime testing needs another TPM-equipped Windows system.
- GitHub Actions Quality run 192 for the prior documentation update was still in progress at this timestamp. No production service or data changed.

## Local and CI verification · 2026-12-11

- Release build succeeded with 0 warnings/errors in an isolated output directory while leaving the active Desktop process running. ServerChecks (51), Desktop Smoke (123), 32 Website regressions, and 8 Website-tool regressions all passed.
- Public read-only preflight passed all 17 routes; health was `ready` and published Beta 0.5.0 metadata stayed aligned.
- GitHub Actions Quality runs 192 and 193 passed. This Windows host has no TPM, so hardware-backed Device Trust acceptance remains open. Production was not changed.

## Continuation · 2026-12-11 · Gateway and release gates

- Fixed Gateway scroll restoration on page/mode changes; Release build had 0 warnings/errors, Desktop Smoke passed 124 checks, and GitHub Quality run 195 passed. Public Website preflight passed all 17 routes and matching Beta package metadata. Commits `57ed7e4` and `08ddfab` are on the working branch; run 197 passed.
- Read-only capture of the still-running pre-fix process reproduced Gateway at 100.66 DIP with its logo clipped. The patched process has not been visually confirmed; the active War Thunder window was left undisturbed. Both 1920×1080 displays are detected and AstatRadon responds on DISPLAY2.
- TPM is absent and Narrator is not running on this host. Fingerprint-pinned VPS check: ~202.6 MiB available RAM, no swap, API/Nginx/PostgreSQL active, API restart count 0; below the 352 MiB deployment/restart guard. No production writes, deletions, or restarts were performed.
- Next: safely launch and visually verify the patched Gateway on DISPLAY2 when the game is no longer active; then continue the source authorization audit. Keep TPM, independent MFA key recovery, VPS capacity, and owner-acceptance gates open.

## Candidate packaging and visual check · 2026-12-11

- Added an isolated build-output option to portable packaging after the existing Desktop process locked the shared build files. Added a smoke assertion for its containment guard and made Smoke resolve the repository root for isolated test outputs.
- The isolated Smoke build passed with 0 warnings/errors and 125 checks. The cross-archive verifier confirmed the Desktop, 12-chunk Website and server-preparation manifests match; server prep has no PDB or secrets. Candidate hashes and evidence are recorded in `docs/QA_0.5.0_2026-12-09.md`.
- Launched the packaged candidate on DISPLAY1 (1920×1080): Gateway loaded, showed the complete logo, and confirmed the platform connection. The second display visual pass remains open. The interrupted attempt did not submit the form; a follow-up read-only check found the email field empty.
- The local candidate is unpublished. CI run 198 passed on the prior commit; these packaging/test harness changes still need a push and new CI run. Production Website/API/database/account/release metadata remain unchanged.

## Arsenal screen-reader names · 2026-12-11

- Исправлено отсутствие доступного имени у фильтра Arsenal: UI Automation теперь объявляет «Фильтр отображения инструментов»; категории и выбранный инструмент также получили локализованные имена.
- Добавлена Smoke-регрессия. Изолированная Release-сборка прошла без предупреждений/ошибок; Desktop Smoke и ServerChecks завершились с кодом 0. Живое дерево UI Automation тестового окна подтвердило имя фильтра. Проверка реального озвучивания Narrator не подтверждена.
- Публичные 17 URL и оба health endpoint ранее прошли preflight. Изменения касаются только Desktop; production-сайт/API не изменялись. Открыты обязательные TPM/MFA/VPS/приёмочные gates.

## Desktop session-vault cleanup · 2026-12-11

- Исправлено хранилище запоминаемой сессии: выход удаляет основной файл и остаток прерванной записи; неудачная запись очищает временный файл; открытые и защищённые буферы очищаются после использования. Каталог создаётся перед сохранением.
- Windows Smoke прошёл: DPAPI-защита на диске, восстановление в текущем сеансе приложения, очистка обоих файлов при выходе и удаление временного файла после ошибки записи. Сборка Smoke: 0 предупреждений и ошибок; полный Smoke завершился успешно.
- На обоих дисплеях ранее подтверждены компоновка и адаптация рабочего окна; в текущей живой сессии визуально проверен Arsenal и фильтр `DNS`. Состояние аккаунта не менялось. Production сайт/API не менялись; TPM, независимое восстановление MFA-ключа, запас памяти VPS и финальная приёмка остаются открытыми.

## Production and release preflight · 2026-12-11 05:56 UTC

- Fingerprint-pinned, read-only VPS check: 884,039,680 bytes RAM total; 203,022,336 bytes available (~194 MiB); 681,017,344 bytes swap total with 71,335,936 bytes free; 2,261,168,128 bytes free on `/`. API, Nginx, and PostgreSQL are active; API restart count is 0 and API memory current is 164,524,032 bytes. API deploy/restart remains gated below 352 MiB available RAM.
- `scripts/Test-PublicSiteRelease.ps1` passed all 17 routes, security headers on protected entry points, both `ready` health endpoints, and Beta 0.5.0 API catalog/Website manifest parity (149,011,451 bytes; SHA-256 `da09570a40f1729b1b0728dfE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669`). No production state was changed.
## Desktop resize on DISPLAY2 · 2026-12-11

- Successfully changed the running test window from 1100×780 to 1700×900 on DISPLAY2 using the native Windows window-position/size API. UI Automation tree confirmed the right context column was absent at the narrow width and returned at the wide width; the Arsenal navigation, cards, and named filter remained available.
- GitHub Actions Quality run #205 passed for commit `1c9c966bba65fef8f952f2329f86f9c810d8ddca`. Desktop Smoke passed 127 checks locally; ServerChecks exited 0.
- Narrator was stopped after inspection; UI Automation naming is verified, spoken output remains unconfirmed. TPM, independent MFA key recovery, VPS memory guard, and final acceptance remain open.
## Website Arsenal search accessibility · 2026-12-11

- Added `type="search"` and the explicit accessible name «Поиск инструмента» to the Workspace Arsenal search field, in both the canonical Website source and API-served static copy.
- Added regression assertions for the accessible name and source/API HTML parity. The 40-script Website/Control Center suite passed; local browser runtime reported the label through `getByLabel` (one matching field).
- Prepared a static page candidate at `artifacts/site-arsenal-search-a11y-20261211/workspace/index.html`, SHA-256 `24C9C1803833F0E866EA9C8CE6C265C01762631DB603B4388ECBB74C1BEEFAD5`. It was derived from the live public page and differs only by the input accessibility attributes. CI run #210 passed; the static page is live with a verified backup and rollback target, and live account testing confirmed the accessible search and successful sign-out. The paired 0.5.0 Desktop/API release remains gated.

## Полный локальный прогон 0.5.0 · 2026-12-11

- Подготовлены согласованные кандидаты: Desktop `artifacts/AstatRadon-0.5.0-overhaul-20261211-arsenal-a11y-r1-win-x64.zip` (149,558,787 bytes; SHA-256 `a35af155fc4ef69c3245e3b3d351d8e256007f1334c93a309d8e2c01438c2437`), Website archive `artifacts/candidates/AstatRadon-Website-0.5.0-20261211-arsenal-a11y-r2-candidate.zip` (148,871,833 bytes; SHA-256 `1a82d13f9c4c2ec9fe7f928abfb578012afadbb94b3f554b3214760628949fc2`) and server preparation `artifacts/AstatRadon-Server-Release-0.5.0-20261211-arsenal-a11y-r1-preparation.zip` (158,971,283 bytes; SHA-256 `6d6ebe8cfcbdde4338dc851689175cbdcaf24a7d485240483d7e1783a740bb7`). Cross-bundle verification passed; Website chunks reconstruct the Desktop archive; server package contains no secrets or PDBs.
- Release build passed (0 warnings/errors); Desktop Smoke and ServerChecks passed; all 32 Website tests, startup manifest and third-party notice checks passed. Release bundle verifier passed. Read-only public preflight passed all 17 URLs, both health checks and security header checks.
- Desktop was visually checked across two 1920×1080 monitors. Authorized test-account sign-in to the official API succeeded; sign-out was confirmed and the app returned to the login screen. No profile, course, award, or admin data was modified.
- The new candidate remains unpublished. The live Website/API release manifest still describes the previous matched artifact (149,011,451 bytes; SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`). Production release remains gated pending TPM-ready hardware, real Narrator spoken validation, independent MFA key recovery, VPS capacity of at least 352 MiB available RAM, and final owner acceptance. Details: `docs/PRODUCTION_RELEASE_0.5.0.md`.

- 2026-12-11 dependency check: `dotnet list AstatRadon.sln package --vulnerable --include-transitive` completed against NuGet.org with no vulnerable packages reported in any of the eight solution projects. This read-only audit did not change package versions or production state; evidence is in `docs/QA_0.5.0_2026-12-09.md`.

- 2026-12-11 integration refresh: the complete Community API/PostgreSQL suite passed against a separate loopback-only copy of the TestLab snapshot (all temporary accounts/releases cleaned; both API and PostgreSQL stopped; original snapshot retained). Covered route authorization, role permission boundaries, MFA/Device Trust, session revocation/replay, and cross-account ownership across Community, Forum, Support, profiles, and learning progress. GitHub Actions Quality run #216 passed the Release build, ServerChecks, Desktop Smoke, and Website regressions for commit `82cac23756e1c89ed7205fab44de47b5d5e0c281`. Evidence and retained-clone location are in `docs/QA_0.5.0_2026-12-09.md`.

- 2026-12-11 live refresh: all 17 public Website/API/release URLs returned HTTP 200; `/health` and `/api/health` were `ready`, and API catalog/Website Beta manifest remain matched. Fingerprint-pinned, read-only VPS sample showed ~195 MiB available RAM, no swap, active API/Nginx/PostgreSQL, and zero API restarts; the 352 MiB deployment guard remains closed. GitHub Quality run #217 passed the complete CI suite. Evidence is in `docs/QA_0.5.0_2026-12-09.md`.

- 2026-12-11 second-monitor guest UI continuation: on the 24-inch 1920×1080 display, visually checked Desktop Arsenal, Investigations, Academy, Nexus, Forum, News, and Profile. Local pages loaded; account-synced pages correctly required sign-in and the account menu stayed disabled. No credentials, challenge answers, network IOC, or server/account changes. The individual guest-page navigation pass is complete; external acceptance gates remain open.

- 2026-12-11 07:41 UTC live refresh: all 17 public Website/API/release routes passed with matching Beta manifests; health endpoints were ready. VPS had 221,244 kB (~216 MiB) available, no swap, all services active and API restart count 0—still below the 352 MiB gate. Quality run #229 passed for commit `577a2367bd47bbfcc528570a385af3a8d9d4dc1c`.

## Desktop Arsenal input guidance · 2026-12-11

- When a selected text-based tool is launched with an empty input, Desktop now scrolls the shared input field into view, focuses it, and explains what to enter before retrying. This prevents a generic validation failure when the field is far below the tool catalog.
- Release solution build passed with 0 warnings/errors; Desktop Smoke passed, including the new regression assertion. On the second 24-inch 1920×1080 display, live UI Automation confirmed empty DNS launch focused the visible input and showed the guidance. Entering `example.com` then returned two IPv4 addresses through the Windows system resolver.
- This is a Desktop-only source change, so the public website was not redeployed; it remains on the previously verified site candidate. Only the Desktop implementation, Smoke assertion, and this progress note are included in the repository update.
- Follow-up Arsenal audit found that `code.template` also needs a non-empty language name. Added it to the same input guidance; isolated Release build completed with 0 warnings/errors, Desktop Smoke and ServerChecks passed. The first in-place build attempt was blocked by the open test app, so the full solution build was redirected to `artifacts/validation` without closing the app.
- GitHub Actions Quality run #295 passed Release build, ServerChecks, Desktop Smoke, and Website/Control Center regressions. Public preflight passed all 17 URLs, both health checks (`ready`), and API/site manifest parity. Launched the isolated build on DISPLAY2 and verified the untouched Gateway; the guest-mode click could not be completed, so no additional UI behavior is claimed. No account or production data changed.
- Added a specific language placeholder and `Python` example for `code.template`; Release solution build passed with 0 warnings/errors and Desktop Smoke passed. This remains a Desktop-only change; the public Website was not modified.

## RBAC concurrency hardening · 2026-12-12

- Role assignment now reads the actor, target, and requested role permissions, priorities, and assignable state from one PostgreSQL transaction while locking the role definitions. Concurrent edits can no longer make an assignment pass with stale permissions or hierarchy values.
- Added an HTTP/PostgreSQL regression that holds an uncommitted permission expansion, attempts assignment concurrently, and verifies the API waits for the role update, returns 403, leaves the target as Member, and creates no success audit event.
- Full Release solution build passed with 0 warnings/errors. ServerChecks passed 57 assertions, Desktop Smoke passed 140 assertions, all 43 Website/Control Center regression scripts passed, and the complete isolated Community API/PostgreSQL suite passed 504 assertions (exit 0). The race regression returned 403 after 7.85 seconds. Test accounts, roles, and API sessions were cleaned; the isolated PostgreSQL copy was stopped.
- Visually inspected the open Gateway and signed-out Desktop windows across three available display windows; guest Investigations and the login form rendered with empty credentials. No account data was changed.
- The change is API-only, so the public static Website does not require a matching source change. No production service or release metadata was changed; the documented 352 MiB VPS deployment guard remains closed.

- 2026-12-11 Device Trust throttle regression: extended ServerChecks to assert that both /auth/device/challenge and /auth/device/login stay on the strict authentication limiter. Full ServerChecks run passed, including auth/MFA/device-trust, bounded throttling, and database-degraded checks. This is a test-only change; the already-verified public Website/API manifests remain matched and production was not changed.

- 2026-12-11 21:30 UTC verification closeout: Device Trust challenge/login throttling regression passed ServerChecks; Desktop Smoke, all 43 Website/Control Center scripts, and public 17-route/API manifest preflight passed. GitHub Quality run #302 passed for b0061ab430e2fc987eb451ec76dad9383a2b8cb5. No public Website source change or production data/service change.

- 2026-12-11 21:43 UTC: rechecked VPS capacity (about 188 MiB available, no swap; services active, API restart count 0), TPM (not present/ready), and WSL (not installed). Repeated public preflight passed all 17 routes and Beta manifest parity; NuGet scan reported no vulnerable packages. Gateway keyboard/visibility control was checked without entering credentials; automation focus metadata disagreed with the visible focus ring, so Narrator acceptance remains open. Production was not changed.

- 2026-12-11 21:50 UTC: strengthened ServerChecks from static route-list assertions to live TestServer rate-limit enforcement for both Device Trust login endpoints, including mixed-case, trailing-slash, and encoded-path variants. Three requests reach the database-degraded handler and the next receives 429; the full local ServerChecks run passed. Gateway login, registration, and recovery forms plus keyboard focus were visually checked without credentials or submission. Quality runs #306 and #307 passed their complete CI suites; #307 covers commit 0a21c486259ba8ab4bb9ec6737a4d8ad0fc49919. No production changes.

- 2026-12-12 QA refresh: isolated full Release build passed with 0 warnings/errors; Desktop Smoke passed 140 checks; ServerChecks passed 57; all 35 Website scripts passed; public 17-route preflight and paired archive verifier passed. Website source and production state were unchanged. Detailed evidence is in `docs/QA_0.5.0_2026-12-09.md`.

- 2026-12-12 DISPLAY2 visual pass on the fresh Release build: signed-out Gateway, guest Arsenal, focused visible DNS input, successful public `example.com` system-resolver result (2 addresses), then guest Overview. No account or production data changed. GitHub Quality run #334 passed; detailed evidence is in the QA log.
- 2026-12-12 signed-in UI follow-up: guest Academy and its isolated CTF content rendered; Nexus and Forum correctly asked for sign-in. The designated test account authenticated and the server identified it as `Admins · Administrator`; no admin page or mutation was accessed, and the session was immediately logged out. This Admin sign-in does not represent Member behavior; the separate isolated Member UI acceptance had already passed on 2026-12-10 and is not an open gate.
- 2026-12-12 public homepage demo pass: Arsenal demo rendered and locally formatted JSON, computed the expected SHA-256 for `abc`, decoded the embedded Base64 exercise marker, and showed a useful parse error for malformed JSON. No production state or website source changed; evidence is in the QA log.
- 2026-12-12 responsive website pass: homepage, Arsenal, Academy, and Workspace login had no horizontal overflow at 320, 375, 768, 1024, or 1920 px. At 320 px the primary controls and text remained visible. Evidence is in the QA log.
- GitHub Quality runs #337 and #338 passed; #338 covers the responsive QA documentation commit. Website source and production deployment were unchanged.


## Continuation · 2026-12-12 · dual-display QA

- Two active 1920×1080 displays verified. Checked current Release QA Gateway on DISPLAY2 and a separate QA instance on DISPLAY1 at 1440×760. The sign-in view scrolls to expose all bottom controls at reduced window height; fields remained empty.
- Tab visibly moved focus from email to password after explicit focus, while the accessibility bridge still reported email. This is inconclusive UIA/Narrator reporting, not a confirmed product defect; spoken Narrator output remains unverified.
- Public read-only preflight passed all 17 configured routes, both health checks were ready, and API/Website manifests matched. GitHub Quality run #339 passed all checks for commit 5017e50f7e5525ef1452e128d0a946d501c89286.
- No site/API/account changes. Continue implementation against open checklist items; keep TPM, independent MFA recovery, Narrator speech, adequate VPS RAM, and final owner acceptance gates open.
- 2026-12-12 official-site Arsenal audit pass: authenticated using the designated test account, confirmed the Admin role, opened no admin sections, and signed out. The browser-only header audit passed its safe sample and raised 8 expected warnings for risky CORS, cookie, duplicate framing header, and omissions. No URL fetch or production/account write occurred; the temporary local preview was stopped. Evidence is in `docs/QA_0.5.0_2026-12-09.md`.
- 2026-12-12 fresh read-only public preflight: all 13 site pages plus `/health`, `/api/health`, `/api/releases`, and `/download/release.json` passed; both health endpoints ready; Website/API package manifest matched at 149,011,451 bytes and SHA-256 `da09570a…`. Website Workspace script matches the embedded server copy exactly. Current Desktop QA fields stayed blank; an overlapping Chrome window made one screenshot unsuitable as full-layout evidence. No production writes. See QA log.
- 2026-12-12 official Control Center localization runtime check: signed in with the designated test account; backend confirmed Admin role. Navigation, overview, card labels and statuses rendered in Russian through the shared localization map. No admin sections or mutations; signed out and verified the login form returned. No production data changed. See QA log.

### DISPLAY2 interactive QA · 2026-12-12

Desktop guest mode, Overview → Nexus sign-in gate, and local Arsenal were manually checked on DISPLAY2 at 1920×1080. SHA-256(`abc`) matched the known vector; malformed Base64 returned a clear validation message without disrupting the app. No account data or investigation records were changed. GitHub Quality run #354 passed on the pre-documentation commit. Website source and production state were unchanged.

## Extended QA · 2026-12-12

- Extended QA completed: Release solution build (0 warnings/errors), ServerChecks, Desktop Smoke, all 44 Website/Control Center regressions, and the full Community API/PostgreSQL integration suite passed. Integration ran against a disposable PostgreSQL 18 clone and a temporary loopback API; both were stopped and the test ports are closed.
- DISPLAY2 guest Overview, Nexus sign-in gate, and local Arsenal were manually checked. Public 17-route preflight passed; Website/API manifests matched exactly. Test account was identified as Admin and signed out; no admin pages or production writes were used.
- GitHub Quality run #355 passed for the preceding QA documentation commit. Website/API source did not change in this update; no republish or production API rollout was needed.
- Open acceptance gates remain documented in `docs/QA_0.5.0_2026-12-09.md`: TPM-backed trust, independent MFA recovery, spoken Narrator confirmation, sufficient VPS RAM for API rollout/restart, and final owner acceptance. The isolated Member-role Desktop and Website UI checks are complete; the Admin QA login is not counted for that gate.

## Fresh verification · 2026-12-12 · dual-display workstation

- Rechecked display topology: DISPLAY1 and DISPLAY2 are both active at 1920×1080. The current QA Desktop window is 1920×1040; its Gateway email field showed the same focus in the visible UI and UI Automation tree. Guest mode, Overview, Academy, and the Nexus sign-in gate rendered correctly. No lesson answers, account credentials, or community writes were submitted.
- Release solution build passed with 0 warnings and 0 errors; ServerChecks passed 57 assertions; Desktop Smoke passed 140 assertions; all 44 Website/Control Center scripts passed (91 `PASS` assertions); public preflight passed all 19 route/health/catalog checks and manifest parity (149,011,451 bytes; SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`).
- This is verification/documentation only. Website source and production state were unchanged, so there was no website republish or API rollout. Production API remains behind the documented VPS memory guard. Remaining acceptance gates are TPM-ready hardware validation, actual Windows Narrator speech validation, independent recovery of the production MFA encryption key, at least 352 MiB available VPS RAM before deployment/restart, an observed interactive Desktop resize pass, and final owner acceptance. Member UI acceptance is complete.

## VPS capacity recheck · 2026-12-12 05:18 UTC

- Fingerprint-pinned read-only SSH confirmed the expected host key and the documented root key. All three production services (API, Nginx, PostgreSQL) are active; API `NRestarts=0`, `MemoryCurrent=216,104,960` bytes. Host reports 884,039,680 bytes total RAM, 179,363,840 bytes available (~171 MiB), no swap, and 2,099,179,520 bytes free on `/`.
- The root filesystem has about 1.96 GiB free, and available RAM remains below the 352 MiB deployment/restart guard. No service, file, database, account, or release metadata was changed; the API candidate remains local.

## Responsive shell layout regression · 2026-12-12

- Extracted the context-pane decision into `ShellLayoutPolicy`, used by the Desktop shell and linked into Desktop Smoke. The regression checks both sides of the 1280-DIP breakpoint, Gateway suppression, and non-finite widths.
- Release Desktop build passed with 0 warnings and 0 errors. Desktop Smoke passed 141 assertions, including the new runtime policy check.
- Tried a direct resize on the secondary-display QA window. The Computer Use capture reported that the window crop was outside the captured monitor, so the interactive resize outcome is inconclusive and remains an open acceptance gate. The QA app may be outside the visible capture area; no further UI actions were sent.
- No Website source or production state changed. No site publication or API deployment was needed.

### Paired release candidate and regression rerun · 2026-12-12

- Built a matching local Desktop/Website/server-preparation candidate for the responsive shell policy change. `Test-ReleaseBundle.ps1` verified all 821 Desktop entries, exact reconstruction from 12 Website chunks, 70 API files, 74 Website files, complete license inventories, and no PDBs or secrets.
- Release solution build passed with 0 warnings and 0 errors; ServerChecks, Desktop Smoke (141 checks), startup manifest and third-party notice checks passed; all 44 Website/Control Center regressions passed.
- Public read-only preflight passed all 19 routes; both health endpoints are ready and the live API/Website manifests match. No production publishing or API restart occurred.
- The second display is active, but window resize acceptance remains open because the UI capture failed. Remaining gates are TPM validation, spoken Narrator confirmation, independent MFA key recovery, VPS RAM >=352 MiB before API rollout/restart, and final owner acceptance.

## Desktop window restore fix and dual-display verification · 2026-12-13

- Fixed Startup so it no longer forces the Desktop window maximized on every launch; the saved, work-area-clamped size can be used. Added a Desktop Smoke regression check for the launcher behavior.
- On DISPLAY2 (24-inch, 1920×1080; 1920×1040 work area), the local guest Desktop rendered the Arsenal workspace and accessibility tree. Keyboard resizing succeeded and stayed within the work area. Mouse drag remained inconclusive. The test window was returned to 1920×1040.
- Release solution build passed with 0 warnings/errors; Desktop Smoke passed with the new assertion; release bundle verification passed. Desktop archive SHA-256 `048038AFC56F4297DE3F3A650F1B3BEDF0F452C75C4FE11D441851A9F0AB623F`; paired Website candidate SHA-256 `49D7761F0BF8F64B8709CC233158DCAF2494404100FE77309DD23C470F8698F2`; server preparation SHA-256 `563C2BA964E14629E9307F3DC717F5EF3F16C8F9BE9B177D0028057EB0785794`.
- GitHub Actions Quality run #365 passed for commit `1d7b6d52241db6fbdc75e2cde969fecb65b2fbe9`. Changes and QA evidence are pushed to the overhaul branch.
- No production website, API, database, release catalog, or account data changed. Do not publish the paired download candidate while the live API catalog is still on the previous package and VPS memory remains below the 352 MiB rollout/restart guard.
- Interactive resize acceptance is closed for keyboard operation; mouse drag remains unverified. TPM-backed validation, spoken Narrator confirmation, independent MFA key recovery, VPS capacity, and final owner acceptance remain open.

## Live preflight refresh · 2026-12-13 03:25 UTC

- Fingerprint-pinned read-only SSH: `MemTotal=863,320 kB`, `MemAvailable=188,980 kB` (~184.6 MiB), no swap, and 2,270,756,864 bytes free on `/`. API, Nginx, and PostgreSQL are active; API `NRestarts=0`, `MemoryCurrent=209,469,440` bytes. The planned 5 GiB RAM increase is still not reflected. The 352 MiB API deployment/restart guard remains unmet; no production state changed.
- `scripts/Test-PublicSiteRelease.ps1` passed all 19 route/health/catalog checks. Both health endpoints are `ready`; API catalog and Website manifest match at 149,011,451 bytes (`da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`).
- TPM inventory remains `TpmPresent=False`, `TpmReady=False`. Paired candidate publication stays gated by VPS capacity and the remaining acceptance requirements.
- Rechecked the five previously approved staging paths under `/srv/astatradon/staging`; all (`release-0.4.83-20261130b/c/e/f/g`) are absent, so no cleanup was needed. They are not active targets and no other server files were changed.
- Fresh NuGet audit (`dotnet list AstatRadon.sln package --vulnerable --include-transitive`) reported no vulnerable packages across all eight solution projects.

## Verification continuation · 2026-12-13

- Fresh public preflight passed all 19 routes/health/catalog checks. For 11 representative public/API routes, `Cache-Control` and the six security headers each appeared exactly once after the Nginx reload.
- Release solution build completed with 0 warnings and 0 errors. ServerChecks, Desktop Smoke, all 45 Website/Control Center regressions, StartupManifest, and ThirdPartyNotices checks passed.
- Manual DISPLAY2 check on the 24-inch 1920×1080 display: Desktop navigation opened Academy with all nine courses and CTF tasks; System Status rendered its latest snapshot and all seven public components as operational. Navigation remained responsive after maximizing the window.
- Test-account sign-in reached Nexus and sign-out confirmed server-session revocation. The UI showed the role label `Admin`; verify that this test account is intended to have that role during owner acceptance. No role, profile, post, lesson, or account data was changed.
- Production Nginx security-header de-duplication is live and passed the public checks. No API restart or release package switch occurred.
- Remaining acceptance gates: TPM-backed validation on capable hardware, independent MFA key recovery, VPS available RAM at least 352 MiB before API rollout/restart, and final owner acceptance.

## Paired candidate verification and capacity · 2026-12-13 03:51 UTC

- `Test-ReleaseBundle.ps1` passed for the matched 0.5.0 Desktop, Website, and server-preparation archives: 821 Desktop entries, 37 NuGet packages, 40 Desktop notice/license files; 12 Website chunks reconstruct the Desktop ZIP exactly; 70 API files, 74 Website files, and 8 server packages with 9 notice/license files match the server manifest. No PDBs or server secrets.
- Fresh fingerprint-pinned SSH: `MemAvailable=181,280 kB` (~177 MiB), no swap, API `MemoryCurrent=198,553,600` bytes; API/Nginx/PostgreSQL active, API `NRestarts=0`; `/` has 2,270,441,472 bytes free. The VPS remains below the 352 MiB API restart/deploy guard.
- Production Nginx snippet SHA-256 remains `2b1f3d733fcfc1c044bd2ebcd921c1ff3b31bda7e4aeb0f8695e41d2fa39f158`.

## Continuation · 2026-12-13 · Desktop sign-in and API throttling

- On DISPLAY2, the designated test account signed in successfully as `Admins · Administrator`; Settings, Academy, and Releases were reviewed read-only, then the account was signed out and the Gateway returned to blank credential fields. No content or profile data was changed. Closing the login-history dialog marked its unread notifications viewed. The history contained repeated entries labeled “Unknown device” and older `1.0.0` app versions; owner review is recommended, with no attribution or revocation performed.
- Releases and login history returned HTTP 429. Code review found global rate limiting ran before static-file handling, charging website assets against the API quota. Static files now bypass API throttling, the general API default is 120 requests per minute, authentication retains its stricter configured limit, and throttled API responses return `Retry-After: 60`.
- Added an isolated regression confirming three CSS requests remain successful with a two-request API limit, while the third dynamic API request is still rejected with 429 and Retry-After. ServerChecks, Desktop Smoke, and the full Release solution build passed locally; GitHub Quality run #374 passed its Release build, ServerChecks, Desktop Smoke, and all Website/Control Center regressions. Commit `ffd882c69e17140c271455a938c869f69f1be4a8` is on the development branch.
- No production deployment was attempted. The API rollout guard remains at 352 MiB available RAM; the latest read-only VPS check was below that threshold. Website static content and its release catalog were not changed. Continue after CI; TPM, independent MFA key recovery, spoken Narrator confirmation, and final owner acceptance remain open.
- Refreshed the local paired 0.5.0 release preparation from this API code: Desktop `window-restore-20261213`, Website `rate-limit-20261213`, Server prep `api-throttle-20261213`. `Test-ReleaseBundle.ps1` passed with 821 Desktop entries, 12 exact download chunks, 70 API/74 Website files, notices complete, no secrets or PDBs. Server prep ZIP SHA-256 `34C1CB9D55EBCB62925097BB111669AF3D611744B1764E4CE90E76AE11D8D657`. Candidate remains local; the production memory guard and acceptance requirements still prevent deployment.
- Fixed the matching Desktop failure display too: public release-catalog HTTP 429 responses now use the shared Russian API error message instead of raw `HttpRequestException` text. Added a Desktop Smoke regression; Release solution build (0 warnings/errors) and Smoke passed. Rebuilt and reverified the exact paired Desktop/Website/server-prep candidates; latest Server prep SHA-256 `8890F6B49536E7EDD0D8E7D1682359F51ABCAFB1DD1AFEA336ED5D14CE02ECA0`. All candidates remain local pending deployment gates.
- Ran that refreshed Desktop candidate on the 24-inch secondary display and verified Updates: the UI reports matching public API/Website manifests, identifies the package as Beta, and blocks download on Stable with a clear channel explanation. GitHub Quality run #377 passed for commit `ba2180d5d2cb407341ebb8c17419368f46bff953`. Production remains unchanged; VPS capacity and acceptance gates still block API rollout.
- GitHub Quality run #378 passed the Release build, ServerChecks, Desktop Smoke, and Website/Control Center regressions. Fresh public preflight passed all 19 route, health, security-header, and catalog-parity checks. Public Website/API remain unchanged; the latest local API/Website candidates have not been published because the rollout gates remain open.
- On the refreshed Desktop candidate, guest Academy showed all nine courses and isolated CTF tasks; the OSINT lesson and knowledge check rendered, and guest progress saving remained disabled. No answer or progress was submitted. GitHub Quality run #379 passed all checks for the previous QA record commit. Continue with the remaining external acceptance and VPS capacity gates before production rollout.
- GitHub Quality run #380 passed Release build, ServerChecks, Desktop Smoke, and Website/Control Center regressions. Fresh read-only VPS check still shows only ~179.6 MiB available RAM, no swap, and active API/Nginx/PostgreSQL; the API has not restarted. Keep deployment blocked below the 352 MiB guard.

## Accessibility follow-up · 2026-12-13

- On the current 0.5.0 Desktop guest Academy window, started Windows Narrator and inspected the available UI Automation tree. A Tab press moved the visible focus ring from the focused CTF answer field to the sidebar Overview control; the following Tab advanced the visible ring to Arsenal and exposed its tooltip. The automation tree continued to report the original answer field, while a later capture bound to a different app window showed its sign-in control. Because two same-titled Desktop windows were open and capture/window binding did not stay aligned, this pass cannot establish whether the focus discrepancy belongs to the app or the automation.
- Keyboard traversal is visually confirmed for these two navigation items only. Audible Narrator speech was not independently confirmed, and full traversal/activation of controls remains open. No answer, login, profile, or progress was submitted or changed.
- GitHub Quality run #385 passed all checks for commit `788b2697f9d7f887ba926f9882d52f0f29eefe65`.

## Extended packaged-app and release verification · 2026-12-13 06:50 UTC

- On the packaged 0.5.0 candidate, tested the local URL encoder/decoder and Base64 converter on DISPLAY2; `Astat test!` encoded as `Astat%20test%21` and decoded back, and `hello` encoded as `aGVsbG8=`. Guest Overview and the nine-course Academy/isolated CTF content rendered; Nexus, Forum, News, Achievements, and Profile showed an explicit sign-in gate.
- The owner-designated test account authenticated against the configured official API and was presented as `Admins · Администратор`, consistent with prior QA records. Checked only the overview/navigation, then signed out and verified the Gateway returned with blank credential fields. No privileged page or account/content mutation was performed; normal sign-in/session history events were generated.
- Release solution build succeeded with 0 warnings/errors in an isolated output directory because an already-open Desktop process held the shared build output files. ServerChecks and Desktop Smoke passed; all 45 website regressions (37 `tests/Website` and 8 website-source scripts) passed; StartupManifest, ThirdPartyNotices, `git diff --check`, and the 0.5.0 `Test-ReleaseBundle.ps1` passed.
- Fresh public preflight passed all 19 route, health, security-header, and API/Website catalog-parity checks. Public release metadata remains the previous matched package; no production website, API, release catalog, or database content was changed.
- GitHub Quality run #408 passed for commit `f22dbbf2bedfcc6b90e050213ff94c54cb4b5fb7`. Outstanding gates remain: VPS RAM before API restart/deployment, TPM-capable device validation, independent MFA key recovery, spoken Narrator confirmation, and final owner acceptance.

## Live refresh · 2026-12-13 05:22 UTC

- Fresh fingerprint-pinned, read-only SSH: `MemTotal=863,320 kB`, `MemAvailable=183,324 kB` (~179 MiB), `SwapTotal=0`; root filesystem has 2,269,896,704 bytes available. API, Nginx, and PostgreSQL are active; API `NRestarts=0`, `MemoryCurrent=200,024,064` bytes. The 352 MiB deployment/restart guard remains unmet; no VPS state changed.
- `Test-PublicSiteRelease.ps1` passed all 19 Website/API routes, health checks, and catalog parity: 149,011,451 bytes, SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`.
- GitHub Quality run #387 passed the Windows Release build and regression checks for `d26c74e751ab1aa0b0861d8a8b20bd880e186365`.

## Live public-site recheck · 2026-12-13 19:41 UTC

- Re-ran `scripts/Test-PublicSiteRelease.ps1` read-only after the earlier login-screen HTTP 502 report. All 19 public Website/API routes returned HTTP 200; `/health` and `/api/health` reported `ready`; required HSTS, CSP, and `nosniff` headers passed; the API release catalog and Website manifest still match Beta 0.5.0 at 149,011,451 bytes, SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`.
- This confirms current public availability only; it does not prove that the earlier transient 502 is fixed at every client/network or authorize a release switch. No production service, release metadata, or user data was changed.

## Desktop API destination policy · 2026-12-13 19:47 UTC

- Closed a credential-routing gap in `AccountClient.Configure`: the network layer now independently enforces the product's HTTPS allowlist (official `astatradon.online` host tree or loopback for development) and rejects URL user information, query, and fragment components. The Settings UI already applied this policy; direct callers and previously stored values now receive the same enforcement before credentials or tokens can be sent.
- Added Desktop Smoke coverage for accepted apex/subdomain/loopback addresses and rejected external/lookalike hosts, HTTP, user information, query, and fragment values.
- Verification passed: full Release solution build (0 warnings/errors), Desktop Smoke, ServerChecks, and all 45 Website/Control Center regressions. Website source did not change; production and release artifacts remain unchanged.
- The documentation-only parent commit's GitHub Quality run #413 and the code-change run #414 both passed. The verified change is commit `11efc19791c2176a86c01b8634326a551c8effda`, pushed to the development branch.

## Paired candidate refresh · 2026-12-13 19:54 UTC

- GitHub Quality run #414 passed for commit `11efc19791c2176a86c01b8634326a551c8effda`: NuGet audit, Release build, ServerChecks, Desktop Smoke, and Website/Control Center regressions all succeeded.
- Rebuilt the Desktop package with the API-destination validation and generated a matching Website archive containing its 12 download chunks. `Test-ReleaseBundle.ps1` passed: Desktop has 821 entries, 37 NuGet packages, 40 license/notice files, and no PDB; Website chunks reconstruct the 149,565,326-byte Desktop archive; the paired Server prep verifies 398 API files, 74 Website files, 8 server packages, 9 license/notice files, `secretsIncluded=false`, and no PDB.
- Candidate hashes: Desktop 149,565,326 bytes, `862187bdf8731aa8f7391c09e314e878ed18262a171b50839204c804b5b80bb4`; Website 148,880,709 bytes, `132d05c39a48ad0b7b41ff0535b8d42bf6dd920b66ec4c23c7c5855c04854da9`; Server preparation 208,913,854 bytes, `6d45b9837a09b8374d445a6cf25456710f56df55dc08e82eeccf9b9b18020511`.
- These are local preparation artifacts only. The canonical source and production Website/API catalog were not changed; the public catalog still refers to its prior paired package. Keep publication gated on VPS memory, TPM-backed runtime validation, independent MFA key recovery, spoken Narrator confirmation, and final owner acceptance.

## VPS capacity and hardware-gate refresh · 2026-12-13 20:00 UTC

- Fingerprint-pinned read-only SSH after the capacity expansion reports `MemTotal=1,894,020 kB`, `MemAvailable=1,268,380 kB` (~1.21 GiB), no swap, and 42,568,859,648 bytes free on `/` (~39.6 GiB). The 352 MiB RAM and 1 GiB disk preflight thresholds are satisfied.
- `astatradon-api`, Nginx, and PostgreSQL are active; API `NRestarts=0`, `MemoryCurrent=253,661,184` bytes. Local API health reports `ready`, build `DAE366F62AAC97D8A19398D46CFEA31DB07E0416F7BF38034E1389D141ADDD70`. No production service, file, account, database, or release metadata was changed.
- `Test-PublicSiteRelease.ps1` again passed all 19 routes, both health checks, security headers, and API/Website catalog parity: currently published Beta 0.5.0 package 149,011,451 bytes, SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`.
- Windows `Get-Tpm` reports `TpmPresent=False` and `TpmReady=False`; this workstation cannot provide the requested TPM hardware runtime acceptance. No screen was opened. Independent recovery of the production MFA encryption key, spoken Narrator confirmation, and final owner acceptance remain open. The capacity gate itself is now met; release publication is still gated by the remaining acceptance items.

## Nexus closed channels · 2026-12-13

- Added an additive `is_closed` channel flag and a unique PostgreSQL membership table. Existing channels default to open. Server checks now enforce both the existing role threshold and explicit membership for closed-channel discovery, message history and mutations, SSE events, and search.
- Added permission-checked Control Center operations to list closed-channel candidates, list members, and add/remove membership by ASTAT ID. Grants and removals are audited; administrative channel/member responses are `no-store`. Desktop and Workspace display a lock label.
- Verification: Release solution build passed with 0 warnings and 0 errors; ServerChecks passed including no-PostgreSQL fail-closed probes; Desktop Smoke passed; all 40 Website regressions and 8 Website-source regressions passed; PowerShell integration test parsed; `git diff --check` passed. GitHub Quality run #428 passed this initial implementation.
- A follow-up audit found a race between channel closure/member removal and message mutations. Sends, edits, deletes, pins, reactions, and reports now recheck access under the channel row lock; membership removal locks the same row. The isolated API integration script now verifies revoked-member discovery, history, send, edit, delete, reaction, and report denial.
- Verification after the race fix: Release solution build passed with 0 warnings and 0 errors; ServerChecks, Desktop Smoke, all 40 Website regressions, all 8 Website-source regressions, PowerShell parsing, and `git diff --check` passed. The full PostgreSQL integration could not run because `.tools/services/local-pg.xml` and local `psql`/`pg_ctl`/Docker are unavailable. Follow-up GitHub Quality run #429 passed the Release build, ServerChecks, Desktop Smoke, and all Website/Control Center regressions. The full PostgreSQL integration could not run locally because `.tools/services/local-pg.xml` and local `psql`/`pg_ctl`/Docker are unavailable. Production API, database, and published Website were not changed.
- Added a dedicated GitHub Actions job using a disposable PostgreSQL 16 service and temporary HTTPS certificate. The test migrates the empty database, seeds three isolated accounts/sessions, and exercises closed-channel discovery, history, event stream, sends, search, member grants/revocation, edit/delete/reaction/report denial, and pin denial after the owner's membership is removed. CI Quality run #433 passed both the PostgreSQL integration job and all Windows Release, ServerChecks, Desktop Smoke, and Website/Control Center regression jobs. The fixture rows are cleaned up and the service container is removed by CI. Verification code and workflow are on the overhaul branch; production API, database, and published Website were not changed.

## Local forensic file limits · 2026-12-13

- Desktop `File Hash Analyzer` now uses asynchronous streaming SHA-256, keeping memory use independent of file size; it rechecks the opened stream against the 100 MiB limit. EXIF rejects files above 20 MiB before allocating file contents.
- Website/Workspace validates local file count (20), per-file size (100 MiB), and combined batch size (200 MiB) before reading; it also checks the actual buffer length. EXIF checks its 20 MiB limit before `arrayBuffer()`. Processing remains local and sends no file bytes to the server.
- Mirrored Website and API-served Workspace sources and advanced the script cache key. Added runtime limit assertions in Website regressions and Desktop Smoke.
- Verification: full Release solution build passed with 0 warnings/errors; Desktop Smoke passed; ServerChecks passed; all 45 Website and Control Center regressions passed; `node --check` and `git diff --check` passed. Production Website/API and release artifacts were not changed.

## Matched file-safety candidate · 2026-12-13

- Built the updated Desktop portable package and Website chunk candidate; built a self-contained Linux x64 API candidate and prepared a matched server package.
- `Test-ReleaseBundle.ps1` passed: Desktop 821 entries; Website chunks reconstruct its archive; 404 API and 76 Website files match manifests; 9 API packages and 11 license/notice files; no PDBs or secrets. Added explicit self-contained-runtime checks to both the preparation script and cross-bundle verifier after identifying that a framework-dependent API package could otherwise pass.
- Artifact hashes and sizes are recorded in `docs/QA_0.5.0_2026-12-13.md`. These are local preparation artifacts; production remains unchanged.
## All Desktop diagnostic logs bounded · 2026-12-14

- Routed startup breadcrumbs, Gateway failure logging, and the general warning/error log through a shared Core byte-bounded rotating writer. Gateway and crash logs use a 128,000-byte segment cap; the event log is capped at 1,000,000 bytes per segment, categories at 160 characters, and exception messages/formatted user data remain excluded.
- Desktop Smoke passed, including a 6,000-event rotation check, exact per-segment bounds, category truncation, and the existing crash-log rotation and sensitive-data checks. `git diff --check` passed.
- Local-only source and tests; no Website/API changes, production changes, or user data changes.
## Shared bounded diagnostics · CI verification · 2026-12-14

- Moved the byte-bounded rotating writer into Core and applied it to Desktop crash/breadcrumb/event logs plus Startup Gateway and inspection diagnostics. Source scan confirms the only remaining `AppendAllText` call is inside that shared bounded writer.
- Release build, ServerChecks, Desktop Smoke, Website/Control Center regressions, and isolated PostgreSQL authorization integration passed in GitHub Quality run #503 for `f220fb7f24b1fe1965761dabffc19523ee351e1d`. The Startup Release build also passed locally with 0 warnings and 0 errors.
- No Website assets or production services/data were changed; the remaining production and hardware acceptance gates remain documented below.
## Workspace local preference resilience · 2026-12-14

- Guarded Arsenal favorites and recent tools against malformed, oversized, unavailable, and quota-limited `localStorage`. Broken preference data stays untouched; the Workspace remains usable and shows a localized save error.
- Added byte/item/field bounds, browser regressions for preserve-on-failure behavior, and exact parity checks for the API-served Workspace assets. All 43 Website/Control Center regression scripts passed locally. GitHub Quality run #505 passed Windows Release/regression and PostgreSQL community authorization integration.
- Published static Website root `/srv/astatradon/releases/site-20261214-workspace-safe-preferences-r1/root`. All 17 public routes and ready health endpoints pass; live HTML, `workspace.js`, and `preferences.js` match tested SHA-256 hashes. The root-only backup manifest and rollback target are verified; Nginx/API/PostgreSQL are active and API restart count is 0.
- This static Workspace improvement is complete. It does not complete or release 0.5.0; hardware TPM, independent MFA key recovery, accessibility, and final owner acceptance gates remain open.

## Fresh Desktop Gateway accessibility check · 2026-12-14

- Published the current Desktop source to the isolated, ignored QA output `artifacts/ui-qa-0.5.0-b56f167-20261214` on drive A: and launched it across the available two-display setup. The app opened directly to the ASTAT Gateway login screen with automatic device trust off. No credentials were entered, no login was submitted, and the window was closed after inspection.
- Screenshot evidence confirmed keyboard Tab focus moved successively from email to password, Show password, and Sign in. The UI Automation snapshot continued to report the email field as focused at each step, contradicting the visible focus ring. This is a reproducible accessibility-reporting defect or automation-provider mismatch and needs source-level diagnosis; audible Narrator behavior remains unverified.
- The owner-provided test account signed in successfully against `https://astatradon.online` from this freshly published Desktop build; the main workspace and connected-session status loaded. The server reported the account role as Administrator. Signed out successfully and returned to Gateway; no profile, role, content, or preference changes were made.
- The local hardware query still reports `TpmPresent=False` and `TpmReady=False`. TPM validation requires another device; production MFA key recovery and final owner acceptance also remain open.

## Fresh guest authorization gate and live release preflight · 2026-12-14

- On the current isolated Desktop QA build, the signed-out Gateway showed empty email/password fields, then Guest mode opened the Russian Arsenal with authenticated account controls disabled. Opening Profile displayed “Нужен аккаунт ASTAT” and an explicit Gateway button. No credentials were entered and no account or server state was changed.
- Improved `scripts/Test-PublicSiteRelease.ps1` to aggregate all failures instead of stopping at the first missing route. PowerShell parsing and the legal-route regression passed. The live read-only run confirmed main pages/API health and release catalog parity, and exposed both currently missing legal routes: `/terms/` and `/privacy/` return 404. The public package remains the matched Beta 0.5.0 archive (149,011,451 bytes; SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`).
- Commit `66b0016764d1ccd12a068af005f7197c7b79c2b9` was pushed to the development branch. GitHub Quality run #533 passed the Windows Release build, ServerChecks, Desktop Smoke, legal-route gate regression, Website/Control Center regressions, and isolated PostgreSQL authorization integration.
- Do not publish a Website/API/Desktop release from this worktree until owner-approved Terms/Privacy copy is supplied and the shared approval gate passes. Remaining global gates include broader cross-component audit, hardware TPM validation on capable hardware, independent production MFA-key recovery, actual Narrator speech confirmation, and final owner acceptance.

## Dedicated Desktop leaderboard navigation · 2026-12-14

- Closed a direct navigation gap in the attached specification: user rankings now have their own Russian, authenticated Desktop navigation page rather than being nested under Achievements. The rank page keeps the existing server-backed period/direction filters, personal progression, and XP history; Achievements now focuses on awards and progress.
- Desktop Smoke passed, including new checks for the navigation label, route, and sign-in gate. `dotnet build src/AstatRadon.Desktop/AstatRadon.Desktop.csproj -c Release --no-restore` passed with 0 warnings and 0 errors. `git diff --check` passed.
- This is Desktop-only; Website and API production state were not touched. Remaining 0.5.0 blockers persist: owner-approved legal copy, TPM device validation, independent MFA encryption-key recovery, audible Narrator verification, full remaining cross-component/visual audit, and final owner acceptance.

## Gateway focus reporting follow-up · 2026-12-14

- Reproduced the previously reported focus mismatch on the isolated Desktop QA build: after clicking the email field and pressing Tab, the visible keyboard focus ring moves to Password, while the Windows UI Automation snapshot still identifies Email as the focused control. No credentials were entered and no sign-in was submitted.
- The evidence confirms a mismatch between visual focus and the automation provider's reported focus, but does not yet distinguish an app accessibility-peer defect from a Windows/automation bridge defect. No speculative focus workaround was added; implementation diagnosis and independent Narrator verification remain open.
- The same QA session confirmed the signed-out Profile gate and that the isolated QA build is on the application screen. No Website/API production state or user data changed.

## Dedicated Desktop account security navigation · 2026-12-14

- Added a separate Russian “Безопасность” destination to the Account navigation and account menu. It is gated through the existing account check and combines server-backed login history, trusted-device registration/revocation, active-session revocation, and the saved security-notification preference.
- Updated security actions to refresh the page they were launched from, so actions from the new Security destination do not unexpectedly return to general Settings. The existing Settings categories remain available.
- Desktop Smoke passed with new assertions for the dedicated localized/authenticated route, account-menu link, grouped security content, and navigation contract. The Release build completed with 0 warnings and 0 errors. `git diff --check` passed.
- This change affects Desktop only. No Website/API production state, account data, database, or running service was touched.

## Gateway keyboard focus recheck · 2026-12-14

- Rechecked the current isolated Desktop QA build with blank credentials. Pressing Tab moves the visible outline from Email to Password and then to “Показать пароль”; the UI Automation snapshot continues to report Email as focused after both transitions. No account data was entered or submitted.
- Recorded the focus-report mismatch in `docs/PLATFORM_OVERHAUL_0.5.0.md`. The evidence is from the Windows UI Automation snapshot and does not prove what Narrator speaks. Narrator output remains unverified; no speculative focus workaround was made.

## CTF hint quality follow-up · 2026-12-14

- Live `/academy/ctf.json` confirmed the hard authentication-pattern challenge's visible hint disclosed `password-spray`, its expected answer. Reworded it to direct learners to compare unique account and fingerprint counts without naming the classification; kept the canonical Website catalog and legacy mirror identical.
- Strengthened `test-ctf-five-tiers.cjs` to require evidence-focused wording and forbid the answer in the hint. The full Release solution build passed with 0 warnings/errors, ServerChecks and Desktop Smoke passed, and all 54 Website/Control Center scripts passed. The source change was initially local; its subsequent static-only production publication is recorded below. API and database state were not changed.

## Current Desktop QA build mismatch · 2026-12-14

- The running `artifacts/monitor-qa-20261214` window's sidebar omits the current-source `Рейтинг пользователей` and `Безопасность` destinations. Current-source Desktop Smoke checks both routes, but the live screenshot is from a stale QA artifact and cannot serve as visual acceptance of the latest branch. Rebuild and visually recheck a fresh isolated QA package before closing Desktop acceptance.
- The stale session remained in guest mode; no lesson answers or account data were submitted.

## Fresh Desktop QA package · 2026-12-14

- Built and launched the isolated `ctf-hint-qa-20261214` package. Visual and UI Automation review confirmed the current sidebar includes the dedicated “Рейтинг пользователей” and “Безопасность” pages, and the Academy challenge hint now asks learners to compare unique account and fingerprint counts without disclosing the classification.
- Signed in with the user-provided QA account to verify the production Gateway flow; authentication succeeded. The app displayed “Admins” / Administrator, matching the privileged QA identity recorded in the earlier multi-display verification. I treated it as a privileged test account, did not open administration pages or submit challenge answers, and signed out. Member-level acceptance requires a separate least-privilege fixture.
- The package reports Desktop version 0.5.0 and Beta 0.5.0 in the catalog. GitHub Quality run #540 for `c6d34cf` completed successfully. This was isolated UI QA only; no production Website/API assets, account settings, or data were changed. Paired 0.5.0 release gates remain open.

## Static Website CTF hint correction · 2026-12-14

- Published the corrected `/academy/ctf.json` as a static-only site root after CI #540 passed. The immutable new root differs from its predecessor only at that file. Root-only backup `/srv/astatradon/backups/site-ctf-hint-20261214r1` and its SHA-256 manifest verify; rollback points to `/srv/astatradon/releases/site-20261214-workspace-safe-preferences-r1/root`.
- The live catalog returns HTTP 200 and exactly matches source SHA-256 `ABEEE92F3746114B296CD96EFECA54D901A39BEB90E64FC56CB63EE8837EF19B`; the answer is no longer present in the hint. All 17 public route checks, API health, service health, release-catalog parity, and `nginx -t` passed. API restart count remained 0; API, PostgreSQL, account data, Nginx configuration, release catalog, and Desktop package were unchanged.
- `/terms/` and `/privacy/` still return 404, so the complete paired 0.5.0 release remains gated. The static CTF correction does not close that gate.
## Verification continuation · 2026-12-14

- Fresh local verification passed: all 46 Website regression scripts; the complete Desktop Smoke suite (including multi-monitor work-area placement, privacy-preserving local tooling, accessibility wiring, and recovery protections); and ServerChecks in database-degraded mode. A first ServerChecks process ended abnormally after its startup/probe phase; an immediate clean rerun exited 0 and completed the authentication failure-path checks. Treat only the successful rerun as passing evidence.
- `git diff --check` passed. No source, production Website/API, database, account, or release-catalog changes were made in this verification pass.
- Full 0.5.0 acceptance remains open: TPM runtime validation, independent MFA key recovery, spoken Narrator confirmation, approval of legal document text/routes, end-to-end owner acceptance, and paired release publication gates. The automated test suite does not satisfy those external acceptance items.

## Public release gate recheck · 2026-12-14

- Fresh read-only public preflight returned HTTP 200 for 17 of 19 required routes, including both `ready` health endpoints; the public API release catalog still matches the Website download manifest (149,011,451 bytes; SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`).
- `/terms/` and `/privacy/` both returned HTTP 404. The preflight therefore correctly failed with exactly these two issues. Local legal drafts are explicitly unapproved; do not publish them as accepted policy without owner/legal approval. The production Website, API, database, accounts, and release catalog were not changed.

## Desktop authentication failure-path hardening · 2026-12-14

- Both standard sign-in and restricted-account retry now defer session persistence until profile loading succeeds. If the profile request or local profile setup fails after authentication, the Desktop clears the in-memory session, cached authenticated UI state, and protected session vault before reporting failure.
- The Desktop Smoke suite passed after adding a regression assertion for this path. This is a local Desktop change only; no production Website/API, account, or release catalog was changed.

## Gateway registration consent layout · 2026-12-14

- Gave the Terms and Privacy checkboxes explicit accessible names, spacing, and Tab order; moved the document links and submit button below both consents. Shortened the visible link captions so they fit on one line while retaining the full document description for accessibility.
- The first QA package used an older Startup launcher because the portable package script was given a previously built launcher folder. Built the current launcher with `scripts/Build-Startup.ps1 -VersionName registration-layout-final-20261214 -Inspect` and passed it explicitly into the fresh portable build.
- Visual QA of the new package shows both separate consent boxes, one-line document links, and the submit button below them. The connected-platform status was visible. The form remained blank; neither consent was checked and no account was created. Keyboard traversal was not confirmed in this pass because Windows accessibility/input capture became unavailable.
- `Build-Startup.ps1 -Inspect`, Desktop Smoke, and `git diff --check` passed. The isolated package is `artifacts/AstatRadon-0.5.0-registration-layout-final-20261214-win-x64.zip` (SHA-256 `351AB88EB7C9FE4208C87C39D5111A4C2DBB312CC8B89C4542544A802BE07CE8`). This is local QA output, not a signed/public release. No production service, account, Website, API, database, or release catalog was changed.
- Commit `f59656752bbf70896578c7222555787ea64dc45e` was pushed to GitHub. Quality run #579 (`49293470422`) passed the Windows Release/regression job and PostgreSQL community authorization integration.

## Desktop file signature localization · 2026-12-14

- The bounded local file signature inspector returned English display names for PNG, JPEG, GIF, PDF, ZIP, Windows PE, ELF, and RAR files. Replaced these with Russian names while retaining the standard format abbreviations and existing byte-signature detection behavior.
- Added a Desktop Smoke regression check that covers every supported display label and forbids the known English strings. Release Smoke passed (167 checks, exit code 0); `git diff --check` passed. This is Desktop-only; Website and production data were unaffected.
## Desktop QA artifact freshness · 2026-12-14

- GitHub Actions Quality run `49295919145` passed both Windows release/regression and PostgreSQL community authorization jobs for commit `a2d71623f8bb8291dfc8d231eb255cee530f9e53`.
- A guest-mode visual spot check was made against the already-open `artifacts/monitor-qa-20261214` executable (SHA-256 `B1F1E38D45589CE3C6DA846B658C1A2381AD116E84B89C631630AF6D19EC13B8`, file timestamp 2026-12-14 07:54 UTC). It showed the Settings sign-in gate, but that binary predates the current source checkout and is not valid evidence against the current guest Settings implementation. Current source Smoke guard and CI pass verify that local Settings remain available to guests; fresh packaged visual confirmation is still pending. No login, network tool, preference change, or account data mutation occurred.
- This Desktop-only verification note does not change Website assets. The paired production release remains gated; no main-site deployment was made.

## GitHub CI · Control Center compression parity · 2026-12-14

- GitHub Actions Quality run `49300995056` passed for commit `ed3c31177ea4033dc0a1fbafffa8e6065133307d`: Windows Release build, NuGet advisory check, ServerChecks, Desktop Smoke, legal release guard, Website/Control Center regressions, and PostgreSQL community authorization integration all succeeded.
- This confirms the compressed Control Center asset parity fix and regression coverage. It does not close external 0.5.0 acceptance gates; no production site, API, database, release catalog, or user data was changed.

## Secondary-display narrow-window acceptance · 2026-12-14

- Used Windows Snap on the isolated current-source guest Settings QA window (window ID `6948318`) on the secondary QA display to inspect the approximately half-width layout. At this width the context pane is removed, navigation remains scrollable, and Overview cards plus Arsenal category/tool cards wrap without horizontal scrolling or clipped content. Both pages navigated successfully in guest mode.
- Restored the window to maximized and returned it to Settings. The local “remember window size” preference is enabled again. No tool was run, no credentials or user data were entered, and no server/API request or setting change was made beyond temporarily toggling and restoring the test preference.
- This confirms narrow-width visual behavior for Overview and Arsenal only. Other pages, DPI scales, and accessibility announcements remain outside this check; release acceptance remains open.

## Gateway screen and route-authorization recheck · 2026-12-14

- On the available QA display, the isolated Gateway registration screen rendered correctly. Switched to the sign-in view and moved keyboard focus from Email toward Password; the app displayed its Caps Lock warning. The UI Automation snapshot returned no focused element/tree for this window, so this does not verify Narrator speech or resolve the previously observed accessibility-provider mismatch. No credentials were entered and no form was submitted.
- `scripts/Test-CommunityRouteInventory.ps1` passed: all 81 Community and 67 Program.cs method/path routes map one-to-one to explicit authorization probes. This is source-level classification coverage; the latest PostgreSQL integration evidence remains the GitHub Quality runs already recorded above.
- The Gateway window was left on the blank sign-in screen. No Website/API production assets, server state, account data, or local user data changed.

## VPS and public preflight recheck · 2026-12-14

- Fresh fingerprint-pinned SSH found the approved five staging-copy paths already absent, active API/Nginx/PostgreSQL services, 1,205,892 kB available memory (~1.15 GiB), no swap, and 41,499,045,888 bytes free on `/`. Active API and Website symlinks point at the 2026-12-14 releases. No cleanup or production mutation was needed.
- Read-only public preflight passed 17/19 routes; both health endpoints are ready, and the API/Website Beta 0.5.0 catalog agrees at 149,011,451 bytes and SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`.
- `/terms/` and `/privacy/` remain HTTP 404. Their local versions are unapproved drafts, so legal publication remains blocked. No credentials or key material were recorded, and no production state changed.

## CI verification · 2026-12-14

- GitHub Actions Quality run #590 (`49304638905`) passed for commit `84c37b4d73b3bd52ad7b5afce444afe19c20a2c5`: PostgreSQL community authorization integration, Windows Release build, NuGet advisory scan, ServerChecks, Desktop Smoke, legal release guard, and Website/Control Center regressions.
- The run verifies the documented source checkpoint; it does not close the unapproved legal-page, TPM hardware, independent MFA-key recovery, Narrator speech, or final owner-acceptance gates.
## Shared strict TLS certificate policy · 2026-12-14

- Centralized the two custom certificate-validation callbacks in `TlsCertificatePolicy`; both still accept only `SslPolicyErrors.None`. Added direct Smoke checks covering no error, name mismatch, chain error, missing certificate, and combined errors.
- `dotnet run --project tests/AstatRadon.Smoke/AstatRadon.Smoke.csproj -c Release` completed successfully, including the new policy check and existing Desktop regression suite. The preceding GitHub Quality run #592 passed Windows Release/regressions and PostgreSQL community authorization integration; CI for this exact follow-up is pending.
- Desktop/Infrastructure source only; Website assets and production services/data were not changed. Legal routes, TPM runtime, independent MFA key recovery, spoken Narrator output, broader acceptance, and paired release gates remain open.

## Authorized TLS probe DNS pinning · 2026-12-14

- The authorized TLS probe now resolves the scope hostname once and connects only to an address from that resolution, while preserving the original hostname for SNI and certificate-name validation. It tries the returned addresses without doing a second DNS lookup.
- Added an executable loopback test that injects a deterministic resolver and confirms one resolution and a connection to its exact returned address. The full Desktop Smoke run passed, including this regression.
- GitHub Quality run #594 (`49311201555`) passed Windows Release, server security, Desktop Smoke, legal gate, Website/Control Center regressions, and PostgreSQL community authorization integration for commit `546a3558553370b5b0dbfec9179efd20af46cf63`. Website assets and production services/data were not changed; broad 0.5.0 acceptance remains open.
## Workspace Evidence Vault buffer cleanup · 2026-12-14

- The Website Evidence Vault's PBKDF2 input bytes, decrypted/encrypted plaintext buffers, temporary metadata, and the password field are now cleared after use, including failed decrypts and size mismatches. The dialog prevents accidental closure while an operation is running. Added tests for buffer wiping, input-size integrity, UI cleanup, and exact API-served asset parity.
- API Release build passed with zero warnings/errors; all 46 Website regressions passed locally. Website/API mirrors are synchronized. GitHub CI and live static-site publication with a verified backup and rollback target are pending. The change does not alter account data, API behavior, or release metadata.

## Desktop settings localization and QA release candidate · 2026-12-14

- Localized the URLhaus and ThreatFox API key field names in Russian and added Smoke coverage. Smoke passed; the isolated Desktop Release build completed with zero warnings and errors.
- Created the QA-only portable archive `artifacts/AstatRadon-0.5.0-settings-localization-qa-20261214-win-x64.zip` (149,586,610 bytes; SHA-256 `A5CC1F8E4BE3C2D400BFC599FF9F012871695DBADF97F58685F3AA017F1BAF1C`).
- GitHub Quality run #601 (`49319666662`) passed the Windows Release/regression and PostgreSQL community authorization integration jobs.
- The Website release-candidate builder refused to create a public candidate because Terms and Privacy pages are not approved. Production Website/API remain unchanged, and the QA archive is not the published download. Legal approval, release acceptance, hardware-specific TPM, independent MFA key recovery, and Narrator speech remain open.

## Portable package guard checks · 2026-12-14

- The startup-manifest test passed: an optional Server directory may be omitted, while a missing required Desktop directory fails clearly.
- The third-party-notice test passed: NuGet license expressions/files, notices, project URLs, and copyright are carried into packages, while missing declared license files are rejected.
- No production change was made; public Website candidate creation remains gated on owner-approved legal copy.

## Public preflight after QA archive build · 2026-12-14

- Read-only release preflight passed all 17 non-legal routes; both health endpoints are ready. Website and API release metadata match at 149,011,451 bytes, SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`.
- The only failing routes are `/terms/` and `/privacy/` (404), because local legal copy remains unapproved. Production was not changed; the new Desktop archive is QA-only.

## Fresh multi-surface validation · 2026-12-14

- The complete ServerChecks suite passed, including fail-closed database-degraded behavior and strict trusted-device IP normalization. Desktop Smoke passed, including accessibility, multi-monitor work-area, security, and local-data regression checks. All 46 Website/Control Center regression scripts passed.
- The full Release solution build passed with 0 warnings and 0 errors using an isolated output directory. The standard output directory was locked by an already-running QA Desktop process; the isolated build avoided closing or disturbing any QA window.
- A read-only UI Automation probe against an older Gateway process reported accessibility state unavailable. This does not resolve Narrator speech or establish current-source visual acceptance. No credentials were entered and no account, server, or production Website data changed.
- Built a fresh QA-only portable 0.5.0 Windows x64 archive at `artifacts/AstatRadon-0.5.0-validation-20261214r1-win-x64.zip` (149,586,829 bytes; SHA-256 `39F9255C29E6BB52F3AC2BC0F745DD7314EEE1431261C3C5BD3B4439BA871805`). Startup manifest and third-party notice checks passed; the package has no PDB files and includes the required startup manifest and licenses. It is not the public download.
- GitHub Quality run #610 passed Release build, server security, Desktop Smoke, legal release guard, Website/Control Center regressions, and PostgreSQL community authorization integration. Live read-only preflight confirmed 17 nonlegal routes and health endpoints ready, with Website/API release metadata in sync. `/terms/` and `/privacy/` still return 404 because their local drafts are unapproved.
- Public release gates remain open for owner-approved Terms/Privacy copy, TPM hardware validation, independent MFA key recovery, Narrator speech, broader acceptance, and final owner approval. No production Website/API state changed.

## Workspace tool progress and cancellation · 2026-12-14

- Added an explicit Cancel control and accessible progress indicator to long-running Workspace tools. Closing a tool dialog also cancels its active operation.
- File inspection and EXIF reads now use cancellable FileReader operations and report per-file progress. Shared intelligence API calls receive a per-run cancellation signal and retain their 16-second timeout. Regex Worker computations now terminate when cancelled.
- Kept the Website and API-served Workspace sources byte-for-byte synchronized. Updated regression expectations for the cancellable flow.
- JavaScript syntax check, all 46 Website and 9 Control Center regression scripts, and Website/API source parity checks passed. Added a focused Worker-cancellation lifecycle regression. Production Website/API remain unchanged; this is a feature-branch development update.
- GitHub Quality run #623 (`49348532911`) passed Release build, server security, Desktop Smoke, public release guard, Website/Control Center regressions, and PostgreSQL community authorization integration for commit `147070d9aa116e2659347e38f9beab1b83da0f22`.
- GitHub Quality run #624 (`49349494335`) passed the same full CI matrix for the progress-log update. A fresh, read-only visual/UI Automation check of the current-source 0.5.0 Desktop confirmed the Russian navigation and Settings controls render and expose accessibility names in guest mode; no settings or account data changed.

## CI and QA display recheck · 2026-12-14

- GitHub Quality run #633 (`49359389605`) passed for current HEAD `0445808954de0b0d241afcc833ee669dd456a4a8`. Both Windows Release/regression and PostgreSQL community authorization integration jobs succeeded, including the public legal release guard and comprehensive API suite.
- A read-only screenshot of the current-source 0.5.0 Desktop showed the guest Settings page on the separate QA display at 1904×1032. The 32-inch YouTube display was not selected or manipulated. No UI input, account action, setting change, or data mutation occurred.
- This confirms the latest committed CI and one visual state only; it does not close the remaining full feature/role audit, spoken Narrator, DPI/resize, TPM, legal approval, MFA-key recovery, or release acceptance gates.

## Fresh Desktop QA package and guest visual check · 2026-12-14

- Built a portable Desktop package from the latest source into isolated output directories: `artifacts/AstatRadon-0.5.0-display-qa-20261214-win-x64.zip`, 149,587,014 bytes, SHA-256 `79F9F256E5D8C5DC49226BAFF1D77234881751D8A36BE5813DF8DF49910B249D`. Startup manifest and third-party notice guards passed; the package excludes PDB files.
- The complete Desktop Smoke suite passed, including dashboard achievement display mapping, Gateway, guest authorization, session cleanup, DPI/work-area clamping, and accessibility declarations. The current-source package opened to Gateway, confirmed the HTTPS platform connection, and displayed the Russian Arsenal catalog in guest mode on the QA display.
- An earlier Overview screenshot showed English achievement titles, but its source executable predates the achievement localization commit. That observation is not evidence of a current-source defect. Dashboard runtime rendering remains unverified because the available test account resolves to an Administrator role; no administration page or operation was accessed, and the session was signed out.
- This is a local QA package only. The public Website/API release remains gated; no production Website/API, account, database, or release catalog was changed.

## Support category localization · 2026-12-14

- Localized the six canonical support ticket categories in Desktop ticket cards while preserving the English API keys; added reverse mapping for localized values.
- Extended Desktop Smoke assertions for the mapping and UI wiring. The full Desktop Smoke suite passed, and `git diff --check` reported no whitespace errors.
- This Desktop-only change does not alter Website/API behavior or production data. The separate Website/API release gates remain open.

## System Status history localization · 2026-12-14

- The System Status history cards previously displayed raw English component names and status values even though the current status cards already used the shared Russian mapping. History now uses the same component/status display map and preserves unknown future values.
- The full Desktop Smoke suite passed with source-wiring assertions for both mappings. No Website/API or production data changed.

## Roadmap Control Center localization · 2026-12-14

- Localized Roadmap category, status, and priority labels in the Owner Control Center form and list with the shared Website Russian dictionary. Canonical values remain explicit option values and are still sent unchanged to the API.
- Updated and synchronized the API-served HTML/JavaScript copies and regenerated Website/API gzip and Brotli variants. All 46 Website regression scripts, the dedicated capability-gating test, JavaScript syntax check, compression/source parity checks, and `git diff --check` passed.
- Production SSH preflight confirmed the expected active immutable site root, available storage, active Nginx/API/PostgreSQL services, and API health `ready`. Published the tested static-only change with a verified root-only backup and rollback target. Live hashes match the candidate; the public preflight passes every nonlegal route and release-manifest parity, with only the known unapproved `/terms/` and `/privacy/` routes still returning 404. Deployment details are in `docs/SITE_DEPLOYMENT.md`.
- GitHub Quality run #638 (`49364509237`) passed for the published source commit. The broad 0.5.0 audit and its legal, hardware, MFA recovery, accessibility, and final acceptance gates remain open.
- Academy local progress now validates stored data and refuses to overwrite corrupted, oversized, or inaccessible browser storage. The new focused regression and JavaScript syntax checks pass; the full Website/Control Center set passed all 56 scripts. Production static Website deployment completed at site-20261214-academy-progress-preserve-20261214r1; GitHub Quality run #647 passed. The full formal release remains gated on /terms/ and /privacy/ (HTTP 404).

## Desktop minimum resize width · 2026-12-14

- The live shell allowed manual resizing below the width that its three-column header could support. `ShellLayoutPolicy` now defines a 760-DIP minimum; the Desktop applies it through the active `OverlappedPresenter`, converting to physical pixels from the current XAML rasterization scale and refreshing after monitor/scale changes. Saved dimensions below the minimum are rejected, and the resize-save handler no longer records undersized values.
- Added DPI-scale and invalid-scale policy assertions plus source-wiring checks to Desktop Smoke. The full Smoke suite passed. The Release Desktop build passed with zero warnings and errors in an isolated output directory because a separate existing QA instance held the normal build output open.
- On the current-source QA copy, Windows stopped resizing at approximately 956 physical pixels on the scaled display (about 760 DIP). The guest Arsenal header and controls remained in bounds; vertical navigation scrolled, and context remained hidden at that width. The test copy was returned to full size and closed. No account or production data changed.
- This closes only the minimum-width resize case. Broader DPI, monitor migration, keyboard, Narrator, feature/role, and full 0.5.0 release acceptance remain open. No Website/API files or production services were changed.

## Guest access boundary visual check · 2026-12-15

- On the isolated current-source Desktop QA package, the unauthenticated Nexus route displayed “Нужен аккаунт ASTAT” and offered to open Gateway. The local Investigations page remained available and disclosed that cases stay on-device, new Evidence Vault copies are DPAPI-protected and scoped to the current Windows profile, and those files need separate backup from SQLite.
- Checked on the secondary QA display at 1906×1033. No case, note, or evidence was created; no credentials were entered; no account or production data was changed. Navigation changed only within the local QA app.
- This confirms two guest-mode route boundaries and the local-data disclosure. It does not replace authenticated Community flows, broad feature/role/viewport acceptance, or the remaining TPM, MFA-key recovery, Narrator, legal, and release gates.

## Production preflight and CI confirmation · 2026-12-15

- Fingerprint-pinned, read-only SSH found the five specifically approved legacy staging paths absent under `/srv/astatradon/staging`, so no deletion was performed. Active targets resolve to `/srv/astatradon/releases/site-20261214-intelligence-graph-zoom-r1/root` and `/opt/astatradon/releases/api-20261214-direct-messages-r1`. API, Nginx, and PostgreSQL are active; API restart count is 0. Root has 39,933,936 KiB available; `MemAvailable` is 1,178,504 KiB and swap is absent.
- Public `/health` and `/api/health` returned `ready`. `/download/release.json` and `/api/releases` both advertise Beta 0.5.0 at 149,011,451 bytes with SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`. `/terms/` and `/privacy/` both still return 404, so approved legal copy remains a release gate. No production service, file, database, or release metadata was changed.
- GitHub Quality run #694 (`49422796239`) passed on commit `b739656ae136fd21e671a95a0b86e74bfc2cc61b`: Windows Release build, NuGet advisory check, ServerChecks, Desktop Smoke, legal-gate enforcement, Website/Control Center regressions, API route inventory, comprehensive Community API integration, and PostgreSQL direct-message/closed-channel authorization. Automated checks passing does not approve the paired production release.

## Arsenal completion status follow-up · 2026-12-15

- Corrected the Arsenal completion status for common network tools and changed the unclassified-operation fallback from the inaccurate “local analysis” claim to a neutral completion message.
- The full local `AstatRadon.Smoke` suite passed after the source and regression assertion changes. Current-source guest-mode UI verification on the secondary QA display confirmed DNS resolution for `example.com` and the visible “Готово · системный DNS” status.
- The public Website/API package was not changed because this Desktop-only update is not a matched release, and the legal-route release gate remains open. The source and verified candidate are in the draft PR; CI for the latest source is pending. Keep production unchanged until release gates close.
- Built and checked `artifacts/AstatRadon-0.5.0-arsenal-status-20261215-win-x64.zip` from this source: 149,589,343 bytes, SHA-256 `1F11753325B1E47317CC7C777B93712E58C1C5D598770CA4F7200166ED2ABC11`; 818 file entries verified against the package folder, no mismatches, and no PDBs. Candidate remains unpublished pending the matched-site/legal gates.


## HTTPS/TLS QA and CI · 2026-12-15

- Current-source packaged Desktop HTTPS/TLS check against astatradon.online returned HTTP 200, trusted Let's Encrypt certificate through 2027-02-26, one DNS address, and all six checked security headers; response body was not read. Completed in the current-source QA app on the secondary display.
- GitHub Quality run #712 (49430438245) passed Windows release build/regression and PostgreSQL community authorization integration on 2e95b703a7add2ed4b8a350491fe3238142fd8ed.
- This does not close the open legal, hardware, broad role/viewport, and final release-acceptance gates; production files/services were not changed.

## Repeated passive performance sample · 2026-12-15

- Measured the current-source 0.5.0 Arsenal QA process at seven five-second intervals (30 seconds total) without interacting with the app. Working set stayed at 156.3 MiB; private memory ranged from 88.1 to 88.2 MiB; cumulative CPU changed by 0 seconds.
- Recorded as a separate sample from the earlier process/build; no direct before/after regression claim is made. Startup latency, active tool workloads, long lists, repeated sessions, and network profiles remain open. No account or stored data was changed.

## Desktop dialog theme consistency · 2026-12-15

- Set every Desktop `ContentDialog` to the platform's dark theme and applied the same theme to transient text-entry controls in prompts and device-trust flows. This fixes the light native dialog/input appearance inside the dark application.
- Added a Smoke guard requiring every `ContentDialog` initializer to specify `ElementTheme.Dark`, including a focused assertion for the generic prompt input.
- Release Desktop build succeeded with 0 warnings and 0 errors; the full local Desktop Smoke suite passed. GitHub Quality run #728 (`49436042981`) passed both Windows release/regression and PostgreSQL community authorization jobs for source checkpoint `c07e954f335f54ed8e9ba5ee6e8f204a7f39de52`.
- No account data, Website/API assets, or production services were changed. Full visual modal retest and broader DPI/accessibility/release acceptance remain open; the paired public release stays gated.

## Desktop popup input visual regression · 2026-12-15

- A focused check found that setting each input's dark theme still left the focused text box in a ContentDialog white. Added application-level WinUI input-state resources for popup trees and explicit dark surface, readable text, and border brushes to every Desktop text input and selector.
- Rebuilt the isolated QA package with 0 warnings and 0 errors. The full local Desktop Smoke suite passed, including guards for all 63 text inputs/selectors and the focused popup resource keys.
- Visual check on the secondary display at 1906×1033 confirmed the Investigations “Новый кейс” dialog has a dark input, readable text, and orange focus border. The dialog was canceled; no case or other data was written.
- Updated the acceptance matrix to record this limited evidence. Narrator, broader DPI/resize, role coverage, and the remaining cross-platform/release gates remain open. No account data, Website/API assets, GitHub production release, or production service was changed.

## Desktop input and selector names · 2026-12-15

- Added purpose-specific Russian UI Automation names to previously unnamed dynamic selectors and fields in Arsenal, WSL, news, role administration, moderation, ranking, support, and generic edit prompts. The shared investigation editor now uses its visible field label as its automation name.
- Extended Desktop Smoke to guard all 14 new names and every variable input/selector for a placeholder, header, or nearby UI Automation name; the check covers all 75 initializers. The isolated Release build completed with 0 warnings and 0 errors; the full local Desktop Smoke suite passed.
- Read the live Windows UI Automation tree on the isolated guest QA app: the Gateway email/password fields, Arsenal category selector, and catalog search expose their user-facing names. A source scan also confirmed all 75 variable input/selector initializers have a placeholder, header, or explicit automation name.
- All 47 local Website regression scripts passed with exit code 0. GitHub Quality run #738 (`49441593869`) passed its Windows Release/regression and PostgreSQL community authorization jobs for checkpoint `b08dc5413ebc3aed174ffc61b7b89e2d8f690d7b`.
- This is source-level and UI Automation evidence; actual spoken Narrator output still needs manual acceptance. Website/API assets and production were not changed.

## Desktop compact-width visual check · 2026-12-15

- On the secondary display, snapped the current-source guest QA app to a 960×1040 px window and inspected Arsenal. Navigation remained reachable by scrolling; the category cards, display filter, catalog search, and tool cards showed no horizontal clipping. Restored the window to its original maximized size afterward.
- The view was read-only: no sign-in, external tool launch, preference change, or data write. This is one compact-width spot check, not exhaustive DPI, resize, or role acceptance.
- GitHub Quality run #740 (`49442308928`) passed Windows Release/regression and PostgreSQL community authorization jobs for source checkpoint `ca8d98b4a7d314ef39655ad6084ef3f704d2ba68`.

## Profile visibility change · CI and release status · 2026-12-15

- The public display-name visibility control is implemented across Desktop, API, and Website Workspace. PostgreSQL integration verifies visibility for guests, other users, and the owner, and confirms older clients retain their prior public default without changing unrelated profile visibility.
- GitHub Quality run #772 (`49456464244`) passed Windows Release/regression and PostgreSQL integration on source checkpoint `f4811d79452e344780c740246374c2aa70b6402d`. Documentation checkpoint `1bd27dcf1d88d415daac871ef7a62a2afc8c05b3` then passed full GitHub Quality run #774 (`49456888492`), including Windows Release build, ServerChecks, Desktop Smoke, legal gate, Website regressions, and PostgreSQL integration.
- The source and acceptance evidence are pushed to PR #59. No production deploy or release was performed; approved legal pages and remaining manual acceptance are still open.

## Profile privacy candidate spot check · 2026-12-15

- Built isolated Windows x64 candidate from source checkpoint `f4811d79452e344780c740246374c2aa70b6402d`; archive `artifacts/AstatRadon-0.5.0-profile-privacy-20261215-qa.zip` is 149,592,281 bytes with SHA-256 `07EDE3E3291EF02A786B6143AD56664EEC553765E86DA7E329BB9E0278B98163`.
- Opened the candidate in guest mode on the secondary 1920×1080 display and confirmed the Gateway-to-guest transition, explicit guest-only session state, and Arsenal layout at 1280×720. No credentials were entered, no network tool was run, and no account or server data was changed.
- GitHub Quality run #776 (`49457433726`) passed for documentation checkpoint `cdb252eb7b5578fc37047561287b8dacd82a15e6`. This reran Windows Release, security, Desktop Smoke, legal-gate, Website/Control Center regression, and PostgreSQL community authorization jobs.
- This candidate spot check does not exercise the authenticated profile editor or all pages/roles/DPI settings. Production publishing remains gated by approved Terms/Privacy pages and final acceptance; TPM runtime, independent MFA key recovery, and spoken Narrator confirmation remain open.

## Profile editor focused-input theme correction · 2026-12-15

- Fixed the focused display-name input in the authenticated profile editor: the popup-scoped text-control resources now preserve the dark surface, readable foreground and placeholder, and orange focus border.
- Built a fresh isolated Windows x64 candidate from the current worktree: `artifacts/AstatRadon-0.5.0-profile-dark-input-qa-20261215.zip` (149,592,343 bytes; SHA-256 `CA76273CB918CAE19EC334729DB6E0E3B32EFAC160BF4B02E76CD5371FB77227`). Desktop Smoke passed after adding a source guard for popup-scoped focused-state resources.
- On the 24-inch secondary display, signed into the designated test account, opened the profile editor, and visually confirmed the focused display-name field remains dark with a clear orange outline. Cancelled without saving and signed out; no profile data was changed.
- GitHub Quality run #780 (`49460162725`) passed the Windows Release build, NuGet advisory check, ServerChecks, Desktop Smoke, legal-gate verifier, Website/Control Center regressions, and PostgreSQL community authorization integration for commit `641faf9ea723d20ae68c2ed67a8ca8cbf2c41f22`.
- Follow-up documentation checkpoint `b79886bb93095148fc013228a280097e9d64f11a` passed GitHub Quality run #782 (`49460629701`) with the same Windows and PostgreSQL jobs green.
- This does not close full profile-role/accessibility acceptance or the other 0.5.0 gates. Website/API assets and production data were not changed; approved legal copy and final owner release approval are still required before publication.

## Guest Overview and Forum viewport spot check · 2026-12-15

- Rechecked the isolated guest Desktop candidate in a 1280×720 window. Entered guest mode without credentials, confirmed the Overview welcome state, quick actions, and two-column dashboard widgets, then opened Forum and confirmed its explicit Gateway sign-in prompt. The side navigation scrolled independently from page content.
- No account, local investigation, server state, or production data was created or changed. This is one guest-mode viewport sample, not exhaustive role, DPI, or page coverage.
- GitHub Quality run #784 (`49461163314`) passed both Windows Release/regression and PostgreSQL community authorization jobs, including Website/Control Center regressions and direct-message/closed-channel authorization integration.
- No Website/API assets or production release data were changed. Production deployment remains gated by approved Terms/Privacy copy and final release acceptance.

## 2026-12-15 · QA profile isolation

- Implemented the explicit `--qa-profile` override across Desktop and Startup-owned local stores. Existing default profile paths remain unchanged.
- Added Smoke checks for default-path preservation, both argument forms, traversal/duplicate rejection, no directory creation, and Startup forwarding.
- Isolated Release builds for Desktop, Startup, and Smoke completed with 0 warnings/errors. Desktop Smoke and ServerChecks passed. The default solution build hit an open-file lock from a running Desktop process; no running copy was stopped.
- The overarching 0.5.0 goal remains active; production release is still gated by manual acceptance and legal/security prerequisites.

## Clean QA profile first-launch schema fix · 2026-12-15

- Fresh-profile UI verification exposed that `MainWindow.InitializeWorkspaceAsync()` read the saved window-size setting before creating the local SQLite schema. Existing profiles concealed the ordering bug.
- The Desktop now initializes `LocalStore` before its first setting read, and Smoke guards enforce that ordering.
- Isolated Release builds for Desktop and Smoke passed with 0 warnings/errors; Desktop Smoke passed. A fresh fixed candidate launched with `--guest-offline --qa-profile codex-overhaul-fixed-20261215` and reached Arsenal in guest mode without the prior missing-`settings`-table error.
- The test used its named QA profile. No credentials were entered and no production website, API, account, or default application profile was changed. GitHub Quality run #853 (`49486694212`) passed on source checkpoint `9716fda550da8bd5621c506a84faddbe87f369d1`: Windows Release, ServerChecks, Desktop Smoke, legal-gate verifier, Website/Control Center regressions, and PostgreSQL API/community authorization integration.
- Follow-up read-only UI acceptance on the fresh fixed QA window confirmed guest status, rendered Academy and Arsenal, and opened/closed the DNS tool help. Arsenal loaded without the earlier missing-`settings` SQLite error; help disclosed that the entered domain is sent to the Windows DNS resolver. Returned to Academy without submitting a challenge answer or changing account, favorites, or history. An older still-running QA package continues to show the historical schema error and is not the fixed candidate.
- This verifies clean-profile first launch only; broader release acceptance and the existing legal/security gates remain open.

## Guest navigation acceptance · 2026-12-15

- In the isolated clean-profile guest session, visually checked Overview, Nexus, Forum, News, and Academy. Overview showed local-only investigation widgets and explicit guest/session status. Nexus, Forum, and News each showed a clear account-required state with a Gateway action. Academy listed nine courses and its offline training challenges, marked progress as local while server progress is unavailable.
- No account was used, no form was submitted, and no server or production data was changed. This is a guest-route spot check at one window size, not full page, role, keyboard, DPI, or accessibility acceptance.
- GitHub Quality run #854 (`49487268513`) passed on documentation checkpoint `afe564867eb933b67036549c31f055afc3a08c77`, including Windows Release, ServerChecks, Desktop Smoke, legal-gate, website regressions, and PostgreSQL community authorization integration.

## Guest global-search spot check · 2026-12-15

- Opened global search from Academy, searched `OSINT`, and confirmed one local Academy result with its summary. The status explained that Forum, Nexus, and News require sign-in. Pressing Escape closed the search and returned focus to the Academy view.
- No account, query to the remote service, form submission, or persistent data change was involved. This validates one local query and close-key flow only; authenticated cross-module indexing and accessibility speech remain unverified.

## Guest global-search result navigation and CI · 2026-12-15

- On the isolated guest QA build on the 24-inch secondary display, searched for `OSINT`; the dialog reported one Academy result, zero source errors, and clearly stated that Forum, Nexus, and News require sign-in. Opening the result closed the dialog and left the user in Academy. No account login, external search, or user data change occurred.
- GitHub Quality run #858 (`49488639330`) passed both Windows Release/security/Smoke/legal-gate/Website regression checks and the PostgreSQL community authorization integration suite, including direct-message and closed-channel authorization checks.
- This confirms one guest search/navigation path and CI for the recorded source commit. Full cross-role/page acceptance, Narrator speech, TPM hardware acceptance, legal approval, and final release gates remain open. No production deployment or account/data change occurred.

## Live release preflight recheck · 2026-12-15

- Fresh read-only preflight: all 17 nonlegal public routes, both health endpoints (`ready`), the API release catalog, and the Website download manifest passed. The catalog and manifest remain exactly matched at 149,011,451 bytes and SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`.
- `/terms/` and `/privacy/` still return HTTP 404. The preflight exits with those two release blockers only. No production service, files, release metadata, account, or user data changed. Do not publish unapproved legal drafts.

## Global search result-count clarity · 2026-12-15

- Desktop global search renders at most 60 result cards. The status now says “Показано 60 из N результатов” when more matches exist, while retaining the simple total when all results are visible. This avoids implying that a truncated result list is complete.
- Added a Desktop Smoke regression for the visible-results limit and truncation wording. Smoke passed. The full solution build initially hit a lock from the already-running QA Desktop process; the process was left untouched, and the isolated Desktop Release build completed with 0 warnings and 0 errors.
- Only Desktop source and its regression guard changed; the public Website/API was not modified. No user or production data changed.

## Global search opens the selected course · 2026-12-15

- Academy results now retain the matching course ID and open that course's lesson view directly instead of only opening the Academy list. When a catalog item has no ID, search uses the same index fallback as Academy rendering.
- Added a Desktop Smoke regression guard for passing the result ID into Academy and opening the matching course. Isolated Smoke and Desktop Release build passed (0 warnings, 0 errors). A fresh GUI launch accidentally used the normal profile; it was closed without entering credentials or changing data, so runtime visual confirmation is still pending.
- This change touches Desktop and Smoke only; no Website/API source or production data changed. The full goal and release gates remain open.

## Portable Windows x64 candidate refresh · 2026-12-15

- Built the self-contained Windows x64 Desktop package from current source commit `2e7c07fdc89bf1477cc113a9fc688265201cb41d` into `artifacts/AstatRadon-0.5.0-global-search-course-20261215-win-x64.zip` (149,594,472 bytes; SHA-256 `3A4C772568F42435A700BCA311CB643BABAEF3CBFACBE4E194C0422B995BB3B0`).
- Verified 821 archive entries, all 543 Desktop manifest paths present with matching SHA-256, no PDB files, and packaged `AstatRadon.exe` present. The launcher was not interactively opened because this inspection could not confirm which physical monitor it would occupy.
- This is a local release candidate only. It has not been paired with a publishable current-source Website package, signed, installed, or deployed. Terms/Privacy publication and final owner acceptance remain open. No production service or data changed.

## Public release gate and Community route recheck · 2026-12-15

- Read-only production preflight passed all 17 nonlegal routes, both health checks (`ready`), and the API/Website release manifest comparison (149,011,451 bytes; SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`). `/terms/` and `/privacy/` both still return 404 and remain the only preflight failures. No production state changed.
- `scripts/Test-CommunityRouteInventory.ps1` passed: all 81 Community and 67 Program method/path routes map one-to-one to explicit authorization probes. This static inventory confirms probe coverage; it does not replace the integration authorization tests.

## Current-source portable candidate · 2026-12-15

- Built a fresh self-contained Windows x64 Desktop package from source commit `af6b7aba91d54dd592c2bbf61df076c2a4d0729d`: `artifacts/AstatRadon-0.5.0-current-af6b7ab-20261215-win-x64.zip` (149,594,424 bytes; SHA-256 `634BD9A89B99A734E6750CB5742596A5C9AED5DE5C5A134ECE580D6873766F0F`).
- Verified all 543 Desktop manifest file hashes against the archive, no hash mismatches, no PDB files, and a packaged launcher. The isolated launcher `--inspect` exited 0 without starting an account session.
- Re-ran focused Website checks: no dynamic `innerHTML` sinks in 28 canonical JavaScript files, and Evidence Vault encryption/decryption, wrong-passphrase handling, filename confidentiality, local-only processing, and cleanup tests passed.
- GitHub Quality run #875 (`49497044587`) passed both Windows release/regression and PostgreSQL community authorization integration jobs for this checkpoint.
- This remains a local Desktop candidate, not an installed or published release. A paired current-source Website build and production publication remain gated by unapproved Terms/Privacy pages and final acceptance. No production service, release catalog, account, or user data changed.
- 2026-12-15 forum API defense-in-depth: topic and post list handlers now set `Cache-Control: no-store` explicitly; isolated PostgreSQL integration asserts the header on both personalized reads. Shared middleware already set this for Bearer-authenticated requests, so no prior cache exposure was found. Local server build and PowerShell parsing passed; both GitHub CI runs passed for commit `2b6249c827dc0ac139307634767fb15240ebe2c3`. Production was unchanged.
- 2026-12-15 current-source package refresh: built `artifacts/AstatRadon-0.5.0-forum-interactions-20261215-win-x64.zip` from HEAD `37cc6c6b9ebf4f93090fa5ac0dfef0a77c0f7fdf` (149,595,686 bytes; SHA-256 `5CAA30F3A3060C1556DB24BE1917B76C17AFEBB885E7DEC35C38A81C5B0DE5F5`). All 543 Desktop manifest hashes match and the archive contains no PDB files. PR Quality run `49515496449` passed Windows and PostgreSQL jobs for this exact source. Interactive launch was deferred per the user's screen-use restriction; the Website candidate gate was not bypassed because Terms/Privacy approval is outstanding. No production service or data changed.

- 2026-12-15: Fixed historical claimability for the seasonal Winter Learner and limited Launch Cohort achievements. Eligibility uses event/account history, so late viewing does not forfeit a qualifying award. ServerChecks passed, including a regression guard and validation of all 64 catalog definitions/translations. Source is committed to PR #59; production publication remains gated by approved Terms/Privacy pages and final owner acceptance.

## ASTAT BLACK OPS — дополнительная глобальная цель

## Этап 1 — публичная информация (высший приоритет)

- [x] Русская и английская документация README, BLACK OPS, mission, architecture, roadmap, security, ethics, acceptable use, contributing, changelog и implementation status.
- [x] README: логотип, официальный сайт, миссия, достоверная история, архитектура, существующие функции и ограничения.
- [x] Перечислить все 25 модулей с точным статусом implemented / partial / planned.
- [x] Добавить публично безопасные реальные RU/EN скриншоты страницы BLACK OPS в `docs/assets/` и README; кадры захвачены из локального исходника, не содержат аккаунтов, личных данных или закрытых экранов.
- [x] Публичная `/black-ops/`: первый экран, анимированная сеть, миссия, подразделение, правила, 25 модулей, архитектура workflow, roadmap, доступ, безопасность, контакты через официальный Support, GitHub и обновления.
- [x] Главная страница, description, canonical, Open Graph, Schema.org, sitemap.xml, robots.txt и ссылки без обязательной регистрации.
- [x] Публичное объявление эксперимента опубликовано отдельными русской и английской страницами в исходниках; фактологические формулировки и structured data проверены. Live публикация ещё закрыта release gate.
- [x] Проверить RU/EN источники, отдельное объявление, структуру, метаданные, индексацию и desktop-scale визуальный предпросмотр.
- [ ] Проверить мобильные breakpoints, клавиатуру и экранный диктор.
- [x] Добавить компактную мобильную разбивку слогана на RU/EN страницах BLACK OPS; визуально проверить узкий headless-предпросмотр и закрепить RU/EN разметку focused regression test. Полная проверка устройства, клавиатуры и screen reader остаётся открытой.
- [x] GitHub description/topics проверены через публичный API 2026-12-22: описание `AstatRadon Intelligence Platform: Windows OSINT and digital forensics, with ASTAT BLACK OPS as an experimental direction.`; теги `cybersecurity`, `digital-forensics`, `ethical-hacking`, `incident-response`, `investigation-platform`, `osint`, `red-team`, `security-research`, `threat-intelligence`, `windows`.
- [ ] Собрать кандидат сайта и публичной документации; получить release-проверки и публиковать только после прохождения обязательных ворот.

## Этап 2 — закрытое подразделение

- [x] Серверная основа доступа: отдельная таблица членства не меняет административную роль аккаунта; доступ требует активного членства, включённой MFA и незаблокированного аккаунта.
- [x] Owner-only API назначения/отзыва и чтения истории; повторная аутентификация, MFA владельца и участника, обязательная причина, запись аудита и отзыв активных сессий при изменении.
- [x] Инвентаризация маршрутов и ServerChecks включают закрытые API; PostgreSQL проверяет выдачу/отзыв доступа, членство, MFA и разделение полномочий, а Desktop содержит рабочую вкладку BLACK OPS.
- [x] Вкладка BLACK OPS доступна в нативном Desktop и скрывается без серверного доступа.
- [x] Создать защищённую функциональную роль `BlackOperationsSpecialist` в отдельном каталоге, русское/английское название, `BOS`, цвет `#C1121F` и эмблему; назначение не меняет административную роль аккаунта.
- [x] Роль не наследует права администратора, модератора или Owner.
- [x] Owner-only серверное назначение и отзыв; self-assignment невозможен.
- [x] Обязательная MFA, повторная авторизация критических изменений членства и отзыв активных сессий при выдаче/отзыве роли.
- [x] Все 41 `/black-ops/*` endpoint проходят один capability guard; каждый guard в едином SQL snapshot проверяет защищённую роль, `AccessBlackOperations`, MFA, состояние аккаунта и конкретное полномочие. Отдельные полномочия материалов и пассивных lookup-инструментов реализованы.
- [x] История назначения и операций реализована; успешные scoped lookup-запросы записываются в журнал операции.
- [ ] Полный набор независимых IDOR/BOLA и конкурентных отзывов доступа ещё открыт. [x] Добавлена интеграционная проверка межоперационной привязки task/material UUID: участник операции A не может использовать task ID операции B для status mutation (403) или прочитать обсуждение material ID операции B (404). Полная матрица маршрутов и конкурентный отзыв доступа остаются открытыми. GitHub Quality [#1356](https://github.com/AstatRadon/AstatRadon/actions/runs/51236893947) passed Windows Release/security/Smoke/legal/Website checks and PostgreSQL integration, including cross-operation task/material ID binding.
- [x] Без роли публичное описание доступно, закрытые API и данные недоступны.

## Этап 3 — 25 модулей

- [ ] 01 Operation Center — черновики, приоритеты и статусы операций, история, одобрение запуска, приоритетные задачи с назначением/аудируемым переназначением участникам и отчёт реализованы частично; остаются открыты другие workflow-переходы и полная проверка процедуры.
- [ ] 02 Intelligence Transfer — sourced records, lead review, one encrypted attachment up to 1.5 MiB, SHA-256, and append-only attributed discussion are implemented; automated reference retrieval, expanded transfer, and certified evidence storage remain open.
- [ ] 03 Target Matrix — Desktop renders selectable typed entities and directed, color-classified relations with source/confidence detail; manually entered facts, hypotheses and leads only. External source discovery/enrichment remains open; entities and links support one-time independent review by another capable member. Full accessibility acceptance remains open.
- [ ] 04 Attack Surface Analyzer (только owned/authorized scope) — частично: ручной инвентарь, ревизии и пассивные DNS/CT зацепки для точного scope; автоматическое сканирование и проверка активов открыты.
- [ ] 05 Vulnerability Hunter (NVD/CVE/CVSS/CISA KEV/EPSS)
- [ ] 06 Exploit Laboratory (изолированные учебные среды)
- [ ] 07 ASTAT Terminal — частично: локальная read-only консоль доступна в BLACK OPS. Scope ограничен выбранной папкой; поддерживаются `help`, `pwd`, `ls`, bounded UTF-8 `cat` и SHA-256; shell, процессы, запись и сеть недоступны, traversal и reparse points отклоняются. Перед допустимой командой сервер повторно проверяет `UseTools`, активное членство и статус операции под блокировкой и записывает ключ команды с SHA-256 отпечатком папки; путь, аргументы, содержимое и локальный вывод не передаются. Журнал результата ограничен 100 командами в памяти. Реальная PostgreSQL-интеграция проверяет успешный запрос и аудит, неверный fingerprint, shell-команду, неучастника и отсутствие `UseTools`. Сервер не доказывает соответствие выбранной папки объявленному scope операции; удалённый терминал остаётся открытым.
- [ ] 08 Network Recon
- [ ] 09 Reverse Engineering Lab
- [ ] 10 Malware Analysis (статический анализ сначала)
- [ ] 11 Credential Security Lab (только собственные/учебные credentials) — частично: локальная проверка собственного пароля, самооценка, проверка метаданных и одно упражнение с фиксированным синтетическим PBKDF2 образцом; оценка реальных хешей/систем хранения, проверка утечек и энтропии открыты.
- [ ] 12 Web Attack Simulator (изоляция) — частично: локальные детерминированные модели SQL Injection, XSS, SSRF, IDOR и CSRF; полный интерактивный тренажёр открыт.
- [ ] 13 Digital Forensics
- [ ] 14 IOC Hunter
- [ ] 15 Red Team Simulator (только контролируемая лаборатория)
- [ ] 16 Operation Workflow — задачи, назначение, одобрение черновика и журнал доступны частично; сервер содержит семь последовательностей с зависимостями и аудитом: приём материала (4 шага), ручной триаж уязвимости точного CPE (5), пассивный DNS-триаж (4), планирование реагирования (4), форензик-сбор (5), статический разбор образца (5) и ответственная передача (5). Последние последовательности не запускают образцы и не отправляют данные автоматически; форензик-процесс не собирает данные с устройств и не устанавливает юридическую допустимость. Другие шаблоны и полная проверка workflow остаются открыты.
- [ ] 17 ASTAT Tactical AI (без автономного доступа/действий)
- [ ] 18 Tactical Communications
- [ ] 19 Black Vault — operation-scoped material metadata and SHA-256 submission/review/file custody events are API-verifiable; member-scoped upload/download stores one per-material attachment as separately keyed AES-256-GCM ciphertext (filename included), checks SHA-256, enforces 1.5 MiB, and audits transfer. Desktop has upload/download with digest verification, per-key usage counts, and lead-triggered per-file re-encryption with an auditable reason. Active and retained server key IDs are supported; production key provisioning, key recovery, bulk re-encryption/retirement, backup/restore, external anchoring, and immutable audit remain open. Additive startup migrations expand the legacy custody action constraint and add attachment key IDs.
- [ ] 20 Operation Report — конфиденциальный Markdown-снимок и серверные нумерованные версии с SHA-256, причиной и аудитом уже доступны. Сервер повторно хеширует содержимое при чтении, сравнивает хеши за постоянное время и прекращает выдачу всей истории при несовпадении; полнота отчёта, заверенная внешняя фиксация и неизменяемое хранение остаются открыты.
- [ ] 21 ASTAT SHADOW — частично: ручные DNS- и Certificate Transparency снимки для точно совпавшего элемента scope с отдельным подтверждением внешнего запроса, SHA-256 история, аудит и уведомления разрешённым участникам с MFA. Автоматический фоновый мониторинг не реализован.
- [ ] 22 ASTAT SPECTRE (предоставленный PCAP/PCAPNG) — локальные bounded summaries для classic PCAP/PCAP-NG, во время прохода поддержаны фильтры TCP/UDP/ICMPv4/ICMPv6, точный IPv4/IPv6 адрес и порт; проверка IP-длин, пропуск непервых IPv4/IPv6-фрагментов, выбранные DNS/HTTP/TLS поля и ограниченный IPv6 extension-header parsing; TCP reassembly, графики, полное декодирование и захват трафика остаются открыты.
- [ ] 23 ASTAT CERBERUS — частично: Desktop создаёт SHA-256 проверенную локальную копию образца и Windows Sandbox профиль с отключёнными сетью и host redirections и read-only mount. Приложение не запускает образец; пользователь открывает профиль вручную. Desktop проверяет наличие `WindowsSandbox.exe` и предупреждает, если профиль нельзя открыть на этом компьютере; ограниченный гостевой монитор уже реализован. На проверенной Windows 10 Pro 22H2 build 19045 EXE отсутствует, а DISM не распознаёт `Containers-DisposableClientVM`, поэтому локальный end-to-end запуск Sandbox не подтверждён. Полный непрерывный монитор и VM snapshots остаются открыты.
- [ ] 24 ASTAT HYDRA (защитное моделирование)
- [ ] 25 ASTAT NEMESIS (управляемая инфраструктура и ответственное реагирование)

## Этап 4 — взаимодействие подразделений

- [ ] `INTELLIGENCE → TRANSFER → REVIEW → BLACK OPS → FORENSICS → RESPONSE → REPORT`.
- [ ] В операции: ID, название, цель, ответственный, участники, явная разрешённая область и основание активных проверок.
- [ ] Приоритет, состояние, материалы, журнал действий, согласования и итог.
- [ ] На каждом шаге проверять область, разрешение, provenance и разделение подтверждённого/гипотез.
- [ ] Запретить несанкционированное проникновение, слежку, кражу, саботаж и ответные атаки.

## Этап 5 — профессиональные инструменты

- [x] Интегрировать локальный YARA 4.6.0 static scan из проверенного официального Windows x64 релиза, с license notice и ограничениями на sample/rules/timeout/output.
- [ ] Исследовать Nmap, Wireshark/TShark, ExifTool, Ghidra, Volatility, Autopsy, CyberChef, OWASP ZAP, ClamAV и Binwalk.
- [ ] Проверить официальное происхождение, версии, лицензии и условия распространения до упаковки.
- [ ] ASTAT Tool Engine: параметры, проверка области, прогресс, отмена, структурированные результаты и экспорт.
- [ ] Не устанавливать неизвестные бинарные файлы или скрипты автоматически.
- [ ] Не запускать исследуемые образы на основной системе; динамический анализ только в подтверждённой изоляции.

## Этап 6 — дизайн

- [ ] Тема: `#050507`, `#111116`, crimson `#C1121F`, dark red `#780000`, orange `#FF4D0D`, green `#00E676`, text `#F5F5F7`.
- [ ] Русский интерфейс; фирменные названия модулей допустимо оставить на английском.
- [ ] Компактные таблицы, графы, временные линии, состояния и сообщения ошибок.
- [ ] Нативный Desktop; не превращать его в webview-оболочку.
- [ ] Проверить DPI, клавиатуру, accessibility, reduced motion и узкие экраны.

## Этап 7 — безопасность и масштабирование

- [ ] Локальные тяжёлые вычисления; сервер — аккаунты, разрешения, согласованные операции и коммуникации.
- [ ] Изоляция материалов между операциями и серверная авторизация всех запросов.
- [ ] Шифрование, rate limits, IDOR/BOLA, SSRF, command injection, безопасная загрузка файлов.
- [ ] Минимизация данных, retention, неизменяемый аудит, резервное копирование и восстановление.
- [ ] Миграции и хранилища проверены на горизонтальное масштабирование.
- [ ] Проверить SQL injection, XSS, CSRF, session revocation, replay, MFA и гонки смены роли.

## Этап 8 — приёмка и выпуск

- [ ] Перед этапом оставить Git checkpoint.
- [ ] После каждого этапа обновлять CHANGELOG и IMPLEMENTATION_STATUS.
- [ ] API-, Desktop-, Website-, security- и regression-тесты проходят.
- [ ] Portable Windows x64 собран, проверены содержимое и SHA-256.
- [ ] Синхронизация API/Desktop/website проверена; live сайт обновлять только после release gates и явной авторизации.
- [ ] Не менять production данные и не развёртывать VPS без разрешения.
- [ ] Зафиксировать точные ограничения: ключи, лицензии, API, инфраструктура и неготовые модули.

## BLACK OPS checkpoint · Attack Surface Analyzer · 2026-12-22

The operation-scoped manual inventory is now verified. `GET/POST /black-ops/operations/{id}/surface` requires BLACK OPS membership; writes additionally require an active approved operation and an exact case-insensitive scope item. Substring-only scope matches and writes to closed operations are denied; accepted additions are audited. No scanner or network probing is included. GitHub Quality run #1226 passed PostgreSQL integration and Windows Release/regression checks. Portable archive: `artifacts/AstatRadon-0.5.0-blackops-attack-surface-20261222-r1-win-x64.zip`, 149,667,720 bytes, SHA-256 `DE5A2EFB27A4200E4915B548E54EE50F46A0B12BC843DB262BBEDDA87169CB00`; 821 entries, 544 Desktop payload files, launcher present, no PDB files. Production remains unchanged.

## BLACK OPS checkpoint · Vulnerability Hunter EPSS lookup · 2026-12-22

Added a bounded API route and Desktop tool for FIRST EPSS scores on exact CVE IDs. Request validation permits at most 20 CVEs; output includes probability, percentile, date, and source. ServerChecks uses a mocked upstream response and verifies malformed input rejection and safe HTTP transport. Desktop clearly labels the metric as exploitation probability and warns that it neither proves severity nor confirms that a CVE applies to an observed asset. Local full solution build, ServerChecks, Desktop Smoke, 76 Website regressions, API script syntax, and the 86/104 route inventory passed. GitHub Quality run [#1229](https://github.com/AstatRadon/AstatRadon/actions/runs/51072993608) passed PostgreSQL integration and all Windows checks. This is a partial Vulnerability Hunter step: product/version matching against NVD CPE ranges and operation-scoped findings are outstanding. Portable archive `artifacts/AstatRadon-0.5.0-blackops-epss-20261222-r1-win-x64.zip` is 149,668,833 bytes with SHA-256 `C9128B0E674CB4DF49F868804C314D782A871E78F49694D48C6A31FBFAA5A8AA` (821 entries, no PDB files).

## BLACK OPS checkpoint · NVD CPE applicability lookup · 2026-12-22

Added `GET /intel/cpe-vulnerabilities?cpe=` with strict CPE 2.3 validation, bounded NVD responses, request timeout/error handling, short cache, and CVSS/source projection. The CPE must identify a concrete vendor, product, and version; broad wildcard queries are rejected. Only the NVD vulnerability endpoint's `isVulnerable` applicability matches are returned. Desktop Threat Intelligence now exposes this lookup with source and uncertainty wording. Full Release solution build passed with 0 warnings and 0 errors; ServerChecks passed the mocked exact CPE/CVSS response and wildcard-version rejection; Desktop Smoke passed; the API route inventory passed at 86 Community and 105 Program routes. Portable archive was rebuilt and verified (821 entries, 544 Desktop files, launcher present, no PDB files). All 11 available Website/tool regressions passed. The PostgreSQL-backed API integration script could not start because this checkout has no `.tools/services/local-pg.xml`; no production deployment was performed.
Portable archive refreshed: `artifacts/AstatRadon-0.5.0-blackops-cpe-20261222-r1-win-x64.zip`, 149,669,788 bytes, SHA-256 `0B38813A9C10A4E9A2E923236DFDDAE266E19EA7F6C4242797AFB3BBC6F56491`; 821 entries, 544 Desktop payload files, launcher present, no PDB files.

## BLACK OPS checkpoint · Exploit Laboratory offline exercise · 2026-12-22

Added a synthetic offline patch-applicability challenge to Academy CTF, with server-validated answer and XP. The artifact is explicitly LAB-ONLY, uses a fictional component and bulletin, and requires no network, code execution, real target, or exploit payload. Desktop/localized Website labels were updated; the public RU/EN module descriptions now accurately mark the broader laboratory as partial and identify VM snapshots/restore as unimplemented. Release build (0 warnings/errors), ServerChecks, Desktop Smoke, and all 11 Website/tool regressions passed. PostgreSQL integration could not start because this checkout has no `.tools/services/local-pg.xml`. Production remains unchanged.
Portable archive: `artifacts/AstatRadon-0.5.0-blackops-lab-20261222-r1-win-x64.zip`, 149,670,186 bytes, SHA-256 `D8FC3F23D7168209D219FF0F5E08AA1511FE4600A610572A0BDA027443D8C35E`; 821 entries, 544 Desktop payload files, launcher present, no PDB files.

## BLACK OPS checkpoint · Reverse Engineering Lab initial parser · 2026-12-22

Added a local, bounded static PE/ELF review to Desktop File Inspector. For files up to 16 MiB it reports architecture, PE COFF timestamp/type/subsystem, ELF type/entry point, sections, imported-library names, and up to 40 initial printable strings. It does not execute or upload files. Certificate-table presence is not presented as signature trust. Authenticode validation, deeper metadata extraction, disassembly, and other executable formats remain outstanding; module 09 stays partial. Synthetic fixtures cover the added metadata. Release build (0 warnings/errors), ServerChecks, Desktop Smoke, all 11 Website regressions, and diff checks passed. Portable archive: `artifacts/AstatRadon-0.5.0-blackops-reveng-meta-20261222-r1-win-x64.zip` (149,679,534 bytes; SHA-256 `109B592BE7BDF7C4CBC7CB3B7D3855EF57E9B0D5BD367D09E08BAE11EB6D57CD`; 821 entries, launcher and manifest present, no PDB files). Production is unchanged.

## BLACK OPS checkpoint · Authenticode validation · 2026-12-22

The Desktop File Inspector now verifies Authenticode with Windows `WinVerifyTrust` and its generic code-signing policy. Verification runs without UI or network certificate retrieval, holds the selected file read-only, and explicitly does not check revocation status. The result distinguishes trusted, missing signature, unsupported subject, bad digest, untrusted root, expired certificate, and explicit distrust. Smoke verifies rejection of unsupported local text and acceptance of the locally installed signed Chrome executable; no sample is run and no file is uploaded. Module 09 stays partial: verification is Windows-only, ELF signatures, signer identity, revocation checking, deeper formats, and disassembly remain. Full Release build (0 warnings/errors), ServerChecks, Desktop Smoke, all 11 Website regressions, and `git diff --check` pass. Website source and GitHub RU/EN descriptions now reflect this behavior. Portable archive: `artifacts/AstatRadon-0.5.0-blackops-authenticode-20261222-r1-win-x64.zip` (149,681,844 bytes; SHA-256 `35BF050F825564CE8E28071670C3A71F9E8093072881CA663FED2A65B4B70290`; 821 entries, 543 Desktop files, launcher and manifest present, no PDB files). Production is unchanged.
Portable archive: `artifacts/AstatRadon-0.5.0-blackops-reveng-20261222-r1-win-x64.zip`, 149,677,318 bytes, SHA-256 `BA3F45E1FA1EDB630977563582333E7320166435FB3536EFD544CB35390C0E3E`; 821 entries, 544 Desktop payload files, launcher present, no PDB files.
Portable archive: `artifacts/AstatRadon-0.5.0-blackops-reveng-20261222-r1-win-x64.zip`, 149,677,318 bytes, SHA-256 `BA3F45E1FA1EDB630977563582333E7320166435FB3536EFD544CB35390C0E3E`; 821 entries, 544 Desktop payload files, launcher present, no PDB files.

## ASTAT BLACK OPS — Network Recon scoped passive DNS · 2026-12-22

Added an operation-scoped passive DNS action to the Desktop client and API. Only a member with the distinct `UseTools` capability can query one public A, AAAA, MX, or TXT record type for a normalized domain that exactly matches a declared scope item in an active operation. Responses are bounded to 50 answers, identify Cloudflare DNS-over-HTTPS and observation time, disable client caching, and write query domain/type, answer count, source, and time to the operation audit. This does not perform port scans or other active probes. RU/EN BLACK OPS public source pages and the module catalog now state the implemented capability and limits.

Verification: Release solution build passed with 0 warnings/errors; ServerChecks passed including endpoint/capability/audit regression assertions; Desktop Smoke passed; all 65 Website tests passed; `git diff --check` passed. PostgreSQL runtime integration could not start because this checkout has no `.tools/services/local-pg.xml`. No production deployment or published-site change was made.
Portable x64 candidate: `artifacts/AstatRadon-0.5.0-blackops-netrecon-20261222-r1-win-x64.zip`, 149,685,227 bytes, SHA-256 `85EC396743850AA2EE6A460BD17BC46E96DD689A1E1AA549B3A3E71CCD1575FE`; 821 entries, 543 Desktop payload files, launcher and manifest present, no PDB files.

# ASTAT BLACK OPS checkpoint · exact Network Recon scope gate · 2026-12-22

Hardened the passive DNS authorization check after PostgreSQL CI showed that the initial SQL scope predicate did not deny an out-of-scope query. The server now loads the active operation scope for a current member, parses comma/semicolon/newline-separated entries, and performs a whole-item case-insensitive comparison in application code before contacting Cloudflare. `UseTools` remains mandatory; invalid, inactive, nonmember, out-of-scope, and unauthorized requests stop before provider access. ServerChecks now assert the explicit whole-item comparison. The PostgreSQL fixture assigns the capabilities needed for its tested lead/member scenarios and probes out-of-scope DNS denial.

Release solution build passed with 0 warnings/errors and ServerChecks passed. The PostgreSQL integration CI is being rerun after this correction. Portable x64 archive: `artifacts/AstatRadon-0.5.0-blackops-netrecon-20261222-r2-win-x64.zip`, 149,685,222 bytes, SHA-256 `65D04E3A3875ADBF9FC5A7E60657851BB8717E1076EAE05E8D1DE17A7F4186B9`; 821 entries, 543 Desktop payload files, launcher and manifest present, no PDB files. No production deployment.

## BLACK OPS checkpoint · scoped passive DNS CI · 2026-12-22

GitHub Quality run [#1242](https://github.com/AstatRadon/AstatRadon/actions/runs/51095629793) passed both Windows Release regression checks and the PostgreSQL-backed API authorization integration. The integration confirms the operation-scoped DNS request is denied when the queried domain is not an exact declared scope item. The route inventory is 86 Community and 107 Program routes. Portable archive `artifacts/AstatRadon-0.5.0-blackops-netrecon-20261222-r2-win-x64.zip` remains the latest build for this checkpoint (149,685,222 bytes; SHA-256 `65D04E3A3875ADBF9FC5A7E60657851BB8717E1076EAE05E8D1DE17A7F4186B9`; 821 entries, 543 Desktop payload files, launcher and manifest present, no PDB files). No production deployment was performed.

## BLACK OPS checkpoint · operation-scoped domain RDAP · 2026-12-22

Added passive domain RDAP lookup to the active-operation Network Recon UI and API. The server requires `UseTools`, active operation membership, and exact case-insensitive match against one declared domain scope entry before fetching IANA bootstrap or contacting a registry. Output is bounded to domain handle, status values, nameserver names, and selected registration events; contact data and vCard are excluded. The lookup is not cached for the client and records the domain, source, and time in operation audit. Public RU/EN BLACK OPS catalogues and the RU homepage now reflect the implemented subset; README descriptions no longer claim the division and role are wholly planned.

Release solution build passed with 0 warnings/errors; ServerChecks, Desktop Smoke, all 65 Website tests, API integration script syntax, and the 86 Community / 108 Program route inventory passed. GitHub Quality run [#1244](https://github.com/AstatRadon/AstatRadon/actions/runs/51099098414) passed Windows Release checks and PostgreSQL integration, including the out-of-scope RDAP denial (403) and existing contact-redaction probe. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-netrecon-rdap-20261222-r1-win-x64.zip`: 149,682,436 bytes, SHA-256 `4F7CBC340D4728D864F93450B8D210AE0629BE7574EB796FD034B5798E2D8DE2`; 821 entries, 543 Desktop payload files, launcher and manifest present, no PDB files. Production deployment was not performed.

## BLACK OPS checkpoint · operation-scoped RIPEstat network context · 2026-12-22

Added passive RIPEstat network-info lookup to the active-operation Network Recon UI and API. The server accepts only a globally routable IP, then requires `UseTools`, active operation membership, and exact case-insensitive match to a scope entry before contacting RIPEstat. The bounded result contains the queried address, prefix, announcing ASNs/holders, source, and observation time; the audit records address/source/time. The response and UI clarify that routing data is not geolocation or actor attribution. RU/EN public module pages, README, and homepage now include the scoped subset; active probing remains unavailable.

Release solution build passed with 0 warnings/errors; ServerChecks, Desktop Smoke, all 65 Website tests, API integration script syntax, and the 86 Community / 109 Program route inventory passed. GitHub Quality run [#1246](https://github.com/AstatRadon/AstatRadon/actions/runs/51102441085) passed Windows Release checks and PostgreSQL integration; the out-of-scope RIPEstat request returned 403 before contacting the provider. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-netrecon-ripe-20261222-r1-win-x64.zip`: 149,683,099 bytes, SHA-256 `A40E1831B3CA6AB84628122FAA1C425409DBFD5F7593ACC7CFC0E13810689C5C`; 821 entries, 543 Desktop payload files, launcher and manifest present, no PDB files. No production deployment.
## BLACK OPS Operation Report · 2026-12-22

- [x] Add a local Markdown export from the assigned-member Operation Center using member-authorized operation, material, task, approval, and event-history APIs.
- [x] Include source labels/references, confidence and review state, available SHA-256, approvals, tasks, event timeline, and operation scope/basis.
- [x] State that authorization basis is unverified and the export is a non-certified, mutable snapshot; leave findings for expert completion.
- [x] Update bilingual GitHub and website module statuses for Operation Workflow and Operation Report.
- [x] Run Release build, ServerChecks, Desktop Smoke with report export assertions, all 65 Website regression tests, route inventory (86 Community / 109 Program), and portable x64 packaging.
- [x] Commit and push selected BLACK OPS changes after local verification; GitHub Quality run #1248 passed. Production publication remains separate.
## BLACK OPS Operation Report evidence coverage · 2026-12-22

- [x] Include member-permitted material, matrix entities/links, surface inventory, tasks, approvals, and event timeline in the local report.
- [x] Include source, classification, confidence, review state, SHA-256 and server timestamps when available.
- [x] Add analyst-entered summary, findings, methodology and limitations before local save; label the export confidential.
- [x] Verify Release, ServerChecks, Desktop Smoke, Website regression tests, route authorization inventory, and portable x64 package.
- [x] Run GitHub Quality CI for this increment and record its result; run #1251 passed Windows and PostgreSQL jobs.
- [ ] Continue implementing remaining BLACK OPS modules; this report is still mutable/local and is not certified evidence preservation.
- [x] Emit operation history chronologically and disclose the 200-event report limit; rebuild and verify portable x64 archive r4.
- [x] Push chronology refinement and verify GitHub CI; Quality run #1253 passed Windows and PostgreSQL jobs.
- [x] Resolve matrix relationship entity IDs to labels plus UUIDs in the report and verify with Desktop Smoke and portable x64 r5.
- [ ] Push report-label refinement and verify GitHub CI.
- [x] Add Desktop controls for task priority and assignment to an existing operation member; preserve server-side membership and permission checks.
- [x] Rebuild and inspect portable x64 package for task assignment controls (821 entries, 544 Desktop files, no PDBs).
- [x] Push task assignment controls (`d292cb3`) and verify the increment with GitHub Quality CI (#1256 passed Windows and PostgreSQL jobs).
- [x] Add current member names, operation roles, and ASTAT IDs to the local operation report; update the bilingual public module descriptions and regression assertion.
- [x] Rebuild and inspect portable x64 package for report team roster (821 entries, 544 Desktop files, no PDBs).
- [x] Push report team roster and bilingual descriptions (`eafbe53`); GitHub Quality #1257 passed Windows and PostgreSQL jobs.
- [x] Add server-enforced task reassignment limited to the lead and current operation members; audit reason and old/new assignee; expose the control in Desktop.
- [x] Verify Release, ServerChecks, Desktop Smoke, all 77 Website/Control Center regressions, and inspect portable x64 archive.
- [x] Add PostgreSQL integration probes for lead-only reassignment, operation-member validation, audited unassign/reassign, and closed-operation denial; script parses.
- [x] Update the one-to-one API route inventory to 86 Community / 110 Program routes and add an unauthenticated reassignment probe.
- [x] Push the inventory correction and verify GitHub Quality CI; #1260 flagged the stale count, and #1261 passed Windows and PostgreSQL integration.
- [x] Add optional UTC deadlines to BLACK OPS task creation, additive PostgreSQL storage, member-visible task listing, and operation audit details.
- [x] Update the Desktop task form and RU/EN BLACK OPS docs and site-source copy to describe the actual deadline behavior.
- [x] Verify Release build, ServerChecks, Desktop Smoke, all 77 Website/Control Center regressions, API integration script syntax, route authorization inventory, and portable x64 archive; local PostgreSQL integration is unavailable because `.tools/services/local-pg.xml` is absent.
- [x] Add an audited lead-only API and Desktop control to set, change, or clear a task deadline; require a reason and reject no-op changes and closed operations.
- [x] Add PostgreSQL integration probes for unauthenticated access, non-lead denial, update/clear audit entries, and closed-operation denial; update route inventory to 86 Community / 111 Program.
- [x] Update RU/EN BLACK OPS descriptions and assert deadline controls and audit wording in the website regression test.
- [x] Verify Release, ServerChecks, Desktop Smoke, all 77 Website/Control Center regressions, API test script syntax, 86 Community / 111 Program route inventory, and portable x64 archive r2.
- [x] Push the audited deadline controls and integration assertions (`fe37e94`); correct stale audit matching and route-count assertions found by CI, then verify GitHub Quality #1266 passed Windows and PostgreSQL jobs.
- [x] Include task UTC deadlines (and an explicit “not set” value) in the local Operation Report and cover it in Desktop Smoke and bilingual Website regression assertions.
- [x] Rebuild and inspect portable x64; verify 821 ZIP entries, 543 Desktop files, startup manifest, no PDB files, and SHA-256.
- [x] Push the report improvement (`8037ad6`) and verify GitHub Quality #1268 passed Windows and PostgreSQL jobs.
- [x] Require all operation tasks to be completed or cancelled before closure; enforce the gate while holding the operation lock.
- [x] Add PostgreSQL probes for unresolved-task denial and successful closure after cancellation, plus ServerChecks and RU/EN Website assertions.
- [x] Verify Release (0 warnings/errors), ServerChecks, Desktop Smoke, all 77 Website/Control Center regressions, API script syntax, route inventory (86/111), and portable x64 contents/hash.
- [x] Push the operation closure gate (`5d58988`) and verify GitHub Quality #1270 passed Windows and PostgreSQL jobs, including unresolved-task denial and closure after cancellation.
- [ ] Continue BLACK OPS implementation; production publishing remains gated by legal approval and explicit release authorization.

## BLACK OPS checkpoint · Current approval lifecycle · 2026-12-22

Draft activation now checks only the most recently requested independent review, so a newer rejection supersedes an earlier approval. Approval creation locks the operation row and rejects a second request while one is pending. Integration coverage verifies both protections and a fresh approval path after rejection. Local Release build, ServerChecks, Desktop Smoke, 77 Website/tool regressions, API script syntax, route inventory (86/111), and portable x64 archive checks passed. Portable archive: `artifacts/AstatRadon-0.5.0-blackops-approval-latest-20261222-r1-win-x64.zip`, SHA-256 `4462C0550667334A396B869557C826B5FFA892761A4F755B03E8CFDA86F14F9C`. GitHub Quality [#1274](https://github.com/AstatRadon/AstatRadon/actions/runs/51135615350) passed Windows and PostgreSQL jobs. Production is unchanged.

## BLACK OPS checkpoint · Operation task sequencing · 2026-12-22

Operation leads can define task prerequisites within one operation. The server rejects duplicate/cyclic dependencies and prevents a task starting until every prerequisite is completed. Dependencies appear in task lists and the local operation report, and writes are audited. Local Release build (0 warnings/errors), ServerChecks, Desktop Smoke, 11 Website/tool regression scripts, API script syntax, and route inventory (86/112) passed. GitHub Quality [#1279](https://github.com/AstatRadon/AstatRadon/actions/runs/51141820988) passed Windows and PostgreSQL jobs, including prerequisite creation, cycle/duplicate denial, blocked task start, prerequisite completion, and audit checks. CI also caught and the follow-up commit `5f043c2` corrected the stale route-count assertion. Portable archive: `artifacts/AstatRadon-0.5.0-blackops-task-sequence-20261222-r2-win-x64.zip`, SHA-256 `1FC3153D26980F5F18078177D676318F3EF433F687D15DAD8E0BC811E620FDF9`. Production is unchanged.

## BLACK OPS checkpoint · Operation report versions · 2026-12-22

- [x] Add server-side append-only Markdown report versions with a monotonic per-operation sequence, SHA-256 computed over UTF-8 content, required reason, author/time metadata, and operation audit event.
- [x] Restrict version creation to operation leads with `ManageOperations`; allow only current operation members with `ViewOperations` to read/export the latest 20.
- [x] Add Desktop server-save and report-version history/export controls; update public RU/EN site source and GitHub module descriptions with the current capability and hash limitations.
- [x] Verify Release, ServerChecks, Desktop Smoke, all 66 Website tests, API script syntax, route inventory (86/114), and portable archive contents/hash.
- [x] Refresh portable x64 after the final report-history UI disclosure: `artifacts/AstatRadon-0.5.0-blackops-report-versions-20261222-r4-win-x64.zip` (149,699,521 bytes; SHA-256 `7052A684A0B649A1C39CA869820D4012AD51689B0019C7BFA565A3738BFE6226`; 821 entries, launcher present, no PDB).
- [x] GitHub Quality [#1284](https://github.com/AstatRadon/AstatRadon/actions/runs/51149834996) passed Windows Release/security/Smoke/legal/site regressions and full PostgreSQL integration. The PostgreSQL run verified nonmember denial, lead-only version creation, sequential versions, exact content and SHA-256, reverse-ordered member history, and audit rows. #1281 had caught the nonmember 200/403 gap; #1283 isolated a PowerShell nested-array assertion issue, corrected in `c6c5b4c`. Production was not deployed.

## BLACK OPS checkpoint · Scoped Certificate Transparency · 2026-12-22

Added a passive, operation-scoped Certificate Transparency lookup for an exact public domain listed in an active operation’s declared scope. The server requires sign-in, `UseTools`, operation membership, and exact case-insensitive scope equality before contacting crt.sh; results are bounded and filtered to the authorized domain and its subdomains, returned without caching, and recorded in operation audit history. Desktop exposes the lookup beside scoped DNS/RDAP and clearly states that certificate records do not confirm a current host or owner. RU/EN BLACK OPS source pages and catalogs are updated. Production `dist/`, API deployment, and database were not changed.

Portable x64 build for this increment: `artifacts/AstatRadon-0.5.0-blackops-scoped-ct-20261222-r1-win-x64.zip` (149,700,469 bytes; SHA-256 `CA660ABBDFE2590E5531869A37A6BF50C5CF203316169E85BED7F2935F916C69`; 821 entries, launcher and `artifacts/startup/files.tsv` present, no PDB). Local build, ServerChecks, Desktop Smoke, all 11 Website/tool regressions, API script syntax, route inventory (86/115), and diff checks pass. PostgreSQL integration awaits GitHub CI; production remains unchanged.

GitHub Quality [#1287](https://github.com/AstatRadon/AstatRadon/actions/runs/51154448125) passed both Windows release/regression and PostgreSQL community authorization integration, including denial of an out-of-scope CT query before provider contact. The route-count correction is included in commit `447edfc`. Production was not deployed.

## Публичный BLACK OPS gate · 2026-12-22

Добавлен source regression для русской и английской публичных страниц, 25 карточек модулей, четырёх BLACK OPS URL в sitemap и ссылки на sitemap в robots.txt. Локальная проверка прошла. Read-only preflight production подтвердил 404 для `/black-ops/`, `/sitemap.xml`, `/robots.txt`, `/terms/` и `/privacy/`; остальные проверенные маршруты и соответствие API/download manifest прошли. Публичный релиз заблокирован: исходники не опубликованы, а обязательные legal routes также недоступны. Production не изменялся.


## Network Recon increment · 2026-12-22

BLACK OPS operation-scoped DNS now accepts A, AAAA, CNAME, MX, NS and TXT records, aligned with the shared public DNS catalog. Desktop exposes all six types. Every lookup remains passive, requires UseTools, active operation membership and exact domain-to-scope equality, and is audited without caching private response data. ServerChecks authorization inventory now asserts the backend allowlist and Desktop options. Release build, ServerChecks, Desktop Smoke, all 12 Website regression scripts and diff checks passed. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-netrecon-dns6-20261222-r1-win-x64.zip` is 149700531 bytes (SHA-256 `BA04BE8934FF921AE980F9BC3827206EB30853607DAA40D57AEB5B38470B4D30`, 821 entries, 543 non-empty Desktop payload files, launcher and startup manifest present, no PDB). Release, ServerChecks, Desktop Smoke, Website regressions and route inventory are verified; production remains untouched.


## BLACK OPS recon request privacy · 2026-12-22

BLACK OPS DNS, domain RDAP, Certificate Transparency and RIPEstat routes now accept operation-scoped POST JSON requests. The Desktop sends domains, record types and IPs in request bodies instead of URLs, reducing exposure in proxy/access logs. Exact scope, active membership, UseTools and audit checks remain enforced. The API authorization integration matrix and route inventory (86 Community / 115 Program) pass; Release build, ServerChecks, Desktop Smoke, PowerShell syntax, all 12 Website regression scripts and diff check passed. Portable x64 package `artifacts/AstatRadon-0.5.0-blackops-recon-post-json-20261222-r1-win-x64.zip` is 149701003 bytes (SHA-256 `526774372159B1DECDA4D6EE52E97598D5C254D1F6CEF0AA55075839EEBD554F`, 821 entries, 543 non-empty Desktop payload files, launcher and startup manifest present, no PDB). GitHub Quality [#1291](https://github.com/AstatRadon/AstatRadon/actions/runs/51160076510) passed Windows release/regressions and PostgreSQL community authorization integration, including denial of query-string GET and out-of-scope requests. Production stays unchanged.

## BLACK OPS · Tactical room notifications · 2026-12-22

- [x] Add operation-linked unread notifications when a BLACK OPS message is sent; notify only other confirmed, active operation members with enabled BLACK OPS access, MFA, and `Communicate`.
- [x] Keep notification text metadata-only; never copy message content into a notification, and commit message, audit, and notifications atomically.
- [x] Add PostgreSQL integration assertions for recipient scoping, notification metadata and message-content omission; verify Release, ServerChecks, Desktop Smoke, 66 Website regressions, API script syntax, route inventory, and portable x64 inspection.
- [x] Update public RU/EN BLACK OPS descriptions and implementation status. Production remains unchanged.
- [x] Push source to GitHub and verify Windows and PostgreSQL CI; Quality #1306 passed. Local PostgreSQL integration could not run because no fixture or test password is configured.

Portable x64 archive after the Website notification rendering fix: `artifacts/AstatRadon-0.5.0-blackops-room-notifications-20261222-r3-win-x64.zip` (149,707,304 bytes; SHA-256 `96E880FECF75FEBC251A010E3E98D101CAB2DBE5B547B261D55FCD2E78618C36`; 821 entries, launcher and startup manifest present, no PDB; launcher `--inspect` passed). GitHub Quality [#1306](https://github.com/AstatRadon/AstatRadon/actions/runs/51181318878) passed Windows Release/security/Smoke/legal/site regressions and full PostgreSQL Community API integration. The PostgreSQL test confirmed message notifications are operation-linked, recipient-scoped, metadata-only, and committed with the operation message and audit. Production was not deployed.
### Black Vault attachment custody follow-up · 2026-12-23

File attachment and successful download events now extend the material's tamper-evident custody chain with actor, server-verified SHA-256 and byte count. Both custody records commit atomically with the operation audit entry. The append helper locks the material row before reading the chain tail, serializing concurrent first and later events. An additive startup migration expands the PostgreSQL action constraint for existing installations. Integration checks verify the complete submit → attach → download → review chain and digest details. This remains tamper-evident metadata, not independently anchored or immutable evidence; production key provisioning, rotation, backup and restore remain open.

### Black Vault retained key IDs · 2026-12-23

The API now supports an explicit active key and retained historical keys. New attachments record the active key ID; downloads resolve the stored ID, allowing an operator to switch new writes while retaining old keys. Existing single-key configuration remains readable under `legacy-v1`; an additive migration assigns this ID to old file rows. ServerChecks covers active selection, retained-key lookup and legacy configuration, and the PostgreSQL integration starts with an active plus historical key. This supports rotation overlap only. The API has no bulk re-encryption/retirement workflow, production key is not configured, and no protected key backup/recovery or independent custody anchor exists.

GitHub Quality [#1322](https://github.com/AstatRadon/AstatRadon/actions/runs/51199989224) passed Windows and PostgreSQL jobs for retained Black Vault key IDs. Portable archive: `artifacts/AstatRadon-0.5.0-blackops-vault-keyring-20261223-r1-win-x64.zip` (149,710,716 bytes; SHA-256 `31327D0CC77C51ED0B2C7A8C1F4317AA4E575BFFA388B683C9367A869DE0FC1D`). Production remains unchanged.

### Black Vault controlled re-encryption · 2026-12-23

Operation leads with `ReviewMaterials` can re-encrypt one stored attachment under the configured active key. The server requires a reason, locks the material/file rows, decrypts using the stored key ID, verifies byte count and SHA-256, writes new AES-GCM ciphertext under the active key, and atomically records operation audit plus `file_rekeyed` custody event. A failed key lookup or integrity check returns unavailable and leaves ciphertext unchanged. The feature has no Desktop control and no bulk or old-key-reference report; key retirement remains an operator-managed step after a verified backup. No production key or deployment was changed.

Local verification for controlled per-file re-encryption passed: Release build (0 warnings/errors), ServerChecks, Desktop Smoke, API script syntax, route inventory (86 Community / 123 Program), Black Ops public regression, and diff check. Portable x64 package: `artifacts/AstatRadon-0.5.0-blackops-vault-rekey-20261223-r1-win-x64.zip` (149,710,691 bytes; SHA-256 `040E84B97159132EC55BB377ABFD69ECFB0250019FFED862BABBBC527A972E4C`; 821 entries, 543 Desktop payload files, launcher and manifest present, no PDB). GitHub Quality [#1324](https://github.com/AstatRadon/AstatRadon/actions/runs/51202753268) passed Windows and PostgreSQL jobs, including lead-only re-encryption, required reason, verified download, and custody-chain integration. Production remains unchanged.

### Black Vault key usage summary · 2026-12-23

Added a `ManageOperations`-protected, no-store API summary of configured/active Black Vault key IDs and reference counts from encrypted file rows. It includes storage IDs missing from current configuration while omitting key values and evidence identifiers. The endpoint and API authorization/data-minimization assertions are included in the 86 Community / 124 Program route inventory. Local Release build, ServerChecks, Desktop Smoke, API syntax, Website regression, route inventory and diff checks passed. Portable x64 archive: `artifacts/AstatRadon-0.5.0-blackops-vault-usage-20261223-r1-win-x64.zip` (149,710,709 bytes; SHA-256 `3FA86FE26DF9153A39BE7CD7C66D1F91175D8DC40C4C0F9603E7EAC65BBC20DB`; 821 entries, 543 Desktop files, launcher/manifest present, no PDB). GitHub Quality [#1327](https://github.com/AstatRadon/AstatRadon/actions/runs/51204986334) passed Windows and PostgreSQL jobs, including safe key-usage counts, unauthorized denial, and the complete Community API integration. Production remains unchanged.

### Black Vault Desktop key controls · 2026-12-23

Integrated key-use counts and controlled per-file re-encryption into the Desktop workspace. Re-encryption is offered to operation leads with a required auditable reason, while the API enforces `ReviewMaterials` and validates the stored bytes before replacing ciphertext. Updated RU/EN BLACK OPS public descriptions and the module 19 scope. Release build, regressions, package validation, and CI for this UI increment are pending.

Release build passed with 0 warnings/errors; Desktop Smoke, ServerChecks in database-degraded local mode, focused BLACK OPS public regression, and diff checks passed. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-vault-desktop-controls-20261223-r1-win-x64.zip` (149,712,330 bytes; SHA-256 `91C67F18D4E6170F2E938F41AB76E681F52E07B2DF71F2A977CDD57C5C735400`; 821 entries, 543 Desktop payload files, launcher/startup file manifest present, no PDB). GitHub PostgreSQL CI is pending; production remains unchanged.

GitHub Quality [#1330](https://github.com/AstatRadon/AstatRadon/actions/runs/51207021119) passed Windows Release/security/Smoke/legal/Website regressions and full PostgreSQL integration for this increment. Production remains unchanged.

### Operation-scoped NVD CPE review · 2026-12-23

Connected the existing exact CPE 2.3 lookup to manually recorded technology assets inside an operation. The result can be saved through the operation-material API as a source-attributed hypothesis and is explicitly not represented as a confirmed installation vulnerability. Updated bilingual public module status and added focused regression coverage. Installed-software discovery and managed confirmed vulnerability findings remain open.

Release build passed with 0 warnings/errors; Desktop Smoke, ServerChecks (database-degraded local mode), all Website/Control Center regressions, and `git diff --check` passed. PostgreSQL CI remains the authoritative database-backed check.
Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-vulnerability-cpe-material-20261223-r1-win-x64.zip` (149,713,610 bytes; SHA-256 `831A85148E660AD9E22D4FBBD4C3FF72BB2B31EBDB0CBDCB255EF6EDDC79D4AF`; 821 entries, 543 Desktop payload files, launcher and startup manifest present, no PDB files). Production remains unchanged.

GitHub Quality [#1332](https://github.com/AstatRadon/AstatRadon/actions/runs/51208549209) passed Windows Release/security/Smoke/legal/Website regressions and full PostgreSQL integration for this increment. Production remains unchanged.

### Public site sync · 2026-12-23

The tested BLACK OPS public description is now published on the main website in Russian and English, including the homepage link, announcement pages, sitemap and robots.txt. This was a reversible static-only release with a verified full backup and rollback target. API and PostgreSQL were not modified. Legal publication gates remain open, so terms/privacy routes still return 404. Continue the global implementation; this site sync does not complete the goal.
### Public keyboard access · 2026-12-23

All four public BLACK OPS pages now provide localized skip links, a focusable main landmark, and visible keyboard focus styling. The regression and all 12 available Website tool checks pass. The update is live via a reversible static-only site release; API and database were not changed. Device-level mobile/keyboard and screen-reader review remains open, as do the global BLACK OPS development and release acceptance goals.


### BLACK OPS narrow-screen accessibility · 2026-12-23

Fixed a heading overflow on the public BLACK OPS page at 320 CSS pixels and added a regression assertion for heading wrapping and cache-busted stylesheets. Published the static-only fix as immutable root `/srv/astatradon/releases/site-20261223-blackops-mobile-overflow-r1/root`; rollback `/srv/astatradon/current.rollback-blackops-mobile-overflow-20261223r1` targets `/srv/astatradon/releases/site-20261223-blackops-a11y-r1/root`. A root-only snapshot is `/srv/astatradon/backups/site-blackops-mobile-overflow-20261223r1/root`.

Live browser viewport checks at 320×720 and 375×812 CSS pixels reported document widths 305 and 360 respectively, with no horizontal overflow. Keyboard Tab focused the localized skip link; Enter navigated to and focused `main#main`. All 12 Website regression scripts passed, including BLACK OPS public source. Screen-reader validation remains open. Production API and database were not changed; global BLACK OPS development remains in progress.

### BLACK OPS Black Vault download-buffer cleanup · 2026-12-23

The server now clears decrypted file-name and file-content byte buffers in a `finally` block after Black Vault downloads, including integrity-failure and exception paths. The returned response is built from the required string values before buffer cleanup. ServerChecks pins the cleanup invariant.

Verification: Release solution build succeeded with 0 warnings/errors; ServerChecks, Desktop Smoke, API integration script syntax and `git diff --check` passed. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-vault-download-zeroize-20261223-r1-win-x64.zip` is 149,713,606 bytes, SHA-256 `2F8F661147DC2363A4E41616CF22D6E92C0D129E49A75F3718BDDD8AB0419F4A`; 821 entries, one launcher, startup manifest present and no PDB files. Production remains unchanged; PostgreSQL-backed CI is pending.

### BLACK OPS Black Vault per-attachment key inventory · 2026-12-23

Operation members can now see the encryption-key ID stored for each attached file in the material list and Desktop operation card. This exposes only the non-secret key identifier; global per-key counts remain permission-gated. Community API integration now asserts that an authorized operation member sees the stored key ID after upload.

Release build passed with 0 warnings/errors; ServerChecks, Desktop Smoke, API test script syntax, all 12 Website regression scripts, and diff checks passed. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-vault-key-inventory-20261223-r1-win-x64.zip`: 149,713,648 bytes, SHA-256 `6C25D12CFFE2276930AC08AF22A1609FF18D21CA5C924CAE60B185C2CC0B4BED`; 821 entries, one launcher, startup manifest present, no PDB files. Production API/database remain unchanged; PostgreSQL-backed CI is pending.

The Russian and English module 19 descriptions were updated on the main site and in GitHub documentation. The website change was published as a static-only immutable release `/srv/astatradon/releases/site-20261223-blackops-vault-key-ids-r1/root`; rollback `/srv/astatradon/current.rollback-blackops-vault-key-ids-20261223r1` targets `/srv/astatradon/releases/site-20261223-blackops-mobile-overflow-r1/root`. A private full snapshot `/srv/astatradon/backups/site-blackops-vault-key-ids-20261223r1/root` was verified byte-for-byte against the previous root. Live RU/EN page hashes and 200 responses, `/control/` 200, API health `ready`, and `nginx -t` passed after publication. No API process restart occurred.

### BLACK OPS Black Vault custody integrity guard · 2026-12-23

Black Vault now validates the complete per-material custody chain before every append, while holding the existing material row lock. If any persisted event, sequence, previous hash, or event hash has changed, the append fails closed with a cryptographic integrity error and the surrounding file/review transaction rolls back. The PostgreSQL community integration now performs four parallel downloads and verifies all results and the serialized event chain, then deliberately alters a fixture event, confirms file access returns 503, confirms the custody endpoint reports `verified=false`, and confirms no new event was appended. Full Release solution build passed with 0 warnings/errors, ServerChecks and Desktop Smoke passed, and the full PostgreSQL integration passed the concurrency, tamper, account/MFA/support/Academy/profile scenarios with exit code 0; the harness feeds UTF-8 SQL through temporary files for Windows encoding stability. Fresh portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-vault-concurrency-20261223-r1-win-x64.zip` is 149,713,684 bytes, SHA-256 `9AD0A4D994A91D51116DD232393CC993DEACDB572F7B80819201884267BB0BE4`; it has 821 entries, one launcher, the startup manifest, and no PDB files. RU/EN Black Vault public source descriptions and all 12 Website regression scripts were updated and passed. Publishing the static page update is pending: the public release candidate builder stopped at its required legal gate because the Terms/Privacy approval version is marked unapproved. No gate was bypassed; hosted site, production API, and database remain unchanged. The full-chain verification is O(n) per append; this is appropriate for the current append-only event volume, but high-volume histories may require a separately designed checkpoint strategy.
## BLACK OPS checkpoint · Target Matrix interactive graph · 2026-12-23

Desktop now renders the operation Target Matrix as a selectable graph: directed links are drawn between typed entities, node borders and link strokes follow the user-entered fact/hypothesis/lead classification, and selecting a node reveals its summary, confidence and source reference. The graph caps its rendered node set at 60 while retaining the existing readable entity and link details. Added a Desktop Smoke source guard and updated RU/EN BLACK OPS public descriptions. This is still a partial module: data remains member-entered; the colors are not verification, and automatic source discovery or enrichment is not implemented. Release build passed with 0 warnings/errors; Desktop Smoke, ServerChecks, all 78 Website/site-tool regressions, API route inventory (86 Community / 127 Program), and diff checks passed. Portable x64 package: `artifacts/AstatRadon-0.5.0-blackops-target-matrix-graph-20261223-r2-win-x64.zip` (149716908 bytes; SHA-256 `86519D3FCCDCE8CD4E6B8671F83868AD36617C73CA9BDA0BC3410FFBA33BE4D3`; 821 entries, one launcher, no PDB; archive content inventory verified). GitHub Quality [#1351](https://github.com/AstatRadon/AstatRadon/actions/runs/51232554633) passed the Windows Release/regression and PostgreSQL integration jobs. No production service or live website was changed.
## BLACK OPS checkpoint · Atomic role and capability checks · 2026-12-23

`BlackOperationsPermissions.HasAsync` now evaluates the protected specialist role, `AccessBlackOperations`, active MFA, confirmed/non-deleted/unblocked account state, and the requested per-account capability in one PostgreSQL statement. This avoids a time-of-check/time-of-use gap between the former role/MFA check and a separate capability query. ServerChecks now audits every one of the 41 `/black-ops/*` operation routes for a capability guard and asserts that the helper performs the combined query. The bilingual public pages and GitHub descriptions now accurately disclose that `UseTools` gates passive, exact-scope DNS/RDAP/Certificate Transparency/RIPEstat/ThreatFox/URLhaus lookups and that successful requests enter operation history; active scanning and arbitrary execution remain unavailable. Release solution build passed with 0 warnings/errors; ServerChecks, Desktop Smoke, all 78 Website/site-tool regressions, API route inventory (86 Community / 127 Program), and full PostgreSQL integration passed, including exact-scope/confirmation guards, role/MFA controls, successful lookup auditing, concurrent Black Vault downloads, and tamper rejection. `git diff --check` passed. Fresh portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-atomic-capabilities-20261223-r3-win-x64.zip` is 149,713,388 bytes (SHA-256 `D5DE860E964E6BB037DF51A802BD8733136BCA1E3D59E3F8FC2A573066A4FE16`; 821 entries, one launcher, startup files manifest, no PDB). No production service or live site was changed. GitHub Quality [#1354](https://github.com/AstatRadon/AstatRadon/actions/runs/51235590211) passed Windows Release/security/Smoke/legal/Website checks and the PostgreSQL integration job.
## ASTAT BLACK OPS — Operation-scoped NVD CPE lookup · 2026-12-23

Connected the NVD CPE applicability lookup to an exact manually recorded technology asset in an active operation. The API requires operation membership, `UseTools`, explicit confirmation before the exact CPE is sent to public NIST NVD, exact CPE 2.3 product/version validation, and records successful lookups in operation audit history. Desktop now shows the external disclosure before sending. RU/EN public pages and regression text reflect the limits: a match is only a hypothesis and does not prove a vulnerable installation. Added API integration probes for missing consent, wildcard CPE, and cross-operation asset binding, plus route and client/UI source guards. Release solution build, ServerChecks, Desktop Smoke, all 12 site-tool checks, API probe inventory (86 Community / 130 Program), API script syntax and `git diff --check` passed. GitHub Quality [#1375](https://github.com/AstatRadon/AstatRadon/actions/runs/51256135933) passed Windows Release/security/Smoke/legal/Website checks and the complete PostgreSQL API integration, including the missing-consent, wildcard-CPE, and cross-operation asset-binding assertions.  portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-scoped-cpe-review-20261223-r1-win-x64.zip` is 149719701 bytes, SHA-256 `5F5FD891C2D332C01327FC8E38F5CD290285BA7B679F3DE39E1B3881CD66ECC4` (821 entries, launcher and startup manifest present, no PDB). No production deployment occurred.
## ASTAT BLACK OPS — Attack Surface asset revisions · 2026-12-23

Operation members with `EditSurface` can revise an existing in-scope asset assessment while the operation is active. Asset identity and scope are preserved; details, classification, confidence, and source can change. PostgreSQL stores the prior and new values in a separate append-only revision table, and the same transaction updates the current asset and adds an operation audit event. Members with `ReadSurface` can view revision history only for an asset bound to the same operation. Desktop exposes edit and history actions; RU/EN README, module documentation, and public pages describe the partial status and the continuing absence of automated scanning. Release build (0 warnings/errors), ServerChecks, Desktop Smoke, API route inventory (86 Community / 132 Program), API test script syntax, all 12 Website tests, and diff checks passed. GitHub Quality [#1378](https://github.com/AstatRadon/AstatRadon/actions/runs/51258987540) passed both Windows Release/security/Smoke/legal/Website checks and PostgreSQL API integration. The integration verified revision persistence, current assessment updates, operation audit, foreign-operation history denial, and closed-operation write denial.  portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-surface-revisions-20261223-r1-win-x64.zip` is 149722072 bytes, SHA-256 `24E8477944B5D1851FAFC3351447118DCC30CF81AFF5CD4A4CBB8E7172FFDF25` (821 entries, launcher and startup manifest present, no PDB).
## BLACK OPS checkpoint · CT observation to surface inventory · 2026-12-23

Attack Surface Analyzer can promote a selected name from a passive, exact-scope Certificate Transparency result into the operation's manual inventory. Desktop retains the searched scope, observation timestamp and crt.sh record link and labels it a low-confidence lead. This describes only a public CT observation; it does not establish a current/reachable host or ownership. Persistence reuses the server-guarded inventory API, which rechecks capability, active operation membership and exact declared scope and records an audit event. Updated the RU/EN BLACK OPS public pages and READMEs.

Release build passed (0 warnings/errors), ServerChecks, Desktop Smoke, all 12 Website regressions, route inventory (86 Community / 132 Program), and API integration-script syntax. PostgreSQL integration remains pending GitHub CI because the local `.tools/services/local-pg.xml` is unavailable. Portable archive `artifacts/AstatRadon-0.5.0-blackops-ct-import-20261223-r1-win-x64.zip` is 149,723,176 bytes with SHA-256 `8555DD790462C8EAFFFBCB901643323656907E6ACCD53CD92D42B4ACA2A69261`; it contains 821 entries, one launcher and startup manifest, and no PDB files. Site source changed; no production deployment occurred. Continue the global objective and its remaining modules.


### Black Vault custody JSON export · 2026-12-23

Implemented an unsigned local JSON export of server-reported custody events, preserving event order, operation/material IDs, and verification state. The exported file explicitly disclaims server signature and independent forensic attestation. Smoke, Website regressions, and Release build passed. Portable archive: 149,725,628 bytes, SHA-256 58A6569D8BB04E64C2840CFF380CD0366F2611590389D756A460799B086AD0C1, 821 entries, manifest present, no PDB. Production remains unchanged.


### Digital Forensics local timeline export · 2026-12-23

Added a local JSON export for manually entered timeline items. Export keeps researcher-entered event timestamps separate from device-recorded note-save timestamps, includes source references, and disclaims independent verification and signature. Release build (0 warnings/errors), Smoke, all Website/site-tool regressions, and diff checks passed. Portable x64 archive: 149,727,253 bytes; SHA-256 4CE44029BD1040DE0B574B11F64817AA9404EF867ACDDF1098A902DEB879E2B0; 821 entries, manifest present, no PDB. Production unchanged.


### IOC Hunter VirusTotal SHA-256 lookup · 2026-12-23

Added a third provider for exact SHA-256 lookup, protected by active operation membership, UseTools, explicit consent, and exact scope match. The key stays server-side; no external success-path call was made with a real key. Provider-reported content is bounded and audited; results do not prove infection/attribution. Release build (0 warnings/errors), ServerChecks, Smoke, Website/site-tool regressions and API script syntax passed; route inventory 86/134. Portable archive: 149,728,104 bytes; SHA-256 F275D5738EDE62E91BDF042BB6C3D815DCFA2D45626D15B1845C54E7DCC806E3; 821 entries, manifest present, no PDB.
### BLACK OPS VirusTotal response mapping verification · 2026-12-23

Extracted VirusTotal v3 file-report mapping into a pure validator. It now rejects malformed provider payloads and any returned report ID that does not match the exact queried SHA-256, normalizes hash case, and keeps only recognized non-negative analysis counters. Added local checks for valid, mismatched, malformed, and invalid-hash input. Release solution build passed with 0 warnings/errors; ServerChecks, Desktop Smoke, all Website/site-tool regressions and public disclosure checks passed. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-vt-response-validation-20261223-r1-win-x64.zip`: 149,728,122 bytes, SHA-256 `D00CAB53E4FE8CE0ABA3E11965A6067D7951700C2EA8441410EEFD1CA81B731F`, 821 entries, startup files manifest and Desktop executable present, no PDB. No live VirusTotal request or production deployment was performed.
### BLACK OPS Credential Security Lab · 2026-12-23

Implemented a limited offline password-policy check and a six-control self-assessment in the protected BLACK OPS Desktop workspace. The user must confirm they are checking their own password; the local analyzer checks Unicode code-point length and a small set of common, repeated, and sequential patterns, then clears the input field. The UI explicitly says it does not check breach corpora or estimate entropy, and that actual length requirements depend on the service and MFA. Policy answers are not saved or technically verified; training hashes remain open. Release build passed with 0 warnings/errors, the complete Smoke and ServerChecks passed, and all Website/site-tool regressions, disclosure checks, API script syntax and `git diff --check` passed. Portable x64: `artifacts/AstatRadon-0.5.0-blackops-credential-lab-policy-review-20261223-r3-win-x64.zip`, 149,733,263 bytes, SHA-256 `AE530C1B3002C637BE0D4C6CCB8855181BFAABFC049E07493186D2FC82089366`; 821 entries, manifest and Desktop executable present, no PDB. No password is sent to a service or persisted by this feature; no production deployment occurred.
### Credential storage metadata lab follow-up · 2026-12-23

Implemented a local, bounded metadata review in Credential Security Lab. The accepted JSON schema contains only ID, scheme, saltHex and workFactor. Password/hash/digest properties and unknown fields are rejected, IDs must be unique, and input is capped at 64 KiB/500 entries. Findings identify short/reused salts, plaintext or unsalted SHA-256 labels, unknown schemes and missing/non-positive cost parameters without returning IDs or salt values. The feature does not accept or crack hashes and does not determine cryptographic KDF strength. Inputs are cleared and not stored. Smoke tests cover safe/unsafe examples, forbidden hash field, oversize and duplicate IDs. Release solution build, Smoke, ServerChecks, all Website/site-tool regressions, API-script syntax and `git diff --check` passed. Portable x64 `artifacts/AstatRadon-0.5.0-blackops-credential-hash-metadata-lab-20261223-r1-win-x64.zip`, 149,736,645 bytes; SHA-256 `5959AF5CA7EB4BE4B27B0A3C1481AC5ADF8C2C9B109758F0BF7D36B11BE3D3CE`; 821 entries, manifest/executable present, no PDB. Production was not changed.
## BLACK OPS checkpoint · Passive DNS observation triage workflow · 2026-12-23

Added the third reusable Operation Workflow sequence, `dns_observation_triage_v1`. A lead can create four audited, dependent tasks to verify the exact observation and scope, preserve answer/source/time, compare only with operation inventory and passive CT context, then record an independent disposition. The workflow explicitly treats DNS as a lead and does not authorize active resolution or scanning. Desktop exposes the sequence; RU/EN GitHub and public-site descriptions and regressions are updated. Release solution build succeeded with 0 warnings/errors; ServerChecks, Desktop Smoke, all 66 Website regressions, and `git diff --check` passed. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-dns-observation-triage-20261223-r1-win-x64.zip`: 149,743,388 bytes, SHA-256 `8D48CE9A25D736106C3B6121CAEF13B5C1F37D82ED5EA4066BD04513121B0572` (821 entries, launcher and startup manifest present, no PDB). GitHub Quality [#1401](https://github.com/AstatRadon/AstatRadon/actions/runs/51292684821) passed both Windows release/regression and PostgreSQL integration jobs. No production service or live website was changed.
## BLACK OPS checkpoint · Red Team Simulator tabletop · 2026-12-23

Module 15 now has a local, deterministic tabletop path using the ATT&CK Phishing (T1566), Valid Accounts (T1078), and Command and Scripting Interpreter (T1059) technique identifiers. Each synthetic event has a defensive discussion prompt and a manual finding selector; the result counts observed, not observed, out-of-scope, and unreviewed steps without claiming real telemetry or control efficacy. Technique links open the official ATT&CK entries only after user action. No commands, credentials, scripts, or network probes are run. The isolated dynamic lab remains unimplemented. Release build (0 warnings/errors), ServerChecks, Desktop Smoke, all 66 Website regressions, and BLACK OPS public-source regression passed. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-red-team-tabletop-20261223-r1-win-x64.zip`: 149,746,937 bytes, SHA-256 `993C0C8ECE31E1E5EB0A6AF67B676A07F9C8F867C2762C8AE18C74A73B0DAA7B` (821 entries, launcher and startup manifest present, no PDB). GitHub Quality [#1403](https://github.com/AstatRadon/AstatRadon/actions/runs/51295346156) passed both Windows release/regression and PostgreSQL integration jobs. No production service or live website was changed.

### BLACK OPS · сохранение итога tabletop в операцию · 2026-12-23

Лид открытой операции может сохранить ручную сводку Red Team tabletop как обычную задачу операции. Передаются только число ручных отметок и статусы трёх синтетических шагов с ATT&CK ID; описание явно говорит, что реальные источники и телеметрия не проверялись. Используется существующая серверная проверка `ManageTasks`, членства/роли ведущего, открытого состояния операции и аудит; новая привилегия или обход API не добавлены. Release solution build прошёл без предупреждений и ошибок; Desktop Smoke, ServerChecks, все Website/site-tool regressions и BLACK OPS public-source regression прошли; `git diff --check` чистый. Portable x64 `artifacts/AstatRadon-0.5.0-blackops-tabletop-operation-save-20261223-r1-win-x64.zip`: 149747665 bytes, SHA-256 `4024040022AD7D526EEAA2F40A7B56F3A2EBA1B4BAA8F067B8A64BDFBF54CBDA` (821 entries, one launcher and startup manifest, no PDB). Публичные описания GitHub и исходники сайта обновлены; production не развёртывался. Глобальная цель продолжается.

## ASTAT BLACK OPS — фильтры ролей и профессиональных статусов · 2026-12-23

Workspace теперь строит фильтры из серверных каталогов ролей и профессиональных статусов вместо устаревших локальных групп и единственного статуса Analyst. Backend валидирует `role:` и `status:` по текущим записям каталогов; неизвестные значения отклоняются. Старые групповые фильтры API сохранены для совместимости. Website и API-served Workspace script синхронизированы. Release build (0 warnings/errors), Desktop Smoke, ServerChecks, all 66 Website regressions, BLACK OPS public-source regression, and `git diff --check` passed. Portable x64 `artifacts/AstatRadon-0.5.0-blackops-dynamic-role-status-filters-20261223-r1-win-x64.zip`: 149747655 bytes; SHA-256 `388C0F5DFE3CB35DA981E9298F58AF4C5E8F2439D357E1A13EF25E44B060520E`; 821 entries, one launcher, startup manifest present, no PDB.

## BLACK OPS — Operation tabletop summary save · CI result

GitHub Quality [#1405](https://github.com/AstatRadon/AstatRadon/actions/runs/51298248284) passed both Windows release/regression and PostgreSQL community authorization integration jobs for commit `730933fcfe00cdaeb6accafb80503ccb4685bffb`.

### BLACK OPS · интеграция фильтра профессиональных статусов · 2026-12-23

Расширен `scripts/Test-CommunityApi.ps1`: сценарий назначает тестовому участнику Analyst, создаёт его сообщение, проверяет выдачу по `roleFilter=status:Analyst`, повторяет запрос с созданным для теста пользовательским статусом из БД и подтверждает HTTP 400 для отсутствующего статуса. Website-регрессия связывает эти интеграционные проверки с динамическими фильтрами; API-скрипт успешно разобран PowerShell parser. Release build прошёл без предупреждений и ошибок; Desktop Smoke, ServerChecks, все 66 Website regressions, BLACK OPS public-source regression и `git diff --check` прошли. Portable x64 `artifacts/AstatRadon-0.5.0-blackops-status-filter-integration-20261223-r1-win-x64.zip`: 149747644 bytes, SHA-256 `1930C0ACD4750BE91AF01BD2A9B6FFEF5E2964029F0B8BD72868D6D4169ABD7F` (821 entries, launcher and startup manifest present, no PDB). GitHub Quality [#1410](https://github.com/AstatRadon/AstatRadon/actions/runs/51303560091) passed both Windows release/regression and PostgreSQL community authorization integration jobs, including the built-in and custom professional-status filter checks.

## ASTAT BLACK OPS — синхронизация динамических фильтров Desktop · 2026-12-23

Desktop Nexus теперь показывает фильтр «Все пользователи», а остальные варианты загружает из backend-каталогов административных ролей и профессиональных статусов. Удалены фиксированные `AdminModerator`, `AdminGroup` и `Analyst` пункты. Smoke и Website-регрессии проверяют загрузку обеих коллекций и `role:`/`status:` ключи; API принимает ключи только из действующих каталогов. Release build прошёл без предупреждений и ошибок; Desktop Smoke, ServerChecks, all 66 Website regressions, BLACK OPS public-source regression and `git diff --check` passed. Portable x64 `artifacts/AstatRadon-0.5.0-blackops-desktop-dynamic-role-status-filters-20261223-r1-win-x64.zip`: 149747675 bytes; SHA-256 `3761DA08312DA515CD7CB550C9F8FA98A98D221F3F653DC96580AEC40FC92A36` (821 entries, launcher and startup manifest present, no PDB). GitHub Quality [#1412](https://github.com/AstatRadon/AstatRadon/actions/runs/51305986906) passed both Windows release/regression and PostgreSQL community authorization integration jobs.

### BLACK OPS · доступная подпись фильтра Desktop · 2026-12-23

Обновлены видимый prompt и accessibility name фильтра Nexus: он явно включает профессиональные статусы. Release build (0 warnings/errors), полный Desktop Smoke и динамическая Website-регрессия прошли. Portable x64 `artifacts/AstatRadon-0.5.0-blackops-desktop-role-status-filter-label-20261223-r1-win-x64.zip`: 149747656 bytes, SHA-256 `256C828031B05A70AF755D3193E1371DD9DBC5F2A99652BC196DA5DFA1512EA3` (821 entries, launcher and startup manifest present, no PDB). GitHub CI awaits this follow-up commit.
# ASTAT BLACK OPS · планирование реагирования · 2026-12-23

Operation Workflow теперь предоставляет руководителю четвёртый серверный шаблон `incident_response_planning_v1`: четыре последовательно зависимые задачи для проверки полномочий/границ, фиксации происхождения сведений, планирования сдерживания и восстановления и независимого одобрения. Создание задач, зависимостей и семи записей аудита выполняется в одной транзакции существующим lead-only маршрутом `ManageTasks`; закрытые операции и неизвестные шаблоны остаются отклонёнными. Desktop, RU/EN README, каталоги BLACK OPS и публичная страница сайта описывают точные возможности и пределы. План не изолирует систему и не блокирует индикаторы. Release-сборка прошла без предупреждений и ошибок; ServerChecks, полный Desktop Smoke, все 16 локальных Website regression scripts, BLACK OPS public-source regression, PowerShell parser и `git diff --check` прошли. Локальная PostgreSQL-конфигурация отсутствует, поэтому полный API integration вынесен на GitHub CI. Portable x64 `artifacts/AstatRadon-0.5.0-blackops-response-planning-20261223-r1-win-x64.zip`: 149747984 bytes; SHA-256 `B0A3833A1B51C08E943559F75603275C80E610C19BFD8BB5D0E852E544624166`; 821 entries, executable and startup manifest present, no PDB. Production не развёртывался.

## ASTAT BLACK OPS — SPECTRE classic PCAP metadata · 2026-12-23

Добавлен локальный потоковый анализ classic PCAP 2.4 в Desktop Digital Forensics. Поддерживаются файлы до 100 МиБ, до 1 000 000 записей, snap length до 1 МиБ и link type Ethernet, Raw IP и Linux cooked v1. Отчёт содержит число пакетов, временной диапазон, IP-протоколы и частые адреса/порты; payload не сохраняется и не показывается. PCAP-NG, неизвестные link type и захват трафика не поддерживаются. Добавлены Smoke fixtures для little/big endian, UDP/TCP, усечённого пакета и повреждённого файла; публичные каталоги RU/EN уточнены. Release build (0 warnings/errors), Desktop Smoke, ServerChecks, все Website CJS-регрессии, BLACK OPS public-source regression и `git diff --check` прошли. Portable x64 `artifacts/AstatRadon-0.5.0-blackops-spectre-pcap-20261223-r1-win-x64.zip`: 149753799 bytes; SHA-256 `3A16F549D2465ED2EA120BF7E025C5F9D8BB24B4033D0745F1F5B55D10BDB43D`; 821 entries, launcher and `artifacts/startup/files.tsv` present, no PDB. Production не развёртывался.

GitHub Quality [#1417](https://github.com/AstatRadon/AstatRadon/actions/runs/51313809045) успешно прошёл Windows Release/regression и PostgreSQL community authorization integration для SPECTRE PCAP изменения.

## ASTAT BLACK OPS — SPECTRE PCAP-NG support · 2026-12-23

Расширен локальный анализ SPECTRE: Desktop распознаёт classic PCAP и PCAP-NG, в том числе little- и big-endian PCAP-NG section blocks, interface descriptions, enhanced/simple packet blocks и ограниченные параметры точности временных меток. Общие границы: 100 МиБ, 1 000 000 записей, 1 МиБ snap length и 2 МиБ на block; поддерживаются Ethernet, Raw IP и Linux cooked v1. Payload не сохраняется и не показывается. Расширенный DNS/HTTP/TLS разбор, визуализация, Wireshark/TShark и перехват трафика остаются не реализованы. Smoke проверяет classic endian, PCAP-NG обоих порядков байтов, TCP/UDP, truncation и повреждённый block trailer. Release build прошёл без предупреждений и ошибок; Desktop Smoke, ServerChecks, все 66 Website regression scripts, BLACK OPS public-source regression и `git diff --check` прошли. Portable x64 `artifacts/AstatRadon-0.5.0-blackops-spectre-pcapng-20261223-r1-win-x64.zip`: 149756838 bytes, SHA-256 `EAE6E5BE3FB7A5358F0DBEBBC0DAA75E87738F4A94913E80EC0EE6DA55162D82` (821 entries, launcher and `artifacts/startup/files.tsv`, no PDB). GitHub CI is pending for this follow-up; production remains unchanged.

## ASTAT BLACK OPS — SPECTRE selected application metadata · 2026-12-23

### DNS поверх TCP · 2026-12-23

Поддержано декодирование DNS length prefix, если полное сообщение присутствует в одном TCP-пакете; сборка TCP-потоков по-прежнему не выполняется. Smoke проверяет DNS-over-TCP synthetic fixture. Release build (0 warnings/errors) and Desktop Smoke passed. Portable x64 r2 `artifacts/AstatRadon-0.5.0-blackops-spectre-fields-20261223-r2-win-x64.zip`: 149762401 bytes; SHA-256 `C7EF92B68C4F5253520F8A75B169F5292400DC6A180693FD48C0448755754FFB`; 821 entries, startup manifest present, one launcher, no PDB; launcher `--inspect` passed. GitHub Quality [#1422](https://github.com/AstatRadon/AstatRadon/actions/runs/51321418761) passed Windows Release/security/Smoke/Website regressions and PostgreSQL community authorization integration. Production was not deployed.

Локальный анализ classic PCAP и PCAP-NG дополнен ограниченным извлечением первого DNS question, HTTP method/Host и TLS ClientHello SNI, только если нужные байты находятся в доступном префиксе пакета. Payload и остальные HTTP-заголовки не сохраняются; TCP-потоки не собираются. Desktop показывает ограниченную сводку без тела пакета. Smoke проверяет DNS в classic PCAP и PCAP-NG, HTTP Host и TLS SNI. RU/EN описание сайта и публичные каталоги репозитория обновлены, добавлены регрессии на точные формулировки. Release build (0 warnings/errors), Desktop Smoke, ServerChecks, все 66 Website CJS-регрессий, BLACK OPS public-source regression и `git diff --check` прошли. Portable x64 `artifacts/AstatRadon-0.5.0-blackops-spectre-fields-20261223-r1-win-x64.zip`: 149762293 bytes, SHA-256 `2AE7E9F36444FDAFCE6764FBBCCABA5ED2BD334C2506CB37A6964017B15A913A`; 821 entries, one launcher, startup manifest present, no PDB; launcher `--inspect` passed. GitHub Quality #1420 успешно завершился для Windows и PostgreSQL проверок предыдущего SPECTRE increment; CI текущего изменения ожидается после push. Production не развёртывался.

## ASTAT BLACK OPS — SPECTRE directed connection summary · 2026-12-23

Отчёт PCAP/PCAP-NG дополнен сводкой до 20 направленных пар адресов/портов с протоколом и числом пакетов; список ограничен, формируется локально из заголовков, payload не открывается и не сохраняется. Smoke проверяет UDP-поток для classic PCAP и PCAP-NG. Public RU/EN описание и регрессия синхронизированы. Release build прошёл без предупреждений и ошибок; Desktop Smoke, ServerChecks, все 66 Website regression scripts, BLACK OPS public-source regression и `git diff --check` прошли. GitHub Quality [#1419](https://github.com/AstatRadon/AstatRadon/actions/runs/51316710013) passed Windows and PostgreSQL integration checks for PCAP-NG support. Portable x64 `artifacts/AstatRadon-0.5.0-blackops-spectre-connections-20261223-r1-win-x64.zip`: 149758559 bytes, SHA-256 `B66E25914492BAD25B4B8309A63CC3E49614CE946C49699BA50D2CDEBB3002C2` (821 entries, launcher and `artifacts/startup/files.tsv`, no PDB). GitHub CI for this connection-summary follow-up is pending; production remains unchanged.
## Administration Overhaul checkpoint · Registration privilege boundary · 2026-12-23

Re-audited the self-service registration path before adding further privilege-escalation coverage. The endpoint builds its insert from an explicit allowlist of account fields; it does not accept a role or permission value, and the database assigns the default `Member` role. ServerChecks already enforces that the `role` column is absent from the registration insert and that the schema default is `Member`, so this checkpoint adds no duplicate guard. Current verification: ServerChecks passed; the API integration PowerShell script parses; all 86 Community and 134 Program method/path routes map one-to-one to authorization probes. Full IDOR/BOLA route coverage and a live isolated PostgreSQL integration run remain open; no production state was touched.
## Administration Overhaul checkpoint · Equal-priority role management · 2026-12-23

Added the missing runtime regression for the rule that administrators cannot manage an equal-priority account. The test promotes only its disposable target fixture to `Admin`, attempts a lower-role assignment with valid reauthentication, expects 403, confirms the peer remains `Admin`, and asserts no successful role-change audit event. GitHub Quality [#1425](https://github.com/AstatRadon/AstatRadon/actions/runs/51324028375) passed the full isolated PostgreSQL integration and Windows Release, security, Desktop Smoke, legal-gate, and website regressions. Production state was not touched.
## Administration Overhaul checkpoint · Support and user-data separation · 2026-12-23

Added runtime PostgreSQL probes for a support-only actor accessing another account's confidential admin card and private notes. The actor is required to have `ManageSupport` but not `ManageUsers`, `ManageAccounts`, or `ModerateCommunity`; user-card and notes reads must return 403 while support ticket handling continues to work. A note-creation attempt is also denied and the note count remains unchanged. GitHub Quality [#1429](https://github.com/AstatRadon/AstatRadon/actions/runs/51326555027) passed full PostgreSQL integration and Windows Release/security/Smoke/legal/Website checks. Production was unchanged.
## ASTAT BLACK OPS — SPECTRE IPv6 extension headers · 2026-12-23

The local classic PCAP and PCAP-NG analyzers now follow at most eight supported IPv6 Hop-by-Hop, Routing, Fragment, AH, and Destination Options headers within 256 bytes. Non-initial IPv4 and IPv6 fragments are skipped; they are not interpreted as transport headers. Smoke verifies DNS-over-UDP after two IPv6 extension headers and rejection of non-initial fragments in both IP versions. Release build (0 warnings/errors), Desktop Smoke, ServerChecks, all Website regressions, public BLACK OPS disclosure regression, and `git diff --check` passed. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-spectre-ipv6-ext-20261223-r2-win-x64.zip`: 149,762,841 bytes, SHA-256 `BB3D5A1C6AD19626A2C54E30CC784716F464E5DD21D2F6E2C216D866F674F7A5`; 821 entries, one launcher and startup manifest, no PDB. GitHub Quality [#51340151338](https://github.com/AstatRadon/AstatRadon/actions/runs/51340151338) passed the bounded IPv6 parsing change, and [#51341164244](https://github.com/AstatRadon/AstatRadon/actions/runs/51341164244) passed the added non-initial IPv4 fragment guard; both Windows and PostgreSQL jobs passed. Production and live website remain unchanged.

## ASTAT BLACK OPS — SPECTRE declared IP packet boundaries · 2026-12-23

Classic PCAP and PCAP-NG readers now bound IPv4 and IPv6 transport/application parsing to each IP packet's declared length. Invalid short IP lengths and zero-length IPv6 payloads (jumbograms are unsupported) are rejected; bytes beyond the declared packet cannot be misread as ports or application fields. Smoke verifies short declared IPv4/IPv6 payloads fail closed for both summary and application metadata, while existing IPv4/IPv6 extension and fragment tests continue to pass. Release build (0 warnings/errors), Desktop Smoke, ServerChecks, all Website and site-tool regressions, and `git diff --check` passed. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-spectre-ip-length-20261223-r1-win-x64.zip`: 149,762,909 bytes, SHA-256 `C5C41D64A0B920F84839691945F6A8EFECFF31283FBFB3E86EFF5604CED77476`; 821 entries, one launcher and startup manifest, no PDB. GitHub Quality [#51344369451](https://github.com/AstatRadon/AstatRadon/actions/runs/51344369451) passed Windows Release/regressions and PostgreSQL API integration. Production and the live site are unchanged.
## ASTAT BLACK OPS — Vulnerability Hunter EPSS context · 2026-12-23

Enrich the already operation-scoped, consent-gated exact-CPE NVD result with FIRST EPSS probabilities for the bounded CVE page. Clearly disclose both public sources before the request, treat EPSS only as prioritization context, keep the NVD result if EPSS is unavailable, and preserve the distinction between applicability hypotheses and verified installed vulnerabilities. Verify server/client/UI behavior, regressions, portable packaging and GitHub CI. Do not deploy production.

## ASTAT BLACK OPS — Explicit operation-linked YARA reports · 2026-12-23

Arsenal now offers a separate confirmation to submit a completed local YARA report to a user-selected active BLACK OPS operation. Only the capped report metadata/output is sent; the sample bytes and local path remain on the device. The result is classified as a hypothesis, and the server applies the `SubmitMaterials` capability gate and operation audit. Desktop Release build succeeded with 0 warnings/errors and Desktop Smoke passed 221 checks. ServerChecks, Desktop Smoke (221 checks), all 78 Website/site-tool regressions, legal-gate verification, and diff checks passed. Portable x64 package verification passed; GitHub Quality #1456 passed Windows and PostgreSQL integration; follow-up Quality #1457 passed Windows Release/security/Smoke/legal/site regressions and PostgreSQL integration. The RU/EN README, BLACK OPS docs, changelog, and public page source have been updated; hosted production remains unchanged.

## ASTAT BLACK OPS — ASTAT SHADOW on-demand DNS snapshots · 2026-12-23

Implemented the first ASTAT SHADOW slice: a member with `UseTools` can explicitly confirm an on-demand public DNS lookup for a domain that exactly matches one item in an active operation's authorized scope. The server stores bounded records, UTC time, SHA-256 and baseline/unchanged/changed status; history is member-scoped, audit entries capture snapshots and changes, and eligible MFA-enabled members receive metadata-only notifications on change. Desktop has an external-query disclosure dialog and recent-history display. Automated/background monitoring and certificate monitoring remain open. Release build (0 warnings/errors), ServerChecks, Desktop Smoke (220), all 12 available Website/tool regressions, API integration script syntax and `git diff --check` passed. The PostgreSQL integration probe is added but could not run locally because `.tools/services/local-pg.xml` is absent. Portable archive `artifacts/AstatRadon-0.5.0-blackops-shadow-dns-r2-win-x64.zip`: 150,967,641 bytes, SHA-256 `5B36CBFB7C066B1080B78D8C38AEDDEFFB21396953DCFDEA4E97612E32D9C395`, 825 entries, launcher and startup manifest present, no PDB files. GitHub Quality #1465 (`51390804607`) passed Windows Release/security/Smoke/legal/site regressions and PostgreSQL integration. No production deployment has been performed.

## ASTAT BLACK OPS — ASTAT SHADOW CT snapshots · 2026-12-23

Extended the partial ASTAT SHADOW module with explicitly confirmed, on-demand Certificate Transparency snapshots for an exact domain item in an active operation scope. The server stores bounded crt.sh records, observation time, a deterministic SHA-256 and baseline/unchanged/changed status; DNS and CT snapshots share the member-scoped operation history. Changes are audited and create metadata-only notifications for eligible members with MFA. Desktop includes a dedicated external-query disclosure. Background monitoring remains unimplemented. Release build passed with 0 warnings/errors; ServerChecks, Desktop Smoke, Website/source regression suite, route inventory (137 Program routes), API integration-script syntax and diff checks passed. Local PostgreSQL integration could not run because `.tools/services/local-pg.xml` is absent. No production service or live website was changed.
## ASTAT BLACK OPS — SPECTRE protocol-filter slice · 2026-12-23

SPECTRE locally filters PCAP/PCAP-NG summaries by TCP, UDP, ICMPv4, or ICMPv6 while scanning the capture. The report retains the total file packet count and separately reports packets contributing to filtered summaries. Desktop asks before analysis and keeps the selector dark and accessible. Desktop Smoke, ServerChecks, all 78 Website/site-tool regressions, Release solution build (0 warnings/errors), and `git diff --check` passed. Portable x64 `artifacts/AstatRadon-0.5.0-blackops-spectre-protocol-r4-win-x64.zip`: 150,970,177 bytes, SHA-256 `68BB0C601D203E94BE4DD1CAF442566AE3D97B94C8576A3CB857863D6EB1D1C9`, 825 entries, one launcher, startup manifest present, no PDB files. Address/port filters, graphs, and TCP stream reassembly remain unimplemented; no payload is retained. Production and live Website remain unchanged.


## ASTAT BLACK OPS — SPECTRE address and port filter slice · 2026-12-23

Desktop and both bounded local readers combine an optional protocol with an exact IPv4/IPv6 address and/or port filter during the capture scan. The same endpoint must satisfy address and port criteria; matching affects protocol, endpoint, connection, and selected application-field summaries. Reports state each active criterion and keep total captured-record count separate. Smoke validates IPv4 and IPv6 matching, port matching, combined no-match, and both capture formats. Desktop Smoke and ServerChecks passed, all 78 Website/site-tool regressions passed, and Release build completed with 0 warnings/errors. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-spectre-address-port-r5-win-x64.zip`: 150,971,284 bytes, SHA-256 `C4214DF6A0FCE6FE70E2D7AD4C17DF77611BA9FBE1C07AEDFDFEFF8BDD4D2E8A`, 825 entries, startup manifest present, one launcher, no PDB files; launcher `--inspect` passed. GitHub Quality [#51401602151](https://github.com/AstatRadon/AstatRadon/actions/runs/51401602151) passed Windows Release/security/Smoke/legal/Website checks and PostgreSQL integration. Production and live Website remain unchanged.

## ASTAT BLACK OPS — ASTAT CERBERUS Windows Sandbox profile · 2026-12-23

CERBERUS now prepares a local SHA-256-verified copy and a Windows Sandbox `.wsb` profile with networking, clipboard, printer, audio, video, and vGPU disabled and the sample mounted read-only. The Desktop never launches the sample or the Sandbox profile; the user must open the profile manually. Local staging is bounded to 100 MiB and rejects UNC/reparse paths, profile overwrite of the source, and non-`.wsb` output. This remains partial: process/filesystem/registry monitoring and VM snapshots are not implemented. Full Release solution build passed with 0 warnings/errors; Desktop Smoke, ServerChecks, all 78 Website/site-tool regressions, and `git diff --check` passed. A PostgreSQL integration test was not applicable to this local-only change. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-cerberus-sandbox-r6-win-x64.zip`: 150,975,530 bytes, SHA-256 `F38763A5D0E60EEF151C105B89B34BF96713F5AC7853A8744EC48454EEAE5A39`, 825 entries, one launcher, startup manifest present, no PDB files; bundled launcher `--inspect` exited successfully. GitHub Quality [#51405481910](https://github.com/AstatRadon/AstatRadon/actions/runs/51405481910) passed Windows release/regression and PostgreSQL community authorization integration. Live Website and production API remain unchanged.

## ASTAT BLACK OPS — ASTAT HYDRA synthetic defensive graph · 2026-12-23

Expanded the local tabletop into an ASTAT HYDRA defensive model. It builds a deterministic directed chain from the three synthetic ATT&CK discussion steps and ranks only manually marked, unconfirmed detection gaps ahead of unreviewed items. Observed controls remain follow-up evidence; out-of-scope steps are excluded from priorities. The Desktop displays the graph and ordered discussion priorities. No real systems, telemetry, vulnerabilities, commands, or network activity are assessed. HYDRA remains partial: multi-scenario editing, real operation data integration, consequence modelling, and risk scoring are not implemented. The Release solution build passed with 0 warnings/errors; Desktop Smoke, ServerChecks, all 78 Website/site-tool regressions, and `git diff --check` passed. A PostgreSQL integration test is not applicable to this local-only change.  Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-hydra-tabletop-r7-win-x64.zip`: 150,978,535 bytes, SHA-256 `DB76461844FEE8ECA77156F35D41A0AE46A29A69D627FBB558297069BAF45E35`, 825 entries, one launcher, startup manifest present, no PDB files; bundled launcher `--inspect` exited 0. GitHub Quality [#51409082970](https://github.com/AstatRadon/AstatRadon/actions/runs/51409082970) passed Windows release/regression and PostgreSQL community authorization integration.

## ASTAT BLACK OPS — ASTAT NEMESIS response coordination · 2026-12-23

Added a lead-only `nemesis_response_coordination_v1` server task template with five sequential dependency-linked tasks and an audit record for each task/edge. It covers exact owned/managed asset and authority, evidence context, human-reviewed containment options, a separate scoped approval, and recovery/handoff review. Desktop exposes it only to operation leads. The workflow records and coordinates decisions but does not isolate hosts, block indicators, collect endpoint data, launch commands, or send external data automatically. NEMESIS remains partial: no managed infrastructure connector, approval-bound execution, response automation, or notification/CERT transport exists. The Release solution build passed with 0 warnings/errors; Desktop Smoke, ServerChecks, all 78 Website/site-tool regressions, API integration-script syntax, and `git diff --check` passed. The PostgreSQL integration test is included in GitHub CI. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-hydra-nemesis-r8-win-x64.zip`: 150,978,786 bytes, SHA-256 `58FBDF9991EAA6D5BE4F0951332EDFC7747F063D7CB269AE8DCC33366DC937DF`, 825 entries, one launcher, startup manifest present, no PDB files; bundled launcher `--inspect` exited 0. GitHub Quality [#51409082970](https://github.com/AstatRadon/AstatRadon/actions/runs/51409082970) passed Windows release/regression and PostgreSQL community authorization integration.


## Public status audit · 2026-12-23

Corrected the BLACK OPS public catalog to reflect on-demand Certificate Transparency in ASTAT SHADOW and clarified that ‘Partial’ means only listed capabilities are present. README history now describes current BLACK OPS access and experimental modules accurately, including the limited HYDRA, CERBERUS, and NEMESIS implementations. No capability or deployment changed.

## Проверка публикации BLACK OPS · 2026-12-23

Публичная `/black-ops/` отвечает HTTP 200 и содержит заголовок и 25 карточек модулей, но её опубликованные описания не включают текущие инкременты ASTAT SHADOW DNS/CT. Только-читающий `scripts/Test-PublicSiteRelease.ps1` подтвердил доступность остальных проверенных маршрутов, готовность `/health` и `/api/health`, а также совпадение публичного каталога API и download manifest (149,011,451 байт; SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`). Preflight завершился с двумя ошибками: `/terms/` и `/privacy/` возвращают HTTP 404. Источники BLACK OPS и публичная документация GitHub уже содержат более новые статусы, однако общий site release gate не пройден; production-публикация остаётся не выполненной. Утверждать юридические тексты или обходить gate нельзя.

## ASTAT BLACK OPS — просмотр серверных версий Operation Report · 2026-12-23

В истории серверных версий добавлен просмотр Markdown прямо в отдельном прокручиваемом диалоге Desktop; текст можно выделять. Возможность использует уже проверенную сервером историю из последних 20 версий, не меняет неизменяемые снимки и не обходит проверку SHA-256. Экспорт сохранён отдельно.
Проверка этой версии: Release solution build завершился с 0 предупреждений и ошибок; Smoke, ServerChecks и все 66 Website проверок прошли. Portable x64 `artifacts/AstatRadon-0.5.0-blackops-report-preview-20261223-r2-win-x64.zip`: 150,978,954 байта, SHA-256 `B3D05E2E4AF2113DF24CECBDD6D3D6695EAECA7B118D4C45CDEF384C5F6BDF8C`; 825 записей, ровно один launcher и Desktop EXE, `artifacts/startup/files.tsv`, PDB отсутствуют. Упакованный launcher `--inspect` завершился с кодом 0.
## ASTAT BLACK OPS — ASTAT CERBERUS guest-only monitoring · 2026-12-23

Продолжается реализация модуля 23: профиль Windows Sandbox запускает встроенный наблюдатель внутри гостя. Он сравнивает периодические снимки до 512 процессов, до 256 файлов верхнего уровня в каждой из четырёх ограниченных папок и четырёх ключей Run/RunOnce; запуск копии образца требует точного ввода `RUN` внутри Sandbox. Сбор ограничен пятью минутами или 10 000 событиями, отчёт остаётся внутри гостя и исчезает при его закрытии. Сеть и host redirections отключены, staging-каталог подключается read-only. Release build, Smoke, ServerChecks, Website tests, PowerShell parser, portable archive and launcher inspection passed; VM snapshots and full continuous monitoring remain open.

## ASTAT BLACK OPS — CERBERUS Sandbox availability disclosure · 2026-12-23

Desktop checks for `WindowsSandbox.exe` and warns when the current computer cannot open the profile; a profile can still be prepared for another compatible computer. On the checked Windows 10 Pro 22H2 build 19045, the executable is absent and DISM does not recognize `Containers-DisposableClientVM`, so no local end-to-end Sandbox run is claimed. Release build completed with 0 warnings/errors; Desktop Smoke, ServerChecks, all 12 Website regression scripts, and `git diff --check` passed. Full continuous monitoring and VM snapshots remain open; production was unchanged.

## ASTAT BLACK OPS — ASTAT Terminal: локальная read-only консоль · 2026-12-23

В BLACK OPS добавлена локальная консоль для одной выбранной лабораторной папки. Набор фиксирован: `help`, `pwd`, `ls`, просмотр UTF-8-файла до 64 КиБ и SHA-256 файла до 100 МиБ. Shell, запуск процессов, изменение файлов, сеть и удалённые серверы не поддерживаются; выход из выбранной области и переходы по ссылкам отвергаются. Журнал в памяти текущей страницы хранит до 100 команд и размер вывода, но не содержимое. Release build без предупреждений и ошибок; Desktop Smoke проверил рабочие команды, хеш, отказ traversal и shell, границы журнала и подключение UI. Production и live-сайт не менялись.

## ASTAT BLACK OPS — ASTAT Terminal: серверная проверка перед командами · 2026-12-23

Каждая поддерживаемая команда теперь требует повторной серверной проверки `UseTools`, активного членства и состояния операции. Проверка удерживает shared row lock операции и участника до аудита; закрытие операции и отзыв доступа не могут проскочить между проверкой и записью события. Серверный журнал хранит только ключ команды и SHA-256 отпечаток выбранной папки; путь, аргументы, файлы и локальный вывод остаются на устройстве. Документация прямо отмечает, что сервер пока не проверяет связь локальной папки с текстовым scope операции. Release build без ошибок и предупреждений; проверки ServerChecks и Desktop Smoke подтверждают контракт маршрута и запрет запуска локальной команды при отказе сервера. Production не менялся.

- 2026-12-23: `scripts/Test-CommunityApi.ps1` прошёл полный PostgreSQL-интеграционный набор, включая конкурентную гонку ASTAT Terminal: транзакция отзыва `UseTools` удерживает блокировку, запрос ожидает её, после commit получает 403, а количество успешных событий аудита не растёт. Инкремент затрагивает тест и документацию; portable-пакет, production API и live-сайт не менялись.

- 2026-12-23: Full PostgreSQL integration passed after adding a BLACK OPS cross-operation Target Matrix entity review test. A member of operation A cannot review an entity belonging to operation B; the API returns 403 and PostgreSQL confirms no review state or reviewer mutation.

- 2026-12-23: Full PostgreSQL integration passed after strengthening Attack Surface IDOR tests with a valid exact-version CPE and an actor who belongs to both operations. Patch, revision-history, and scoped NVD lookup through the wrong operation URL all return 403 without changing the source record or creating revision history.
## ASTAT BLACK OPS — Immutable operation audit · 2026-12-23

PostgreSQL now rejects direct UPDATE, DELETE and TRUNCATE of operation audit rows. Cascading cleanup with deletion of an owning operation remains supported. Full PostgreSQL integration exercises all three blocked writes and confirms that the authorized row is unchanged. This protects against ordinary writes under the application database role; a database owner/superuser can still change the schema or disable triggers. Full PostgreSQL integration, Release build, ServerChecks, Desktop Smoke, API test syntax, portable x64 assembly, archive inspection, and launcher `--inspect` passed. All 66 Website regressions passed after removing temporary build/deployment metadata from historical public changelog entries. No production state was changed.
## ASTAT BLACK OPS — Black Vault custody immutability · 2026-12-23

PostgreSQL now rejects direct UPDATE, DELETE and TRUNCATE of Black Vault custody events, while preserving cascade cleanup with deletion of a material. The full PostgreSQL API integration verifies the three blocked writes, confirms all ten original events remain, then deliberately disables the fixture trigger inside a transaction to simulate privileged database tampering; API attachment access fails closed and custody verification reports `verified=false`. This trigger protects ordinary row writes but is not tamper-proof against database owners or superusers who can alter or disable schema protections. Full solution Release build (0 warnings/errors), ServerChecks, Desktop Smoke, all 66 Website checks, all 12 site checks, and Intel routing passed. Portable x64 archive has 825 entries, one launcher, one Desktop executable, one startup manifest, and no PDB files; launcher `--inspect` passed. Archive size 150,987,551 bytes; SHA-256 `3DB0E9D10CC74BFAA702A0D5A318786717F1005276CF4CF16A8D5038D7523E1E`. No production state changed.
## ASTAT SPECTRE — точные фильтры PCAP отражены в каталоге · 2026-12-23

Каталоги BLACK OPS на GitHub теперь указывают фильтры, уже поддержанные локальным анализатором PCAP/PCAP-NG: TCP, UDP, ICMPv4/ICMPv6 и точный IP-адрес/порт. Добавлена двуязычная регрессия публичного каталога. UI сайта уже содержал корректное описание. Проверка публичного BLACK OPS каталога прошла; продуктовый код и production не менялись.
## ASTAT BLACK OPS — ASTAT HYDRA local scenario editor · 2026-12-23

Desktop now edits, imports, and saves local synthetic tabletop scenarios as JSON. The bounded schema accepts 2–12 steps, unique IDs matching the MITRE T#### format (catalog existence is not checked), a scenario name up to 100 characters, step names up to 120 characters, and event/prompt text up to 400 characters. JSON is parsed as text and never executed; scenarios are not synchronized to operation data. The local graph accepts the selected definition and its manual findings. Real systems, telemetry, consequence modelling, and risk scoring remain out of scope.

Release solution build: 0 warnings, 0 errors. Desktop Smoke passed, including custom four-step scenario graph, deterministic priorities, duplicate/invalid MITRE IDs, and the 16 KiB JSON ceiling. ServerChecks, all 66 Website regression scripts, focused public-catalog regression, and git diff --check passed. Portable x64 archive: `artifacts/AstatRadon-0.5.0-blackops-hydra-json-editor-20261223-r1-win-x64.zip`, 150,987,914 bytes, SHA-256 `64165ED2E1BF832712FEDA9725C7ACD1A7059155544754BF9B8E236EF6A53F03`; 825 entries, one launcher, one Desktop executable, one startup manifest, no PDB; launcher `--inspect` passed.

No production state changed.

## ASTAT BLACK OPS — YARA integration status clarified · 2026-12-23

Исправлена RU/EN документация GitHub: ограниченный локальный YARA 4.6.0 в Arsenal уже частично реализован, а проверка совместимости остальных перечисленных инструментов остаётся планом. Отдельно указано, что единого ASTAT Tool Engine с общими проверками, отменой, прогрессом, результатами и экспортом пока нет. Это документационное исправление; сайт и программный код не менялись. Проверены публичный каталог Black Ops и доступность исходных страниц.
## ASTAT BLACK OPS — Межоперационная изоляция задач · 2026-12-23

Расширена PostgreSQL-интеграция для проверки привязки задач к операции: руководитель, состоящий в обеих тестовых операциях, пытается изменить статус, исполнителя, срок и зависимость задачи другой операции. Проверка дополнительно сверяет, что запись чужой задачи и таблица зависимостей остались без изменений. Синтаксис тестового PowerShell-скрипта и маршрутная классификация прошли локально; полная интеграция ожидает GitHub CI, поскольку локальный тестовый PostgreSQL-каталог и секрет для него отсутствуют. Production не затрагивался.
## ASTAT BLACK OPS — Локальный манифест Evidence Vault · 2026-12-24

Продолжено развитие Digital Forensics: на странице проверки целостности добавлен локальный экспорт JSON-манифеста записей Evidence Vault. Он содержит только метаданные, уже сохранённые при добавлении доказательства: имя, ожидаемый SHA-256, размер, время добавления, тип защиты и наличие ссылки на локальную копию. Исходный путь не экспортируется; манифест не открывает файлы и не подменяет отдельную проверку целостности. Обновлены двуязычные описания публичного BLACK OPS и регрессия сайта. Release build (0 warnings/errors), Desktop Smoke, ServerChecks и все 12 доступных site-tool regressions passed. GitHub Quality #1507 прошёл Windows Release/regressions и полный PostgreSQL integration. Portable x64: `artifacts/AstatRadon-0.5.0-blackops-evidence-manifest-20261224-r1-win-x64.zip`, 151,002,380 bytes, SHA-256 `E3450D260316040953E1AB384C83F848C34CCC02E7E66B10F77C91C751E4E7A8`; 825 entries, launcher and startup manifest present, no PDB; launcher `--inspect` passed. Production не изменялся.
## ASTAT SPECTRE — ограниченная сборка TCP-потоков · 2026-12-24

SPECTRE теперь локально собирает непрерывный префикс TCP для анализа DNS-over-TCP, HTTP method/Host и TLS ClientHello SNI. Память ограничена 256 потоками и 16 КиБ на поток; при пропуске последовательности разбор потока прекращается, повторы и перекрывающиеся сегменты игнорируются. Байты payload не сохраняются после анализа и не показываются. Добавлены Smoke-сценарии разделённого HTTP-запроса в classic PCAP и PCAP-NG, повтора сегмента и разрыва последовательности. Полная Release-сборка: 0 предупреждений и ошибок; Desktop Smoke, ServerChecks и все 12 site-tool проверок прошли. Portable x64: `artifacts/AstatRadon-0.5.0-blackops-spectre-tcp-reassembly-20261224-r1-win-x64.zip`, 151004361 байт, SHA-256 `1107C94EF6AA277641D22F1021D39A27C4ADD8DF7BE639F1F03BFFFB0C1AB817`, 825 элементов, один launcher, один startup manifest, PDB нет. GitHub CI для этого изменения ещё не запускался; production сайт и API не менялись.
## ASTAT BLACK OPS — Structured local Tool Engine result · 2026-12-24

Завершённые Arsenal-операции с результатом теперь возвращают JSON-конверт версии 1: идентификатор операции, UTC-время начала и окончания, длину текстового поля Arsenal и результат; исходный ввод не включается. Это охватывает общий Tool Engine и специализированные операции, которые возвращают результат через Arsenal. Вне этого пути остаются экраны, открывающие отдельные редакторы, а общие схемы проверки параметров и области, единая авторизация и измеряемый этапный/процентный прогресс остаются открытыми требованиями; отдельный индикатор активности показан без фиктивных процентов. Smoke проверяет метаданные и отсутствие исходного ввода. Полная Release-сборка прошла без предупреждений и ошибок; Desktop Smoke, ServerChecks и все 12 site-tool регрессий прошли. Публичные RU/EN BLACK OPS страницы и репозиторные документы обновлены. Portable x64 `artifacts/AstatRadon-0.5.0-blackops-arsenal-activity-20261224-r3-win-x64.zip`: 151006900 байт, SHA-256 `07657A1F8C7C039312DE73F626E7903C4D7CEDE5A4085250B984FBB7CD23BDD7`, 825 элементов, один launcher, один startup manifest, PDB нет; launcher `--inspect` прошёл. GitHub Quality [#1518](https://github.com/AstatRadon/AstatRadon/actions/runs/51475748657) прошёл Windows Release/regressions и полный PostgreSQL integration, включая новую регрессию индикатора активности. Production сайт и API не менялись.

## ASTAT BLACK OPS — Общая проверка параметров Tool Engine · 2026-12-24

Общий локальный Tool Engine теперь централизованно проверяет наличие обязательного текста и предел 2 000 000 символов. Для генерации байтов проверяется диапазон 1–65 536; до запуска парсеров проверяются Base64, Hex, двоичные/десятичные числа, JSON и XML. Desktop показывает причину отказа, а прямой вызов Execute также применяет эту проверку и сохраняет прежние типизированные ошибки парсеров. Необязательный ввод поддержан только для операций генерации UUID, примера JSON и просмотра сетевых интерфейсов. Это валидация формата; проверка сетевой области и разрешения не добавлена.

Полная Release-сборка прошла без предупреждений и ошибок. Desktop Smoke и ServerChecks прошли; все 12 site-tool регрессий прошли, включая публичное раскрытие точных ограничений проверки. Portable x64 `artifacts/AstatRadon-0.5.0-blackops-tool-validation-20261224-r4-win-x64.zip`: 151,008,790 байт, SHA-256 `37871FC28968D78758D92587640488913DEBFAED8F4AF1E1B59FB58D70889B2C`; 825 элементов, один launcher, один `files.tsv`, PDB нет; launcher `--inspect` завершился с кодом 0. GitHub Quality [#1520](https://github.com/AstatRadon/AstatRadon/actions/runs/51480054924) прошёл Windows Release/regressions и полную PostgreSQL-интеграцию. Изменения опубликованы только в исходниках и документации; production сайт и API не развёртывались.


## ASTAT BLACK OPS — CI Tool Engine parameter validation · 2026-12-24

GitHub Quality [#1520](https://github.com/AstatRadon/AstatRadon/actions/runs/51480054924) прошёл Windows Release, ServerChecks, Desktop Smoke, legal/site regressions и полную PostgreSQL-интеграцию. Portable package и локальные проверки описаны выше. Production сайт и API не развёртывались.

## ASTAT BLACK OPS — Nmap integration blocker documented · 2026-12-24

Проверено наличие Nmap в локальной среде: исполняемый файл отсутствует. По официальным условиям Nmap, перераспространение Windows-пакета с Npcap требует отдельного разрешения, а условия встраивания технологии Nmap требуют проверки NPSL/OEM. Поэтому установка и включение в portable не выполнялись. Arsenal показывает отдельный недоступный пункт Nmap с причиной; существующая ограниченная проверка TCP connect на .NET не представлена как Nmap. RU/EN описание GitHub и публичные страницы сайта уточнены; добавлена регрессия этих заявлений. Следующий шаг по Nmap зависит от отдельного разрешения на распространение/встраивание и проверки лицензии. Production не изменялся.

GitHub Quality [#1522](https://github.com/AstatRadon/AstatRadon/actions/runs/51484071316) прошёл Windows Release/regressions и полную PostgreSQL-интеграцию. Коммит `da7172c5be1001b1c370ec661b33eae73f5cc70f` опубликован в GitHub; production сайт и API не развёртывались.

## ASTAT BLACK OPS — Предварительная проверка лицензий инструментов · 2026-12-24

Для всех 12 инструментов этапа 5 создана матрица с официальными источниками, текущим состоянием платформы и конкретными воротами упаковки. Подтверждено различие между лицензией проекта и лицензиями bundled-компонентов: Wireshark/TShark GPLv2-or-later и возможные отдельные Npcap/USBPcap условия; ExifTool под лицензиями Perl; Ghidra Apache-2.0 с module-specific notices и Java 25; Volatility 3 с VSL, который распространяет source-publication обязанности на некоторые additions/wrappers; Autopsy, CyberChef и ZAP требуют отдельной проверки компонентов; ClamAV GPLv2; Binwalk MIT с проверкой дополнительных зависимостей. YARA уже поставляется с BSD-3-Clause notice; SHA-256 локального `yara64.exe` записан, но upstream revision/hash manifest отсутствует, поэтому происхождение файла ещё не подтверждено одним этим хешем. Ничего не установлено и не добавлено в поставку. Документация GitHub, RU/EN README и публичные BLACK OPS страницы сайта ссылаются на матрицу; добавлена site regression. Продолжение интеграций требует точного выбора версии и проверки зависимости, источника и тестов; Nmap дополнительно требует соответствующих OEM-разрешений. Production не изменялся.

GitHub Quality [#1524](https://github.com/AstatRadon/AstatRadon/actions/runs/51487447860) прошёл Windows Release/regressions и полную PostgreSQL-интеграцию. Коммит `e3f1023e72110670c274197a70365edbae068416` опубликован; production сайт и API не развёртывались.
## ASTAT BLACK OPS — ссылки на записи в Operation Report · 2026-12-24

Снимок отчёта теперь показывает стабильные ID рядом с материалами, задачами, сущностями матрицы и активами поверхности. Поле выводов подсказывает ссылаться на эти ID, чтобы читатель мог найти исходную запись. Ссылка не подтверждает точность вывода. Release-сборка прошла без предупреждений и ошибок; Desktop Smoke — 242, ServerChecks — 124; все 12 site-tool проверок и публичная проверка раскрытия прошли. Portable x64 `artifacts/AstatRadon-0.5.0-blackops-report-stable-references-20261224-r12-win-x64.zip`: 151 010 137 байт, SHA-256 `5939AFAD6184AD42A6CA89712BBB769C750FADDC052A2CDA6C86B6F622DE74AA`; 825 элементов, один запускатель, один `files.tsv`, PDB нет; `--inspect` завершился с кодом 0. `git diff --check` прошёл. GitHub Quality [#1537](https://github.com/AstatRadon/AstatRadon/actions/runs/51511452215) прошёл Windows Release/regression и PostgreSQL API-интеграцию; production не развёртывался.
## ASTAT BLACK OPS — ссылки на согласования и журнал событий · 2026-12-24

API истории операции теперь возвращает стабильный числовой ID события журнала, а отчёт показывает ID согласований и событий рядом с их содержимым. Аналитик может сослаться на конкретную запись через `[APPROVAL ID]` и `[EVENT ID]`; идентификаторы помогают найти запись, но не подтверждают её достоверность. Release build прошёл без предупреждений и ошибок; Desktop Smoke — 242, ServerChecks — 125; все 12 site-tool проверок и публичная проверка раскрытия прошли. Portable x64 `artifacts/AstatRadon-0.5.0-blackops-report-all-record-ids-20261224-r13-win-x64.zip`: 151 010 211 байт, SHA-256 `AC588ED50F2D69E664924CFFB8F7ECF9EE6AA8FAEA45791B97B8CDE45968AA3C`; 825 элементов, один запускатель, один `files.tsv`, PDB нет; `--inspect` прошёл. GitHub Quality [#1539](https://github.com/AstatRadon/AstatRadon/actions/runs/51514692299) прошёл Windows Release/regression и PostgreSQL API-интеграцию; production не развёртывался.
## ASTAT BLACK OPS — проверка ссылок отчёта · 2026-12-24

Desktop сверяет ссылки MATERIAL, TASK, ENTITY, ASSET, APPROVAL и EVENT в выводах с записями текущей выгрузки. При неизвестных ссылках показывает предупреждение и предлагает исправить текст или продолжить. Проверка не подтверждает содержание выводов. Release и Smoke (242), 12 site-tool проверок и public-disclosure gate прошли. Portable x64 `artifacts/AstatRadon-0.5.0-blackops-report-citation-check-20261224-r14-win-x64.zip`: 151 010 788 байт, SHA-256 `14BB8D1AD072771437E7F0D27393382EB22C95EC6EFA9751E9208B4624C78DE8`; 825 элементов, один запускатель и манифест, PDB нет; `--inspect` прошёл. GitHub Quality [#1541](https://github.com/AstatRadon/AstatRadon/actions/runs/51517890752) прошёл Windows Release/regression и PostgreSQL API-интеграцию; production не развёртывался.

## ASTAT BLACK OPS — сроки и резервные копии Black Vault · 2026-12-24

Участники видят план пересмотра материала. Руководитель с правом проверки может установить дату и удержание с записью причины в журнале. Удержание подавляет отметку о наступившем сроке; автоматическое удаление и юридическое исполнение удержания не реализованы. Desktop позволяет создать защищённую паролем копию отдельного проверенного вложения AES-GCM с PBKDF2-SHA256, проверить её и сохранить расшифрованное содержимое локально. Пароль необходимо хранить отдельно. Это не резервная копия всей базы.

Release прошёл без предупреждений и ошибок. Smoke проверяет восстановление, неверный пароль и изменение шифротекста. ServerChecks, 12 проверок сайта и проверка публичного описания прошли. Portable x64 `artifacts/AstatRadon-0.5.0-blackops-vault-backup-20261224-r18-win-x64.zip` содержит 825 элементов, один запускатель и манифест, без PDB. SHA-256 `739B74A28E4E2B64DDC7022B86101043207B9709A5C5A5DD9AE7214EB37B80B3`; `--inspect` прошёл. PostgreSQL-интеграция проверяется в GitHub CI. Production не развёртывался.

GitHub Quality [#1546](https://github.com/AstatRadon/AstatRadon/actions/runs/51524892399) успешно завершил Windows Release/regression и PostgreSQL API-интеграцию после добавления классификации маршрутов.

## ASTAT BLACK OPS — очередь пересмотров Black Vault · 2026-12-24

В операции доступен список просроченных пересмотров материалов. Сервер проверяет право чтения и членство, исключает удержанные материалы, возвращает до 300 записей с отметкой об усечении. Автоматического удаления нет.

Release прошёл без предупреждений и ошибок, Smoke, ServerChecks и проверка публичного описания прошли. Проверена классификация 141 маршрута Program и 86 Community. Portable x64 `artifacts/AstatRadon-0.5.0-blackops-due-reviews-20261224-r19-win-x64.zip` содержит 825 элементов, один запускатель и манифест, без PDB. SHA-256 `954DA994597A7C17BA260A8AF3F1994146A3E5C7540EF9395146A7D61B865E4D`; `--inspect` прошёл. GitHub CI ожидается. Production не развёртывался.

GitHub Quality [#1548](https://github.com/AstatRadon/AstatRadon/actions/runs/51527015729) успешно завершил Windows Release/regression и PostgreSQL API-интеграцию.

## ASTAT BLACK OPS — резервирование PostgreSQL · 2026-12-24

Добавлен помощник потокового резервирования PostgreSQL в зашифрованный age-архив. Он проверяет расшифровку и разбор pg_restore, сохраняет SHA-256 и отказывается перезаписывать существующий файл. Для восстановления предусмотрена инструкция docs/POSTGRES_BACKUP.md и изолированная проверка в CI. Роли, конфигурацию и ключи нужно сохранять отдельно. Регламент хранения и внешнее размещение требуют настройки оператором. Production не изменялся.

GitHub Quality [#1552](https://github.com/AstatRadon/AstatRadon/actions/runs/51529468846) прошёл Windows и PostgreSQL, включая реальное восстановление зашифрованного архива в отдельную тестовую базу. В CI использованы инструменты PostgreSQL из контейнера версии 16.

## ASTAT BLACK OPS — независимая проверка экспорта цепочки · 2026-12-24

Desktop проверяет экспорт JSON пересчётом каждого SHA-256 и последовательности, не доверяя флагу сервера. Проверка не подтверждает источник, подлинность или полноту полностью пересчитанной цепочки. ServerChecks проверяет корректный экспорт и изменение данных. Release и Smoke прошли. Portable x64 `artifacts/AstatRadon-0.5.0-blackops-custody-verify-20261224-r20-win-x64.zip` содержит 825 элементов, один запускатель и манифест, без PDB. SHA-256 `887956AD1CC97FD5374B5FF28480B5BD91C9128A6467EB3CCFC4B612F041F72B`; `--inspect` прошёл. Production не развёртывался.

GitHub Quality [#1554](https://github.com/AstatRadon/AstatRadon/actions/runs/51531451745) прошёл Windows Release/regression и PostgreSQL API-интеграцию.

## ASTAT BLACK OPS — передача оценки HYDRA · 2026-12-24

Desktop позволяет после предварительного просмотра передать сводку ручных оценок HYDRA в активную операцию как гипотезу. Сервер применяет обычные разрешения добавления материалов. Передача не включает телеметрию и не подтверждает риск инфраструктуры. Полная синхронизация сценариев отсутствует.

Release, Smoke, ServerChecks и проверка публичного описания прошли. Portable x64 `artifacts/AstatRadon-0.5.0-blackops-hydra-transfer-20261224-r21-win-x64.zip` содержит 825 элементов, один запускатель и манифест, без PDB. SHA-256 `1AB6268642F5B37115D6F03094B66EACC88110255157B76BCED2D7284AA9FBCB`; `--inspect` прошёл. GitHub CI ожидается. Production не развёртывался.

GitHub Quality [#1557](https://github.com/AstatRadon/AstatRadon/actions/runs/51534925561) успешно прошёл Windows и PostgreSQL.

## ASTAT BLACK OPS — план NEMESIS · 2026-12-24

Desktop собирает ручной план реагирования с объектом, основанием полномочий, влиянием, восстановлением и ответственным. Проверка отмечает неподтверждённые полномочия и восстановление. Просмотренный план можно передать как гипотезу в активную операцию. Изоляция, блокировка и передача внешним адресатам автоматически не выполняются.

Release, Smoke, ServerChecks и публичная проверка прошли. Portable x64 `artifacts/AstatRadon-0.5.0-blackops-nemesis-plan-20261224-r22-win-x64.zip` содержит 825 элементов, один запускатель и манифест, без PDB. SHA-256 `7C53AA74B35E6004DDF03299D79C8ABE2E217D72CB41666E726D0CFA8E8226D5`; `--inspect` прошёл. GitHub CI ожидается. Production не изменялся.

GitHub Quality [#1559](https://github.com/AstatRadon/AstatRadon/actions/runs/51536921338) успешно завершил Windows Release/regression и PostgreSQL API-интеграцию.

## ASTAT BLACK OPS — учебные прогнозы Web Lab · 2026-12-24

Добавлена проверка прогноза для пяти встроенных сценариев в защищённом и уязвимом режимах. Проверены все сочетания вариантов и прогнозов. Модель работает в памяти без исполнения запросов или скриптов. Полноценная изолированная веб-среда остаётся незавершённой.

Release, Smoke, ServerChecks и публичная проверка прошли. Portable x64 `artifacts/AstatRadon-0.5.0-blackops-web-lab-20261224-r23-win-x64.zip`. SHA-256 `BAAE60A9356A756DB2E2876DA98EDC9D8FF6D7640095A0168BF0CC7501AD104A`. Production не изменялся.
GitHub Quality [#1561](https://github.com/AstatRadon/AstatRadon/actions/runs/51539050013) успешно завершил Windows Release/regression и PostgreSQL API-интеграцию.

## ASTAT BLACK OPS — SPECTRE · 2026-12-24

Desktop отображает граф до 20 частых соединений из предоставленного PCAP/PCAP-NG и список направлений. Узлы и связи берутся из распознанной сводки, отображение ограничено и детерминировано. Перехват трафика не выполняется.
Release, Smoke, ServerChecks и публичная проверка прошли. Portable x64: artifacts/AstatRadon-0.5.0-blackops-spectre-graph-20261224-r24-win-x64.zip. SHA-256 6C353A90E7871C6539CCB36F4BF1CC36470CF16819BA9FF41854237C13782E94. Production не изменялся.
GitHub Quality [#1563](https://github.com/AstatRadon/AstatRadon/actions/runs/51541214777) успешно завершил Windows Release/regression и PostgreSQL API-интеграцию.

## ASTAT BLACK OPS — редактирование черновиков · 2026-12-24

Руководитель с ManageOperations может менять черновик с причиной. Сервер сохраняет предыдущие значения и аннулирует старые согласования в транзакции. История доступна участникам с ViewOperations. Release, Smoke и ServerChecks прошли.

Portable x64 `artifacts/AstatRadon-0.5.0-blackops-draft-edit-20261224-r25-win-x64.zip` собран. SHA-256 `E2CB84AD825537A651C53CFBCDC2A6E7B9109C7D318C7C28EB7ACEFD1BDC5CE8`. Production не изменялся.
GitHub Quality [#1567](https://github.com/AstatRadon/AstatRadon/actions/runs/51546143489) успешно завершил Windows Release/regression и PostgreSQL API-интеграцию.

## ASTAT BLACK OPS — передача материалов · 2026-12-24

Принятые метаданные передаются между операциями при наличии ReadMaterials, SubmitMaterials и членства в обеих. Передача записывается в обе истории, новая запись ожидает проверки. Файлы и обсуждения остаются в источнике. Детали происхождения доступны участникам исходной операции. Release, Smoke, ServerChecks и перечень маршрутов прошли.

Portable x64 `artifacts/AstatRadon-0.5.0-blackops-transfer-20261224-r26-win-x64.zip` собран. SHA-256 `300F94353BD3DDE33054EA337A735A148A4B681F2FF707AA65B5AAF4CE3B285B`. Production не изменялся.
GitHub Quality [#1569](https://github.com/AstatRadon/AstatRadon/actions/runs/51548646444) успешно завершил Windows Release/regression и PostgreSQL API-интеграцию.

## ASTAT BLACK OPS — поиск пути Target Matrix · 2026-12-24

Desktop ищет кратчайший направленный путь в показанной части графа. Строгий режим требует принятой независимой проверки и классификации «факт» для узлов и связей. Поиск учитывает циклы. Результат отражает введённые связи, достоверность источников отдельно не устанавливается. Release, Smoke и ServerChecks прошли.

Portable x64 `artifacts/AstatRadon-0.5.0-blackops-matrix-path-20261224-r27-win-x64.zip` собран. SHA-256 `AFD6993740802030FCFF7D06EFFC3321A5205A395AA4476EF7F77EBDE1B64CF3`. Production не изменялся.
GitHub Quality [#1571](https://github.com/AstatRadon/AstatRadon/actions/runs/51550475999) успешно завершил Windows Release/regression и PostgreSQL API-интеграцию.

## ASTAT BLACK OPS — зависимости Workflow · 2026-12-24

Руководитель с ManageTasks может удалить предпосылку открытой задачи с причиной. Сервер блокирует изменения закрытых операций и записывает действие в журнал. Release, Smoke, ServerChecks и перечень маршрутов прошли.

Portable x64 `artifacts/AstatRadon-0.5.0-blackops-workflow-removal-20261224-r28-win-x64.zip` собран. SHA-256 `52048F1039B8524F2E70ABE109F2AB5FE9DD1D15DE6D1260870D9F9A60188EC5`. Production не изменялся.
GitHub Quality [#1573](https://github.com/AstatRadon/AstatRadon/actions/runs/51552268455) успешно завершил Windows Release/regression и PostgreSQL API-интеграцию.

## ASTAT BLACK OPS — сравнение SHADOW · 2026-12-24

Desktop сравнивает отображаемые записи и хеши двух сохранённых снимков одного домена и типа. Показывает добавленные и удалённые значения. Новые внешние запросы не выполняются. Для CT сравнение ограничено полями истории. Release, Smoke и ServerChecks прошли.

Portable x64 `artifacts/AstatRadon-0.5.0-blackops-shadow-diff-20261224-r29-win-x64.zip` собран. SHA-256 `5C45FA64400F03C8B700EF20744050D6BC7E872EC3EF6AF82A87590A1AFD2127`. Production не изменялся.
GitHub Quality [#1575](https://github.com/AstatRadon/AstatRadon/actions/runs/51554039018) успешно завершил Windows Release/regression и PostgreSQL API-интеграцию.

## ASTAT BLACK OPS — отдельные гипотезы CVE · 2026-12-24

Desktop позволяет выбрать CVE из ответа NVD и сохранить каждую отдельной гипотезой операции. Сохраняются CPE, идентификатор актива в тексте, ссылка NVD и контекст EPSS/KEV. Применимость проверяется аналитиком вручную. Связь с активом пока хранится в тексте материала.

Release, Smoke, ServerChecks и проверка публичных страниц прошли. Portable x64 r30 SHA-256 76F487DFE3F3A29D9B20654248B0640694C36BAC70A614EB77FEB4B85B4D429B. Production не изменялся.
GitHub Quality [#1577](https://github.com/AstatRadon/AstatRadon/actions/runs/51556384979) успешно завершил Windows Release/regression и PostgreSQL API-интеграцию.

## ASTAT BLACK OPS — серверная связь материалов с активами · 2026-12-24

Выбранные гипотезы CVE получают связь с активом в PostgreSQL. Сервер проверяет принадлежность активу операции и действующую область исследования. При отказе транзакция откатывается. Desktop показывает идентификатор связи. Добавлены интеграционные проверки межоперационного доступа.

Release, Smoke и ServerChecks прошли. Portable x64 r31 SHA-256 23F56289FC5E3BA4587B8BCCE5EE3B103A8745B2DB112962A8FB6B5B023FF5B6. Production не изменялся.
GitHub Quality [#1579](https://github.com/AstatRadon/AstatRadon/actions/runs/51558460968) успешно завершил Windows Release/regression и PostgreSQL API-интеграцию.

## ASTAT BLACK OPS — материалы в инвентаре актива · 2026-12-24

Desktop показывает связанные материалы и ожидающие проверки записи в загруженной выборке материалов операции (до 200). Для просмотра требуется отдельное разрешение ReadMaterials. Release, Smoke и ServerChecks прошли. Portable x64 r32 SHA-256 04998C2BAC69BAD58E089DF4115A1D1D20CA845D09DDE9D6C0C0C8A297A9194F. Production не изменялся.
GitHub Quality [#1581](https://github.com/AstatRadon/AstatRadon/actions/runs/51560586633) успешно завершил Windows Release/regression и PostgreSQL API-интеграцию.

## ASTAT BLACK OPS — страницы материалов актива · 2026-12-24

Сервер фильтрует материалы по активу до ограничения страницы, проверяет ReadMaterials и членство в операции. Desktop загружает следующие страницы по запросу. Счётчик показывает ожидающие среди загруженных записей. При изменении списка во время просмотра offset-пагинация может смещаться.

Release, Smoke и ServerChecks прошли. Portable x64 r33 SHA-256 EBD1ED21A863E67107667AFE00C3B2E3DBF4267DD0607CF8A1FF56802B758BCC. Production не изменялся.
GitHub Quality [#1584](https://github.com/AstatRadon/AstatRadon/actions/runs/51563589704) успешно завершил Windows Release/regression и PostgreSQL API-интеграцию после исправления проверки пустого массива.

## ASTAT BLACK OPS — курсор материалов актива · 2026-12-24

Desktop продолжает загрузку по паре времени и ID последней записи. Сервер проверяет курсор и сохраняет порядок при добавлении более новых материалов. Удаления и изменения данных могут влиять на состав выдачи. Release, Smoke и ServerChecks прошли. Portable x64 r34 SHA-256 4ABD98CF133DE70AF8E2A8FE383FC86F82873CEDB407827836CC7078C1264826. Production не изменялся.
GitHub Quality [#1586](https://github.com/AstatRadon/AstatRadon/actions/runs/51565107184) успешно завершил Windows Release/regression и PostgreSQL API-интеграцию.

## ASTAT SPECTRE — предел уникальных значений · 2026-12-24

Classic PCAP и PCAP-NG ограничивают отдельные сводки соединений и полей приложений 20 000 уникальных ключей каждая. Повторные значения продолжают учитываться, новые сверх лимита пропускаются. Desktop предупреждает о неполной сводке. Добавлены проверки обоих форматов на синтетических данных. Release, Smoke и ServerChecks прошли. Portable x64 r35 SHA-256 B23A07B2B66038B18403AD9187D7263C13A07BB158307E3C028D629913A6625A. Production не изменялся.
GitHub Quality [#1588](https://github.com/AstatRadon/AstatRadon/actions/runs/51567105261) успешно завершил Windows Release/regression и PostgreSQL API-интеграцию.

## ASTAT SPECTRE — IPv6 endpoints · 2026-12-24

IPv6 с портом отображается в квадратных скобках. Фильтр корректно сравнивает адрес и порт одного конца соединения и поддерживает IPv6 без порта. Release, Smoke и ServerChecks прошли. Portable x64 r36 SHA-256 EF2A3A00B04770C9BB1F6F940ED67406109EEC9597A34D192D2C3738ED6D555A. Production не изменялся.
GitHub Quality [#1590](https://github.com/AstatRadon/AstatRadon/actions/runs/51569144326) успешно завершил Windows Release/regression и PostgreSQL API-интеграцию.

## ASTAT SPECTRE — проверка DNS · 2026-12-24

Разбор DNS учитывает заявленную длину UDP и принимает стандартные запросы с одним вопросом класса IN. Добавлены проверки повреждённой длины, ответа, нескольких вопросов и другого класса. Остальные варианты DNS не классифицируются. Release, Smoke и ServerChecks прошли. Portable x64 r37 SHA-256 38EBF84C58DEEE8BCF1A04AB0801214709DBB6DA63732F0E801056B8DACDDF66. Production не изменялся.
GitHub Quality [#1592](https://github.com/AstatRadon/AstatRadon/actions/runs/51570630858) успешно завершил Windows Release/regression и PostgreSQL API-интеграцию.

## ASTAT SPECTRE — границы TLS ClientHello · 2026-12-24

Парсер проверяет длины записи, ClientHello, списков шифров, расширений и SNI. Поддерживается ClientHello в одной TLS-записи. Повреждённые или разделённые между TLS-записями сообщения не классифицируются. Добавлены проверки повреждённых длин. Release, Smoke и ServerChecks прошли. Portable x64 r38 SHA-256 D2867DE1D73D30EB277C313C93B7314C8595FFED12EEFB1A16A786297DF21474. Production не изменялся.
GitHub Quality [#1594](https://github.com/AstatRadon/AstatRadon/actions/runs/51572442185) успешно завершил Windows Release/regression и PostgreSQL API-интеграцию.

## ASTAT SPECTRE — проверка HTTP-заголовков · 2026-12-24

Локальный разбор отклоняет неоднозначные дубли Host, свёрнутые заголовки и неизвестные версии HTTP/1.x. Ограничены длины строк и блока заголовков. Поддерживаются HTTP/1.0 и HTTP/1.1; тело не сохраняется. Добавлены Smoke-проверки. Release и ServerChecks прошли. Portable x64 r39 SHA-256 19FFBDE98A847B445BB791C683EB12E874C12E745ACE1C5E012024C04C3C7EC4. Production не изменялся.
GitHub Quality [#1596](https://github.com/AstatRadon/AstatRadon/actions/runs/51574098262) успешно завершил Windows Release/regression и PostgreSQL API-интеграцию.

## Tool Engine — проверка JSON-строк · 2026-12-24

JSON Unescape принимает только строковые значения JSON. Добавлены проверки null, объектов, чисел, повреждённого JSON и обратного преобразования. Release, Smoke и ServerChecks прошли. Portable x64 r40 SHA-256 9F76FE41EC2D7D1AC8964E548E7AECF179D8BB63880C3753697AE765516A5172. Production не изменялся.

GitHub Quality [#1598](https://github.com/AstatRadon/AstatRadon/actions/runs/51576095863) успешно завершил Windows Release/regression и PostgreSQL API-интеграцию.

## ASTAT NEMESIS — несколько вариантов плана · 2026-12-24

Desktop позволяет добавить до восьми вариантов реагирования и убрать отдельный вариант перед проверкой и передачей. Варианты проверяются на полноту и общий лимит сводки. Передача остаётся ручной, как гипотеза для проверки. Действия над инфраструктурой не выполняются. Release, Smoke и ServerChecks прошли. Portable x64 r41 SHA-256 FC30BA067C97F7ABD179657F94E842A3CD63C688C46D20B2EF8FA3EB3C8573E5. Production не изменялся.

GitHub Quality [#1600](https://github.com/AstatRadon/AstatRadon/actions/runs/51578185385) успешно завершил Windows Release/regression и PostgreSQL API-интеграцию.

## ASTAT NEMESIS — редактирование вариантов · 2026-12-24

Вариант можно вернуть в форму для редактирования и повторного добавления. Проверка и передача останавливаются, если рядом с сохранёнными вариантами остался незавершённый ввод. Release, Smoke и ServerChecks прошли. Portable x64 r42 SHA-256 0D70FB0345A63C586CFF369B3288D7FFA9C3BCA1EB7601B26116DC479600D588. Production не изменялся.

GitHub Quality [#1602](https://github.com/AstatRadon/AstatRadon/actions/runs/51579820875) успешно завершил Windows Release/regression и PostgreSQL API-интеграцию.

## BLACK OPS — последовательность подразделений · 2026-12-24

Добавлен серверный шаблон division_handoff_v1 и запуск из Desktop. Семь задач связывают INTELLIGENCE, TRANSFER, REVIEW, BLACK OPS, FORENSICS, RESPONSE и REPORT. Зависимости и создание записываются транзакционно в аудит. Это координация задач, независимые решения остаются за участниками. Добавлена PostgreSQL-интеграционная проверка шести связей и 13 событий аудита. Release, Smoke, ServerChecks и синтаксис интеграционного сценария проверены локально. Portable x64 r43 SHA-256 9099011FFA09348C1650FA707CDD979249C078EFA89DA686C40A7C99EBC5BB22. Production не изменялся.

GitHub Quality [#1604](https://github.com/AstatRadon/AstatRadon/actions/runs/51582118037) успешно завершил Windows Release/regression и PostgreSQL API-интеграцию.

## BLACK OPS — независимый REVIEW · 2026-12-24

Для новых задач REVIEW шаблона division_handoff_v1 сервер сохраняет признак независимой проверки. Завершить её может только назначенный участник без роли руководителя. Desktop показывает требование. Интеграционный сценарий проверяет отказ руководителю в самостоятельном завершении и сохранение признака. Старые задачи автоматически не изменяются. Release, Smoke, ServerChecks и синтаксис сценария прошли. Portable x64 r44 SHA-256 CC0E82035C300D2A77F7D8E173BADCE3159279CFD3EB4BB26027A7F5BA60E636. Production не изменялся.

GitHub Quality [#1606](https://github.com/AstatRadon/AstatRadon/actions/runs/51584298686) успешно завершил Windows Release/regression и PostgreSQL API-интеграцию.

## BLACK OPS — назначение независимого REVIEW · 2026-12-24

Сервер отклоняет назначение независимой проверки руководителю и переназначение завершённой или отменённой проверки. Интеграционный сценарий проверяет отказ, назначение аналитику, завершение аналитиком и запрет последующего переназначения. Release, Smoke, ServerChecks и синтаксис сценария прошли. Portable x64 r45 SHA-256 6A4E1B6B681DC1594B8DA64118BD7A55D3B3315B038A466D6BB289B2BC5578C7. Production не изменялся.

GitHub Quality [#1608](https://github.com/AstatRadon/AstatRadon/actions/runs/51586300789) успешно завершил Windows Release/regression и PostgreSQL API-интеграцию.

## BLACK OPS — отчёт о задачах REVIEW · 2026-12-24

Экспорт отчёта операции показывает исполнителя задачи, его ID и требование независимой проверки. Причины изменений статуса доступны в разделе журнала событий. Release, Smoke и ServerChecks прошли. Portable x64 r46 SHA-256 EA16732241E5ED58FEABA8933D303D776EBA26204430F9624A6A13D49719D95F. Production не изменялся.

GitHub Quality [#1610](https://github.com/AstatRadon/AstatRadon/actions/runs/51588097844) успешно завершил Windows Release/regression и PostgreSQL API-интеграцию.

## BLACK OPS — обязательная зависимость REVIEW · 2026-12-24

Удаление зависимости от задачи независимого REVIEW или из самой такой задачи отклоняется сервером. PostgreSQL-сценарий проверяет отказ удаления обязательной связи. Release, Smoke, ServerChecks и синтаксис сценария прошли. Portable x64 r47 SHA-256 5302E0C8CDC03AF6835A5CCDC269835DEDB84BA1CB67CF99BDF22341326E89F8. Production не изменялся.

GitHub Quality [#1612](https://github.com/AstatRadon/AstatRadon/actions/runs/51589550144) успешно завершил Windows Release/regression и PostgreSQL API-интеграцию.

## BLACK OPS — обязательное начало REVIEW · 2026-12-24

Назначенный независимый участник должен начать и завершить REVIEW. Отмена запрещена, закрытие операции требует завершённого REVIEW даже для ранее отменённых задач с этим признаком. Интеграционный сценарий проверяет начало и завершение разными ролями. Release, Smoke, ServerChecks и синтаксис сценария прошли. Portable x64 r49 SHA-256 DD63E696026928AE23769A9C56606E9163DBFCD2DA14216A9F0D074414A75542. Production не изменялся.

GitHub Quality [#1614](https://github.com/AstatRadon/AstatRadon/actions/runs/51591565394) успешно завершил Windows Release/regression и PostgreSQL API-интеграцию.

## BLACK OPS — решения REVIEW · 2026-12-24

Назначенный независимый участник выбирает одобрение или отклонение и указывает причину. Отклонение блокирует следующий этап и закрытие операции. Проверку можно открыть повторно. Решение отображается в отчёте и журнале. Старые завершённые проверки без решения требуют повторного рассмотрения. Release, Smoke, ServerChecks и синтаксис интеграционного сценария прошли. Portable x64 r51 SHA-256 01C959A2BFC56F0722BADB34770A820615493C0B1349960A0D505B5E1533EE64. Production не изменялся.

GitHub Quality [#1617](https://github.com/AstatRadon/AstatRadon/actions/runs/51594890628) успешно завершил Windows Release/regression и PostgreSQL API-интеграцию после исправления теста решения REVIEW.

## BLACK OPS — импорт временной шкалы · 2026-12-24

Локальный импорт JSON v1 с предварительным просмотром, проверкой дат и ограничением 1 МиБ / 500 событий. Источники сохраняются без независимой проверки. Release, Smoke и ServerChecks прошли. Portable x64 r52 SHA-256 2E85A3E4A73194DF276D9DEFA78BE3072C3CC323740C066659ECFE62CD6A2546. Production не изменялся.

GitHub Quality [#1619](https://github.com/AstatRadon/AstatRadon/actions/runs/51596933130) успешно завершил Windows Release/regression и PostgreSQL API-интеграцию.

## BLACK OPS — SPECTRE: экспорт графа · 2026-12-24

Граф соединений из локальной сводки PCAP/PCAPNG можно экспортировать в JSON с направленными связями, количеством пакетов и условными координатами. Отображается до 20 связей. Release, Smoke и ServerChecks прошли. Portable x64 r53 SHA-256 A43BF82308521143A5D3FECFACCB2ABE329515B0C79939B53BE3498DABCC06AB. Production не изменялся.

GitHub Quality [#1621](https://github.com/AstatRadon/AstatRadon/actions/runs/51599003689) успешно завершил Windows Release/regression и PostgreSQL API-интеграцию.

## BLACK OPS — SPECTRE: фильтр узла · 2026-12-24

Граф захвата позволяет выбрать узел и просмотреть его входящие и исходящие связи среди отображаемых 20 связей. Экспорт сохраняет полный граф сводки. Release, Smoke и ServerChecks прошли. Portable x64 r54 SHA-256 0D509F809E4CA52464E85CCC15E798B301993B7F035B07BDA94C41F79E88A8AE. Production не изменялся.

## BLACK OPS — жизненный цикл Tool Engine · 2026-12-24

Локальные операции общего Tool Engine запускаются через сессию с проверкой параметров, уведомлениями о стадиях и отменой. Специализированные операции сохраняют существующие обработчики. Release, Smoke и ServerChecks прошли. Portable x64 r55 SHA-256 DC51BB4E65A25672EF485A52161E0C410F314CDF715E1F29E5615AC292942E96. Production не изменялся.

GitHub Quality [#1624](https://github.com/AstatRadon/AstatRadon/actions/runs/51628284296) успешно завершил Windows Release/regression и PostgreSQL API-интеграцию.

## BLACK OPS — подсказки ввода Tool Engine · 2026-12-24

Карточки общего Tool Engine показывают описание ввода, предел и примеры для поддержанных форматов. Для специализированных обработчиков остаются собственные подсказки. Release, Smoke и ServerChecks прошли. Portable x64 r56 SHA-256 5EE3E89C912C1CF50E04761AA5F38B8A88022A326743FEA56A62178BEA98DF56. Production не изменялся.

GitHub Quality [#1626](https://github.com/AstatRadon/AstatRadon/actions/runs/51629837229) успешно завершил Windows Release/regression и PostgreSQL API-интеграцию.

## BLACK OPS — модель исполнения Tool Engine · 2026-12-24

Модель Arsenal использует общую сессию исполнения и предоставляет состояние и структурированный результат. Очистка и отмена сбрасывают метаданные. Release, Smoke и ServerChecks прошли. Portable x64 r57 SHA-256 3615DB4816950B0AD24C5EF4F74668109C878E8C0D4A1170E108600619D1EFF6. Production не изменялся.

GitHub Quality [#1628](https://github.com/AstatRadon/AstatRadon/actions/runs/51631962458) успешно завершил Windows Release/regression и PostgreSQL API-интеграцию.

## BLACK OPS — сохранность копий Black Vault · 2026-12-24

При отказе создания зашифрованной копии существующий файл сохраняется. Очистка после ошибки выполняется только для созданного данной попыткой файла. Добавлена Windows-проверка. Release, Smoke и ServerChecks прошли. Portable x64 r58 SHA-256 1BC3B1637B0D4CB1CFCE7F8301A69872A0C59F52F5864AF37F9070B8B47F9BC7. Production не изменялся.

GitHub Quality [#1630](https://github.com/AstatRadon/AstatRadon/actions/runs/51633561952) успешно завершил Windows Release/regression и PostgreSQL API-интеграцию.

## BLACK OPS — проверка конечного хеша Black Vault · 2026-12-24

Проверка экспорта цепочки хранения принимает независимо сохранённый конечный SHA-256 и обнаруживает несовпадение или усечение цепочки. Без доверенной суммы проверяется только внутренняя согласованность. Чтение ограничено 8 МБ во время потока. Release, Smoke и ServerChecks прошли. Portable x64 r59 SHA-256 9D7434A4BC069479CC9E43E4C54E014AD036EE36E1A23DBCB5B448BBF62462E7. Production не изменялся.

GitHub Quality [#1632](https://github.com/AstatRadon/AstatRadon/actions/runs/51635117351) успешно завершил Windows Release/regression и PostgreSQL API-интеграцию.

## BLACK OPS — локальная проверка цепочки в отчёте · 2026-12-24

Operation Report пересчитывает цепочку Black Vault локально и показывает результат отдельно от отметки сервера. Проверка согласованности не подтверждает источник без независимого хеша. Release, Smoke и ServerChecks прошли. Portable x64 r60 SHA-256 C8903157412A65CF56B22DACFEB87064A19E81C5DB34A504B7690BAF1974B6DF. Production не изменялся.

GitHub Quality [#1634](https://github.com/AstatRadon/AstatRadon/actions/runs/51636570281) успешно завершил Windows Release/regression и PostgreSQL API-интеграцию.

## BLACK OPS — сроки хранения в Operation Report · 2026-12-24

Отчёт показывает срок пересмотра, юридическое удержание и причину для каждого материала. Отсутствующий и недоступный план отмечаются отдельно. Release, Smoke и ServerChecks прошли. Portable x64 r61 SHA-256 F7BA8F1A5C51CBF0E42E774253B33BC8B9F02557DFEC2A671D419E002CA2CE5C. Production не изменялся.

GitHub Quality [#1636](https://github.com/AstatRadon/AstatRadon/actions/runs/51638047956) успешно завершил Windows Release/regression и PostgreSQL API-интеграцию.

## BLACK OPS — проверка ссылок отчёта · 2026-12-24

Ссылки проверяются во всех трёх аналитических разделах. Проверяются формат идентификаторов и наличие записей в выгрузке. Неизвестные и некорректные ссылки отмечаются перед сохранением. Release, Smoke и ServerChecks прошли. Portable x64 r62 SHA-256 CF685B6574EE91D887B088D1FD9508C4142BE3F2851AA5891DD0765B8891F60A. Production не изменялся.

GitHub Quality [#1638](https://github.com/AstatRadon/AstatRadon/actions/runs/51639925096) успешно завершил Windows Release/regression и PostgreSQL API-интеграцию.

## BLACK OPS — локальная целостность версий отчёта · 2026-12-24

Клиент повторно вычисляет SHA-256 текста версии перед просмотром и экспортом. При несовпадении действия отключены. Проверка не подтверждает авторство. Release, Smoke и ServerChecks прошли. Portable x64 r63 SHA-256 C3C0DC450D0177108124551533D7F678D2A4AF5CE84B48EE797EF375DF6E1CE1. Production не изменялся.

GitHub Quality [#1640](https://github.com/AstatRadon/AstatRadon/actions/runs/51641299752) успешно завершил Windows Release/regression и PostgreSQL API-интеграцию.

## BLACK OPS — сравнение версий отчёта · 2026-12-24

Desktop сравнивает две из последних 20 версий с проверенным SHA-256. Показывается единый изменённый диапазон до 200 строк с нормализацией переводов строк. Несколько раздельных изменений могут отображаться одним диапазоном. Release, Smoke и ServerChecks прошли. Portable x64 r64 SHA-256 87F1770BD3593B1A356AA737CEC169844B5F512BD832B95AB1CE3891448BAE9C. Production не изменялся.

GitHub Quality [#1642](https://github.com/AstatRadon/AstatRadon/actions/runs/51643015505) успешно завершил Windows Release/regression и PostgreSQL API-интеграцию.

## BLACK OPS — постраничная история отчётов · 2026-12-24

Сервер выдаёт до 20 версий перед указанным номером с проверкой членства и SHA-256. Desktop загружает предыдущие страницы для просмотра, сравнения и экспорта. Добавлены интеграционные проверки курсора и доступа. Release, Smoke, ServerChecks и синтаксис API-теста прошли. Portable x64 r65 SHA-256 660F0C59266E94A31A217D72903BDA89FCF558C398957073D6762A3197083749. Production не изменялся.

GitHub Quality [#1644](https://github.com/AstatRadon/AstatRadon/actions/runs/51645043530) успешно завершил Windows Release/regression и PostgreSQL API-интеграцию, включая проверки курсора.

## BLACK OPS — фильтр истории SHADOW · 2026-12-24

История DNS и CT фильтруется на сервере по точному домену и типу до ограничения в 100 снимков. Desktop предлагает фильтр и показывает полученные записи. Проверки доступа сохранены, добавлены API-тесты недопустимых фильтров и чужого доступа. Release, Smoke, ServerChecks и синтаксис API-теста прошли. Portable x64 r66 SHA-256 38C09B6F35920B5863749D860E3F9E93630A005697D6C9A4326B675CF8801D74. Production не изменялся.

GitHub Quality [#1646](https://github.com/AstatRadon/AstatRadon/actions/runs/51646584769) успешно завершил Windows Release/regression и PostgreSQL API-интеграцию.

## BLACK OPS — разветвлённые сценарии HYDRA · 2026-12-24

Локальный JSON сценария поддерживает необязательные links с полями from и to. Проверяются известные идентификаторы, повторы и циклы. Без links используется прежняя последовательность. Desktop показывает связи, итог для операции включает их. Сценарий остаётся синтетическим и не выполняет действий. Release, Smoke и ServerChecks прошли. Portable x64 r67 SHA-256 696E265E31DCD57DD2C8F5DDDB4708EE7BAEFB2F3F61CBBB0A061450BAEA9F21. Production не изменялся.

GitHub Quality [#1648](https://github.com/AstatRadon/AstatRadon/actions/runs/51648481282) успешно завершил Windows Release/regression и PostgreSQL API-интеграцию.

## BLACK OPS — локальные планы NEMESIS · 2026-12-24

Планы реагирования можно сохранять и загружать в версионированном JSON. Проверяются размер, структура, поля и количество вариантов. При импорте Desktop сбрасывает ручные отметки полномочий и восстановления. Действия не выполняются. Release, Smoke и ServerChecks прошли. Portable x64 r68 SHA-256 2C5632BDE1B238B879FDE72AEA060420F785D3EF6A69594D874FC27AD3A5972F. Production не изменялся.

GitHub Quality [#1650](https://github.com/AstatRadon/AstatRadon/actions/runs/51650072752) успешно завершил Windows Release/regression и PostgreSQL API-интеграцию.

## BLACK OPS — восстановление вложения Black Vault · 2026-12-24

После проверки пароля, SHA-256 и принадлежности копии операции руководитель может подтвердить загрузку отсутствующего вложения через существующий защищённый маршрут. Сервер проверяет право SubmitMaterials и членство, сверяет заявленный хеш и отклоняет существующее вложение. Загрузка записывается в цепочку хранения. Восстановление требует подходящего активного ключа. Release, Smoke и ServerChecks прошли. Portable x64 r69 SHA-256 856444119004984D537B9BDCA7A9DC78DE5A37F30F073068F71548221AE21DDC. Production не изменялся.

GitHub Quality [#1652](https://github.com/AstatRadon/AstatRadon/actions/runs/51651357355) успешно завершил Windows Release/regression и PostgreSQL API-интеграцию.

## BLACK OPS — ограниченный вывод YARA · 2026-12-24

Потоки stdout и stderr YARA непрерывно читаются с сохранением только первых 20000 и 1200 символов соответственно. Избыточный вывод отбрасывается, отмена и общий тайм-аут сохраняются. Добавлены проверки границ и отмены. Release, Smoke и ServerChecks прошли. Portable x64 r70 SHA-256 810CD7EF93343779C14D2E424BC54BC323B191777554681C2C3B894955B1A361. Production не изменялся.

GitHub Quality [#1654](https://github.com/AstatRadon/AstatRadon/actions/runs/51653166271) успешно завершил Windows Release/regression и PostgreSQL API-интеграцию.

## BLACK OPS — фокус графа Operation Workflow · 2026-12-24

Граф задач поддерживает выбор центральной задачи. Сначала отображаются связанные задачи, затем остальные до лимита 60 узлов. Полный список остаётся доступен отдельно. Release, Smoke и ServerChecks прошли. Portable x64 r71 SHA-256 32E29D9F3CB80B5EC6E64C6BF95B99B778A37ADBEB13187847311ACD17DE7C7A. Production не изменялся.

GitHub Quality [#1656](https://github.com/AstatRadon/AstatRadon/actions/runs/51654618725) успешно завершил Windows Release/regression и PostgreSQL API-интеграцию.

## BLACK OPS — содержимое разделов Tactical Review · 2026-12-24

Локальная формальная проверка требует текст с буквами или цифрами после каждого из пяти обязательных заголовков. Пустые разделы отмечаются как отсутствующие. Наличие текста не подтверждает качество или истинность утверждений. Release, Smoke и ServerChecks прошли. Portable x64 r72 SHA-256 391A792E8C915E06731E9918F658AACB9FD12694639B974462B52282E806EF7D. Production не изменялся.

GitHub Quality [#1658](https://github.com/AstatRadon/AstatRadon/actions/runs/51656101309) успешно завершил Windows Release/regression и PostgreSQL API-интеграцию.

## BLACK OPS — ссылки Operation Report · 2026-12-24

Проверка ссылок отмечает незакрытые скобки и обрывы перед следующей ссылкой или переносом строки. Предупреждение остаётся доступным в редакторе отчёта. Release, Smoke и ServerChecks прошли. Portable x64 r73 SHA-256 545A8A15B7B53264708432E57CFE791A9F05A84CA0595864F1E5F57CD28D7A3E. Production не изменялся.

GitHub Quality [#1660](https://github.com/AstatRadon/AstatRadon/actions/runs/51657668476) успешно завершил Windows Release/regression и PostgreSQL API-интеграцию.

## BLACK OPS — атомарный импорт временной шкалы · 2026-12-24

Локальный импорт сохраняет события одной транзакцией SQLite. Конфликт ID откатывает всю пачку без перезаписи существующих записей. Smoke проверяет откат и успешную запись. Release и ServerChecks прошли. Portable x64 r74 SHA-256 26D619ED53345DF5A2C906A7EC48329078A76AD16369F6C02729743CA65175EB. Production не изменялся.

GitHub Quality [#1662](https://github.com/AstatRadon/AstatRadon/actions/runs/51659063333) успешно завершил Windows Release/regression и PostgreSQL API-интеграцию.

## BLACK OPS — приоритеты NEMESIS · 2026-12-24

Для вариантов реагирования добавлены ручные оценки срочности и нарушения работы от 0 до 3. Сводка сортирует варианты по готовности, срочности и меньшему нарушению работы. Оценки не подтверждают полномочия и не запускают действия. Release, Smoke и ServerChecks прошли. Portable x64 r75 SHA-256 6163355CBF951C8D4D6A444157CB9C204F8FAA52D39702F1D159F8C840FA6250. Production не изменялся.

GitHub Quality [#1664](https://github.com/AstatRadon/AstatRadon/actions/runs/51660554807) успешно завершил Windows Release/regression и PostgreSQL API-интеграцию.

## BLACK OPS — решение ответственного NEMESIS · 2026-12-24

Пользователь может указать выбранный готовый вариант и основание решения. Сводка и JSON сохраняют выбор. Изменение вариантов и импорт сбрасывают решение для повторной проверки. Решение не запускает действий. Release, Smoke и ServerChecks прошли после исправления оформления элементов. Portable x64 r76 SHA-256 5796216E0C70625C145F4FEE0E401FC0668A7BAD9369318FA65E7CE8C24CFDA1. Production не изменялся.

GitHub Quality [#1666](https://github.com/AstatRadon/AstatRadon/actions/runs/51662203403) успешно завершил Windows Release/regression и PostgreSQL API-интеграцию.

## BLACK OPS — потоковый импорт NEMESIS · 2026-12-24

Импорт ограничивает фактически прочитанные байты до 256 КиБ и отклоняет некорректный UTF-8. Smoke проверяет допустимый план, превышение лимита и неверную кодировку. Release, Smoke и ServerChecks прошли. Portable x64 r77 SHA-256 325D655AD9296086DB919DDD18B572EA637551026A449F78A17DA821C519CF25. Production не изменялся.

GitHub Quality [#1668](https://github.com/AstatRadon/AstatRadon/actions/runs/51663495845) успешно завершил Windows Release/regression и PostgreSQL API-интеграцию.

## BLACK OPS — публичное описание NEMESIS · 2026-12-24

Обновлены RU/EN страницы и README с ручным выбором, оценками и сбросом решения при импорте. GitHub Quality [#1670](https://github.com/AstatRadon/AstatRadon/actions/runs/51664192507) прошёл Windows и PostgreSQL. Проверка действующего сайта обнаружила HTTP 404 для /terms/ и /privacy/. Локальные документы остаются черновиками, публикация кандидата заблокирована проверкой юридического утверждения. Production не изменялся.

## BLACK OPS — сроки задач · 2026-12-24

Desktop отмечает просроченные задачи и сроки в ближайшие 24 часа. Завершённые и отменённые задачи не получают предупреждения. Проверены граничные даты и отсутствие срока. Release, Smoke и ServerChecks прошли. Portable x64 r78 SHA-256 773DAA82FDBA79BFC23F726DB459387EACC6B53DE1EFD44AE48DB95659C2F391. Уведомления вне приложения не отправляются. Production не изменялся.

GitHub Quality [#1672](https://github.com/AstatRadon/AstatRadon/actions/runs/51665594322) успешно завершил Windows Release/regression и PostgreSQL API-интеграцию.

## BLACK OPS — порядок задач по срокам · 2026-12-24

В Desktop добавлен переключатель сортировки задач по срокам. Просроченные идут первыми, затем ближайшие, запланированные, без срока и завершённые. Проверены границы и порядок. Release и ServerChecks прошли. Smoke прошёл после пересборки из-за несовпадения версии локальных DLL. Portable x64 r79 SHA-256 6C4C31544BFEB6921BE1952A1E61BB6A47EB09477DB0A078E10CAA73A5756D39. Production не изменялся.

GitHub Quality [#1674](https://github.com/AstatRadon/AstatRadon/actions/runs/51667050917) успешно завершил Windows Release/regression и PostgreSQL API-интеграцию.

## BLACK OPS — привязка IOC к результату · 2026-12-24

Desktop связывает результат поиска с исходным IOC и провайдером. Изменение полей сбрасывает согласие и скрывает сохранение; устаревшие ответы не отображаются. Добавлена проверка исходников интерфейса. Release, Smoke и ServerChecks прошли. Portable x64 r80 SHA-256 41F9A9DCB1C390C5B5CFECA0A89B35F09FE3403F89C8B132028AECF93A5442AF. Production не изменялся.


### IOC query binding — verification
GitHub Actions run 51668863542 for commit 3487119 completed successfully on Windows and PostgreSQL. Local Release build and smoke checks passed. Portable r80 SHA-256: 41F9A9DCB1C390C5B5CFECA0A89B35F09FE3403F89C8B132028AECF93A5442AF. Production deployment was not performed.


## BLACK OPS — оценки CVSS из NVD · 2026-12-24

Поиск CVE и проверка CPE используют общий разбор CVSS. Поддержаны версии 4.0, 3.1, 3.0 и 2.0, приоритет Primary и уровень серьёзности из внешнего поля v2. Некорректные оценки пропускаются. ServerChecks прошли. Production не изменялся.

GitHub Quality [#1678](https://github.com/AstatRadon/AstatRadon/actions/runs/51670458636) успешно завершил Windows Release/regression и PostgreSQL integration для cc772a0. Portable x64 r81 SHA-256 E58A38344F9D04C9B77EAA4A7E28C6F62871BBE34247682B1BE543B681D376FA. Исправление разбора CVSS находится на сервере и требует обновления API для применения.


## BLACK OPS — подтверждённый CPE · 2026-12-24

Запрос Vulnerability Hunter передаёт показанный пользователю CPE. Сервер сверяет его с текущим активом до обращения к внешним источникам и возвращает 409 при изменении. Desktop дополнительно сверяет CPE ответа перед сохранением. Release, Smoke и ServerChecks прошли. Проверки PostgreSQL добавлены в интеграционный сценарий. Production не изменялся.

GitHub Quality [#1681](https://github.com/AstatRadon/AstatRadon/actions/runs/51672223815) успешно завершил Windows Release/regression и PostgreSQL integration для 8f80b06. Portable x64 r82 SHA-256 F6341FDE8582C74F42D303CC04951BD70FEF080727BB6438E00F02340F61D70F. Production не изменялся.


## BLACK OPS — страницы истории SHADOW · 2026-12-24

История DNS и CT поддерживает смещение с ограничением и стабильной сортировкой по времени, ID и типу. Desktop загружает следующие страницы, сравнение рассматривает до 1000 последних снимков. При новых снимках между запросами смещение может сдвигаться. Release, Smoke, ServerChecks и синтаксис интеграционного сценария прошли. Production не изменялся.

GitHub Quality [#1683](https://github.com/AstatRadon/AstatRadon/actions/runs/51673600493) успешно завершил Windows Release/regression и PostgreSQL integration для 5b22d47. Portable x64 r83 SHA-256 05E5C05063BF2C11E4156AE26F1A04A920B9A0565AFA0A63A8DD78CA38A71570. Production не изменялся.


## BLACK OPS — полные записи CT в истории SHADOW · 2026-12-24

История CT возвращает сохранённые поля сертификата, включая издателя и имена. Сравнение различает изменения этих полей при одинаковом ID и сроке действия. Desktop показывает основные поля. PostgreSQL интеграционный сценарий проверяет сохранённые поля. Release без предупреждений, Smoke и ServerChecks прошли. Production не изменялся.

GitHub Quality [#1686](https://github.com/AstatRadon/AstatRadon/actions/runs/51675670349) успешно завершил Windows Release/regression и PostgreSQL integration для 99e88dd. После исправления обработки одиночной строки PowerShell проверка CT прошла. Portable x64 r84 SHA-256 6DD714E9178243E89AD5618E884FD5A32518B259F1574AB639691D88F7899725. Production не изменялся.


## BLACK OPS — фильтр графа SPECTRE · 2026-12-24

Граф связей PCAP поддерживает совместный фильтр узла и протокола. Отображаются направленные связи и сообщение при отсутствии совпадений. Экспорт сохраняет полный ограниченный граф. Release без предупреждений, Smoke и ServerChecks прошли. Production не изменялся.

GitHub Quality [#1688](https://github.com/AstatRadon/AstatRadon/actions/runs/51676940482) успешно завершил Windows Release/regression и PostgreSQL integration для 33597a7. Portable x64 r85 SHA-256 0D5C267B0BCA5B7C82A7D4688220C78FE4AD573F7E5852B97303ABEFE8E10BB2. Production не изменялся.

## BLACK OPS — перекрытия TCP в SPECTRE · 2026-12-24

Сборка префикса TCP принимает совпадающие перекрывающиеся сегменты и прекращает анализ потока при конфликтующих байтах. Проверки PCAP и PCAP-NG прошли. Release без предупреждений, Smoke и ServerChecks прошли. Production не изменялся.

GitHub Quality [#1690](https://github.com/AstatRadon/AstatRadon/actions/runs/51678309216) успешно завершил Windows Release/regression и PostgreSQL integration для 50938cb. Portable x64 r86 SHA-256 21C1DA9CB1CD968E91167E4D3CC9E7568C519C7FD3DA648CC1C1F5EEBBBF66DD. Production не изменялся.

## BLACK OPS — IP-фрагменты SPECTRE · 2026-12-24

Извлечение прикладных метаданных и сборка TCP больше не используют первые фрагменты IPv4/IPv6 с установленным признаком продолжения. Общая статистика пакетов сохраняет прежнюю обработку первых фрагментов. Добавлены проверки обоих форматов захвата. Release, Smoke и ServerChecks прошли. Production не изменялся.

GitHub Quality [#1692](https://github.com/AstatRadon/AstatRadon/actions/runs/51679496759) успешно завершил Windows Release/regression и PostgreSQL integration для 629bf4f. Portable x64 r87 SHA-256 344796E80663A2C635B437E2A4F8BEED19B603B56F179CB64E20B033B816945E. Production не изменялся.

## BLACK OPS — сохранение решения NEMESIS · 2026-12-24

При добавлении или удалении другого варианта решение ответственного сохраняется с корректным номером. Изменение выбранного варианта сбрасывает решение для повторной проверки. Release, Smoke и ServerChecks прошли. Production не изменялся.

GitHub Quality [#1694](https://github.com/AstatRadon/AstatRadon/actions/runs/51680788393) успешно завершил Windows Release/regression и PostgreSQL integration для 1dcc8ac. Portable x64 r88 SHA-256 C6D5FF60439BB7652CBB95BE17C89D85369A9616CB5E1C042642E408D10BD75F. Production не изменялся.

## BLACK OPS — редактирование вариантов NEMESIS · 2026-12-24

Удаление выполняется по индексу строки, поэтому одинаковые варианты не смешиваются. Незавершённое основание решения можно продолжить вводить после изменения списка. Проверка при сохранении сохраняется. Release, Smoke и ServerChecks прошли. Production не изменялся.

GitHub Quality [#1696](https://github.com/AstatRadon/AstatRadon/actions/runs/51682048866) успешно завершил Windows Release/regression и PostgreSQL integration для 6fc4855. Portable x64 r89 SHA-256 78C955DF0AF34566C82AE5774E5CF84A77AA1F2E90930B8393BF849439A4BB78. Production не изменялся.

## BLACK OPS — ограничение подготовки CERBERUS · 2026-12-24

Подготовка профиля ограничивает фактически прочитанные байты при хешировании и копировании. Размер и SHA-256 копии сверяются с исходным потоком. Незавершённая созданная копия удаляется при ошибке. Проверены превышение лимита и отмена. Release, Smoke и ServerChecks прошли. Sandbox и образец не запускались. Production не изменялся.

GitHub Quality [#1698](https://github.com/AstatRadon/AstatRadon/actions/runs/51683349289) успешно завершил Windows Release/regression и PostgreSQL integration для 71ebf56. Portable x64 r90 SHA-256 8B7007B14CAA49F8A90B56F3E16871A8A7856ED624C8E0E8D2B50F4090C68312. Production не изменялся.

## BLACK OPS — ссылки Tactical Review · 2026-12-24

Проверка ответа требует упоминания каждого выбранного ID в разделе Record review. Desktop показывает пропущенные ID. Проверка не оценивает достоверность утверждений. Release, Smoke и ServerChecks прошли. Production не изменялся.

## BLACK OPS — полнота ссылок Tactical Review · 2026-12-24

Проверка требует ссылку на каждый выбранный ID в разделе Record review и показывает пропуски. Она не подтверждает истинность выводов. Release, Smoke и ServerChecks прошли. GitHub Quality [#1700](https://github.com/AstatRadon/AstatRadon/actions/runs/51684665874) успешно завершил Windows и PostgreSQL. Portable x64 r91 находится на диске C из-за нехватки места на A. SHA-256 2C86C1842FC3E2D524652F753F5B15DEAE2EA9C0EE6129C640EE5A4646B1850C. Сборщик поддерживает отдельный каталог подготовки. Production не изменялся.

## BLACK OPS — проверка набора Tactical Review · 2026-12-24

Запрос требует уникальных непустых ID независимо принятых записей. Смешанные и повторяющиеся наборы отклоняются. Чтение списка ID ограничено. Release и Smoke прошли в отдельной копии на C, ServerChecks прошли. GitHub Quality [#1703](https://github.com/AstatRadon/AstatRadon/actions/runs/51687209263) успешно завершил Windows и PostgreSQL. Portable x64 r92 на C, SHA-256 08C4A70310B6E30667CF815BC5C8F9C37AA1D97992ECEEB592EB6919D05CE2F6. Production не изменялся.

## BLACK OPS — членство при чтении сроков · 2026-12-24

Запрос просроченных пересмотров Black Vault повторно проверяет членство непосредственно при выборке материалов. Это предотвращает выдачу записей при удалении членства между предварительной проверкой и запросом. Release, Smoke и ServerChecks прошли. GitHub Quality [#1705](https://github.com/AstatRadon/AstatRadon/actions/runs/51688471598) успешно завершил Windows и PostgreSQL. Portable x64 r93 на C, SHA-256 8A23E286D9E987162F41552D72FCFA8ED71AFF281C379A3CD5E782773CC6FC6D. Production не изменялся.

## BLACK OPS — членство при чтении сообщений и участников · 2026-12-24

Выборки сообщений и списка участников повторно проверяют членство читателя в операции. При удалении членства между предварительной проверкой и выборкой данные не выдаются. Release, Smoke и ServerChecks прошли. Production не изменялся.

GitHub Quality [#1707](https://github.com/AstatRadon/AstatRadon/actions/runs/51689744067) успешно завершил Windows и PostgreSQL для ebd136a. Portable x64 r94 SHA-256 F701A66A9C8416DF3032F08BA494AB47703B0ED5F4735D0BEB2AAF37AD02D0BE.

## BLACK OPS — доступ к материалам и комментариям · 2026-12-25

Выборки материалов и комментариев повторно проверяют членство читателя в операции. Серверная сборка и ServerChecks прошли. Portable r95 SHA-256 DD416276DE7327FD5AB196522CB8EF275A37325C4A0C807BBB6416B5C4EC8228. Production не изменялся.

GitHub Quality [#1709](https://github.com/AstatRadon/AstatRadon/actions/runs/51690649636) успешно завершил Windows и PostgreSQL для de05c21. Production не изменялся.

## BLACK OPS — доступ к цепочке хранения · 2026-12-25

Выборка цепочки хранения повторно проверяет членство читателя в операции. Серверная сборка и ServerChecks прошли. Portable r96 SHA-256 A6BBE25B2E39C088C2FF988315D3ABBB3E01F248AC2B09635EB9F8DF85CD90A2. Production не изменялся.

## BLACK OPS — доступ к поверхности и её истории · 2026-12-25

Выборки поверхности и истории изменений повторно проверяют членство читателя. Серверная сборка и ServerChecks прошли. Portable r97 SHA-256 47F6A6497182B44AB5464DE9DC67619740DD663DA734A4B87BDF2FBAE92B895B. Production не изменялся.

GitHub Quality [#1712](https://github.com/AstatRadon/AstatRadon/actions/runs/51691832375) успешно завершил Windows и PostgreSQL для 1d3eb63. Предыдущий запуск #1711 отменён при обновлении ветки.

## BLACK OPS — хронология SPECTRE · 2026-12-25

PCAP и PCAPNG определяют границы времени по минимальной и максимальной меткам, включая записи вне порядка. Добавлен Smoke-тест обоих форматов, проверки прошли. Portable r98 SHA-256 0DDDF6B7560E84494B8F2C8F94DA2ED11D08B363779E93654564BFA44B5B78AB. Production не изменялся.

GitHub Quality [#1714](https://github.com/AstatRadon/AstatRadon/actions/runs/51694085369) успешно завершил Windows и PostgreSQL для 84dcad7.

## BLACK OPS — смещение времени SPECTRE · 2026-12-25

PCAP-NG учитывает знаковое смещение времени интерфейса (if_tsoffset) и проверяет переполнение. Smoke проверяет отрицательное смещение. Portable r99 SHA-256 85B3E33C9B3274A27E45D6541C8F7081783E7F571151B0B770DAA7B9C03DF332. Production не изменялся.

GitHub Quality [#1716](https://github.com/AstatRadon/AstatRadon/actions/runs/51695509527) успешно завершил Windows и PostgreSQL для da7b5ed.

## BLACK OPS — параметры PCAP-NG · 2026-12-25

SPECTRE отклоняет повторные и неверно сформированные параметры разрешения и смещения времени, а также неверную длину конца списка. Smoke прошёл. Portable r100 SHA-256 ED69F1CFB33B602B09F40D49D09016F10BB4C6808B7D02D73721791C8666C1AA. Production не изменялся.

GitHub Quality [#1718](https://github.com/AstatRadon/AstatRadon/actions/runs/51696799376) успешно завершил Windows и PostgreSQL для 1531a3e.

## BLACK OPS — временная сводка SPECTRE · 2026-12-25

PCAP и PCAP-NG считают распознанные пакеты после фильтрации по минутам UTC. До 1440 уникальных минут, интерфейс показывает первые 60. Записи без времени исключены. Smoke прошёл. Portable r101 SHA-256 AD08FE56005F6A271B9BD0D5770C43E440A5C4EAE3BCC8EA3D1E1A4C4A8FBC42.

GitHub Quality [#1720](https://github.com/AstatRadon/AstatRadon/actions/runs/51698083891) успешно завершил Windows и PostgreSQL для 564603e.

## BLACK OPS — экспорт SPECTRE · 2026-12-25

Desktop экспортирует структурированную сводку SPECTRE в JSON с версией схемы и временем экспорта. Исходные пакеты и имя файла не включаются. Desktop Release прошёл. Portable r102 SHA-256 9FEED05007CF08F3128B7BE013DFA8388BCE3D2A7BFEB1549F696A7AE8EE1BB7.

GitHub Quality [#1722](https://github.com/AstatRadon/AstatRadon/actions/runs/51698935312) успешно завершил Windows и PostgreSQL для 48902bd.

## BLACK OPS — материалы SPECTRE · 2026-12-25

Desktop сохраняет структурированную сводку SPECTRE в локальную заметку расследования с указанием ограничений. Исходные пакеты не передаются. Desktop Release прошёл. Portable r103b SHA-256 6328586D7DEF8D75F4CE1536F58132F90464C2F1D8FD1B4F8140CF85EB4CFBDC.

GitHub Quality [#1724](https://github.com/AstatRadon/AstatRadon/actions/runs/51700014248) успешно завершил Windows и PostgreSQL для dc29f24.

## BLACK OPS — хеш захвата SPECTRE · 2026-12-25

Desktop вычисляет SHA-256 исходного захвата и включает его в JSON и локальную заметку. Хеш связывает сводку с байтами файла и не подтверждает происхождение. Desktop Release прошёл. Portable r104 SHA-256 2F046D6434C706E176F6FAC72ABFB841987E77ADF854A7B1D16ABA683291134F.

GitHub Quality [#1726](https://github.com/AstatRadon/AstatRadon/actions/runs/51701068585) успешно завершил Windows и PostgreSQL для a7b6055.

## BLACK OPS — ссылки NEMESIS · 2026-12-25

Варианты реагирования могут содержать ручную ссылку на доказательство. Она сохраняется в JSON и сводке, проверяется длина до 300 символов. Ссылка не подтверждает доказательство. Smoke прошёл. Portable r105 SHA-256 032224E8D667F3194125052E6382DD9FA06B588CD089B0FD0B5E0342ED22C1D7.

GitHub Quality [#1728](https://github.com/AstatRadon/AstatRadon/actions/runs/51702423402) успешно завершил Windows и PostgreSQL для 467c134.

## BLACK OPS — срок проверки NEMESIS · 2026-12-25

Ручное решение поддерживает необязательный срок повторной проверки с отображением UTC. Дата сохраняется в JSON и сводке. Smoke и сборка Desktop прошли. Portable r106 SHA-256 D3DDD2D0DA23DDFC0AD864C9618C2103C31DFE83C2DAB77E169337E059C1374C.

GitHub Quality [#1730](https://github.com/AstatRadon/AstatRadon/actions/runs/51703708602) успешно завершил Windows и PostgreSQL для 26753c8.

## BLACK OPS — проверка дат NEMESIS · 2026-12-25

Разбор срока повторной проверки требует явного часового пояса, отклоняет некорректные даты и нормализует время в UTC. Smoke и portable сборка прошли. Portable r107 SHA-256 3AF9DBA16BF1BCF7C4E6D4E5E3C350EB5DA6E1E1EC5E7921ADB6DB80951B58DC.

GitHub Quality [#1732](https://github.com/AstatRadon/AstatRadon/actions/runs/51705123658) успешно завершил Windows и PostgreSQL для 9af55bd.

## BLACK OPS — просмотр импортированного решения NEMESIS · 2026-12-25

При загрузке плана решение, основание и срок отображаются для повторного рассмотрения. Подтверждения полномочий и восстановления сбрасываются. Desktop Release прошёл. Portable r108 SHA-256 B035F9472C0B24819EE3842A6B646A0956382113C28722029600CFECAA9E4464.

GitHub Quality [#1734](https://github.com/AstatRadon/AstatRadon/actions/runs/51705951144) успешно завершил Windows и PostgreSQL для fad2c25.

## BLACK OPS — состояние срока NEMESIS · 2026-12-25

Форма показывает, наступил ли срок повторной проверки. Проверка выполняется при изменении решения и даты; автоматические действия не запускаются. Smoke и portable прошли. Portable r109 SHA-256 1C66E553A28DA025A7886473614EC77AD8309960FFC61641068D8FCC2B623E8A.

GitHub Quality [#1736](https://github.com/AstatRadon/AstatRadon/actions/runs/51707346573) успешно завершил Windows и PostgreSQL для f7279a9.

## BLACK OPS — независимое согласование NEMESIS · 2026-12-25

Четвёртая задача шаблона NEMESIS требует независимого решения назначенного участника. Сервер запрещает самоодобрение и отмену обязательной проверки; последующая задача требует одобрения. Добавлен PostgreSQL интеграционный сценарий. Server Release прошёл. Portable r110 SHA-256 0E2A81F30525D4F18E6CC62AF9B31F341F94B4CACC08CC0AF05D546FDD986F5D.

GitHub Quality [#1739](https://github.com/AstatRadon/AstatRadon/actions/runs/51709390301) успешно завершил Windows и PostgreSQL для 9925f1d. Интеграционный сценарий проверяет независимое одобрение и последующий шаг.

## BLACK OPS — права действий с задачами проверки · 2026-12-25

Список задач учитывает роль и состояние операции при выдаче признаков доступных действий. Руководителю недоступно выполнение независимой проверки; назначенному проверяющему доступно изменение статуса. Добавлены интеграционные проверки. Server Release прошёл. Portable r111 SHA-256 ABAE64BEA7867D27C2E1C700E4C5BABCEC568247D623FAC03A56D06F48786DAA.

GitHub Quality [#1742](https://github.com/AstatRadon/AstatRadon/actions/runs/51711469275) успешно завершил Windows и PostgreSQL для c362575.

## BLACK OPS — импорт наблюдений CERBERUS · 2026-12-25

Локальный импорт JSONL показывает диапазон UTC и количество событий по типам. Проверяются формат и пределы 16 МиБ / 10 000 записей. Подлинность и полнота не подтверждаются. Desktop Release и Smoke прошли. Portable r112 SHA-256 92B8FB0F1DE7283437FA280C18361F778E3E9909A6CD9DA2E25445EEF2F301C9.

GitHub Quality [#1744](https://github.com/AstatRadon/AstatRadon/actions/runs/51713023733) успешно завершил Windows и PostgreSQL для b107c68.

## BLACK OPS — последовательность CERBERUS · 2026-12-25

Импорт отклоняет записи до начала наблюдения, повторное начало, события после завершения и обратный порядок UTC. Неполные журналы остаются помеченными как незавершённые. Smoke прошёл. Portable r113 SHA-256 F1B2459C0DB67382D15CC6875F822667892C09A8CD9E959C764BCA91E7DA225C.

GitHub Quality [#1746](https://github.com/AstatRadon/AstatRadon/actions/runs/51714406465) успешно завершил Windows и PostgreSQL для 7312fd1.

## BLACK OPS — передача сводки CERBERUS в расследование · 2026-12-25

Локальная заметка сохраняет сводку и SHA-256 исходных байтов JSONL. Хеш не подтверждает происхождение. Desktop Release и Smoke прошли. Portable r114 SHA-256 22F4B801F6B1EE540FC65108302BABAD29613B0DE83014973F62DF91205E482E.

GitHub Quality [#1748](https://github.com/AstatRadon/AstatRadon/actions/runs/51715913073) успешно завершил Windows и PostgreSQL для 77aac2c.

## BLACK OPS — жизненный цикл CERBERUS · 2026-12-25

Импорт проверяет порядок начала образца и наблюдений, отклоняет повторный запуск и события после отказа от запуска. Smoke прошёл. Portable r115 SHA-256 FFC4181A18B79173A7129E80274DBEE453BAED38065F18E19FCF03C40A474015. Архив размещён на E: из-за ограниченного места на C:.

GitHub Quality [#1750](https://github.com/AstatRadon/AstatRadon/actions/runs/51717338956) успешно завершил Windows и PostgreSQL для b6f6442.

## BLACK OPS — временная шкала CERBERUS · 2026-12-25

Импорт показывает первые 200 отметок UTC и типов событий, число скрытых записей и полные агрегаты. Содержимое data в шкалу не переносится. Desktop Release и Smoke прошли. Portable r116 SHA-256 9B3A890FC3A659BD5723307165AAC4810F985DF3D031BDB8A5EBF5A5EACE44EB, архив на E:.

## BLACK OPS — экспорт CERBERUS · 2026-12-25

Добавлен локальный экспорт сводки в версионированный JSON без исходных полей data. Включены SHA-256, агрегаты, ограниченная шкала и число пропущенных событий. Происхождение не подтверждается. Desktop Release и Smoke прошли. Portable r117 SHA-256 A0089676E82988E2B8E72C6710EDD34571C5AC6E5D6CCE80E49D57BCD027AB39.

## BLACK OPS — проверка плана NEMESIS · 2026-12-25

Проверка показывает отсутствующие ручные подтверждения полномочий и восстановления, а также ссылки на доказательства по каждому варианту. Независимая проверка полномочий и исполнение не выполняются. Desktop Release и Smoke прошли. Portable r118 SHA-256 7730BC1D9F47EF5B282882D36226E671FCAE62E1920CFC55F0D0CB28E607C0F5.

## BLACK OPS — передача NEMESIS · 2026-12-25

Передача использует общий конструктор материала после проверки плана и повторного сравнения текста с показанной пользователю сводкой. Материал остаётся гипотезой с минимальной уверенностью. Desktop Release и Smoke прошли. Portable r119 SHA-256 308BD207F453CBF5E52F13208F3E8D53EA98DA1B84CC1DD22F8FACF37484B751.

## BLACK OPS — экспорт форензик-шкалы · 2026-12-25

Экспорт и импорт используют общий формат с проверкой лимитов 500 событий и 1 МиБ. Сохранены введённые даты, источники и время сохранения заметки в экспорте. Импорт проверен обратным преобразованием. Desktop Release и Smoke прошли. Portable r120 SHA-256 B976F449DFB1F33099B6513BF94640D80ED949663AD23308D182466BC662AF8A.

## BLACK OPS — сравнение целостности · 2026-12-25

Digital Forensics сравнивает выбранный локальный файл с предоставленным SHA-256 потоково, до 100 МиБ. Источник эталона не проверяется. Desktop Release и Smoke прошли. Portable r121 SHA-256 3ACED89EC59F24E77FDB590F70AA42F5776A078BB88CE70EE65E878EE95101E6.

## BLACK OPS — передача вложений · 2026-12-25

При явном выборе сервер проверяет хеш вложения и шифрует копию для нового материала. Требуется членство в обеих операциях, новая запись ожидает проверки. Обсуждение не передаётся. ServerChecks, Desktop Release и Smoke прошли. Portable r122 SHA-256 D382573C9A583AD01674B0597630EB23DC126F318CFA7CB201AF6862E67C475A.

## BLACK OPS — сквозная проверка передачи вложений · 2026-12-25

GitHub Quality [#1767](https://github.com/AstatRadon/AstatRadon/actions/runs/51729704744) успешно выполнил PostgreSQL и Windows. Изолированный тест проверяет членство в обеих операциях, передачу, скачивание, SHA-256, зашифрованную запись и отказ повторной передачи. Production не изменялся.

## BLACK OPS — проверка цепочки перед переносом · 2026-12-25

Перенос проверяет непустую цепочку хранения исходного материала под блокировкой в той же транзакции. При нарушении целостности возвращается отказ без создания копии. ServerChecks и сборка сервера прошли. Portable r123 SHA-256 0ECF6EC1BE1A412956136F6177CE63020069F54FFF400033260D88056C3DF9AA. Production не изменялся.

## BLACK OPS — область проверки цепочки · 2026-12-25

Проверка цепочки блокирует только принятый материал указанной операции. ServerChecks и сборка прошли. Portable r124 SHA-256 DD4EEDD1CD7A5D6144B13640E352208C8E5D61D85C01A75549609473ACBF3738. GitHub Quality [#1770](https://github.com/AstatRadon/AstatRadon/actions/runs/51731528908) прошёл Windows и PostgreSQL. Production не изменялся.

## BLACK OPS — сообщения об отказе переноса · 2026-12-25

Desktop различает повреждённую цепочку хранения и повторную передачу. ServerChecks и сборка прошли. Portable r125 SHA-256 89022F78DA6F26794C4E9CA7DEC843D511C50235C1C6F0DB9BB20F69CC6509AE. Production не изменялся.

## BLACK OPS — история решения о материале · 2026-12-25

Передача требует события submitted в начале проверенной цепочки и последнего решения accepted. ServerChecks и сборка прошли. Portable r126 SHA-256 D719D54E99DD948048CE3CDBAA511C720D4CF0C1C29028BEEF8AFD733288DA67. GitHub Quality [#1772](https://github.com/AstatRadon/AstatRadon/actions/runs/51733330294) прошёл Windows и PostgreSQL. Production не изменялся.

## BLACK OPS — тест принятой цепочки · 2026-12-25

Проверка принятой истории выделена в отдельную функцию с тестами отсутствующего решения и изменения данных. ServerChecks и сборка прошли. Portable r127 SHA-256 A6FEEF08EA22793D3A48A3B7E921C6DF67D97DBE7705CEFDDB0532873CA9CFC7. GitHub Quality [#1773](https://github.com/AstatRadon/AstatRadon/actions/runs/51733989206) проверяется. Production не изменялся.

## BLACK OPS — предел истории хранения · 2026-12-25

Чтение и запись истории ограничены 10 000 событиями. При превышении экспорт отклоняется целиком. ServerChecks и сборка прошли. Portable r129 SHA-256 7C0E66991961486592A283677C47E486F3A778B24A0F2CE1109628B546BD8B50. GitHub Quality [#1774](https://github.com/AstatRadon/AstatRadon/actions/runs/51734612660) прошёл Windows и PostgreSQL. Production не изменялся.

## BLACK OPS — пакетная проверка Evidence Vault · 2026-12-25

Desktop проверяет локальные копии последовательно и экспортирует результаты SHA-256 в JSON. Подлинность источника не удостоверяется. Desktop Release и Smoke прошли. Portable r130 SHA-256 07EB09B7EBBD2E13DCAD523A126541CB550D1872557703E3AC172312A11CC3BD. Production не изменялся.

## BLACK OPS — тесты пакетной проверки · 2026-12-25

Пакетная проверка вынесена в общий модуль с обработкой ошибок и отмены. Smoke проверяет продолжение после ошибки и отмену. Desktop Release и Smoke прошли. Portable r131 SHA-256 68ACF40BD651B1749270788DC76CD2378F04852BC09F4264E74139998EC26ED0. Production не изменялся.

## BLACK OPS — отмена проверки Evidence Vault · 2026-12-25

Пакетную проверку можно отменить во время потокового чтения. При отмене полный отчёт не создаётся. Desktop Release прошёл. Portable для этого изменения ожидает свободного места на диске. Production не изменялся.

## BLACK OPS — сравнение отчётов Evidence Vault · 2026-12-25

Desktop сравнивает результаты по идентификаторам записей, проверяет итоги и ограничивает размер импортируемого отчёта. Отчёт не удостоверяет происхождение. Desktop Release и Smoke прошли. Portable r133 SHA-256 426DF8D62FD0D23A22A6D26C226DE9A7159D75E1577962872EF51982B01331A2. GitHub Quality [#1778](https://github.com/AstatRadon/AstatRadon/actions/runs/51739424515) прошёл Windows и PostgreSQL. Production не изменялся.

## BLACK OPS — изменения отдельных доказательств · 2026-12-25

Сравнение отчётов показывает изменённые, новые и отсутствующие записи, первые 200 изменений. Desktop Release и Smoke прошли. Новая portable-сборка ожидает места на диске. Production не изменялся.

## BLACK OPS — список изменений доказательств · 2026-12-25

Сравнение показывает идентификаторы изменённых, новых и отсутствующих записей, до 200 строк. Desktop Release и Smoke прошли. Portable r134 SHA-256 E2C34592E9EFC7509DCFF5A1B39B681F1A474ED4476CA63DBEBC7C228EA11081. Архив на D: из-за заполненного E:. Production не изменялся.

## BLACK OPS — публичное описание Evidence Vault · 2026-12-25

Обновлены русская и английская страницы и документация. Исправлена нормализация CSS зеркал сайта для одинаковой проверки на Windows и Linux. Все 78 проверок сайта прошли локально. Публикация production не выполнялась.

## BLACK OPS — время сохранения событий · 2026-12-25

Импорт временной шкалы сохраняет отдельно время записи заметки UTC и заявленное время события. Некорректное время отклоняется. Smoke прошёл. Portable r135 SHA-256 913D2DDDDF61D3DE63D58B241F609ACA8AD74A50338B8FF2293E35F8461097EF. Production не изменялся.

## BLACK OPS — сохранение времени заметки при импорте · 2026-12-25

Desktop сохраняет указанное в JSON время записи заметки, если оно предоставлено. Это метаданные источника без независимого подтверждения. Desktop Release и предыдущий Smoke прошли. Portable r136 SHA-256 0114A993E3DDECAAB4B2610925C0C44E9D195735A448FDA2A4961C8C294AB372. Production не изменялся.

## BLACK OPS — устранение дублей временной шкалы · 2026-12-25

Импорт пропускает точные дубли по UTC, названию и содержимому. Различающиеся сведения сохраняются отдельно. Desktop Release и Smoke прошли. Portable ожидает свободного места для новой сборки. Production не изменялся.

## BLACK OPS — portable с устранением дублей · 2026-12-25

Portable r138 SHA-256 088D9E3180B83BEDD6A7A0F3F9F5B13526FD27479C60CE7B27AD70A8A7672977. Размещён на C: из-за заполненных E: и D:. Production не изменялся.

## BLACK OPS — защита зависимостей шаблонов · 2026-12-25

Новые шаблоны сохраняют защищённые зависимости. Удаление любой такой связи через API отклоняется, включая промежуточные шаги перед независимой проверкой. Старые связи без признака защиты сохраняют прежнее поведение. Добавлены интеграционные проверки; серверная сборка прошла. Production не изменялся.

Защита зависимостей распространяется на ранее созданные шаблоны, если связь подтверждена журналом операции. Записи без подтверждения не изменяются.

Повторное открытие завершённой независимой проверки блокируется, если зависимые задачи уже начаты или завершены. Проверка охватывает транзитивные зависимости.

Desktop показывает защищённые предпосылки без кнопки удаления. Сведения о защите возвращаются сервером для каждой задачи. Серверная сборка прошла.

## BLACK OPS — portable в GitHub Actions · 2026-12-25

Добавлена сборка portable x64 для каждого push на Windows runner. Пакет содержит запускатель, Desktop, проверочный модуль, SHA-256 манифест и уведомления о лицензиях. Архив и его SHA-256 доступны как временный артефакт Actions на 7 дней после успешной сборки. Публикация production не выполняется.

В рабочей области Desktop добавлена уникальная красная эмблема BOS с доступным названием.

Credential Security Lab вычисляет локальную частотную энтропию наблюдаемых символов. Она не оценивает стойкость пароля к подбору.

Credential Security Lab сравнивает два локальных набора метаданных по числу общих солей. Оба набора проходят проверку структуры, значения солей не выводятся, поля очищаются.

Добавлена проверка обоих порядков конкурентного отзыва полномочий BLACK OPS. Новый сценарий проверяет ожидание отзыва при уже авторизованном запросе и отказ последующему запросу. Результат подтверждается интеграционной сборкой CI.

Сводка NVD CPE теперь связана с исходным активом операции и видна в его списке материалов. Добавлена регрессионная проверка передачи идентификатора актива.

Уточнена проверка готовности NEMESIS. Решение требует ссылки на доказательство, подтверждения полномочий и восстановления. Добавлена проверка отказа при отсутствии ссылки.

Описание требования обновлено в исходниках обеих языковых версий сайта и покрыто проверкой публичных страниц. Production не обновлялся.

Добавлена постраничная загрузка очереди пересмотра хранения с проверкой парного курсора и отсутствия повторной граничной записи в интеграционном тесте.

Чтение резервной копии Black Vault переведено на ограниченный поток с проверкой размера во время чтения. Добавлены проверки восстановления и отказа при превышении лимита.
 
Импорт временной шкалы показывает содержимое событий и отмечает совпадения времени и названия с различающимися сведениями. Такие записи сохраняются отдельно после подтверждения пользователя.

Редактирование черновика Desktop проверяет актуальность версии на сервере. Интеграционный тест проверяет отказ при повторной записи устаревшей версии. Старые клиенты без отметки пока совместимы.

Проверка конкурентного редактирования черновиков подтверждена GitHub Quality #1809 на Windows и PostgreSQL. Отметка версии передаётся без потери точности времени.

Активация операции повторно проверяет действующие полномочия независимого согласующего и его участие в операции.

При возобновлении приостановленной операции повторно проверяются полномочия согласующего.

Повторное согласование доступно для приостановленной операции. После изменения доступа согласующего требуется новое решение.

При активации проверяется актуальность полномочий инициатора согласования.

При принятии решения согласующим повторно проверяется доступ инициатора и его роль в операции.

Сохранение отчёта Desktop учитывает ожидаемый номер серверной версии.

Для создания серверной версии отчёта обязателен ожидаемый номер версии.

Редактирование черновика требует отметку текущей версии.

Проверка содержимого отчёта безопасно обрабатывает некорректный формат SHA-256.

Проверка SHA-256 отчётов обрабатывает повреждённый формат без исключения.

Резервные копии Black Vault проверяют идентификаторы и безопасное имя вложения.

Загрузка вложений Black Vault требует переданный SHA-256, включая восстановление копии.

Закрытые операции сохраняют доступную историю и отклоняют новые версии отчётов и вложения.

Снятие юридического удержания Black Vault требует отдельного подтверждения в Desktop и API. Добавлены проверки отказа и подтверждённого снятия. Сервер собран, проверка полного набора ожидается в CI. Production не изменялся.

Подтверждение снятия удержания Black Vault теперь привязано к времени последнего изменения политики. Устаревшее подтверждение отклоняется с 409; Desktop передаёт версию показанной политики. Добавлен интеграционный тест. Production не изменялся.

Решения о сроках хранения Black Vault добавляются в проверяемую цепочку хранения в одной транзакции с политикой и аудитом. Добавлена PostgreSQL-проверка последовательности событий. Production не изменялся.

Desktop повторно читает экспортированную серверную версию отчёта и сверяет SHA-256 текста. При несовпадении экспорт не помечается проверенным. Проверка относится к тексту, а не к побайтовой идентичности кодировки файла. Production не изменялся.

Экспорт серверного отчёта записывает UTF-8 без BOM и проверяет SHA-256 фактических байтов повторным потоковым чтением с пределом 1 000 000 байт. Добавлены проверки изменения и превышения размера. Production не изменялся.

SPECTRE экспортирует все доступные минутные интервалы сводки в CSV по UTC, с учётом применённых фильтров. Сохраняется предел 1440 интервалов, о truncation интерфейс предупреждает. Добавлен тест порядка и формата CSV. Production не изменялся.

SPECTRE добавлен локальный CSV-экспорт направленных соединений из доступной сводки. Поля экранируются, начальные символы формул электронных таблиц обезвреживаются. Добавлен тест формата. Экспорт ограничен сводкой анализатора. Production не изменялся.

ASTAT SHADOW: сравнение сохранённых снимков можно экспортировать в JSON с доменом, типом, временем, хешами и добавленными/удалёнными записями. Экспорт выбирается пользователем и не отправляется по сети. Добавлена проверка схемы. Production не изменялся.

SHADOW отклоняет сравнение, если одинаковые хеши сопровождаются разными записями. История API дополнительно связывает снимок и целевой домен с одной операцией. Это проверка согласованности, не независимое удостоверение источника. Production не изменялся.

Добавлен PostgreSQL regression-тест SHADOW: снимок с целевым доменом другой операции не должен попадать в историю. Проверяет ранее добавленное связывание операции и цели. Production не изменялся.

Desktop SHADOW: добавлена добровольная серия до четырёх DNS-снимков с интервалом 15 минут. Каждый запрос проходит серверную авторизацию. Серия прекращается при переходе между страницами, закрытии окна, отмене или ошибке. Серверный фоновый мониторинг отсутствует. Production не изменялся.

Desktop SHADOW: добавлена подтверждаемая серия до четырёх CT-снимков crt.sh через 15 минут. Используются те же отмена, ограничение времени работы раздела и серверная авторизация, что и для DNS. Серверный планировщик отсутствует. Production не изменялся.

EXIF JPEG: разбор перенесён в Core. Читаются также дата съёмки и размеры из связанного EXIF IFD; проверяются границы подкаталога. GPS-координаты не извлекаются. Добавлены тесты синтетических JPEG и усечённого IFD. Production не изменялся.

Digital Forensics: добавлен локальный CSV-экспорт временной шкалы в UTC с отдельным временем сохранения заметки, экранированием полей и защитой от формул таблиц. Экспорт использует ограничения проверки JSON. Production не изменялся.

SPECTRE: анализ предоставленного PCAP/PCAPNG извлекает код статуса HTTP/1.0 и HTTP/1.1 из корректной строки ответа. Заголовки, cookies и тело не сохраняются. Добавлены проверки недопустимого и усечённого статуса. Production не изменялся.

SPECTRE: сводка PCAP/PCAPNG дополнена DNS-ответами с кодом результата (например NXDOMAIN). Сохраняются только имя, тип вопроса и код ответа, без записей ответа и дополнительных секций. Добавлены проверки синтетических пакетов. Production не изменялся.

Публичные страницы BLACK OPS RU/EN синхронизированы с Desktop: ограниченные серии DNS/CT и метаданные HTTP/DNS-ответов SPECTRE. Серверный мониторинг не заявлен. Обновлены проверки публичных страниц. Production не изменялся.

Публичные страницы BLACK OPS RU/EN показывают официальные контакты из настроек платформы с проверкой HTTPS и адреса GitHub. При отсутствии данных отображается соответствующее состояние. Production не изменялся.

Tactical AI: локальная проверка ответа выделяет до 100 строк раздела Reviewable hypotheses и показывает выбранные и неизвестные ссылки на ID отдельно. Это извлечение текста для ручной проверки, без оценки истинности и без отправки данных. Добавлен тест. Production не изменялся.

Operation Report: Desktop отдельно предупреждает о строках выводов без ссылки на известную запись выгрузки. Пользователь может исправить или продолжить. Наличие ссылки не подтверждает вывод. Добавлен тест. Production не изменялся.

Operation Report: Markdown включает число известных записей выгрузки и уникальных ссылок из выводов. Неупомянутые записи не считаются автоматически неизученными. Добавлен тест повторных и неизвестных ссылок. Production не изменялся.

Operation Report: сервер при сохранении проверяет существование распознанных ссылок на материалы, задачи, сущности, активы, согласования и события именно этой операции. Неизвестные ссылки отклоняются. Проверка не подтверждает достоверность выводов; некорректно оформленные ссылки отдельно проверяет Desktop. Production не изменялся.

Operation Report: сервер также отклоняет некорректные и незавершённые ссылки известных типов при сохранении версии. Добавлена проверка в smoke-тесты. Production не изменялся.

Operation Report: Desktop поясняет серверный отказ для неверных ссылок и сохраняет возможность локального экспорта черновика. Отсутствие записи в ограниченной выгрузке не доказывает её отсутствие в операции. Production не изменялся.

Operation Report: добавлены PostgreSQL API-проверки отказа для незавершённых, нулевых и неизвестных ссылок до создания версии. Production не изменялся.

Operation Report: просмотр сохранённой версии раскрывается прямо в истории, без открытия второго диалога WinUI. Текст доступен после проверки SHA-256, область просмотра ограничена по высоте. Production не изменялся.

Operation Report: сравнение версий разделяет независимые изменения на диапазоны строк. Таблица сравнения ограничена миллионом ячеек, для больших отчётов используется общий диапазон с явной пометкой. Добавлены проверки обоих режимов. Production не изменялся.

Black Vault: Desktop повторно открывает сохранённую защищённую копию, проверяет расшифровку, идентификаторы и SHA-256. Буфер расшифрованного содержимого очищается. Проверка не заменяет отдельное резервирование сервера. Production не изменялся.

Black Vault: проверка экспорта цепочки хранения требует ожидаемый UUID материала и отклоняет экспорт другого материала. Конечный SHA-256 остаётся дополнительной независимой проверкой. Production не изменялся.

Black Vault: проверка истории перед передачей отклоняет повторные решения и повторную подачу, требует независимого автора решения. Проверка целостности цепочки сохраняется. Добавлен серверный тест повторного решения. Production не изменялся.

Black Vault: при локальном восстановлении вложения Desktop повторно читает файл и сверяет SHA-256 с проверенной копией. При несовпадении выводится предупреждение. Production не изменялся.

NEMESIS: статус повторной проверки показывает время до срока или просрочку при изменении решения. Добавлены проверки отсутствующего срока и просрочки. Обновление статуса выполняется при редактировании, автоматических уведомлений нет. Production не изменялся.

SHADOW: DNS-снимки сохраняют код результата DNS и показывают его в истории. Для старых снимков и CT код отсутствует. Некорректный ответ без допустимого кода отклоняется. Production не изменялся.

SHADOW: добавлена PostgreSQL интеграционная проверка кода DNS в истории и отсутствия этого поля для CT. Production не изменялся.

SHADOW: JSON сравнения включает DNS-коды обоих снимков, если они сохранены. Для CT и старых снимков значение отсутствует. Добавлен тест экспорта. Production не изменялся.

## ASTAT BLACK OPS — история исходящих передач · 2026-12-25

Desktop показывает состояние последних 200 передач в доступные участнику операции. При достижении предела выводится предупреждение. Полная приёмка Intelligence Transfer остаётся открытой. Production не изменялся.

## ASTAT BLACK OPS — страницы истории передач · 2026-12-25

История передач доступна постранично по 200 записей в Desktop и API. Добавлены проверки смещения и пустой страницы. Передачи фильтруются по текущему членству. Рабочий сайт не обновлялся.

## ASTAT BLACK OPS — проверка версий отчёта

Desktop поясняет конфликт версий и отказ проверки SHA-256. При конфликте требуется заново сформировать отчёт и проверить данные перед сохранением. Полнота отчёта требует отдельной проверки.

## ASTAT BLACK OPS — сохранение черновика при конфликте

При конфликте серверных версий Desktop предлагает локальный экспорт сформированного черновика. Автоматическая перезапись исключена. Для новой серверной версии нужно заново сформировать отчёт.

## ASTAT BLACK OPS — история операций

API выдаёт события страницами по ID. Desktop поддерживает просмотр предыдущих событий и собирает до 5000 событий для отчёта с предупреждением об ограничении.

## ASTAT BLACK OPS — проверка резервных копий

Добавлена отдельная проверка SHA-256, расшифровки age и формата PostgreSQL без подключения к базе. Тест восстановления проверяет отказ для изменённого архива. Проверка не заменяет восстановление в изолированную базу.

## ASTAT BLACK OPS — публикация резервной копии

При ошибке записи контрольной суммы удаляется созданная текущим запуском ссылка на архив и незавершённый манифест. Существующие файлы не перезаписываются.

## ASTAT BLACK OPS — изолированное восстановление

Добавлен скрипт восстановления только в новую базу с именем astat_verify_. Перед созданием проверяется архив, восстановление выполняется одной транзакцией. Существующие базы не заменяются. При сбое новая база остаётся для проверки.


## ASTAT BLACK OPS — история связи

Добавлена постраничная загрузка предыдущих сообщений комнаты с проверкой доступа к операции. Клиент загружает историю по запросу. Добавлены проверки курсора в интеграционный тест.


## ASTAT BLACK OPS — связь в отчёте

Отчёт операции включает сообщения четырёх комнат с постраничной загрузкой до 5000 на комнату. Недоступные и потенциально усечённые истории помечаются.


## ASTAT BLACK OPS — формат отчётов

Поля записей экранируются при выводе в Markdown, чтобы текст материалов и сообщений не создавал новые разделы или ссылки. Добавлены проверки управляющих символов и разметки.


## ASTAT BLACK OPS — ссылки на связи

Связи матрицы получили идентификаторы для ссылок в выводах отчёта. Сервер проверяет принадлежность связи текущей операции. Добавлен тест формата ссылки.


## ASTAT BLACK OPS — проверка связей в отчёте

Экспорт матрицы включает статус независимой проверки связи, время, идентификатор проверяющего и причину. Эти данные отражают запись сервера.


## ASTAT BLACK OPS — проверка сущностей в отчёте

Экспорт матрицы включает статус независимой проверки сущности, время, ID проверяющего и причину.


## ASTAT BLACK OPS — происхождение материалов

Отчёт показывает связанный актив и доступные метаданные исходной передачи. Причины проверки и хранения экранируются при экспорте.


## ASTAT BLACK OPS — передачи в отчёте

Отчёт включает доступную историю исходящих передач и решения проверки, до 1000 записей на материал. Ограничения доступа и ошибки загрузки отмечаются.


## ASTAT BLACK OPS — страницы материалов отчёта

Отчёт загружает материалы по курсору до 5000 записей и отмечает возможное усечение.


## ASTAT BLACK OPS — страницы задач отчёта

Добавлена постраничная выдача задач с сохранением прежнего запроса. Отчёт загружает до 5000 задач и отмечает возможное усечение. Добавлены проверки смещения.


## ASTAT BLACK OPS — инвентарь в отчёте

Добавлена постраничная выдача инвентаря поверхности для отчётов до 5000 записей с отметкой возможного усечения. Прежняя выдача до 500 записей сохранена.


## ASTAT BLACK OPS — страницы матрицы отчёта

Добавлена постраничная выдача сущностей и связей. Отчёт собирает до 5000 записей каждого типа с отметкой возможного усечения. Прежняя выдача сохранена.


## ASTAT BLACK OPS — страницы согласований отчёта

Отчёт загружает до 5000 согласований по страницам и отмечает возможное усечение. Прежняя выдача согласований сохранена.


## ASTAT BLACK OPS — состояние выполнения Arsenal

Исправлена обработка запоздавших уведомлений о ходе операции в модели интерфейса. После завершения результат и состояние сохраняются согласованно.

## ASTAT BLACK OPS — частичный экспорт

Добавлены отметки недоступности разделов отчёта и сохранение успешно полученных страниц.

## ASTAT BLACK OPS — сохранение черновика отчёта

При временной недоступности истории серверных версий сохраняется возможность локального экспорта. Ошибки доступа останавливают действие.

## ASTAT BLACK OPS — временная линия отчёта

Добавлена хронологическая сводка доступных записей с UTC и ссылками на источники. Записи без корректной даты пропускаются.

## ASTAT BLACK OPS — проверка временной линии

Выделена обработка дат и идентификаторов временной линии. Добавлен тест сортировки UTC и пропуска некорректных записей.

## ASTAT BLACK OPS — ограничения выгрузки

Отчёт перечисляет разделы, достигшие лимита, и отдельно сообщает об ошибках загрузки.

## ASTAT BLACK OPS — повторная проверка NEMESIS

Добавлена запись результата ручной проверки решения в локальный план. Импортированные результаты требуют повторного подтверждения.

## ASTAT BLACK OPS — передача проверки NEMESIS

Результат проверки включается в сводку передачи с проверкой серверного лимита 4000 символов. Перед отправкой повторно сверяется содержимое.

## ASTAT BLACK OPS — публичное описание проверки NEMESIS

Обновлены RU/EN страницы и документация. Добавлена проверка раскрытия ручной повторной проверки и лимита передачи.

## ASTAT BLACK OPS — сравнение DNS SHADOW

При сравнении снимков отдельно отображаются сохранённые коды DNS, включая отсутствие кода в старых снимках.

## ASTAT BLACK OPS — тест пустой резервной копии

Изолированный интеграционный тест проверяет отказ при восстановлении пустой базы.

## ASTAT BLACK OPS — проверка восстановленной базы

Изолированное восстановление PostgreSQL проверяет наличие пользовательских таблиц. При ошибке новая база остаётся для проверки.

## ASTAT BLACK OPS — публичное описание архива Evidence Vault

Страницы RU/EN уточняют локальный экспорт базы и материалов, проверку SHA-256 и зависимость восстановления от Windows DPAPI. Серверное резервирование остаётся открытым.

## ASTAT BLACK OPS — проверенные байты архива Evidence Vault

Экспорт сначала копирует зашифрованные материалы во временную папку, затем проверяет их SHA-256 и помещает в архив проверенные копии.

## ASTAT BLACK OPS — пределы архива Evidence Vault

Экспорт проверяет размеры базы, манифеста, файлов и готового ZIP перед заменой выбранного архива.

## ASTAT BLACK OPS — манифест снимка Evidence Vault

При экспорте список Evidence формируется из сохранённой копии SQLite, включённой в архив.

## ASTAT BLACK OPS — согласованное чтение резервной копии

Проверка целостности, чтение заметок и настроек используют один снимок SQLite при импорте.

## ASTAT BLACK OPS — проверка переноса часовых поясов

Добавлен тест JSON-экспорта с ненулевым смещением и CSV-экспорта в UTC.

## ASTAT BLACK OPS — часовые пояса временной шкалы

Импорт требует явный часовой пояс времени события и сохранения заметки, чтобы избежать изменения времени на другом устройстве.

## ASTAT BLACK OPS — противоречивые статусы материалов

При разных статусах проверки одного материала отчёт отмечает статус как неизвестный независимо от порядка записей.

## ASTAT BLACK OPS — ссылки в предупреждениях отчёта

Предупреждение показывает идентификаторы цитируемых материалов с неподтверждённым статусом.

## ASTAT BLACK OPS — предупреждение о статусах материалов

Редактор отчёта предлагает проверить выводы со ссылками на ожидающие проверки, отклонённые или неизвестные материалы. Продолжение требует явного выбора.

## ASTAT BLACK OPS — статусы цитируемых материалов

Отчёт показывает количество уникальных цитируемых материалов по статусу независимой проверки. Отсутствующие записи отмечаются как неизвестные.

## ASTAT BLACK OPS — решения в хронологии отчёта

Сводная линия отчёта включает время проверки материалов и решений согласования, когда оно сохранено сервером.

## ASTAT BLACK OPS — статус проверки в экспорте SHADOW

Сравнение и JSON содержат статус проверки хеша каждого снимка. Для старых DNS-снимков без кода статус остаётся неподтверждённым.

## ASTAT BLACK OPS — проверка хеша CT SHADOW

Перед сравнением CT восстанавливается порядок полей серверной сериализации и проверяется SHA-256. Порядок свойств PostgreSQL jsonb может отличаться.

## ASTAT BLACK OPS — проверка хеша DNS SHADOW

Перед сравнением проверяется SHA-256 сохранённых DNS-записей и кода ответа. Старые снимки без кода не проверяются этим способом.

## ASTAT BLACK OPS — согласованность DNS SHADOW

Сравнение отклоняет несовместимые коды DNS при одинаковом хеше и недопустимые коды. Старые снимки без кода поддерживаются.

## Tactical AI — локальный анализ

Desktop позволяет после просмотра выбранных принятых записей явно запустить одноразовый текстовый запрос к локальному Ollama на 127.0.0.1:11434. Вложения не передаются. Перенаправления и прокси отключены, ответ ограничен по размеру и проверяется на структуру и ссылки. Модель не получает инструменты. Вывод требует проверки человеком. Для запуска нужна установленная модель Ollama.

## Tactical AI — передача гипотезы

После локального анализа можно выбрать строку гипотезы, просмотреть известные и неизвестные ссылки и отредактировать текст. Отдельное подтверждение отправляет гипотезу в операцию на независимую проверку. Автоматического принятия нет.

## SHADOW — сроки сертификатов

Desktop оценивает даты окончания в последнем сохранённом CT-снимке после проверки SHA-256. Отдельно показывает истёкшие, близкие к окончанию (30 дней) и неизвестные сроки. Публикация CT не подтверждает установку сертификата.


Desktop может передать оценку сроков как зацепку с ID снимка, временем и хешем на независимую проверку.


Desktop может передать проверенное изменение DNS как зацепку с ID, временем и хешами обоих снимков после подтверждения.


Desktop может передать изменение между проверенными CT-снимками на независимую проверку.


Desktop отмечает минуты с минимум 100 пакетами и превышением медианы наблюдаемых минут в три раза. Это не доказывает инцидент.


Desktop может передать сводку захвата с SHA-256 в активную операцию как зацепку после подтверждения. Содержимое пакетов и адреса узлов исключены.


Desktop отмечает видимые ошибки DNS, HTTP 5xx и всплески трафика как наблюдения для проверки.


Передаваемая сводка включает число наблюдений по категориям без имён DNS-запросов.


Desktop может передать категории событий и хеш импортированного журнала на независимую проверку. Происхождение журнала не подтверждено.

## CERBERUS — предел журнала

CERBERUS резервирует последнюю запись журнала для отметки завершения при достижении лимита событий.

## CERBERUS — активность по минутам

Импорт группирует наблюдения по минутам UTC, включая события за пределами видимой шкалы. Сводка и экспорт ограничены 120 минутными интервалами с подсчётом пропущенных событий.

## Digital Forensics — импорт CSV

Desktop импортирует временные шкалы CSV формата ASTAT с проверкой заголовков, UTC, размера и числа событий. Используется существующий просмотр конфликтов. Защитный префикс формул из CSV сохраняется как текст.

## Digital Forensics — события Windows

Добавлен импорт XML событий Windows по полям System. DTD запрещены, содержимое EventData исключено. Действуют ограничения размера и количества событий.

## Digital Forensics — структура PNG

Локальный анализ изображений показывает размеры PNG, тип цвета, наличие блоков метаданных, ошибки CRC и данные после IEND. Содержимое метаданных не извлекается. Анализ не распаковывает изображение.

## Digital Forensics — структура PNG

Проверяются сочетания глубины и типа цвета, порядок IDAT, палитра и неизвестные критические блоки. Предупреждения отображаются отдельно от CRC. Полное декодирование не выполняется.

## SHADOW — проверка истории

Desktop проверяет хеши до 1000 сохранённых DNS и CT снимков и экспортирует результаты. Для старых DNS-снимков без кода ответа проверка недоступна. Хеш не удостоверяет источник.

## SHADOW — сводка проверки

Экспорт проверки истории включает ID и время снимка, если они доступны, и группировку результатов по домену и типу.

## ASTAT Tool Engine — JSON → CSV

Добавлен обратный экспорт таблиц с проверкой одинаковых столбцов, строковых значений и ограничения размера. Формулы получают защитный префикс для электронных таблиц.

## BLACK OPS — публичное описание

Страницы RU/EN уточняют возможности Digital Forensics и проверки SHADOW. Локальные проверки исходников страниц прошли. На сайте эти изменения требуют отдельной публикации.

## BLACK OPS — пакет статических страниц

Добавлен Pack-BlackOpsSiteCandidate.ps1 для подготовки шести файлов BLACK OPS с проверкой исходников и SHA-256-манифестом. Пакет подготовлен вне production в C:\AstatRadon-ReleaseStaging\blackops-site-candidate-69a7482. Скрипт не выполняет развёртывание.

## BLACK OPS — независимая проверка пакета

Test-BlackOpsSiteCandidate.ps1 проверяет разрешённый состав, размеры, SHA-256 и отсутствие ссылок перенаправления в путях файлов. Упаковщик вызывает проверку автоматически. Изменённая тестовая копия отклонена. Подлинность манифеста требует отдельного доверенного источника.

## BLACK OPS — отрицательные проверки пакета сайта

Проверка отклоняет подменённые и лишние файлы, повторные записи и выход за пределы пакета. Добавлены автоматические проверки в Windows CI. Проверка не удостоверяет подлинность манифеста.

## BLACK OPS — браузерная проверка доступности

Добавлен автоматический запуск Chromium без окна для RU/EN страниц при ширине 320, 768 и 1280 пикселей. Проверяются горизонтальное переполнение, главный ориентир, первый клавиатурный фокус и отключение анимации при reduced motion. Проверка не заменяет ручное тестирование экранным диктором.

## BLACK OPS — CVSS в проверке CPE

Для результатов проверки CPE сервер передаёт версию CVSS, вектор и источник оценки NVD при наличии. Desktop показывает эти сведения при просмотре. Некорректный вектор отклоняется. Полная проверка установленной конфигурации остаётся ручной.

## BLACK OPS — приоритет просмотра CVE

Desktop сортирует показанные результаты CPE по наличию в CISA KEV, затем EPSS и CVSS. Неизвестные значения идут после известных. Это порядок ручного просмотра ограниченной выборки, без автоматического подтверждения применимости.

## BLACK OPS — сравнение выборок CVE

Desktop сравнивает результаты проверки CPE для одного актива в текущем сеансе. Отмечаются новые и отсутствующие в выборке CVE, изменения CVSS, EPSS и KEV. Выборки ограничены 20 результатами; сервер может вернуть кешированный ответ. Отсутствие в выборке не означает устранение уязвимости. История не сохраняется после закрытия приложения.

## BLACK OPS — файлы снимков CVE

Desktop позволяет явно экспортировать снимок CPE в JSON и импортировать его для сравнения с текущей выборкой. Проверяются размер, версия, ID операции и актива, CPE и формат CVE. Файл содержит идентификаторы операции и актива. Происхождение файла не удостоверяется.

## BLACK OPS — публичное описание CVE

RU/EN страницы и документация описывают приоритет просмотра, поля CVSS, сравнение и явный экспорт снимков. Добавлена проверка раскрытия ограничений выборки и неподтверждённого происхождения JSON. Изменения сайта подготовлены в исходниках.

## BLACK OPS — проверка оценок в снимках CVE

Импорт отклоняет некорректные числовые оценки, типы и слишком длинные текстовые поля. Сравнение пропускает поля без значения в одном из снимков, чтобы недоступность источника не выглядела изменением оценки.

## Network Recon — классификация адресов

Локальный разбор IP учитывает IPv4 и IPv6 link-local, multicast, частные адреса и IPv4-mapped IPv6. Добавлены граничные тесты. Классификация не определяет владельца сети или разрешение на проверку.

## Network Recon — свойства интерфейсов

Локальная диагностика показывает индексы и MTU IPv4/IPv6, состояние DNS и перенаправления IPv4, когда ОС предоставляет эти сведения. Недоступные свойства возвращаются как null. Добавлена проверка структуры результата в Desktop Smoke.

## Network Recon — сетевые префиксы

В локальном списке интерфейсов вычисляется сетевой префикс IPv4/IPv6 для каждого адреса. Проверены граничные длины, неполные байты и IPv6 scope ID. Расчёт не определяет фактическую достижимость узлов.

## Network Recon — отмена DNS-запросов

Desktop использует асинхронный системный DNS с отменой и отдельным сообщением о тайм-ауте через пять секунд.

## BLACK OPS — ограничения отчёта

Отчёт перечисляет разделы, которые не удалось загрузить полностью. Удалено повторное предупреждение об ограничении истории.

## Проверки BLACK OPS

Изолирована настройка лимита авторизации в тесте недоступной базы. Производственные лимиты не изменены. Локальные серверные проверки пройдены.

## BLACK OPS — часовые пояса отчёта

Сводная линия пропускает даты без явного смещения или UTC, чтобы результат не зависел от часового пояса компьютера. Добавлена проверка в Smoke.

## SHADOW — проверка DNS-снимков

Проверка хеша отклоняет записи с управляющими символами, превышением длины или количества. Добавлены проверки Smoke.

## SHADOW — серии наблюдений

DNS и CT используют общий механизм ограниченных серий с отменой и интервалом 15 минут. Добавлены проверки числа запросов и отмены.

## SPECTRE — экспорт оценки признаков

JSON содержит агрегированные категории наблюдений, хеш захвата и ограничения без адресов и содержимого пакетов.

## Workflow — цепочка предпосылок

При выборе задачи граф показывает незавершённые транзитивные предпосылки, включая отсутствующие в выборке ID. Повторные узлы исключаются. При циклах готовность требует проверки сервером.

## Workflow — затронутые задачи

При выборе узла показаны названия до 20 незавершённых последующих задач с общим количеством. Обход исключает дубликаты и учитывает промежуточные завершённые задачи.

## Workflow — порядок зависимых задач

Последующие задачи упорядочены топологически, включая короткие связи через несколько уровней. Циклические узлы выводятся в стабильном порядке для диагностики.

## Tactical AI — границы исходных материалов

В запросе отмечаются обрезанные поля каждого материала. Помощник получает указание учитывать неполноту источника. Добавлена проверка структуры запроса.

## Публичный статус BLACK OPS

Первый экран RU/EN уточняет, что закрытые функции доступны частично. Статусы модулей и ограничения остаются в каталоге. Проверка публичных страниц пройдена локально. Развёртывание сайта не выполнялось.

## Black Vault — защита от одновременного изменения

Изменение существующего плана требует актуальной отметки updatedAt. При конфликте сервер отклоняет сохранение, Desktop передаёт версию прочитанного плана.

## Operation Workflow — защита срока задачи

Изменение срока требует актуальной версии задачи. Сервер отклоняет устаревшие изменения, Desktop передаёт отметку прочитанной версии.

## Operation Workflow — защита назначения задачи

Смена исполнителя требует актуальной отметки версии задачи. Добавлены проверки отсутствующей и устаревшей версии.

## Tool Engine — локальные рецепты преобразований

Добавлены последовательные рецепты текстовых преобразований с JSON-импортом и экспортом, проверкой каждого шага и отменой в ядре. Сетевые операции не допускаются. Интерфейс запускает рецепт из JSON; визуальный редактор шагов не реализован.

## Tool Engine — визуальный редактор цепочек

Desktop позволяет добавлять, удалять и переставлять шаги, импортировать и экспортировать JSON рецепта. Выполнение использует отмену и ограничения локального движка.

## Operation Report — повторные записи временной линии

Одинаковые записи объединяются по типу и ID. При противоречии даты или подписи записи исключаются из сводной линии с указанием конфликта.

## HYDRA — связанные проверки

Для вручную отмеченного пробела обнаружения Desktop показывает последующие связанные пункты защитного обсуждения по направленным связям. Реальная инфраструктура не проверяется.

## SPECTRE — сравнение захватов

Добавлено локальное сравнение количества пакетов по протоколам при одинаковых фильтрах. Сравнение учитывает ограничения классификации и не устанавливает наличие инцидента.

Для сравнения SPECTRE требуются одинаковые типы канального уровня и фильтры.
Имена вложений Black Vault проверяются общим правилом при загрузке и создании или открытии резервной копии.
Локальный Evidence Vault проверяет границы пути и отсутствие точек перенаправления в цепочке каталогов перед проверкой и экспортом.
Публичная проверка BLACK OPS охватывает обе языковые версии и новости. Действующий сайт требует публикации правовых страниц /terms/ и /privacy/.
Редактор пользовательских процессов проверяет схему JSON в ядре перед импортом и экспортом.
Проверка Evidence Vault валидирует ожидаемый SHA-256 и поддерживает отмену между блоками.
Проверка ссылок отчёта использует единое представление числовых ID событий.
Отклонённые связи исключены из поиска пути Target Matrix.
Импорт NEMESIS отклоняет повторяющиеся поля JSON.

Проверка SHA-256 в Desktop использует общую отмену и индикатор выполнения Arsenal.

Проверка SHA-256 показывает число прочитанных байт и поддерживает отмену.

Импорт криминалистической шкалы отклоняет повторяющиеся поля JSON без учёта регистра.

Импорт снимков уязвимостей отклоняет повторяющиеся поля JSON.

Проверка отчётов и цепочки хранения отклоняет повторяющиеся JSON-поля.

Импорт манифеста Evidence Vault отклоняет неоднозначные поля JSON.

Главная страница содержит прямую ссылку на публичное объявление BLACK OPS.

Передача материалов проверяет причину на управляющие символы. Desktop сообщает об отсутствии доступных операций назначения.

Portable CI проверяет структуру ZIP и отклоняет базы, ключи, журналы и отладочные символы.

При переназначении задачи BLACK OPS активный участник с ManageTasks и MFA получает уведомление аккаунта.

Отметка прочтения уведомлений BLACK OPS повторно проверяет полномочия и членство в операции.

Уведомления о создании и переназначении задачи содержат название задачи и проверяют доступ получателя.

Проверка ввода Arsenal передаёт отмену в обработчики CSV.

Цепочки Arsenal сообщают число завершённых шагов.

Граф задач показывает замкнутый путь при обнаружении циклов.

Независимые задачи сохраняют статус готовности при циклах в других ветвях графа.

Загрузка задач и отчёта выявляет повторные ID при изменении страниц.

Загрузка задач поддерживает курсор по неизменяемому времени создания и ID.

Заголовок и область отчёта защищены от внедрения Markdown.

Экспорт истории комнат проверяет продвижение курсора.

## Public Trust Initiative

Добавлены исходники двуязычных страниц центра доверия, миссии, тарифов, безопасности, правовой информации, отчётности, загрузок и FAQ. Добавлены sitemap, llms.txt, llms-full.txt, project.json и проверка метаданных. Portable CI формирует перечень зависимостей SPDX. Правовые черновики требуют утверждения владельцем. Производственная публикация не выполнена. Остались аудит конфигурации VPS, подтверждение контактов и сроков хранения, проверка полного состава SBOM и происхождения релизов.

Проверка экспорта комнат ограничивает страницу 100 сообщениями и отклоняет недопустимый курсор, повторные и пересекающиеся ID. Центр доверия содержит проверяемые метаданные 22 адресов и локальный комплект для проверки. Production не изменён.

## Публичный центр — проверка метаданных

Страница проекта содержит Schema.org Organization и SoftwareApplication на русском и английском языках. project.json указывает ссылки на безопасность, загрузки и отчётность, а также статус черновиков правовых документов. Проверены локальные страницы и схема метаданных. Публичная проверка 27 декабря получила HTTP 404 для /terms/ и /privacy/ и тайм-аут главной страницы. Публикация правовых документов ожидает утверждения владельцем.

## Сведения о выпуске на странице загрузок

Страница показывает канал, дату, требования и изменения из каталога только при совпадении версии, размера и SHA-256 с манифестом архива. Добавлена проверка совпадающего и несовпадающего каталога.

## Публичная техническая документация

Добавлены страницы /docs/ и /docs/en/ с описанием архитектуры, доступа, проверки сборки и внешних запросов. Страницы включены в sitemap и связаны с центром доверия. Локальные проверки прошли.

## Проверка частей выпуска

Кандидат сайта проверяет порядок, размеры и общий SHA-256 частей архива до упаковки. Регрессионный тест проверяет корректные части, повреждение, недопустимый путь и размер.

## Security history retention · 2026-12-27

Login and refresh-history cleanup now uses 30 days. Backup and infrastructure-log rotation remain unverified. Production is unchanged.

## Backup retention review · 2026-12-27

Added a 30-day backup rotation utility with dry-run default and verification of the newest archive before any deletion. No production schedule was installed. Infrastructure logs and actual backup retention remain unverified.

## Infrastructure log retention template · 2026-12-27

Подготовлена конфигурация ротации журналов Nginx на 30 дней. Установка на VPS
и фактическое удаление старых журналов требуют отдельной проверки.

## Tactical AI · отмена локального анализа

Во время запроса к локальной модели Desktop показывает окно с отменой.
Отмена прекращает ожидание HTTP-ответа; остановка вычисления на стороне
модели зависит от сервера Ollama.

## Tactical AI · ссылки на материалы гипотезы

При отправке проверенной человеком гипотезы сохраняются ID выбранных
материалов. Неизвестные ссылки блокируют отправку. Гипотеза остаётся
гипотезой до независимой проверки.

Правка гипотезы также проверяет GUID в тексте и отклоняет ссылки
на материалы вне выбранного набора.

## Operation Report · предел размера сравнения

Проверка импортируемого сравнения учитывает размер UTF-8 в байтах, включая
многобайтовые символы. Добавлен тест превышения лимита.

## Operation Report · проверка ссылок во всех разделах

Статусы цитируемых материалов учитывают ссылки в резюме, выводах и
описании ограничений. Добавлена проверка объединённого текста.

## Operation Report · буквальные подписи

Экранированные скобки в подписях Markdown не распознаются как ссылки
на записи. Добавлены проверки экранированных обратных слешей.

Operation Report проверяет соседние ссылки независимо при незакрытой скобке.

## Operation Report · проверка перед сохранением

Desktop проверяет размер и формат ссылок перед предложением серверного
сохранения. При ошибке доступен локальный экспорт. Сервер по-прежнему
самостоятельно проверяет принадлежность ссылок операции.

## BLACK OPS · проверка манифеста сайта

Проверка локального пакета отклоняет повторяющиеся поля JSON без учёта
регистра до разбора манифеста. Проверены корректный пакет и повреждённые варианты.

## ASTAT BLACK OPS — импорт процессов

Импорт JSON отклоняет повторяющиеся поля без учёта регистра до загрузки шагов. Добавлена проверка в тесты.

## ASTAT BLACK OPS — выбор шаблона процесса

Сервер отклоняет запросы, смешивающие встроенный шаблон с пользовательскими шагами. Добавлена интеграционная проверка.

## 28 декабря 2026 · сроки хранения

Владелец выбрал право Чехии и целевой срок 30 дней для технических журналов
и резервных копий. Добавлены примеры службы и таймера ежедневной проверки
копий без удаления. Установка и проверка на VPS остаются отдельным шагом.

Проверка резервных копий сообщает об отсутствии свежей копии. Для ежедневного
расписания установлен предел 48 часов, удаление при проверке запрещено.

## BLACK OPS · неполный граф задач

При неполной выборке выбранная задача больше не показывает подтверждённую
готовность. Сервер продолжает проверять зависимости при изменениях.

## BLACK OPS · обработка повреждённых материалов

Black Vault отклоняет отсутствующие поля шифротекста как ошибку проверки.
При ошибке расшифрования промежуточный буфер очищается.

## BLACK OPS · публичный каталог

Проверка сайта сравнивает названия, порядок и статусы всех 25 модулей
в русской и английской версиях.

## BLACK OPS · временные данные материалов

При шифровании вложения сервер очищает временные байты имени файла вместе
с содержимым, в том числе при ошибке шифрования.

## BLACK OPS · проверка сравнения версий

Проверка экспорта требует непустой ID операции и возрастающие положительные
номера версий. Добавлены проверки недопустимых идентификаторов и порядка.

## BLACK OPS · сводка ключей

Разбор сводки Black Vault отклоняет повторяющиеся поля без учёта регистра.

## BLACK OPS · квитанции SHADOW

Разбор квитанции наблюдения отклоняет повторяющиеся поля без учёта регистра.

## Выпуск · проверка версии юридических документов

Проверка кандидата отклоняет некорректные идентификаторы версий условий
и политики, включая пути и слишком длинные значения.

Проверка юридических страниц требует единственное указание версии документа.

Проверка юридических страниц отклоняет несколько разных отметок версии,
даже если одна из них соответствует версии регистрации.

Проверка связанного пакета выпуска проверяет юридические страницы RU и EN
по версиям регистрации. Публикация остаётся закрытой до утверждения.

Проверка связанных архивов отклоняет опасные и повторяющиеся пути.
Добавлены проверки путей в автоматическую сборку.

Проверка архивов также отклоняет символические ссылки и несовместимые
с Windows имена файлов.

## BLACK OPS · курсор задач

API отклоняет пустые и повторяющиеся курсоры задач. Добавлены проверки запросов.

## BLACK OPS · импорт локальных цепочек

Импорт отклоняет повторяющиеся поля JSON. Список доступных шагов упорядочен.

## BLACK OPS · история передач

Desktop и отчёты используют курсор истории передач по времени и ID материала. Сервер проверяет доступ к обеим операциям и отклоняет недействительный курсор.

## Public Trust · согласование документов

Кандидат сайта требует запись согласования с версиями и SHA-256 четырёх страниц RU/EN. Запись отсутствует до утверждения владельцем. Она не удостоверяет личность подписавшего.

## BLACK OPS · история полномочий

Журнал владельца показывает добавленные и удалённые полномочия из серверной истории доступа.

## BLACK OPS · страницы журнала доступа

Владелец может загружать более ранние записи журнала полномочий по ID.

## BLACK OPS · расположение метаданных PNG

Локальный отчёт PNG показывает смещение, длину и состояние CRC блоков метаданных без извлечения содержимого.

## BLACK OPS · сообщения в хронологии отчёта

Сводная линия отчёта включает ID, время и комнату сообщения без его текста.

## BLACK OPS · проверка восстановления

Изолированное восстановление проверяет основные таблицы AstatRadon и ссылки между ними. Добавлен отрицательный тест посторонней базы.

## BLACK OPS · связи восстановленной базы

Проверка допускает NULL в необязательной ссылке сессии и тестирует отклонение осиротевшего членства.

## Ротация резервных копий · проверка изменений

Перед удалением проверяются метаданные архивов и контрольных сумм повторно. При обнаруженном изменении ротация останавливается. Проверка не заменяет исключительный доступ к каталогу при удалении.

## SPECTRE · порядок TCP-сегментов

Локальный анализ PCAP и PCAP-NG собирает ограниченное окно сегментов, пришедших не по порядку. Совпадающие повторы учитываются один раз, противоречивые перекрытия отклоняются. Лимиты составляют 8 ожидающих сегментов на поток и 16 КиБ префикса. Полная реконструкция TCP остаётся открытой.

## SPECTRE · протоколы по времени

Хронология захвата содержит ограниченные счётчики TCP, UDP, ICMP и прочих протоколов по минутам. Desktop экспортирует их в CSV с учётом фильтров. Сводка ограничена 1440 минутами.

## BLACK OPS · изоляция сроков хранения

Добавлены интеграционные проверки чтения и изменения срока хранения по ID материала другой операции. Проверяется отказ даже для руководителя обеих операций и отсутствие записи в базе.

## BLACK OPS · смешанные связи матрицы

Интеграционный тест проверяет оба направления связи между локальной и чужой сущностью. После отказа проверяется отсутствие связи в обеих операциях.

## Tactical AI · локальный отчёт

Desktop экспортирует JSON с точным текстом ответа, выбранными ID, временем и результатом структурной проверки. Отчёт конфиденциален и сохраняется только по выбору пользователя. Проверка не подтверждает истинность выводов.

## Digital Forensics · отчёт целостности

Desktop позволяет сохранить локальный JSON с именем файла, размером, ожидаемой и вычисленной SHA-256 и результатом сравнения. Полный путь не включается. Отчёт не подписан и не удостоверяет происхождение эталона.

## Digital Forensics · пакетная проверка

Desktop сравнивает до 100 выбранных файлов с отдельными эталонами SHA-256. Результаты и ошибки показываются по каждому файлу. Лимит файла 100 МиБ, общий лимит 1 ГиБ. Имена в пакете должны быть уникальны.

## Digital Forensics · экспорт пакета

Пакетная проверка экспортирует локальный JSON с результатом каждого файла. Исходные сообщения ошибок и полные пути исключены. Отчёт не подписан.

## 28 декабря 2026 — пакетная проверка целостности
- Уточнён остаток общего лимита при сравнении файлов. Ошибки размера обрабатываются отдельно для каждого файла. Проверены граничный лимит и обработка ошибок в smoke-тестах.

## Проверка эталона перед открытием файла
Некорректный SHA-256 отклоняется до открытия файла и не расходует общий лимит пакета. Smoke-тесты прошли.

## Проверка отчётов целостности
Desktop открывает одиночные и пакетные JSON-отчёты. Проверяются структура, уникальность имён, лимиты и согласованность хешей. Исходные файлы и происхождение отчёта не проверяются. Добавлены тесты повторного открытия и отклонения изменённых полей.

## Повторная сверка файлов с отчётом
Desktop позволяет выбрать файлы для повторного вычисления SHA-256 по пакетному отчёту. Сверка учитывает имя, размер и хеш, отдельно показывает отсутствующие файлы и ошибки. Происхождение отчёта не удостоверяется. Smoke-тесты и сборка Desktop прошли.

## Повторная сверка одиночного отчёта
Desktop позволяет выбрать файл для повторной сверки имени, размера и SHA-256 с одиночным отчётом. Происхождение отчёта не подтверждается. Сборка Desktop прошла.

## Сводка сроков задач
Desktop показывает количество просроченных, ближайших, бессрочных и завершённых задач по загруженной выборке с отметкой о неполноте. Числовые приоритеты отображаются названиями. Тесты и сборка прошли.

## Изменение приоритета задачи
Руководитель с ManageTasks может изменить приоритет с причиной. Сервер проверяет версию задачи, отклоняет устаревшие изменения и записывает аудит. Добавлены проверки доступа и конкурентного изменения.

## Фильтры задач операции
Desktop фильтрует загруженные задачи по статусу, приоритету и просрочке. Счётчик показывает число видимых задач в текущей выборке.

## Ссылки отчёта на записи
Экспорт отчёта показывает до 50 записей выгрузки, не упомянутых в выводах, и число остальных. Отсутствие ссылки не доказывает отсутствие анализа. Сборка Desktop прошла.

## BLACK OPS · строки выводов отчёта
Экспорт показывает номера строк выводов без ссылок на записи текущей выгрузки. Пустые строки и строки без букв и цифр пропускаются. Ссылка не подтверждает обоснованность вывода.

## BLACK OPS · ссылки в разделах отчёта
Экспорт показывает число различных записей выгрузки, упомянутых в резюме и методике отдельно от выводов. Записи могут повторяться между разделами.

## BLACK OPS · уникальные ссылки отчёта
Общий счётчик объединяет ссылки трёх аналитических разделов и учитывает каждую запись один раз.

## BLACK OPS · записи без ссылок
Общий отчёт перечисляет записи, не упомянутые ни в одном аналитическом разделе.

## BLACK OPS · сводка планов хранения
Сервер показывает количество материалов без плана, на удержании, с наступившим и будущим сроком пересмотра в доступной операции.

## BLACK OPS · согласованная сводка хранения
Список и счётчики пересмотра читаются из одного снимка PostgreSQL.

## BLACK OPS · назначение участников
Проверка допуска назначаемого специалиста удерживает разделяемую блокировку строк аккаунта, доступа и MFA до записи назначения.

## BLACK OPS · получатели уведомлений
Уведомления комнат и SHADOW требуют системную роль специалиста BLACK OPS.

## BLACK OPS · повторная выдача доступа
При выдаче и отзыве роли индивидуальные полномочия очищаются. Повторный доступ требует отдельного назначения полномочий.

## BLACK OPS · изменение полномочий
Изменение полномочий блокирует аккаунт перед записью доступа, согласуя порядок блокировок с выдачей роли.

## BLACK OPS · блокировка MFA целевого аккаунта
Выдача роли и изменение полномочий удерживают строку активной MFA до фиксации изменения.

## BLACK OPS · восстановление ключа роли
Повторная выдача доступа должна согласованно восстанавливать системную роль и очищать прежние полномочия.

## Хранение · проверка архивов
Шаблон ежедневной проверки сообщает о проверенных архивах старше 30 дней без удаления.

## Хранение · целостность пар архивов
Проверка здоровья выявляет архивы без контрольной суммы и контрольные суммы без архива.

## Хранение · имена архивов
Публикация резервных копий принимает простые имена файлов .age.

## Хранение · проверка файлов восстановления
Проверка архива требует обычные файлы архива и контрольной суммы.

## BLACK OPS · сетка публичного каталога
Карточки занимают всю ширину секции и сохраняют читаемую ширину при изменении размера окна.

## BLACK OPS · заголовки карточек
Заголовки карточек используют локальные отступы без глобальных стилей шапки сайта.

## Black Vault · проверка пароля
Открытие копии использует тот же минимальный размер пароля, что и создание.

## Black Vault · жизненный цикл ключей
После освобождения кольцо ключей отклоняет новые обращения.

## BLACK OPS · ссылки поддержки
Публичная почта формируется с кодированием специальных символов.

## BLACK OPS · оформление публичного текста
Примеры в HTML оформляются элементами code на обоих языках.

## Юридические черновики · проверка решений владельца
Проверка RU/EN сохраняет выбранное право Чехии, контакт и целевой срок 30 дней для технических журналов и копий. Утверждение и фактическая настройка инфраструктуры остаются отдельными задачами.

## BLACK OPS · предупреждения временной линии
Отчёт показывает количество записей с некорректными датами или ID по разделам.

## BLACK OPS · строгая проверка сравнения
Проверка экспорта отклоняет неизвестные поля верхнего уровня и описаний версий.

## BLACK OPS · проверка происхождения передачи
Отчёт принимает причины передачи только в пределах серверного формата.

## BLACK OPS · обязательная независимая проверка
Шаблоны приёма, анализа и передачи требуют независимого решения перед завершением.

## BLACK OPS · закрепление проверяющего
Назначение независимого проверяющего меняется только до начала проверки.

## BLACK OPS · время проверки NEMESIS
Импорт требует явный часовой пояс для дат решения и проверки.

## BLACK OPS · однострочные поля NEMESIS
Поля плана не допускают управляющие символы при экспорте.

## Резервные копии · проверка пар
Перед просмотром и удалением ротация отклоняет неполные пары архивов и контрольных сумм. Проверки всех трёх режимов пройдены локально.

## SPECTRE · сравнение скорости
Сравнение захватов показывает среднюю скорость по интервалу между первым и последним пакетами всего захвата. При нулевом интервале скорость неизвестна. Core собран, проверка Smoke ожидается в GitHub.

## HYDRA · сохранение ручных отметок
Отметки можно сохранить и загрузить локально. SHA-256 связывает их с нормализованным сценарием; изменённый сценарий отклоняет импорт. Отпечаток не удостоверяет автора.

## Tactical AI · ручная оценка гипотез
Перед экспортом отчёта проверяющий может указать результат для каждой гипотезы. По умолчанию гипотезы не проверены. Экспорт сохраняет ручные отметки отдельно от проверки структуры.

## SHADOW · последовательность наблюдений
Серия показывает изменения хешей между соседними снимками. Порядок времени проверяется локально.

## CERBERUS · однозначность журнала
Импорт JSONL отклоняет повторяющиеся поля без учёта регистра, включая вложенные объекты.

## Operation Report · проверяемый экспорт сравнения
Экспорт создаётся общей функцией и соответствует проверяющему коду. Выбор версий сбрасывает предыдущий экспорт.

## Operation Report · карта ссылок выводов
Отчёт перечисляет ссылки по строкам выводов, отдельно показывая неизвестные записи. Карта не подтверждает истинность выводов.

## Operation Report · общая предварительная проверка
Desktop и API используют общую проверку размера, пустого текста, нулевых символов и формата ссылок. Проверка принадлежности ссылок операции выполняется сервером отдельно.

## Digital Forensics · ориентация JPEG
Локальный EXIF-анализ поясняет значения ориентации и заменяет управляющие символы в текстовых полях пробелами. Изображение не изменяется.

## Решения по юридическим текстам · 29 декабря
Уточнены Чехия и целевой срок 30 дней для технических журналов и резервных копий. Проверить фактическое хранение и согласовать публикацию текстов.

## Digital Forensics · PNG
Добавлены предупреждения о данных после IEND и превышении размера индексированной палитры.

## Digital Forensics · Windows Event XML
Импорт сохраняет канал, компьютер и уровень события при наличии. Содержимое EventData исключено.

## Operation Report · серверное сравнение
Добавлен API сравнения двух версий с проверкой SHA-256 и участия в операции.

## Operation Report · Desktop comparison
Desktop запрашивает серверное сравнение и независимо проверяет результат.

## Black Vault · проверка восстановления
Desktop сверяет ключи сохранённой сводки с текущей конфигурацией.

## Black Vault · сравнение истории хранения
Desktop сравнивает два экспорта цепочки одного материала по общему префиксу.

## Black Vault · квитанция сравнения
Desktop сохраняет квитанцию сравнения цепочек с хешами исходных JSON и позволяет проверить её по экспортам.

## Black Vault · сравнение сводок ключей
Desktop сравнивает число файлов по ключам в двух экспортированных сводках.

## Юридические параметры, подтверждённые владельцем
Применимое право — Чехия. Срок хранения журналов и резервных копий — 30 дней. Применение сроков и юридическая проверка требуют отдельной реализации.

## Tactical AI · проверка экспорта
Добавлена локальная проверка согласованности отчёта с исходным ответом, ID и ручными оценками. Проверка не удостоверяет происхождение отчёта.

## Проверка локальных отчётов
Экспорт Tactical AI отклоняет повторяющиеся поля JSON. Сводка SHADOW проверяет формат хеша и наличие времени и типа снимка.

## Tactical AI · публичное описание
Страницы RU/EN и каталог GitHub описывают проверку согласованности экспорта и ограничение проверки происхождения. Добавлена проверка текста страниц.

## Серверные полномочия BLACK OPS
Проверка набора отклоняет повторные и неизвестные имена полномочий, включая неверный регистр. Пустой набор допустим для отзыва. Каталог доступен только для чтения.

## Единый каталог полномочий BLACK OPS
Desktop и сервер используют общий каталог ключей и названий полномочий. Проверка сервера контролирует полноту каталога.

## Tactical AI · предел гипотез
Ответы с более чем 100 строками гипотез требуют разделения на проверки. Превышение больше не приводит к молчаливому пропуску строк при экспорте и ручной оценке.

## Black Vault · проверка резервных копий
Импорт отклоняет повторяющиеся поля JSON в оболочке и расшифрованном содержимом. Добавлена проверка повреждённой оболочки.

## Black Vault · отмена импорта
Потоковый импорт проверяет пароль и отмену до чтения файла. Добавлены проверки отсутствия чтения при отказе.

## Evidence Vault · предел размера копии
Проверка зашифрованной копии ограничивает размер файла и фактическое чтение 200 МиБ. Добавлен тест превышения лимита.

## Evidence Vault · безопасное сохранение
До создания копии проверяются отмена и размер исходного файла. Потоковый лимит сохраняется при чтении.

## Evidence Vault · завершение записи
Зашифрованная копия публикуется после завершения записи через временный файл в той же папке. При ошибке удаляется временная копия, существующий файл сохраняется.

## Юридические черновики · уточнение права

Для проекта выбрано право Чехии. Целевой срок технических журналов и резервных копий составляет 30 дней. Местонахождение оператора и соблюдение требований проверяются отдельно. Публикация черновиков заблокирована до утверждения.

## Проверка экспорта сравнения отчётов

Desktop повторно читает экспортированный JSON и сверяет SHA-256 с подготовленными байтами. При несовпадении выводится предупреждение.

## Разрывы истории комнат

Desktop предупреждает о возможном пропуске при обновлении полной страницы. Загрузка предыдущих сообщений позволяет дойти до места последнего просмотра.

## Импорт отчётов проверки доказательств

Перед сравнением проверяются типы полей, итоги и время UTC в записях.

## Лимит ссылок отчёта

Предварительная проверка Desktop и сервера отклоняет более 2000 уникальных ссылок. Повторы считаются один раз.

## Материалы в сообщениях отчёта

Markdown-экспорт включает доступные ссылки сообщений комнат на материалы при корректном ID.

## Отзыв доступа к комнате

Desktop прекращает переподключение при HTTP 401 или 403 и показывает сообщение о доступе.
## BLACK OPS · проверка отзыва участия

Добавлена проверка закрытия потока комнаты после удаления участника при сохранённом праве Communicate.
## BLACK OPS · ссылки на сообщения в отчётах

Отчёт включает идентификаторы сообщений комнат. Сервер проверяет принадлежность сообщения операции и право Communicate при сохранении.
Чтение и сравнение отчётов со ссылками MESSAGE требуют Communicate.
## BLACK OPS · права на ссылки отчёта

При сохранении, чтении и сравнении версий проверяются права на каждый тип ресурса в ссылках.

## BLACK OPS · проверка сохранённых ссылок

При превышении лимита ссылок в сохранённой версии сервер отклоняет чтение и сравнение.

## BLACK OPS · проверка формата сохранённых версий

История и сравнение отклоняют некорректные ссылки даже при совпадающем SHA-256.

## BLACK OPS · выбор ссылок в редакторе

Редактор отчёта позволяет искать и копировать ссылки из текущей выгрузки.

## HYDRA · импорт сценариев

Desktop ограничивает файл сценария 65 536 байтами и проверяет UTF-8 и структуру JSON.

## SPECTRE · график активности

Desktop показывает столбцы для первых 60 наблюдаемых минут UTC с подсказками.

## SPECTRE · страницы графика

Просмотр охватывает все доступные наблюдаемые минуты страницами по 60. Масштаб одинаков для всех страниц.

## SPECTRE · доступность графика

Столбцы имеют доступные названия с отметкой UTC и числом пакетов.

## Резервные копии · безопасное расписание

Шаблон службы выполняет только проверку и просмотр кандидатов. Удаление требует отдельного запуска с --apply.

## Black Vault · идентификаторы ключей

Проверка идентификатора требует полного совпадения с допустимым форматом, включая конец строки.

## NEMESIS · отмена импорта

Отмена проверяется до первого чтения потока.

## HYDRA · строгая проверка JSON

Импорт отклоняет повторяющиеся и неизвестные поля.

## HYDRA · отмена импорта

Импорт проверяет отмену до чтения потока.

## Arsenal · проверка XML

Предварительная проверка и обработка ошибок используют общий XML-парсер с запретом DTD.

## Arsenal · фоновая проверка

Проверка входных данных и выполнение запускаются в фоновой задаче с отменой.

## Arsenal · отмена перед запуском

После уведомления о запуске повторно проверяется отмена.

## Arsenal · ресурсы JSON

Документ предварительной проверки JSON освобождается сразу после разбора.

## Web Lab · прогресс занятия

Добавлен локальный учёт уникальных упражнений и последних ответов по пяти сценариям и двум режимам.

## Web Lab · навигация

Добавлен переход к следующему незавершённому упражнению. Учёт ведётся в текущем сеансе.

## Web Lab · прогресс по сценариям

Добавлены счётчики по каждому сценарию и проверка завершения всех комбинаций.

## Web Lab · сохранение прогресса

Добавлены локальное сохранение и проверяемое объединение результатов занятия.

## Web Lab · строгий формат

Импорт требует все поля и отклоняет повторяющиеся и неизвестные свойства JSON.

## Web Lab · повтор ошибок

После первого прохода навигация возвращает к неверным прогнозам.

## Operation Workflow · независимые цепочки

Граф сохраняет корректную цепочку вне циклического компонента.

## Operation Workflow · отсутствующие предпосылки

Неполные зависимости блокируют цепочки без ложного сообщения о цикле.

## Публичное описание · Web Lab

Уточнены возможности сохранения и повторения упражнений в двуязычном каталоге.

## Release SBOM · проверка манифеста

Добавлены проверки подмены инвентаря и ссылки в манифесте в CI.

## Portable · проверка файлов

Добавлена проверка SHA-256 файлов Desktop внутри архива.

## Связанные пакеты · SBOM

Добавлена сверка инвентаря Desktop и сайта при проверке набора выпуска.

## Operation Center · фильтр

Добавлен фильтр операций по статусу с защитой от устаревших ответов.

## Operation list refresh verification

The operation list rejects stale asynchronous results after a filter change. Both GitHub checks passed for bbb08624e52b619026d98061422c437fe11f37d7.

## Operation filter result counts

Desktop shows matching and total operation counts and explains empty filtered results. Quality 52614612023 and Portable x64 52614611974 passed for ce7ded6bde7e2abe6491431f0703335399b22021. Production unchanged.

## Operation history refresh

Overlapping history requests and pagination ignore stale results. Quality 52616592739 and Portable x64 52616592682 passed for 128539e9d742417f425d8d0061703061984b972f. Production unchanged.

## Operation team loading recovery

A failed team request leaves other operation details available with an inline error. Quality 52618105633 and Portable x64 52618105591 passed for c51da641f5ae7e7817a20ce1501e8e2bafa21576. Production unchanged.

## Specialist role authorization lock

Authorized requests now also hold a shared lock on the specialist role. Quality 52620389854 and Portable x64 52620389911 passed for 5b9e59faf17ba33bc63494406aa3dda56e3072f8. Streaming checks remain separate. Production unchanged.

## Operation report history cursor validation

Reports stop and mark history unavailable when a page does not advance the cursor. Quality 52622595928 and Portable x64 52622595932 passed for 24cb02292d0f2f3d5d33695de37173c2292ab4a7. Production unchanged.

## Operation report matrix validation

Duplicate or invalid matrix identifiers mark the report incomplete and no longer abort label construction. Quality 52624935415 and Portable x64 52624935404 passed for 5bf796192bc8ec7bf848a3033f268729b637758e. Production unchanged.

## Public credential entropy description

Russian and English GitHub and Website catalogs describe observed character-frequency entropy and its limits. Public catalog regression, Quality 52627241148 and Portable x64 52627241093 passed for f82c1f9f96130930246c91e286ea5040c6d7becb. Production unchanged.

## Report Unicode formatting protection

Markdown fields replace Unicode line separators and remove format controls. Quality 52628626962 and Portable x64 52628626886 passed for f9f5f44a8c31ad5de822f808e1967ec21cd046ea. Production unchanged.

## Finding line separator validation

Finding citation checks and maps recognize Unicode line separators. Quality 52630652566 and Portable x64 52630652555 passed for 1f9f8100ba0c6ba3b1beffcb6ed71736d10b45b8. Production unchanged.

## Report comparison line normalization

Both comparison modes normalize Unicode line separators consistently with finding checks. Quality 52632433215 and Portable x64 52632433188 passed for f2755780877f8cf811c41630a2e27a7ef556d1c8. Production unchanged.

## Report preflight formatting controls

Desktop and server reject hidden Unicode format controls and disallowed control characters before saving a report version. Quality 52634359950 and Portable x64 52634359929 passed for a01949baa200350591b881f9050fbb5d6ef4a0d9. Production unchanged.

## Report UTF-16 validation

Report preflight rejects unpaired surrogates and permits valid Unicode pairs unless they represent format controls. Quality 52635554681 and Portable x64 52635554668 passed for e685d08e08af0da9480acf211976c764b7c03be2. Production unchanged.

## Report version reason validation

Desktop and server share reason validation for length and hidden formatting controls. Quality 52637589312 and Portable x64 52637589320 passed for 6e4903895ddb0f369ce2eb4e94864461a1637174. Production unchanged.

## Oversized report preflight

Oversized report input is rejected before Unicode scanning or citation parsing. Quality 52639542943 and Portable x64 52639542760 passed for ea58e6c5e034259355141fdad2acb96ab9ffcf56. Production unchanged.

## Report conflict recovery guidance

Desktop explains how to regenerate a report after a save conflict and retains local export. Quality 52641266759 and Portable x64 52641266704 passed for 6ed51d0116447e3eceb4675a3eaf70e778ec8ffe. Production unchanged.

## Report version pagination guard

Desktop stops loading history when a page does not advance the version cursor and marks the history incomplete. Quality 52643328124 and Portable x64 52643328337 passed for 0cd2b9f8a8ec6ddd8951f9584fc463d7616ef040. Production unchanged.


## Privacy rights draft

Bilingual privacy drafts describe applicable data rights and link to European Commission guidance. Quality 52647510823 and Portable x64 52647510827 passed for d2b85230a1c282c2e86f414074edd6f369dd22fe. Production unchanged.


## Registration legal versions

Registration consent now records the current terms and privacy draft versions. Quality 52651129554 and Portable x64 52651129526 passed for ac8abbaf85175ec44ca786921352d2a3b1f4cc41. Local full build was stopped after a prolonged compiler wait; CI completed successfully. Production unchanged.


## Self-service account deletion API

The authenticated endpoint verifies password and enabled MFA, removes profile and session credentials, and anonymizes the account while preserving audit references. Owner deletion is reserved for ownership transfer. Quality 52659411433 and Portable x64 52659411284 passed for 7b09b6fb4e8d32f38a081ca5148ceaf92de16578. Desktop entry point still requires UI verification. Production unchanged.


## Desktop account deletion

Settings now offers confirmed account deletion with password and optional MFA proof. The client clears local session credentials after success and retains local notes. Quality 52664294426 and Portable x64 52664294446 passed for a70834aabf3bd292e07fa0ff826713ed5092500f. Interactive UI verification remains outstanding. Production unchanged.


## Account deletion request protection

The deletion endpoint now uses the bounded authentication rate limiter. Quality 52666037104 and Portable x64 52666037128 passed for 2dbd48acd993a0119a81c2e4993f8d1c73be410e. Production unchanged.


## Local session cleanup after deletion

Desktop clears authenticated UI before removing saved session files and reports local cleanup failures after server deletion. Both session file deletions are attempted. Quality 52667548908 and Portable x64 52667548937 passed for 01e50087f84e3959e594f2bec97f3e9d7cc37968. Production unchanged.

## Поддержка Desktop — языковые ресурсы

Тексты интерфейса поддержки перенесены в ресурсы приложения. Проверки доступности и выбора приоритетов учитывают эти ресурсы. GitHub Quality 52679853820 и Portable x64 52679853892 прошли для e736813151a03d0075669974ac5a436affc5c04a. Выбор права Чехии и целевого срока 30 дней отражён в правовых черновиках. Проверка действующей инфраструктуры остаётся открытой. Production не изменялся.

## Поддержка Desktop — именованные ресурсы

Завершено именование 59 текстовых ресурсов поддержки. Проверены ссылки и уникальность ключей. GitHub Quality 52681023124 и Portable x64 52681023084 прошли для 19647730c7c7929118c53b9da1dcabcec9113729. Production не изменялся.

## Редактор профиля — языковые ресурсы

Подписи, настройки видимости и сообщения редактора профиля перенесены в ресурсы. Проверены 28 ключей. Quality 52682810336 и Portable x64 52682810803 прошли для dc943a467ac07e744556b360c19ce4dbbc287849. Production не изменялся.

## Изображения профиля — языковые ресурсы

Сообщения и подтверждения загрузки и удаления изображений профиля перенесены в ресурсы. Проверены 38 ссылок профиля. Quality 52684552885 и Portable x64 52684552966 прошли для c8429ffa0a1a207dc07840fad51564199f8f5ef8. Production не изменялся.

## Проверка языковых ресурсов

Smoke-проверка проверяет существование всех статических ссылок на ресурсы, включая навигацию и условный выбор, и уникальность ключей. Quality 52686890839 и Portable x64 52686891043 прошли для 69258d1f5192f05d894be0de08d06393d00fa281. Локальная сборка прервана после длительного ожидания. Production не изменялся.

## Проверка ответа сравнения отчётов

Клиент отклоняет повторяющиеся и лишние поля ответа и метаданных версий. Добавлены проверки искажённых ответов. Quality 52688674520 и Portable x64 52688674583 прошли для 57f89ca7df90cb108f4decebb9abb4a741485d28. Production не изменялся.

## Проверка вложенного JSON

Проверка уникальности полей JSON выполняется итеративно. Добавлены тесты для 2000 уровней вложенности. Quality 52690299780 и Portable x64 52690299816 прошли для f69d0d3b86b85acdab275fcb77c39bce15c0fd99. Production не изменялся.

## Изоляция зависимостей задач

Составные внешние ключи PostgreSQL связывают обе задачи зависимости с одной операцией. Добавлена проверка прямых вставок для обоих направлений. При наличии старых некорректных записей миграция остановится до их проверки оператором. Quality 52696297397 и Portable x64 52696297381 прошли для f2c1b82a1bdb17933d374c8298b5f7161b15102a. Production не изменялся.

## Проверка манифеста сайта BLACK OPS

Проверка отклоняет неожиданные поля корневого объекта и записей файлов. Локальная сборка пакета и отрицательные тесты прошли. Quality 52699815500 и Portable x64 52699815468 прошли для 4dde95a4df6d0c7922c09352230314cefac97b33. Production не изменялся.

## Task status concurrency

Desktop sends the task timestamp with status changes. The server rejects stale supplied timestamps; older clients may omit it. Quality 52702559979 and Portable x64 52702560021 passed for 25afbcfcd75b60c4dc7efb5034c205ffd0157edf. Production unchanged.

## Task revision timestamps

Task status, assignment, deadline and priority edits advance the revision timestamp monotonically. Quality 52705345572 and Portable x64 52705345645 passed for 0cf85e0914005b6e4b7a4ac42b6b52cbfc15bdac. Production unchanged.

## Optional backup retention service

An opt-in service template verifies backup health before applying 30-day rotation. The default service remains review-only. Local rotation and journal tests passed. Quality 52707481011 and Portable x64 52707481187 passed for ae3b602e02a60b89a4c1ee81f9c351572f333a4b. Installation and actual VPS retention remain unverified. Production unchanged.

## Backup retention timer

The optional daily timer targets the verified deletion service. Quality 52710927405 and Portable x64 52710927411 passed for 7b1aec8ec1f3f636619455eff99aae04911aea24. No production service was installed.

## SHADOW receipt validation

Desktop checks the returned domain and DNS type against the requested target and rejects unknown change kinds. Quality 52715639135 and Portable x64 52715638990 passed for c857ed182ca372cc4eaea3c45b0d9fda0cacbe31. Production unchanged.

## SHADOW receipt types

Desktop distinguishes CT and DNS receipts. Quality 52718837598 and Portable x64 52718837593 passed for 925eefb518d48d89587b31eda83aa2c8577b255b. Production unchanged.

## SHADOW DNS question binding

The server rejects DNS provider responses with a missing, duplicate or mismatched question. Local ServerChecks passed with one existing compiler warning. Quality 52723208189 and Portable x64 52723208133 passed for 8354dfd962725f88dd8ac37031dfe67b6759e031. Production unchanged.

## Report reason nullability

The validated report reason is explicitly non-null at the database boundary. Server Release build passed without warnings. Quality 52727774606 and Portable x64 52727774663 passed for a77bcabbc41f068d372b26acc660fb45c066d02d. Production unchanged.

## Black Vault backup format validation

Backup import rejects unexpected or missing envelope and payload fields. Local Smoke was interrupted during compilation. Quality 52731283758 and Portable x64 52731283641 passed for 85388d40dfa98eb46cfa1932c9df9acb33804fff. Production unchanged.

## Black Vault restore receipt

Desktop checks the server receipt against the restored material ID, byte count and SHA-256. A mismatch prompts review before retrying. Quality 52734448162 and Portable x64 52734448200 passed for 6b19e3b3ac8fbb74004bee57197fb92c84cffc9e. Production unchanged.

## Tactical model response validation

Local inference checks the returned model name and completion flag and rejects duplicate JSON fields. Quality 52737838625 and Portable x64 52737838605 passed for b99a73ddcc907a2851e302616993cc88246adb50. Production unchanged.

## Tactical room history boundary

Repeated refreshes retain the oldest unresolved history boundary for a room. Quality 52740584746 and Portable x64 52740584786 passed for 4bb8b5a6ef4c597ae47fc69e3782e934e73a52ff. Production unchanged.

## ASTAT BLACK OPS — Report approval pagination

Desktop rejects missing or repeated approval IDs before merging a report page. An invalid page leaves the approvals section unavailable. Quality 52745245518 and Portable x64 52745245621 passed for 89f75942f905fde0833b55d20e1f2970279b5b1b. Production unchanged.

## ASTAT BLACK OPS — Report page validation

Desktop validates unique non-empty IDs in approval, surface and material pages before merging them into the report. Invalid pages mark the section unavailable. Material cursors are checked before use. Portable x64 passed for 2792d219771a9f0f3c4c646153cd9bc6767dca60; Windows quality verification is pending. Production unchanged.

## ASTAT BLACK OPS — Report pagination validation

Desktop validates unique IDs in report matrix, material and inventory pages. History pages require strictly descending positive IDs before cursor use. Regression checks added; final Windows verification pending. Production unchanged.

## ASTAT BLACK OPS — Custody response binding

Report generation checks that custody responses identify the requested material and contain unique fields, a verification flag and an events array. Smoke tests cover mismatched IDs and duplicate fields. CI verification pending. Production unchanged.

## ASTAT BLACK OPS — Arsenal input guidance

Russian input guides now cover text transformations, hashes, local format checks and network security scope fields. Network guides show both required lines. Smoke coverage added; final CI pending. Production unchanged.

## ASTAT BLACK OPS — Transfer report pages

Report transfer history rejects invalid or repeated destination IDs before accepting a page. Smoke tests check atomic rejection of overlapping pages. CI verification pending. Production unchanged.

История передач в Desktop использует ту же проверку страниц, что и отчёт. При повторном или некорректном ID загрузка останавливается.

## ASTAT BLACK OPS — Java template correction

The Java code template now uses a valid public class declaration. Smoke coverage checks the declaration. CI verification pending. Production unchanged.

## ASTAT BLACK OPS — NEMESIS handoff

Added a local Markdown handoff preview and export with the serialized plan hash and manual review. Regression checks added. Production unchanged.

## ASTAT BLACK OPS — Arsenal recipe export

Structured recipe exports now include step identifiers and input/output lengths. Regression checks added. Production unchanged.

## ASTAT BLACK OPS — Operation status concurrency

Operation status changes require the current update timestamp, checked under the operation row lock. Stale requests receive a conflict. PostgreSQL regression coverage added.

Operation version timestamps now advance monotonically by at least one microsecond under the row lock. The integration suite checks advancement.

## ASTAT BLACK OPS - Operation listing

Operation listings support a timestamp and ID cursor. Desktop loads successive pages and rejects duplicate entries. Production unchanged.

## ASTAT BLACK OPS - Desktop operation navigation

Desktop displays ten operations per page and preserves the selected operation when opening a linked record.

HYDRA graph layout now follows directed dependencies, with separate positions for independent steps. Desktop build succeeded. Full CI verification pending.

NEMESIS review results now include timing relative to the scheduled deadline in handoffs and comparisons.

SPECTRE comparison lists the reasons for incomplete observations in the interface and exported report.

Workflow task pages validate identifiers atomically and flag capped results for incomplete analysis.

Local forensic timeline review now identifies duplicates, conflicting descriptions and gaps without inferring missing activity.

Forensic timeline review exports aggregate findings bound to a serialized timeline hash, without source notes.

Credential Security Lab supports local export of manual control self-assessments without credentials.

Лаборатория хранения учётных данных экспортирует структурные замечания без идентификаторов и солей. Проверка не подтверждает безопасность KDF.

Проверка статусов материалов обрабатывает разделы отчёта отдельно. Добавлен тест трёх длинных разделов.

Размещение материалов Tactical AI сохраняет целые Unicode-символы при сокращении полей. Добавлена проверка границы сокращения.

Предупреждения о материалах также проверяют отдельные разделы длинного отчёта. Добавлен регрессионный тест.

CSV временной шкалы сохраняет исходный текст при повторном импорте и защищает ячейки от формул. Старый заголовок CSV поддерживается. Экспорт проверяет лимит размера.

Повторный TCP SYN с тем же номером сохраняет уже полученный префикс. Новый начальный номер сбрасывает состояние.

Потоки комнат повторно проверяют сессию, членство и разрешение одним запросом. Добавлена проверка закрытия потока при истечении сессии.

Защищённые запросы BLACK OPS удерживают блокировку действующей сессии до завершения ответа. Интеграционный тест проверяет порядок отзыва сессии и последующий отказ.

SPECTRE рассчитывает скорость по временным границам пакетов сводки после фильтрации. При отсутствии временных меток скорость не выводится. Добавлены проверки PCAP и PCAP-NG.

SPECTRE оценивает точные коды ответов DNS и HTTP. Экспорт различает число групп наблюдений и число пакетов в них. Проверены случаи совпадения имени домена с кодом ошибки.

Повторная сверка Digital Forensics отдельно показывает выбранные файлы, отсутствующие в отчёте. Такие файлы не читаются. Добавлена проверка недопустимых имён.

Повторная сверка Digital Forensics экспортирует неподписанные статусы с SHA-256 исходного отчёта. Происхождение отчёта остаётся непроверенным.

Отчёт повторной сверки содержит записанный и вычисленный SHA-256 и размер прочитанного файла, когда чтение успешно. Экспорт проверяет согласованность статуса и хешей.

Digital Forensics открывает отчёт повторной сверки со строгой проверкой структуры и позволяет сверить SHA-256 исходного отчёта. Совпадение хеша не подтверждает подлинность.
# Проверка согласованности отчётов

При импорте и экспорте повторной сверки проверять соответствие статусов и полей хешей. Происхождение отчёта требует независимой проверки.

Для решений Black Vault о хранении сохранять и возвращать строго возрастающую версию, чтобы устаревшие изменения отклонялись.

При конфликте версии показывать пользователю необходимость повторно открыть план и проверить актуальное решение.

Проверять идентификаторы и продвижение страниц списков пересмотра Black Vault перед отображением.

При сравнении экспортов цепочки хранения проверять согласованность метаданных операции отдельно от хешей событий.

Проверять непрерывность нумерации страниц истории отчёта перед отображением.

Проверять уникальность идентификаторов наблюдений SHADOW по типу и ID при загрузке истории.

При оценке вывода ключей Black Vault учитывать активный ключ, текущие файлы и ссылки в исторической сводке. Проверять восстановление независимо.

Загружать историю SHADOW по составному курсору времени, ID и типа при проверке и сравнении.


## SHADOW — серверное расписание DNS

Добавлены расписания с ограниченным сроком согласия, проверкой доступа при выполнении и остановкой из Desktop. Сервер и Desktop собраны локально. Проверки PostgreSQL включены в интеграционный сценарий; публикация production не выполнялась.

SHADOW: серверное расписание поддерживает DNS и CT с отдельным согласием, проверкой доступа и остановкой из Desktop.

## CERBERUS — сравнение наблюдений

Сравнение локальных журналов реализовано. Показываются изменения количества событий, длительность и отметки завершения. Подлинность требует независимой проверки.

## Digital Forensics — интервал проверки

При проверке и экспорте шкалы пользователь задаёт минимальный интервал от 1 до 10080 минут. Desktop собран успешно.

## Digital Forensics — сравнение повторных сверок

Desktop сравнивает два отчёта сверки одного исходного отчёта по статусу и наблюдаемому содержимому.

## NEMESIS — изменение ручной проверки

При редактировании результата или пояснения сохранённая отметка сбрасывается до повторной записи.

## SPECTRE — проверка всплесков

Порог числа пакетов и множитель медианы задаются пользователем. Доступен экспорт результатов с хешем захвата.

## Vulnerability Hunter — точность CPE

Поиск отклоняет шаблоны и процентные коды в производителе, продукте и версии.

## BLACK OPS — повторная проверка ограничений

После блокировки строки аккаунта сервер повторно проверяет ограничения в новом запросе к БД.

## Безопасность — ограничение запросов

Исправлена проверка начала окна при нулевой отметке монотонных часов. Добавлена проверка границы окна с управляемыми часами.

## Operation Report — диагностика текста

Предварительная проверка показывает номера строк со скрытыми управляющими символами.

## Black Vault — ключи набора копий

Desktop сверяет ключи до 32 экспортированных сводок с текущей конфигурацией.

## Tool Engine — время шагов

Локальные цепочки измеряют длительность каждого преобразования.

## Tool Engine — время операции

Структурированные результаты содержат длительность выполнения.

## Arsenal — просмотр сохранённых результатов

Desktop открывает экспортированный JSON после проверки структуры и согласованности размеров. Файл остаётся локальным, операции не запускаются, подлинность не подтверждается.

## Portable Windows x64 — контрольная сборка

Для c33189a подготовлен и проверен локальный portable-архив. После следующих изменений требуется новая сборка перед выпуском.

Проверка импорта Arsenal включает обязательные поля и тест восстановления цепочки.

В просмотре сохранённой цепочки Arsenal доступны время и размеры шагов.

Встроенный YARA проверяется по SHA-256 перед каждым запуском.

Контрольный portable x64 для 9313ff3 собран и проверен локально.

Проверка portable включает контрольную сумму YARA и наличие лицензии.

Добавлены Windows-проверки YARA на синтетических файлах и отказ для файлов правил со ссылками.

Пакетная криминалистическая сверка отображает прогресс файлов и проверенных байтов.

Прогресс текущего файла отделён от завершённой сверки SHA-256.

Добавлен импорт списка эталонов для пакетной сверки SHA-256 по именам файлов.

Список эталонов можно сохранить после ручного ввода.

Экспорт списка эталонов использует те же ограничения, что импорт.

Публичные проверки сверяют описание мониторинга SHADOW с текущими возможностями.

Публичные проверки BLACK OPS включены в обязательный процесс Quality.

Проверки публичных контактов включены в Quality.

Проверен отдельный Release Startup после восстановления зависимостей. Полная локальная сборка не подтверждена.

Публичные проверки BLACK OPS проверяют код завершения каждого теста.
Сравнение списков эталонов SHA-256 поддерживает экспорт результатов и контрольных сумм нормализованного содержимого.
Повторная сверка отчёта сравнения эталонов проверяет результаты по двум исходным спискам.
Контрольный portable x64 для 4cfc079 собран и проверен локально. Для следующих изменений требуется новая сборка.

Публичная сводка BLACK OPS RU/EN уточнена с учётом комнат, зашифрованных вложений и локального YARA. Ограничения активных действий сохранены. Изменения сайта подготовлены в репозитории, production не развёртывался.
В шаблоне INTELLIGENCE → TRANSFER → REVIEW → BLACK OPS → FORENSICS → RESPONSE → REPORT этапы REVIEW, RESPONSE и REPORT требуют независимого одобрения.

Локальный JPEG EXIF Inspector сохраняет смещения времени и доли секунды при отображении метаданных.

SPECTRE отклоняет неизвестные типы канального уровня при разборе метаданных приложений. Core Release и отдельная проверка прошли.

SPECTRE проверяет соответствие версии IP типу канального уровня при извлечении метаданных приложений. Core Release собран.

SPECTRE ограничивает число интерфейсов PCAP-NG до 4096 на секцию. Core Release и отдельная проверка превышения лимита прошли.

SPECTRE разделяет TCP-префиксы PCAP-NG по секциям и интерфейсам. Состояние ограничено 16 интерфейсами на секцию, далее доступен разбор отдельных пакетов. Core Release и отдельная проверка изоляции прошли.

HYDRA отклоняет управляющие символы в названии и текстовых полях сценария. Core Release и отдельная проверка валидации прошли.

NEMESIS включает в передачу порядок рассмотрения, срочность, влияние и недостающие проверки. Проверка пакета принимает также прежний формат отчёта. Core Release и отдельная проверка пакета прошли.

Tactical AI отмечает повторные обязательные разделы ответа как структурную ошибку. Core Release и отдельная проверка отчёта прошли.

Тактические комнаты обнаруживают возможный пропуск истории после первого просмотра пустой комнаты. Проверка учитывает конец истории без прежнего ID. Core Release и отдельная проверка прошли.

Vulnerability Hunter различает изменение оценки и появление или потерю данных CVSS, EPSS и KEV между снимками. Core Release и отдельная проверка прошли.

Desktop Release для сравнения доступности оценок Vulnerability Hunter собран без ошибок и предупреждений.

Black Vault отклоняет повторно выбранный одинаковый экспорт сводки при оценке набора резервных копий. Core Release и отдельная проверка прошли. Совпадение содержимого не устанавливает происхождение копий.

Black Vault требует корректное время UTC в сводках набора резервных копий. Core Release и отдельная проверка прошли.

Black Vault различает одинаковые копии и конфликт содержимого для одного ID. Сравнение отчётов блокируется до разрешения конфликта. Infrastructure Release собран, полная проверка Smoke ожидает CI.

Black Vault отклоняет повторяющиеся поля в экспортах сводок и неверные типы полей резервной копии. Infrastructure Release собран без ошибок. Проверка Smoke добавлена.

Экспорт отчёта отмечает раздел недоступным при конфликте версии страницы, включая истёкший курсор задач.

Закрытие активной или приостановленной операции требует сохранённого итогового отчёта с совпадающим SHA-256. Черновики можно закрыть без отчёта. Server Release собран. Интеграционный сценарий проверяет отказ при повреждении отчёта, синтаксис проверен.

Desktop предупреждает о необходимости сохранить итоговый отчёт перед закрытием активной или приостановленной операции. Сервер повторно проверяет целостность при закрытии.

При закрытии операции сервер проверяет структуру итогового отчёта вместе с SHA-256. Server Release собран, синтаксис интеграционного сценария проверен.

Перед закрытием сервер повторно проверяет принадлежность ссылок отчёта операции и права доступа к их типам. Server Release собран. Добавлен интеграционный сценарий неизвестной ссылки.

Сравнение версий отчёта в Desktop показывает изменения только в окончаниях строк, даже если нормализованные строки совпадают. Core Release собран.

SHADOW отмечает даты CT без явного часового пояса как неизвестные. Core Release собран без ошибок, сценарий Smoke обновлён.

Проверка принадлежности ссылок отчёта вынесена в общий серверный компонент для сохранения и закрытия операции. Server Release собран без ошибок.

SPECTRE повторно вычисляет JSON сравнения по исходным сводкам и хешам. Smoke проверяет изменение отчёта и хешей. Core Release собран.

## ASTAT BLACK OPS — проверка JSON сравнения SPECTRE

Desktop позволяет выбрать сохранённый JSON и сверить его с двумя загруженными сводками и хешами захватов. Размер входного файла ограничен 256 КиБ.

## ASTAT BLACK OPS — проверка оценки SPECTRE

Desktop сверяет сохранённый JSON оценки с текущей сводкой и SHA-256. Проверка повторно вычисляет категории и ограничения, отклоняет повторяющиеся поля и изменённые значения.

## ASTAT BLACK OPS — ограниченное чтение JSON SPECTRE

Проверка оценки и сравнения использует общий читатель UTF-8 с пределом 256 КиБ и поддержкой отмены. Добавлены проверки размера и кодировки.

Читатель JSON также принимает необязательную метку UTF-8 BOM; добавлена проверка этого формата.

## ASTAT BLACK OPS — экспорт серии SHADOW

Завершённую серию DNS или CT можно сохранить в JSON с целевым доменом, типом, временем и хешами снимков. Экспорт не удостоверяет происхождение снимков.

Экспорт серии SHADOW перечитывается после сохранения и сверяется с целью и исходными квитанциями.

## ASTAT BLACK OPS — проверка экспорта CERBERUS

Сохранённая сводка повторно сверяется с импортированными наблюдениями. Проверка не удостоверяет происхождение журнала.

## ASTAT BLACK OPS — скорость наблюдений CERBERUS

Сравнение журналов показывает число событий процессов, файлов и реестра в минуту для завершённых наблюдений с ненулевой длительностью.

## ASTAT BLACK OPS — ограничение чтения отчёта Tactical AI

Проверка сохранённого отчёта Tactical AI читает UTF-8 поток с фактическим пределом 4 000 000 байт. Общий читатель поддерживает отдельный ограниченный размер для каждого формата.

## ASTAT BLACK OPS — сохранение Tactical AI

После экспорта Desktop перечитывает отчёт Tactical AI и проверяет его согласованность. Подлинность источника остаётся предметом ручной проверки.

## ASTAT BLACK OPS — завершение проверок сборки

Проверки GitHub для разных коммитов больше не отменяют друг друга. Группы запусков разделены по SHA коммита.

## ASTAT BLACK OPS — проверка криминалистической сводки

Desktop перечитывает экспорт проверки временной шкалы и сверяет его с исходными записями и порогом пробела.

## ASTAT BLACK OPS — повторная сверка целостности

Отчёт повторной сверки проверяется после сохранения. Импорт проверяет все поля по каноническому экспорту.

## ASTAT BLACK OPS — обязательные поля цепочки хранения

Black Vault отклоняет пустые цепочки, отсутствующие идентификаторы, время и некорректные хеши событий.

## ASTAT BLACK OPS — проверка экспортированной цепочки

Локальная проверка экспорта отклоняет события без автора, времени, действия или поля описания даже при совпадающем хеше.

## ASTAT BLACK OPS — проверка текста процессов

Пользовательские процессы отклоняют скрытые форматирующие символы и некорректный UTF-16 в названиях и описаниях. Многострочные описания сохраняются.

## ASTAT BLACK OPS — исправления проверок сборки

Исправлено пересечение имён переменных Desktop и создание первого события цепочки хранения. Сервер разрешает пустую историю только при записи submitted.

## ASTAT BLACK OPS — адреса HTTP в SPECTRE

Локальный разбор Host проверяет метки домена, порт и скобки IPv6. TLS SNI не принимает порт.

## ASTAT BLACK OPS — настройка расписания SHADOW

Desktop позволяет выбрать интервал 15–1440 минут и срок 1–720 часов для DNS и CT. Диалог показывает поставщика, цель и частоту перед подтверждением.

## ASTAT BLACK OPS — состояние расписаний SHADOW

Список расписаний показывает интервал, срок окончания, следующее время проверки и число ошибок.

## ASTAT BLACK OPS - SHADOW receipt validation

SHADOW rejects unsupported target types and default observation timestamps. Regression checks added.

## SHADOW CT integrity validation

CT hash verification rejects missing inputs, invalid digests, oversized records and malformed names. Regression checks added.

## NEMESIS portable handoff

Reports use consistent line endings. Package verification supports legacy Windows line endings after checking original hashes.

## NEMESIS package timestamp

Package verification requires an explicit time zone for the handoff timestamp. Regression added.

## NEMESIS legacy plan portability

Canonical plan exports use LF. Legacy report verification uses the original verified plan bytes for its digest across platforms.

## NEMESIS saved package verification

Desktop reopens saved handoff packages, verifies their integrity and compares the recovered plan with the exported plan.

## NEMESIS verified plan export

Desktop can export a verified handoff plan to a local JSON file and reread it for comparison. Loading still clears manual approvals.

## NEMESIS import confirmation reset

Imported plans clear manual authorization, recovery confirmation, decision and review through a shared validation step. Regression added.

## NEMESIS comparison export

Desktop exports a local Markdown comparison with source plan hashes and rereads the saved file.

## BLACK OPS Desktop palette

The BLACK OPS workspace header and cards now use the specified black, crimson, dark red and orange palette. Other workspace cards retain their existing styling. Visual verification remains pending.

## Black Vault restore receipt validation

Restore receipt matching rejects missing hashes, invalid sizes and nonnumeric byte counts. Regression added.

## Operation report local export

Desktop rereads locally exported operation reports and verifies their SHA-256 against the generated text.

## Report integrity input validation

Report hash verification rejects invalid Unicode and missing streams and observes cancellation before reads.

## Report comparison validation

Comparison verification rejects missing JSON and non-string timestamps before parsing values.

## Report comparison line endings

Comparison exports distinguish line-ending-only changes and verify the flag against source versions. Legacy exports remain readable.

Report comparison API now includes the line-ending-only flag, verified by Desktop. Server and core release builds passed; full CI remains required.

Forensic recheck exports and imports reject a “differs” status when the observed and recorded hashes are identical. Regression added.

SPECTRE Desktop can verify exported burst reviews against the selected capture, its SHA-256 and the supplied thresholds. Verification recomputes results. Regression added.

Desktop now verifies dependency and independent-review receipts for all nine registered workflow templates, including expected task counts. Core release build passed.

Workflow creation accepts an optional request ID. The server stores the receipt with the tasks in one transaction and returns it on a matching retry. Desktop retries a lost HTTP response once with the same ID. Conflicting reuse is rejected. Integration regression added.

Workflow creation also retries an HTTP client timeout once with the same request ID, provided the caller has not cancelled. Added a simulated timeout regression. Infrastructure release build passed.

Workflow creation retries gateway 502/503/504 responses once using the same request ID. Added a simulated gateway regression. Infrastructure release build passed.

NEMESIS package stream verification now rejects invalid UTF-8 consistently and checks cancellation before verification. Added regression cases. Core release build passed.

## ASTAT BLACK OPS — экспорт метаданных изображений

Arsenal формирует структурированный JSON для локального анализа JPEG и PNG. Отчёт содержит SHA-256, размеры и сведения о структуре PNG. Исходный файл и его имя не включаются в JSON. Выбранные поля EXIF могут содержать личные сведения. Внешний ExifTool не интегрирован.

JPEG JSON дополнен отдельными полями выбранных EXIF-тегов и признаком наличия GPS без координат. Имя исходного файла исключено. Добавлена регрессия.

PNG JSON включает ключи текстовых блоков и их смещения. Проверяется формат ключа, содержимое и сжатые данные не распаковываются. Добавлены регрессии.

Desktop сверяет JSON метаданных с повторным анализом выбранного изображения. Проверяются все поля, включая SHA-256. Проверка не подтверждает происхождение отчёта.

Добавлено локальное сравнение двух изображений по SHA-256 и выбранным метаданным с экспортом JSON. Сравнение пикселей не выполняется.

Экспорт сравнения изображений можно проверить по двум исходным файлам в исходном порядке. Проверка повторяет анализ и сверяет все поля JSON.

Сравнение изображений учитывает глубину и тип цвета PNG, завершающий блок, дополнительные байты, отдельные текстовые ключи и предупреждения структуры.

Публичные описания Digital Forensics RU/EN уточнены с учётом экспорта, сравнения и проверки метаданных изображений. Проверка публичных страниц прошла.

Сводку анализа изображения можно отправить в активную операцию BLACK OPS после подтверждения. Передаются формат, размер, SHA-256, размеры и число предупреждений. Исходный файл, имя, EXIF и текстовые ключи исключены. Материал отмечается как гипотеза и проходит серверную проверку прав.

EXIF-время нормализуется с учётом явного смещения и долей секунды. Без смещения UTC не вычисляется. Некорректные значения отмечаются в отчёте; сравнение изображений учитывает результат.

Редактор цепочек импортирует и экспортирует ограниченный набор JSON-рецептов CyberChef: JSON Minify, To Lower case и To Upper case с областью All. Неподдерживаемые операции отклоняются. Движок CyberChef не поставляется.

Обмен рецептами CyberChef дополнен стандартным To Base64 с алфавитом RFC 4648. Прочие алфавиты не принимаются.

Обмен рецептами CyberChef поддерживает From Base64 с явными строгими параметрами. Локальный результат ограничен текстом UTF-8. Режим удаления символов и другие алфавиты не принимаются.

Хронология EXIF экспортируется в формат локальной ленты событий. Включаются только корректные даты с явным смещением и SHA-256 изображения. Достоверность метаданных требует проверки.

NEMESIS готовит для просмотра и сохранения правило исходящей блокировки одного IP в Windows Firewall с отдельным режимом удаления. Приложение не запускает скрипт. Применение требует решения администратора.

Откат NEMESIS сверяет направление, действие и адрес правила перед удалением. При изменении настроек требуется ручная проверка.

Откат NEMESIS принимает одиночный IP и эквивалентную запись с префиксом /32 или /128. Проверены сценарии удаления и отказа при изменении адреса на имитации команд Firewall.

Импортированные ZIP инструментов получают SHA-256. Перед просмотром и распаковкой проверяется сохранённый хеш. Старые пакеты без хеша требуется импортировать заново. Хеш не подтверждает происхождение пакета.

Сравнение резервных копий Black Vault отмечает отсутствие как неопределённое, если часть текущих архивов не открылась. Успешная проверка не подтверждает авторство копии.


Новые архивы расследований содержат SHA-256 базы. При восстановлении изменённая база отклоняется до открытия. Старые архивы версии 1 остаются совместимыми без этой проверки. Хеш не подтверждает авторство.


Desktop предварительно проверяет выбранный архив расследований и запрашивает подтверждение перед импортом. Для старой базы без манифеста показывает ограничение проверки. Совпадающие записи сохраняются.


Проверка и экспорт архива открывают снимок базы только для чтения. Попытки записи отклоняются SQLite.


Проверка старых архивов SQLite версии 1 читает записи с исходными полями и значениями по умолчанию без миграции базы.


Предварительная проверка архива выполняет SQLite integrity_check на снимке только для чтения до чтения записей. Повреждённая база отклоняется.


Экспорт также проверяет целостность SQLite до формирования архива.


Проверка целостности архива учитывает отмену. Отменённая до запуска проверка не открывает базу.


Предварительная проверка показывает число заметок, кейсов и доказательств, а также наличие SHA-256 базы. Сводка доступна перед импортом.


Desktop импортирует локальный UTF-8 TSV с выбранными полями TShark и показывает сводку протоколов и времени. Предел 16 МБ и 100 000 строк. TShark не поставляется и не запускается. Ожидаемые столбцы без заголовка в порядке frame.time_epoch, ip.src, ip.dst, ipv6.src, ipv6.dst, _ws.col.Protocol. Происхождение экспорта не проверяется.


Импорт TShark учитывает семейства IP и названия протоколов с пробелами. Добавлены инструкции подготовки TSV RU/EN.


Импорт TShark принимает UTF-8 с BOM и без него, отклоняет некорректную кодировку. Desktop показывает SHA-256 исходного TSV.


Сводка импорта TShark экспортируется в локальный JSON с SHA-256 TSV, временем и количеством протоколов. Адреса и содержимое пакетов не включаются.


Сводку TShark можно сохранить как локальную заметку расследования с хешем TSV. Адреса и пакеты не включаются.


Desktop сравнивает счётчики протоколов двух TSV TShark в текущем сеансе. Эталон можно сбросить. Различия не подтверждают происхождение или полноту захвата.


Сравнение TShark показывает SHA-256 обоих исходных TSV.


Сравнение TShark экспортируется в JSON с обоими SHA-256, количеством строк и изменениями протоколов.


Экспорт сравнения TShark можно проверить по двум текущим сводкам и хешам TSV. Проверка не удостоверяет авторство.


Каталог интеграций Arsenal содержит сведения о 12 инструментах, состоянии подключения и проверке лицензий. Каталог не запускает сторонние инструменты. Desktop Release собран без ошибок.

Каталог Arsenal открывает официальные источники через ссылки. Desktop Release собран без ошибок.

Поиск каталога Arsenal фильтрует инструменты по названию, состоянию и сведениям о лицензии. Desktop Release собран без ошибок.

Сравнение изображений можно сохранить в локальное расследование. Заметка содержит только два SHA-256 и число изменений без значений EXIF. Desktop Release собран без ошибок.

Проверка сравнения TShark отклоняет повторяющиеся JSON-поля и ограничивает глубину. Core Release собран без ошибок.

TCP-аудит и просмотр баннеров используют общую проверку одного адреса и списка явных портов. Неканонические IPv4 и ошибочные порты отклоняются. Core и Desktop Release собраны без ошибок.

Проверка точного совпадения области вынесена в общий серверный компонент для разведки и IOC. Тесты проверяют отсутствие неявного разрешения поддоменов и регистрозависимые значения. Server Release и ServerChecks прошли. Исправлены устаревшие тестовые ожидания квитанций и доступности источников.

SQL-проверки области используют те же разделители строк и списков, что и серверная проверка IOC. ServerChecks завершились успешно.

Интеграционный тест передаёт записи области на отдельных строках, включая отпечаток локальной папки. Синтаксис тестового сценария проверен.


Исправлены обнаруженные проверками GitHub синтаксис теста TShark и параметр проверки области при добавлении актива. Повторная проверка сборки и PostgreSQL требуется.


Повторная проверка PostgreSQL выявила ошибку предыдущего исправления: область при вставке передаётся параметром 6. Привязка исправлена, проверка GitHub повторяется.


Интеграционный тест сохраняет многострочную область в hex и восстанавливает без потери переводов строк после проверки расписаний.


Для большого тестового проекта Smoke отключена оптимизация компилятора, чтобы сократить время сборки. Рабочие проекты сохраняют настройки Release.


Проверки квитанций SHADOW и ключей Vault выделены в отдельный тестовый метод для снижения нагрузки на компилятор.


Локальные проверки терминала, YARA и CERBERUS вынесены в отдельный метод тестового проекта.


Проверки локального хранилища выделены в отдельный тестовый метод без изменения сценариев.


Начальный набор проверок Core и Vault выделен в отдельный метод для уменьшения размера верхнеуровневого тестового кода.


Исправлены конфликт имени переменной и передача пути YARA после разделения тестовых методов. Повторная сборка ожидается.


Проверка порядка чтения EXIF привязана к вызову после ограничения размера, поскольку раньше в методе появились другие ограниченные чтения.


Два диалога EXIF теперь явно используют тёмную тему согласно проверке интерфейса.


Три элемента Desktop получили явные тёмные цвета, включая поле просмотра скрипта и фильтр Arsenal.


Фон BLACK OPS использует именованный цвет общей палитры Desktop.


Публичные страницы RU/EN уточняют независимую проверку Target Matrix с правом ReviewMatrix. Проверка публичного источника прошла.


Уточнены публичные описания управления участниками и назначения руководителя. Проверки маршрутов приведены к действующей проверке области. Все локальные проверки сайта прошли.


Target Matrix: добавлены доступные названия выбора начального и конечного узлов и объявление результата поиска для экранного диктора. Полная проверка доступности остаётся открытой.


Поиск пути Target Matrix использует множество идентификаторов для проверки концов связей при построении графа.


Добавлено локальное сравнение двух JSON временных шкал с учётом повторов. Исходные заметки не изменяются. Smoke прошёл.


Сравнение временных шкал показывает контекст изменившихся записей и их время в UTC.


Сравнение временных шкал экспортирует проверяемую сводку без текста заметок с SHA-256 обеих сериализаций. Сводка не подписана.


Перед сохранением отчёта Desktop показывает рекомендации по отсутствующим или пустым разделам Markdown. Проверка структуры не подтверждает достоверность выводов.


Проверка структуры отчёта учитывает незаполненные шаблонные поля и пропускает заголовки внутри блоков кода.


Сохранённое сравнение планов NEMESIS проверяется повторным построением из обоих исходных планов.


Проверка структуры отчёта пропускает также подзаголовки без пробела после решёток.


Проверка отчёта исключает вложенные заголовки любой глубины из подсчёта содержимого.


Отчёт восстановления Black Vault отклоняет пути в именах архивов, чтобы не раскрывать локальные каталоги.


Проверка резервных копий Black Vault отклоняет имена с путями и недопустимые потоки до расшифрования.


Проверка инвентаря ключей Black Vault отклоняет повторяющиеся поля JSON.

## ASTAT BLACK OPS — время сводок Black Vault

Сохранённые сводки ключей Black Vault требуют время UTC. Сравнение отклоняет обратный порядок снимков. Проверки Smoke прошли.


## ASTAT BLACK OPS — завершение расписания SHADOW

SHADOW различает завершённое расписание, остановку и ошибку поставщика при отсутствии следующего запуска. ServerChecks прошли.

## ASTAT BLACK OPS — состояние SHADOW в Desktop

Desktop показывает завершённое расписание SHADOW отдельно от остановленного и отображает ошибку поставщика.

## ASTAT BLACK OPS — повторная проверка SHADOW

Фоновый SHADOW повторно проверяет ограничения аккаунта после получения блокировок PostgreSQL перед сохранением результата.

## ASTAT BLACK OPS — проверка блокировки SHADOW

Добавлен PostgreSQL-сценарий блокировки участника во время ожидания фонового SHADOW. Сценарий проверяет остановку расписания без записи наблюдения.

## ASTAT BLACK OPS — точное время пересмотра

Desktop сохраняет точное время пересмотра Black Vault при изменении причины или удержания без смены даты. Добавлены проверки часового пояса. ServerChecks и Desktop Release прошли.

## ASTAT BLACK OPS — страницы Target Matrix

Target Matrix загружает до 50 страниц сущностей и связей с проверкой повторов. Поиск пути использует загруженные записи за пределами визуального графа. Список подробностей ограничен для отзывчивости. ServerChecks и Desktop Release прошли.

## ASTAT BLACK OPS — поиск узлов матрицы

Выбор узлов пути Target Matrix поддерживает поиск по названию и типу. Выбранные узлы сохраняются при изменении фильтра. Desktop Release собран.

## ASTAT BLACK OPS — отклонённые сущности

Поиск пути Target Matrix исключает отклонённые сущности в обоих режимах. Desktop Release собран.

## ASTAT BLACK OPS — поиск узлов связи

Редактор связей Target Matrix фильтрует сущности по названию и типу, показывает до 200 совпадений и сохраняет выбранные узлы. Desktop Release собран.


## ASTAT BLACK OPS — экспорт пути матрицы

Найденный путь Target Matrix экспортируется в локальный JSON с классификацией, источниками узлов и SHA-256 данных пути. Хеш не удостоверяет происхождение. Desktop Release собран.


## ASTAT BLACK OPS — проверка экспорта матрицы

Экспорт пути проверяется повторным построением по выбранным данным, включая операцию, классификацию и источники. Проверка не удостоверяет происхождение. Desktop Release собран.


## ASTAT BLACK OPS — источники фактов матрицы

Сервер и Desktop требуют ссылку или обозначение источника для новых фактов Target Matrix. Источник требует независимой проверки. Добавлена проверка API.


## ASTAT BLACK OPS — проверка старых фактов

Независимое принятие факта Target Matrix требует заполненного источника, включая старые записи. Добавлен интеграционный сценарий. Server Release собран.


## ASTAT BLACK OPS — контекст проверки пути

Экспорт пути Target Matrix включает пояснения связей и причины независимой проверки. Проверка экспорта учитывает эти поля.


## ASTAT BLACK OPS — поиск по подтверждённым источникам

Строгий поиск пути исключает принятые факты без источника, включая старые записи. Экспорт сохраняет выбранный результат на время диалога сохранения. Desktop Release собран.



## Проверка фактов связей

Сервер проверяет классификацию, независимое принятие и наличие источника у обоих узлов перед принятием связи как факта.


## Проверка строгого экспорта

Правила поиска и экспорта требуют источники принятых фактов. Добавлена проверка в тесты.
## Проверка материалов при закрытии операции

Итоговый отчёт при закрытии операции должен ссылаться на независимо принятые материалы. Черновики допускают ссылки на материалы в ожидании проверки.
## Независимость проверки при передаче

Передача материала требует принятия другим участником, включая проверку старых записей.
## Проверка цепочки хранения итоговых материалов

Перед закрытием операции проверяется целостность цепочки хранения материалов итогового отчёта.
## Проверка ссылок в комнатах

При отправке сообщения ссылка на материал требует независимого принятия материала.
## Выбор материалов комнаты

Desktop загружает страницы материалов для выбора ссылки в сообщении и сообщает о пределе загрузки.

## Проверка порядка материалов

Экспорт отчёта и выбор материалов комнаты проверяют порядок времени и ID на границах страниц. Локальные smoke-тесты прошли для коммита 6bba8de.

## Portable 6bba8de

Локальные smoke-тесты и сборка portable Windows x64 прошли. Архив E:\AstatRadon-Verify-6bba8de\artifacts\portable-ci\AstatRadon-0.5.0-win-x64.zip, SHA-256 6ABA3C7FC8902DF4FCA6C22A60EEAA4A1EC820DD8317A726F93BD6204F461F75. Проверены структура и отсутствие закрытых файлов. GitHub Windows, PostgreSQL и portable проверки прошли. Production не изменялся.

## ASTAT BLACK OPS — материалы актива

Просмотр материалов актива проверяет принадлежность каждой записи выбранному активу и порядок страниц, ограничивает загрузку 5000 записями. Desktop Release и smoke-тесты прошли.

## ASTAT BLACK OPS — история ревизий поверхности

История ревизий актива загружается по ID до 5000 записей. Сервер проверяет членство и право ReadSurface, Desktop проверяет порядок. Добавлены проверки курсора API. Server и Desktop Release собраны.

## ASTAT BLACK OPS — проверка страниц ревизий

Desktop проверяет строго возрастающие ID ревизий поверхности. Smoke-тесты и Desktop Release прошли. Исправлена проверка пустой страницы в интеграционном скрипте.

## ASTAT BLACK OPS — источники фактов поверхности

Создание и исправление факта Surface Analyzer требуют источника минимум из трёх символов. Проверка выполняется сервером и Desktop. Добавлены API-проверки. Server и Desktop Release собраны.

## ASTAT BLACK OPS — очередь пересмотра

Desktop проверяет порядок сроков и идентификаторов на границах страниц очереди Black Vault.

## ASTAT BLACK OPS — стоимость bcrypt

Учебная проверка метаданных отмечает стоимость bcrypt вне диапазона 4–31. Smoke-тесты прошли.

## ASTAT BLACK OPS — смешанные схемы хранения

Учебная проверка метаданных отмечает использование разных схем и рекомендует проверить план миграции. Smoke-тесты прошли.


## ASTAT BLACK OPS — длина соли

Учебная проверка отмечает соли короче 128 бит для ручной проверки рекомендаций схемы.


## ASTAT BLACK OPS — ссылки при оценке гипотез

Экспорт Tactical Review требует выбранные ссылки без неизвестных ID для ручной отметки подтверждения. Desktop отключает недоступную отметку. Формальная проверка не подтверждает истинность гипотезы.


## ASTAT BLACK OPS — ссылки Tactical Review

Проверка отмечает неизвестные GUID независимо от версии UUID, включая устаревшие идентификаторы. Добавлен регрессионный тест.


## ASTAT BLACK OPS — квитанции процессов

Проверка квитанций создания процессов отклоняет повторяющиеся JSON-поля, включая вложенные. Добавлен регрессионный сценарий.


## ASTAT BLACK OPS — последовательность SHADOW

Сводка серии проверяет строгий порядок времени и соответствие типа изменения соседним хешам. Добавлены проверки несогласованных квитанций.


## ASTAT BLACK OPS — основания изменения доступа

Сервер отклоняет управляющие символы и переносы строк в причинах изменения роли и разрешений. Добавлена проверка серверного защитного условия.


## ASTAT BLACK OPS — статусы операций

Desktop и сервер используют общий перечень допустимых переходов статуса. Закрытые операции не имеют переходов. Проверки согласований и отчёта остаются на сервере.


## ASTAT BLACK OPS — условия переходов

Общие правила определяют необходимость итогового отчёта и согласования активации. Сервер и Desktop используют эти правила при закрытии операции.


## ASTAT BLACK OPS — блоки кода в отчёте

Проверка структуры отчёта учитывает длину ограждений Markdown и игнорирует содержимое блоков кода.


## ASTAT BLACK OPS — повторные разделы отчёта

Desktop предупреждает о повторяющихся заголовках обязательных разделов. Заголовки внутри блоков кода игнорируются.


## ASTAT BLACK OPS — повтор создания процесса

Desktop поддерживает повтор запроса пользовательского процесса с тем же идентификатором при потере ответа. Локальная сборка Desktop проверена. Проверка поведения при потере ответа в развёрнутой среде остаётся открытой.

## ASTAT BLACK OPS — ошибки ответа процесса

Расширена обработка ошибок ответа при создании пользовательского процесса. Повтор использует исходный идентификатор.

## ASTAT BLACK OPS — повтор готовых шаблонов

Desktop предлагает повтор запроса готового шаблона с исходным идентификатором при потере ответа. Локальная сборка Desktop и целевая проверка клиента выполнены.

## ASTAT BLACK OPS — содержимое подтверждения шаблона

Desktop проверяет наличие названия, описания и допустимого приоритета каждой задачи в ответе готового шаблона. Проверка не удостоверяет точный текст задач. Добавлены проверки неполных ответов.

## ASTAT BLACK OPS — точное подтверждение шаблонов

Сервер и Desktop используют общие определения девяти шаблонов. Клиент сверяет названия, описания и приоритеты с определением. Сборка сервера и целевые проверки всех шаблонов прошли.

## ASTAT BLACK OPS — отмена анализа PNG

Проверка структуры и CRC PNG принимает отмену во время обработки блоков. Общий анализ метаданных передаёт токен отмены. Сборка Core и целевой тест прошли.

## ASTAT BLACK OPS — текстовые метаданные PNG

Локальный анализ читает tEXt, zTXt и iTXt с ограничением размера распаковки и общего объёма текста. Desktop показывает сокращённое содержимое, сравнение учитывает изменения текста. Отправка сводки не включает текст. Сборка Desktop и целевые проверки прошли.

## ASTAT BLACK OPS — ограничения заголовков PNG

Чтение текстовых блоков ограничивает размер сжатого входа и полей заголовка iTXt. Добавлены проверки превышения лимитов. Сборка Core и целевые проверки прошли.

## ASTAT BLACK OPS — CRC текста PNG

Исправлена передача текста в итоговый отчёт изображения. CRC текстового блока отображается в Desktop и учитывается при сравнении. Целевая проверка прошла.

## ASTAT BLACK OPS — предупреждение при экспорте метаданных

Desktop запрашивает подтверждение перед экспортом отчёта с текстом PNG или полями EXIF. Отмена закрывает диалог без сохранения. Сборка Desktop прошла.

## ASTAT BLACK OPS — краткая сводка изображения

Desktop экспортирует отдельный JSON с форматом, размером, SHA-256, геометрией и счётчиками. Текст PNG и поля EXIF исключены. Хеш и размеры остаются в сводке. Сборка Desktop и целевая проверка прошли.

## ASTAT BLACK OPS — просмотр больших папок

Локальный терминал хранит не более 101 имени при сортировке списка. Целевая проверка подтвердила выдачу первых 100 имён. Обход папки по-прежнему читает все записи.

## ASTAT BLACK OPS — проверка цепочки

Редактор Desktop выполняет предварительный локальный прогон текущего ввода и показывает размеры входа и выхода каждого шага. Основной результат инструмента сохраняется до подтверждения запуска. Сборка Desktop прошла.

## ASTAT SPECTRE — безопасный экспорт CSV

Экспорт нейтрализует формулы в полях соединений после пробелов, управляющих символов и BOM. Сборка Core и целевая проверка прошли.

## ASTAT BLACK OPS — строки ошибочных ссылок

Предварительная проверка отчёта показывает до 50 номеров строк с некорректными ссылками. Текст ссылок в диагностике не выводится. Сборка Desktop и целевая проверка прошли.

## Black Vault — проверка скачивания

Desktop сверяет ID материала, размер, SHA-256 ответа и хеш из списка материала перед сохранением или созданием резервной копии. Буфер очищается после сохранения или отмены. Сборка Desktop и целевая проверка прошли.

## Black Vault — сверка копии перед восстановлением

Desktop сравнивает хеш копии с хешем выбранного материала перед отправкой на сервер. Если хеш материала отсутствует, сверка с записью недоступна. Локальное сохранение копии остаётся доступным. Сборка Desktop и целевая проверка прошли.

## BLACK OPS — основание передачи

Сервер и чтение метаданных передачи используют общую проверку причины. Скрытые символы форматирования и переносы строк отклоняются. Сборка Server и целевая проверка прошли.

## BLACK OPS — portable 7d6f4e6

Из чистой копии коммита 7d6f4e6 собран Windows x64 portable. Архив прошёл проверку структуры и отсутствия приватных файлов. ZIP: AstatRadon-0.5.0-win-x64.zip, 191247925 байт, SHA-256 6E55C4AD987BCBA337D1BC47590062900B11548BD17FC5202F985632BDD17330. Локальный путь E:\AstatRadon-Portable-Verify-7d6f4e6\artifacts\portable-ci. Полная smoke-проверка ещё не подтверждена.

## BLACK OPS — проверка сервера portable-снимка

ServerChecks для исходного коммита 7d6f4e6 завершился успешно. Полный Smoke не завершил компиляцию за время наблюдения и был остановлен. Проверка структуры portable прошла.

## BLACK OPS — публичная проверка и кандидат сайта

Read-only проверка сайта подтвердила доступность BLACK OPS и 25 карточек. Общая проверка сайта выявила 27 расхождений, включая HTTP 404 для ряда страниц и метаданные Status. Локальные проверки BLACK OPS RU/EN прошли. Проверенный кандидат из 6 файлов находится в E:\AstatRadon-BlackOps-Site-7d6f4e6. Развёртывание не выполнялось.

## BLACK OPS — результаты CI d2dbc3f

GitHub Actions Quality #2845 завершился успешно для Windows Release и PostgreSQL. Portable #1053 завершился успешно, артефакт доступен до 9 января 2027 года. Публичный CHANGELOG очищен от внутренних путей после обнаруженного сбоя проверки. Полный кандидат сайта остаётся недоступным до утверждения юридических страниц владельцем.

## SPECTRE — качество захвата

Экспорт оценки v2 содержит число обрезанных и неклассифицированных пакетов и отметку о неполных временных метках. Проверка сверяет эти поля с исходной сводкой.

## SPECTRE — сводка операции

Сводка SPECTRE указывает число неклассифицированных пакетов и полноту временных меток. Порядок протоколов при равных счётчиках стабилен.

## Operation Workflow — граф задач

Столбцы графа рассчитываются по зависимостям в Core. Задачи с неразрешёнными зависимостями отображаются в последнем столбце.

## Operation Workflow — фокус графа

При просмотре части графа столбцы сохраняют порядок зависимостей полного набора задач. Desktop успешно собран.

## Operation Workflow — идентификаторы квитанции

Сервер возвращает идентификаторы операции и запроса в квитанции создания процесса. Клиент проверяет оба идентификатора перед обработкой результата.

## Operation Workflow — повтор старых запросов

При повторе ранее сохранённой квитанции сервер добавляет идентификаторы операции и запроса из проверенного ключа записи. Это сохраняет совместимость с квитанциями предыдущей версии.

## BLACK OPS — основания статусов задач

Сервер отклоняет причины изменения статуса с управляющими символами и переносами строк. Это сохраняет читаемость журнала операций.

## BLACK OPS — версия стилей

Ссылки на таблицу стилей содержат часть SHA-256 файла. Проверки четырёх страниц сверяют версию с содержимым, чтобы браузер обновлял оформление каталога.

## Black Vault — подтверждение восстановления

Квитанция загрузки содержит ID операции и признак шифрования. Desktop проверяет операцию, материал, размер, SHA-256 и сведения о ключе перед подтверждением восстановления.

## Black Vault — проверка скачивания

Ответ скачивания содержит ID операции. Desktop проверяет его вместе с ID материала и контрольной суммой.

## Black Vault — причина смены ключа

Сервер проверяет однострочную причину смены ключа длиной до 800 символов и отклоняет скрытые управляющие символы.

## HYDRA — проверка сценариев

Импорт ограничен 16 КиБ UTF-8. Названия и вопросы сценария отклоняют скрытые символы форматирования.

## HYDRA — чтение пакета

Проверка пакета принимает UTF-8 с BOM, отклоняет повреждённую кодировку и учитывает отмену до чтения.

## HYDRA — экспорт сравнения пакетов

Desktop экспортирует сравнение проверенных пакетов в Markdown и сверяет сохранённый текст. Отпечатки относятся к канонически сериализованным пакетам. SHA-256 не удостоверяет автора.

## HYDRA — отпечатки исходных пакетов

Экспорт сравнения сохраняет отпечатки исходного текста пакетов с учётом пробелов. Desktop собран без ошибок.

## BLACK OPS — MFA текущего сеанса

Доступ требует отметки успешной MFA в текущем сеансе. Старые сеансы без отметки требуют повторного входа. Обновление токена сохраняет отметку. Миграция добавляет nullable-поле без доверия к старым сеансам.

## BLACK OPS — смена настройки MFA

Отметка сеанса должна быть не старше текущей привязки MFA. Проверка применяется к обычным запросам и потоку сообщений.

## BLACK OPS — проверка прав на зависимости

Запросы проверки запрета доступа передают версию задачи. В диагностике ошибки указан маршрут. Полная проверка PostgreSQL выполняется в GitHub Actions.

## BLACK OPS — интеграционная проверка MFA и закрытия операций

Прогон PostgreSQL для коммита 6478ed5 успешно проверил API, отзыв прав и сеансов, закрытие операций и доступ к закрытым каналам. Тестовые данные учитывают версии задач, структуру отчёта и время привязки MFA.

## Portable x64 — проверенный архив 6478ed5

Артефакт GitHub Actions скачан на E:\AstatRadon-0.5.0-6478ed5-win-x64.zip. SHA-256 A86B4E44CE0998E7BA7A0E638557FD167F5FB498AC113184990DA7C9E94D85F8 совпадает с файлом контрольной суммы. Архив открывается, содержит 1064 записи. Снимок предшествует последующим изменениям документации.

## NEMESIS — состояние повторной проверки

Desktop показывает записанный результат проверки и отклоняет дату результата в будущем при отображении состояния. Отметки остаются ручными. Добавлены проверки состояний и исправлено совпадение имён переменных в smoke-тестах. Desktop собран локально; полный smoke проверяется в CI.

## SPECTRE — проверка схемы оценки

Регрессионные проверки сверяют текущую схему v3 и отклоняют изменённое имя схемы. Проверка совместимости v2 сохраняется отдельно.

## История технических изменений из CHANGELOG

## HYDRA — публичное описание сравнения

RU/EN страницы и документация описывают экспорт сравнения и проверку исходных оценок. Проверки публичных страниц прошли.

## Portable Windows x64 — снимок 3450097

Чистый исходный снимок 3450097 собран на E:. Проверка структуры ZIP и отсутствия приватных файлов прошла. SHA-256 архива 847108FE9B775FE88EC2AFAA46BA1C70910C39C1BF354BA95739E3E2CDECE920. Локальный архив находится в E:\AstatRadon-Portable-source-3450097\artifacts\portable-ci. Снимок предшествует этой записи документации.

## HYDRA — экспорт сравнения

Сравнение оценок экспортируется в Markdown с отпечатками сценария и обеих оценок. Сохранённый файл сверяется с исходными данными.

## Operation Workflow — версии зависимостей

Добавление и удаление предпосылок проверяют версию задачи и обновляют её в той же транзакции. Desktop передаёт версию из загруженной задачи.

## Operation Workflow — обязательная версия задачи

Изменение статуса требует актуальную версию задачи. Клиент проверяет наличие версии перед отправкой запроса.

## Хронология — безопасный CSV

Экспорт хронологии отклоняет управляющие символы, скрытое форматирование и переносы строк в полях. Добавлены проверки недопустимых значений.

## BLACK OPS — исходный текст обоснования

Сервер проверяет управляющие символы и переносы строк в исходной причине до удаления пробелов. Добавлены проверки завершающих переносов и табуляции.

## Отчёты — разделители строк

Проверка структуры отчёта одинаково обрабатывает переносы Unicode и обычные переносы строк. Добавлен тест повторных заголовков.

## NEMESIS — просмотр проверенного пакета

Предпросмотр пакета показывает результат и срок повторной проверки плана перед экспортом.

## NEMESIS — сравнение повторных проверок

Сравнение отдельно показывает изменение времени, результата и пояснения повторной проверки. Добавлена проверка каждого поля.

## NEMESIS — проверка файла сравнения

Чтение экспортированного сравнения ограничено 1 000 000 байтами. Некорректный UTF-8 отклоняется. Добавлены проверки слишком большого и повреждённого потока.

## BLACK OPS — интеграционная проверка оснований

В изолированный API-тест добавлены запросы с короткими, многострочными и скрытыми управляющими символами в причинах проверки материалов и матрицы. Требуется тестовый PostgreSQL.

## BLACK OPS — основания независимой проверки

Сервер проверяет безопасный однострочный текст обоснования для материалов, сущностей и связей. Desktop применяет ту же проверку к материалам.

## Intelligence Transfer — время и основания

История проверяет UTC, порядок времени решения и передачи, а также корректность причин. Неполные записи отклоняются.

## Intelligence Transfer — проверка статуса передачи

Desktop проверяет идентификаторы, статус, время и обоснование решения перед показом истории передач. Неполные решения отклоняются.

## Operation Workflow — отсутствующие зависимости

Граф Desktop показывает ID отсутствующих предварительных задач и предупреждает о необходимости проверить полноту загрузки.

## Black Vault — квитанция операции

Квитанция сравнения v2 включает ID операции и проверяется по двум исходным экспортам. Старые квитанции v1 не подтверждают выбранную операцию.

## Black Vault — привязка сравнения к операции

Desktop требует совпадения ID выбранной операции в обоих экспортах цепочки хранения. Метаданные операции не входят в хеш события и сами по себе не подтверждают происхождение экспорта.

## Black Vault — проверка списка перед открытием файлов

Пакетная проверка отклоняет повторные и некорректные ID, а также списки свыше 10 000 записей до открытия файлов. Целевые проверки прошли.

## BLACK OPS — экспорт хронологии CSV

Хронология операции доступна в CSV с сортировкой по UTC, экранированием ячеек и проверкой контрольной суммы сохранённого файла. Экспорт ограничен 10 000 событиями.

## Отчёты — разделители Unicode

При экспорте полей отчёта Unicode next-line заменяется пробелом, сохраняя границу слов. Сборка Core и целевая проверка прошли.

## Ротация резервных копий — время

Ротация прекращается до проверки и удаления при дате последней копии в будущем. 12 тестов прошли.

## Ротация резервных копий — входные пути

Проверка и ротация отклоняют символические ссылки на каталог и ключ. 11 тестов прошли.

## Восстановление — интеграционные проверки

В CI добавлены сценарии отказа при символических ссылках на ключ и архив. Полный тест восстановления выполняется в PostgreSQL integration job.

## Восстановление — проверенная копия

Восстановление использует закрытый временный каталог для архива, контрольной суммы и ключа. Проверка и восстановление читают одну копию. Синтаксис Bash и 6 тестов прошли; полное восстановление требует PostgreSQL и age.

## Резервные копии — проверка входных файлов

Проверка резервной копии отклоняет отсутствующий ключ, символическую ссылку на ключ и некорректное имя архива до запуска расшифровки.

## BLACK OPS — матрица разрешений ссылок

ServerChecks проверяют разрешение каждого типа ссылки отчёта. Пустые и составные идентификаторы отклоняются.

## BLACK OPS — неизвестные типы ссылок

Сервер отклоняет ссылки отчёта с неизвестным типом или отсутствующим идентификатором до проверки разрешений. ServerChecks прошли.

## Portable Windows x64 — d3cac0d

Сборка и проверка структуры ZIP прошли. Архив: E:\AstatRadon-Portable-d3cac0d\artifacts\portable-ci\AstatRadon-0.5.0-win-x64.zip. SHA-256 9B285BCA94444A445F6FCB712E2DB01680FFA7F1879CA3490C05E64FBA18BF2B. Запуск на отдельной машине не проверялся.

## Portable — проверка ZIP

Проверка архива нормализует разделители Windows и ZIP. Проверены контрольные суммы файлов клиента и YARA на архиве b92e5ce.

## Portable — проверка структуры манифеста

Загрузчик проверяет тип компонента, SHA-256, уникальность и пути записей до проверки файлов.

# AstatRadon 0.5.0 — Platform Overhaul

## Portable — проверка путей запуска

Загрузчик отклоняет абсолютные пути, переходы между каталогами и управляющие символы в путях манифеста.


## Portable Windows x64 — локальная проверка

Из исходного коммита 281089c собран portable 0.5.0. Проверены структура архива, CRC и SHA-256 27F5734EF8F25DB27ED2B5CD57D332646DFB046143BB871495469EB275B8AF3F. Архив содержит 1064 записи. Запуск на отдельной машине и публикация выпуска не выполнялись.


## Black Vault — редактор срока хранения

Desktop проверяет дату и однострочную причину до закрытия диалога пересмотра.


## Black Vault — причины пересмотра хранения

Сервер отклоняет скрытые управляющие символы в причине изменения плана хранения.


## BLACK OPS — комментарии материалов

Сервер отклоняет скрытые управляющие символы в комментариях материалов.


## BLACK OPS — проверка редактора операций

Desktop проверяет поля создания и редактирования черновика перед отправкой. При ошибке диалог остаётся открытым для исправления.


## BLACK OPS — авторизация потоков

Удалён неиспользуемый метод проверки потока только по аккаунту. Проверка ServerChecks защищает привязку потокового доступа к сессии и операции.


## BLACK OPS — порядок согласований

История согласований использует тот же порядок при совпадении времени, что и проверка активации.


## BLACK OPS — повторная активация

При активации операции сервер помечает использованное согласование недействительным в той же транзакции. Для повторной активации после паузы требуется новое согласование.


## BLACK OPS — основания согласования

Сервер отклоняет скрытые управляющие символы в причинах согласования, решения и смены статуса.


## BLACK OPS — проверка текста операции

Создание и редактирование отклоняют скрытые управляющие символы. Описания допускают переносы строк, название и причина изменения остаются однострочными.


## CERBERUS — отмена импорта

Импорт проверяет отмену после окончания чтения и после вычисления контрольной суммы.

## CERBERUS — состояние наблюдения

При импорте Desktop показывает отменённый или неудачный запуск и отсутствие отметки завершения. Состояние определяется по записям предоставленного журнала.

## Локальные рецепты — отмена импорта

Импорт повторно проверяет отмену после чтения и разбора JSON. Отменённый импорт не возвращает рецепт.

## CyberChef — проверка входа

Импорт рецепта ограничен 8192 байтами UTF-8 и отклоняет скрытые управляющие символы.

## TShark — отмена импорта

Импорт TSV использует общий индикатор, отмену и двухминутный лимит операций Desktop. Отмена учитывается при чтении и анализе строк.

## Operation Report — итоговая проверка

При закрытии активной операции сервер проверяет наличие неповторяющихся заполненных разделов и ссылок в строках выводов. Проверка структуры не удостоверяет достоверность выводов.

## Operation Report — ссылки в выводах

API и просмотр версий показывают число строк выводов без синтаксически корректной ссылки. Кодовые блоки исключены, проверка ограничена 2000 строками и не подтверждает содержание выводов.

## Operation Report — проверка структуры на сервере

API возвращает отметки о пустых и повторяющихся разделах при сохранении и чтении версии. Проверка рекомендательная и не подтверждает достоверность выводов.

## SPECTRE — ограничения сборки TCP

Сводка и сравнение захватов отмечают ограничения сборки TCP-префиксов при достижении лимитов или конфликтующих сегментах. Для PCAP-NG отметка сохраняется между секциями.

## HYDRA — сравнение пакетов

Desktop сравнивает ручные оценки двух проверенных пакетов одного сценария. Разные сценарии отклоняются. Текущий сценарий остаётся без изменений.

## ASTAT BLACK OPS — поиск по подтверждённым источникам

Строгий поиск пути исключает принятые факты без источника, включая старые записи. Экспорт сохраняет выбранный результат на время диалога сохранения. Desktop Release собран.


## ASTAT BLACK OPS — контекст проверки пути

Экспорт пути Target Matrix включает пояснения связей и причины независимой проверки. Проверка экспорта учитывает эти поля.


## ASTAT BLACK OPS — проверка старых фактов

Независимое принятие факта Target Matrix требует заполненного источника, включая старые записи. Добавлен интеграционный сценарий. Server Release собран.


## ASTAT BLACK OPS — источники фактов матрицы

Сервер и Desktop требуют ссылку или обозначение источника для новых фактов Target Matrix. Источник требует независимой проверки. Добавлена проверка API.


## ASTAT BLACK OPS — проверка экспорта матрицы

Экспорт пути проверяется повторным построением по выбранным данным, включая операцию, классификацию и источники. Проверка не удостоверяет происхождение. Desktop Release собран.


## ASTAT BLACK OPS — экспорт пути матрицы

Найденный путь Target Matrix экспортируется в локальный JSON с классификацией, источниками узлов и SHA-256 данных пути. Хеш не удостоверяет происхождение. Desktop Release собран.


## ASTAT BLACK OPS — поиск узлов связи

Редактор связей Target Matrix фильтрует сущности по названию и типу, показывает до 200 совпадений и сохраняет выбранные узлы. Desktop Release собран.


## 2027-01-01 · Target Matrix

- Поиск пути исключает отклонённые сущности во всех режимах.


## 2026-12-29 · Arsenal

Предварительная проверка освобождает ресурсы JSON после разбора.


## 2026-12-29 · BLACK OPS и инфраструктура

- SPECTRE показывает поминутную активность с навигацией и доступными подписями.
- HYDRA проверяет размер, UTF-8, структуру JSON и отмену до чтения.
- NEMESIS проверяет отмену до чтения; Black Vault строго проверяет идентификаторы ключей.
- Шаблон проверки резервных копий работает без автоматического удаления.


## 2026-12-25 · BLACK OPS Intelligence Transfer

Добавлен просмотр исходящих передач и состояния независимой проверки.


## 2026-12-25 · BLACK OPS Reverse Engineering Lab

Добавлен разбор загрузочных сегментов ELF и расположения точки входа.


## 2026-12-25 · BLACK OPS Reverse Engineering Lab

Добавлен разбор загрузочных сегментов ELF и расположения точки входа.


## 2026-12-25 · BLACK OPS Reverse Engineering Lab

Отчёт показывает флаги чтения, записи и исполнения секций PE и доступные флаги ELF.


## 2026-12-25 · BLACK OPS Reverse Engineering Lab

Разбор PE показывает RVA точки входа и её принадлежность файловой или виртуальной части секции.


## 2026-12-25 · BLACK OPS file inspection

SHA-256 структурного анализа вычисляется по тому же снимку байтов, который получает анализатор.


## 2026-12-25 · BLACK OPS Reverse Engineering Lab

Добавлена энтропия секций ELF с ограничением объёма обработки.


## 2026-12-25 · BLACK OPS Reverse Engineering Lab

Добавлена энтропия Шеннона секций PE с общим пределом 32 МиБ обработанных данных.


## 2026-12-25 · BLACK OPS Reverse Engineering Lab

Разбор ELF отклоняет укороченные и неполные динамические записи до чтения полей.


## 2026-12-25 · BLACK OPS Operation Workflow

Руководитель операции может восстановить отменённую обычную задачу с обязательной причиной. Независимые проверки сохраняют отдельные ограничения.


## 2026-12-24 · BLACK OPS Target Matrix

Выбор узла подсвечивает соседние узлы и связи, показывает пояснения и источники узлов. Можно вернуть полный отображаемый граф.

## 2026-12-24 · BLACK OPS Operation Report

Отчёт операции теперь печатает стабильные ID материалов, задач, сущностей, активов, согласований и событий журнала, чтобы выводы могли ссылаться на исходные записи. Интерфейс и публичное описание уточняют, что ссылка сама по себе не подтверждает точность вывода.

## ASTAT BLACK OPS — ASTAT Terminal потоково ограничивает чтение · 2026-12-24

cat и SHA-256 теперь ограничивают фактически прочитанные байты: до 64 КиБ текста и до 100 МиБ для хеша. Превышение отклоняется во время чтения.


## ASTAT BLACK OPS — ASTAT Terminal повторно проверяет корень лаборатории · 2026-12-24

ASTAT Terminal перед каждой локальной командой перепроверяет, что выбранная корневая папка существует и не стала ссылкой. Если папка исчезла или стала ссылкой, команда отклоняется. Это снижает риск подмены корня после выбора, но не исключает все возможные локальные гонки файловой системы и не доказывает владение каталогом.
## ASTAT BLACK OPS — Tactical Review response structure check · 2026-12-23

Added a bounded local check for a manually pasted Tactical Review response. Users select the allowed record IDs; the check reports missing required sections and cited IDs outside that set. It does not assess factual accuracy, evidence quality, or send/store the response.

## ASTAT BLACK OPS — Tactical Review explicit material selection · 2026-12-23

Desktop now lets analysts choose up to 25 accepted records from the operation's bounded material list, shows the chosen count, and opens prompt preview only after selection. Copy remains a separate explicit action. Updated bilingual README and public site source to describe the actual flow. This does not add a model connector, network transmission, or answer import.

## ASTAT BLACK OPS — Tactical Review prompt foundation · 2026-12-23

Added a local prompt-preparation step for material review. Only independently accepted text records are included (maximum 25); attached files and unreviewed/rejected entries are excluded. The full prompt is shown before a user chooses to copy it. No model or network call occurs, and any external model response requires human verification. Automated analysis and answer import remain unimplemented. Release build, Desktop Smoke, ServerChecks, all 78 Website/site-tool regressions, and the legal-gate regression passed.

## ASTAT BLACK OPS — Black Vault custody log protection · 2026-12-23

Black Vault now rejects direct changes to existing custody events. The server continues to verify the event hash chain before adding new events or serving protected files, and reports chain failures without exposing the attachment.

## ASTAT BLACK OPS — Immutable operation audit · 2026-12-23

Added PostgreSQL triggers that reject direct UPDATE, DELETE, and TRUNCATE against BLACK OPS operation audit rows. Cascading cleanup with deletion of the owning operation remains supported. Full PostgreSQL API integration verifies all three rejection paths preserve the original authorized audit row. Protection applies to normal SQL writes under the application database role; database owners/superusers can still alter schema or disable triggers.

## ASTAT BLACK OPS — ASTAT Terminal PostgreSQL authorization integration · 2026-12-23

Добавлены и прошли в полном API-интеграционном наборе PostgreSQL проверки активного члена операции, `UseTools`, списка команд, fingerprint области и append-only аудита ASTAT Terminal. Проверяются отказы для shell-команды, malformed fingerprint, неучастника и пользователя без `UseTools`.

## ASTAT BLACK OPS — ASTAT SHADOW on-demand DNS snapshots · 2026-12-23

ASTAT SHADOW now stores explicitly confirmed, on-demand DNS snapshots for an exact in-scope domain, exposes scoped history and SHA-256 change detection, and notifies eligible operation members. Background monitoring and Certificate Transparency monitoring remain unimplemented.
## ASTAT BLACK OPS — Responsible incident handoff · 2026-12-23

Added a lead-only five-step, audited handoff preparation workflow with authority/recipient checks, evidence timeline and hashes, fact/hypothesis separation, data minimization, and independent review. It does not send or export materials. Updated RU/EN README, module catalog, and public Website source. PostgreSQL integration passed in GitHub Quality [#1460](https://github.com/AstatRadon/AstatRadon/actions/runs/51382405847).

## ASTAT BLACK OPS — Operation-linked YARA report · 2026-12-23

After a local YARA scan, users can explicitly choose an active operation and confirm submission of a bounded report as a hypothesis. The server enforces `SubmitMaterials` and records the material in operation audit; the sample and local filesystem path are not sent. The report includes sample/rules SHA-256, rules filename, result, and bounded rule output. Release solution build passed with 0 warnings/errors; ServerChecks, Desktop Smoke (220 checks), all 78 Website/site-tool regressions, public legal-gate verification, and diff checks passed. Portable x64 package verification passed. GitHub Quality #1456 and #1457 passed Windows Release/security/Smoke/legal/site regressions and PostgreSQL integration. The hosted site is unchanged.

## ASTAT BLACK OPS — Local YARA static scanning · 2026-12-23

Bundled the official YARA 4.6.0 Windows x64 scanner (upstream archive SHA-256 `5E7124F173ED442458429AC0F79A4DB2C024CC183C595737D477A7575D81E6DC`; BSD-3-Clause notice included). Arsenal scans one selected file with a standalone UTF-8 `.yar` or `.yara` source file; compiled rules and `include` are refused, the sample limit is 100 MiB, rule limit 1 MiB, engine timeout 15 seconds, process timeout 20 seconds, and at most 1,000 matched rules. The sample is not executed or sent externally. A match is only a rule result, not a malware verdict. Isolated analysis, curated rule updates, and operation-integrated YARA are still unimplemented.

YARA results also include SHA-256 for the sample and source rules; both files are held open read-only during scanning. The output remains a rule observation rather than a malware verdict.

## ASTAT BLACK OPS — Safe malware static-triage workflow · 2026-12-23

Added a lead-only five-step operation checklist for authority, sample provenance and SHA-256, passive inspection, cautious recording of detection context, and independent review. It does not execute or externally submit samples. YARA and the isolated analysis lab remain unintegrated.

## ASTAT BLACK OPS — SPECTRE transport-header validation · 2026-12-23

Локальная сводка теперь требует минимальный UDP-заголовок и допустимую длину датаграммы, а для TCP — полный заголовок с допустимым data offset. Повреждённые или обрезанные транспортные заголовки не учитываются как соединения; сетевой захват и сборка TCP-потоков не добавлялись.

## ASTAT BLACK OPS — scoped CISA KEV enrichment · 2026-12-23

Exact-CPE results now check returned CVE IDs against the cached CISA KEV catalog and show known-exploited status with bounded metadata. User consent names NVD, FIRST EPSS, and CISA; a missing KEV entry is not presented as safety. CISA failures leave NVD/EPSS results available.

## ASTAT BLACK OPS — scoped NVD and EPSS context · 2026-12-23

BLACK OPS exact-CPE vulnerability lookup now enriches up to 20 returned CVE IDs with FIRST EPSS probability and percentile. Consent names both public sources; EPSS is labeled prioritization context and remains separate from proof that an asset is vulnerable. EPSS failure does not hide the bounded NVD result.

## Administration Overhaul — Audit category filtering · 2026-12-23

Audit Center search now filters by event category in the Website Control Center. The server validates a bounded category key and applies it with bound SQL parameters before pagination. Added source-filter regression and API integration coverage.

## Administration Overhaul — Audit export completeness · 2026-12-23

The Admin Audit Center CSV now preserves event IDs and categories in exported records. Its description clarifies the current-page export scope; CSV quoting and spreadsheet-formula protection remain enabled.


## Administration Overhaul — Support/user-data permission separation · 2026-12-23

Added PostgreSQL API integration checks confirming that the support-only role can handle support tickets but cannot read confidential user details (`ManageUsers`) or read/create private user notes (`ManageAccounts`).

## Administration Overhaul — Equal-priority role assignment regression · 2026-12-23

Added a PostgreSQL API integration scenario proving that an administrator cannot change the role of an equal-priority administrator. The check verifies HTTP 403, unchanged target role, and no success audit entry.

## ASTAT SPECTRE — DNS over TCP · 2026-12-23

Добавлено чтение DNS length prefix для полного DNS-сообщения в одном TCP-пакете. Повторная сборка TCP-потоков по-прежнему не выполняется.

## ASTAT BLACK OPS — SPECTRE selected application metadata · 2026-12-23

Локальный анализ PCAP/PCAP-NG дополнен извлечением первого DNS question, HTTP method/Host и TLS ClientHello SNI только из доступного префикса пакета. Payload и другие HTTP-заголовки не сохраняются; TCP-потоки не собираются. Smoke покрывает DNS в обоих форматах, HTTP Host и TLS SNI. Остальные ограничения SPECTRE сохранены.

## ASTAT BLACK OPS — Планирование реагирования в Operation Workflow · 2026-12-23

Руководитель операции может добавить четыре зависимые и аудируемые задачи: подтвердить полномочия и границы, сохранить происхождение доступных сведений, подготовить варианты сдерживания/восстановления и получить независимое одобрение. Шаблон только организует планирование: он не изолирует системы, не блокирует индикаторы и не выполняет ответные действия.

## ASTAT BLACK OPS — Red Team Simulator tabletop · 2026-12-23

Desktop now provides a local tabletop scenario with three synthetic MITRE ATT&CK events (T1566, T1078, and T1059), manual discussion findings, and explicit limits. It runs no commands, sends no network traffic, and does not inspect real telemetry. The isolated dynamic lab remains unimplemented.

## ASTAT BLACK OPS — Credential Security Lab training sample · 2026-12-23

Added one local PBKDF2-SHA256 phrase-verification exercise using a fixed synthetic fixture. The input accepts no arbitrary hash and is cleared after use. Bilingual BLACK OPS and project descriptions now state the exercise's exact limits.

## ASTAT BLACK OPS — Web Attack Simulator · 2026-12-23

Added deterministic in-memory teaching models for SQL Injection, XSS, SSRF, IDOR, and CSRF. Each uses fixed synthetic probes and compares vulnerable and protected behavior without network requests or execution of SQL, HTML, or scripts. Bilingual project descriptions identify the module as partial.

## ASTAT BLACK OPS — CT observation to surface inventory · 2026-12-23

Attack Surface Analyzer can now promote a selected name from a passive, exact-scope Certificate Transparency result into the operation's manual inventory. The entry retains the search scope, observation time, and crt.sh record link, and is labelled a low-confidence lead; it does not claim that a host is current, reachable, or owned by the operation. Existing server checks for operation membership, active status, exact scope, permission, and audit remain authoritative.

Network Recon adds passive PTR reverse-DNS lookup for a public IP exactly listed in an active operation's authorized scope. The server audits the lookup and labels PTR data as a DNS association, not proof of ownership or attribution.

Black Vault now binds declared material SHA-256 to attachment bytes: when a material supplies a digest, the server rejects an attachment with a different digest before storing encrypted data or adding custody history.

## ASTAT BLACK OPS — Capability revocation serialization — 2026-12-23

Closed a TOCTOU race between BLACK OPS authorization and Owner capability revocation. A protected request now holds shared locks on access, account, and MFA records until its response completes. Revocation waits for already-authorized work; requests waiting on revocation re-evaluate permission and are denied after the revocation commits. Added a deterministic PostgreSQL integration test for the race and hardened transaction/connection cleanup. Bilingual BLACK OPS repository and website source descriptions now state the ordering guarantee. Full PostgreSQL integration, Release build, ServerChecks, Desktop Smoke, and all 78 Website/site-tool regressions passed. Full independent IDOR/BOLA route matrix remains open.

## ASTAT BLACK OPS — Cross-operation object isolation regression coverage — 2026-12-23

Expanded PostgreSQL integration coverage with 13 negative cross-operation checks over task mutations and dependencies, material discussion/custody/encrypted attachments/review, matrix links, and approval decisions. The test fixture includes an existing encrypted attachment and verifies that denied operations preserve foreign records. The full integration suite passes; the broader IDOR/BOLA route matrix remains open.

## ASTAT BLACK OPS — Cross-operation IDOR checks — 2026-12-23

PostgreSQL integration now verifies that an operation A member cannot rebind task or material UUIDs created in operation B; the task mutation returns 403 and material discussion lookup returns 404. Full IDOR/BOLA route-matrix coverage remains open. A deterministic capability-revocation race regression now confirms a waiting task mutation receives 403 after revocation commits and leaves the task unchanged. GitHub Quality [#1356](https://github.com/AstatRadon/AstatRadon/actions/runs/51236893947) passed Windows Release/security/Smoke/legal/Website checks and PostgreSQL integration, including the cross-operation ID tests.

## ASTAT BLACK OPS — Atomic role and capability checks — 2026-12-23

BLACK OPS role access, MFA, account eligibility, and the requested module permission are now evaluated in one PostgreSQL query. ServerChecks inspect all 41 BLACK OPS operation routes and the combined guard. RU/EN public pages and repository docs now describe the existing passive, exact-scope `UseTools` integrations and their operation-history entries accurately.
## ASTAT BLACK OPS — Target Matrix interactive graph — 2026-12-23

Desktop now renders Target Matrix entities and directed relations as a selectable graph. Node and edge colors distinguish user-entered fact, hypothesis and lead classifications; selecting a node shows its summary, confidence and source reference. Rendering is capped at 60 nodes while the complete textual records remain below the graph. The public RU/EN descriptions disclose that the classifications are not automatic verification or enrichment.

## ASTAT BLACK OPS — Intelligence Transfer discussion — 2026-12-23

Added member-scoped comments for operation materials. The API enforces current membership and separate read/write capabilities, locks the operation, rejects closed operations, and appends the comment with an audit event that omits its text. Desktop exposes the discussion feed and composer. Public RU/EN status now distinguishes discussion from evidence custody and accurately describes the encrypted attachment and remaining limits. The portable x64 archive contains 821 entries, one launcher and a startup manifest, no PDB files; SHA-256 is `5BE156B98800E3718E05F4BA17C298D6DF48652C0E4A204B9C881C138C19F034`.

## ASTAT BLACK OPS — Black Vault custody tamper detection · 2026-12-23

Each new Black Vault custody event now requires successful verification of the full existing material chain while holding a per-material lock. Corrupted history blocks download, rekey, or review from adding another event. PostgreSQL integration deliberately tampers with a prior event and verifies a 503, `verified=false`, and no appended event. The API integration harness now passes UTF-8 SQL through temporary files for reliable Windows execution. Full Release build, ServerChecks, Desktop Smoke, and the PostgreSQL tamper scenario passed. Verification currently scans the full chain for each append (O(n)).

The PostgreSQL test now also runs four concurrent downloads and verifies each file response plus custody-chain validity and event ordering. The full integration suite passes with exit code 0. The portable x64 package is 149,713,684 bytes with SHA-256 `9AD0A4D994A91D51116DD232393CC993DEACDB572F7B80819201884267BB0BE4`; it has 821 entries, one launcher, and a startup manifest.

RU/EN public module descriptions and all 12 Website regressions were updated to describe this fail-closed behavior.
## ASTAT BLACK OPS — keyboard navigation · 2026-12-23

Added localized skip-to-content links and a visible focus treatment to the Russian and English BLACK OPS landing and announcement pages. The main landmark is programmatically focusable so keyboard users can bypass repeated navigation. Website regressions cover all four pages. Full device, keyboard traversal, and screen-reader acceptance remain open.

## ASTAT BLACK OPS — Black Vault Desktop key controls · 2026-12-23

Added a Desktop key-usage view with active/configured key IDs and per-key attachment counts. Operation leads can request per-file re-encryption under the active key after entering an auditable reason; the server continues to enforce permissions and verifies the stored digest. Updated the bilingual BLACK OPS module description.

## ASTAT BLACK OPS — Black Vault key ring · 2026-12-23

Black Vault attachments now store a key ID. The API encrypts new files with the configured active key and decrypts existing files with their retained key ID. Existing single-key configuration remains mapped to `legacy-v1`; an operator note documents the safe overlap configuration and explicitly leaves bulk re-encryption/retirement open. PostgreSQL integration now starts with an active and historical key and verifies the active ID on upload.

## ASTAT BLACK OPS — Black Vault custody events · 2026-12-23

Attachment and download events now extend the material SHA-256 custody chain with the actor, verified digest and byte count. Added a startup migration that expands the allowed custody actions on existing databases. Appends serialize by locking the material row before reading the chain tail. PostgreSQL integration checks verify the complete submission, attachment, download, and review sequence.

## ASTAT BLACK OPS — Black Vault Desktop attachments · 2026-12-23

Desktop material cards now expose attachment upload and download through the encrypted API. Upload is limited client-side and server-side to 1.5 MiB; download verifies the server digest locally before opening a save picker. The API audit logs attachment retrieval without logging file contents.

## ASTAT BLACK OPS — Black Vault encrypted attachment API · 2026-12-22

Added member-scoped upload and download routes for a single file per operation material. The server verifies SHA-256 and stores the file and filename as AES-256-GCM ciphertext under a separate 32-byte key; uploads and successful downloads are audited. Files are limited to 1.5 MiB. Server key provisioning remains open.

## ASTAT BLACK OPS — Black Vault encryption foundation · 2026-12-22

Added a separately keyed AES-256-GCM primitive for future server-side Black Vault files, with per-payload nonce, authentication tag, and material-ID-bound associated data. Automated checks cover valid round trip and rejection of tampered bytes, material substitution, malformed keys, and incorrect key length. No file upload/storage/download is exposed yet.

## ASTAT BLACK OPS — Scoped operation communications · 2026-12-22

Added four operation-isolated message rooms: general, intelligence, coordination, and reporting. Reading and sending require current membership and a separate Communicate capability. The server limits messages to 4,000 characters, returns the latest 100 per room, serializes writes against operation closure, and audits room, message ID, and character count without storing message content in audit metadata. Desktop provides the room selector and feed. Module 18 remains partial; no real-time delivery, attachments, or moderation workflow is claimed.

## ASTAT BLACK OPS — Operation report versions · 2026-12-22

Added server-side operation report versioning. Leads can save generated Markdown snapshots with monotonically increasing versions, server-computed SHA-256, author, timestamp, and reason; members can inspect and export the latest 20. Version creation is audited and serialized, and nonmembers are denied access. Hashes do not certify report completeness or evidence custody.

## ASTAT BLACK OPS — Operation task sequencing · 2026-12-22

Added operation-scoped task prerequisites with cycle and duplicate rejection, task-list/report visibility, and a server gate that prevents work from starting until all prerequisites are completed. Dependency changes are written to operation audit history. Route inventory now covers 86 Community and 112 Program routes.

## ASTAT BLACK OPS — Current approval lifecycle · 2026-12-22

Operation activation now requires the latest independent approval to be approved. A newer rejection invalidates older approval for activation. The server serializes approval requests by locking the operation row and permits only one pending review at a time. Added PostgreSQL integration checks for pending-request collision, stale approval rejection, and a fresh approval path.

## ASTAT BLACK OPS — Operation closure task gate · 2026-12-22

The API now blocks operation closure while any task is open or in progress. Leads can close the operation after every task is completed or cancelled. The gate runs under the operation lock and is covered by PostgreSQL integration checks. RU/EN BLACK OPS descriptions explain the condition; the overall Operation Center remains partial.

## ASTAT BLACK OPS — Task deadlines in operation reports · 2026-12-22

Operation Report now includes each task's UTC deadline in the local Markdown export and labels missing deadlines as not set. This keeps the report aligned with the task list and operation audit. RU/EN BLACK OPS catalogs and website source describe the exported deadline data; module status remains partial.

## ASTAT BLACK OPS — Separate account capabilities · 2026-12-22

Added distinct server-enforced BLACK OPS capabilities for operation/member management, material read/submit/review, matrix and attack-surface read/edit, tasks, approvals, and `UseTools`. Owner-only grants/revokes require step-up password/MFA, eligible membership, and a reason; the server audits before/after arrays and revokes target sessions. Membership revocation clears all capabilities. Desktop provides per-capability management. No executable BLACK OPS tools or use-event auditing have been implemented. Local Release build and ServerChecks passed; PostgreSQL integration is unavailable in this checkout. RU/EN site source and public docs updated; deployed `dist/` and live services were not changed. Desktop Smoke, all 65 Website regressions, ServerChecks, and `git diff --check` passed. The portable x64 package was built and its 543 Desktop manifest hashes were verified. PostgreSQL integration was unavailable locally. Live services were not changed.

## ASTAT BLACK OPS — Authenticode validation · 2026-12-22

Desktop File Inspector now verifies Authenticode using the Windows trust provider, local policy and locally available certificate chain. It does not retrieve certificates over the network and explicitly reports that revocation status was not checked. File inspection remains local, bounded, and non-executing; module 09 is still partial. Release build, ServerChecks, Desktop Smoke (unsupported content and a locally installed signed application), and Website regressions passed. Live services were not changed.

## ASTAT BLACK OPS — FIRST EPSS lookup · 2026-12-22

Added bounded, exact-CVE FIRST EPSS lookups to the API and Desktop Threat Intelligence catalog. The API accepts 1–20 syntactically valid CVE IDs, caches results, and rejects redirects, oversized responses, and malformed queries. Desktop shows EPSS probability and percentile with the source date, and states that EPSS is not severity or proof that a CVE affects an observed asset. Vulnerability Hunter remains partial: product/version applicability matching is not implemented.

## ASTAT BLACK OPS — Target Matrix first increment · 2026-12-22

Added operation-scoped entities and directed links with explicit fact/hypothesis/lead labels, confidence, and source context. Server authorization keeps graph data within operation membership, requires both link endpoints to belong to the same operation, blocks writes to closed operations, and records changes in operation history. Desktop provides the first graph view and entry forms. Claims are not automatically verified or enriched. Local build, security checks, Desktop Smoke, Website regressions, and the 101-route inventory pass; Portable x64 archive built (149,661,086 bytes; SHA-256 `0480002094A7756EC3CB5B82926DE547DAB9EC255598A9A043109C3AA11BF925`). PostgreSQL integration CI is pending.

## ASTAT BLACK OPS — Intelligence Transfer metadata records · 2026-12-22

Operation members can add text-based material records with a source label/reference, summary, confidence, classification, and optional SHA-256. Operation leads accept or reject pending records with a reason; submitters cannot self-review. Server authorization, operation membership, validation, audit records, and the Desktop flow are implemented. The feature does not upload files or fetch references. Release build, ServerChecks, Desktop Smoke, all 66 Website regressions, and route inventory (86 Community / 98 Program) pass locally. Portable x64 archive built (149,655,721 bytes; SHA-256 `5EB175E78145B951B87EA8BDC7172A228BEE97F759D0BB1D56146FACF453CEA5`). GitHub Quality run [#1217](https://github.com/AstatRadon/AstatRadon/actions/runs/51059662196) passed Windows and full PostgreSQL integration.

## ASTAT BLACK OPS — Operation Center dual review · 2026-12-22

Added operation-scoped approval requests. A lead can request a reasoned review only while an operation is a draft; a different non-lead operation member can approve or reject it with a recorded reason. The lead cannot decide their own request. Draft-to-active is rejected until an approval exists, and request, decision, and status changes are stored in the operation audit transaction. Desktop displays requests and reviewer actions. Release build, ServerChecks, Desktop Smoke, route inventory (86 Community / 95 Program), and website regression checks passed locally. GitHub Quality run [#1214](https://github.com/AstatRadon/AstatRadon/actions/runs/51056045692) passed Windows Release/regression and PostgreSQL integration, including the independent approval gate; portable x64 archive built (149,655,264 bytes; SHA-256 `B0EA4866F4CA54D174EE5371DBB6C651881962001F0766C7DDAA540F4DF9A358`); the public description reflects the tested local source.

## ASTAT BLACK OPS — Operation Center tasks · 2026-12-22

Added protected, operation-scoped task listing and lead-only task creation. A lead may assign a task only to an existing operation member; members see tasks only within operations they belong to. The lead or assignee can move a task through allowed states while the operation remains open. Creation and status changes are recorded in operation audit history. Desktop shows task lists and provides task creation and lead/assignee status controls. Approval workflows remain planned. The Russian and English module catalogues and root README now reflect this partial status. GitHub Quality run [#1208](https://github.com/AstatRadon/AstatRadon/actions/runs/51051583494) passed Windows and PostgreSQL integration checks. No deployment was made.

## ASTAT BLACK OPS — Owner access management in Desktop · 2026-12-22

Added the Owner-only native Desktop view for BLACK OPS membership. Owners can search accounts, review current grant state and MFA status, provide a recorded reason, complete password and MFA step-up, and inspect grant/revoke history. The server remains authoritative, account administration role stays separate, and the server revokes target sessions after a membership change.

Verification: Release solution build, Desktop Smoke, and ServerChecks passed. PostgreSQL positive-path integration was not run because this checkout has no isolated local PostgreSQL test service or data directory.

## ASTAT BLACK OPS — current access status on public pages · 2026-12-22

Updated the Russian and English BLACK OPS pages to state precisely that Owner-only membership management is implemented while the private workspace, operational permissions, rooms, and tools remain in development. Website regression suite: 65/65 passed.

## ASTAT BLACK OPS — защищённое членство, серверная основа · 2026-12-22

Добавлены отдельное состояние членства BLACK OPS, аудит назначений/отзывов, Owner-only API с MFA и повторной аутентификацией, отзыв целевых сессий и серверный fail-closed authorization helper. Общая административная роль аккаунта не меняется. UI, позитивные PostgreSQL-сценарии и операции BLACK OPS остаются в работе.

## ASTAT BLACK OPS — публичное объявление эксперимента · 2026-12-22

Подготовлены русская и английская документация, каталог всех 25 модулей с фактическими статусами, открытые страницы `/black-ops/` и `/black-ops/en/`, а также ссылка на главной странице. Добавлены description, canonical, Open Graph, Schema.org, sitemap и robots. Закрытая роль, операции и новые модули явно обозначены как не реализованные. Исходник сайта подготовлен для review; текущий опубликованный `dist` не изменялся.

## Desktop administration user directory

The native Desktop admin user directory now uses the server's paginated search API, with state and dynamic role filters, sort field and direction, selectable page size, total counts, and previous/next navigation. Results are shown in a compact directory table while keeping the existing account detail and moderation actions. Server-side capability checks remain authoritative.

Verification: Desktop Smoke and ServerChecks passed; full Release build passed. GitHub Actions run 51009724281 passed Windows and PostgreSQL checks. x64 portable package details are recorded in `IMPLEMENTATION_STATUS.md`.

## Server Security Policies

Added a permission-gated Security Policies view to the native Desktop and Website Control Center. Administrators with `ManageSecurity` can review effective API and authentication rate limits, protected authentication routes, MFA encryption readiness, and Owner identity configuration. The server returns no key material and marks this snapshot as non-cacheable.

## Administration integration fixture corrections

Corrected the Owner-only Roadmap probe to use a valid category, ensuring it reaches the authorization check. The PostgreSQL test cleanup now removes role-audit rows for fixture actors/targets before deleting their accounts, respecting the audit foreign key.

Verification: GitHub Actions run 50391110736 passed PostgreSQL authorization integration and all Windows release/regression checks.

## Migration and authorization CI reliability

The API now skips ordinary database readiness reads when invoked solely to apply schema migrations, avoiding misleading degraded-startup errors on a fresh test database. PostgreSQL integration checks accept additive growth in the professional-status catalog while still requiring its core catalogs and protected Owner metadata. Unconfigured Owner assignments no longer inherit permissions from the persisted role catalog. The unauthenticated write matrix now uses valid payloads and existing target fixtures for account notes, custom roles/statuses, appeal reviews, roadmap categories, community policies, forum topics, and a complete Academy catalog with server-only answer indexes so it measures the authentication boundary rather than rejecting malformed input first. Route inventory now resolves the dynamic forum fixture ID while preserving one-to-one endpoint coverage. Configured Owner settings verification supplies the required step-up password. Updated a Website regression fixture to match the current Control Center asset version.

## Moderation notifications

Warnings, account restrictions, chat restrictions, removals and session revocations now appear in the affected user's account notification center in Website and Desktop. The sanction, audit event and notification are saved together.

## Nexus role filters

Website and Desktop now load the community role filter options from the authenticated shared API catalog. Custom roles can be selected in channel history and search, while the existing grouped filters remain available.

## Community channel role policies

The Control Center now loads channel publication choices from the shared role and professional-status catalogs. Custom roles and professional statuses can be selected without a fixed role list; the server validates every saved choice and prevents channel policies from granting Owner access.

## Administrative improvements

Version 0.5.0 advances shared account administration, moderation, professional status management, and audit workflows across Website, API, and native Desktop. Sensitive operations remain subject to server-side authorization and audit recording.

- Added a correctly shaped unauthenticated moderation-appeal probe so the integration suite reaches authentication instead of stopping at request validation.

- Added the authenticated professional-status catalog to the PostgreSQL route authorization matrix; CI had exposed its missing classification.
- Updated the ServerChecks source guard to match the explicit `HashSet<string>` fallback used by the RBAC implementation.
- Updated the source guard for critical role assignment to include the server's materialized `.ToArray()` result.
- Updated the comprehensive integration suite's Community route count to 86 after matching every route to one explicit auth classification.
- Updated the same suite's Program endpoint count to the verified 78 method/path routes.
- Corrected the delegated role integration probe: official news publishing is Owner-only, so ContentManager must be denied despite content-management capabilities.
- Replaced the stale exact professional-status count with an explicit assertion for all 14 statuses required by the administration specification.
- Normalized line endings in the RBAC source guard so it behaves consistently on Linux and Windows CI runners.
- Updated custom-role integration probes to provide required step-up proof and call the actual POST role-deletion route.
- Added step-up proof to successful role-assignment integration probes, matching the API's critical-action requirement.
- Added step-up proof to the invalid custom-role priority probe so it reaches the priority rule rather than correctly stopping at reauthentication.
- Narrowed the role-audit integration read to its unique fixture reason before verifying the actor, target, action, and reason.
- Updated the audit filter to select role-change events for the target account, matching the endpoint's action and free-text filters.
- Verified role-change audit persistence directly against the isolated database to avoid coupling the mutation test to audit-list pagination.

## Desktop Community Settings

Desktop now includes channel publication controls for administrators. The page uses the server role and professional-status catalogs and follows the same access rules as the Website Control Center.

## Desktop settings sections

Desktop settings now have dedicated navigation for account security, local storage, API integrations, and release updates. Owner-only platform administration displays the live public platform configuration, while official contacts have a separate protected editor. Existing backend permissions and reauthentication remain in force.

## ASTAT BLACK OPS — отдельное объявление · 2026-12-22

Добавлены отдельные RU/EN страницы объявления эксперимента с NewsArticle structured data, переводом, ссылками и индексированием в sitemap. Закрытые функции остаются обозначены как план.

## ASTAT BLACK OPS — предпросмотр и stylesheet fix · 2026-12-22

Визуальная проверка локальных RU/EN исходников выявила неверную относительную ссылку на BLACK OPS CSS в английской странице анонса. Исправлен путь; regression test теперь проверяет обе stylesheet-ссылки. Обе страницы и оба анонса повторно проверены в изолированном предпросмотре.

## 2026-12-22 · BLACK OPS offline Exploit Laboratory exercise · 0.5.0 experiment

- Academy CTF now includes a synthetic, offline-only software-version applicability exercise. It uses no real vendor or CVE, runs no code, and contacts no network target; the answer and XP are server-validated.
- The Russian and English BLACK OPS module catalogues mark Exploit Laboratory as partial and state that virtual machines, snapshots, and restore are still unavailable.
- Verification: full Release build passed with 0 warnings/errors; ServerChecks, Desktop Smoke, and all 11 Website/tool regressions passed. PostgreSQL integration could not start because this checkout has no `.tools/services/local-pg.xml`.

## 2026-12-22 · BLACK OPS Reverse Engineering Lab · 0.5.0 experiment

- Desktop File Inspector now performs local, bounded static review of PE/ELF headers, architecture, section names, PE imported library names, ELF dynamic libraries, and up to 40 initial printable strings for files up to 16 MiB. No binary is executed or uploaded.
- Authenticode trust is not established: the report only notes whether a PE certificate table is present. Signature validation, deeper metadata extraction, disassembly, and additional formats remain unavailable. RU/EN BLACK OPS catalogues and documentation mark the module partial.
- Verification: full Release solution build (0 warnings/errors), ServerChecks, Desktop Smoke (including synthetic PE/ELF and malformed-header fixtures), and 11 Website/tool regressions passed. PostgreSQL integration could not start because this checkout has no `.tools/services/local-pg.xml`.

## ASTAT BLACK OPS — Operation-scoped NVD CPE review · 2026-12-23

A manually inventoried technology asset with an exact CPE 2.3 can now be checked against NIST NVD from its operation card. Desktop shows the bounded response and lets an authorized member submit a source-attributed summary as a hypothesis material. The result explicitly requires analyst validation and does not claim that a vulnerable configuration is installed. Inventory of installed software and managed confirmed findings remain open.


## BLACK OPS mobile overflow fix · 2026-12-23

The four RU/EN BLACK OPS landing and announcement pages now load the updated stylesheet cache key. Long section headings wrap safely on narrow viewports. Live checks at 320×720 and 375×812 CSS pixels show no horizontal overflow; keyboard skip-link navigation reaches and focuses the main landmark. All 12 Website regression scripts passed. Screen-reader testing and the overall BLACK OPS implementation remain open. Published as a reversible static-only site release; API and database were unchanged.


## BLACK OPS Black Vault download cleanup · 2026-12-23

Black Vault downloads clear decrypted name and content byte buffers in a `finally` block. Release build (0 warnings/errors), ServerChecks, Desktop Smoke, API integration script syntax and diff check passed. The portable x64 package is 149,713,606 bytes with SHA-256 `2F8F661147DC2363A4E41616CF22D6E92C0D129E49A75F3718BDDD8AB0419F4A`; it has 821 entries, one launcher, and a startup manifest.


## BLACK OPS attachment key inventory · 2026-12-23

Operation material lists now show each attached file's non-secret encryption-key ID in the API and Desktop. The bilingual module 19 status was updated on GitHub and the main site; only static website content was published. Release build (0 warnings/errors), ServerChecks, Desktop Smoke, API test syntax, all 12 Website regressions, and diff checks passed. Portable x64 ZIP: 149,713,648 bytes; SHA-256 6C25D12CFFE2276930AC08AF22A1609FF18D21CA5C924CAE60B185C2CC0B4BED; 821 entries, one launcher, startup manifest, no PDB files. API/database unchanged; CI pending.
## ASTAT BLACK OPS — evidence-intake workflow template · 2026-12-23

Added an operation-scoped template that creates four tasks in order: scope confirmation, source provenance, copy/checksum verification, and independent review. Creation is atomic, lead-only, serialized on the operation, and audited at task and dependency granularity. Desktop now offers the template. The public RU/EN catalogues disclose that additional checklist templates remain unimplemented. Release build, ServerChecks, Desktop Smoke, all 15 Website regressions, route inventory (86 Community / 125 Program), and full PostgreSQL integration passed. The portable x64 package contains 821 entries, one launcher, a startup manifest, and no PDB files; SHA-256 is `24D4075F639585F64D1B1826655461E63EE864052DAB2B7FDF4D043B65F03AD0`.

## ASTAT BLACK OPS — локальный экспорт цепочки Black Vault · 2026-12-23

В Desktop добавлен экспорт событий цепочки хранения выбранного материала в JSON: порядок событий и ответ сервера о проверке сохраняются вместе с ID операции и материала. Интерфейс и файл прямо поясняют, что экспорт не подписан сервером и не является независимым форензик-заключением. Регрессионные проверки Smoke и сайта прошли; Release build прошёл без предупреждений и ошибок. Portable x64 package: portable ZIP (149,725,628 bytes; SHA-256 `58A6569D8BB04E64C2840CFF380CD0366F2611590389D756A460799B086AD0C1`; 821 entries, manifest present, no PDB).

## ASTAT BLACK OPS — экспорт локальной временной шкалы Digital Forensics · 2026-12-23

В разделе Investigations добавлен экспорт введённых исследователем событий в JSON. В отчёте отдельно сохраняются введённая временная метка события и локальное время сохранения заметки, хронологическая сортировка и описание/ссылка на источник. Файл предупреждает, что время и источники не проверены независимо и экспорт не подписан. Release-сборка прошла без предупреждений и ошибок; Smoke и полный набор Website/site-tool regressions прошли. Portable x64: `AstatRadon-0.5.0-blackops-forensic-timeline-export-win-x64.zip`, 149,727,253 байта, SHA-256 `4CE44029BD1040DE0B574B11F64817AA9404EF867ACDDF1098A902DEB879E2B0`, 821 запись, manifest присутствует, PDB нет. Серверные данные не затрагивались.


## ASTAT BLACK OPS — VirusTotal SHA-256 in IOC Hunter · 2026-12-23

Added a scope-bound VirusTotal v3 hash lookup requiring active operation membership, UseTools, explicit external-query confirmation, and exact hash membership in scope. The API key remains server-side; only provider-reported file type, reputation and bounded analysis counts are displayed, with explicit caveats that results do not prove infection or attribution. No successful lookup with a real key was performed. Release build, ServerChecks, Desktop Smoke, all Website/site-tool checks and public disclosure checks pass. Portable x64 package: 149,728,104 bytes, SHA-256 F275D5738EDE62E91BDF042BB6C3D815DCFA2D45626D15B1845C54E7DCC806E3, 821 entries, manifest and Desktop executable present, no PDB.
## 0.5.0 — BLACK OPS Credential Security Lab (partial)

- Added a protected Desktop-only local assessment for a user's own password using length and limited obvious-pattern checks.
- The password field is cleared after the assessment. No breach-corpus lookup, entropy estimate, or remote request is performed. A six-control policy self-assessment is manual and not technically verified; training hashes remain unimplemented.
- Added a bounded, local metadata-only password-storage review. The schema rejects password/hash/digest fields and reports short/reused salts, plaintext labels and missing/non-positive cost parameters without exposing salt values.

## ASTAT BLACK OPS — Scoped DNS observations in Attack Surface Analyzer · 2026-12-23

Passive DNS responses for exact in-scope domains can now be explicitly saved to the operation inventory as low-confidence leads, retaining bounded answers, observation time, and source. Import remains a separate user action and does not authorize active testing.

## ASTAT BLACK OPS — фильтры ролей и профессиональных статусов · 2026-12-23

Workspace now builds role and professional-status filters from the server catalogs instead of stale local role groups and the single hard-coded Analyst status. The backend validates both filter types against current catalog records; unknown values are rejected. Existing grouped API filters remain supported for compatibility. Website and API-served Workspace scripts are synchronized.

## BLACK OPS — Operation tabletop summary save · CI result

GitHub Quality [#1405](https://github.com/AstatRadon/AstatRadon/actions/runs/51298248284) passed both Windows release/regression and PostgreSQL community authorization integration jobs for commit `730933fcfe00cdaeb6accafb80503ccb4685bffb`.

## ASTAT BLACK OPS — фильтр по профессиональным статусам · 2026-12-23

Поиск и история Nexus теперь поддерживают фильтр по актуальному профессиональному статусу автора. Сервер сверяет ключ статуса с каталогом и отклоняет отсутствующие значения. Добавлена PostgreSQL-интеграционная проверка назначения статуса, выборки по нему и отказа для неизвестного статуса.

## ASTAT BLACK OPS — фильтры Nexus в Desktop · 2026-12-23

Desktop Nexus now loads role and professional-status filters from the same server catalogs as Workspace. Fixed administrative role groups and the special Analyst-only option have been removed from the client.

## ASTAT BLACK OPS — ASTAT HYDRA synthetic defensive graph · 2026-12-23

Expanded the local tabletop into an ASTAT HYDRA defensive model. It builds a deterministic directed chain from the three synthetic ATT&CK discussion steps and ranks only manually marked, unconfirmed detection gaps ahead of unreviewed items. Observed controls remain follow-up evidence; out-of-scope steps are excluded from priorities. The Desktop displays the graph and ordered discussion priorities. No real systems, telemetry, vulnerabilities, commands, or network activity are assessed. HYDRA remains partial: multi-scenario editing, real operation data integration, consequence modelling, and risk scoring are not implemented. Tests and portable package verification are in progress.
 Release solution build completed with 0 warnings/errors; Desktop Smoke, ServerChecks, all 78 Website/site-tool regressions, and `git diff --check` passed. No PostgreSQL integration test applies to this local-only change.


## ASTAT BLACK OPS — ASTAT NEMESIS response coordination · 2026-12-23

Added a lead-only `nemesis_response_coordination_v1` server task template with five sequential dependency-linked tasks and an audit record for each task/edge. It covers exact owned/managed asset and authority, evidence context, human-reviewed containment options, a separate scoped approval, and recovery/handoff review. Desktop exposes it only to operation leads. The workflow records and coordinates decisions but does not isolate hosts, block indicators, collect endpoint data, launch commands, or send external data automatically. NEMESIS remains partial: no managed infrastructure connector, approval-bound execution, response automation, or notification/CERT transport exists. Release build, full regression suite, portable x64 package verification, and GitHub CI are in progress.
 Release solution build completed with 0 warnings/errors; Desktop Smoke and ServerChecks passed; all 78 Website/site-tool regressions and API integration-script syntax checks passed. The PostgreSQL integration test is included in GitHub CI.


## Public status audit · 2026-12-23

Corrected the BLACK OPS public catalog to reflect on-demand Certificate Transparency in ASTAT SHADOW and clarified that ‘Partial’ means only listed capabilities are present. README history now describes current BLACK OPS access and experimental modules accurately, including the limited HYDRA, CERBERUS, and NEMESIS implementations. No capability or deployment changed.


## ASTAT BLACK OPS — просмотр серверных версий Operation Report · 2026-12-23

В истории серверных версий добавлен просмотр Markdown прямо в отдельном прокручиваемом диалоге Desktop; текст можно выделять. Возможность использует уже проверенную сервером историю из последних 20 версий, не меняет неизменяемые снимки и не обходит проверку SHA-256. Экспорт сохранён отдельно.
## ASTAT BLACK OPS — ASTAT CERBERUS guest-only monitoring · 2026-12-23

Добавлен ограниченный гостевой наблюдатель в профиль Windows Sandbox: до 512 процессов, до 256 файлов верхнего уровня в каждой из четырёх папок и четыре ключа Run/RunOnce; до 5 минут или 10 000 событий. Запуск копии требует точного ввода `RUN` внутри Sandbox. Отчёт остаётся внутри гостя и удаляется при закрытии. Непрерывный полный монитор и VM snapshots отсутствуют.

## ASTAT BLACK OPS — CERBERUS Sandbox availability disclosure · 2026-12-23

Desktop checks for `WindowsSandbox.exe` and warns when the current computer cannot open the profile; a profile can still be prepared for another compatible computer. On the checked Windows 10 Pro 22H2 build 19045, the executable is absent and DISM does not recognize `Containers-DisposableClientVM`, so no local end-to-end Sandbox run is claimed. Full continuous monitoring and VM snapshots remain open.

## ASTAT BLACK OPS — ASTAT Terminal: локальная read-only консоль · 2026-12-23

В BLACK OPS добавлена локальная консоль для одной выбранной лабораторной папки. Набор фиксирован: `help`, `pwd`, `ls`, просмотр UTF-8-файла до 64 КиБ и SHA-256 файла до 100 МиБ. Shell, запуск процессов, изменение файлов, сеть и удалённые серверы не поддерживаются; выход из выбранной области и переходы по ссылкам отвергаются. Журнал в памяти текущей страницы хранит до 100 команд и размер вывода, но не содержимое.

## ASTAT BLACK OPS — ASTAT Terminal: серверная проверка перед командами · 2026-12-23

Каждая поддерживаемая команда теперь требует повторной серверной проверки `UseTools`, активного членства и состояния операции. Проверка удерживает shared row lock операции и участника до аудита; закрытие операции и отзыв доступа не могут проскочить между проверкой и записью события. Серверный журнал хранит только ключ команды и SHA-256 отпечаток выбранной папки; путь, аргументы, файлы и локальный вывод остаются на устройстве. Документация прямо отмечает, что сервер пока не проверяет связь локальной папки с текстовым scope операции.

## 2026-12-23 · ASTAT Terminal: конкурентный отзыв UseTools

PostgreSQL-интеграция проверяет ожидание запроса во время транзакции отзыва разрешения, ответ 403 после commit и отсутствие новой успешной записи аудита. Полный API-интеграционный набор прошёл; live site не публиковался.

## 2026-12-23 · Target Matrix: изоляция review сущностей

PostgreSQL-интеграция проверяет, что участник операции A не может принять ожидающую review-сущность операции B через URL операции A: сервер возвращает 403, состояние сущности не меняется. Полный API-интеграционный набор прошёл; live site не публиковался.

## 2026-12-23 · Attack Surface: cross-operation object binding

An exact-version technology CPE owned by operation A is tested through operation B's URL by a lead belonging to both operations. Patch, revision-history, and NVD lookup requests return 403, while the record remains unchanged and no revision is created. The full PostgreSQL API integration suite passed. Live site unchanged.

## ASTAT SPECTRE — PCAP filter catalog correction · 2026-12-23

Documented the existing local protocol, IP-address, and port filters consistently in both public GitHub catalogs and added regression coverage.

## ASTAT BLACK OPS — ASTAT HYDRA local scenario editor · 2026-12-23

Desktop can edit, import, and save bounded local synthetic tabletop scenarios as JSON. The JSON is never executed; scenarios are not synchronized to operation data.
## ASTAT SPECTRE — ограниченная сборка TCP-потоков · 2026-12-24

SPECTRE теперь локально собирает непрерывный префикс TCP для анализа DNS-over-TCP, HTTP method/Host и TLS ClientHello SNI. Память ограничена 256 потоками и 16 КиБ на поток; при пропуске последовательности разбор потока прекращается, повторы и перекрывающиеся сегменты игнорируются. Байты payload не сохраняются после анализа и не показываются. Добавлены Smoke-сценарии разделённого HTTP-запроса в classic PCAP и PCAP-NG, повтора сегмента и разрыва последовательности. Полная Release-сборка: 0 предупреждений и ошибок; Desktop Smoke, ServerChecks и все 12 site-tool проверок прошли.
## ASTAT BLACK OPS — Структурированный результат Tool Engine · 2026-12-24

Добавлен JSON-экспорт результата Arsenal: операция, время выполнения, длина текстового поля и результат. Исходный ввод не экспортируется. Во время запуска показывается индикатор активности без выдуманной процентной оценки.

## ASTAT BLACK OPS — история исходящих передач · 2026-12-25

Desktop показывает состояние последних 200 передач в доступные участнику операции. При достижении предела выводится предупреждение. Полная приёмка Intelligence Transfer остаётся открытой. Рабочий сайт не обновлялся.

## ASTAT BLACK OPS — страницы истории передач · 2026-12-25

История передач доступна постранично по 200 записей в Desktop и API. Добавлены проверки смещения и пустой страницы. Передачи фильтруются по текущему членству. Рабочий сайт не обновлялся.

## ASTAT BLACK OPS — проверка версий отчёта

Desktop поясняет конфликт версий и отказ проверки SHA-256. При конфликте требуется заново сформировать отчёт и проверить данные перед сохранением. Полнота отчёта требует отдельной проверки.

## ASTAT BLACK OPS — сохранение черновика при конфликте

При конфликте серверных версий Desktop предлагает локальный экспорт сформированного черновика. Автоматическая перезапись исключена. Для новой серверной версии нужно заново сформировать отчёт.

## ASTAT BLACK OPS — история операций

API выдаёт события страницами по ID. Desktop поддерживает просмотр предыдущих событий и собирает до 5000 событий для отчёта с предупреждением об ограничении.

## ASTAT BLACK OPS — проверка резервных копий

Добавлена отдельная проверка SHA-256, расшифровки age и формата PostgreSQL без подключения к базе. Тест восстановления проверяет отказ для изменённого архива. Проверка не заменяет восстановление в изолированную базу.

## ASTAT BLACK OPS — публикация резервной копии

При ошибке записи контрольной суммы удаляется созданная текущим запуском ссылка на архив и незавершённый манифест. Существующие файлы не перезаписываются.

## ASTAT BLACK OPS — изолированное восстановление

Добавлен скрипт восстановления только в новую базу с именем astat_verify_. Перед созданием проверяется архив, восстановление выполняется одной транзакцией. Существующие базы не заменяются. При сбое новая база остаётся для проверки.


## ASTAT BLACK OPS — история связи

Добавлена постраничная загрузка предыдущих сообщений комнаты с проверкой доступа к операции. Клиент загружает историю по запросу. Добавлены проверки курсора в интеграционный тест.


## ASTAT BLACK OPS — связь в отчёте

Отчёт операции включает сообщения четырёх комнат с постраничной загрузкой до 5000 на комнату. Недоступные и потенциально усечённые истории помечаются.


## ASTAT BLACK OPS — формат отчётов

Поля записей экранируются при выводе в Markdown, чтобы текст материалов и сообщений не создавал новые разделы или ссылки. Добавлены проверки управляющих символов и разметки.


## ASTAT BLACK OPS — ссылки на связи

Связи матрицы получили идентификаторы для ссылок в выводах отчёта. Сервер проверяет принадлежность связи текущей операции. Добавлен тест формата ссылки.


## ASTAT BLACK OPS — проверка связей в отчёте

Экспорт матрицы включает статус независимой проверки связи, время, идентификатор проверяющего и причину. Эти данные отражают запись сервера.


## ASTAT BLACK OPS — проверка сущностей в отчёте

Экспорт матрицы включает статус независимой проверки сущности, время, ID проверяющего и причину.


## ASTAT BLACK OPS — происхождение материалов

Отчёт показывает связанный актив и доступные метаданные исходной передачи. Причины проверки и хранения экранируются при экспорте.


## ASTAT BLACK OPS — передачи в отчёте

Отчёт включает доступную историю исходящих передач и решения проверки, до 1000 записей на материал. Ограничения доступа и ошибки загрузки отмечаются.


## ASTAT BLACK OPS — страницы материалов отчёта

Отчёт загружает материалы по курсору до 5000 записей и отмечает возможное усечение.


## ASTAT BLACK OPS — страницы задач отчёта

Добавлена постраничная выдача задач с сохранением прежнего запроса. Отчёт загружает до 5000 задач и отмечает возможное усечение. Добавлены проверки смещения.


## ASTAT BLACK OPS — инвентарь в отчёте

Добавлена постраничная выдача инвентаря поверхности для отчётов до 5000 записей с отметкой возможного усечения. Прежняя выдача до 500 записей сохранена.


## ASTAT BLACK OPS — страницы матрицы отчёта

Добавлена постраничная выдача сущностей и связей. Отчёт собирает до 5000 записей каждого типа с отметкой возможного усечения. Прежняя выдача сохранена.


## ASTAT BLACK OPS — страницы согласований отчёта

Отчёт загружает до 5000 согласований по страницам и отмечает возможное усечение. Прежняя выдача согласований сохранена.


## ASTAT BLACK OPS — состояние выполнения Arsenal

Исправлена обработка запоздавших уведомлений о ходе операции в модели интерфейса. После завершения результат и состояние сохраняются согласованно.

## 2026-12-26 · BLACK OPS Report Availability

Отчёт отмечает недоступные разделы и сохраняет успешно загруженные страницы.

## ASTAT BLACK OPS — сохранение черновика отчёта

При временной недоступности истории серверных версий сохраняется возможность локального экспорта. Ошибки доступа останавливают действие.

## ASTAT BLACK OPS — временная линия отчёта

Добавлена хронологическая сводка доступных записей с UTC и ссылками на источники. Записи без корректной даты пропускаются.

## ASTAT BLACK OPS — проверка временной линии

Выделена обработка дат и идентификаторов временной линии. Добавлен тест сортировки UTC и пропуска некорректных записей.

## ASTAT BLACK OPS — ограничения выгрузки

Отчёт перечисляет разделы, достигшие лимита, и отдельно сообщает об ошибках загрузки.

## ASTAT BLACK OPS — повторная проверка NEMESIS

Добавлена запись результата ручной проверки решения в локальный план. Импортированные результаты требуют повторного подтверждения.

## ASTAT BLACK OPS — передача проверки NEMESIS

Результат проверки включается в сводку передачи с проверкой серверного лимита 4000 символов. Перед отправкой повторно сверяется содержимое.

## ASTAT BLACK OPS — публичное описание проверки NEMESIS

Обновлены RU/EN страницы и документация. Добавлена проверка раскрытия ручной повторной проверки и лимита передачи.

## ASTAT BLACK OPS — сравнение DNS SHADOW

При сравнении снимков отдельно отображаются сохранённые коды DNS, включая отсутствие кода в старых снимках.

## ASTAT BLACK OPS — согласованность DNS SHADOW

Сравнение отклоняет несовместимые коды DNS при одинаковом хеше и недопустимые коды. Старые снимки без кода поддерживаются.

## Web Lab · навигация

Добавлен переход к следующему незавершённому упражнению.

## Web Lab · прогресс по сценариям

Добавлены счётчики выполнения по сценариям.

## Web Lab · восстановление

Добавлено локальное сохранение и восстановление прогресса.

## Web Lab · проверка формата

Усилена проверка сохранённого прогресса.

## Web Lab · повтор ошибок

Добавлен повтор неверных прогнозов после первого прохода.

## Operation Workflow · цепочки

Исправлено отображение независимых цепочек при наличии цикла.

## Operation Workflow · неполный граф

Исправлен расчёт цепочек при отсутствующих предпосылках.

## Публичное описание · Web Lab

Синхронизировано описание учебных возможностей на русском и английском.

## Release SBOM · регрессия

Проверки манифеста включены в CI.

## Portable · целостность

Добавлена проверка содержимого по манифесту и регрессии в CI.

## Выпуск · согласованность SBOM

Добавлена сверка инвентаря Desktop и сайта.

## Operation Center · фильтр

Добавлен выбор статуса в списке операций.

## ASTAT BLACK OPS — страницы Vulnerability Hunter

Desktop позволяет просматривать следующие и предыдущие страницы совпадений NVD для точного CPE актива. Сервер проверяет границы индекса и доступ к активу при каждом запросе. Страницы отражают текущую выдачу NVD и могут меняться между запросами.


Target Matrix: добавлены доступные названия выбора начального и конечного узлов и объявление результата поиска для экранного диктора. Полная проверка доступности остаётся открытой.


Поиск пути Target Matrix использует множество идентификаторов для проверки концов связей при построении графа.


Добавлено локальное сравнение двух JSON временных шкал с учётом повторов. Исходные заметки не изменяются. Smoke прошёл.


Сравнение временных шкал показывает контекст изменившихся записей и их время в UTC.


Сравнение временных шкал экспортирует проверяемую сводку без текста заметок с SHA-256 обеих сериализаций. Сводка не подписана.


Перед сохранением отчёта Desktop показывает рекомендации по отсутствующим или пустым разделам Markdown. Проверка структуры не подтверждает достоверность выводов.


Проверка структуры отчёта учитывает незаполненные шаблонные поля и пропускает заголовки внутри блоков кода.


Сохранённое сравнение планов NEMESIS проверяется повторным построением из обоих исходных планов.

## ASTAT BLACK OPS — время сводок Black Vault

Сохранённые сводки ключей Black Vault требуют время UTC. Сравнение отклоняет обратный порядок снимков. Проверки Smoke прошли.


## ASTAT BLACK OPS — завершение расписания SHADOW

SHADOW различает завершённое расписание, остановку и ошибку поставщика при отсутствии следующего запуска. ServerChecks прошли.

## ASTAT BLACK OPS — состояние SHADOW в Desktop

Desktop показывает завершённое расписание SHADOW отдельно от остановленного и отображает ошибку поставщика.

## ASTAT BLACK OPS — повторная проверка SHADOW

Фоновый SHADOW повторно проверяет ограничения аккаунта после получения блокировок PostgreSQL перед сохранением результата.

## ASTAT BLACK OPS — проверка блокировки SHADOW

Добавлен PostgreSQL-сценарий блокировки участника во время ожидания фонового SHADOW. Сценарий проверяет остановку расписания без записи наблюдения.

## ASTAT BLACK OPS — точное время пересмотра

Desktop сохраняет точное время пересмотра Black Vault при изменении причины или удержания без смены даты. Добавлены проверки часового пояса. ServerChecks и Desktop Release прошли.

## ASTAT BLACK OPS — страницы Target Matrix

Target Matrix загружает до 50 страниц сущностей и связей с проверкой повторов. Поиск пути использует загруженные записи за пределами визуального графа. Список подробностей ограничен для отзывчивости. ServerChecks и Desktop Release прошли.

## ASTAT BLACK OPS — поиск узлов матрицы

Выбор узлов пути Target Matrix поддерживает поиск по названию и типу. Выбранные узлы сохраняются при изменении фильтра. Desktop Release собран.


## ASTAT BLACK OPS — проверка фактов связей

Принятие факта связи требует принятых фактов с источниками на обоих концах. Отказ остаётся доступен независимо от состояния узлов.


## ASTAT BLACK OPS — строгий экспорт матрицы

Экспорт строгого пути отклоняет узлы-факты без источника. Поля поиска узлов оформлены в общей тёмной теме.
## ASTAT BLACK OPS — материалы итогового отчёта

Закрытие операции требует независимого принятия процитированных материалов.
## ASTAT BLACK OPS — проверка передачи

Передача материала требует независимого принятия источника.
## ASTAT BLACK OPS — цепочка хранения итоговых материалов

Закрытие операции проверяет цепочки хранения процитированных материалов.
## ASTAT BLACK OPS — проверка ссылок комнат

Материалы в сообщениях должны быть приняты другим участником.
## ASTAT BLACK OPS — выбор материалов комнаты

Список материалов для ссылки в сообщении загружается постранично.

## ASTAT BLACK OPS — порядок страниц материалов

Экспорт отчёта и выбор материалов комнаты проверяют порядок времени и ID на границах страниц. Добавлены проверки нарушения порядка.

## Portable 6bba8de

Подготовлен и проверен portable-пакет Windows x64. Проверены структура архива и отсутствие закрытых файлов.

## ASTAT BLACK OPS — материалы актива

Просмотр материалов актива проверяет принадлежность каждой записи выбранному активу и порядок страниц, ограничивает загрузку 5000 записями. Desktop Release и smoke-тесты прошли.

## ASTAT BLACK OPS — история ревизий поверхности

История ревизий актива загружается по ID до 5000 записей. Сервер проверяет членство и право ReadSurface, Desktop проверяет порядок. Добавлены проверки курсора API. Server и Desktop Release собраны.

## ASTAT BLACK OPS — проверка страниц ревизий

Desktop проверяет строго возрастающие ID ревизий поверхности. Smoke-тесты и Desktop Release прошли. Исправлена проверка пустой страницы в интеграционном скрипте.

## ASTAT BLACK OPS — источники фактов поверхности

Создание и исправление факта Surface Analyzer требуют источника минимум из трёх символов. Проверка выполняется сервером и Desktop. Добавлены API-проверки. Server и Desktop Release собраны.

## ASTAT BLACK OPS — очередь пересмотра

Desktop проверяет порядок сроков и идентификаторов на границах страниц очереди Black Vault.

## ASTAT BLACK OPS — стоимость bcrypt

Учебная проверка метаданных отмечает стоимость bcrypt вне диапазона 4–31. Smoke-тесты прошли.

## ASTAT BLACK OPS — смешанные схемы хранения

Учебная проверка метаданных отмечает использование разных схем и рекомендует проверить план миграции. Smoke-тесты прошли.


## ASTAT BLACK OPS — длина соли

Учебная проверка отмечает соли короче 128 бит для ручной проверки рекомендаций схемы.


## ASTAT BLACK OPS — ссылки при оценке гипотез

Экспорт Tactical Review требует выбранные ссылки без неизвестных ID для ручной отметки подтверждения. Desktop отключает недоступную отметку. Формальная проверка не подтверждает истинность гипотезы.


## ASTAT BLACK OPS — ссылки Tactical Review

Проверка отмечает неизвестные GUID независимо от версии UUID, включая устаревшие идентификаторы. Добавлен регрессионный тест.


## ASTAT BLACK OPS — квитанции процессов

Проверка квитанций создания процессов отклоняет повторяющиеся JSON-поля, включая вложенные. Добавлен регрессионный сценарий.


## ASTAT BLACK OPS — последовательность SHADOW

Сводка серии проверяет строгий порядок времени и соответствие типа изменения соседним хешам. Добавлены проверки несогласованных квитанций.


## ASTAT BLACK OPS — основания изменения доступа

Сервер отклоняет управляющие символы и переносы строк в причинах изменения роли и разрешений. Добавлена проверка серверного защитного условия.


## ASTAT BLACK OPS — статусы операций

Desktop и сервер используют общий перечень допустимых переходов статуса. Закрытые операции не имеют переходов. Проверки согласований и отчёта остаются на сервере.


## ASTAT BLACK OPS — условия переходов

Общие правила определяют необходимость итогового отчёта и согласования активации. Сервер и Desktop используют эти правила при закрытии операции.


## ASTAT BLACK OPS — блоки кода в отчёте

Проверка структуры отчёта учитывает длину ограждений Markdown и игнорирует содержимое блоков кода.


## ASTAT BLACK OPS — повторные разделы отчёта

Desktop предупреждает о повторяющихся заголовках обязательных разделов. Заголовки внутри блоков кода игнорируются.


## ASTAT BLACK OPS — повтор создания процесса

Добавлен повтор запроса пользовательского процесса с сохранением идентификатора при потере ответа.

## ASTAT BLACK OPS — ошибки ответа процесса

Добавлен повтор при ошибках шлюза и повреждённом ответе JSON, а также регрессионная проверка клиента.

## ASTAT BLACK OPS — повтор готовых шаблонов

Desktop предлагает повтор запроса готового шаблона с исходным идентификатором при потере ответа. Локальная сборка Desktop и целевая проверка клиента выполнены.

## ASTAT BLACK OPS — содержимое подтверждения шаблона

Desktop проверяет наличие названия, описания и допустимого приоритета каждой задачи в ответе готового шаблона. Проверка не удостоверяет точный текст задач. Добавлены проверки неполных ответов.

## ASTAT BLACK OPS — точное подтверждение шаблонов

Сервер и Desktop используют общие определения девяти шаблонов. Клиент сверяет названия, описания и приоритеты с определением. Сборка сервера и целевые проверки всех шаблонов прошли.

## ASTAT BLACK OPS — отмена анализа PNG

Проверка структуры и CRC PNG принимает отмену во время обработки блоков. Общий анализ метаданных передаёт токен отмены. Сборка Core и целевой тест прошли.

## ASTAT BLACK OPS — текстовые метаданные PNG

Локальный анализ читает tEXt, zTXt и iTXt с ограничением размера распаковки и общего объёма текста. Desktop показывает сокращённое содержимое, сравнение учитывает изменения текста. Отправка сводки не включает текст. Сборка Desktop и целевые проверки прошли.

## ASTAT BLACK OPS — ограничения заголовков PNG

Чтение текстовых блоков ограничивает размер сжатого входа и полей заголовка iTXt. Добавлены проверки превышения лимитов. Сборка Core и целевые проверки прошли.

## ASTAT BLACK OPS — CRC текста PNG

Исправлена передача текста в итоговый отчёт изображения. CRC текстового блока отображается в Desktop и учитывается при сравнении. Целевая проверка прошла.

## ASTAT BLACK OPS — предупреждение при экспорте метаданных

Desktop запрашивает подтверждение перед экспортом отчёта с текстом PNG или полями EXIF. Отмена закрывает диалог без сохранения. Сборка Desktop прошла.

## ASTAT BLACK OPS — краткая сводка изображения

Desktop экспортирует отдельный JSON с форматом, размером, SHA-256, геометрией и счётчиками. Текст PNG и поля EXIF исключены. Хеш и размеры остаются в сводке. Сборка Desktop и целевая проверка прошли.

## ASTAT BLACK OPS — просмотр больших папок

Локальный терминал хранит не более 101 имени при сортировке списка. Целевая проверка подтвердила выдачу первых 100 имён. Обход папки по-прежнему читает все записи.

## ASTAT BLACK OPS — проверка цепочки

Редактор Desktop выполняет предварительный локальный прогон текущего ввода и показывает размеры входа и выхода каждого шага. Основной результат инструмента сохраняется до подтверждения запуска. Сборка Desktop прошла.

## ASTAT SPECTRE — безопасный экспорт CSV

Экспорт нейтрализует формулы в полях соединений после пробелов, управляющих символов и BOM. Сборка Core и целевая проверка прошли.

## ASTAT BLACK OPS — строки ошибочных ссылок

Предварительная проверка отчёта показывает до 50 номеров строк с некорректными ссылками. Текст ссылок в диагностике не выводится. Сборка Desktop и целевая проверка прошли.

## Black Vault — проверка скачивания

Desktop сверяет ID материала, размер, SHA-256 ответа и хеш из списка материала перед сохранением или созданием резервной копии. Буфер очищается после сохранения или отмены. Сборка Desktop и целевая проверка прошли.

## Black Vault — сверка копии перед восстановлением

Desktop сравнивает хеш копии с хешем выбранного материала перед отправкой на сервер. Если хеш материала отсутствует, сверка с записью недоступна. Локальное сохранение копии остаётся доступным. Сборка Desktop и целевая проверка прошли.

## BLACK OPS — основание передачи

Сервер и чтение метаданных передачи используют общую проверку причины. Скрытые символы форматирования и переносы строк отклоняются. Сборка Server и целевая проверка прошли.

## SPECTRE — качество захвата

Экспорт оценки v2 содержит число обрезанных и неклассифицированных пакетов и отметку о неполных временных метках. Проверка сверяет эти поля с исходной сводкой.

## SPECTRE — сводка операции

Сводка SPECTRE указывает число неклассифицированных пакетов и полноту временных меток. Порядок протоколов при равных счётчиках стабилен.

## Operation Workflow — граф задач

Столбцы графа рассчитываются по зависимостям в Core. Задачи с неразрешёнными зависимостями отображаются в последнем столбце.

## Operation Workflow — фокус графа

При просмотре части графа столбцы сохраняют порядок зависимостей полного набора задач. Desktop успешно собран.

## Operation Workflow — идентификаторы квитанции

Сервер возвращает идентификаторы операции и запроса в квитанции создания процесса. Клиент проверяет оба идентификатора перед обработкой результата.

## Operation Workflow — повтор старых запросов

При повторе ранее сохранённой квитанции сервер добавляет идентификаторы операции и запроса из проверенного ключа записи. Это сохраняет совместимость с квитанциями предыдущей версии.

## BLACK OPS — основания статусов задач

Сервер отклоняет причины изменения статуса с управляющими символами и переносами строк. Это сохраняет читаемость журнала операций.

## BLACK OPS — версия стилей

Ссылки на таблицу стилей содержат часть SHA-256 файла. Проверки четырёх страниц сверяют версию с содержимым, чтобы браузер обновлял оформление каталога.

## Black Vault — подтверждение восстановления

Квитанция загрузки содержит ID операции и признак шифрования. Desktop проверяет операцию, материал, размер, SHA-256 и сведения о ключе перед подтверждением восстановления.

## Black Vault — проверка скачивания

Ответ скачивания содержит ID операции. Desktop проверяет его вместе с ID материала и контрольной суммой.

## Black Vault — причина смены ключа

Сервер проверяет однострочную причину смены ключа длиной до 800 символов и отклоняет скрытые управляющие символы.

## HYDRA — проверка сценариев

Импорт ограничен 16 КиБ UTF-8. Названия и вопросы сценария отклоняют скрытые символы форматирования.

## HYDRA — чтение пакета

Проверка пакета принимает UTF-8 с BOM, отклоняет повреждённую кодировку и учитывает отмену до чтения.

## Portable 0.5.0 — 27527bd

GitHub Quality checks и Portable x64 прошли. Архив E:\AstatRadon-Portable-27527bd\AstatRadon-0.5.0-win-x64.zip. SHA-256 FDF6E9E30AAEC9599BD708E2B525EDD1F33488DFD78AE384D91EEBAB6FA7B74D совпадает с файлом контрольной суммы. ZIP открывается, содержит 1064 записи.

## Vulnerability Hunter — область сравнения снимков

Кэш сравнения разделён по операции, активу и нормализованному CPE. Изменение CPE больше не смешивает результаты разных версий. Добавлена проверка ключа области. Core и Desktop Release собраны локально.

## Portable 0.5.0 — 044ae4c

Quality checks и Portable x64 прошли. Архив E:\AstatRadon-Portable-044ae4c\AstatRadon-0.5.0-win-x64.zip проверен по SHA-256 46C6D293BE231AD7A76F863338AD8EFA83630D29594EF83AE4768BFBDB2B7E74. В ZIP присутствует Desktop executable.

## Vulnerability Hunter — значения изменений

Сравнение снимков показывает прежнее и новое значение CVSS, EPSS и других полей, включая отсутствие данных. Значения ограничены по длине. Добавлена регрессионная проверка.

## Portable 0.5.0 — b57f24c

Quality checks и Portable x64 прошли. Архив E:\AstatRadon-Portable-b57f24c\AstatRadon-0.5.0-win-x64.zip проверен по SHA-256 6ACB5C4A73D2EB3AEB3BC6FCDF75127D165A901AADB986CFE847292290B5BC9E. Desktop executable присутствует.

## Operation Workflow — конфликты сроков

Граф показывает предварительные задачи со сроком позже зависимой задачи. Завершённые и проверенные предпосылки исключены. Предупреждение основано на загруженной выборке. Добавлены тесты и выполнена сборка Core и Desktop.

## Portable 0.5.0 — c8af2e2

Quality checks и Portable x64 прошли. Архив E:\AstatRadon-Portable-c8af2e2\AstatRadon-0.5.0-win-x64.zip проверен по SHA-256 D14B560D627E6628DE697117B24E212C72E56446C25A8041E06B954EAF92103B. Desktop executable присутствует.

## Operation Workflow — косвенные конфликты сроков

Проверка сроков проходит по цепочке незавершённых предпосылок. Циклы и повторные ссылки обрабатываются без повторного обхода. Добавлен тест косвенной зависимости.

## Portable 0.5.0 — f274cf7

Quality checks и Portable x64 прошли. Архив E:\AstatRadon-Portable-f274cf7\AstatRadon-0.5.0-win-x64.zip проверен по SHA-256 B1C05E2E2D43749619569562E995ECB41E695C106133F893986DBD2EFC7D3488. Desktop executable присутствует.

## Operation Workflow — экспорт проверки сроков

Desktop экспортирует JSON с ID операции, полнотой выборки, конфликтами, циклами и отсутствующими предпосылками. Проверка сравнивает отчёт с исходными данными. Core и Desktop собраны локально.

## Portable 0.5.0 — eb5a4ee

Quality checks и Portable x64 прошли. Архив E:\AstatRadon-Portable-eb5a4ee\AstatRadon-0.5.0-win-x64.zip проверен по SHA-256 814DC801649062B8752C13F9EB6A062B35670A75AEA04CF744D695F90E00F3DD. Desktop executable присутствует.

## BLACK OPS — клавиатурная навигация сайта

Проверка Chromium подтверждает переход по ссылке пропуска к main и дальнейший Tab внутри основного содержимого на ширинах 320, 768, 1280 и 1920 для RU/EN. Автоматическая проверка не заменяет ручную проверку экранным диктором.

Проверка Chromium также подтверждает доступные роли main, navigation, heading, link и имя ссылки пропуска в дереве доступности.

## BLACK OPS — проверка страниц объявления

Браузерная проверка RU/EN охватывает загрузку объявления, заголовок, переход к содержимому, доступные роли, ширину страницы и канонический адрес. Обе версии прошли локальную проверку.

## Black Vault — локальная проверка цепочки

Desktop пересчитывает SHA-256 цепочки для выбранного материала перед подтверждением проверки. Серверный флаг учитывается отдельно. Добавлены проверки подменённого события и другого материала. Проверка не подтверждает независимое происхождение экспорта.

## Black Vault — независимое принятие в Desktop

После проверки хешей Desktop проверяет подачу, единственное решение о принятии и различие авторов подачи и решения. Добавлены проверки отказа, самостоятельного принятия и отсутствующего решения.

## Black Vault — повторные сводки резервных копий

Повторные сводки с изменённым порядком ключей JSON или записей ключей шифрования распознаются по содержимому. Время наблюдения учитывается отдельно. Добавлен тест перестановки записей.

## Tool Engine — сравнение результатов JSON

Desktop открывает два структурно проверенных архива одной операции и показывает совпадение, первую разницу, длины и записанное время. Архивы не подписаны. Добавлены тесты сравнения и отклонения разных операций.

## Tactical Communications — проверка ссылки на материал

Перед отправкой ссылки сервер проверяет целостность цепочки Black Vault и независимое принятие материала в той же операции. Добавлена проверка маршрута.

## Operation Workflow — оставшаяся цепочка

Для выбранной задачи граф показывает наиболее длинную цепочку незавершённых предпосылок. Циклы и отсутствующие задачи не позволяют построить цепочку. Добавлены проверки завершённых и отсутствующих предпосылок.

## BLACK OPS — публичные статусы модулей

Страницы RU/EN уточняют цепочку предпосылок, проверку принятия материала перед передачей и локальную проверку повторных сводок. Проверки текста и браузера прошли; подготовлен проверенный статический кандидат. Развёртывание production не выполнялось.

## Operation Workflow — проверка сохранённого отчёта

Desktop открывает JSON проверки сроков с ограничением размера и сверяет его с текущей выборкой операции. Проверка не удостоверяет происхождение файла. Release-сборка Desktop прошла.

## Operation Workflow — порядок отчёта

Конфликты сроков сортируются по ID задачи и предпосылки. Добавлены проверки перестановки задач и зависимостей.

## Operation Workflow — привязка отчёта к снимку

Отчёт v2 содержит SHA-256 состояния задач, зависимостей, решений проверки и сроков. Проверка отклоняет изменённый снимок, даже если список конфликтов совпадает. Хеш не удостоверяет автора.

## Operation Report — ссылки в примерах кода

Проверка выводов исключает ссылки внутри парных обратных кавычек. Добавлены проверки примера кода и обычной ссылки рядом с ним.

## Operation Report — содержимое выводов

Одна ссылка без текста вывода не проходит проверку структуры итогового отчёта. Добавлены проверки пустого вывода и обычного текста со ссылкой.

## Credential Security Lab — проверка самооценки

Desktop открывает сохранённый JSON самооценки и пересчитывает производные поля. Проверка не подтверждает реальное состояние сервиса. Добавлены тесты изменения схемы и контрольного пункта. Release Desktop собран.

## Credential Security Lab — проверка структурного экспорта

Desktop сверяет сохранённый JSON с повторной оценкой предоставленных метаданных. Исходные идентификаторы и соли в отчёт не включаются. Проверка не удостоверяет происхождение данных или безопасность KDF. Release Desktop собран.

## Operation Report — полнота страниц истории

Desktop отклоняет короткую страницу версий, если она не доходит до версии 1. Добавлены проверки усечённых страниц и границы курсора.

## Operation Report — проверка страниц сообщений

Страницы сообщений с повторяющимися JSON-полями отклоняются. При отклонении курсор сохраняет исходное значение. Добавлен тест.

## Operation Report — проверка истории

История отклоняет неположительный курсор и повторяющиеся JSON-поля. Добавлены проверки границ страницы.

## Black Vault — проверка страницы пересмотра

Desktop отклоняет записи пересмотра без корректного заголовка и причины до отображения. Добавлен тест неполной записи.

## Operation Report — решения о передаче

Экспорт истории передач проверяет время, статус и основания решений до включения записей в отчёт.

## Operation Report — поля сообщений

Экспорт сообщений проверяет наличие текста, автора, времени UTC и корректной ссылки на материал перед включением страницы.

## NEMESIS — безопасный текст плана

План отклоняет скрытое форматирование Unicode, разделители строк и некорректные суррогаты в ручных полях. Добавлены проверки ссылки на доказательство.

## Operation Workflow — проверка входных данных

Граф и отчёт отклоняют некорректные сроки, статусы и зависимости перед анализом. Добавлены проверки неоднозначных дат и повреждённых ID.

## Operation Report — неполная страница задач

Некорректная страница задач помечается недоступной. Остальные разделы отчёта сохраняются.

## Operation Report — структура матрицы

Экспорт отмечает повреждённую страницу матрицы недоступной и продолжает остальные разделы.

## Operation Workflow — порядок шагов

Редактор позволяет перемещать шаги с пересчётом зависимостей. Перемещения через обязательную предпосылку отклоняются. Добавлены проверки сохранения связей и границ.

## Operation Workflow — незавершённый черновик

Перестановка доступна до заполнения текста шагов. Структура зависимостей проверяется при перемещении, полная проверка выполняется при сохранении и создании.

## Operation Workflow — сохранение черновика

Незаполненный текст можно сохранить и загрузить в JSON. Структура и безопасность текста проверяются при загрузке, полная проверка обязательна при создании процесса.

## Operation Workflow — дублирование шага

Редактор добавляет копию выбранного шага и пересчитывает ссылки на последующие шаги. Исходные зависимости сохраняются.

## Arsenal — сравнение шагов

Сравнение результатов показывает изменения операций, размеров и времени шагов цепочки преобразований.

## BLACK OPS — проверка сетки сайта

Проверка браузера контролирует перекрытие карточек и границы каталога на обеих языковых версиях.

## Operation Workflow — сверка сохранённого отчёта

После записи отчёта о сроках Desktop перечитывает файл и сверяет его с текущей выборкой. Ошибка сверки отображается отдельно.

## Digital Forensics — ручной ввод событий

Ручное добавление события проверяет название, описание и временную метку перед сохранением. Добавлены проверки недопустимых значений.

## Digital Forensics — часовой пояс события

Ручной ввод требует ISO 8601 с явным смещением или Z. Даты без часового пояса отклоняются.

## Digital Forensics — подсказка и отмена

Диалог показывает требование часового пояса. Отмена ввода описания прекращает создание события, пустое описание допускается.

## Digital Forensics — подготовленный CSV

Импорт поддерживает CSV с заголовком timestamp,summary,source. Время требует явного часового пояса, источник обязателен и остаётся непроверенным.

## Digital Forensics — пакетная сводка изображений

Desktop анализирует до 20 выбранных JPEG/PNG локально с отменой и экспортом проверяемой JSON-сводки. Имена, пути и текстовые метаданные исключены. Порядок соответствует выбору файлов.

## Digital Forensics — проверка пакетной сводки

Desktop повторно анализирует выбранные изображения и сверяет JSON с исходной сводкой с учётом порядка. Отмена поддерживается. Подлинность метаданных независимо не удостоверяется.

## Digital Forensics — сравнение наборов

Desktop сравнивает два локальных набора до 20 изображений каждый по SHA-256 с учётом повторов. Порядок не влияет на результат. Имена и текстовые метаданные не выводятся.

## Digital Forensics — экспорт сравнения наборов

Сравнение экспортируется в JSON с отпечатками обеих исходных сводок. Desktop перечитывает сохранённый отчёт и сверяет его с исходными данными. Отчёт не подписан.

## ExifTool — импорт JSON

Arsenal читает подготовленный JSON ExifTool локально. Показаны выбранные поля формата, размеров и даты. Пути, координаты и произвольные поля исключены. Происхождение отчёта требует проверки.

## ASTAT Tool Engine — ExifTool

Общий движок поддерживает проверку ввода, отмену и структурированный результат импорта ExifTool JSON. Исходные пути и координаты исключены.

## ExifTool — групповые теги

Импорт распознаёт групповые префиксы тегов, отклоняет неоднозначные поля и принимает дату только в формате ExifTool без предположения часового пояса.
