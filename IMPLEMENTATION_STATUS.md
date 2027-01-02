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

Desktop показывает передачи материала и решения в операциях назначения, доступных текущему участнику. API проверяет членство в исходной операции и фильтрует назначения по членству. Выдача ограничена 200 последними передачами. Добавлены интеграционные проверки.


## ASTAT BLACK OPS — сегменты ELF · 2026-12-25

Статический отчёт показывает адреса, размеры и заявленные права LOAD-сегментов ELF32/ELF64. Проверяется диапазон файла и соответствие точки входа сегментам. Программные заголовки ограничены 128 записями.


## ASTAT BLACK OPS — сегменты ELF · 2026-12-25

Статический отчёт показывает адреса, размеры и заявленные права LOAD-сегментов ELF32/ELF64. Проверяется диапазон файла и соответствие точки входа сегментам. Программные заголовки ограничены 128 записями.


## ASTAT BLACK OPS — флаги секций · 2026-12-25

Для PE отображаются R/W/X из характеристик секций. Для ELF отображаются W/X из флагов секций, чтение обозначается знаком вопроса, поскольку права загрузки определяются сегментами. Это статические сведения.


## ASTAT BLACK OPS — точка входа PE · 2026-12-25

Отчёт показывает RVA точки входа и проверяет однозначность её расположения в секциях. Это статическая проверка диапазонов, без запуска файла.


## ASTAT BLACK OPS — привязка хеша к снимку · 2026-12-25

Для структурного анализа PE/ELF до 16 МиБ SHA-256 и размер вычисляются непосредственно по переданному анализатору буферу. Для больших файлов сохраняется потоковое хеширование без структурного разбора. Метки времени читаются отдельно.


## ASTAT BLACK OPS — энтропия секций ELF · 2026-12-25

Статический анализ показывает энтропию файловых секций ELF в битах на байт. Общий предел обработки составляет 32 МиБ. Секции без файловых данных и секции сверх лимита остаются без оценки. Энтропия не определяет вредоносность.


## ASTAT BLACK OPS — энтропия секций PE · 2026-12-25

Статический анализ показывает энтропию секций PE в битах на байт. Общий объём вычислений ограничен 32 МиБ даже при перекрывающихся секциях. Энтропия сама по себе не определяет вредоносность.


## ASTAT BLACK OPS — проверка динамических записей ELF · 2026-12-25

Локальный статический анализ проверяет минимальный размер и целостность таблицы динамических записей ELF. Повреждённые записи отклоняются с пояснением. Добавлен тест синтетического повреждённого файла.


## ASTAT BLACK OPS — восстановление задач · 2026-12-25

Руководитель может вернуть отменённую обычную задачу в очередь. Сервер проверяет членство и права, сохраняет причину в журнале. Независимые проверки этим действием не восстанавливаются.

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

Added a local-only, bounded check for a manually pasted Tactical Review response. The user selects 1–25 allowed record IDs; the check reports whether the five prompt-required section headings are present and whether cited GUIDs all belong to the selected set. It reports structural/reference status only and does not validate facts, sources, or hypotheses. The pasted response remains in the Desktop dialog and is not sent or persisted. Public RU/EN README, module catalog and Website source disclose this limited behavior. Release build passed with 0 warnings/errors; Desktop Smoke, ServerChecks, all 12 available Website/site-tool regressions, public disclosure gate, and `git diff --check` passed. Portable x64 package: `artifacts/AstatRadon-0.5.0-blackops-tactical-review-20261223-r3-win-x64.zip`, 150,999,758 bytes, SHA-256 `087AF2FF5A7CE5BDD8925CEFBD9AEE23E44537BBE8FF6E10EF28A8BDFF320FFD`; 825 entries, launcher and startup manifest present, no PDB. GitHub Quality #1505 passed Windows Release/security/Smoke/legal/site regressions and full PostgreSQL integration.

## ASTAT BLACK OPS — Tactical Review explicit material selection · 2026-12-23

Improved the Desktop workflow so the user explicitly selects up to 25 independently accepted operation records (from the server's bounded 200-record response) before a prompt is generated. The complete bounded prompt is shown in a second step before a separate copy choice. Attachments, rejected records and pending records stay excluded; the app makes no model/network call and does not send automatically. The chooser displays the selected count and prevents selecting more than the prompt limit. Public Russian/English descriptions now state the selection and copy steps. Release solution build passed with 0 warnings/errors; Desktop Smoke, ServerChecks, all 12 available Website/site-tool regressions, and `git diff --check` passed. Portable x64 package: `artifacts/AstatRadon-0.5.0-blackops-tactical-review-20261223-r2-win-x64.zip`, 150,995,532 bytes, SHA-256 `63250D992A41C4F13DB0337666A1BF870FCAEDC11F01190C90BD727033E201D3`; package generation verified no PDB symbols. GitHub Quality #1503 passed Windows Release/security/Smoke/legal/site regressions and full PostgreSQL integration. Production website and API remain unchanged.

## ASTAT BLACK OPS — Неизменяемость журнала операций · 2026-12-23

Добавлены PostgreSQL-триггеры, запрещающие прямой UPDATE, DELETE и TRUNCATE записей аудита BLACK OPS; каскадная очистка при удалении всей операции поддерживается. Полная PostgreSQL API-интеграция подтвердила запреты и сохранность записи, а также прошла сценарии гонки отзыва разрешения, IDOR, MFA и ролей. Release solution build прошёл без предупреждений и ошибок; ServerChecks и Desktop Smoke прошли; синтаксис PowerShell и diff checks прошли. Все 66 Website regression scripts теперь проходят. Исторический публичный changelog очищен от временных сведений о сборках и развертывании, пользовательские описания сохранены. Portable x64 архив artifacts/AstatRadon-0.5.0-blackops-audit-immutable-20261223-r2-win-x64.zip: 150 987 551 байт, SHA-256 15282C1FC1C9DFD11DB4CEC5DC245CE42D8C00F0654FD2C55EA1FCBCECAA89C3, 825 элементов, launcher и files.tsv manifest на месте, PDB нет; launcher --inspect прошёл. Триггеры защищают от обычной роли приложения, но владелец/суперпользователь может изменить схему или отключить их. Production API и опубликованный сайт не менялись.

## ASTAT BLACK OPS — Responsible incident handoff · 2026-12-23

Added the lead-only `responsible_handoff_v1` template: five sequential, audited tasks verify authority and recipient, record a reviewable timeline and hashes, separate facts from hypotheses, minimize personal data, and require independent package review. The template sends no messages, exports no materials, and collects no device data. Desktop exposes it within an active operation; server-side role, capability, and audit checks remain required. Release solution build completed with 0 warnings/errors; ServerChecks, Desktop Smoke, all 78 Website/site-tool regressions, API integration-script syntax, and `git diff --check` passed. Portable x64 archive: `artifacts/AstatRadon-0.5.0-blackops-responsible-handoff-20261223-r1-win-x64.zip`, 150,964,417 bytes, SHA-256 `C8594BD09A3EA33E796DD80ECE23673D9722A3D2505B0CD874608ADECE9D36E6`, 825 entries, manifest and launcher present, no PDB; launcher `--inspect` passed. GitHub Quality [#1460](https://github.com/AstatRadon/AstatRadon/actions/runs/51382405847) passed Windows Release/regressions and full PostgreSQL integration, including the new template. Russian and English Website source and READMEs were updated; production API and hosted Website remain unchanged.

## ASTAT BLACK OPS — Local YARA static scan · 2026-12-23

Added a local Arsenal scan using the official YARA 4.6.0 Windows x64 executable (upstream ZIP SHA-256 `5E7124F173ED442458429AC0F79A4DB2C024CC183C595737D477A7575D81E6DC`; BSD-3-Clause license notice bundled). It accepts one sample and one standalone UTF-8 `.yar`/`.yara` source file, refuses compiled rules and `include`, and applies 100 MiB sample, 1 MiB rules, 15-second engine, 20-second process, and 1,000 matched-rule limits. The report includes SHA-256 for sample and rules, and both files are opened read-only during scanning. Samples are never executed or uploaded. Output treats YARA matches as rule observations, not a malware verdict. Added positive/negative synthetic scan tests and an include refusal check. Desktop Release build and the complete 219-check Desktop Smoke suite passed locally, including matched/no-match and hash-verification behavior; all 66 Website and 12 site-tool regressions passed. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-yara-20261223-r6-win-x64.zip`: 150,962,120 bytes, SHA-256 `A20F7A68555584EAC96D2805DDA8AEC39DFC71272672D1243215E91AB0AE7C55`, 825 entries, YARA and license included, launcher/manifest present, no PDB files. GitHub Quality [#1453](https://github.com/AstatRadon/AstatRadon/actions/runs/51365252049) and [#1454](https://github.com/AstatRadon/AstatRadon/actions/runs/51370773648) passed Windows and full PostgreSQL integration. CI for the hash-report follow-up is pending. Operation-linked YARA results, curated rule updates, and isolated analysis remain unimplemented; production and deployed website are unchanged.

## ASTAT BLACK OPS — Vulnerability Hunter CISA KEV enrichment · 2026-12-23

The operation-scoped exact-CPE lookup now joins NVD-returned CVE IDs to the shared normalized CISA KEV catalog (15-minute cache), alongside FIRST EPSS. The API returns per-CVE known-exploited status and bounded catalog dates/ransomware-use metadata. Consent names NVD, FIRST EPSS, and CISA; absence from KEV is explicitly not proof of safety. CISA unavailability is isolated and does not discard NVD/EPSS data; a no-CVE result is marked not applicable. Desktop results and saved hypothesis summaries include these distinctions. RU/EN README and public site copy and regressions are updated. Release solution build passed with 0 warnings/errors; ServerChecks, Desktop Smoke, all 66 Website tests, all 12 site-tool tests, API integration script syntax, and diff checks passed. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-vulnerability-kev-20261223-r1-win-x64.zip` is 149,763,665 bytes, SHA-256 `8D318D8F4C45326B25E26394DCBE347933D0D8CF4EE8809B728F6C7EC43C2624`, with 821 entries, startup launcher, Desktop executable, and no PDB. GitHub Quality [#1448](https://github.com/AstatRadon/AstatRadon/actions/runs/51358857013) passed Windows build, ServerChecks, Desktop Smoke, legal release gate and Website regressions; PostgreSQL authorization integration also passed. No production service or live site has changed.

## ASTAT BLACK OPS — Operation Report read-time integrity · 2026-12-23

Server report history now recomputes SHA-256 for each returned version using constant-time digest comparison. A mismatch fails the full history response with HTTP 409 and no report content; verified records carry an explicit `integrityVerified` field. PostgreSQL integration now tampers with a disposable report row, checks the fail-closed response, restores the exact content, and confirms verification succeeds again. Module 20 remains partial: this detects content/hash divergence but does not prove completeness or provide certified external preservation. Release build (0 warnings/errors), ServerChecks, Desktop Smoke, all 66 Website regressions, all 13 site-tool regressions, PowerShell integration-script syntax, BLACK OPS disclosure regression, and `git diff --check` passed. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-report-read-integrity-20261223-r1-win-x64.zip`: 149,762,647 bytes, SHA-256 `310489707756CB7CA9AF9D7E0D9344B316310CD4248C6310294AA1AAE59E0C3B`; 821 entries, launcher and startup manifest present, no PDB. PostgreSQL tamper/restore integration is pending GitHub CI; production is unchanged.

## ASTAT BLACK OPS — Forensic acquisition workflow · 2026-12-23

Added the fifth lead-only server workflow template, `forensic_acquisition_v1`, with five dependent steps covering authority and scope, initial state and provenance fields, original/copy SHA-256 comparison, transfer records, and independent review. The established route creates tasks, dependency edges, and append-only operation audit events in one transaction. Desktop exposes the template. The wording explains that a matching hash establishes byte equality only, not provenance or time, and the workflow does not acquire device data or establish legal admissibility. Updated English and Russian README, module catalogs, public BLACK OPS pages, ServerChecks, Desktop Smoke, and PostgreSQL API integration assertions. Release solution build succeeded with 0 warnings/errors; ServerChecks, Desktop Smoke, all 66 Website regressions, all 13 site-tool regressions, PowerShell integration-script parsing, and `git diff --check` passed. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-forensic-acquisition-20261223-r1-win-x64.zip`: 149,762,586 bytes, SHA-256 `5AB955F064F09225C82C97DD9D1BA14A458FCB00E0991E802485B14BF62051AD`; 821 entries, launcher and startup manifest present, no PDB. GitHub Quality [#51335260215](https://github.com/AstatRadon/AstatRadon/actions/runs/51335260215) passed Windows Release/regression and PostgreSQL integration. No production service or live site has changed.

## Administration Overhaul — Audit category filtering · 2026-12-23

Added a source-category filter to the Website Control Center Audit Center and readable category names in both the table and event details. The backend accepts only bounded source keys and applies the selection as a parameterized filter before pagination; Website and API-served assets and compressed variants are synchronized. Added regression checks for all three audit sources and a PostgreSQL integration assertion for role-change-only results and oversized-key rejection. All 79 Website/Control Center regressions pass; the PowerShell API integration script parses. Release solution build completed with 0 warnings/errors, ServerChecks and Desktop Smoke passed. Portable x64 archive artifacts/AstatRadon-0.5.0-audit-category-20261223-r3-win-x64.zip (149,762,386 bytes, SHA-256 0AC988036B6C60D4C30ABAE3D2C234711CDB008B657B834AFC01CF8846567C03; 821 entries, launcher present, no PDB). GitHub Quality run [#51332285400](https://github.com/AstatRadon/AstatRadon/actions/runs/51332285400) passed Windows Release/regression and PostgreSQL integration. Live website and production API remain unchanged.

## Administration Overhaul — Audit export completeness · 2026-12-23

The Control Center CSV export now retains the audit event ID and category (source) along with its displayed fields. The Audit Center description explicitly says that CSV/JSON export only the current authorized results page. CSV quoting and spreadsheet-formula mitigation remain in place. Website and server-hosted Control Center assets are synchronized with refreshed compressed variants and a cache-busted script URL. The focused Audit Center regression and all 66 Website regression checks passed. Release solution build completed with 0 warnings/errors; ServerChecks and Desktop Smoke passed. Portable x64 archive `artifacts/AstatRadon-0.5.0-audit-export-20261223-r1-win-x64.zip` is 149,762,381 bytes, SHA-256 `06CF8696DB6FCC3A93D5A28A849A09D153936A5955C6B8EFAAE33EB382F170EC`, 821 entries with launcher and no PDB. The live site and production API were not changed.

## ASTAT BLACK OPS — Attack Surface asset revisions · 2026-12-23

Operation members with `EditSurface` can revise an existing in-scope asset assessment while the operation is active. Asset identity and scope remain fixed; details, classification, confidence, and source can change. PostgreSQL stores prior and new values in a separate append-only revision table, and one transaction updates the current asset and adds the operation audit event. Members with `ReadSurface` can view revision history only for an asset bound to the same operation. Desktop exposes edit and history actions; RU/EN README, module documentation, and public pages describe the partial status and the continuing absence of automated scanning. Release build (0 warnings/errors), ServerChecks, Desktop Smoke, API route inventory (86 Community / 132 Program), API test script syntax, all 12 Website tests, and diff checks passed. GitHub Quality [#1378](https://github.com/AstatRadon/AstatRadon/actions/runs/51258987540) passed both Windows Release/security/Smoke/legal/Website checks and PostgreSQL API integration. The integration verified revision persistence, current assessment updates, operation audit, foreign-operation history denial, and closed-operation write denial.  portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-surface-revisions-20261223-r1-win-x64.zip` is 149722072 bytes, SHA-256 `24E8477944B5D1851FAFC3351447118DCC30CF81AFF5CD4A4CBB8E7172FFDF25` (821 entries, launcher and startup manifest present, no PDB).

## ASTAT BLACK OPS — Operation-scoped NVD CPE lookup · 2026-12-23

Connected the NVD CPE applicability lookup to an exact manually recorded technology asset in an active operation. The API requires operation membership, `UseTools`, explicit confirmation before the exact CPE is sent to public NIST NVD, exact CPE 2.3 product/version validation, and records successful lookups in operation audit history. Desktop now shows the external disclosure before sending. RU/EN public pages and regression text reflect the limits: a match is only a hypothesis and does not prove a vulnerable installation. Added API integration probes for missing consent, wildcard CPE, and cross-operation asset binding, plus route and client/UI source guards. Release solution build, ServerChecks, Desktop Smoke, all 12 site-tool checks, API probe inventory (86 Community / 130 Program), API script syntax and `git diff --check` passed. GitHub Quality [#1375](https://github.com/AstatRadon/AstatRadon/actions/runs/51256135933) passed Windows Release/security/Smoke/legal/Website checks and the complete PostgreSQL API integration, including the missing-consent, wildcard-CPE, and cross-operation asset-binding assertions. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-scoped-cpe-review-20261223-r1-win-x64.zip` is 149719701 bytes, SHA-256 `5F5FD891C2D332C01327FC8E38F5CD290285BA7B679F3DE39E1B3881CD66ECC4` (821 entries, launcher and startup manifest present, no PDB). Production was not deployed.
## ASTAT BLACK OPS — Target Matrix independent link review · 2026-12-23

## ASTAT BLACK OPS — Scope-bound PTR reverse DNS · 2026-12-23

Network Recon adds passive PTR lookup for an exact public IP in an active operation's declared scope. The server requires current operation membership and `UseTools`, constructs IPv4/IPv6 reverse DNS names, uses bounded DNS-over-HTTPS responses, caps returned records, and audits successful lookups. Desktop states that PTR is a DNS association and not proof of ownership, service availability, or attribution. Added route, client/UI, reverse-name, and out-of-scope integration checks, plus RU/EN README and public module source updates. Release build (0 warnings/errors), ServerChecks, Desktop Smoke, all 78 Website/site-tool regressions, API route inventory (86 Community / 133 Program), API integration-script syntax, and diff checks passed. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-ptr-20261223-r1-win-x64.zip`: 149724087 bytes, SHA-256 `83098EA31B0578624E612F2E841ECE77B1ED0102CC70DA1DCAB2A865EB4D388C` (821 entries, one launcher, startup manifest present, no PDB). GitHub Quality [#1383](https://github.com/AstatRadon/AstatRadon/actions/runs/51264809874) passed both Windows release/regression and PostgreSQL integration jobs. Public site source is updated; production and hosted website remain unchanged.

## ASTAT BLACK OPS — Black Vault declared digest binding · 2026-12-23

Black Vault now binds a material's optional declared SHA-256 to its attachment. The atomic server insert requires `item.sha256` to be null or equal the server-computed attachment digest. A mismatch returns HTTP 409 before ciphertext, custody, or operation audit rows are written. PostgreSQL integration coverage submits a material with a known digest, confirms a mismatching attachment leaves file and custody tables unchanged, then confirms the matching attachment succeeds. Release build passed with 0 warnings/errors; ServerChecks, Desktop Smoke, all 78 Website/site-tool regressions, API route inventory (86 Community / 133 Program), PowerShell syntax, and public disclosure checks passed. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-vault-digest-bind-20261223-r1-win-x64.zip`: 149724142 bytes, SHA-256 `7F96C9E016D0084E5022CFF34E262CF620A1980477E06FCC15E6987D7A02222D` (821 entries, launcher and startup manifest present, no PDB). GitHub Quality [#1385](https://github.com/AstatRadon/AstatRadon/actions/runs/51267068925) passed both Windows release/regression and PostgreSQL integration jobs. Public site source is updated; production remains unchanged.

Extended the dedicated ReviewMatrix capability to one-time independent review of directed links. A different operation member may accept or reject a pending link with a reason; the author cannot review their own link, completed decisions cannot be overwritten, and closed or cross-operation records are denied. Review state remains distinct from the original classification and is returned by the matrix API. The write and append-only audit event commit transactionally. Desktop shows pending/accepted/rejected state and offers a review action. Additive PostgreSQL fields and a state constraint, API integration assertions, route classification (86 Community / 129 Program), ServerChecks, Desktop Smoke, and RU/EN public source status were updated. Release solution build passed with 0 warnings/errors; ServerChecks, Desktop Smoke, all 12 site tool regressions, route inventory, and the Target Matrix disclosure regression passed. Full PostgreSQL integration passed in GitHub Quality [#1372](https://github.com/AstatRadon/AstatRadon/actions/runs/51253010557), including self-review denial, independent review persistence, repeat-review denial, cross-operation link-ID denial, and audit history. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-matrix-link-review-20261223-r1-win-x64.zip` (149,719,326 bytes; SHA-256 `0FA7A498696D0F91E6C888C0DF08E5D8F769CAFCC5EB046BC91BBD2B3E3BF468`; 821 entries, launcher and `files.tsv` manifest present, no PDB). Public website source is updated; live publication remains gated by Terms/Privacy approval. Production is unchanged.


Added a member-scoped, one-time review route for Target Matrix entities, gated by the separate `ReviewMatrix` account capability. A different operation member can accept or reject a pending entity with an 8–1000 character reason; authors cannot review their own entries, closed operations reject review, completed reviews cannot be overwritten, and the decision/reason/reviewer/time are returned separately from the author's original fact/hypothesis/lead classification. The write and append-only operation audit event commit transactionally. Desktop exposes the review action and distinguishes pending, accepted, and rejected states without changing the author's classification. Added an additive PostgreSQL state constraint and operation-scoped route probes. Release solution build passed with 0 warnings/errors; ServerChecks and Desktop Smoke passed; all 78 Website regressions passed; route inventory (86 Community / 128 Program), API integration-script syntax and git diff --check passed. GitHub Quality [#1369](https://github.com/AstatRadon/AstatRadon/actions/runs/51250941714) passed Windows Release/security/Smoke/legal/Website checks and the complete PostgreSQL API integration, including self-review denial, independent approval persistence, repeat-review denial, and audit history. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-target-matrix-review-20261223-r1-win-x64.zip` (149,718,408 bytes; SHA-256 `4F6BC27E2980D9DBEAA6BDAC0393C20370D88A11D6F85D9332DCF6D84385FD0C`; 821 entries, launcher and startup manifest present, no PDB). Website live publication remains gated by unapproved Terms/Privacy; no gate was bypassed. Production is unchanged.

## ASTAT BLACK OPS — Vulnerability-triage workflow template · 2026-12-23

Added the second reusable Operation Workflow sequence, `vulnerability_triage_v1`. A lead can create five server-side tasks in order: verify operation scope and asset; record exact CPE/version provenance; check CVE applicability conditions; record CVSS/CISA KEV/FIRST EPSS context with their limits; and conduct an independent review. The API creates tasks, prerequisite edges, and audit entries transactionally, and rejects unknown templates, non-leads, and closed operations. Desktop exposes the action. RU/EN BLACK OPS docs and public pages describe both templates and state that no vulnerability presence is automatically confirmed and no exploit is run. Local Release solution build succeeded with 0 warnings/errors; ServerChecks and Desktop Smoke passed; all 78 Website regressions passed; route inventory (86 Community / 127 Program), PowerShell parse, and diff checks passed. GitHub Quality [#1366](https://github.com/AstatRadon/AstatRadon/actions/runs/51248535012) passed Windows Release/security/Smoke/legal/Website checks and the complete PostgreSQL API integration, including the new five-task dependency and audit assertions. Portable x64 archive $archive (149717342 bytes, SHA-256 $h, 821 entries, launcher and startup manifest present, no PDB). Website live publication remains blocked by the current Terms/Privacy legal approval gate; no gate was bypassed. Production remains unchanged.

## ASTAT BLACK OPS — Cross-operation read isolation checks — 2026-12-23

Added negative object-level read probes for foreign material comments, custody history, and encrypted attachment bytes. The test caller belongs to both operations, isolating the check to resource-to-operation binding. PowerShell syntax and diff checks pass. PostgreSQL integration is not locally available in this checkout, so these assertions still require the GitHub Quality integration job before they can be marked passed. Production remains unchanged.

Added nine additional membership-denial probes across the operation-scoped collection reads using a valid specialist assigned only to the other test operation. These assertions are added but not runtime-verified because no isolated PostgreSQL test environment or GitHub Actions run is available yet.

Verification: full Release solution build succeeded with 0 warnings/errors; ServerChecks, Desktop Smoke, all 12 Website/site-tool checks, API route inventory (86 Community/127 Program), PowerShell syntax, and diff checks passed. The PostgreSQL integration suite was not run locally, and GitHub reports no workflow run/status checks for the last two commits. No production service or live site changed.

## ASTAT BLACK OPS — Authorization race and IDOR checks — 2026-12-23

The authorization guard now holds shared database locks on BLACK OPS access, account, and MFA records until the HTTP response completes. This serializes in-flight protected requests against role/capability revocation and account suspension/deletion. A deterministic PostgreSQL regression reproduces the former time-of-check/time-of-use race and verifies that a waiting task mutation receives 403 after revocation commits and does not change task state. Connection cleanup covers transaction-start and transaction-finalization failures. RU/EN BLACK OPS repository and public source pages disclose the behavior. Full PostgreSQL integration passed, including this regression; Release build had 0 warnings/errors; ServerChecks, Desktop Smoke, all 78 Website/site-tool regressions, and `git diff --check` passed. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-access-revocation-20261223-r4-win-x64.zip`: 149,713,392 bytes, SHA-256 `2DF7D6DC779D6104DA8476116FE1050D1E9C9EF976538DA5C3C1655442E19B3D`, 821 entries, one launcher, startup manifest present, no PDB files. Full IDOR/BOLA route coverage remains incomplete; no production service or live site was changed.

## BLACK OPS checkpoint · Cross-operation object isolation · 2026-12-23

Added 13 PostgreSQL negative checks for identifiers from a second operation across task mutation/dependencies, material discussion/custody/encrypted attachment/review, matrix links, and approval decisions. The fixture includes a genuinely encrypted foreign attachment; denied reads and rekey attempts are therefore checked against existing data. The suite also verifies affected foreign records remain unchanged. The full PostgreSQL integration suite passed. Full independent IDOR/BOLA route coverage remains open. This test-only increment does not change the portable package.

Extended the isolated PostgreSQL API suite with two simultaneously active BLACK OPS operations. A member of operation A attempted to rebind a task and a material identifier from operation B through operation A URLs; the task mutation was denied with 403 and material discussion lookup returned 404. The records remained scoped to their owning operation. This adds targeted evidence for cross-operation object isolation; the full independent IDOR/BOLA matrix remains open. A deterministic concurrent capability-revocation regression now also passes. No production data changed.

## CI follow-up · Public release title and clean Windows build · 2026-12-23

GitHub Quality #1347 passed the PostgreSQL integration job, including the full API suite, but the Windows job rejected the public changelog because the product release title was no longer the first line. Restored that required title and moved this increment below it. The clean local Release rebuild now has 0 warnings/errors; this also resolves two CsWinRT1032 warnings from fixed-shape user table columns. The public disclosure test, all Website/site-tool regressions, ServerChecks, Desktop Smoke, API route inventory (86/127), and `git diff --check` pass locally. GitHub Quality #1348 passed both Windows release/regression and PostgreSQL integration jobs. No production service or live site was changed. GitHub Quality [#1354](https://github.com/AstatRadon/AstatRadon/actions/runs/51235590211) passed Windows Release/security/Smoke/legal/Website checks and the PostgreSQL integration job.
## BLACK OPS checkpoint · Intelligence Transfer discussion · 2026-12-23

Added operation-member discussion to each material. The append-only comments API requires ReadMaterials plus current operation membership to read, and SubmitMaterials plus membership and an open operation to write; writes lock the operation and commit the comment and metadata-only audit entry together. Blank and over-3000-character comments are rejected. Desktop shows a material discussion feed and comment composer. RU/EN BLACK OPS pages and GitHub descriptions now accurately distinguish comments from the evidence custody chain and disclose the existing single encrypted attachment limit. Full PostgreSQL integration passed (member read/write, nonmember 403, blank 400, audit record); Release build had 0 warnings/errors, ServerChecks, Desktop Smoke, all website/site regressions and API route inventory (86 Community / 127 Program) passed.  Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-material-comments-20261223-r2-win-x64.zip`: 149,715,310 bytes, SHA-256 `5BE156B98800E3718E05F4BA17C298D6DF48652C0E4A204B9C881C138C19F034`, 821 entries, one launcher, startup manifest present, no PDB files. Live Website candidate preflight refused publication because Terms/Privacy is still marked unapproved; source edits are ready but the live site is unchanged. No production service was changed.
## ASTAT BLACK OPS — Black Vault encrypted attachment API · 2026-12-22

Black Vault now accepts one attachment per operation material through member- and SubmitMaterials-protected upload, and serves it back only to a current member with ReadMaterials. The API limits plaintext to 1.5 MiB, checks an optional caller digest against the server-computed SHA-256, encrypts content and filename separately with AES-256-GCM and purpose/material-bound associated data, stores only nonce/tag/ciphertext plus digest/size, and audits upload and successful download. Missing or malformed distinct `Security:BlackVaultEncryptionKey` fails closed with 503. Desktop now offers file selection for upload and destination selection for download with a client-side SHA-256 check before saving. Server key provisioning and recovery/rotation, file event inclusion in the material custody chain, backup/restore, external anchoring, and immutable audit remain open. Local Release solution build passed with 0 warnings/errors; ServerChecks, Desktop Smoke, all 66 Website checks and 12 site-tool checks passed. Route inventory maps 86 Community and 122 Program routes, and API test syntax passed. GitHub Quality [#1318](https://github.com/AstatRadon/AstatRadon/actions/runs/51194761660) passed Windows Release/security/Smoke/legal/Website checks and PostgreSQL integration, including attachment upload/download and access denial. README, module catalogues and bilingual BLACK OPS page sources were updated. Portable x64 package: `artifacts/AstatRadon-0.5.0-blackops-vault-attachments-20261223-r1-win-x64.zip`, 149,710,717 bytes, SHA-256 `4CE93E14F7D64FE0F07BB784337DCD8697E7B9CA6DB8FE708CD4C93ADE7CD14B`, 821 entries, one launcher, startup files manifest present, no PDB files. Production remains unchanged.

## ASTAT BLACK OPS — Black Vault encryption foundation · 2026-12-22

Added a server-side AES-256-GCM primitive for future Black Vault evidence payloads. Encryption requires a separately supplied, strict 32-byte Base64 key; each payload receives a random 96-bit nonce and 128-bit authentication tag, and the material UUID plus format version are authenticated as associated data. ServerChecks verifies byte-for-byte round trip and rejects a different material ID, modified payload, malformed key, and wrong-length key. This is a tested cryptographic foundation only: no API upload/download, encrypted database storage, server key provisioning, key rotation/recovery, backup, or external custody anchor is implemented yet. Release ServerChecks build passed with 0 warnings/errors and the ServerChecks suite passed. Production remains unchanged.

## ASTAT BLACK OPS — Black Vault custody chain increment · 2026-12-22

Added an operation-scoped append-only metadata chain for submitted materials and separate lead review decisions. The chain uses canonical event fields and SHA-256 links, commits alongside material/audit writes, and exposes a membership- and ReadMaterials-protected endpoint that recomputes integrity. ServerChecks validates a healthy two-event chain and rejects modified or reordered events. PostgreSQL integration confirms submission/review records, chain verification, and denial to a nonmember. Desktop offers per-material verification; the confidential operation report now records each material's verification result, event count, final hash, or an explicit unavailable/failure note. This is tamper-evident metadata only: no evidence bytes are uploaded/stored server-side, local DPAPI encryption remains device-bound, and backups, external anchoring, and immutable storage against database compromise are not implemented. Full solution Release build passed with 0 warnings/errors, ServerChecks, Desktop Smoke, all 66 Website regression scripts, all 12 site tool checks, API integration script syntax, and route inventory (86 Community / 120 Program). GitHub Quality [#1312](https://github.com/AstatRadon/AstatRadon/actions/runs/51187873078) passed Windows Release/security/Smoke/legal/Website checks and PostgreSQL API integration, including route auth and chain validation. Portable archive: `artifacts/AstatRadon-0.5.0-blackops-vault-report-custody-20261222-r7-win-x64.zip`, 149,708,350 bytes, SHA-256 `F018FB4FAB5EDB0D0764F3101C30D7B7A1EE3F4906036CF0ABDAD68DD48DFD62`, 821 entries, one launcher, startup files manifest present, no PDB files. Production remains unchanged.

## ASTAT BLACK OPS — Operation report versions · 2026-12-22

Operation leads can save a generated confidential Markdown snapshot as an append-only version, serialized under the operation row lock. The server records operation/version, content, SHA-256 over UTF-8 bytes, author, timestamp, and required reason; creation is audited. Members with ViewOperations can read and export the latest 20 versions. Desktop provides server-save and version-history actions. Hashes identify the received text but do not establish completeness, truth, or legal validity; certified evidence preservation remains unimplemented. Release build passed with 0 warnings/errors, ServerChecks, Desktop Smoke, all 66 Website tests, API script syntax, route inventory (86 Community / 114 Program), and diff checks. GitHub Quality [#1284](https://github.com/AstatRadon/AstatRadon/actions/runs/51149834996) passed Windows Release/security/Smoke/legal/Website checks and full PostgreSQL integration, including nonmember denial, sequential versions, exact contents/hashes, reverse-ordered history, and audit entries. The initial #1281/#1282 runs exposed and led to fixes for nonmember access and a nested PowerShell array assertion. Portable archive: `artifacts/AstatRadon-0.5.0-blackops-report-versions-20261222-r4-win-x64.zip`, 149,699,521 bytes, SHA-256 `7052A684A0B649A1C39CA869820D4012AD51689B0019C7BFA565A3738BFE6226`, 821 entries, launcher present, no PDB files. Production is unchanged.

## ASTAT BLACK OPS — Attack Surface Analyzer inventory increment · 2026-12-22

## ASTAT BLACK OPS — Operation task sequencing · 2026-12-22

Added operation-scoped task prerequisites. Operation leads can define a dependency on another task in the same operation; the server rejects cross-operation/self references, duplicate edges, and cycles, and writes accepted edges to operation history. Task listings expose prerequisite IDs, the Desktop resolves them to task titles and the local report includes the sequence. A task cannot move to `in_progress` until every prerequisite is `done`; cancelled or still-open prerequisites remain blocking. The dependency table is additive and cascades only with its parent operation/tasks. Release build passed with 0 warnings/errors, ServerChecks, Desktop Smoke, all 77 Website/tool regressions, API script syntax, route inventory (86 Community / 112 Program), and diff checks. GitHub Quality [#1279](https://github.com/AstatRadon/AstatRadon/actions/runs/51141820988) passed Windows and PostgreSQL jobs, including the dependency workflow probes. The run first caught a stale API-test inventory assertion (111 instead of 112); corrected in `5f043c2` and verified by #1279. Refreshed portable archive `artifacts/AstatRadon-0.5.0-blackops-task-sequence-20261222-r2-win-x64.zip`: 149,696,586 bytes, SHA-256 `1FC3153D26980F5F18078177D676318F3EF433F687D15DAD8E0BC811E620FDF9`, 821 entries, 543 Desktop payload files, launcher and startup manifest present, no PDB files. Production remains unchanged.

## ASTAT BLACK OPS — Current approval lifecycle · 2026-12-22

Draft activation now checks only the most recently requested independent review; an older approval can no longer override a newer rejection. The operation row is locked before checking or creating an approval request, and the server rejects a second request while one is pending. PostgreSQL integration coverage verifies duplicate-pending denial, rejection superseding an earlier approval, and activation after a fresh approved request. Local Release build passed with 0 warnings/errors, ServerChecks, Desktop Smoke, all 77 Website/tool regressions, API script syntax, route inventory (86 Community / 111 Program), and `git diff --check`. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-approval-latest-20261222-r1-win-x64.zip`: 149,693,752 bytes, SHA-256 `4462C0550667334A396B869557C826B5FFA892761A4F755B03E8CFDA86F14F9C`, 821 entries, 543 Desktop payload files, launcher and startup manifest present, no PDB files. GitHub Quality [#1274](https://github.com/AstatRadon/AstatRadon/actions/runs/51135615350) passed Windows and PostgreSQL jobs. Production remains unchanged.

## ASTAT BLACK OPS — Separate account capabilities · 2026-12-22

Implemented separate account-level permissions for operation/member management, material reading/submission/review, matrix reading/editing, surface reading/editing, tasks, approvals, and `UseTools`. Owner-only assignment requires password plus MFA step-up, active eligible membership, a reason, audit entries with before/after capability arrays, and target session revocation. Membership revocation clears the capability set and records that change. Server module routes now enforce the corresponding capability while retaining BLACK OPS role, MFA, account-state, operation membership, and existing workflow-role checks. Desktop offers per-capability assignment and displays current grants. `UseTools` is only a grantable permission; no executable BLACK OPS tool or run audit is available yet. Local Release build passed (0 warnings/errors) and ServerChecks passed, including validation of known/unknown capability names and route guard inventory. PostgreSQL integration is unavailable locally. Website source and bilingual documentation were updated; deployed `dist/` and production were not changed. Verification complete: Desktop Smoke passed, all 66 Website tests passed, ServerChecks passed, and git diff --check passed. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-capabilities-20261222-r1-win-x64.zip` is 149684263 bytes (SHA-256 `9372428A80163ED3D0B02C61172A20AA5F10EC75487FA323E1B961D9A6298F3A`, 821 entries, 543 Desktop payload files, manifest hashes all match, launcher included, no PDB). A temporary Windows PowerShell 5 invocation could not parse the existing UTF-8 no-BOM release script; rerunning the same build with PowerShell 7 succeeded without editing that script. PostgreSQL integration is not available locally. Production was not touched.

Added operation-scoped manual inventory for domains, technologies, services, certificates, and configurations. Creation requires BLACK OPS access, operation membership, an active operation (activation requires the existing independent approval), and an exact case-insensitive match to an authorized-scope item separated by comma, semicolon, or newline. Records retain description, source reference, fact/hypothesis/lead classification, confidence, and actor/time audit. Desktop lists and creates inventory records; it does not scan networks or verify assets. Release build (0 warnings/errors), ServerChecks, Desktop Smoke, API script syntax, Website regressions (76), and route inventory (86 Community/103 Program) passed locally. PostgreSQL integration CI is pending; no deployment was made.

## ASTAT BLACK OPS — Target Matrix first increment · 2026-12-22

Added operation-scoped entity and directed-link storage, member-authorized GET/POST APIs, Desktop forms and listings, and operation-history events. Members can label entities and relationships as fact, hypothesis, or lead, set confidence, and record source context. The server requires both linked entities to belong to the same operation and rejects writes to closed operations. This is a manual graph; labels and confidence remain user claims, with no external lookups or automatic verification. Release build (0 warnings/errors), ServerChecks, Desktop Smoke, API script syntax, Website regressions, and route inventory (86 Community/101 Program) pass locally. GitHub Quality run [#1222](https://github.com/AstatRadon/AstatRadon/actions/runs/51064832568) passed the complete PostgreSQL integration and Windows Release/security/Smoke/legal gate/Website regression suite. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-target-matrix-20261222-r2-win-x64.zip` is built and inspected: 149,664,639 bytes, SHA-256 `34F7D0859288C8EC38D2AF69CDE41C5C2B84C81AFE6CE8AF6347AAD38D9D1263`, 821 entries, launcher present, no PDB files, and 544 Desktop payload files. Production Website/API/database were not changed.

## ASTAT BLACK OPS — Intelligence Transfer metadata records · 2026-12-22

Added operation-scoped text records in PostgreSQL/API and Desktop. A member can submit a source label/reference, summary, confidence (1–5), fact/hypothesis/lead classification, and optional SHA-256. The operation lead can accept or reject a pending record with a reason; submitters cannot review their own records. Membership checks, closed-operation checks, validation, no-store responses, and audit entries are enforced by the server. No file upload or automatic reference fetching occurs. The RU/EN public pages and BLACK_OPS catalogue now identify this as partial and state the file-transfer limits. Full Release solution build succeeded with zero warnings/errors; ServerChecks, Desktop Smoke, all 66 Website regression scripts, route inventory (86 Community/98 Program), API integration-script syntax, and diff checks passed locally. The portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-materials-20261222-r2-win-x64.zip` was built and inspected: 149,655,721 bytes, SHA-256 `5EB175E78145B951B87EA8BDC7172A228BEE97F759D0BB1D56146FACF453CEA5`, 821 entries, launcher present, no PDB files, and 544 Desktop payload files. GitHub Quality run [#1217](https://github.com/AstatRadon/AstatRadon/actions/runs/51059662196) passed Windows Release/security/Smoke/legal gate/Website regressions plus the complete PostgreSQL integration, including material submission, nonmember denial, nonlead denial, lead review and audited result. The preceding run found and caught a stale review-action flag; the fix is included in this archive. No production Website/API/database was changed.

## ASTAT BLACK OPS — Operation Center dual review · 2026-12-22

Added additive approval storage and protected GET/request/decision endpoints. A lead may request a reasoned review only for a draft. A separate non-lead operation member can approve or reject with a reason; the requester cannot decide their own request. Draft-to-active requires an approved decision. Request, decision, and activation are recorded in the operation history, and Desktop now displays requests and permitted reviewer actions. Full Release solution build succeeded with zero warnings/errors; ServerChecks, Desktop Smoke, all 65 Website regression scripts, route inventory (86 Community/95 Program), and `git diff --check` passed. GitHub Quality run [#1214](https://github.com/AstatRadon/AstatRadon/actions/runs/51056045692) passed Windows Release/security/Smoke/legal gate/all Website checks and the complete PostgreSQL integration, including independent approval, self-approval denial, audited decision, and activation enforcement. No production Website/API/database was changed. Portable x64 archive built and inspected: `artifacts/AstatRadon-0.5.0-blackops-approvals-20261222-r2-win-x64.zip`, 149,655,264 bytes, SHA-256 `B0EA4866F4CA54D174EE5371DBB6C651881962001F0766C7DDAA540F4DF9A358`, 821 entries, launcher present, no PDB files. Remote CI verification passed in run #1214.

## ASTAT BLACK OPS — Operation Center status workflow · 2026-12-22

Extended the member-scoped workflow with server-controlled status transitions and operation history. Only a member with `lead` role may change status. Accepted transitions are draft→active/closed, active→paused/closed, and paused→active/closed; every change requires a reason and commits the state update plus audit entry in one transaction. Any assigned member may read history; unassigned users are denied. Desktop now exposes permitted transitions and history, and public RU/EN copy reflects the partial implementation. The isolated API suite covers create/list/history, active and closed transitions, rejection of a closed→active transition, and guest/nonmember denial. Release build (0 warnings/errors), Desktop Smoke, ServerChecks, all 65 Website tests, route inventory (86 Community/87 Program), and API script syntax passed locally. GitHub Quality run [#1196](https://github.com/AstatRadon/AstatRadon/actions/runs/51038757161) passed Windows release/security/Smoke/Website checks plus the complete PostgreSQL community authorization integration. Portable x64 archive: `artifacts/AstatRadon-0.5.0-blackops-operation-workflow-20261222-r2-win-x64.zip`, 149,643,397 bytes, SHA-256 `4FD7634A1D53BEA8FC615AB44ABD50EF43A0165F663792FB9283C5A2DB4F4D82`, 821 entries, no PDB files. Production Website/API/database were not changed.

## ASTAT BLACK OPS — Operation Center first increment · 2026-12-22

The assigned-member Desktop workspace and server routes now support creating draft operations and listing only operations for which the signed-in member has a membership row. New additive PostgreSQL tables retain operation fields, membership, and a creation audit event. The user-entered authorized scope and basis are stored as claims supplied by the creator; the server does not validate authorization or execute checks. Assignment/invitation, tasks, lifecycle transitions, approvals, and history UI/API are not implemented. Release solution build passed with zero warnings/errors; Desktop Smoke, ServerChecks, and all 65 Website regression scripts passed. Route inventory passed (86 Community and 85 Program routes). A local PostgreSQL integration run was not available in this checkout, but GitHub Quality run [#1189](https://github.com/AstatRadon/AstatRadon/actions/runs/51032764705) passed Windows Release/security/Smoke/Website checks and the PostgreSQL community authorization integration, including the complete API suite. A portable x64 archive was built and verified: `artifacts/AstatRadon-0.5.0-blackops-operation-center-20261222-r1-win-x64.zip`, 149,641,322 bytes, SHA-256 `3E9DAA7C3C1F8D2E09F5F72ABDF184EF5DA0C90F18D9D3AB5CBEE2D97184F476`, 821 entries, no PDB files. Production Website/API/database were not changed.

## ASTAT BLACK OPS — Owner access management in Desktop · 2026-12-22

The native Desktop now has an Owner-only BLACK OPS membership view backed by the existing server endpoints. It supports account search, server-backed current access/MFA display, reasoned grant/revoke with step-up password plus MFA, target-session revocation reporting, and per-account access history. Membership is separate from the account's administration role; non-Owner navigation fails closed through `AdminNavigationPolicy`. The screen does not grant module capabilities or imply that investigation modules are implemented.

Release solution build passed with zero warnings/errors; Desktop Smoke and ServerChecks passed. PostgreSQL grant/revoke positive-path integration could not run because this checkout has no isolated local PostgreSQL test service/data directory. No migration was applied to a database and production was not deployed.

The source-only RU/EN public pages now describe this exact partial state. All 65 Website regression checks passed; the published site was not changed because its existing legal route gate remains in force.

## PostgreSQL integration migration bootstrap · 2026-12-18

Resolved fresh-database migration setup and additive catalog-count failures. The PostgreSQL suite exposed and led to a fix for unconfigured Owner role rows inheriting stored permissions. The unauthenticated admin-write matrix now uses valid note, role, professional-status, appeal-review, roadmap-category, community-policy, and Academy catalog payloads (including server-only answer indexes), with an existing forum-topic target fixture so probes test authorization rather than validation or missing data. Updated route inventory to resolve the dynamic fixture ID and one Website regression fixture to match the current Control Center asset version. API Release build and ServerChecks pass locally; Desktop Smoke and all 63 Website checks passed before the latest RBAC/test edits. The configured Owner settings probe now includes the required step-up password. PostgreSQL CI rerun remains pending. No production deployment.

## Moderation notifications · 2026-12-18

Applied moderation actions now create an account notification in the same PostgreSQL transaction as the moderation state and audit event. The existing support notification table is extended additively to permit account-only notices; no existing support notices are rewritten. The authenticated notification feed uses an outer join, a stable non-null `ticketId` contract for older clients, explicit `type`, and `no-store`. Website and native Desktop can display and acknowledge account notices while preserving the support-ticket flow. Added a live Community API integration assertion for warning delivery and a Website source guard.

Verification: Website checks 63/63; ServerChecks 97; Desktop Smoke 202; API Release build passed with zero warnings/errors; Desktop Release `win-x64` publish passed and produced `AstatRadon.Desktop.exe` (308,736 bytes). The API/PostgreSQL integration suite was syntax-checked but not run because no isolated PostgreSQL test service/credentials are configured. Production was not deployed.

## Dynamic channel role policies · 2026-12-18

Removed the server's fixed community-role array from channel discovery, history, events, sends, edits, deletes, reactions, reports and search. Channel access rank and allowed channel roles are now resolved from the current `platform_roles` rows, including custom roles. Selected publication policies accept validated role or professional-status keys; the special legacy Analyst channel rank remains compatible with Analyst professional status. The authenticated channel editor loads assignable roles and status options from API catalogs, submits a multi-select and cannot grant Owner through a channel policy. Added `/community/professional-status-catalog` with minimal display metadata and added the `assignable` flag to `/community/role-catalog`. Website and API-served Control Center assets are synchronized; compressed JS/HTML variants were regenerated and hash-checked.

Verification: 62/62 Website checks, 46 JavaScript syntax checks, 86 Community + 78 Program routes mapped one-to-one, ServerChecks, Desktop Smoke, API Release build, and Desktop Release win-x64 build passed; builds had zero warnings/errors. The Community API/PostgreSQL integration script now covers custom-role channel access, professional-status posting, Owner allowlist rejection, and unauthenticated catalog access, but could not be executed because this machine has no isolated PostgreSQL tools/data or test database password. Production was not deployed. Remaining Administration Overhaul requirements remain open.

## Dynamic Nexus role filters · 2026-12-18

Added authenticated `/community/role-catalog`, exposing role display metadata without permission grants. Website and native Desktop load their individual Nexus filters from this shared endpoint; custom roles are accepted by message history and search only after server validation. Existing administration group filters remain, and the legacy Analyst filter is treated as a professional-status filter, separate from account roles. Website/API-served Workspace assets are byte-identical. Verification: 62/62 Website checks, ServerChecks, Desktop Smoke, 85 Community + 78 Program route inventory, JavaScript syntax checks, API Release build, and Desktop Release win-x64 build passed; builds had zero warnings/errors. The live Community API/PostgreSQL integration suite was not run because the isolated PostgreSQL tools/data are not present on this machine. Production is unchanged.

## Audit log mutation guard · 2026-12-18

Extended ServerChecks to scan ordinary server API source for `UPDATE`, `DELETE` or `TRUNCATE` statements against administrative audit events. The guard passed with the full ServerChecks suite; audit mutation via ordinary API source is absent.
## Refreshed Website regression checks · 2026-12-18

Updated four stale Website test fixtures to match the current reauthentication dialog, 0.5.0 cache key, 16 public page entry points, and spacing-tolerant safe text rendering check. All 10 Website test scripts passed, all 31 Website JavaScript files passed syntax checks, Desktop Smoke passed, and the recent API/Desktop Release win-x64 builds had zero warnings/errors. No production deployment.
## Transaction-locked support administration · 2026-12-18

Support ticket status, priority and assignee changes now lock the acting staff account and, when assigning, the target account. `ManageSupport` is verified from the locked role snapshot for both staff member and assignee. Ticket changes, audit records and related notifications remain in one transaction. Added ServerChecks regression guard. ServerChecks and API/Desktop Release win-x64 builds passed with zero warnings and errors; production remains unchanged.
## Transaction-locked achievement grants · 2026-12-18

Manual achievement grants now verify the configured Owner within the transaction, lock and validate the target account, and write the award and audit record together. Duplicate grants now return a conflict instead of appearing as a missing user. Added a ServerChecks regression guard. ServerChecks and API/Desktop Release win-x64 builds passed with zero warnings and errors; production remains unchanged.
## Transaction-locked official news · 2026-12-18

News creation, editing and deletion now authenticate and authorize `PublishNews` from the transaction-locked role snapshot. Password/MFA step-up verification and the news/audit writes share the same transaction. Added ServerChecks regression guards. ServerChecks and API/Desktop Release win-x64 builds passed with zero warnings and errors; production remains unchanged.
## Transaction-locked Academy catalog · 2026-12-18

Academy catalog changes now lock the current actor, read `ManageAcademy` from the transaction-locked role snapshot, and commit the catalog and audit record together. Added a ServerChecks regression guard. ServerChecks and API/Desktop Release win-x64 builds passed with zero warnings and errors; production remains unchanged.
## Transaction-locked release administration · 2026-12-18

Release publish/edit/withdraw operations now lock and recheck the configured Owner within their mutation transactions. The release catalog change and audit record commit atomically, including version-conflict handling during edits. Added ServerChecks guards for all three routes. ServerChecks and API/Desktop Release win-x64 builds passed with zero warnings and errors; production remains unchanged.
## Transaction-locked Roadmap administration · 2026-12-18

Roadmap creation, editing and deletion now lock and recheck the configured Owner within the mutation transaction. Public roadmap changes and their audit records are committed atomically. Added ServerChecks guards for all three routes. ServerChecks and API/Desktop Release win-x64 builds passed with zero warnings and errors; production remains unchanged.
## Transaction-locked public status incidents · 2026-12-18

Public incident creation and resolution now lock and recheck the configured Owner account within the same transaction as the change. Audit records commit atomically with the incident mutation. Added ServerChecks guards for both routes. ServerChecks and API/Desktop Release win-x64 builds passed with zero warnings and errors; production remains unchanged.
## Transaction-locked community channel administration · 2026-12-18

Adding/removing members and changing channel policy now authenticate and authorize from the locked actor/role snapshot inside the same transaction. Channel policy and membership changes are paired atomically with audit records; target account and channel rows are locked where they are modified. Added ServerChecks regression guards. ServerChecks and API/Desktop Release win-x64 builds passed with zero warnings and errors; production remains unchanged.
## Transaction-locked private admin notes · 2026-12-18

Private user-note creation now checks `ManageAccounts` from the locked actor/role snapshot inside the note transaction, after locking the target account. The note, target check and audit record commit atomically. Added a ServerChecks regression guard. ServerChecks and API/Desktop Release win-x64 builds passed with zero warnings and errors; production remains unchanged.
## Transaction-locked community moderation · 2026-12-18

Forum report resolution, forum topic moderation and community report resolution now authenticate the actor and read current moderation permissions inside the same transaction as the mutation and audit write. Forum topic moderation also locks the author account and enforces self, Owner and role-priority protections from the locked role snapshot. Added ServerChecks regression guards. API and Desktop Release win-x64 builds plus ServerChecks passed with zero warnings and errors; no live PostgreSQL concurrency test was performed and production remains unchanged.
## Transaction-locked professional-status permissions · 2026-12-18

Professional status catalog create/edit/delete and user status assignment now authenticate the actor under a database transaction, lock the actor account and current role definition, then apply `ManageProfessionalStatuses` from the locked permission snapshot. The user assignment locks its target account before role rows. Mutation data and status-history audit remain in the same transaction. Added ServerChecks guards for all four routes. ServerChecks passed; API and Desktop Release win-x64 builds passed with zero warnings and errors. The test host exercised degraded-database behavior; no live PostgreSQL concurrency test was performed.

## Transaction-locked moderation authorization · 2026-12-18

Moderation actions now read the actor's current permission set plus actor, target and Member priorities from the shared role catalog using row locks inside the same transaction as the moderation mutation and audit write. A concurrent permission removal or hierarchy change cannot leave the action authorized by a stale lookup. Missing role definitions fail closed; an account merely labeled Owner is not granted Owner privileges unless its ID matches the configured Owner. Added a ServerChecks regression guard. ServerChecks passed; API and Desktop Release win-x64 builds passed with zero warnings and errors. The test host exercised degraded-database behavior; no live PostgreSQL concurrency test was available.

## Release signature verification · 2026-12-18

Release downloads now support optional RSA-PSS/SHA-256 publisher signature verification. The stable signed payload covers release version, channel, archive name, byte size, package hash and ordered chunks. When a trusted public key is configured, missing/invalid signatures fail before the downloaded file is published; signed manifests are also rejected if no trust key is configured. This checkout has no provisioned publisher key and automatic installation remains disabled. Manual HTTPS/SHA-256 downloads of unsigned releases continue to work. Added smoke coverage for valid, altered, missing and untrusted signatures, PEM public-key enforcement and cleanup of rejected downloads. Website checks passed 61/61, ServerChecks and Desktop Smoke passed, and API/Desktop Release win-x64 builds completed with zero warnings and errors. The test server ran in database-degraded mode; no live PostgreSQL integration test was performed. No publisher key is provisioned, production was not deployed, and automatic installation remains disabled.

## Step-up authentication for official changes · 2026-12-18

Official platform settings and news create/edit/delete now require the current password and, when enabled, fresh MFA. MFA replay and recovery-code reuse are prevented by transaction-locked account/MFA rows; proof is never included in audit data. Website and Desktop collect the proof, and the API build synchronizes the Control Center action-dialog file. Website checks passed 61/61, ServerChecks and Desktop Smoke passed, and API/Desktop Release x64 builds completed with zero warnings or errors. Custom role creation/edit/deletion and user role assignment also require the same step-up proof, verified within each mutation transaction; Website and API copies/compressed assets are synchronized. Permanent blocking/unblocking and session revocation now require step-up proof as well; ordinary warnings and temporary sanctions retain existing audited behavior. Appeal decisions now use a locked actor permission snapshot, enforce target hierarchy from transaction data, and require step-up proof in Website and Desktop. Administrative password resets and account deletion now also require password/MFA proof and transaction-locked ManageAccounts and hierarchy checks. Verification after this addition: Website 61/61, ServerChecks, Desktop Smoke, API x64 Release and Desktop x64 Release; both builds had zero warnings/errors. No live PostgreSQL integration test, production deployment, or database migration was performed. Other administration-overhaul requirements remain open.

## Owner-only critical permissions · 2026-12-18

Official-news and critical platform permissions now require the configured Owner identity in backend permission checks. Legacy or stale non-Owner role rows cannot retain effective access; the role catalog hides Owner-only permissions for every other role, and role assignment permission snapshots exclude them. The next explicit `--migrate` also refreshes built-in role definitions. Removed a duplicate hardcoded server permission matrix so active authorization uses the shared role catalog. Role assignment and custom role create/edit/delete now recheck `ManageRoles` against transaction-locked role data; deletion also enforces hierarchy. ServerChecks verifies the seeded role catalog, Owner-only policy, legacy migration contract, and locked authorization paths; Website tests remain 60/60. Other Administration Overhaul requirements remain open.

## Moderation appeals · 2026-12-18

Implemented a credential-verified appeal portal for accounts that cannot obtain normal sessions due to an active block or suspension. It requires the account password and consumes TOTP or a one-use recovery code when MFA is enabled, uses a strict authentication rate limit, issues no session, and returns current sanction details plus appeal history with `no-store`. The admin review queue is available in Website and native Desktop; backend permissions and role hierarchy are enforced, decisions are audited, and acceptance clears only the still-current sanction named by the appeal. Verification: 60 Website checks, 77 ServerChecks, 154 Desktop Smoke checks, and x64 Release builds passed with zero warnings/errors. A portable candidate is documented in CHANGELOG.md. The new additive PostgreSQL migration has not been applied and there was no live PostgreSQL integration test; production Website/API remain unchanged. Other Administration Overhaul requirements remain open.

## Audit Center event details · 2026-12-18

Website audit rows now expose an accessible details dialog with result, category, actor, target, timestamp, reason and before/after values. Central API and source assets are mirrored with refreshed cache keys and validated compression. The full Website suite passed (59/59). Existing backend permissions and no-store behavior remain. Production was not deployed.

## Professional status catalog management · 2026-12-18

Website, native Desktop and the backend now support permission-gated create/edit/delete/history for custom professional statuses. System entries are immutable, assigned entries cannot be deleted, and before/after snapshots are searchable in the central Audit Center. Assignment remains separately audited and confers no administrative permissions. All 59 Website checks, ServerChecks, Desktop Smoke, API Release build and x64 Desktop Release build passed; warnings/errors: 0. Candidate ZIP details are in CHANGELOG.md. Production was not deployed. Remaining administration overhaul sections still require implementation and verification.

## Professional status catalog · 2026-12-18

Seeded all 14 requested professional labels for the shared API catalog consumed by Website and native Desktop. They do not grant administrative permissions. Existing custom rows are preserved by the startup upsert; assignment still requires `ManageProfessionalStatuses` and records history. All 59 Website checks, ServerChecks, Desktop Smoke, Release x64 build and packaging passed; build had zero warnings/errors. Package `artifacts/AstatRadon-0.5.0-admin-status-catalog-20261218-win-x64.zip`: 149,608,162 bytes, 821 entries, no PDB; SHA-256 `055AD4CFA0C7D4C60D31BCD8796FFC7162761B9FA0E4676FB27EA04BBE5B7FEA`. No production deployment.

## Admin Audit Center · 2026-12-18

Audit records now support permission-checked action and text filters, fixed 50-entry server pagination, total metadata, role before/after values, and `no-store`. Website exports the current authorized results page in CSV/JSON with spreadsheet-formula mitigation; native Desktop supports the same filters and paging. All 58 Website checks, ServerChecks and Desktop Smoke passed. Release x64 build passed with zero warnings/errors. Package `artifacts/AstatRadon-0.5.0-admin-audit-r2-20261218-win-x64.zip`: 149,608,174 bytes; 821 entries, no PDB; SHA-256 `4C1EBAFC28C2DAB6DB042704D0E6CF2F3E0EAE22C95E87636886693B5AFCEF07`. No production deployment.

## Admin user detail cards · 2026-12-18

Desktop and Website now open an account detail card with capability-scoped email, active session metadata, MFA state, professional status, moderation state, and role/moderation/status history. `ManageAccounts` gates email/session/MFA details and append-only private notes; `ManageUsers`, moderation, audit, role and professional-status histories each retain their own permission checks. Session tokens and IPs are not returned. Role history now stores old/new role keys using additive PostgreSQL migration. Website regressions, ServerChecks, Desktop Smoke, Release x64 build, and the 821-entry ZIP validation passed; build had zero warnings/errors and no PDB files. Desktop archive `artifacts/AstatRadon-0.5.0-admin-card-20261218-win-x64.zip` SHA-256: `F92DF57635F0CD98E8D3683680F084DBA9C4BFB6EB8520E24C61347E26E9B877`. Production remains unchanged.

## Admin user directory · 2026-12-18

Server-side account search now supports state and role filters, parameterized sorting, and bounded 50-row pagination with total-count headers. Website and API-served admin assets are synchronized, cache-busted, and compressed variants verified. Website regression tests, ServerChecks, Desktop Smoke, and the x64 Release build passed; build had zero warnings/errors. Production site/API remain unchanged pending the legal release gate.

## Command Center dashboard · 2026-12-18

- Added live open complaint, support, moderation-case and recent-warning counts to the server dashboard. Counts are withheld unless the actor has the matching capability; recent admin events are returned only to audit readers. Private overview responses use `no-store`.
- Website Control Center renders real service-health components from `/status/health`. Desktop dashboard access now matches the API's `ManageUsers` permission and shows queue, service-health and audit summaries only where authorized.
- Website and API-served Control Center assets are byte-identical; compressed variants passed source-hash validation. Portable x64 archive `artifacts/AstatRadon-0.5.0-command-center-20261218-win-x64.zip` built successfully (SHA-256 `BD46738CD3CA74F50E9ACF645AD56B75767E0FDCE667B9D53F7E0C6CA5320A8B). The site source remains local pending legal-page approval and release authorization.
## Administration overhaul · 2026-12-18

- Desktop user moderation and Website Control Center now read assignable roles and role priorities from authenticated server endpoints. The server exposes moderation/account-management capabilities and protects its role hierarchy response with `no-store`.
- Desktop Smoke, Website behavior, and ServerChecks coverage added. Compressed Website/server Control Center variants and browser cache versions are synchronized and verified against their sources.
- The changes are committed and pushed to `codex/astatradon-investigations-layout-20261204` (`081bdfe`; no merge to `main`). The main site and production API remain unchanged; publishing the site is blocked by the Terms/Privacy draft gate.
## Выпуск 0.4.83 · production обновлён

- Построен и установлен portable Desktop; ярлык на рабочем столе ведёт в `AstatRadon-0.4.83`.
- Обновлены основной сайт, download manifest и Release Catalog; API и сайт переключены на новые immutable releases. В production применена additive-миграция после проверенной резервной копии.
- Проверены production health, Nginx syntax, systemd, download SHA/manifest, Release Catalog, DNS route и login route.
- Изолированные проверки API и email lifecycle завершились успешно (локальный Mailpit, без реальных писем).
- GitHub обновлён на `main`, включая код, сайт, README и Changelog.
- UI smoke-check на компьютере владельца не выполнен, потому что экран не использовался. Закрепление на панели задач требует ручного Windows действия.
## Latest candidate · 0.4.82 · private lookup POST bodies

- Desktop, Website Tools and browser Workspace send DNS, RIPE IP/ASN and domain RDAP inputs in bounded JSON POST bodies, avoiding query values in URLs. The backend keeps validated legacy GET routes for older clients.
- Desktop/API `FC66C7F8440089D0D59E01058B404058BD054FF395DD3960FE3105AC5827066D`; Website `F583C93679B9A102581479E64A2B960658554E04BDEFBA8BA7CA8FC24D5C2A73`; server-preparation ZIP `65DD1A36DE260C127928605CA341CB04CD82286D1E851EC7C5A635D1728B558E`.
- Build succeeded. No functional checks were run. Shortcut points to 0.4.82; taskbar pin requires Windows UI. Production untouched; release gates open.
## Latest candidate · 0.4.81 · native Arsenal catalog details

- Native WinUI Arsenal now shows the specification's category accent colors and a description for the selected tool, including scope/source notes. Search, favorites, recent filters, availability states and authorization prompts remain in place.
- Desktop/API `9B3C820AC65376D509BC9F4B1ADD9EFD5AC4AA09180C7C81217E11CD5787F285`; Website `4E9B1136945159750A86000667507562129882AC33F5CC9D57BBF9243C52AB0E`; server-preparation ZIP `8063BEEFCDF9274B6259C43DE7388281C4C407EFC3B5FA6B51875F74BCEB9DE3`.
- Release build succeeded. The desktop shortcut points to 0.4.81; taskbar pin needs Windows UI. Runtime checks were not run; production untouched and integration/release gates remain open.
## Latest candidate · 0.4.80 · complete DNS record set

- Shared `/intel/dns` validates and accepts A, AAAA, CNAME, MX, NS and TXT only, caps selection at six and caches by domain plus canonical record-type set. Desktop, Website tools and Workspace request the same six types.
- Desktop/API SHA-256 `0DCC3F78963FDB5EAAA1EC14577EA24839FAF2A776981CA21E39BA3C4CF1E155`; Website SHA-256 `ABA0EFA1227743602FDD474A817F1A6594A51215AC11C9A8B0285A502E363EAA`; server-preparation ZIP SHA-256 `A129E94169FCFD9A43429E94BE0A48BDF29A0894F23600C2811A5EA50AF6ADFC`.
- Build succeeded. Functional checks were not run. The shortcut targets 0.4.80; taskbar pin still needs Windows UI. Production untouched; integration and release gates remain open.
## Latest Desktop/API candidate · 0.4.79 · shared public intelligence routes

- Desktop Arsenal, Website tools and browser Workspace now call shared backend routes for DNS, RIPEstat IP/ASN and domain RDAP. The API validates inputs, applies memory caching and the existing global per-IP request throttle; domain RDAP is discovered through IANA bootstrap and returns redacted registry fields.
- Portable Desktop/API package built successfully (SHA-256 `05A7CC0429491A5BA41F685E7D72450D8FB2AC473C5085D07F0AF68FBF07052E`); Website candidate built (SHA-256 `456D0EF4C196E52332340B0C91C5D82D7893E443F5246C16106C436DB46EAD80`); server-preparation archive built (SHA-256 `9418617EB53800790ACC4AB2265A1918428E8701E6164205E573249CC0180E99`). Shortcut points to 0.4.79. Taskbar pin still needs the Windows UI.
- No functional/integration tests were run, per instruction. Production was not contacted. Isolated integration verification and explicit approval remain release gates; original Intelligence Evolution scope remains open.
# ASTATRADON — INTELLIGENCE EVOLUTION

Updated: 2026-11-30

## Latest Desktop candidate · 0.4.78 · uniform Website password generator

- Website Arsenal password generation now uses unbiased rejection sampling and validates integer length. The local Base64 encode/decode modes remain included.
- Desktop/API package SHA-256 `F4FB69FD3F19BD6756DF69812723FE0F32B9E21845A46E9D0583F3873652B843`; Website candidate SHA-256 `9F58E298851636C1826A9401458778EE690EB30F7CB0CFC9DE61AE3C0226EE1F`; server-preparation ZIP SHA-256 `591F98D49DECEDA8C03770B6EC8285609C682D5B582F01A719E9A4E2E3A47BC1`.
- Portable build completed; shortcut points to 0.4.78. Windows taskbar pin remains manual. No tests/runtime checks or production changes.

## Website Arsenal changes included in 0.4.76

- Browser Arsenal has local bounded JPEG EXIF inspection, integrated with Metadata Inspector, and an isolated Regex Tester with input limits and a 500 ms worker timeout. The image is not uploaded; GPS coordinates are not displayed.
- These Website changes are included in the 0.4.76 Website and server-preparation candidates above. Source is mirrored to the server's static workspace path.
- No tests/runtime verification or production change. Release gates remain open.

## Latest local candidate · 0.4.74 · stale marker reset

- New IOC queries clear previous result markers and active type state before network activity; stale points cannot appear during or after failed requests.
- Candidate package hashes are recorded. Desktop shortcut points to 0.4.74; Windows taskbar pin remains manual.
- Packages built locally; no tests/runtime checks or production changes.

## Latest local candidate · 0.4.73 · map filter synchronization

- Website IOC type filter now updates both visible result cards and geolocation markers using actual response rows.
- Candidate package hashes in CHANGELOG.md and docs/SITE_DEPLOYMENT.md. Desktop shortcut points to 0.4.73; taskbar pin remains manual.
- Local package preparation complete; no tests/runtime verification or production changes.

## Latest local candidate · 0.4.72 · URLhaus response normalization

- Website IOC lookup now renders the URLhaus endpoint's actual top-level URL record and correct count; ThreatFox results continue to render from its results array.
- Candidate archive hashes are in CHANGELOG.md and docs/SITE_DEPLOYMENT.md. Desktop shortcut targets 0.4.72; taskbar pin requires a manual Windows UI step.
- Packages built locally. No tests/runtime checks or production changes.

## Latest local candidate · 0.4.71 · website intelligence metadata

- Website Intelligence IOC cards now filter by provider-returned type; CVE status uses upstream NVD/CISA update times. No coordinates or classifications are fabricated.
- Matching Desktop/API, Website and server prep packages are recorded in CHANGELOG.md and docs/SITE_DEPLOYMENT.md. Shortcut points to 0.4.71.
- Candidate builds completed; no tests/runtime checks; production unchanged. Release gates remain open.

## Latest local candidate · 0.4.70 · IOC type filter and feed dates

- ThreatFox IOC rows can be filtered by threat type dynamically from returned data. NVD/CISA update times are surfaced from the backend feed metadata.
- Desktop/API, Website and server-preparation packages are local candidates; hashes in CHANGELOG.md and docs/SITE_DEPLOYMENT.md. Shortcut targets 0.4.70; taskbar pin remains manual.
- Build/package completed; tests and runtime calls not run; production unchanged. Release gates remain open.

## Latest local candidate · 0.4.69 · verified source presentation

- CVE cards now make missing severity explicit and link only to NVD/CISA HTTPS origins. RDAP detail displays the full HTTPS source URL and registration-country scope.
- Desktop and server packagers support a validated optional build-label, preserving the default output path and allowing recovery from partial packages.
- Candidate hashes are in CHANGELOG.md and docs/SITE_DEPLOYMENT.md. Shortcut points to 0.4.69; taskbar pin remains manual.
- Release builds completed. Tests/runtime verification not run; production unchanged.

## Latest local candidate · 0.4.68 · native Intelligence Map

- Native Desktop now consumes the shared public CVE/KEV feeds, lets users filter source/severity, queries existing IOC sources after per-request consent, and maps only an RDAP-confirmed registration country after separate consent.
- Packaged Natural Earth country labels and world outline are included in the portable app. Candidate hashes are in CHANGELOG.md and docs/SITE_DEPLOYMENT.md.
- Release builds succeeded after a compile fix. Tests/runtime verification not run; production unchanged. Desktop shortcut targets 0.4.68; taskbar pin is still a manual Windows action.

## Latest local candidate · 0.4.67 · unauthenticated public reads

- Added a validated unauthenticated HTTPS GET method to AccountClient. Desktop Roadmap and System Status use public routes without requiring a user session; private APIs still require the authorized path.
- Candidate hashes are recorded in CHANGELOG.md and docs/SITE_DEPLOYMENT.md. Desktop shortcut targets 0.4.67; Windows taskbar pin remains a manual step.
- Release builds completed. No tests/runtime verification or production update. Remaining scope and release gates stay open.

## Latest local candidate · 0.4.66 · native health history

- Desktop now displays up to five latest saved public health samples per component from the existing seven-day history route. They are explicitly not represented as uptime percentages.
- Desktop/API, Website and server prep hashes are in CHANGELOG.md and docs/SITE_DEPLOYMENT.md. Desktop shortcut targets 0.4.66; Windows taskbar pin remains a manual step.
- Release builds completed. Tests/runtime verification were not run; production unchanged. Remaining Intelligence Evolution integration and release gates are open.

## Latest local candidate · 0.4.65 · native public status and roadmap

- Native Desktop now reads published Roadmap entries and public component health from the existing API, so these pages share website data. No routes or schema were added.
- Desktop/API, Website and server prep candidate hashes are in CHANGELOG.md and docs/SITE_DEPLOYMENT.md. Desktop shortcut points to 0.4.65; taskbar pin still requires manual Windows UI.
- Release builds and packages completed. No tests/runtime verification; production unchanged. Continue remaining original Desktop and Website scope plus integration release gates.

## Latest local candidate · 0.4.64 · scheduled maintenance health overlay

- Active scheduled Maintenance records overlay the corresponding component in public health snapshots; an actual Outage retains priority. Existing public planned-work separation and Owner audited cancellation remain in place. No database migration.
- Candidate packages are recorded in CHANGELOG.md and docs/SITE_DEPLOYMENT.md. The Desktop shortcut points to 0.4.64; taskbar pin still requires manual Windows UI.
- Builds and package preparation completed. Tests and runtime/API verification were not run; production remains unchanged. Continue remaining original Desktop and Website requirements and integration/release gates.

## Latest local candidate · 0.4.63 · planned maintenance status view

- System Status separates future, unresolved Maintenance entries as scheduled work; Control Center labels them and supports audited cancellation. Uses the existing status schema and endpoints, with no migration.
- Candidate packages: Desktop/API `artifacts/AstatRadon-0.4.63-win-x64.zip` (SHA-256 `EE7EA7CCF782F34B4782FB6DB356EE5B3694D16F18EDC95F90BC9AD60C5E2E59`), Website `artifacts/AstatRadon-Website-0.4.63-candidate.zip` (SHA-256 `A205C2BA193F33C05C79DA92868733AA263557DD002297906E83BF2A4B45A386`), and server prep `artifacts/AstatRadon-Server-Release-0.4.63-preparation.zip` (SHA-256 `D104BB4DC44F6554868604E4A79F20126314876CADA6AEFC69F6E02C2E74B48B`).
- Builds and packaging completed. No tests, UI or runtime/API verification; production remains unchanged. Isolated API and consent-flow verification remain release gates.

## Latest source checkpoint · 0.4.58 · Intelligence World Map

- Website source now includes a Natural Earth world-outline basemap, zoom controls and an accessible geolocation marker/detail UI. A marker is accepted only with in-range coordinates and a named HTTPS provenance reference; the interface says points describe infrastructure, not threat actors.
- Current CISA KEV, NIST NVD, URLhaus and ThreatFox contracts do not supply geolocation. No markers are shown. A trusted geolocation source remains required for populated points; no source is configured or simulated.
- Desktop/API 0.4.58, Website 0.4.58 and server-preparation packages were built locally. Tests, browser screen and database migration were not run; no production files or services changed. A trustworthy geolocation source remains necessary before threat locations can populate the map.

## Production preparation checkpoint · 2026-11-29

- Created root-only recovery snapshot `/srv/astatradon/backups/release-prep-0.4.57-20261129T231432Z` with the exact current site/API release trees, Nginx vhost, PostgreSQL account dump, and active symlink targets. Directory mode `700`; files mode `600`; all six SHA-256 entries verified successfully. Production symlinks, services, site, and database were not changed.
- Continue implementing the remaining Desktop and Website requirements. Isolated integration verification and approval are still required before production deployment.

## Latest local checkpoint · 2026-11-29 · 0.4.31

- Desktop Nexus polling now merges live results without deleting older loaded history, updates existing messages, pauses during search, reports disconnects, and backs off retries to 30 seconds. Server message ordering is chronological so the ID cursor remains consistent for older-page loading.
- Built Desktop/API package SHA-256 8C1672993C6FEBE4724E08C863C15F7568EA155A52B2FF99F537F592998AE677; website candidate SHA-256 AA910B80C9EB4C855C2E5164AD3879384FF2EE9B94D4E7AFE8F0B883F3A9F4A5. Desktop shortcut/taskbar pin target build62. Build succeeded; tests/screen review not run. Production unchanged; API integration and release gates remain open.

## Latest local checkpoint · 2026-11-29 · 0.4.30

- Added public component health checks for API, account/session schema, Community schema, database connectivity, and SMTP connection/authentication. A server-side five-minute collector stores 30 days of sampled statuses in an additive table; the public page displays health measurements and existing incidents without internal host/configuration details. Added proposed Nginx routes; production configuration is unchanged.
- Built Desktop/API package SHA-256 52A8D2ACE8E0221042EF65A152E259DDA5680CF19B6CB63E64F4B676D604B931 and Website candidate SHA-256 21F2F88E98CD267AE8CA72F1BAE947DB3530EF6361C3E4E40A5C416ACA786DDE. Desktop shortcut/taskbar pin target build62. Build succeeded; no tests/screen review per instruction. Isolated migration/API verification remains an open release gate.

## Latest local checkpoint · 2026-11-29 · 0.4.29

- Native WinUI Identity now includes confirmed removal actions for the account avatar and banner, using the shared profile API and preserving the other image. Built Desktop ZIP SHA-256 D4CBA41C3F48BD53AAF97F790C4E5312E180EC833BF25475E18A133BA77FBB09; Website candidate SHA-256 117C8F74B6ECEF1B16CD6136EFB6A5458485B844385135B0CB82AC0D5B81AC10. Desktop shortcut and existing taskbar pin target build62.
- Build succeeded. No test suite or screen review; production unchanged. Remaining scope and integration/release gates remain open.

## Latest local checkpoint · 2026-11-29 · 0.4.28

- Community Identity now lets users clear either avatar or banner with the existing shared profile API; leaving remove controls unchecked preserves current images. Website candidate SHA-256 5DBCAD35E5C5D0626392FA1347A1E96CFC49404E7A064F0D7EF29000D6712074. Production unchanged; tests/screen review not run.

- API URL normalization applies immediately in the Settings dialog and on startup: the official host's legacy /api suffix is saved as the root route. HTTP 404 now explains that the API route/base address must be corrected. Desktop ZIP SHA-256 15A303E52C90280CDD5CA2B6D5CA21452F9203D17F3BDC62D71459F73383F78A; website candidate SHA-256 5DBCAD35E5C5D0626392FA1347A1E96CFC49404E7A064F0D7EF29000D6712074. Desktop shortcut and existing taskbar pin target build62.
- Release builds succeeded. No test suites or screen review per instruction. Production unchanged; remaining implementation and release gates are open.

## Latest local checkpoint · 2026-11-29 · 0.4.27

- Startup now migrates the saved official API URL ending in `/api` to the root route, avoiding stale `/api/auth/...` requests; HTTP 404 now reports a route/address-specific error. Built Desktop ZIP SHA-256 `C4CAE6227FBB69727904CE9DB90164CDBF8CDAF94AE4D2437EA9AD5C3BD6527E`; Desktop shortcut and existing taskbar pin point to build62. Website release candidate SHA-256 `4FBE79BC475CF97F659FAEA7ED18DA8CB7F11E41F511B831B68FD9826D35376E`.
- Build succeeded. No test suite or screen review per instruction. Production unchanged; remaining staged items and isolated integration verification/release gates remain open.

## Latest local checkpoint · 2026-11-29 · 0.4.26 Website Identity

- Added synchronized banner upload/editing to Community Identity, validated images at 1.4 MB client-side (server validation remains authoritative), included banner privacy and displayed public banners in the workspace profile card. Website candidate regenerated; SHA-256 8AF023240E1BB4521402001CFEDC57D98FBED31368FB33BE5A9538E50C559481.
- Implementation checkpoint only. No tests or screen review. Production unchanged; the rest of the staged intelligence work and required integration/release gates remain open.

## Latest local checkpoint · 2026-11-29 · 0.4.26

- Filled the missing Digital Forensics catalog entry with the existing local File Inspector and connected Log Analyzer to the actual bounded local log reader. Files remain local.
- Fixed the homepage status feed's empty-Roadmap early return so it still fetches public intelligence provider availability. Built Desktop `artifacts/AstatRadon-0.4.26-win-x64.zip` (SHA-256 `346833E7FF7986E11BB68B8A1A2CE3C9777F71C86A2CBD867B5D2EF9F7730C24`) and Website candidate `artifacts/AstatRadon-Website-0.4.26-candidate.zip` (SHA-256 `7D3B9EBAAD70714E8F4D283E6C34E0E6CD5B2857017125990AE27BFF4085462D`). Shortcut and existing taskbar pin target build62.
- Release build succeeded. No test suites or screen inspection were run. Production unchanged; migration/API integration and production release gates remain open.

## Latest local checkpoint · 2026-11-29 · 0.4.25

- Added a real RIPEstat AS Overview query for ASN input in Desktop and Web Arsenal. It reports public holder and RIPE RIS announcement state, clearly scoped as registry/routing context. Reference: https://stat.ripe.net/docs/data-api/api-endpoints/as-overview.
- Built Desktop `artifacts/AstatRadon-0.4.25-win-x64.zip` (SHA-256 `63AC158EDA6104F3CB7C6F53B63C294FCCE9E2AAE307E3E0EFBA0F0AAA35F4DA`) and Website candidate `artifacts/AstatRadon-Website-0.4.25-candidate.zip` (SHA-256 `7DEC2E2106A8486626B3FB1672DB93C49A33F1418DC668C288ABD1FCA88260BD`). The single Desktop shortcut and existing taskbar pin target build61.
- Release build succeeded. No tests/screen inspection run. Production unchanged; isolated database/API verification remains a prerequisite to publication.

## Latest local checkpoint · 2026-11-29 · 0.4.24

- Added a native WinUI user directory to Moderation with server-backed account state, ASTAT ID, warning, suspension, block, mute, unmute/unblock, session revocation and role assignment controls. Role assignment is only presented to Owner/Admin; the API remains authoritative and audits administrative actions.
- Built Desktop `artifacts/AstatRadon-0.4.24-win-x64.zip` (SHA-256 `FB58CAFC08A6066D6539CEB2844ADFF8C4E035E37FE204A5EA875BEBCDB92590`) and Website candidate `artifacts/AstatRadon-Website-0.4.24-candidate.zip` (SHA-256 `3930CE1081326C1C7470E06D0C481EF34CFAB9BAF13D255C68824C44EF1763CE`). The single Desktop shortcut and existing taskbar pin target build60.
- Release build succeeded. No tests/screen review were performed. Production is unchanged. Isolated migration/API verification and rollback-ready deployment preparation remain open.

## Latest local checkpoint · 2026-11-29 · 0.4.23

- Fixed Nexus message search so its server query applies the selected role filter and returns the complete message DTO (reply/edit time, pin, owner, role, ASTAT ID, privacy-filtered avatar). Desktop and web Community search now use the same role selection, including Admin + Moderator, all staff and Member.
- Promoted existing Community static assets from the preserved `dist/workspace` into tracked `src/workspace`; candidate generation overlays source while leaving `dist/` untouched.
- Website candidate also now renders actual public contacts from the backend settings and links repository documentation in its footer. Built Desktop `artifacts/AstatRadon-0.4.23-win-x64.zip` (SHA-256 `3F4E8557CBFB2C49194B52D055B1071BDD2920C1EF5F353487F1D4F9CE3A13D2`) and Website candidate `artifacts/AstatRadon-Website-0.4.23-candidate.zip` (SHA-256 `8FC577E299BDE6DA20818FD771CB97FEC13A7E828CCADB3119749D7036F9E2DE`). Desktop shortcut and existing taskbar pin target build59.
- Release build succeeded. No test suites or screen inspection were run. Production is unchanged. Remaining end-state requirements and the migration/integration/deployment gates are still open; see the original Intelligence Evolution brief.

## Latest local checkpoint · 2026-11-29 · 0.4.22

- Expanded the Control Center with Owner-only incident publishing/resolution using the existing System Status endpoints, a secure administrative release inventory/withdrawal route, and release withdrawal controls. Release withdrawal and Roadmap deletion are recorded in Audit Logs.
- Added authenticated Control Center download of support attachments. Built Desktop `artifacts/AstatRadon-0.4.22-win-x64.zip` (SHA-256 `B0F30DC40AC4695AB4FC9E7592162A151EA70DAE83E2ADB2371F3793C40AAB0A`) and Website candidate `artifacts/AstatRadon-Website-0.4.22-candidate.zip` (SHA-256 `62CAA404BB7EF346C4D9D56C18AC09B812F0C390E85C4BAC329F97FC214B9BE5`). Desktop shortcut and existing taskbar pin now target build58.
- Build succeeded. Tests and screen inspection were not run. Production was not changed. Remaining: isolated migration/API integration and complete verification before any production update; then prepare rollback and obtain deployment approval.

## Latest local checkpoint · 2026-11-29 · 0.4.21

- Added account-scoped unread Support notifications for ticket creation, replies/attachments and status changes. Desktop Support and the website Support page consume the same API; users can only read their own notifications. PostgreSQL change is additive/idempotent.
- Expanded tracked Control Center source with Support queue, conversation replies and status/priority updates; Owner-only Academy progression lookup, manual audited awards, Releases publishing and audited Roadmap CRUD. Existing authorization is checked server-side.
- Built Desktop `artifacts/AstatRadon-0.4.21-win-x64.zip` (SHA-256 `5F9D67C9DA854510B21929B4A09EA3A3CC02E5A851AEBE9E4DD3EA418ABEB897`) and Website candidate `artifacts/AstatRadon-Website-0.4.21-candidate.zip` (SHA-256 `13EB9493296613DFE7CE0D53639BD35CC985FD15A374B59461EFE64D91CC0462`). Updated the single Desktop shortcut and existing taskbar pin to portable build57.
- Build succeeded. Tests and screen inspection were not run, as requested. Production site/backend/DB were not changed. Remaining release work: apply and verify the additive migration and API integration on an isolated test system; complete remaining Control Center/status-page capabilities; only then stage a rollback-ready production deployment and obtain the required deployment approval.

## Latest local checkpoint · 2026-11-29 · 0.4.19

- Tracked the existing Control Center HTML/CSS/JS as website source by copying from `dist/` into new `src/control/`; `dist/` itself was left untouched. The existing console now lists both chat and Forum reports, provides audited close-with-reason actions and refreshes the queue. The chat API list uses the persistent effective role and now excludes resolved reports.
- Built Desktop `artifacts/AstatRadon-0.4.19-win-x64.zip` (SHA-256 `E45097327EA05B4C85E379564395F2B4FD9D13A1A30FE82106D68A878447B47F`) and Website candidate `artifacts/AstatRadon-Website-0.4.19-candidate.zip` (SHA-256 `F120B027B860AA73A228B2208F1267BE0965A70574ECA2FAAFDEBDA4370DE438`). Shortcut/taskbar pin target build55. Build succeeded; tests and screen review were not performed.
- Production remains unchanged. The migration and API require isolated database integration before deployment.
## Latest local checkpoint · 2026-11-29 · 0.4.18

- Chat moderation now supports closing open reports with a required 3–500-character resolution. The additive, idempotent migration adds resolver/time/decision columns without replacing existing reports. Moderator/Admin/Owner authorization is checked server-side; each resolution is audited. Desktop queue exposes the resolution action and lists only open reports.
- Built Desktop `artifacts/AstatRadon-0.4.18-win-x64.zip` (SHA-256 `35FDE24EADE0A4C0CE9FEDF28E7F25BCA5812FA838F655E99A40450E15FA6C63`) and Website candidate `artifacts/AstatRadon-Website-0.4.18-candidate.zip` (SHA-256 `77E4E385F6C695AC9EBAEEC612D765438679E478F92671E29F87052C464A69F0`). Shortcut/taskbar pin target build54. Release build succeeded; tests/UI not run per current direction.
- New migration and endpoint still require isolated DB/API checks before deployment. Production remains unchanged.
## Latest local checkpoint · 2026-11-29 · 0.4.17

- Forum contribution XP now rejects self-voting. The threshold counts only distinct helpful voters with confirmed, non-deleted, non-blocked, non-suspended accounts. The author account is locked before checking the daily reward cap, preventing concurrent topics from bypassing the five-reward limit. Event insertion and XP balance update are transactional.
- Built Desktop `artifacts/AstatRadon-0.4.17-win-x64.zip` (SHA-256 `D15DC90F768731F001D6DA00EA9705FAAFB2A00DA68EED374D1221A6C31DD488`) and Website candidate `artifacts/AstatRadon-Website-0.4.17-candidate.zip` (SHA-256 `3C13B2F0FA147D8CBF7EE9FC9E754BE445DDB500F54B1EFCDCEF2924E5C0284A`). Shortcut/taskbar pin target build53. Build succeeded; tests/UI not run per instruction.
- Production remains untouched. Isolated migration/API verification still precedes any deployment.
## Latest local checkpoint · 2026-11-29 · 0.4.16

- Forum helpful votes now award the topic author 25 XP once the topic receives three positive votes from distinct confirmed accounts. Self-votes cannot trigger a reward. The unique existing XP-ledger event key and transactional award prevent duplicate XP; rewards are capped at five per account in a rolling 24-hour period. No schema migration was needed.
- Built Desktop `artifacts/AstatRadon-0.4.16-win-x64.zip` (SHA-256 `4B4717C5F87754A7A201DE6704EE88DB697C49329EED934F6424A61A68B9F9DC`) and Website candidate `artifacts/AstatRadon-Website-0.4.16-candidate.zip` (SHA-256 `49174F89CDF15A75684168715CB73EF7662020221A817476608ADCEAEA7EA5DC`). Shortcut and taskbar pin target build52. Release build succeeded; tests/UI were not run per instruction.
- Migration and integration checks still must run on an isolated test database/server before any production deployment.
## Latest local checkpoint · 2026-11-29 · 0.4.15

- Native Arsenal Source Verification now performs a single HTTPS GET to an explicitly authorized public host. It reports TLS certificate metadata and presence of selected security headers; the response body is never read and redirects are disabled. It resolves DNS first, rejects the request if any result is non-public, and pins the socket connection to the validated IP. Request pacing and a 10-second client timeout are enforced.
- Built `artifacts/AstatRadon-0.4.15-win-x64.zip` (SHA-256 `EA9A55C7935331FD28314E1C734B17EE2AFF639FA1320D9CAFFEBECFC48A1D41`) and website candidate `artifacts/AstatRadon-Website-0.4.15-candidate.zip` (SHA-256 `11B89D84A8310E1CCAD99DFEDDBCA44709F7B37AB3D50382AD932ABE963F629D`). Shortcut and taskbar pin target build51. Release build succeeded; tests/UI not run per instruction.
- Production remains unchanged; required isolated migration and API checks are still a release gate.
## Latest local checkpoint · 2026-11-29 · 0.4.14

- Desktop Arsenal Public Profile Research now queries the existing `/profiles/{username}` endpoint for one exact username. The result is rendered from backend privacy-filtered fields and public server-earned progression. No search/enumeration or profile mutation was added.
- Packaged Desktop `artifacts/AstatRadon-0.4.14-win-x64.zip` (SHA-256 `700A6395F8E81F180FEECC01DBB7B99D9E4528E97307E64D5C767DEE2B26D934`) and website candidate `artifacts/AstatRadon-Website-0.4.14-candidate.zip` (SHA-256 `755DD9DA102BCCAFAF41A96119724CDCA813A3DE08F25A9550B3DF5D9C9E7F9B`). Desktop shortcut and taskbar pin point to build50. Release build succeeded; tests/UI not run per instruction.
- Website deployment and backend integration remain gated on isolated migration/API verification; production is unchanged.
## Latest local checkpoint · 2026-11-29 · 0.4.13

- Implemented Desktop Arsenal `Local Security Audit · Defender + Firewall`: fixed, hidden, read-only PowerShell query with a 10-second timeout and 16 KiB output cap. It returns current Defender and active Firewall profile properties or reports that the operating-system provider is unavailable.
- Built Desktop `artifacts/AstatRadon-0.4.13-win-x64.zip` (SHA-256 `C3FCC358DE252DA4D569DFCA61D15D718A94C6E239BACE1218141DC0A010ED4B`) and Website candidate `artifacts/AstatRadon-Website-0.4.13-candidate.zip` (SHA-256 `5D3F7005371F863B6D9B9F8B741CEA6B846A6153FEB84FBCDF4DF21EF596FADA`). Shortcut and taskbar pin target build49. Release build completed; tests/UI were not run per instruction.
- Remaining release blockers remain: test isolated PostgreSQL migration and API integration, configure optional provider credentials, update production Nginx routes, then verify before any deployment. No production changes were made.
## Latest local checkpoint · 2026-11-29 · 0.4.12

- Packaged Desktop `artifacts/AstatRadon-0.4.12-win-x64.zip` (SHA-256 `8D250B56C8B4C7C05D880467520B3D61238384C901D760A36CC6700C3A2622C0`) and Website candidate `artifacts/AstatRadon-Website-0.4.12-candidate.zip` (SHA-256 `780E8C63D21C6F2745D29818DFE5677F0C8CEF3841BFFF4289BE65E5F90CD565`). Desktop release selection now compares all Stable versions by semantic version. Desktop shortcut and existing taskbar pin target build48.
- Release build completed; no test suites or screen/UI review run per current direction. Root source checkpoint: `202365a`; website source checkpoint: see nested repository HEAD. Website candidate is separate; owner-managed `dist/` and production remain unchanged.
- Remaining release blockers: apply and verify additive PostgreSQL migration on isolated test DB, configure required external API credentials if those sources are needed, add missing production Nginx routes, then perform integration checks before any deployment. Sections marked API Required/Coming Soon remain unavailable until their real dependency or implementation exists.
## Latest local checkpoint · 2026-11-29
Public-source consumers now use `ResponseHeadersRead` and enforce hard streaming byte limits before parsing: 2 MiB for NVD/RDAP/CT and 5 MiB for the CISA catalog. This protects against oversized chunked responses, not only Content-Length headers. The 0.4.6 portable draft includes a local Evidence Vault with a hash verifier, an offline Link Graph from user-entered URLs/CVE identifiers, a manually dated event timeline, a local Entity Manager, a truthful Plans view, bounded four-probe Ping, IPv4 Traceroute limited to 20 hops, and a no-sidebar animated Gateway with a locally saved reduced-motion control, local Credential Locker support and exact-match URLhaus/ThreatFox IOC lookups, and scoped HTTP/TLS configuration auditing that requires a per-run authorization confirmation. Legacy saved API base `astatradon.control` migrates to `astatradon.online` during app initialization. Tests remain unrun as directed.
- Website Arsenal now includes the 12 requested browser tools plus privacy-filtered RDAP and best-effort crt.sh Certificate Transparency. DNS uses Cloudflare DoH; IP intelligence uses RIPEstat routing/ASN; CVEs combine NIST NVD and CISA KEV. The map filters source/severity and never infers geolocation. Native WinUI also has RDAP, CT, NVD and CISA KEV, and opens the existing SQLite Investigations workspace from Case Manager/Research Notes. Local Evidence Vault, Link Graph, Timeline Builder and Entity Manager use that same store; timeline dates are explicitly entered rather than inferred from note-modified timestamps. Public profiles render only server-earned achievements as rarity-colored SVG hex badges. Built `artifacts/AstatRadon-0.4.6-win-x64.zip`, SHA-256 `747FB0CA9725041C9CDEB0622DFDD0112A1AC1C46921496C6D1F939ADC58F3FA`; the Desktop shortcut and existing taskbar pin target build40. Release build succeeded with recovered-source warnings; tests and screen/UI checks were not run. Prepared website beta candidate `artifacts/AstatRadon-Website-0.4.6-candidate.zip`, SHA-256 `D7CCCC638C9CD00F5F35CA2E8E0FB958118211B34FDC40ECC7E0EAC5E4B5F8FC`, preserving existing Control Center and Community static routes. `dist/` and production remain unchanged. The production Nginx config still lacks proxy locations for `/intel/` and several existing Community/Academy/Release routes; a compatible route snippet is staged at `docs/nginx/astatradon-api-routes.conf`.

- Added three safe offline CTF simulations at Easy/Medium/Hard. Existing account backend validates submissions; unique completion records and transactionally inserted XP ledger events prevent repeats. Awards are 100/250/500 XP. Shared challenge JSON drives Website Academy and native WinUI. Updated the isolated API suite for CTF, Rank boundaries, XP history and privacy but did not run it. Built `artifacts/AstatRadon-0.3.9-win-x64.zip`, SHA-256 `6A60903901FCE82936A97C306667908B8EB86497A51DE23AE680C4676C15D55D`; Desktop shortcut and taskbar pin target the new launcher. Production still needs the additive CTF/XP schema and API release.
- ASTAT Rank now follows 100 XP/level, ranks Recruit–Legend, and server-confirmed course awards of 25 XP for the lesson plus 50 XP for a correct quiz. Added an idempotent PostgreSQL XP ledger, private history endpoint and authenticated leaderboard that honors profile achievement visibility. A one-time additive migration normalizes the prior course award scale and records those completed courses in the ledger. Website Academy and native Desktop show Rank, progress, history and leaderboard. Built `artifacts/AstatRadon-0.3.8-win-x64.zip`, SHA-256 `D130F73B47C8D4E0CF0E86AA226A9D0B2A6D9CF823AA377B509DEB17CA34D176`; Desktop shortcut and existing taskbar pin target it. Release build succeeded; API integration suite was not run for the XP change. Production has not received the routes/migration.
- Native Threat Intelligence now searches CVE IDs or keywords against the official NIST NVD API on demand, returning up to eight linked records over HTTPS; no account/session data is sent. Built `artifacts/AstatRadon-0.3.6-win-x64.zip`, SHA-256 `961CE60114B60954D000A7DC423A803D872D2624A9D0A91A4DDD02CE6804F6D1`; Desktop shortcut and taskbar pin target 0.3.6. Release build succeeded with pre-existing recovered-source warnings. No GUI was launched.
- Native Arsenal now includes offline URL parsing, manual HTTP security-header review, Set-Cookie flag analysis with values withheld, and a bounded local JPEG EXIF reader (GPS coordinates withheld). Built `artifacts/AstatRadon-0.3.5-win-x64.zip`, SHA-256 `9D25DAF25DF1B8D524FB3A553E4C0D4A66AE327273F7E715DBF15B47B4603139`; Desktop and existing taskbar shortcut target 0.3.5. Build completed with existing recovered-code warnings; no GUI was launched or visually inspected.
- Native Arsenal now runs DNS lookup, system inventory, local process listing, timeout-bounded regex, timestamp conversion, file metadata/signature inspection and SHA-256 hashing. File processing is limited to 100 MiB. Built `artifacts/AstatRadon-0.3.4-win-x64.zip`, SHA-256 `2083BB5E0ECA7A8679AFEF7780434B61412A1CD68864643688ADC31F7FB55DAF`; the single Desktop shortcut and existing taskbar pin target the new launcher. Build completed with existing recovered-source nullable/deprecation warnings; no interactive screen inspection or GUI launch was performed.
- Added public PostgreSQL-backed incident and maintenance history; Owner can publish/resolve entries from Control Center and both actions are audit logged. The public status page now renders active and recent resolved entries. Latest API suite: 57/57 pass.
- Public System Status now queries `/api/health`, which verifies database connectivity but returns only a generic ready state. The integration suite now contains 55 passing checks.
- Added a published-only PostgreSQL Release catalog and Owner-only release publish/withdraw; added Owner-managed Roadmap items with statuses, priorities and audit records.
- Expanded existing HTTPS Control Center with Academy progress lookup, audited manual achievements, Support queue, release/roadmap editors and Nexus/Forum report triage.
- Public Roadmap and Releases pages load backend data and show truthful empty/error states. Latest isolated PostgreSQL API suite: 54/54 pass. Relevant JS parses and local page preview returned 200.
- Arsenal Password Generator now calls the existing cryptographic random generator, validates lengths 8–128, and no longer mislabels random-byte output as a password.
- Added shared PostgreSQL Forum topics/replies, filtered search, subscriptions, reports, moderator locking/pinning/soft delete with audit logging; exposed the same data in the website and native Desktop.
- Added Forum integration checks for cross-account visibility, search, replies, subscriptions, reports, staff review and role authorization (49 total API checks pass).
- Added `/map/` as a local-first evidence relationship graph with user-entered entities, source/date/confidence fields, JSON import/export and no network data collection.
- Extended the shared Academy from eight to nine authored courses. Website and WinUI read the same `courses.json` and, when authenticated, synchronize completion with the shared account API.
- Added server-persisted XP, levels, idempotent course completion, unlockable achievements, privacy-gated public progression, and Owner-only audited manual awards. Added achievement privacy to profile settings.
- Added private Support text attachments (`.txt`, `.log`, `.csv`, `.json`, max 128 KiB), server-side UTF-8 validation and SHA-256, ticket ownership checks, native file upload/download, and website upload/download.
- Configured test-only rate limit override; production default remains 30 requests/minute. Isolated PostgreSQL API integration: 36/36 checks pass, including attachment round-trip and cross-account denial, Academy XP/achievement awards, profile privacy, and owner-only moderation.
- Built native Desktop Release and `artifacts/AstatRadon-0.3.3-win-x64.zip` (SHA-256 `17D67CD0140D548A7F4AC2E41E579F879F34CF2256408163C6F2A4165AC154B2`). Superseded by local draft 0.3.4.
- No production site, VPS service or production database has been changed. The production backend still needs the tested additive migration and deployment before these newly added API features work for live accounts.

## Current checkpoint

### Desktop P0

- Added the native WinUI 3 project to `AstatRadon.sln` and built it with the current Core, Application, Infrastructure, and Server projects.
- Restored the existing Gateway login, registration, password recovery, API base URL, DPAPI session vault, and common account client.
- Added the missing public `POST /auth/forgot` route that queues a one-time password reset to the confirmed account email while returning the same response for unknown addresses; the Gateway now exposes HTTPS API base configuration before login so a stale route can be corrected.
- Nexus now reads and writes existing server channels/messages, supports the requested role filters, search, replies, edit/delete/pin/report, profile opening, periodic refresh, and older-history requests.
- Dispatch now reads shared backend news, shows category/search filters, pinned/unread state and image URLs, and provides Owner create/edit/delete controls. Server remains authoritative for Owner writes.
- Identity reads and edits currently supported profile fields, respects field visibility on public reads, shows/copies stable ASTAT ID, and never offers username or ID editing.
- Added a privacy-aware profile banner field through an additive schema migration, with native image-file selection and guarded PNG/JPEG/WebP validation; public website and desktop display the banner only when visibility permits. Existing level/achievement fields remain API-unavailable and are not fabricated.
- Native Academy loads nine shared authored courses and synchronizes completion to server-backed XP and achievements when signed in; local mode remains available.
- Official contacts are read from current platform settings; Owner can update them through the existing protected API.
- Arsenal groups existing local ToolEngine operations into the specified categories. Unimplemented integrations are explicitly `API Required` or `Coming Soon`.
- Moderation displays reports for authorized roles; current API only exposes report listing, so report resolution actions are not added.
- Added a local guest route for Arsenal and a case/research-notes manager backed by the existing SQLite `notes` table.
- Added persistent favorites/recent filtering for Arsenal via the existing SQLite settings store.
- Built local win-x64 drafts from the source WinUI project through `artifacts/AstatRadon-0.2.8-win-x64.zip`; the current Desktop shortcut and existing taskbar shortcut target 0.2.8; older archives were preserved.
- Interactive launch of packaged 0.2.6 restored the existing Owner session and verified native Academy cards, course content and quiz view. No test completion was written to the user's local progress.
- Nexus production 500 is traced from the read-only VPS journal to `Results.Forbid()` with missing `IAuthenticationService`. Source now returns explicit HTTP 403s and corrects role hierarchy (Member cannot see Moderator-only channels). Nexus + Support integration covers channel ACLs, history, messages, reports, ticket create/list/history/replies and staff-only status changes: 19/19 pass on isolated local PostgreSQL. Production still runs old backend; it was not changed.
- News, platform settings and Owner-only channel bypass now require both the Owner role and persistent Owner UUID resolved from the database (bootstrap UUID is fallback only).
- Added additive Support ticket/message tables and shared API. Each user sees their own tickets; Moderator/Admin/Owner can process tickets, set status/priority and have status changes recorded in Audit Logs. Website Support signs in to the existing API using session-only browser storage; Desktop Support is native WinUI.
- Current local draft `artifacts/AstatRadon-0.2.6-win-x64.zip`, SHA-256 `C810BA8228701D98456965BE915A76766125B4C247A35ED4140852CC87989F37`. Desktop shortcut and existing taskbar link now target its package launcher.
- `dotnet build src/AstatRadon.Server/AstatRadon.Server.csproj -c Release --no-restore`: 0 warnings/errors. Desktop Release: 0 errors, existing recovered-code warnings remain. Nexus + Support API integration: 19/19. Website preview returned HTTP 200 for homepage, Academy, course JSON (8 courses), and Support. Academy/Support JavaScript syntax checks passed.
- Ran the additive banner migration on the isolated local PostgreSQL test database only; no production schema was touched.
- The launcher inspection reports missing PostgreSQL 18/local server scripts in this portable draft. This does not block the cloud-backed app login, but the splash currently shows those optional local services as unavailable.

### Still open in P0

- Native integration is implemented for Nexus, Dispatch/Owner news editor, Identity, ASTAT ID, official settings, Arsenal, Academy/Rank, Support and moderation. Current local Desktop/API package is 0.4.41; production remains on its existing deployment.
- Owner-only news create/update/delete now writes Admin Audit Logs atomically with the news mutation. This source change has a successful release build; no isolated CRUD run was done because the current instruction prohibits checks.
- Profile API exposes only privacy-approved fields, opt-in Forum activity, Rank/XP and earned achievements; responses use `no-store`/
osniff`. Desktop and Website render the same shared profile data.
- Native Arsenal maps the requested categories to existing local operations and configured public sources; search, favorites, recents, authorization prompts and API Required states are present. Unavailable provider functions remain explicit rather than returning fabricated results.
- Remaining P0 work is release verification: test Owner news CRUD and other API changes on an isolated backend, then prepare production backup/rollback. No production switch is authorized by this task.

### P1 Website and P2 integration

- Website source and the 0.4.41 candidate contain the Intelligence Network landing page, public `/u/{username}` profiles, Academy/CTF, Rank/achievements, `/intelligence/`, Forum, browser Arsenal, Support, Releases, Roadmap, System Status and the extended existing Control Center. Website profile activity is opt-in; private data is omitted. Website and native clients use the existing API/schema rather than a second account store.
- The browser Arsenal keeps passwords/files local where applicable, uses bounded public lookups and reports missing credentials/dependencies honestly. Intelligence results do not infer actor geolocation; threat-feed providers remain API Required until server credentials are provisioned.
- Server release prep for 0.4.41 includes the API publish output, the preserved-dist website candidate, Nginx routes (including `/profiles/`), API/site per-file checksums, and a backup/rollback runbook. The preparer excludes PDBs and rejects sensitive-looking key/credential/dump files.
- Desktop/API 0.4.41 and Website 0.4.41 candidate builds completed. No test suites or GUI/screen checks were run, per the current instruction. The local Admin/news audit implementation compiled as part of the release build.
- Remaining P2: run additive migrations and integration checks on an isolated database/server, inspect the actual live Nginx/service/symlink state, create verified root-only backups on the VPS, rehearse rollback, then obtain separate owner approval before production deployment. Current Nginx/VPS state has not been read or changed in this continuation; prior deployment notes contain conflicting release target names, so they must not be used as the live backup target.
- Production website/API/database remain untouched. Optional public-provider secrets are not included in source or the release-preparation bundle.

## Resume point

### Current local candidate · 0.4.57

- Homepage now provides interactive previews of seven platform areas and a local-only Arsenal demo for JSON, SHA-256, Base64, and URL parsing. Static example content is labeled as demo and is not presented as live user or threat data.
- Desktop/API, Website, and server-preparation artifacts were built for 0.4.57; shortcut targets were updated. No test suites or GUI checks were run. Production remains unchanged.

### Previous local candidate · 0.4.56

- Website Achievements now renders distinct accessible SVG marks for all ten server-defined achievement codes; awarding and catalog data still come from the shared API.
- Desktop/API, Website, and server-preparation artifacts were built for 0.4.56; desktop/taskbar shortcut targets were updated. No test suites or GUI checks were run. Production remains unchanged.

### Previous local candidate · 0.4.55

- Native Identity now has a single scrollable profile editor with labeled fields and independent visibility switches. Username and ASTAT ID remain immutable, and writes go through the existing backend profile API.
- Desktop/API, Website, and server-preparation artifacts were built for 0.4.55; shortcut targets were updated. No test suites or GUI checks were run. Production remains unchanged.

### Previous local candidate · 0.4.54

- Native Forum author names in both topic cards and replies open privacy-aware ASTAT Identity; the corresponding stable ASTAT ID stays visible.
- The 0.4.53 release-size/SHA-256 verification remains in Desktop and Website Releases.
- Desktop/API, Website, and server-preparation artifacts were built for 0.4.54; shortcut targets were updated. No test suites or GUI checks were run. Production remains unchanged.

### Releases update · 0.4.53

- Native Desktop and Website Releases support selecting a downloaded artifact and comparing its size and SHA-256 to the existing public catalog. Desktop uses streaming SHA-256 and fixed-time comparison; Website runs Web Crypto locally, never uploads files, and caps inputs at 256 MiB. Both UIs explain that this does not verify publisher signatures. Automatic installation remains disabled.
- Desktop/API 0.4.53 and Website 0.4.53 candidates were built. Desktop and the existing taskbar pin target the new package. Tests, screen review, and production deployment were not performed.

Continue from `C:\Users\_RoMaNtIk_\Desktop\AstatRadon-Recovery`. Latest local candidates are Desktop/API and Website 0.4.57. Remaining work includes unfinished integrations and release gates: isolated schema/API verification, fresh verified backups and rollback rehearsal. VPS layout has been read-only inspected. No production deployment without required approval. No GUI/screen or test suites used per instruction. Production remains unchanged.
















## Intelligence Evolution continuation · 2026-11-29

- Website `/intelligence/` now has URLhaus and ThreatFox IOC lookup backed by the existing ASP.NET API, with server-only keys, bounded upstream payloads, short caching, response-field allowlists, exact-match semantics and visible API Required states. No sample downloads or fabricated results.
- Added `/intel/providers` for safe provider readiness state and `/dispatch/public` for the latest eight published announcement summaries. The homepage now renders real news and Roadmap entries when the existing backend is available, and describes current integration states accurately.
- `/map/` remains as a compatibility redirect to `/intelligence/`. Updated the candidate Nginx routes and documented server key names in `docs/INTELLIGENCE_FEEDS.md`.
- Production is unchanged. The added provider API keys are not configured here; URLhaus and ThreatFox will correctly remain API Required until configured server-side. No tests or screen interaction were performed, as directed.
- Local Desktop build41 completed: `artifacts/AstatRadon-0.4.6-win-x64.zip`, SHA-256 `99033FFDBCD210277C916D0003D643A4BF3BFE820E368C727ACB5FC38C7A9012`. The existing Desktop shortcut and pinned taskbar shortcut now target build41.
- Local Website candidate rebuilt: `artifacts/AstatRadon-Website-0.4.6-candidate.zip`, SHA-256 `F2D8BD7B64E5EB64AB9E4D285EC936E28340E81428D63C63FAAF96B60CED293B`.

### Resume point

Continue the remaining ASTAT Intelligence Evolution items using the existing API and WinUI project. Latest work is source-only and has not been packaged or deployed. Next: reconcile required website routes/features against the current source, make targeted implementations, then produce a local candidate and update the one desktop shortcut/taskbar target. Avoid GUI/screen use. Do not publish production without its release gate.


## Current local candidate · 2026-11-29

- Desktop 0.4.7 build42: `artifacts/AstatRadon-0.4.7-win-x64.zip`, SHA-256 `2D87C8D96B493E0EB3E00382668D84FC182F3AE03CD98EE4EC07899790C0CC2F`; release build completed. The Desktop shortcut and existing taskbar pin point to the build42 launcher.
- Website 0.4.7 candidate: `artifacts/AstatRadon-Website-0.4.7-candidate.zip`, SHA-256 `28C90CDE47FE1EBAFD71A18A4BE16D089EE8BCC5B50D0D9133D0A1668D6E3DCC`. `/intelligence/` is canonical and `/map/` redirects.
- Preserved separate 0.4.6 build41 archive: `artifacts/AstatRadon-0.4.6-build41.zip`, SHA-256 `99033FFDBCD210277C916D0003D643A4BF3BFE820E368C727ACB5FC38C7A9012`. Restored the previous build40 package archive from `artifacts/portable-community-0-4-6-build40/AstatRadon`; reconstructed ZIP SHA-256 `A71696FA354460FAE52BAAC11E8FF525CA975D71F4D6EFB8E317BB5AD28ED378`.
- Remaining scope: continue mapping the task sections to current site/Desktop sources, implement remaining gaps, then prepare test-backend and production backup/rollback only at the release gate. ThreatFox/URLhaus stay `API Required` until server keys are provisioned. Production is unchanged. No test suite or screen was used.


## Current local candidate · 0.4.8 build43 · 2026-11-29

- Desktop source/package includes the current shared backend and existing native community features. Portable release build completed: `artifacts/AstatRadon-0.4.8-win-x64.zip`, SHA-256 `F9EBF9EAEBA66094516BBA9635DDB9D4702703271C44CC36B2C67CD99C683F07`. Desktop shortcut and taskbar pin target the build43 launcher.
- Website candidate: `artifacts/AstatRadon-Website-0.4.8-candidate.zip`, SHA-256 `F1D03B5E20F8E8F724D89361FC367E6D97B20B3141BDD99A4F7C33221A536E9F`. Includes canonical `/intelligence/`, `/achievements/`, live homepage feeds when routes exist, and extended `/forum/`.
- Forum uses shared PostgreSQL records, nine named categories, legacy category reads, tags, per-account usefulness votes, quote replies, bounded safe Markdown, subscriptions/reports and existing staff moderation endpoints. Achievement catalog reads the existing server catalog; awards remain server-granted.
- Additive migration creates the topic-tag column and vote table; production migration was not applied. No tests/screen used. Production remains unchanged.
- Remaining plan items should continue in focused slices. ThreatFox/URLhaus are still API Required until server keys are provisioned.


## Current local candidate · 0.4.9 build45 · 2026-11-29

- Added release channel Experimental to the additive schema constraint and Owner Control Center. Website `/releases/` filters Stable/Beta/Experimental. Native WinUI `Releases` page fetches the existing public release API, compares current `0.4.9` against the latest published Stable, lists release metadata and offers HTTPS links after displaying SHA-256. Auto-install remains disabled absent signed-package verification.
- Desktop ZIP `artifacts/AstatRadon-0.4.9-win-x64.zip` SHA-256 `520E7C1150EC21BE82421CBC38A4929A7DA9DD3AAE58FCE17672EE2F28567F7D`. Website candidate `artifacts/AstatRadon-Website-0.4.9-candidate.zip` SHA-256 `7E72DFF09A788BAA6DD64B537B9575E6D3FC28C587BADCE2BBA6F6D8C4C49F77`. The shortcut and existing taskbar pin target build45.
- Package build succeeded. Tests and screen interaction remain intentionally unrun. Production DB/backend/site unchanged; release migration remains unapplied there.


## Current local candidate · 0.4.10 build46 · 2026-11-29

- Native Arsenal now offers public IP prefix/ASN lookup through RIPEstat Network Info, local log-file summary (5 MiB, no line contents uploaded/displayed), and explicitly authorized TCP greeting inspection on a maximum of 16 manually selected ports.
- Desktop archive SHA-256 `25C1A27C567D886FC163AD470A1D4C8ACF523860B498DAC040F25FC1C7D02AFA`; Website candidate SHA-256 `8FB0775AB21B79EBB189AC3FCCACFC0C714119FFFFE86AE922DAD77609AE4EE2`. Release build succeeded. Desktop shortcut and existing taskbar pin point to build46.
- No tests/screen were run. No production changes. Remaining network OSINT items include public profile research and source verification; remain Coming Soon until a privacy-safe implementation is defined. Service results depend on endpoints sending an unsolicited banner and may be unavailable.


## Current local candidate · 0.4.11 build47 · 2026-11-29

- Native and Website Forum share the nine requested categories, topic tags, per-account votes, quote replies, subscriptions, reports and the same role-checked moderation routes. Native Desktop uses the shared account API and PostgreSQL rather than a local forum store.
- Desktop archive SHA-256 `24045E660C9EE16E3FE4B18C0EAD73A2721797A1E46E1E0D63D4BEB8848AA71D`; Website candidate SHA-256 `E2A3B4B47B1C48EE87ACB8614AA07EFB82E451BF79C4FFA65F2C00449D8B2907`. Build succeeded; shortcut and taskbar pin target build47.
- Tests/screens intentionally not used. Production remains unchanged.

- Added canonical `/u/{username}` public profile routing in Website source and the candidate Nginx snippet.

## Status health extension · local candidate 0.4.33 · 2026-11-29

- Added cached HTTPS probes for the configured public homepage and `/download/release.json` to the existing `/status/health` collector. Manifest reads are capped at 256 KiB and require a non-empty version and parts list; redirects and malformed responses remain non-operational. No host configuration, SMTP details or secrets are returned.
- The five-minute collector records Website and Downloads alongside API, Authentication, Community, Database and Email Service in the existing 30-day health history. Website UI now uses backend states/history and keeps direct checks only as fallback when the backend does not report a component.
- Desktop/API archive: `artifacts/AstatRadon-0.4.33-win-x64.zip`, SHA-256 `E1C57CD1A8CF826C4D544B8FE1E8C8B7FB264210EC5F824DAD8E511772923935`. Website candidate: `artifacts/AstatRadon-Website-0.4.33-candidate.zip`, SHA-256 `6FD71EA2C9ECDEDAD8034AA1ED4BA14A2C4F9320ADB0AFD1E5A6F574DB58E271`. Release builds completed.
- Desktop shortcut and existing taskbar pin now target `artifacts/portable-community-0-4-33-build62/AstatRadon/AstatRadon.exe`.
- No test suites, screen interaction, production migration or deployment were performed. Production remains unchanged. Backend migration and live HTTPS behavior still require the existing release gate.

## Control Center health · local candidate 0.4.34 · 2026-11-29

- Extended the existing Control Center System Health view with component states from `/status/health`, including the shared Website, API, Authentication, Community, Database, Email Service and Downloads checks. The UI builds text-only cards and shows an explicit unavailable message when the route is not exposed by the current server.
- The legacy API build/database summary remains visible. Added a direct link to the public Status page.
- Desktop/API archive: `artifacts/AstatRadon-0.4.34-win-x64.zip`, SHA-256 `B00235B226172253DBAA63B1CCFDEA5C4D8063F9220E95EEC28B99D4C1DAF35C`. Website candidate: `artifacts/AstatRadon-Website-0.4.34-candidate.zip`, SHA-256 `19E804909CCA0EBED94141EDEF6344AA9D05E07DF31FC07B1572799D0BF6F969`.
- Desktop shortcut and existing taskbar pin target the 0.4.34 launcher. No test suites or screen interaction were used. Production remains unchanged.

## Academy course editor and shared catalog · local candidate 0.4.35 · 2026-11-29

- Added an additive PostgreSQL `academy_catalog` row and public `/academy/catalog` projection. Owner-only `/account/admin/academy/catalog` read/write endpoints use the persistent Owner UUID check and record each save in Admin Audit Logs. The server validates a bounded JSON catalog and all required course IDs, lesson text, answer choices and answer indexes.
- Quiz answer indexes are no longer shipped in public `courses.json` or returned by the public API. The authenticated `/academy/quiz/check` endpoint verifies choices; `/academy/complete` independently checks again before granting XP. The app and website fetch the shared catalog with bundled lesson text as fallback. Website local progress is keyed by stable course IDs, with existing numeric local marks migrated.
- Added the Owner-only Control Center JSON editor for lesson content, quiz choices and correct answer indexes. Editor writes go through the API and are audited. Added candidate Nginx routes for the new catalog and answer-check endpoints.
- Desktop/API archive `artifacts/AstatRadon-0.4.35-win-x64.zip`, SHA-256 `48CF62EB7B7FCAB9BD80441299EC9E9B3B0ECCB3C9746F80A6DEC2701647AF1D`; Website candidate `artifacts/AstatRadon-Website-0.4.35-candidate.zip`, SHA-256 `A3F8F4DEEE07F95A8D05029641BD30FC06B5130A6C76DCDE2727DE113438FC8D`. Release builds completed; desktop shortcut and taskbar pin target 0.4.35.
- No test suites or screen interaction were used. Production migration/routes/content were not changed. Catalog migration and live endpoint behavior remain pending the production release gate.

## Academy shared catalog completion · local candidate 0.4.36 · 2026-11-29

- Finalized server catalog validation to preserve all nine required Academy course IDs while allowing Owner-authored content updates/additional courses. Public and privileged catalog responses carry `no-store`; the Owner response is `nosniff` and remains protected by persistent UUID role checks.
- Rebuilt after the latest API validation and quiz UI changes. Desktop/API archive `artifacts/AstatRadon-0.4.36-win-x64.zip`, SHA-256 `E893308E7B2F9D6B0ECAE4E1F1BA075BEA6949F85C1716A20FD7520A0A21E625`; Website candidate `artifacts/AstatRadon-Website-0.4.36-candidate.zip`, SHA-256 `870BF95F436DE5CB8ACE210DDB9F2CD9A03338826539C4D0F2DB1F25A7984C3E`. The Desktop shortcut and pinned taskbar shortcut now target build 0.4.36.
- No test suites or screen interaction were used. Production remains unchanged; Nginx/backend/PostgreSQL migration must be deployed together after the release gate.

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

## 0.4.42 · live Moderation queue · local candidate

- Added a distinct Control Center Moderation view with a role-filtered queue of confirmed accounts that have active blocks, suspensions, chat restrictions, review flags or warnings. The queue omits email and UUID, displays the account ASTAT ID and relevant status/reason, and limits results to 100.
- Added `GET /account/admin/moderation/queue`, which requires Moderator+ and returns `no-store`; available actions are additionally constrained by the UI, while the existing server moderation endpoint remains authoritative and writes audit records.
- Added the exact Nginx candidate route. Desktop/API archive SHA-256 `87299754E91F22B9C25FF87D3B6838200572313808ED6CC15065266D839D8774`; Website candidate SHA-256 `0F5691084A5CDE5C3A69CB58748A0579417B54B7912F116FA053DCD93F2B272E`; server preparation bundle SHA-256 `8645357AED74453C4279D5CB912A860A9298AC1C1339080F5F179DE9A5DE11F4`.
- Release build completed. Tests/screens were not run per instruction. Shortcuts target 0.4.42; production remains unchanged.

## 0.4.43 · native Moderation queue · local candidate

- Desktop now consumes the existing `GET /account/admin/moderation/queue` endpoint and renders the active moderation cases in native WinUI. Selecting a case opens the existing user lookup/action flow; server-side permission checks and audit logging remain the source of authority.
- Desktop/API, Website and server-preparation package hashes are recorded in `CHANGELOG.md`. The local Desktop shortcut and existing taskbar link target 0.4.43.
- Build completed. No test suites, screen interaction, production migration or deployment were performed. The remaining work continues through the original Intelligence Evolution scope; release gates are not implementation completion.

## 0.4.45 · native Nexus real-time candidate

- Added authenticated per-channel SSE notifications to the shared API. Native Desktop reloads server-authoritative history on message create/edit/delete/pin events, reconnects with bounded backoff, and keeps periodic polling as a fallback. Events contain message IDs only.
- Desktop/API build completed. Website and server release candidates are prepared locally; hashes and runbook are in `CHANGELOG.md` and `docs/PRODUCTION_RELEASE_0.4.45.md`. Desktop shortcut and taskbar target 0.4.45.
- No tests/screens or production changes. Real-time events become available to users only after the matching server release passes its integration and approval gates.

## 0.4.46 · session-aware Nexus stream

The SSE endpoint now revalidates session and channel permissions for each event and keepalive, disconnecting revoked/downgraded accounts. Desktop/API, Website and server-preparation candidates were rebuilt; hashes are recorded in `CHANGELOG.md`. The Desktop shortcut and taskbar pin target 0.4.46. Tests/screens and production release were not performed.

## 0.4.48 · shared Nexus live updates

Website and native Desktop now consume the same authenticated per-channel SSE event route and reload canonical shared history. Website event bursts are coalesced; session refresh and stream cancellation are tied to the existing login/channel lifecycle. Candidate hashes are in CHANGELOG.md. The Desktop shortcut and taskbar pin target 0.4.48. No tests/screens or production changes.

## 0.4.49 · truthful Desktop release version

Desktop now derives the displayed release version from its assembly; the release packager stamps Desktop/API assembly metadata from the selected version. Packaged Desktop metadata is 0.4.49.0. Candidate hashes are in CHANGELOG.md; shortcuts point to 0.4.49. Build completed; no tests/screens or production changes.

## 0.4.50 · versioned public-source requests

Public-intelligence HTTP clients in Desktop/API identify themselves using the actual release version from assembly metadata. Desktop/API and companion candidates built; hashes are in CHANGELOG.md. Desktop shortcuts target 0.4.50. No tests/screens or production changes.

## 0.4.51 · Nexus history fallback

The Website workspace refreshes the visible channel's shared history every 30 seconds while SSE is connected, recovering missed events and temporary stream outages. The timer stops on logout. Candidate hashes are in CHANGELOG.md; shortcuts target 0.4.51. No tests/screens or production changes.

## 0.4.52 · Desktop release integrity check

The native Releases page can select a downloaded artifact and compare its size and streaming SHA-256 to the existing release catalog. Constant-time hash comparison is used. The result explains that a hash comparison is not a publisher-signature check, and automatic installation remains disabled. Portable archive hash and current shortcut targets are in CHANGELOG.md. Build completed; no tests/screens or production changes.

## 2026-12-18 PostgreSQL probe correction
- Added a correctly shaped unauthenticated moderation-appeal probe so the integration suite reaches authentication instead of stopping at request validation.
- CI confirmed the configured Owner settings step-up probe passes and role-denial matrix passes. PostgreSQL integration stopped on malformed empty appeal input; corrected the fixture. The rerun is pending. Production remains unchanged.

## 2026-12-18 route matrix follow-up
- PostgreSQL integration passed configured Owner step-up, Owner role denial, and all 46 anonymous feature probes. The route inventory then flagged the newly added authenticated professional-status catalog as missing from the explicit probe list; added it and queued another CI run. Production remains unchanged.
- CI also exposed a stale ServerChecks source-text expectation for the unknown-role fallback. Updated the assertion to match the existing fail-closed `HashSet<string>` implementation. Local Release solution build, ServerChecks, Desktop Smoke, and the 86 Community/78 Program route inventory pass. PostgreSQL CI rerun is pending; production remains unchanged.
- The PostgreSQL rerun then passed all 47 anonymous Community probes and all one-to-one route mappings; its final count assertion still expected 84 although the verified inventory contains 86 endpoints. Updated the count. The current CI run is rebuilding and rechecking; production remains unchanged.
- Windows CI then reached the RBAC guard and exposed one more stale source-text expectation: role permission filtering now materializes with `.ToArray()`. Updated that guard; local checks and a new CI run are pending. Production remains unchanged.
- The latest PostgreSQL run passed all 86 Community route classifications; its next assertion still expected 67 Program routes, while the verified inventory contains 78. Updated the assertion and queued another run. Production remains unchanged.
- The next PostgreSQL run reached role scope tests and exposed a conflicting fixture that expected ContentManager to publish official news. The spec reserves that operation to Owner, and backend checks already enforce it; updated integration expectations to verify 403 and prevent test data creation. Production remains unchanged.
- The following API run passed that Owner-only news check and then found an obsolete hard-coded count of 12 professional statuses, while the catalog has since grown to 24. Replaced it with a direct check for all 14 requested statuses plus legacy Analyst. Production remains unchanged.
- Windows CI exposed CRLF/LF differences in the RBAC source-text assertion (the equivalent local check passed on LF). The guard now normalizes line endings before checking; new CI run pending. Production remains unchanged.
- PostgreSQL CI then confirmed the 14 requested statuses and passed status assignment/history probes, but exposed stale custom-role fixtures that omitted required reauthentication and used a removed DELETE route. Updated create/edit/delete probes to match the protected API. Production remains unchanged.
- The next PostgreSQL run passed custom role creation and escalation-denial checks, then showed successful role assignment also requires step-up proof. Added it to successful assignment fixtures; production remains unchanged.
- The following API run passed custom role assignment and edit, then showed the priority-increase rejection probe also needs valid step-up proof to reach the intended validation. Updated its fixture; production remains unchanged.
- The next run still did not return the role-change row from the filtered API list. Since the assignment endpoint writes both role and admin audit records in the same transaction, changed this persistence assertion to verify the exact row directly in the isolated database; other checks continue covering audit endpoint authorization. Pending CI rerun. Production remains unchanged.
## PostgreSQL integration follow-up · 2026-12-18

The latest CI run reached the Owner-only Roadmap probe, where its invalid test category caused an early 400 instead of the expected authorization response. The run also exposed missing cleanup for fixture rows in `role_audit`. Both test-fixture issues are corrected and verified: GitHub Actions run 50391110736 passed both the PostgreSQL community authorization integration and Windows release/regression jobs. The Windows job passed Release build, ServerChecks, Desktop Smoke, legal release gate, and Website/Control Center regressions. No production deployment.

## Native Desktop Community Settings · 2026-12-18

Added a capability-gated native Desktop page for channel publication policies. It loads role/status catalogs from the server and saves through existing backend authorization. Verification: full solution Release build passed (0 warnings/errors); Desktop Smoke passed. GitHub Actions run 50394296909 passed PostgreSQL community authorization integration and all Windows release/regression checks; the refreshed x64 portable artifact is recorded below. Production was not deployed.

Portable x64 candidate built: `artifacts/AstatRadon-0.5.0-admin-community-20261218-win-x64.zip`, 149,624,226 bytes, SHA-256 `734ED4F1E7EC0268A1B27AB242DC3DD3A359D2BD443C6DDC1A328B9D6797B798`.

## Desktop settings split · 2026-12-18

Added separate Desktop navigation and filtered settings views for account security, local storage, API integrations, and release management. Personal Settings no longer includes account-security controls, API credentials, local backups, or release controls. Owner-only Platform Administration displays current server metadata; Official Contacts are shown and edited on a separate Owner-only route. Server-backed edits continue using the existing reauthentication request.

Verification: Full solution Release build passed with 0 warnings/errors; Desktop Smoke passed after navigation and policy updates; ServerChecks passed; all 63 Website scripts passed. x64 portable build: `artifacts/AstatRadon-0.5.0-admin-settings-20261218-win-x64.zip`, 149,625,482 bytes, SHA-256 `03CE53B41BA8509B9A88D6C6CA0009F972D3BDEB87B700A8D1F11D24E998B32B`. GitHub Actions run 50396159338 passed the Windows release/regression suite and PostgreSQL community authorization integration. No production deployment.

## Server Security Policies · 2026-12-18

Added `GET /account/admin/security-policies`, protected by `ManageSecurity`, with `no-store` caching. It reports server-effective API/authentication request limits, authentication throttle routes, whether TOTP encryption and Owner identity are configured, and no secret values. The native Desktop and Website Control Center expose the same live read-only view, hidden unless the server capability is present. Website source, embedded API assets, localization, and compressed variants are synchronized.

Verification: Full solution Release build passed with 0 warnings/errors; ServerChecks, Desktop Smoke, all 74 Website scripts, public legal gate, and 86 Community/79 Program route inventory passed. GitHub Actions run 50400109926 passed the Windows Release/regression job and full PostgreSQL API authorization integration. x64 portable package: `artifacts/AstatRadon-0.5.0-admin-security-policies-r1-20261218-win-x64.zip`, 149,628,095 bytes, SHA-256 `EC5A9A040EE74337E27C5383F05C930DE593ED30ACB22C21C57C6A12920AE77B`. No production deployment.
## Desktop administration user directory · 2026-12-22

Completed the next administration parity slice in the native Desktop app. Administrator user search now sends server-side state/role filters, sort field/direction, page number, and selectable page size; it reads authoritative total/page headers, shows a five-column directory view, and supports previous/next pages. The role filter is populated from the server role hierarchy. Existing detail and moderation actions remain available, and API authorization remains unchanged.

Verification: full solution Release build passed with 0 warnings/errors; Desktop Smoke and ServerChecks passed. GitHub Actions run 51009724281 passed Windows Release/regression checks and PostgreSQL community authorization integration. x64 portable archive `artifacts/AstatRadon-0.5.0-admin-users-r2-20261222-win-x64.zip` contains 818 files, no PDB files, size 149,633,576 bytes, SHA-256 `E15CE4E978E29375C6741EFC9D168852823B1D64C3525E5D172F6494F09D58FA`.
## ASTAT BLACK OPS — публичное описание · 2026-12-22

Созданы RU/EN README, манифест, архитектурные, roadmap, security, ethics, acceptable-use и contribution документы. Каталог перечисляет все 25 модулей и отличает частичные существующие компоненты от запланированных функций. Добавлены RU/EN исходные страницы `/black-ops/`, блок объявления, ссылки с главной, метаданные, Schema.org, `sitemap.xml`, `robots.txt` и локальный regression guard. Опубликованный снимок `sites/astatradon/dist` не менялся. Production-сайт этим коммитом не обновлён.

Публичный page smoke test проходит. Проверка полного сайта и release gates ещё продолжается. Запланированные закрытые функции не объявляются реализованными.

## ASTAT BLACK OPS — публичный информационный этап · 2026-12-22

Подготовлены русская и английская версии публичной документации и страницы `/black-ops/`. Каталог содержит все 25 модулей и явно различает частичные базовые возможности от запланированных функций BLACK OPS. На главной странице добавлена ссылка и анонс; добавлены метаданные страниц, Schema.org, sitemap.xml и robots.txt. Публичные материалы не содержат закрытых расследований и не объявляют закрытую роль или инструменты запущенными. Официальный Support указан как канал контакта.

Проверка: все 75 локальных проверок сайта прошли, включая тест BLACK OPS, локализацию и юридический release gate; `git diff --check` прошёл. Реальные безопасные скриншоты и визуальная проверка браузера, мобильного вида и доступности ещё не выполнены. Изменить описание и темы репозитория через доступные инструменты записи не удалось. Исходники на ветке GitHub, но на live-сайте маршруты BLACK OPS и анонса пока возвращают 404. Публикация кандидата блокируется существующим legal gate: документы Terms/Privacy помечены как неутверждённые. Обходить gate нельзя; live выпуск — только после утверждения юридических страниц и штатных release checks.

The public announcement is now available as separate Russian and English source pages with Article metadata and sitemap entries; the focused BLACK OPS test verifies both. Live deployment remains behind the existing unapproved Terms/Privacy legal gate.


#### Дополнение · 2026-12-22

Добавлены отдельные RU/EN страницы анонса эксперимента, Article metadata и sitemap entries; их проверяет BLACK OPS regression test. Коммит c90c7c6 отправлен в GitHub; GitHub Actions #1177 завершился успешно (Windows Release, ServerChecks, Desktop Smoke, Website regressions и PostgreSQL integration). Закрытый этап по-прежнему не начат, поскольку публичная публикация и проверка визуальных материалов остаются открытыми.

Визуальный предпросмотр обеих страниц BLACK OPS и анонсов выявил и помог исправить ссылку на CSS в английском анонсе. Регрессионный тест проверяет корректные CSS-пути RU/EN; после исправления все 75 локальных Website/tool проверок прошли. Мобильная ширина и экранный диктор ещё не проверены.

GitHub Actions #1179 для коммита `2b7b2ea` завершился успешно: Windows Release, ServerChecks, Desktop Smoke, юридический release gate, Website/Control Center regressions и PostgreSQL community authorization integration. Production-сайт не развёртывался.

Публичный GitHub API повторно подтвердил описание репозитория и все десять требуемых topics: cybersecurity, digital-forensics, ethical-hacking, incident-response, investigation-platform, osint, red-team, security-research, threat-intelligence, windows. Ранее статус «не удалось обновить» устарел. Это обновление метаданных репозитория не меняет блокировку публикации сайта: Terms/Privacy всё ещё требуют одобрения владельца.

На RU/EN исходных страницах добавлена отдельная мобильная раскладка слогана; узкий headless-предпросмотр показал, что короткие строки помещаются. BLACK OPS public regression test подтвердил обе версии и проходит. Полная проверка реальных CSS viewport, клавиатуры и screen reader всё ещё не закрыта.

Подготовлены безопасные RU/EN скриншоты публичной страницы из локального исходника (`docs/assets/black-ops-hero-ru.png`, `black-ops-hero-en.png`) и добавлены в оба README. На изображениях нет входа, персональных или закрытых данных. Это изображения исходной страницы; production URL пока не опубликован.

## BLACK OPS — защищённое членство, серверная основа · 2026-12-22

Добавлена отдельная PostgreSQL-модель текущего доступа BLACK OPS и append-only история назначений/отзывов. Она не заменяет единственную административную роль аккаунта. Owner-only API требует настроенную Owner identity, MFA владельца, повторную проверку пароля и TOTP/одноразового recovery proof; для включения доступа у цели должна быть включена MFA. Причина обязательна, состояние и история доступны только через защищённые маршруты. При реальном изменении членства сервер отзывает сессии цели. Runtime-проверка отказывает при выключенном членстве/MFA либо заблокированном, неподтверждённом или удалённом аккаунте.

Проверки серверной основы: Release сборка Server и ServerChecks без предупреждений/ошибок; ServerChecks, матрица маршрутов для 86 Community и 83 Program routes, синтаксис integration scripts и BLACK OPS public regression прошли. PostgreSQL-позитивные сценарии назначения/отзыва не выполнялись, миграция не применялась к базе. Desktop экран управления доступом теперь реализован, но закрытые рабочие маршруты и модули ещё не реализованы. Эта основа не опубликована в production.
## ASTAT BLACK OPS — protected specialist role foundation · 2026-12-22

Added the fixed `BlackOperationsSpecialist` role to a separate BLACK OPS role catalog with Russian/English title, BOS abbreviation, color, insignia, and `AccessBlackOperations` permission. The role is system-defined and not assignable through platform role administration. Access checks now require the assigned role, its permission, MFA, and an eligible account state. Owner access views return role metadata while preserving existing response fields; Desktop displays the title. ServerChecks covers catalog metadata and non-admin separation, and the PostgreSQL Community API integration checks assignment/API responses and confirms the account administrative role is unchanged. Public RU/EN copy identifies the feature as partial and lists unavailable capabilities. Verification: Release build (0 warnings/errors), ServerChecks, Desktop Smoke, 65 Website tests, route inventory (86 Community/87 Program), PowerShell integration-script syntax, and Startup `--inspect` passed locally. GitHub Quality run [#1199](https://github.com/AstatRadon/AstatRadon/actions/runs/51042865995) passed both Windows regression/security checks and PostgreSQL integration. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-specialist-role-20261222-r3-win-x64.zip`: 149,646,973 bytes, SHA-256 `C37670594EDB4E560C4182EC1772733F231CBA3CAF42E3D3B5AD270B9117F0BF`, 821 entries, no PDB files. No production deployment.
## ASTAT BLACK OPS — Operation Center member assignment · 2026-12-22

Operation leads can assign an active `BlackOperationsSpecialist` with MFA to a non-closed operation by ASTAT ID or UUID. The target's role, capability, MFA, confirmation and account state are rechecked while rows are locked in the transaction. Only assigned operation members can read its roster. Assignment reason and role are written to operation audit history in the same transaction. Desktop displays the roster and provides lead-only assignment controls. The integration suite now covers unassigned-session denial, nonmember roster denial, successful assignment, scoped listing, non-lead denial and reasoned audit. Local verification: Release solution build (0 warnings/errors), ServerChecks, Desktop Smoke, 75 Website checks, route inventory (86 Community/89 Program), API-script syntax, and Startup `--inspect` passed. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-operation-team-20261222-r4-win-x64.zip`: 149,648,751 bytes, SHA-256 `6B2B71E0B30972D4C778C5C8979031D7A613BD65D33BEC6928E29DCB480A84BB`, 821 entries, no PDB files. GitHub PostgreSQL integration remains pending. No production deployment.

## ASTAT BLACK OPS — Operation Center tasks · 2026-12-22

Added operation task storage and protected routes for listing, creation, and status changes. Leads can create tasks on non-closed operations and may assign them only to an existing operation member. Every member can list tasks for operations they belong to; only the lead or assigned member can update task status while the operation remains open. Creation and status changes are appended to operation history in the same transaction. The Desktop displays the scoped task list and provides lead-only task creation plus lead/assignee status controls. Approval workflow, per-task reassignments, and due dates are not implemented. RU/EN BLACK OPS docs and the static public page now describe the exact partial state.

Local verification: Release solution build passed with 0 warnings/errors; ServerChecks and Desktop Smoke passed; all 65 Website regression scripts passed; route inventory passed for 86 Community and 92 Program method/path routes; API integration-script syntax and `git diff --check` passed. The full PostgreSQL CI integration covers lead task creation, assignment, member listing, nonmember/analyst denial, assignee status transitions, and transactional audit history; GitHub Quality run [#1208](https://github.com/AstatRadon/AstatRadon/actions/runs/51051583494) passed both Windows and PostgreSQL jobs. Portable x64 archive: `artifacts/AstatRadon-0.5.0-blackops-operation-workflow-20261222-r6-win-x64.zip`, 149,652,370 bytes, SHA-256 `2C165146DC5000812AFCE991C07F786855DBA605E78856BDE37215169C8CFD70`, 821 entries, no PDB files; bundled launcher `--inspect` passed. Production Website/API/database were not changed.

## ASTAT BLACK OPS — Attack Surface Analyzer · 2026-12-22

Added operation-scoped manual surface inventory for domains, technologies, services, certificates, and configurations. Writes require an active approved operation, membership, and a case-insensitive exact match of the entered scope reference against one declared comma-, semicolon-, or newline-separated scope item; partial substring matches are denied. Reads are operation-member-only, closed operations reject writes, and successful additions are audited. This feature performs no network scan or external enrichment. Desktop entry/listing and RU/EN public descriptions identify these limits.

Verification: GitHub Quality run [#1226](https://github.com/AstatRadon/AstatRadon/actions/runs/51068772248) passed both the PostgreSQL authorization integration suite and Windows Release/regression job. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-attack-surface-20261222-r1-win-x64.zip` is 149,667,720 bytes, SHA-256 `DE5A2EFB27A4200E4915B548E54EE50F46A0B12BC843DB262BBEDDA87169CB00`, with 821 entries, 544 Desktop payload files, the launcher, and no PDB files. Production Website/API/database were not changed.

## ASTAT BLACK OPS — Vulnerability Hunter EPSS lookup · 2026-12-22

Added public FIRST EPSS lookup by exact CVE ID to the API and Desktop Threat Intelligence catalog. Input is restricted to 1–20 CVE identifiers; upstream replies are bounded and use the hardened redirect-disabled HTTP handler. Scores include EPSS, percentile, date, and source, with an explicit explanation that a score neither establishes severity nor proves that an affected version is present. NVD/CVSS and CISA KEV remain separate lookups. Exact NVD CPE 2.3 product/version applicability lookup is now available as a read-only API and Desktop operation; it requires concrete vendor/product/version fields and returns only records NVD marks vulnerable, with CVSS and provenance. This remains a partial Vulnerability Hunter: no inventory discovery, operation-linked findings, automated remediation, or full ecosystem applicability resolution is provided.

Local verification: full Release solution build (0 warnings/errors), ServerChecks (including mock FIRST response, invalid input, and transport guard), Desktop Smoke, all 76 Website/tool regressions, API integration script syntax, and the 86 Community/104 Program route inventory passed. GitHub Quality run [#1229](https://github.com/AstatRadon/AstatRadon/actions/runs/51072993608) passed the PostgreSQL authorization integration and all Windows release/regression checks after the stale route-count assertion was corrected. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-epss-20261222-r1-win-x64.zip`: 149,668,833 bytes, SHA-256 `C9128B0E674CB4DF49F868804C314D782A871E78F49694D48C6A31FBFAA5A8AA`, 821 entries, 544 Desktop payload files, launcher present, no PDB files. No production deployment.

## ASTAT BLACK OPS — NVD CPE applicability lookup · 2026-12-22

Added bounded, read-only exact CPE 2.3 NVD vulnerability lookup to the API and Desktop. The parser requires concrete vendor/product/version fields; the server requests NVD `cpeName` plus `isVulnerable`, bounds upstream data and returns CVE identifiers, descriptions, CVSS, and NVD provenance. The UI states that no result does not prove safety. Full Release build passed (0 warnings/errors), ServerChecks passed mocked matching and invalid wildcard-version rejection, Desktop Smoke passed, and route inventory passed (86 Community / 105 Program). Website description is updated in source; all 11 available Website/tool regressions passed. Portable archive was rebuilt and verified (821 entries, 544 Desktop files, launcher present, no PDB files). The PostgreSQL-backed API integration script could not start because this checkout has no `.tools/services/local-pg.xml`. Production is unchanged.
Portable archive: `artifacts/AstatRadon-0.5.0-blackops-cpe-20261222-r1-win-x64.zip`, 149,669,788 bytes, SHA-256 `0B38813A9C10A4E9A2E923236DFDDAE266E19EA7F6C4242797AFB3BBC6F56491`; 821 entries, 544 Desktop payload files, launcher present, no PDB files.

## ASTAT BLACK OPS — Exploit Laboratory offline exercise · 2026-12-22

Academy CTF now includes a synthetic offline software-version applicability exercise with server-validated answer and XP. It does not execute code or contact a network target. Public RU/EN module catalogues identify the feature as partial; virtual machines, snapshots, and restore remain unavailable. Release build, ServerChecks, Desktop Smoke, and 11 Website/tool regressions passed. PostgreSQL integration could not start because this checkout has no `.tools/services/local-pg.xml`. Production remains unchanged.
Portable archive: `artifacts/AstatRadon-0.5.0-blackops-lab-20261222-r1-win-x64.zip`, 149,670,186 bytes, SHA-256 `D8FC3F23D7168209D219FF0F5E08AA1511FE4600A610572A0BDA027443D8C35E`; 821 entries, 544 Desktop payload files, launcher present, no PDB files.

## ASTAT BLACK OPS — Reverse Engineering Lab initial parser · 2026-12-22

Desktop File Inspector now performs bounded local static PE/ELF inspection on files up to 16 MiB. It shows architecture, PE COFF timestamp/type/subsystem, ELF object type/entry point, sections, imported library names, and up to 40 initial printable strings. Files are never executed or uploaded. PE certificate-table presence is not described as trust. Authenticode validation, deeper metadata extraction, disassembly, and more formats remain unavailable; module 09 is partial. Release build (0 warnings/errors), ServerChecks, Desktop Smoke, and 11 Website/tool regressions passed. PostgreSQL integration could not start because `.tools/services/local-pg.xml` is absent. Production is unchanged.

## ASTAT BLACK OPS — Reverse Engineering Lab metadata · 2026-12-22

Extended the bounded PE/ELF static report with PE COFF timestamp, image/DLL kind, and subsystem, plus ELF object type and entry point. Desktop displays the additional fields. Synthetic fixtures assert the reported metadata; no binary is executed or uploaded. This remains a partial local inspector, not a disassembler or signature verifier. Release build passed with 0 warnings/errors; ServerChecks, Desktop Smoke, all 11 Website regressions, and `git diff --check` passed. Portable x64 archive: `artifacts/AstatRadon-0.5.0-blackops-reveng-meta-20261222-r1-win-x64.zip` (149,679,534 bytes; SHA-256 `109B592BE7BDF7C4CBC7CB3B7D3855EF57E9B0D5BD367D09E08BAE11EB6D57CD`; 821 entries, manifest and launcher present, no PDB files). Production is unchanged.

## ASTAT BLACK OPS — Authenticode validation · 2026-12-22

Desktop File Inspector now calls Windows `WinVerifyTrust` with the generic Authenticode policy, no user interface, cache-only URL retrieval, and no revocation check. It reports trusted and failed checks distinctly, including unsupported subjects, invalid digest, untrusted root, expired certificate, and explicit distrust. The selected file remains open read-only during verification; no sample runs and no file is uploaded. Smoke checks reject an unsupported text file and accept the locally installed signed Chrome executable. Authenticode is currently Windows-only; ELF signature verification, signer identity display, revocation checking, and disassembly remain open. Release build passed (0 warnings/errors), ServerChecks passed, Desktop Smoke passed, and all 11 Website regressions passed. Portable x64 archive: `artifacts/AstatRadon-0.5.0-blackops-authenticode-20261222-r1-win-x64.zip` (149,681,844 bytes; SHA-256 `35BF050F825564CE8E28071670C3A71F9E8093072881CA663FED2A65B4B70290`; 821 entries, 543 Desktop files, launcher and manifest present, no PDB files). Website source and GitHub text were updated; production is unchanged.
Portable archive: `artifacts/AstatRadon-0.5.0-blackops-reveng-20261222-r1-win-x64.zip`, 149,677,318 bytes, SHA-256 `BA3F45E1FA1EDB630977563582333E7320166435FB3536EFD544CB35390C0E3E`; 821 entries, 544 Desktop payload files, launcher present, no PDB files.
Portable archive: `artifacts/AstatRadon-0.5.0-blackops-reveng-20261222-r1-win-x64.zip`, 149,677,318 bytes, SHA-256 `BA3F45E1FA1EDB630977563582333E7320166435FB3536EFD544CB35390C0E3E`; 821 entries, 544 Desktop payload files, launcher present, no PDB files.

# ASTAT BLACK OPS checkpoint · scoped passive DNS recon · 2026-12-22

Network Recon now has an operation-scoped passive DNS action in the Desktop client and API. It accepts one public A, AAAA, MX, or TXT query only when the caller has the separate `UseTools` capability, is an operation member, the operation is active, and the normalized domain exactly matches a declared scope item. The request uses Cloudflare DNS-over-HTTPS, returns at most 50 bounded answers, identifies source and observation time, disables caching, and writes the domain/type/answer count/source/time to the operation audit. No port scanning or other active probing is performed. Public module pages now describe this exact partial capability.

Release solution build passed with 0 warnings and 0 errors; ServerChecks passed (the new endpoint, capability gate, and audit marker are included in regression assertions); Desktop Smoke passed; all 66 Website tests passed. A PostgreSQL-backed runtime integration was unavailable because this checkout has no local database fixture. No production service or deployed website was changed.

# BLACK OPS checkpoint · exact DNS scope gate · 2026-12-22

The passive DNS endpoint now parses the declared operation scope and requires a whole-item case-insensitive match before a provider request. This closes an out-of-scope denial test that exposed the first SQL predicate behavior. The API still requires active operation membership and the separate `UseTools` capability. PostgreSQL CI is being rerun with explicit test capabilities and an out-of-scope request probe. Release solution build (0 warnings/errors), ServerChecks, and `git diff --check` pass. Portable archive and hash are recorded in DEVELOPMENT_GOAL.md; production remains unchanged.

## ASTAT BLACK OPS — Scoped passive DNS · CI verified · 2026-12-22

GitHub Quality run [#1242](https://github.com/AstatRadon/AstatRadon/actions/runs/51095629793) passed Windows Release regression checks and the PostgreSQL API authorization integration. Exact operation-scope denial was verified; route inventory is 86 Community / 107 Program. The portable x64 build is `artifacts/AstatRadon-0.5.0-blackops-netrecon-20261222-r2-win-x64.zip` (149,685,222 bytes; SHA-256 `65D04E3A3875ADBF9FC5A7E60657851BB8717E1076EAE05E8D1DE17A7F4186B9`; 821 entries, 543 Desktop files, launcher and manifest present, no PDB files). Production site and API remain unchanged.

## ASTAT BLACK OPS — Operation-scoped domain RDAP · 2026-12-22

Network Recon adds passive domain RDAP in the active-operation Desktop workspace. Server authorization requires the distinct `UseTools` capability, current operation membership, active status, and a whole-item case-insensitive scope match before any IANA/registry request. The bounded response excludes contact data/vCard and includes source/time; the operation audit records the query. The UI warns that registration records do not identify an operator. Updated RU/EN public module descriptions, the RU homepage, and both README descriptions distinguish this implemented subset from the unfinished module and remaining 24 modules.

Local verification: full Release solution build (0 warnings/errors), ServerChecks, Desktop Smoke, all 65 Website tests, API integration script syntax, and 86 Community / 108 Program route inventory passed. GitHub Quality run [#1244](https://github.com/AstatRadon/AstatRadon/actions/runs/51099098414) passed Windows Release checks and PostgreSQL integration, including out-of-scope RDAP denial (403) and contact redaction. Portable archive: `artifacts/AstatRadon-0.5.0-blackops-netrecon-rdap-20261222-r1-win-x64.zip` (149,682,436 bytes; SHA-256 `4F7CBC340D4728D864F93450B8D210AE0629BE7574EB796FD034B5798E2D8DE2`; 821 entries, 543 Desktop files, launcher and manifest present, no PDB files). Production deployment remains unchanged.

## ASTAT BLACK OPS — Operation-scoped RIPEstat · 2026-12-22

Network Recon adds a passive route lookup for public IPs exactly listed in an active operation scope. Server authorization requires `UseTools`, membership, active operation status, and exact scope matching before the RIPEstat request. Results include public prefix and announcing ASNs and are audited with source/time. UI and response state that route data is not geolocation or attribution. Active probing remains unavailable.

Local verification: Release solution build (0 warnings/errors), ServerChecks, Desktop Smoke, all 65 Website tests, API integration script syntax, and 86 Community / 109 Program route inventory passed. GitHub Quality run [#1246](https://github.com/AstatRadon/AstatRadon/actions/runs/51102441085) passed Windows Release checks and PostgreSQL integration; the out-of-scope RIPEstat request returned 403 before contacting the provider. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-netrecon-ripe-20261222-r1-win-x64.zip` is 149,683,099 bytes, SHA-256 `A40E1831B3CA6AB84628122FAA1C425409DBFD5F7593ACC7CFC0E13810689C5C` (821 entries, 543 Desktop files, launcher and manifest present, no PDBs). Production remains unchanged.
## ASTAT BLACK OPS — Operation Report local export · 2026-12-22

Desktop Operation Center can now export a local Markdown report for a selected member-scoped operation. It gathers the server-visible operation context, material/source records and review state, tasks, approvals, and up to 200 audit events. The generated document labels creator-supplied scope and authorization basis as unverified, separates the findings section for expert completion, and states evidence and attribution limits. It uses a native Save dialog and does not upload the report. This is a working report draft/export, not immutable evidence preservation, a certified forensic opinion, or server-side report storage. Public RU/EN BLACK OPS catalogs now mark modules 16 and 20 as partial with their remaining limits. Release solution build passed with 0 warnings/errors; ServerChecks passed; Desktop Smoke passed with new report-export assertions; all 66 Website tests passed; the 86 Community / 109 Program route inventory and `git diff --check` passed. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-report-20261222-r1-win-x64.zip`: 149,688,567 bytes, SHA-256 `7E48C1A85A23BB606778F37DF25D8B1FAEF97C4055B1A04F64B36EF40C510318`, 821 entries, launcher and manifest present, no PDB files. GitHub Quality run [#1248](https://github.com/AstatRadon/AstatRadon/actions/runs/51107027934) passed Windows Release/security/Smoke/Website checks and PostgreSQL integration. Production Website/API/database were not changed.
## ASTAT BLACK OPS — Operation Report evidence coverage · 2026-12-22

Expanded the Desktop report to collect the operation's permitted materials, task records, approval requests/decisions, relationship-matrix entities and links, manual surface inventory, and event history through their existing separately protected APIs. Included provenance names, classifications, confidence, review outcomes, hashes, source references, and available timestamps. Before saving, the analyst can enter a summary, findings, and methodology/limitations. The file is labelled confidential and is saved locally through the native picker. Export requires each corresponding read capability; server checks remain authoritative. The result remains a mutable local draft: it does not preserve immutable source files, provide digital signatures, or store report versions on the server.

Release solution build passed with 0 warnings/errors; ServerChecks passed; Desktop Smoke passed with expanded report assertions; all 66 Website tests passed; the 86 Community / 109 Program route inventory and `git diff --check` passed. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-report-20261222-r3-win-x64.zip`: 149,689,919 bytes, SHA-256 `56828882E96A8FB71154D78FA0A782BE7043E0C76CB616A1811A52ADA306C0D5`, 821 entries, 544 Desktop payload files, launcher and manifest present, no PDB files. GitHub Quality run [#1251](https://github.com/AstatRadon/AstatRadon/actions/runs/51110510961) passed Windows Release/security/Smoke/Website checks and PostgreSQL integration. Production Website/API/database were not changed.
## ASTAT BLACK OPS — Report timeline ordering · 2026-12-22

Report event history is now emitted oldest-to-newest for readable chronology. The generated document states that the endpoint returns only the latest 200 events. Release Desktop build and updated Desktop Smoke checks passed; the portable x64 package was rebuilt and verified: `artifacts/AstatRadon-0.5.0-blackops-report-20261222-r4-win-x64.zip`, 149,689,917 bytes, SHA-256 `042279A59372E114329DDF55D931C9C5BA11DE5FFB9643D85874249625D10969`, 821 entries, 544 Desktop payload files, launcher and manifest present, no PDB files. GitHub Quality run [#1253](https://github.com/AstatRadon/AstatRadon/actions/runs/51112450491) passed Windows Release/security/Smoke/Website checks and PostgreSQL integration. Production Website/API/database were not changed.
## ASTAT BLACK OPS — Report relationship labels · 2026-12-22

Relationship-matrix edges in the report now resolve entity IDs to the corresponding entity labels while retaining UUIDs for exact cross-reference. Release Desktop build and updated Desktop Smoke checks passed. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-report-20261222-r5-win-x64.zip`: 149,690,286 bytes, SHA-256 `AD60818059CF2D3354383D5CC65294E40174E74A8D82D3EBD43AFF7088E4FD74`, 821 entries, 544 Desktop payload files, launcher and manifest present, no PDB files. This is a presentation-only report refinement; operation authorization remains server-enforced. Production Website/API/database were not changed.
GitHub Quality run [#1255](https://github.com/AstatRadon/AstatRadon/actions/runs/51114098994) passed Windows and PostgreSQL jobs.

## ASTAT BLACK OPS — Task assignment controls · 2026-12-22

Operation leads can now select a priority and assign a new task directly to a current operation member in the Desktop UI. Unassigned remains available; the API still validates membership and role permissions server-side. The change closes a client UI gap over existing protected API behavior. Local Release build passed with 0 warnings/errors, Desktop Smoke and ServerChecks passed. Portable archive `artifacts/AstatRadon-0.5.0-blackops-taskassign-20261222-r1-win-x64.zip`: 149,690,492 bytes, SHA-256 `66817C3C82F61879804A999FEDE4A49D11064BE8E8D2CFFF6818A2960B2C7CFD`; 821 entries, 544 Desktop files, launcher and manifest present, no PDB files. Commit `d292cb331e7a44a5bb206e988de91a28426d7789` is pushed; GitHub Quality run [#1256](https://github.com/AstatRadon/AstatRadon/actions/runs/51115166896) passed Windows and PostgreSQL jobs. Production remains unchanged.

## ASTAT BLACK OPS — Report team roster · 2026-12-22

The local operation report now includes the authorized current team roster, operation roles, and ASTAT IDs. This records team composition visible at export time, not historical membership changes. Bilingual public descriptions and their regression assertion were updated. Release build passed with 0 warnings/errors, Desktop Smoke passed, and all 77 Website/Control Center regressions passed. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-report-team-20261222-r1-win-x64.zip`: 149,690,646 bytes, SHA-256 `E44E0B711C5E0AD46A5482BE520068D1A48947470EAA17FDA0C437182EDFA26D`; 821 entries, 544 Desktop files, launcher and manifest present, no PDB files. Commit `eafbe53131c9f8e5dfb8ba400961e9ed736efd30` is pushed; GitHub Quality run [#1257](https://github.com/AstatRadon/AstatRadon/actions/runs/51116443817) passed Windows and PostgreSQL jobs. Production remains unchanged.

## ASTAT BLACK OPS — Audited task reassignment · 2026-12-22

Operation leads with `ManageTasks` can reassign or unassign a task in an unclosed operation. The server requires the new assignee to be a member of that operation, rejects unchanged assignment and closed operations, and stores the reason and old/new IDs in the operation audit. Desktop exposes the action only when the server reports `canAssign`. Release build passed with 0 warnings/errors; ServerChecks, Desktop Smoke, and all 77 Website/Control Center regressions passed. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-taskreassign-20261222-r1-win-x64.zip`: 149,692,252 bytes, SHA-256 `21DF73850E2ECECFDFDA6D1DFE46CFD9F45F9B3D622285DB97D93D982E66C256`; 821 entries, 544 Desktop files, launcher and manifest present, no PDB files. Added disposable PostgreSQL probes for lead-only mutation, member-only assignees, unassign/reassign audit entries, and closed-operation denial. Quality #1260 exposed the stale route count, corrected to 86 Community / 110 Program and covered by an unauthenticated route probe. GitHub Quality run [#1261](https://github.com/AstatRadon/AstatRadon/actions/runs/51120475625) passed Windows Release/security/Smoke/legal/Website checks and the PostgreSQL authorization integration, including real task unassign/reassign/audit and closed-operation probes. Production remains unchanged.

## ASTAT BLACK OPS — Operation task deadlines · 2026-12-22

Operation leads can set an optional UTC deadline when creating a task. The additive `due_at` column is created for new databases and added with `IF NOT EXISTS` for existing databases. Authorized operation members receive the deadline with task details; creation audit records the deadline alongside title and priority. A lead can subsequently set, change, or clear the deadline while the operation remains open. The API requires a reason, rejects no-op changes, and writes old/new timestamps and the reason to the operation audit in the same transaction. Desktop displays the current deadline, accepts documented `yyyy-MM-dd HH:mm` UTC input, and supports clearing it. RU/EN project and website source descriptions now include this behavior while keeping Operation Center labeled partial.

Verification for the initial creation slice: full Release solution build passed with 0 warnings/errors; ServerChecks and Desktop Smoke passed; 77 Website/Control Center regressions passed; route inventory passed at 86 Community / 110 Program; API integration script parsed successfully. The public-site preflight still fails on missing live `/terms/` and `/privacy/` pages, so no production publication was attempted. Local PostgreSQL integration is unavailable because `.tools/services/local-pg.xml` is absent; integration coverage is exercised by GitHub CI. Initial portable archive r1: 149,692,596 bytes, SHA-256 `0D7A83A86668982B3CC0A770E0B4C72791196A28C6CBAAB97AA1E80FB19A207D`, 821 entries, 544 Desktop payload files, launcher present, no PDB files.

The follow-up editable-deadline slice adds one route (86 Community / 111 Program). Release, ServerChecks, Desktop Smoke, all 77 Website/Control Center regressions, and route inventory passed locally; portable archive r2 is 149,693,735 bytes, SHA-256 `D72F6CC4BD5A5A7B2B7863A3F6127CB54ACEF790D785112366406704D4527E53` (821 entries, startup manifest present, no PDB files). GitHub Quality run [#1266](https://github.com/AstatRadon/AstatRadon/actions/runs/51128511548) passed Windows Release/security/Smoke/legal/Website checks and the PostgreSQL authorization integration, including deadline change/clear audit coverage. Two stale assertions in the integration test were updated based on CI evidence (audit detail matching and route count). Production deployment remains gated by legal approval and explicit release authorization.

## ASTAT BLACK OPS — Task deadlines in operation reports · 2026-12-22

The local Markdown Operation Report now prints each task's UTC deadline, or `не задан` when the task has no deadline. Desktop Smoke and the bilingual module-status regression check cover the report field. This adds no API route. Release solution build passed with 0 warnings/errors; ServerChecks, Desktop Smoke, all 77 Website/Control Center regressions, API integration script syntax, route inventory (86 Community / 111 Program), and `git diff --check` passed. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-report-deadlines-20261222-r1-win-x64.zip`: 149,693,778 bytes, SHA-256 `F7216EBB20C8665FDA32B41B2E88A26C07BE7ADF40B6F6B274666DCAD1BAEA03`, 821 ZIP entries, 543 Desktop files, startup manifest present, no PDB files. GitHub Quality run [#1268](https://github.com/AstatRadon/AstatRadon/actions/runs/51130393216) passed Windows Release/security/Smoke/legal/Website checks and PostgreSQL authorization integration. Production deployment remains gated by legal approval and explicit release authorization.

## ASTAT BLACK OPS — Operation closure task gate · 2026-12-22

Closing an operation is now rejected while any task is open or in progress. Completed and cancelled tasks are resolved for closure. The check runs after locking the operation row, serializing it with task creation and status updates. Integration coverage creates an unresolved task, verifies closure denial and error code, cancels the task, then verifies closure succeeds. Release solution build passed with 0 warnings/errors; ServerChecks, Desktop Smoke, all 77 Website/Control Center regressions, API integration script syntax, route inventory (86 Community / 111 Program), and `git diff --check` passed. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-operation-close-gate-20261222-r1-win-x64.zip`: 149,693,780 bytes, SHA-256 `D6E4F10CA1A647C31788F1FEF7255BDD27D9666E284E9149F341D732BCE9C036`, 821 ZIP entries, 543 Desktop files, startup manifest present, no PDB files. GitHub Quality run [#1270](https://github.com/AstatRadon/AstatRadon/actions/runs/51132690460) passed Windows Release/security/Smoke/legal/Website checks and PostgreSQL authorization integration, including unresolved-task closure denial and closure after cancellation. Production deployment remains gated by legal approval and explicit release authorization.

## ASTAT BLACK OPS — Scoped Certificate Transparency · 2026-12-22

Added a passive Certificate Transparency lookup to Attack Surface Analyzer / Network Recon. A signed-in member needs the `UseTools` capability and an active operation; the requested public domain must exactly match a declared scope item before the server contacts crt.sh. Responses are size- and row-bounded, names are filtered to the authorized domain/subdomains, responses use `no-store`, and successful lookups are audited. Desktop presents the results with a limitation notice: CT publication does not prove a current host, ownership, or operator identity. RU/EN module descriptions and integration authorization probes were updated. Verification: Release solution build (0 warnings/errors), ServerChecks, Desktop Smoke, all 11 Website/tool regression scripts, API integration-script syntax, 86 Community / 115 Program route inventory, and `git diff --check` passed. The portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-scoped-ct-20261222-r1-win-x64.zip` contains 821 entries, one launcher, `artifacts/startup/files.tsv`, and no PDB files; size 149,700,469 bytes; SHA-256 `CA660ABBDFE2590E5531869A37A6BF50C5CF203316169E85BED7F2935F916C69`. GitHub Quality #1287 passed the Windows and PostgreSQL community authorization jobs, including the out-of-scope scoped Certificate Transparency denial. Production deployment was not made.

## ASTAT BLACK OPS — Operation room notifications · 2026-12-22

Message creation now inserts one unread, operation-linked notification for each other eligible operation member with `Communicate`; sender, inactive/blocked accounts, and members without that capability are excluded. The notification contains the operation title and room label only, never message text. Message, audit event, and notifications share one PostgreSQL transaction. The existing account notification API and Desktop centers render BLACK OPS notifications and link to Operation Center. Verification and CI are pending.

Local verification for this increment passed: Release build (0 warnings/errors), ServerChecks, Desktop Smoke, all 12 Website regression scripts, BLACK OPS public source regression, API integration script syntax, route inventory (86 Community / 119 Program), `git diff --check`, portable archive inspection and launcher `--inspect`. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-room-notifications-20261222-r2-win-x64.zip`: 149,707,318 bytes, SHA-256 `585D8DF013E8573C588AB04CFC5773C4F980F4C51087EB738C062BD4B1D32177`, 821 entries, one launcher, startup manifest present, no PDB files. Local PostgreSQL integration could not run because no fixture or test password is configured; GitHub CI remains pending. Production remains unchanged.

GitHub Quality [#1306](https://github.com/AstatRadon/AstatRadon/actions/runs/51181318878) passed both Windows release/regression and PostgreSQL community authorization integration, including the operation-room notification test. Website integration/UI and localization tests passed. Final portable x64 archive after the Website fix: `artifacts/AstatRadon-0.5.0-blackops-room-notifications-20261222-r3-win-x64.zip` (149,707,304 bytes; SHA-256 `96E880FECF75FEBC251A010E3E98D101CAB2DBE5B547B261D55FCD2E78618C36`, 821 entries, one launcher, startup manifest present, no PDB; `--inspect` passed). Production remains unchanged.
## ASTAT BLACK OPS — Black Vault attachment custody · 2026-12-23

Black Vault file attachment and successful file download now append `file_attached` and `file_downloaded` records to the material custody chain, including actor, server-verified SHA-256 and byte count. Each custody event and its corresponding operation audit record commit in one transaction. Custody appends lock the material row before reading the latest event, covering concurrent first appends as well as later events. ServerChecks now verifies a full submission/review/attachment/download event sequence and detects tampering or reordering. Community API integration checks cover the actual encrypted upload/download chain and digest values. Local Release build completed with 0 warnings/errors; ServerChecks passed; Desktop Smoke passed; Community API integration script syntax and `git diff --check` passed. GitHub Quality #1319 for the preceding documentation increment passed. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-vault-custody-20261223-r1-win-x64.zip`: 149,710,702 bytes, SHA-256 `074958D90B7985A82CA1BFFDDDA3757B68B08112630314E587CA2ACB20DF240F`, 821 entries, launcher and startup manifest present, no PDB files. Production remains unchanged; code CI is pending.
## ASTAT BLACK OPS — Black Vault attachment custody · 2026-12-23

Attachment and download actions extend the per-material SHA-256 chain with actor, verified digest, and byte count. Both custody and operation-audit events commit atomically. Appends lock the material row so concurrent operations cannot race while extending the tail. The startup migration updates the existing PostgreSQL action constraint to allow file events. ServerChecks covers a complete submission, attachment, download, review chain, including tamper/reordering rejection; PostgreSQL integration checks the real upload/download path and digest values. Local Release build, ServerChecks, Desktop Smoke, API test syntax, the BLACK OPS public page regression, and `git diff --check` passed. GitHub Quality #1320 failed at the PostgreSQL attachment step because the existing schema constraint rejected `file_attached`; this increment adds the missing migration. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-vault-custody-20261223-r2-win-x64.zip`: 149,710,699 bytes, SHA-256 `6A117B00E4113C82D7241CEA7C6F5AE736356FE6A5E7881EB3C55E72B69960F4`, 821 entries, startup launcher and manifest present, no PDB files. Production remains unchanged. Key provisioning/rotation/recovery, backup/restore, independent chain anchoring, and immutable audit remain open. The corrected PostgreSQL CI run is pending.
## ASTAT BLACK OPS — Black Vault key ring support · 2026-12-23

Black Vault now loads a strict key ring with an explicit active ID and retained historical keys. New attachments store the active ID and encrypt under that key; reads select the retained key recorded on each file. Existing `Security:BlackVaultEncryptionKey` remains supported as `legacy-v1`, and the startup migration adds the key ID column to existing file rows with that compatibility value. Missing active or historical keys fail closed. The PostgreSQL integration scenario configures two keys and checks that upload uses the active ID. ServerChecks covers active selection, old-key retention, invalid active selection, and legacy compatibility. Release build (0 warnings/errors), ServerChecks, Desktop Smoke, API script syntax, BLACK OPS public page regression and `git diff --check` passed. GitHub Quality #1321 passed Windows regressions and full PostgreSQL integration for custody events; CI for this key-ring change is pending. Portable archive `artifacts/AstatRadon-0.5.0-blackops-vault-keyring-20261223-r1-win-x64.zip`: 149,710,716 bytes, SHA-256 `31327D0CC77C51ED0B2C7A8C1F4317AA4E575BFFA388B683C9367A869DE0FC1D`, 821 entries, startup launcher and manifest present, no PDB files. Production keys remain unconfigured. Full key retirement/re-encryption, protected backups, recovery, external anchoring, and immutable audit remain open.

## ASTAT BLACK OPS — Black Vault retained key IDs · 2026-12-23

The API supports an active encryption key and retained historical keys; uploaded files store a key ID and downloads resolve that ID. Existing rows migrate to `legacy-v1`. GitHub Quality [#1322](https://github.com/AstatRadon/AstatRadon/actions/runs/51199989224) passed both Windows and PostgreSQL jobs, including the multi-key upload/download integration. The portable x64 package built for this change is `artifacts/AstatRadon-0.5.0-blackops-vault-keyring-20261223-r1-win-x64.zip` (149,710,716 bytes; SHA-256 `31327D0CC77C51ED0B2C7A8C1F4317AA4E575BFFA388B683C9367A869DE0FC1D`; 821 entries, startup manifest and launcher present, no PDB). This is rotation overlap only: bulk re-encryption/key retirement, protected backup and recovery, independent custody anchoring, and production key provisioning remain open. Production was not changed.

## ASTAT BLACK OPS — Black Vault controlled per-file re-encryption · 2026-12-23

Added a lead-only API operation requiring `ReviewMaterials` and an auditable reason. The server locks the file, decrypts using its stored key ID, verifies plaintext size and SHA-256, re-encrypts filename and content under the active key, and commits the updated ciphertext/key ID with operation audit and a `file_rekeyed` custody event. Nonleads are denied; API regression checks cover denied access, required reason, retained digest, post-rekey download, and the five-event custody chain. The Desktop does not expose re-encryption and there is no bulk workflow or key-reference inventory. Protected backup/restore, production key provisioning, key retirement workflow, independent anchor, and immutable audit remain open. No production change.

Release build for controlled per-file re-encryption: `artifacts/AstatRadon-0.5.0-blackops-vault-rekey-20261223-r1-win-x64.zip` (149,710,691 bytes; SHA-256 `040E84B97159132EC55BB377ABFD69ECFB0250019FFED862BABBBC527A972E4C`; 821 entries, 543 Desktop payload files, launcher and startup manifest present, no PDB files). Full Release solution build passed with 0 warnings/errors; ServerChecks, Desktop Smoke, API script syntax, route inventory (86 Community / 123 Program), public Black Ops regression, and `git diff --check` passed. PostgreSQL re-key integration is queued for GitHub CI. Production remains unchanged.

### Black Vault key usage summary · 2026-12-23

Added `GET /black-ops/vault/key-usage`, gated by the current `ManageOperations` capability. It returns configured and active key IDs plus file-reference counts, including IDs found in storage but missing from configuration; it omits key values, filenames, material IDs, and ciphertext and sets no-store. This is a retirement aid, not proof of backup or a retirement workflow. ServerChecks, route inventory (86/124), API test syntax, Desktop Smoke, public Black Ops regression, and diff checks pass locally; full PostgreSQL CI awaits the pushed change. Portable x64 package: `artifacts/AstatRadon-0.5.0-blackops-vault-usage-20261223-r1-win-x64.zip` (149,710,709 bytes; SHA-256 `3FA86FE26DF9153A39BE7CD7C66D1F91175D8DC40C4C0F9603E7EAC65BBC20DB`; 821 entries, 543 Desktop payload files, launcher and startup manifest present, no PDB). Production remains unchanged.

GitHub Quality [#1327](https://github.com/AstatRadon/AstatRadon/actions/runs/51204986334) passed Windows and PostgreSQL integration. The API confirmed active/configured ID counts, inclusion of the historical configured key with zero references, omission of secrets/material identifiers, and denial when `ManageOperations` is absent. Portable artifact and local check results are recorded above. Production was not changed.

## ASTAT BLACK OPS — Black Vault Desktop key controls · 2026-12-23

Desktop now calls the existing key-usage endpoint and displays active/configured key IDs with file counts. Operation leads see a per-attachment re-encryption action with a required 8–800 character audit reason; the server remains authoritative for `ReviewMaterials` and operation-lead checks. The action reports the old/new key IDs and verified digest, then reloads the operation. Smoke coverage checks both client methods and the UI controls. Website source descriptions and the module 19 goal entry now match these capabilities. Local verification and CI are pending; production remains unchanged.

Release build passed with 0 warnings/errors. Desktop Smoke, ServerChecks (database-degraded local mode), the focused public BLACK OPS regression, and `git diff --check` passed. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-vault-desktop-controls-20261223-r1-win-x64.zip`: 149,712,330 bytes; SHA-256 `91C67F18D4E6170F2E938F41AB76E681F52E07B2DF71F2A977CDD57C5C735400`; 821 entries, 543 Desktop payload files, startup launcher and `artifacts/startup/files.tsv` present, no PDB files. PostgreSQL CI is pending. Production remains unchanged.

GitHub Quality [#1330](https://github.com/AstatRadon/AstatRadon/actions/runs/51207021119) passed Windows Release/security/Smoke/legal/Website regressions and full PostgreSQL integration for this increment. Production remains unchanged.

## ASTAT BLACK OPS — Operation-scoped NVD CPE review · 2026-12-23

A technology asset in an operation can now run the existing exact-CPE NVD lookup from its surface inventory card. The bounded result can be saved through the existing `SubmitMaterials`-protected API as a source-attributed hypothesis; the UI states that applicability needs analyst validation. No new server route or database field was added. Installed-software discovery and confirmed finding lifecycle remain unimplemented.

Release build passed with 0 warnings/errors; Desktop Smoke, ServerChecks (database-degraded local mode), all Website/Control Center regressions, and `git diff --check` passed. PostgreSQL CI remains the authoritative database-backed check. Production remains unchanged.
Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-vulnerability-cpe-material-20261223-r1-win-x64.zip`: 149,713,610 bytes; SHA-256 `831A85148E660AD9E22D4FBBD4C3FF72BB2B31EBDB0CBDCB255EF6EDDC79D4AF`; 821 entries, 543 Desktop payload files, launcher and startup manifest present, no PDB files. Production remains unchanged.

GitHub Quality [#1332](https://github.com/AstatRadon/AstatRadon/actions/runs/51208549209) passed Windows Release/security/Smoke/legal/Website regressions and full PostgreSQL integration for this increment. Production remains unchanged.

### BLACK OPS public site publication · 2026-12-23

Published the current official Russian and English BLACK OPS pages, announcement pages, styles, homepage entry, sitemap and robots.txt through a static-only immutable-site switch. Added a full root-only snapshot and rollback symlink. Candidate manifest, live route checks, key live-content hashes, and `nginx -t` passed; `/control/` and ready API health remain available. Legal terms/privacy routes remain unpublished and return 404. API, PostgreSQL, account data and desktop release were not changed. BLACK OPS implementation and the global goal remain in progress.
### BLACK OPS public keyboard navigation · 2026-12-23

Added RU/EN skip links, focusable main landmarks, and a high-contrast visible focus outline on all four public BLACK OPS pages. The dedicated source regression and all 12 available Website tool checks passed. Published through a static-only immutable release with full snapshot and rollback link; live bytes for the four pages and stylesheet match the candidate, routes return 200, `/control/` remains 200, API health is `ready`, and legal terms/privacy routes remain 404. Device/browser keyboard traversal and screen-reader validation are still open.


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

### Black Vault custody chain validation before append · 2026-12-23

Before writing a custody event, the server now reads and validates the whole material history under the material lock. A tampered or malformed chain blocks further appends; file access/rekey/review transactions fail closed rather than extending a broken chain. PostgreSQL tests now run four concurrent attachment downloads, verify every payload, and check that all audit events form a valid serialized chain; then they tamper with an earlier fixture event and assert file denial, `verified=false`, and no extra event. Release build (0 warnings/errors), ServerChecks and Desktop Smoke passed. PostgreSQL integration passed with exit code 0, including both concurrency and tamper scenarios and the full account/MFA/support/Academy/profile suites. The harness writes SQL fixtures as UTF-8 temporary files to avoid Windows native argument encoding corruption. Fresh portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-vault-concurrency-20261223-r1-win-x64.zip` is 149,713,684 bytes (SHA-256 `9AD0A4D994A91D51116DD232393CC993DEACDB572F7B80819201884267BB0BE4`; 821 entries, one launcher, startup manifest, no PDB files). RU/EN public source descriptions and all 12 Website regression tests pass. The hosted static update remains pending because `Build-SiteReleaseCandidate.ps1` rejected candidate creation while the Terms/Privacy approval marker is unapproved; the legal gate was not bypassed. Complexity is linear in the material's custody event count per append; no production API or database was changed.
## ASTAT BLACK OPS — Evidence-intake workflow template · 2026-12-23

Added the first reusable task checklist for an operation. The lead-only `evidence_intake_v1` route creates four bounded tasks, links them as a sequential prerequisite chain, and writes all seven task/dependency audit records in the same transaction while holding the operation row lock. The route requires `ManageTasks`, verifies lead membership, and refuses closed operations and unknown templates. Desktop exposes the template action. Russian and English public module text states that this is the only implemented template and that other checklists remain open. Local Release solution build completed with 0 warnings/errors; ServerChecks, Desktop Smoke, and all website regressions passed. Route inventory is 86 Community / 125 Program. Full PostgreSQL integration passed, including exact dependency edges, all audit entries, role checks, and closed-operation denial. GitHub Quality [#1345](https://github.com/AstatRadon/AstatRadon/actions/runs/51226037258) passed Windows Release/regressions and PostgreSQL integration. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-operation-template-20261223-r1-win-x64.zip`: 149,714,522 bytes, SHA-256 `24D4075F639585F64D1B1826655461E63EE864052DAB2B7FDF4D043B65F03AD0`, 821 entries, launcher and startup manifest present, no PDB files. Website candidate preflight refuses publication until Terms/Privacy approval is current; no gate was bypassed, and the live site remains unchanged. Production remains unchanged.
## BLACK OPS checkpoint · Target Matrix interactive graph · 2026-12-23

The Desktop operation workspace now renders Target Matrix entities as an interactive, scrollable graph. Selectable nodes expose source and confidence details; fact, hypothesis and lead labels use distinct colors on nodes and directed relation edges. The renderer is capped at 60 nodes and the existing full textual records remain available. Release build passed with zero warnings/errors; Desktop Smoke, ServerChecks, all 78 Website/site-tool regressions, API route inventory (86 Community / 127 Program), and diff checks passed. Portable x64 package: `artifacts/AstatRadon-0.5.0-blackops-target-matrix-graph-20261223-r2-win-x64.zip` (149716908 bytes; SHA-256 `86519D3FCCDCE8CD4E6B8671F83868AD36617C73CA9BDA0BC3410FFBA33BE4D3`; 821 entries, one launcher, no PDB). Public disclosures clarify that graph labels are user-entered and are not independently verified or enriched. GitHub Quality [#1351](https://github.com/AstatRadon/AstatRadon/actions/runs/51232554633) passed Windows Release/regressions and PostgreSQL integration. The published site and production API remain unchanged.
## BLACK OPS checkpoint · Atomic role and capability checks · 2026-12-23

`BlackOperationsPermissions.HasAsync` now evaluates the protected specialist role, `AccessBlackOperations`, active MFA, confirmed/non-deleted/unblocked account state, and the requested per-account capability in one PostgreSQL statement. This avoids a time-of-check/time-of-use gap between the former role/MFA check and a separate capability query. ServerChecks now audits every one of the 41 `/black-ops/*` operation routes for a capability guard and asserts that the helper performs the combined query. The bilingual public pages and GitHub descriptions now accurately disclose that `UseTools` gates passive, exact-scope DNS/RDAP/Certificate Transparency/RIPEstat/ThreatFox/URLhaus lookups and that successful requests enter operation history; active scanning and arbitrary execution remain unavailable. Local ServerChecks pass. Full Release, Website and PostgreSQL integration checks are running next. No production service or live site was changed. GitHub Quality [#1354](https://github.com/AstatRadon/AstatRadon/actions/runs/51235590211) passed Windows Release/security/Smoke/legal/Website checks and the PostgreSQL integration job.
## ASTAT BLACK OPS — Explicit task-list membership denial — 2026-12-23

GitHub Quality #1362/#1363 revealed that an authenticated specialist without membership in an operation could call its task-list route and receive HTTP 200 with an empty collection. Added an explicit membership check returning 403, consistent with the other operation-scoped collections, and a ServerChecks source guard. Release solution build passed with 0 warnings/errors; ServerChecks, Desktop Smoke, all 12 Website/site-tool checks, API route inventory (86 Community/127 Program), and diff checks passed. GitHub Quality [#1364](https://github.com/AstatRadon/AstatRadon/actions/runs/51245351958) passed Windows Release/security/Smoke/legal/Website checks and complete PostgreSQL integration, including the expanded cross-operation read matrix. No production service or data changed.
## ASTAT BLACK OPS — CT observation to surface inventory · 2026-12-23

Attack Surface Analyzer can promote a selected name from a passive, exact-scope Certificate Transparency result into the operation's manual inventory. The Desktop retains the searched scope, observed timestamp, and crt.sh certificate-record link and labels the entry as a low-confidence lead. It explicitly does not assert current reachability, ownership, or a confirmed host. Persistence uses the existing server-guarded inventory route, which rechecks role/capability, operation membership, active status, and exact declared scope and writes an audit event. Updated the RU/EN BLACK OPS public module descriptions and README.

Release solution build passed with 0 warnings/errors; ServerChecks, Desktop Smoke, all 12 Website regressions, API route inventory (86 Community / 132 Program), API integration-script syntax, and `git diff --check` passed. Full PostgreSQL integration could not run locally because `.tools/services/local-pg.xml` is absent and is pending GitHub CI. Portable archive `artifacts/AstatRadon-0.5.0-blackops-ct-import-20261223-r1-win-x64.zip` is 149,723,176 bytes; SHA-256 `8555DD790462C8EAFFFBCB901643323656907E6ACCD53CD92D42B4ACA2A69261` (821 entries, one launcher, startup manifest present, no PDB). Website source updated; production was not deployed.

## ASTAT BLACK OPS — локальный экспорт цепочки Black Vault · 2026-12-23

В Desktop добавлен экспорт событий цепочки хранения выбранного материала в JSON: порядок событий и ответ сервера о проверке сохраняются вместе с ID операции и материала. Интерфейс и файл прямо поясняют, что экспорт не подписан сервером и не является независимым форензик-заключением. Регрессионные проверки Smoke и сайта прошли; Release build прошёл без предупреждений и ошибок. Portable x64: `artifacts/AstatRadon-0.5.0-blackops-vault-custody-export-20261223-r1-win-x64.zip` (149,725,628 байт; SHA-256 `58A6569D8BB04E64C2840CFF380CD0366F2611590389D756A460799B086AD0C1`; 821 запись, manifest присутствует, PDB нет). Публикация production не выполнялась.

## ASTAT BLACK OPS — экспорт локальной временной шкалы Digital Forensics · 2026-12-23

В разделе Investigations добавлен экспорт введённых исследователем событий в JSON. В отчёте отдельно сохраняются введённая временная метка события и локальное время сохранения заметки, хронологическая сортировка и описание/ссылка на источник. Файл предупреждает, что время и источники не проверены независимо и экспорт не подписан. Release-сборка прошла без предупреждений и ошибок; Smoke и полный набор Website/site-tool regressions прошли. Portable x64: `AstatRadon-0.5.0-blackops-forensic-timeline-export-win-x64.zip`, 149,727,253 байта, SHA-256 `4CE44029BD1040DE0B574B11F64817AA9404EF867ACDDF1098A902DEB879E2B0`, 821 запись, manifest присутствует, PDB нет. Production не изменялся.

## ASTAT BLACK OPS — VirusTotal SHA-256 в IOC Hunter · 2026-12-23

Добавлен scope-bound lookup SHA-256 через VirusTotal v3. API требует активного участника операции, UseTools, явного подтверждения внешней отправки и точного совпадения хеша с отдельным элементом scope; маршруты других IOC отклоняются до вызова поставщика. Ключ `ThreatFeeds:VirusTotalAuthKey` остаётся серверным; без него endpoint отвечает API Required. Redirects запрещены, запрос ограничен фиксированным доменом и 12 секундами, ответ ограничен 1 MiB, кратко кэшируется, не кэшируется клиентом и успешный вызов записывается в аудит. Desktop показывает provider-reported тип, reputation и счётчики анализа и предлагает сохранить гипотезу; результат не доказывает заражение или attribution. Внешний успешный lookup с реальным ключом не выполнялся. Release build (0 warnings/errors), ServerChecks, Desktop Smoke, все Website/site-tool regressions, API script syntax и diff checks passed. Route inventory: 86 Community / 134 Program. Portable x64: 149,728,104 bytes; SHA-256 `F275D5738EDE62E91BDF042BB6C3D815DCFA2D45626D15B1845C54E7DCC806E3`; 821 entries, startup manifest and Desktop executable present, no PDB.
## ASTAT BLACK OPS — проверка ответа VirusTotal · 2026-12-23

Преобразование отчёта VirusTotal v3 вынесено в отдельный проверяемый обработчик. Он отклоняет некорректную структуру и ID отчёта, не совпадающий с запрошенным SHA-256, нормализует регистр хеша и сохраняет только известные неотрицательные счётчики. ServerChecks покрывает корректный отчёт, несовпадение хеша, повреждённый ответ и неверный запрос. Release solution build прошёл без предупреждений и ошибок; ServerChecks, Desktop Smoke, все Website/site-tool regressions и public disclosure checks прошли. Portable x64: 149,728,122 байта; SHA-256 `D00CAB53E4FE8CE0ABA3E11965A6067D7951700C2EA8441410EEFD1CA81B731F`; 821 запись, startup manifest и Desktop executable присутствуют, PDB нет. Реальный запрос к VirusTotal и production-развёртывание не выполнялись.
## ASTAT BLACK OPS — Credential Security Lab · 2026-12-23

В закрытом Desktop workspace добавлена ограниченная локальная проверка собственного пароля: длина и небольшое число очевидных шаблонов. Значение не отправляется как отдельный запрос и поле очищается после проверки; интерфейс требует подтвердить, что проверяется собственный пароль. Консервативный ориентир длины объясняется отдельно; фактическое требование зависит от сервиса и MFA. Анализ не обращается к утёкшим базам, не измеряет энтропию и не доказывает стойкость. Дополнительно реализована ручная самооценка шести свойств политики аутентификации/хранения на основе NIST SP 800-63B; отметки не сохраняются и не подтверждаются технически. Учебные хеши пока отсутствуют. Release solution build прошёл без предупреждений и ошибок; Smoke и ServerChecks прошли. Все Website/site-tool regressions, включая RU/EN BLACK OPS страницы и public disclosure, прошли. Portable x64: 149,733,263 байта; SHA-256 `AE530C1B3002C637BE0D4C6CCB8855181BFAABFC049E07493186D2FC82089366`; 821 запись, startup manifest и Desktop executable присутствуют, PDB нет. Production-сайт не развёртывался.
### Credential storage metadata lab follow-up · 2026-12-23

Добавлена локальная JSON-проверка ограниченной схемы: ID, scheme, saltHex и workFactor; поля пароля/hash/digest и неизвестные свойства отклоняются. Подсвечиваются соль меньше 32 бит, повтор соли, обозначение plaintext/unsalted SHA-256, неизвестная схема и отсутствующий/неположительный параметр стоимости. Соли и ID не возвращаются в отчёте. Это проверка метаданных, не реальных хешей и не криптографической стойкости KDF; ввод очищается и не сохраняется. Smoke покрывает корректные/небезопасные примеры, отклонение hash-поля, oversized input и повтор ID. Release build (0 предупреждений/ошибок), Smoke, ServerChecks, все Website/site-tool regressions, disclosure, API script syntax и diff checks прошли. Portable x64 `artifacts/AstatRadon-0.5.0-blackops-credential-hash-metadata-lab-20261223-r1-win-x64.zip`: 149,736,645 байт; SHA-256 `5959AF5CA7EB4BE4B27B0A3C1481AC5ADF8C2C9B109758F0BF7D36B11BE3D3CE`; 821 запись, manifest и Desktop executable присутствуют, PDB нет. Production не изменялся.

### Credential Security Lab · фиксированный учебный образец · 2026-12-23

Добавлено локальное упражнение проверки кандидата против единственного встроенного синтетического PBKDF2-SHA256 образца (16-байтовая соль, 120 000 итераций). Пользователь свободной строкой пароль не вводит: выбирает один из четырёх встроенных синтетических вариантов. Сравнение выполняется constant-time, временные байты очищаются, выбор сбрасывается после результата. Smoke проверяет совпадение, несовпадение, ограничение длины и сброс выбора. Release-сборка прошла без предупреждений и ошибок; Smoke и ServerChecks прошли; все 78 Website/site-tool regressions, синтаксис API script и diff checks прошли. Portable x64 `artifacts/AstatRadon-0.5.0-blackops-credential-training-hash-20261223-r3-win-x64.zip`: 149,738,096 байт; SHA-256 `E1D168C7F6DE7FB0AFB4E357694DA0E760E803FEF356D88FF529EC893601A843`; 821 запись, startup manifest и AstatRadon.exe присутствуют, PDB нет. Production не изменялся.

### ASTAT BLACK OPS · Web Attack Simulator · 2026-12-23

Добавлены пять локальных детерминированных моделей: SQL Injection, XSS, SSRF, IDOR и CSRF. Все варианты фиксированы и синтетические; для каждого показаны различающиеся защищённое и уязвимое поведение и контрмера. Произвольный ввод отклоняется; сеть, SQL, HTML, скрипты, cookie и реальные учётные записи не используются. Smoke проверяет все пять пар режимов и отклонение произвольного ключа. Release-сборка прошла без предупреждений и ошибок; Desktop Smoke, ServerChecks, все 78 Website/site-tool regressions, синтаксис API script и diff checks прошли. Portable x64 `artifacts/AstatRadon-0.5.0-blackops-web-attack-simulator-20261223-r1-win-x64.zip`: 149,741,939 байт; SHA-256 `CB9EC5BD71949C128C0AF9A90D9AA8760B87FC75525D384474016A039E83A581`; 821 запись, startup manifest и AstatRadon.exe присутствуют, PDB нет. Production не изменялся.

### ASTAT BLACK OPS · DNS наблюдения в Attack Surface Analyzer · 2026-12-23

Пассивное DNS-наблюдение для точного домена из scope операции теперь можно явно добавить в ручной инвентарь как зацепку. В карточку попадают до пяти ограниченных ответов, исходный домен, точное время и источник; сохраняется исходная классификация `lead` с низкой уверенностью. Повторно используется существующий endpoint инвентаря, который проверяет членство, активность, capability и точное scope-сопоставление и пишет аудит. Импорт требует отдельного действия пользователя; DNS/CT не трактуются как подтверждение владельца или разрешения на активную проверку. Release сборка (0 предупреждений/ошибок), Smoke, ServerChecks и все 78 Website/site-tool тестов прошли; public regression обновлена под расширенное описание. Portable x64 `artifacts/AstatRadon-0.5.0-blackops-scoped-dns-surface-lead-20261223-r1-win-x64.zip`: 149,742,958 байт; SHA-256 `963AEC2D9F3DDF3EE47A3157692B8B4C16A945C6817E17A56EA183EA50286D60`; 821 запись, startup manifest и AstatRadon.exe присутствуют, PDB нет. Production не изменялся.
## ASTAT BLACK OPS — Passive DNS observation triage workflow · 2026-12-23

Added `dns_observation_triage_v1`, a lead-only sequence of four dependent server tasks: confirm exact DNS observation and operation scope; preserve bounded answer/source/time as a lead; compare against operation inventory and passive CT context without active verification; and record an independent reasoned disposition. The API route reuses the serialized transactional task/dependency/audit flow. Desktop exposes the action, and RU/EN public pages and module catalogs disclose its limits. Release build (0 warnings/errors), ServerChecks, Desktop Smoke, all 66 Website regressions, and diff checks passed. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-dns-observation-triage-20261223-r1-win-x64.zip` (149,743,388 bytes; SHA-256 `8D48CE9A25D736106C3B6121CAEF13B5C1F37D82ED5EA4066BD04513121B0572`; 821 entries, launcher and startup manifest present, no PDB). GitHub Quality [#1401](https://github.com/AstatRadon/AstatRadon/actions/runs/51292684821) passed both Windows release/regression and PostgreSQL integration jobs. Production is unchanged.
## ASTAT BLACK OPS — Red Team Simulator tabletop · 2026-12-23

Module 15 moved from Planned to Partial. Desktop provides three synthetic ATT&CK tabletop events (T1566, T1078, T1059), manual finding categories, and official technique links. It runs no command, performs no network request, and does not inspect real telemetry; isolated dynamic simulation and automated control evaluation are not implemented. Release build, ServerChecks, Desktop Smoke, all 66 Website regressions, and public-source regression passed. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-red-team-tabletop-20261223-r1-win-x64.zip` (149,746,937 bytes; SHA-256 `993C0C8ECE31E1E5EB0A6AF67B676A07F9C8F867C2762C8AE18C74A73B0DAA7B`; 821 entries, launcher and startup manifest present, no PDB). GitHub Quality [#1403](https://github.com/AstatRadon/AstatRadon/actions/runs/51295346156) passed both Windows release/regression and PostgreSQL integration jobs. Production remains unchanged.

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
# BLACK OPS · Incident response planning template · 2026-12-23

Добавлен lead-only шаблон `incident_response_planning_v1`: четыре зависимые задачи с темами полномочий и точных границ, происхождения сведений, вариантов сдерживания/восстановления и независимого одобрения. Существующий транзакционный backend сохраняет задачи, три зависимости и семь audit-событий; авторизация `ManageTasks`, роль руководителя, членство и запрет для закрытой операции сохраняются. Desktop и публичные RU/EN каталоги описывают шаблон как планирование без выполнения изоляции или блокировки. Release-сборка, ServerChecks, Desktop Smoke, все 16 Website regressions и `git diff --check` прошли. Portable x64: `artifacts/AstatRadon-0.5.0-blackops-response-planning-20261223-r1-win-x64.zip`, 149747984 bytes, SHA-256 `B0A3833A1B51C08E943559F75603275C80E610C19BFD8BB5D0E852E544624166` (821 entries, launcher and startup manifest present, no PDB). Полная PostgreSQL integration требует GitHub CI: локальный сервисный профиль отсутствует. Production не менялся.

## ASTAT BLACK OPS — SPECTRE classic PCAP metadata · 2026-12-23

Добавлен локальный потоковый анализ classic PCAP 2.4 в Desktop Digital Forensics. Поддерживаются файлы до 100 МиБ, до 1 000 000 записей, snap length до 1 МиБ и link type Ethernet, Raw IP и Linux cooked v1. Отчёт содержит число пакетов, временной диапазон, IP-протоколы и частые адреса/порты; payload не сохраняется и не показывается. PCAP-NG, неизвестные link type и захват трафика не поддерживаются. Добавлены Smoke fixtures для little/big endian, UDP/TCP, усечённого пакета и повреждённого файла; публичные каталоги RU/EN уточнены. Release build (0 warnings/errors), Desktop Smoke, ServerChecks, все Website CJS-регрессии, BLACK OPS public-source regression и `git diff --check` прошли. Portable x64 `artifacts/AstatRadon-0.5.0-blackops-spectre-pcap-20261223-r1-win-x64.zip`: 149753799 bytes; SHA-256 `3A16F549D2465ED2EA120BF7E025C5F9D8BB24B4033D0745F1F5B55D10BDB43D`; 821 entries, launcher and `artifacts/startup/files.tsv` present, no PDB. Production не развёртывался.

GitHub Quality [#1417](https://github.com/AstatRadon/AstatRadon/actions/runs/51313809045) успешно прошёл Windows Release/regression и PostgreSQL community authorization integration для SPECTRE PCAP изменения.

## ASTAT BLACK OPS — SPECTRE PCAP-NG support · 2026-12-23

Расширен локальный анализ SPECTRE: Desktop распознаёт classic PCAP и PCAP-NG, в том числе little- и big-endian PCAP-NG section blocks, interface descriptions, enhanced/simple packet blocks и ограниченные параметры точности временных меток. Общие границы: 100 МиБ, 1 000 000 записей, 1 МиБ snap length и 2 МиБ на block; поддерживаются Ethernet, Raw IP и Linux cooked v1. Payload не сохраняется и не показывается. Расширенный DNS/HTTP/TLS разбор, визуализация, Wireshark/TShark и перехват трафика остаются не реализованы. Smoke проверяет classic endian, PCAP-NG обоих порядков байтов, TCP/UDP, truncation и повреждённый block trailer. Release build прошёл без предупреждений и ошибок; Desktop Smoke, ServerChecks, все 66 Website regression scripts, BLACK OPS public-source regression и `git diff --check` прошли. Portable x64 `artifacts/AstatRadon-0.5.0-blackops-spectre-pcapng-20261223-r1-win-x64.zip`: 149756838 bytes, SHA-256 `EAE6E5BE3FB7A5358F0DBEBBC0DAA75E87738F4A94913E80EC0EE6DA55162D82` (821 entries, launcher and `artifacts/startup/files.tsv`, no PDB). GitHub CI is pending for this follow-up; production remains unchanged.

## ASTAT BLACK OPS — SPECTRE selected application metadata · 2026-12-23

DNS-over-TCP recognizes the two-byte DNS length prefix when the complete message is present in one packet. It does not reassemble TCP streams. Dedicated Smoke fixture and portable r2 passed: `artifacts/AstatRadon-0.5.0-blackops-spectre-fields-20261223-r2-win-x64.zip`, 149,762,401 bytes, SHA-256 `C7EF92B68C4F5253520F8A75B169F5292400DC6A180693FD48C0448755754FFB`; 821 entries, one launcher, manifest present, no PDB; `--inspect` passed. GitHub Quality [#1422](https://github.com/AstatRadon/AstatRadon/actions/runs/51321418761) passed Windows Release/security/Smoke/Website regressions and PostgreSQL community authorization integration.

Локальный анализ classic PCAP/PCAP-NG дополнен извлечением первого DNS question, HTTP method/Host и TLS ClientHello SNI только из доступного префикса пакета. Payload и другие HTTP-заголовки не сохраняются; TCP-потоки не собираются. Desktop показывает компактные агрегированные значения; добавлены Smoke fixtures для DNS в обоих форматах, HTTP Host и TLS SNI, а также RU/EN source regression на точность описания. Release build: 0 warnings/errors; Desktop Smoke, ServerChecks, all 66 Website CJS regressions, BLACK OPS public-source regression and `git diff --check` passed. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-spectre-fields-20261223-r1-win-x64.zip`: 149,762,293 bytes; SHA-256 `2AE7E9F36444FDAFCE6764FBBCCABA5ED2BD334C2506CB37A6964017B15A913A`; 821 entries, one launcher, startup manifest present, no PDB; launcher `--inspect` passed. GitHub Quality #1420 passed Windows and PostgreSQL checks for the previous SPECTRE increment; CI for this change is pending push. Production remains unchanged.

## ASTAT BLACK OPS — SPECTRE directed connection summary · 2026-12-23

Отчёт PCAP/PCAP-NG дополнен сводкой до 20 направленных пар адресов/портов с протоколом и числом пакетов; список ограничен, формируется локально из заголовков, payload не открывается и не сохраняется. Smoke проверяет UDP-поток для classic PCAP и PCAP-NG. Public RU/EN описание и регрессия синхронизированы. Release build прошёл без предупреждений и ошибок; Desktop Smoke, ServerChecks, все 66 Website regression scripts, BLACK OPS public-source regression и `git diff --check` прошли. GitHub Quality [#1419](https://github.com/AstatRadon/AstatRadon/actions/runs/51316710013) passed Windows and PostgreSQL integration checks for PCAP-NG support. Portable x64 `artifacts/AstatRadon-0.5.0-blackops-spectre-connections-20261223-r1-win-x64.zip`: 149758559 bytes, SHA-256 `B66E25914492BAD25B4B8309A63CC3E49614CE946C49699BA50D2CDEBB3002C2` (821 entries, launcher and `artifacts/startup/files.tsv`, no PDB). GitHub CI for this connection-summary follow-up is pending; production remains unchanged.
## Administration Overhaul checkpoint · Registration privilege boundary · 2026-12-23

The current self-registration handler inserts only explicitly selected identity, credential, confirmation, and legal-consent fields. It does not accept role or permission fields; the schema defaults new accounts to `Member`. The existing ServerChecks guard verifies both properties, so no redundant code was added. Verification on this checkout: ServerChecks passed; `Test-CommunityApi.ps1` parsed successfully; route inventory passed for 86 Community and 134 Program routes. This does not close the broader IDOR/BOLA coverage gap or replace the isolated PostgreSQL integration run. No production service or data changed.
## Administration Overhaul checkpoint · Equal-priority role management · 2026-12-23

Expanded the PostgreSQL API integration suite beyond attempted peer-role promotion: it now changes the target fixture to the actor's current `Admin` priority and tries to demote that peer to `Guest`. The target received 403; the fixture remained `Admin` and no successful `role_changed` audit row appeared. GitHub Quality [#1425](https://github.com/AstatRadon/AstatRadon/actions/runs/51324028375) passed Windows Release build, ServerChecks, Desktop Smoke, legal gate, website regressions, and the complete isolated PostgreSQL integration. The route inventory and local script syntax checks also passed. This is a test-only increment; no application behavior, website, production API, or data changed, and the portable package was not rebuilt.
## Administration Overhaul checkpoint · Support and user-data separation · 2026-12-23

Expanded the isolated PostgreSQL API suite for the `SupportAgent` role: its capability projection must include `ManageSupport` and exclude `ManageUsers`, `ManageAccounts`, and `ModerateCommunity`; it can read and reply to support tickets, while requests for another account's confidential admin detail and private admin notes must return 403. A denied note creation also checks that the note count remains unchanged. GitHub Quality [#1429](https://github.com/AstatRadon/AstatRadon/actions/runs/51326555027) passed the full PostgreSQL integration and Windows Release/security/Smoke/legal/Website jobs; CI logs confirm both read and write note denials. No production data was changed.
## ASTAT BLACK OPS — SPECTRE IPv6 extension headers · 2026-12-23

The local classic PCAP and PCAP-NG analyzers now follow at most eight supported IPv6 Hop-by-Hop, Routing, Fragment, AH, and Destination Options headers within 256 bytes. Non-initial IPv4 and IPv6 fragments are skipped; they are not interpreted as transport headers. Smoke verifies DNS-over-UDP after two IPv6 extension headers and rejection of non-initial fragments in both IP versions. Release build (0 warnings/errors), Desktop Smoke, ServerChecks, all Website regressions, public BLACK OPS disclosure regression, and `git diff --check` passed. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-spectre-ipv6-ext-20261223-r2-win-x64.zip`: 149,762,841 bytes, SHA-256 `BB3D5A1C6AD19626A2C54E30CC784716F464E5DD21D2F6E2C216D866F674F7A5`; 821 entries, one launcher and startup manifest, no PDB. GitHub Quality [#51340151338](https://github.com/AstatRadon/AstatRadon/actions/runs/51340151338) passed the bounded IPv6 parsing change, and [#51341164244](https://github.com/AstatRadon/AstatRadon/actions/runs/51341164244) passed the added non-initial IPv4 fragment guard; both Windows and PostgreSQL jobs passed. Production and live website remain unchanged.

## ASTAT BLACK OPS — SPECTRE declared IP packet boundaries · 2026-12-23

Classic PCAP and PCAP-NG readers now bound IPv4 and IPv6 transport/application parsing to each IP packet's declared length. Invalid short IP lengths and zero-length IPv6 payloads (jumbograms are unsupported) are rejected; bytes beyond the declared packet cannot be misread as ports or application fields. Smoke verifies short declared IPv4/IPv6 payloads fail closed for both summary and application metadata, while existing IPv4/IPv6 extension and fragment tests continue to pass. Release build (0 warnings/errors), Desktop Smoke, ServerChecks, all Website and site-tool regressions, and `git diff --check` passed. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-spectre-ip-length-20261223-r1-win-x64.zip`: 149,762,909 bytes, SHA-256 `C5C41D64A0B920F84839691945F6A8EFECFF31283FBFB3E86EFF5604CED77476`; 821 entries, one launcher and startup manifest, no PDB. GitHub Quality [#51344369451](https://github.com/AstatRadon/AstatRadon/actions/runs/51344369451) passed Windows Release/regressions and PostgreSQL API integration. Production and the live site are unchanged.
## ASTAT BLACK OPS — SPECTRE transport-header validation · 2026-12-23

PCAP/PCAP-NG summaries now require at least the fixed UDP header and a declared UDP datagram length of 8 bytes or more. TCP endpoints are counted only when the complete header is present and the data offset is valid and in bounds. Smoke now exercises short UDP and malformed TCP headers, with valid UDP/TCP fixture lengths. RU/EN README and BLACK OPS source pages and catalogs were updated. Release solution build passed with 0 warnings/errors; Desktop Smoke, ServerChecks, all 66 Website and 12 site-tool regressions, API script syntax, and diff checks passed. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-spectre-transport-20261223-r1-win-x64.zip`: 149,762,993 bytes; SHA-256 `DE87D6464614D59C16491EA41BF10091BBCF4C5AD745CB5AA6885660F341A3F1`; 821 entries, one launcher, startup manifest present, no PDB; launcher `--inspect` passed. GitHub CI is pending push. The SPECTRE module remains partial; production and hosted Website remain unchanged.
## ASTAT BLACK OPS — Vulnerability Hunter EPSS context · 2026-12-23

The scoped exact-CPE lookup now sends up to 20 CVE IDs returned by NIST NVD to FIRST EPSS and includes validated probability/percentile values when available. The Desktop confirmation names both external sources. Results label EPSS as prioritization context and still explicitly state that CPE applicability does not prove a vulnerable installation. The NVD response remains available if EPSS fails. Public RU/EN BLACK OPS pages and regressions are updated. Release build passed with 0 warnings/errors; ServerChecks, Desktop Smoke, all 66 Website regressions, all 12 site-tool regressions, PowerShell API integration-script syntax, and `git diff --check` passed. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-vulnerability-epss-20261223-r1-win-x64.zip` is 149,763,294 bytes, SHA-256 `E307EE107126480E859BB828031290B9BE1CD4E2B5604B81893C1B23DC5BFF0D`, 821 entries with launcher and startup manifest, and no PDB files; launcher `--inspect` passed. GitHub Quality [#1445](https://github.com/AstatRadon/AstatRadon/actions/runs/51352637474) passed Windows Release/regressions and PostgreSQL integration. Production and hosted Website remain unchanged.
## ASTAT BLACK OPS — Safe malware static-triage workflow · 2026-12-23

Added the lead-only `malware_static_triage_v1` template with five sequential server-created tasks for authority/source, size and SHA-256, approved passive inspection, cautious recording of signature/reputation matches, and independent review. It uses the existing transactional task-template route and its dependency/audit behavior. Desktop exposes the workflow; RU/EN README, module catalog, CHANGELOG, and public page source disclose that samples are not executed or submitted externally. YARA integration, an isolated analysis lab, and automated verdicts remain open. Desktop and ServerChecks Release builds passed with 0 warnings/errors; ServerChecks, Desktop Smoke, all 12 Website/site-tool regressions, API integration-script syntax, public-disclosure regressions, and `git diff --check` passed. The PostgreSQL integration probe is added but could not be run locally in this environment. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-malware-static-triage-20261223-r1-win-x64.zip`: 149,764,035 bytes, SHA-256 `532C885BF67BA981B68BABBA609FD378FA3516836F04CEB143CB86E1AAF4EC77`, 821 entries with launcher and Desktop executable, no PDB files. No live Website or production API changes.

## ASTAT BLACK OPS — Explicit operation-linked YARA reports · 2026-12-23

The Desktop can submit the last successful local YARA scan to an explicitly selected active operation after a dedicated confirmation. The report is saved as a hypothesis and contains sample/rules SHA-256, source-rule filename, match state, and bounded rule output. It does not include sample bytes or local filesystem paths. `/materials` enforces server-side `SubmitMaterials` and writes operation audit. Desktop Release build passed with 0 warnings/errors; Desktop Smoke passed 221 checks. ServerChecks, Desktop Smoke (221 checks), all 78 Website/site-tool regressions, public legal-gate verification, and diff checks passed. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-yara-operation-20261223-r3-win-x64.zip` is 150,963,989 bytes, SHA-256 `C2408F490663787EC9FF1B5EB53E25F1C08366DA23CF80F8A1CDA84768F891AE`, 825 entries, YARA 4.6.0 and license included, launcher/startup manifest present, and no PDB files. GitHub Quality #1456 passed Windows and PostgreSQL integration; follow-up Quality #1457 passed Windows Release/security/Smoke/legal/site regressions and PostgreSQL integration. RU/EN README, BLACK_OPS, changelog, and public Website source are updated. The live Website and production API are unchanged.
## ASTAT BLACK OPS — ASTAT SHADOW on-demand DNS snapshots · 2026-12-23

ASTAT SHADOW now supports explicitly confirmed, on-demand public DNS snapshots for an exact domain item in an active operation scope. The API requires operation membership, `UseTools`, and external-query confirmation before contacting Cloudflare DNS-over-HTTPS. It stores bounded DNS answers with observation time and SHA-256, provides operation-scoped history, records snapshots and detected changes in the operation audit, and creates metadata-only notifications for eligible members with MFA. Desktop includes an explicit disclosure dialog and displays recent snapshots. Background monitoring and Certificate Transparency monitoring remain unimplemented; this is a partial module. Release solution build passed with 0 warnings/errors; ServerChecks passed; Desktop Smoke passed 221 checks; all 12 available Website/site-tool regressions and API integration-script syntax validation passed. The PostgreSQL integration probe was added but could not run locally because this checkout has no `.tools/services/local-pg.xml`. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-shadow-dns-r2-win-x64.zip` is 150,967,641 bytes, SHA-256 `5B36CBFB7C066B1080B78D8C38AEDDEFFB21396953DCFDEA4E97612E32D9C395`, 825 entries, launcher and startup manifest present, no PDB files. GitHub Quality #1465 (`51390804607`) passed Windows Release/security/Smoke/legal/site regressions and PostgreSQL integration; live Website and production API remain unchanged.

## ASTAT BLACK OPS — ASTAT SHADOW Certificate Transparency snapshots · 2026-12-23

Added explicitly confirmed, on-demand Certificate Transparency snapshots for an exact domain item in an active operation scope. The server stores bounded crt.sh records, observation time, a deterministic SHA-256 and baseline/unchanged/changed status. CT and DNS snapshots share operation-scoped history. Snapshot and change events are audited; changes create metadata-only notifications for eligible members with MFA. Desktop includes a dedicated external-query disclosure. Background monitoring remains unimplemented. Release solution build passed with 0 warnings/errors; ServerChecks, Desktop Smoke, all 78 Website/site-tool regressions, API route inventory (86 Community / 137 Program), API integration-script syntax and diff checks passed. GitHub Quality [#1467](https://github.com/AstatRadon/AstatRadon/actions/runs/51395530465) passed Windows Release/security/Smoke/legal/site checks and the full PostgreSQL integration. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-shadow-ct-r3-win-x64.zip`: 150,968,971 bytes, SHA-256 `D4E53E5F1A9944F5226AEB8EDF92BD8A71A9A69AFFE726CF0918F416C27CF298`, 825 entries, launcher present, no PDB files. Production service and live website remain unchanged.
## ASTAT BLACK OPS — SPECTRE protocol-filter slice · 2026-12-23

Added on-scan protocol filtering for local classic PCAP and PCAP-NG summaries (TCP, UDP, ICMPv4, ICMPv6), with original packet count separated from the filtered summary count. Desktop has an accessible, dark-themed selector. Desktop Smoke and ServerChecks passed; all 78 Website/site-tool regressions passed. Release solution build completed with 0 warnings/errors and `git diff --check` passed. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-spectre-protocol-r4-win-x64.zip`: 150,970,177 bytes, SHA-256 `68BB0C601D203E94BE4DD1CAF442566AE3D97B94C8576A3CB857863D6EB1D1C9`, 825 entries, one launcher, startup manifest present, no PDB files. Production and live Website remain unchanged.


## ASTAT BLACK OPS — SPECTRE address and port filter slice · 2026-12-23

Desktop and both bounded local readers now combine an optional protocol with an exact IPv4/IPv6 address and/or port filter during the capture scan. The same endpoint must satisfy address and port criteria; matching affects protocol, endpoint, connection, and selected application-field summaries. Desktop collects these criteria in the SPECTRE confirmation panel; input is validated locally, packet payload remains unstored. Desktop Smoke and ServerChecks passed, all 78 Website/site-tool regressions passed, and the Release solution build completed with 0 warnings/errors.Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-spectre-address-port-r5-win-x64.zip`: 150,971,284 bytes, SHA-256 `C4214DF6A0FCE6FE70E2D7AD4C17DF77611BA9FBE1C07AEDFDFEFF8BDD4D2E8A`, 825 entries, one launcher, startup manifest present, no PDB files; bundled launcher `--inspect` passed. GitHub Quality [#51401602151](https://github.com/AstatRadon/AstatRadon/actions/runs/51401602151) passed Windows Release/security/Smoke/legal/Website checks and PostgreSQL integration. Production and live Website remain unchanged.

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

Добавлен встроенный ограниченный наблюдатель для запуска внутри Windows Sandbox. Он запрашивает точную команду `RUN` внутри гостя, затем до пяти минут или 10 000 событий сравнивает снимки до 512 процессов, до 256 файлов верхнего уровня в Temp/LocalAppData/AppData/ProgramData и значений четырёх ключей HKCU/HKLM Run/RunOnce. Образец запускается только в Sandbox; сеть и host redirections отключены, staging-каталог с копией и скриптом подключён read-only. JSONL-отчёт пишется на гостевой Desktop и уничтожается при закрытии Sandbox. Это периодические снимки ограниченной области, а не полный монитор; VM snapshots отсутствуют. Release build прошёл без предупреждений/ошибок; Desktop Smoke, ServerChecks, все 12 Website regression checks, PowerShell syntax check и `git diff --check` прошли. Portable x64 `artifacts/AstatRadon-0.5.0-blackops-cerberus-monitor-20261223-r2-win-x64.zip`: 150,982,006 байт, SHA-256 `EAA19146240C9CE6E62A48EB13C9B228B288B6354C35A8EB031F6C2DAB39A267`, 825 элементов, один launcher, startup manifest присутствует, PDB нет; launcher `--inspect` завершился с кодом 0. Production и опубликованный сайт не менялись.

## ASTAT BLACK OPS — CERBERUS Sandbox availability disclosure · 2026-12-23

Desktop checks for `WindowsSandbox.exe` and warns when the current computer cannot open the profile; a profile can still be prepared for another compatible computer. On the checked Windows 10 Pro 22H2 build 19045, the executable is absent and DISM does not recognize `Containers-DisposableClientVM`, so no local end-to-end Sandbox run is claimed. Release build completed with 0 warnings/errors; Desktop Smoke, ServerChecks, all 12 Website regression scripts, and `git diff --check` passed. Full continuous monitoring and VM snapshots remain open; production was unchanged.

## ASTAT BLACK OPS — ASTAT Terminal: локальная read-only консоль · 2026-12-23

В BLACK OPS добавлена локальная консоль для одной выбранной лабораторной папки. Набор фиксирован: `help`, `pwd`, `ls`, просмотр UTF-8-файла до 64 КиБ и SHA-256 файла до 100 МиБ. Shell, запуск процессов, изменение файлов, сеть и удалённые серверы не поддерживаются; выход из выбранной области и переходы по ссылкам отвергаются. Журнал в памяти текущей страницы хранит до 100 команд и размер вывода, но не содержимое. Release build без предупреждений и ошибок; Desktop Smoke проверил рабочие команды, хеш, отказ traversal и shell, границы журнала и подключение UI. Production и live-сайт не менялись.

## ASTAT BLACK OPS — ASTAT Terminal: серверная проверка перед командами · 2026-12-23

Каждая поддерживаемая команда теперь требует повторной серверной проверки `UseTools`, активного членства и состояния операции. Проверка удерживает shared row lock операции и участника до аудита; закрытие операции и отзыв доступа не могут проскочить между проверкой и записью события. Серверный журнал хранит только ключ команды и SHA-256 отпечаток выбранной папки; путь, аргументы, файлы и локальный вывод остаются на устройстве. Документация прямо отмечает, что сервер пока не проверяет связь локальной папки с текстовым scope операции. Release build без ошибок и предупреждений; проверки ServerChecks и Desktop Smoke подтверждают контракт маршрута и запрет запуска локальной команды при отказе сервера. Production не менялся.

## ASTAT BLACK OPS — ASTAT Terminal PostgreSQL integration · 2026-12-23

Расширена полная `scripts/Test-CommunityApi.ps1`: новый маршрут включён в классификацию API и в фактические проверки на выделенной локальной PostgreSQL-базе. Пройдены успешная авторизация активного участника с `UseTools`, exact audit detail с fingerprint, отказ malformed fingerprint и `powershell`, отказ пользователя вне операции и отказ при снятом `UseTools`. Полный сквозной набор завершился с кодом 0. Production не затрагивался.

## ASTAT BLACK OPS — ASTAT Terminal: гонка отзыва UseTools · 2026-12-23

Полный PostgreSQL-интеграционный набор завершился с кодом 0. Отдельная конкурентная проверка удерживает отзыв `UseTools` в открытой транзакции, подтверждает ожидание запроса ASTAT Terminal на блокировке прав и проверяет, что после commit команда получает 403, а успешное событие аудита не добавляется. Fixture восстанавливается после проверки. Это тестовое и документационное изменение; portable-сборка приложения не менялась, production и live-сайт не затрагивались.

## BLACK OPS checkpoint · Target Matrix entity review isolation · 2026-12-23

Added a cross-operation review probe for a pending entity owned by a second BLACK OPS operation. A member of operation A receives 403 when attempting to accept an entity from operation B through operation A's review URL; PostgreSQL confirms the foreign entity remains pending with no reviewer. The full `scripts/Test-CommunityApi.ps1` suite passed on the isolated local PostgreSQL cluster. This is a test-only increment; no application binary, production service, or live site changed.

## BLACK OPS checkpoint · Attack Surface object binding · 2026-12-23

Strengthened the cross-operation Attack Surface probes with a valid exact-version technology CPE owned by operation A. A lead who is a member of both operations attempts to patch it, read its revisions, and request a scoped NVD lookup through operation B's URL. Each request must return 403; PostgreSQL verifies the CPE assessment is unchanged and no revision is created. This avoids treating an unsupported asset type or missing target-operation membership as evidence of object isolation. The full `scripts/Test-CommunityApi.ps1` suite passed on the isolated local PostgreSQL cluster. Test and documentation only; production and live site unchanged.
## ASTAT BLACK OPS — Защита неизменяемости Black Vault · 2026-12-23

PostgreSQL отклоняет прямые UPDATE, DELETE и TRUNCATE событий custody Black Vault; каскадная очистка при удалении материала остаётся возможной. Полная PostgreSQL API-интеграция проверила запреты, сохранность 10 исходных событий, а затем контролируемо повредила fixture-цепочку с отключением тестового trigger в транзакции: выдача файла отказана, API вернул `verified=false`. Защита предотвращает обычную правку строк, но не противостоит владельцу/суперпользователю БД, способному изменить или отключить схему. Полная Release-сборка завершена без предупреждений и ошибок. ServerChecks, Desktop Smoke, все 66 Website checks, все 12 site checks и Intel routing прошли. Portable x64: 825 записей, один launcher, один Desktop EXE, один startup manifest, PDB нет; launcher `--inspect` прошёл. Размер архива 150 987 551 байт; SHA-256 `3DB0E9D10CC74BFAA702A0D5A318786717F1005276CF4CF16A8D5038D7523E1E`. Production не менялся.
## ASTAT SPECTRE — точные фильтры PCAP отражены в каталоге · 2026-12-23

Каталоги BLACK OPS на GitHub теперь указывают фильтры, уже поддержанные локальным анализатором PCAP/PCAP-NG: TCP, UDP, ICMPv4/ICMPv6 и точный IP-адрес/порт. Добавлена двуязычная регрессия публичного каталога. UI сайта уже содержал корректное описание. Проверка публичного BLACK OPS каталога прошла; продуктовый код и production не менялись.
## ASTAT BLACK OPS — ASTAT HYDRA local scenario editor · 2026-12-23

Desktop now edits, imports, and saves local synthetic tabletop scenarios as JSON. The bounded schema accepts 2–12 steps, unique IDs matching the MITRE T#### format (catalog existence is not checked), a scenario name up to 100 characters, step names up to 120 characters, and event/prompt text up to 400 characters. JSON is parsed as text and never executed; scenarios are not synchronized to operation data. The local graph accepts the selected definition and its manual findings. Real systems, telemetry, consequence modelling, and risk scoring remain out of scope.

Release solution build: 0 warnings, 0 errors. Desktop Smoke passed, including custom four-step scenario graph, deterministic priorities, duplicate/invalid MITRE IDs, and the 16 KiB JSON ceiling. ServerChecks, all 66 Website regression scripts, focused public-catalog regression, and git diff --check passed. Portable x64 archive: `artifacts/AstatRadon-0.5.0-blackops-hydra-json-editor-20261223-r1-win-x64.zip`, 150,987,914 bytes, SHA-256 `64165ED2E1BF832712FEDA9725C7ACD1A7059155544754BF9B8E236EF6A53F03`; 825 entries, one launcher, one Desktop executable, one startup manifest, no PDB; launcher `--inspect` passed.

No production state changed.

## ASTAT BLACK OPS — Clarified local YARA and Tool Engine status · 2026-12-23

Updated the Russian and English GitHub BLACK OPS documents to distinguish the already integrated bounded local YARA 4.6.0 scanner from compatibility research for the remaining listed tools. The documents now explicitly state that the unified ASTAT Tool Engine is not implemented. This is a documentation accuracy fix; no product source, live website, or production service changed. Public-source regression and route-inventory checks passed.
## ASTAT BLACK OPS — Cross-operation task mutation coverage · 2026-12-23

Expanded the PostgreSQL integration fixture to bind a foreign task ID to status, assignee, deadline, and dependency mutation attempts made by a lead in both test operations. SQL assertions require the foreign task to remain open, assigned as before, and without a deadline or cross-operation dependency. The PowerShell script parses locally and the route inventory remains green. Full PostgreSQL execution is pending GitHub CI because this workstation does not have the isolated PostgreSQL test files/credential; production was not used.
## ASTAT BLACK OPS — Локальный манифест Evidence Vault · 2026-12-24

Desktop может сохранить локальный JSON-манифест записей Evidence Vault. Он переносит имя, зарегистрированный размер, время добавления и ожидаемый SHA-256, но исключает исходный путь и не читает файлы. Экспорт явно отмечает, что он не перепроверяет текущее состояние копий и не удостоверяет происхождение или цепочку хранения; для проверки предусмотрена отдельная операция пересчёта SHA-256. Обновлены публичные описания модуля Digital Forensics на сайте на русском и английском языках и в BLACK_OPS.md. Полная Release-сборка прошла без предупреждений и ошибок. Desktop Smoke, ServerChecks и все 12 доступных site-tool регрессий прошли. GitHub Quality #1507 прошёл Windows Release/regressions и полный PostgreSQL integration. Portable x64 `artifacts/AstatRadon-0.5.0-blackops-evidence-manifest-20261224-r1-win-x64.zip`: 151 002 380 байт, SHA-256 `E3450D260316040953E1AB384C83F848C34CCC02E7E66B10F77C91C751E4E7A8`, 825 элементов, launcher и startup manifest присутствуют, PDB нет; launcher `--inspect` прошёл. Production сайт и API не менялись.
## ASTAT SPECTRE — ограниченная сборка TCP-потоков · 2026-12-24

SPECTRE теперь локально собирает непрерывный префикс TCP для анализа DNS-over-TCP, HTTP method/Host и TLS ClientHello SNI. Память ограничена 256 потоками и 16 КиБ на поток; при пропуске последовательности разбор потока прекращается, повторы и перекрывающиеся сегменты игнорируются. Байты payload не сохраняются после анализа и не показываются. Добавлены Smoke-сценарии разделённого HTTP-запроса в classic PCAP и PCAP-NG, повтора сегмента, разрыва последовательности и 257 соединений на посторонних портах без вытеснения целевого потока. Полная Release-сборка: 0 предупреждений и ошибок; Desktop Smoke, ServerChecks и все 12 site-tool проверок прошли. Portable x64: `artifacts/AstatRadon-0.5.0-blackops-spectre-tcp-reassembly-20261224-r2-win-x64.zip`, 151004455 байт, SHA-256 `BD8BA357DCC1D9BEBB03EB743BC13A89B810A39CDCD96B8AB857B0D59110589C`, 825 элементов, один launcher, один startup manifest, PDB нет. GitHub Quality [#1512](https://github.com/AstatRadon/AstatRadon/actions/runs/51466007785) прошёл Windows Release/regressions и полный PostgreSQL integration. Production сайт и API не менялись.
## ASTAT BLACK OPS — Structured local Tool Engine result · 2026-12-24

Завершённые Arsenal-операции, возвращающие результат, теперь поддерживают версионированный JSON-конверт с operation ID, UTC-временем, длинами ввода/результата и результатом; содержимое ввода исключено. Это включает общий Tool Engine и специализированные результаты сетевых/BLACK OPS операций, завершённые через Arsenal dispatcher. Smoke проверяет формат и отсутствие ввода. Редакторы, куда Arsenal переключает отдельный экран, не экспортируются этим контрактом; общие схемы валидации параметров и области, измеряемый этапный/процентный прогресс и унифицированный интерфейс всех экранов остаются открытыми; во время выполнения показывается доступный вспомогательным технологиям индикатор активности без процентной шкалы. Release build прошёл с 0 предупреждений и ошибок; Desktop Smoke, ServerChecks и все 12 site-tool регрессий прошли. Portable x64 `artifacts/AstatRadon-0.5.0-blackops-arsenal-activity-20261224-r3-win-x64.zip`: 151,006,900 байт, SHA-256 `07657A1F8C7C039312DE73F626E7903C4D7CEDE5A4085250B984FBB7CD23BDD7`; 825 элементов, launcher и startup manifest присутствуют, PDB нет; launcher `--inspect` прошёл. GitHub Quality [#1518](https://github.com/AstatRadon/AstatRadon/actions/runs/51475748657) прошёл Windows Release/regressions и полную PostgreSQL-интеграцию, включая регрессию индикатора активности. Production сайт и API не менялись.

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

Выбранные результаты NVD сохраняются отдельными гипотезами с CPE, идентификатором актива в тексте и ссылкой источника. Применимость требует ручной проверки. Release, Smoke, ServerChecks и проверка публичных страниц прошли.

Portable x64 r30 SHA-256 76F487DFE3F3A29D9B20654248B0640694C36BAC70A614EB77FEB4B85B4D429B. Production не изменялся.
GitHub Quality [#1577](https://github.com/AstatRadon/AstatRadon/actions/runs/51556384979) успешно завершил Windows Release/regression и PostgreSQL API-интеграцию.

## ASTAT BLACK OPS — серверная связь материалов с активами · 2026-12-24

Материалы могут ссылаться на актив той же активной операции. Сервер проверяет область исследования и откатывает запись при отказе. Desktop показывает связь. Добавлены API-проверки.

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

GitHub Quality [#1752](https://github.com/AstatRadon/AstatRadon/actions/runs/51718885518) успешно завершил Windows и PostgreSQL для c2d1bb6.

## BLACK OPS — экспорт CERBERUS · 2026-12-25

Добавлен локальный экспорт сводки в версионированный JSON без исходных полей data. Включены SHA-256, агрегаты, ограниченная шкала и число пропущенных событий. Происхождение не подтверждается. Desktop Release и Smoke прошли. Portable r117 SHA-256 A0089676E82988E2B8E72C6710EDD34571C5AC6E5D6CCE80E49D57BCD027AB39.

GitHub Quality [#1754](https://github.com/AstatRadon/AstatRadon/actions/runs/51720435694) успешно завершил Windows и PostgreSQL для 8d53d9d.

## BLACK OPS — проверка плана NEMESIS · 2026-12-25

Проверка показывает отсутствующие ручные подтверждения полномочий и восстановления, а также ссылки на доказательства по каждому варианту. Независимая проверка полномочий и исполнение не выполняются. Desktop Release и Smoke прошли. Portable r118 SHA-256 7730BC1D9F47EF5B282882D36226E671FCAE62E1920CFC55F0D0CB28E607C0F5.

GitHub Quality [#1757](https://github.com/AstatRadon/AstatRadon/actions/runs/51721882024) успешно завершил Windows и PostgreSQL для a65da06.

## BLACK OPS — передача NEMESIS · 2026-12-25

Передача использует общий конструктор материала после проверки плана и повторного сравнения текста с показанной пользователю сводкой. Материал остаётся гипотезой с минимальной уверенностью. Desktop Release и Smoke прошли. Portable r119 SHA-256 308BD207F453CBF5E52F13208F3E8D53EA98DA1B84CC1DD22F8FACF37484B751.

GitHub Quality [#1759](https://github.com/AstatRadon/AstatRadon/actions/runs/51723285320) успешно завершил Windows и PostgreSQL для 479f95b.

## BLACK OPS — экспорт форензик-шкалы · 2026-12-25

Экспорт и импорт используют общий формат с проверкой лимитов 500 событий и 1 МиБ. Сохранены введённые даты, источники и время сохранения заметки в экспорте. Импорт проверен обратным преобразованием. Desktop Release и Smoke прошли. Portable r120 SHA-256 B976F449DFB1F33099B6513BF94640D80ED949663AD23308D182466BC662AF8A.

GitHub Quality [#1761](https://github.com/AstatRadon/AstatRadon/actions/runs/51725531458) успешно завершил Windows и PostgreSQL для f4bee0e.

## BLACK OPS — сравнение целостности · 2026-12-25

Digital Forensics сравнивает выбранный локальный файл с предоставленным SHA-256 потоково, до 100 МиБ. Источник эталона не проверяется. Desktop Release и Smoke прошли. Portable r121 SHA-256 3ACED89EC59F24E77FDB590F70AA42F5776A078BB88CE70EE65E878EE95101E6.

GitHub Quality [#1763](https://github.com/AstatRadon/AstatRadon/actions/runs/51727037127) успешно завершил Windows и PostgreSQL для 6fde553.

## BLACK OPS — передача вложений · 2026-12-25

При явном выборе сервер проверяет хеш вложения и шифрует копию для нового материала. Требуется членство в обеих операциях, новая запись ожидает проверки. Обсуждение не передаётся. ServerChecks, Desktop Release и Smoke прошли. Portable r122 SHA-256 D382573C9A583AD01674B0597630EB23DC126F318CFA7CB201AF6862E67C475A.

GitHub Quality [#1765](https://github.com/AstatRadon/AstatRadon/actions/runs/51728692782) успешно завершил Windows и PostgreSQL для 4214c6f.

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

Добавлен интеграционный тест обратного порядка конкурентного отзыва BLACK OPS: уже авторизованная операция удерживает разрешение до завершения, отзыв ожидает, последующий запрос получает отказ. Проверка выполняется на изолированной PostgreSQL-базе в CI.

Сводка проверки NVD CPE в Desktop сохраняется со ссылкой на исходный актив инвентаря, как и отдельные выбранные гипотезы CVE. Сводка остаётся гипотезой до ручной проверки.

NEMESIS требует ссылку на доказательство вместе с ручными подтверждениями полномочий и восстановления для выбора решения. Ранжирование и сводка используют те же условия готовности.

Русская и английская страницы BLACK OPS в исходниках сайта теперь явно описывают требование ссылки на доказательство для решения NEMESIS. Production не обновлялся.

Очередь пересмотра хранения поддерживает постраничную загрузку по сроку и ID материала. Desktop показывает следующие страницы по запросу; удержанные материалы исключены. Изменения сроков во время просмотра могут изменить состав очереди.

Чтение резервных копий Black Vault ограничено по фактически прочитанным байтам до расшифровки. Проверяется структура шифрованного контейнера; добавлены проверки потокового восстановления и превышения лимита.
 
Импорт временной шкалы показывает содержимое событий и отмечает совпадения времени и названия с различающимися сведениями. Такие записи сохраняются отдельно после подтверждения пользователя.

Desktop передаёт время версии черновика при редактировании. Сервер отклоняет устаревшую версию под блокировкой строки. Старые клиенты без отметки сохраняют совместимость и не получают этой защиты. Добавлен интеграционный тест конфликта.

GitHub Quality #1809 подтвердил Windows Release и PostgreSQL, включая актуальную и устаревшую версии черновика. Portable x64 #18 собран успешно. Production не изменялся.

Активация проверяет текущую роль, MFA, разрешение ManageApprovals и участие согласующего. Добавлен тест отзыва доступа после согласования. Сервер собран без ошибок; PostgreSQL-проверка ожидает CI. Production не изменялся.

Возобновление операции требует действующего независимого согласования. Добавлен интеграционный сценарий отзыва и восстановления доступа; сервер собран без ошибок. Production не изменялся.

Desktop и API поддерживают новое согласование перед возобновлением. Старое решение не восстанавливается после смены доступа. Добавлен интеграционный тест; проверка CI ожидается. Production не изменялся.

Активация требует действующих полномочий инициатора на момент запроса и решения. Добавлен тест изменения доступа инициатора; сервер собран. Production не изменялся.

Решение по согласованию отклоняется при изменении доступа инициатора после запроса. Добавлен интеграционный тест; сборка сервера прошла. Production не изменялся.

Добавлена проверка ожидаемого номера версии отчёта под блокировкой операции. Устаревшая запись получает 409. Старые клиенты без номера пока совместимы. Сервер собран, локальная сборка Desktop остановилась из-за места на C:; проверка Windows и portable ожидается в CI. Production не изменялся.

Запрос сохранения отчёта без номера версии или с отрицательным номером отклоняется. Старые клиенты должны обновиться. Сервер собран, добавлены интеграционные проверки. Production не изменялся.

Запрос редактирования черновика без отметки версии отклоняется. Старые клиенты должны обновиться. Сервер собран, добавлен интеграционный тест. Production не изменялся.

Сервер использует общую проверку целостности отчёта и возвращает отказ при некорректном хеше. Добавлены проверки длины хеша. Сервер собран. Production не изменялся.

Общая проверка целостности используется сервером и Desktop. Добавлены проверки длины хеша; сервер собран. Первый CI выявил устаревшую проверку исходного кода, она обновлена. Production не изменялся.

Создание и открытие копии Black Vault отклоняют пустые идентификаторы и небезопасные имена файлов. Добавлены проверки путей и запрещённых символов. Production не изменялся.

API отклоняет загрузку без SHA-256 и очищает буфер при ошибке проверки. Добавлена интеграционная проверка отсутствующего хеша. Сервер собран. Production не изменялся.

CI обнаружил проверку хеша до авторизации в тесте закрытых маршрутов. Порядок исправлен, повторная проверка ожидается.

Запись отчёта запрещена после закрытия операции. Загрузка вложения сериализуется с закрытием операции. Добавлены интеграционные проверки. Сервер собран. Production не изменялся.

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

SHADOW: серии DNS и CT показывают все полученные в текущей серии результаты с серверным временем UTC, изменениями и SHA-256. Серия по-прежнему прекращается при выходе из раздела. Release: 0 ошибок и предупреждений, Desktop Smoke и ServerChecks прошли. Production не изменялся.

Уведомления BLACK OPS выдаются только текущим участникам с действующим доступом и разрешением ReadSurface. Добавлены интеграционные проверки отзыва разрешения и доступа. Сервер собран без ошибок и предупреждений. Production не изменялся.

SHADOW: перед сохранением DNS и CT сервер повторно проверяет и блокирует строку активной операции и членства в транзакции. При отзыве членства или закрытии операции во время запроса снимок не сохраняется. Сервер собран, ServerChecks прошли. Production не изменялся.

Уведомления BLACK OPS теперь переводят к карточке соответствующей операции в Desktop. При загрузке списка карточка прокручивается в видимую область, если операция доступна. Сборка Desktop прошла без ошибок и предупреждений. Production не изменялся.

Обработчики Certificate Transparency поддерживают числовые и строковые идентификаторы сертификатов crt.sh. Добавлена проверка обоих форматов и некорректных значений. Release и локальные тесты прошли. Production не изменялся.

Vulnerability Hunter: EPSS принимает числовые и строковые вероятности и процентили в диапазоне 0–1. NaN и бесконечность отклоняются. Release и проверка граничных значений прошли. Production не изменялся.

Tool Engine показывает число завершённых этапов локального запуска Arsenal. Во время выполнения объём внутренней работы неизвестен, поэтому процент обработки данных не оценивается. Release, Smoke и ServerChecks прошли.

Operation Report предупреждает об отсутствии методики и ограничений до сохранения. При явном продолжении отчёт содержит пометку о необходимости отдельной проверки. Desktop Release собран без ошибок и предупреждений.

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

## ASTAT BLACK OPS — частичный экспорт отчёта

При временной недоступности отдельных разделов отчёт сохраняет полученные данные и отмечает неполноту. Ошибки авторизации по-прежнему останавливают экспорт.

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

CERBERUS резервирует последнюю запись журнала для отметки завершения при достижении лимита событий. Добавлена проверка ограничения.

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

Desktop позволяет запомнить базовую сводку до закрытия страницы и сравнить её со следующим захватом. Проверяются одинаковые фильтры, выводятся абсолютные изменения и предупреждение о неполноте. Добавлены проверки ядра.

Сравнение SPECTRE дополнительно отклоняет разные типы канального уровня и отрицательные количества пакетов.
Black Vault проверяет имена файлов общим правилом сервера и резервных копий, включая зарезервированные имена Windows. При отмене восстановления расшифрованное содержимое очищается.
Проверка локальных доказательств и экспорт архива отклоняют пути через точки перенаправления в родительских каталогах. Добавлены проверки обхода каталога и junction. Проверка выполняется перед открытием файла.
Проверка публичного сайта подтвердила доступность RU/EN BLACK OPS, новостей и 25 карточек на каждом языке. Проверка теперь также контролирует canonical, языковые ссылки, Open Graph, Schema.org и sitemap. На действующем сайте /terms/ и /privacy/ вернули HTTP 404; требуется отдельное разрешение на развёртывание правовых страниц.
Operation Workflow использует общий импорт и экспорт JSON с пределом 100 000 байт, ограничением глубины и отклонением неизвестных полей. Добавлены проверки обратного преобразования и некорректного ввода.
Проверка Evidence Vault отклоняет некорректный ожидаемый SHA-256, проверяет отмену перед расшифровкой и перед возвратом результата. Временная копия зашифрованного блока очищается.
Ссылки на события отчёта нормализуют числовой ID перед проверкой и подсчётом покрытия. Записи EVENT 0042 и EVENT 42 распознаются как одна ссылка.
Portable 0.5.0 для коммита 7f793e0 скачан из успешного GitHub Actions. Размер 190 947 008 байт, SHA-256 E8D21359DCD077597E9249CC349A049375A8AA31198A1B27BB54F5120B51F632. Проверены контрольная сумма, наличие запускающего файла и манифеста. Запуск --inspect из распакованной копии завершился с кодом 0. Локальный путь C:\AstatRadon-ReleaseStaging\verified-artifacts\AstatRadon-0.5.0-7f793e0-win-x64.zip.
Поиск пути Target Matrix исключает отклонённые связи даже при включённых гипотезах.
NEMESIS отклоняет повторяющиеся поля JSON без учёта регистра во всех объектах плана и учитывает отмену перед разбором потока.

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

Проверка ввода Arsenal учитывает отмену до и после проверки, включая обработку CSV.

Редактор цепочек показывает число завершённых шагов и текущую операцию. Отмена передаётся в проверку ввода каждого шага.

Operation Workflow отображает названия задач в обнаруженном цикле зависимостей. Поиск учитывает самозависимости и пропускает отсутствующие задачи.

Operation Workflow определяет готовность независимых ветвей даже при наличии цикла в другой части графа. Задачи, зависящие от цикла, остаются заблокированными.

Operation Center и отчёт используют общий сборщик страниц задач. Повторные ID исключаются, отчёт отмечает неполную выборку. Изменения без повторных ID при offset-пагинации не исключены.

Operation Center и отчёты используют курсор задач, упорядоченный по времени создания и ID. Сервер проверяет принадлежность курсора операции. Это уменьшает пропуски при изменении приоритета, но не гарантирует транзакционный снимок.

Поля заголовка, цели, области, основания и состава команды экранируются при экспорте отчёта. Многострочные поля выводятся одной строкой.

Исправлен курсор истории комнат в отчёте. При отсутствии продвижения загрузка останавливается и раздел отмечается неполным.

## Public Trust Initiative

Добавлены исходники двуязычных страниц центра доверия, миссии, тарифов, безопасности, правовой информации, отчётности, загрузок и FAQ. Добавлены sitemap, llms.txt, llms-full.txt, project.json и проверка метаданных. Portable CI формирует перечень зависимостей SPDX. Правовые черновики требуют утверждения владельцем. Производственная публикация не выполнена. Остались аудит конфигурации VPS, подтверждение контактов и сроков хранения, проверка полного состава SBOM и происхождения релизов.

Проверка экспорта комнат ограничивает страницу 100 сообщениями и отклоняет недопустимый курсор, повторные и пересекающиеся ID. Центр доверия содержит проверяемые метаданные 22 адресов и локальный комплект для проверки. Production не изменён.

## Публичный центр — состояние проверки

Локальные проверки страниц доверия, отчётности и метаданных прошли. Проверка production получила HTTP 404 для /terms/ и /privacy/, главная страница превысила тайм-аут. Правовые тексты и версии остаются черновиками. Изменения production не выполнялись.

## Публикация перечня компонентов выпуска

Кандидат сайта извлекает SPDX из portable-архива, проверяет формат и включает SHA-256 перечня в манифест загрузки. Страница загрузок показывает ссылку и контрольную сумму при наличии этих полей. Проверено извлечение из существующего архива и отклонение неверного SPDX.

## Двуязычный черновик конфиденциальности

Английская версия содержит те же категории обработки, сроки очистки и ограничения, что и русская. Обе версии остаются черновиками до утверждения владельцем.

## Проверка сетки BLACK OPS в браузере

Проверка Chromium измеряет ширину сетки и карточек всех 25 модулей на экранах 320, 768, 1280 и 1920 пикселей для RU/EN. Все восемь проверок прошли локально.

## Security history retention · 2026-12-27

Login and refresh-history cleanup now uses 30 days. Backup and infrastructure-log rotation remain unverified. Production is unchanged.

## Backup retention review · 2026-12-27

Added a 30-day backup rotation utility with dry-run default and verification of the newest archive before any deletion. No production schedule was installed. Infrastructure logs and actual backup retention remain unverified.

## Infrastructure log retention template · 2026-12-27

Added a candidate daily Nginx log rotation rule with 30 rotated files and a
30-day maximum age. Installation and effective VPS retention remain unverified.

## Tactical AI · local request cancellation

Desktop now shows a cancellable progress dialog during local inference.
Cancellation stops the HTTP wait. Whether computation stops immediately depends
on the local model server. Windows Release build passed.

## Tactical AI · hypothesis references

Reviewed hypothesis submissions retain selected record IDs and reject unknown
references. Added validation tests for references and storage length.

Edited Tactical AI hypotheses reject references outside the selected records.
Core Release build passed. Full regression verification follows in CI.

## Operation Report · UTF-8 byte limit

Comparison artifact verification enforces the byte limit for UTF-8 input.
Core Release build passed; regression tests cover multibyte overflow.

## Operation Report · citation review across sections

Material review warnings and counts now include summary, findings and limitations.
Core Release build passed. Automated regression coverage was extended.

## Operation Report · escaped labels

Citation validation ignores Markdown-escaped opening brackets and respects
escaped backslashes. Core Release build passed; regression coverage added.

Report citation parsing detects an unclosed reference before the next reference.
Core Release build passed. Added regression coverage.

## Operation Report · save preflight

Desktop checks report size and citation syntax before offering server storage.
Invalid drafts remain available for local export. Server authorization and
reference checks remain authoritative. Windows Desktop Release build passed.

## BLACK OPS · site manifest validation

The static candidate verifier rejects case-insensitive duplicate JSON properties
before conversion. Local candidate packaging and rejection tests passed.

## ASTAT BLACK OPS — размер проверяемого отчёта

Проверка SHA-256 отклоняет текст длиннее лимита сравнения в 250 000 символов до выделения буфера UTF-8. Добавлена проверка граничного размера.

## ASTAT BLACK OPS — импорт процессов

Импорт JSON отклоняет повторяющиеся поля без учёта регистра до загрузки шагов. Добавлена проверка в тесты.

## ASTAT BLACK OPS — выбор шаблона процесса

Сервер отклоняет запросы, смешивающие встроенный шаблон с пользовательскими шагами. Добавлена интеграционная проверка.

## 28 декабря 2026 · сроки хранения

История входов в Desktop соответствует серверной очистке через 30 дней.
Добавлены шаблоны ежедневной проверки резервных копий без удаления.
Фактическая ротация на VPS и у провайдеров не подтверждена.

Добавлена проверка свежести зашифрованной копии и отказ при отсутствии копий.
Тесты охватывают просроченные и будущие отметки времени.

## BLACK OPS · неполный граф задач

Готовность выбранного узла не определена, если загружены не все задачи.

Проверки Black Vault дополнены случаями отсутствующих nonce, tag и ciphertext.
Серверные проверки прошли.

Проверка публичного каталога подтверждает совпадение 25 названий, порядка
и статусов модулей RU/EN.

Очистка временного буфера имени вложения добавлена. Серверные проверки прошли.

Проверка сравнения отчётов отклоняет некорректные номера версий. Smoke-тесты прошли.

Добавлена проверка дублирующихся полей сводки ключей и тест повреждённого JSON.

Добавлен Smoke-тест неоднозначных полей квитанции SHADOW.

Проверки юридических версий RU/EN дополнены тестами некорректных значений.
Документы остаются черновиками до утверждения.

Добавлен тест повторного указания версии юридического документа.

Добавлен тест противоречивых отметок версий RU/EN.

Проверка архива сайта дополнена проверкой английских юридических страниц.
Полный публичный пакет ожидает утверждённых текстов.

Проверены обход каталогов, абсолютные пути и дубли имён без учёта регистра.

Добавлены тесты ссылок, зарезервированных имён и совпадений путей файлов и каталогов.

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

## Правовые черновики · 28 декабря 2026
Уточнён выбор права Чехии в RU/EN условиях. Целевой срок технических журналов и резервных копий составляет 30 дней. Документы остаются черновиками до утверждения и проверки инфраструктуры. Проверка защиты публикации прошла.

## BLACK OPS · ссылки по строкам отчёта
В Markdown-экспорт добавлены номера до 50 строк выводов без ссылки на запись выгрузки и число остальных. Проверка учитывает только структуру ссылок.

## BLACK OPS · ссылки в резюме и методике
Markdown-экспорт показывает число различных известных записей в каждом разделе. Счётчики могут пересекаться и не подтверждают обоснованность выводов.

## BLACK OPS · общий охват ссылок
Экспорт показывает число уникальных записей во всех трёх разделах. Добавлен smoke-тест повторов, нормализации ID и неизвестных ссылок.

## BLACK OPS · общий список записей без ссылок
Экспорт показывает число и до 50 записей без ссылок во всех трёх разделах. Отсутствие ссылки не доказывает отсутствие анализа.

## BLACK OPS · сводка хранения
API и Desktop показывают четыре категории материалов без ограничения страницы. Добавлены интеграционные проверки изменения счётчиков при удержании.

## BLACK OPS · снимок хранения
Список и счётчики пересмотра используют одну транзакцию Repeatable Read. Сборка API прошла. Интеграционные проверки запускаются в GitHub.

## BLACK OPS · защита назначения от отзыва доступа
Проверка целевого аккаунта использует FOR SHARE вместо FOR KEY SHARE, чтобы изменения флагов доступа ожидали завершения назначения. Отозванный доступ по-прежнему проверяется при запросах.

## BLACK OPS · проверка роли получателя
Запросы уведомлений проверяют точный ключ роли вместе с разрешением, MFA и состоянием аккаунта.

## BLACK OPS · очистка полномочий при смене роли
Сервер очищает полномочия при изменении доступа и записывает пустой итоговый набор в аудит. Это предотвращает восстановление устаревших разрешений при повторной выдаче.

## BLACK OPS · порядок блокировок полномочий
Сервер получает блокировку аккаунта перед строкой доступа. Это согласует порядок с выдачей и отзывом роли.

## BLACK OPS · проверка MFA при изменениях доступа
Сервер блокирует строку MFA целевого аккаунта при проверке допуска. Изменение или удаление MFA ожидает завершения транзакции.

## BLACK OPS · восстановление ключа роли
При повторной выдаче доступа сервер восстанавливает системный ключ роли специалиста вместе с очисткой индивидуальных полномочий.

## Хранение · проверка архивов
Добавлен ежедневный просмотр кандидатов на удаление в шаблоне службы. Удаление требует отдельного действия оператора. На VPS шаблон не устанавливался.

## Хранение · целостность пар архивов
Проверка здоровья сообщает об отсутствующих парах архива и контрольной суммы. Добавлены тесты обоих случаев. На VPS изменения не устанавливались.

## Хранение · имена архивов
Публикация отклоняет неоднозначные имена и символические ссылки до запуска резервного копирования. Проверки имён прошли локально.

## Хранение · проверка файлов восстановления
Проверка отклоняет отсутствующие файлы и символические ссылки до расшифровки. Локальные тесты прошли.

## BLACK OPS · сетка публичного каталога
Сетка RU/EN занимает обе колонки секции и подбирает число карточек по доступной ширине. Добавлена проверка CSS-контракта. Production не изменялся.

## BLACK OPS · заголовки карточек
Убраны глобальные отступы header внутри карточек. Браузерная проверка RU/EN проверяет ширину карточек и отсутствие лишних отступов.

## Black Vault · проверка пароля
Открытие отклоняет пароль короче 12 символов до вычисления ключа. Добавлена проверка Smoke. Сборка инфраструктуры прошла; полный локальный Smoke завис при сборке, требуется проверка GitHub.

## Black Vault · жизненный цикл ключей
Кольцо ключей явно отклоняет обращения после освобождения. Добавлены проверки повторного освобождения и доступа. Сборка сервера прошла.

## BLACK OPS · ссылки поддержки
Почтовые ссылки кодируют специальные символы, чтобы адрес не задавал параметры письма. Добавлен тест.

## BLACK OPS · оформление публичного текста
Заменены Markdown-кавычки в RU/EN HTML на code с экранированием угловых скобок. Проверки исходников и браузера прошли.

## Юридические черновики · проверка решений владельца
Добавлен тест обеих языковых версий условий и политики на сохранение решений владельца и отметок черновика. Тест прошёл локально. Публикация не выполнена.

## BLACK OPS · проверка дат отчёта
Экспорт отмечает пропущенные записи с некорректными датами или ID, включая сообщения комнат. Добавлен Smoke-тест. Desktop собран локально. Полная локальная сборка Smoke зависла, проверка будет выполнена в GitHub.

## BLACK OPS · строгая проверка сравнения
Экспорт сравнения отклоняет дополнительные поля, которые не проверяются по исходным версиям. Добавлены Smoke-проверки. Сборка Core прошла.

## BLACK OPS · причины передачи
Разбор метаданных передачи отклоняет короткие, слишком длинные и содержащие управляющие символы причины. Добавлены Smoke-проверки. Core собран локально.

## BLACK OPS · независимые решения шаблонов
Сервер помечает заключительный шаг шаблонов приёма, анализа и передачи как требующий независимого одобрения. Интеграционные проверки выполняют шаги с отдельным участником. Сборка API прошла, проверка интеграции ожидается в GitHub.

## BLACK OPS · назначение проверяющего
Сервер отклоняет переназначение начатой независимой проверки. Добавлена интеграционная проверка. API собран локально.

## BLACK OPS · даты плана NEMESIS
Импорт отклоняет даты решения и проверки без часового пояса, чтобы время не зависело от устройства. Добавлены Smoke-проверки. Core собран локально.

## BLACK OPS · проверка полей NEMESIS
Импорт и экспорт отклоняют управляющие символы в названии, вариантах, ссылках и решениях. Добавлены Smoke-проверки. Core собран локально.

## Ротация резервных копий
Добавлена проверка полноты пар во всех режимах. Девять тестов ротации прошли. На VPS изменения не развёрнуты.

## SPECTRE · скорость трафика
Добавлено сравнение пакетов в секунду по наблюдаемому интервалу. Длительность записи за пределами первого и последнего пакетов неизвестна. Core собран локально.

## HYDRA · файлы оценки
Добавлен локальный обмен отметками с проверкой отпечатка сценария. Core собран; полная проверка ожидается в GitHub.

## Tactical AI · решения проверяющего
Добавлен ручной выбор результата по гипотезам и экспорт отметок. Core собран локально.

## SHADOW · сводка серии
Добавлен подсчёт переходов с изменением хеша для DNS и CT. Core собран локально.

## CERBERUS · проверка полей JSONL
Добавлен отказ при повторяющихся полях. Core собран локально.

## Operation Report · исправление сравнения
Устранено несоответствие полей экспорта и проверки. Добавлена проверка полного цикла. Core собран локально.

## Operation Report · ссылки по строкам
Добавлена карта ссылок в экспортируемый отчёт. Core собран локально.

## Operation Report · предварительная проверка
Общие правила предварительной проверки подключены к Desktop и API. Core и сервер собраны локально.

## EXIF · ориентация
Добавлены расшифровка ориентации и очистка текстовых полей. Core собран локально.

## Юридические тексты · 29 декабря
Решения владельца уточнены в юридической справке. Фактическое хранение на VPS не проверено; тексты остаются черновиками.

## Digital Forensics · PNG
Core собран локально. Добавлены проверки палитры и данных после IEND, тесты Smoke ожидают проверки CI.

## Digital Forensics · Windows Event XML
Добавлены поля Channel, Computer и Level с проверкой формата и тестами. Core собран локально.

## Operation Report · серверное сравнение
API возвращает различия проверенных версий в пределах операции. Добавлены интеграционные проверки доступа, отсутствующих версий и повреждения. Сервер собран локально.

## Operation Report · Desktop comparison
Подключено серверное сравнение с проверкой операции, версий, хешей и изменений. Добавлены тесты подмены ответа.

## Black Vault · проверка восстановления
Добавлена проверка ID ключей из экспортированной сводки и тесты отсутствующих ключей. Проверка не расшифровывает архивы. Core собран локально.

## Black Vault · сравнение истории хранения
Добавлены проверка обеих цепочек, сравнение префикса и тесты порядка и идентификатора. Подлинность источника требует независимого подтверждения. Core собран локально.

## Black Vault · квитанция сравнения
Квитанция содержит число событий и контрольные суммы экспортов. Добавлены тесты проверки и изменения квитанции. Квитанция не удостоверяет источник.

## Black Vault · сравнение сводок ключей
Добавлено сравнение количества файлов с различением отсутствующего ключа и нулевого количества. Проверка не подтверждает происхождение сводок. Core собран локально.

## Тактическая связь · ссылки на материалы
Сообщения могут содержать ID принятого материала этой операции. Сервер проверяет членство и право чтения материалов. Клиент отображает доступную ссылку.

## Хранение резервных копий
Шаблон systemd включает ежедневную проверку и удаление проверенных архивов старше 30 дней с сохранением последней копии. Проверены 9 тестов ротации. На VPS не установлено.

## Технические журналы API
Добавлен шаблон отдельного журнала systemd с целевым сроком 30 дней и ежедневной ротацией. Два теста проверяют конфигурацию. Шаблон на VPS не установлен. Журналы Nginx, PostgreSQL и провайдеров требуют отдельной проверки.

## Проверки ротации Nginx и ссылок на материалы
Добавлены проверки шаблона ротации журналов Nginx и интеграционные сценарии ссылок на принятые материалы, включая отказ для чужой операции.

## Материалы · копирование ID
В карточке материала добавлено копирование ID для ссылки в сообщении операции.

## Тактическая связь · выбор материала
В комнате доступна загрузка списка принятых материалов и выбор ссылки без ручного ввода ID. Сервер повторно проверяет права при отправке.

## Тактическая связь · поток событий
Добавлен поток событий комнаты с повторной проверкой доступа при событиях и каждые 15 секунд. Desktop может подключаться по запросу и обновляет историю после переподключения. Поток работает в пределах одного экземпляра API.

## Тактическая связь · состояние соединения
Desktop показывает подключение, потерю связи и повторную попытку для потока комнаты. Локальная сборка прошла.

## Тактическая связь · интеграционная проверка потока
Добавлен сценарий доставки события и закрытия потока после отзыва права Communicate.

## Комнаты · несколько экземпляров API
Поток комнаты сверяет последнее сообщение с PostgreSQL при периодической проверке, что позволяет обнаруживать сообщения другого экземпляра. При отсутствии локального события задержка может достигать 15 секунд. История остаётся в базе.

## HYDRA · полнота обсуждения
Добавлен показатель ручной оценки с отдельным учётом ожидающих и исключённых шагов.

## HYDRA · передача полноты обсуждения
Передаваемая сводка теперь содержит число проверенных, ожидающих и исключённых шагов.

## HYDRA · сравнение оценок
Desktop сравнивает два файла ручной оценки текущего сценария и показывает изменённые шаги. Несовпадающие сценарии отклоняются.

## Tactical AI · ссылки гипотез
Проверка и экспорт показывают число гипотез со ссылками на выбранные записи, без них и с неизвестными ID. Категории могут пересекаться. Ссылки не подтверждают истинность.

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
## BLACK OPS · отзыв участия в комнате

Интеграционный тест проверяет закрытие потока событий после удаления участника из операции, даже если его право Communicate остаётся активным. Проверка выполняется на изолированной базе в CI.
## BLACK OPS · ссылки на сообщения

Desktop поддерживает ссылки MESSAGE в отчётах. Сервер проверяет принадлежность операции и право Communicate при сохранении.
При чтении и сравнении версий со ссылками MESSAGE сервер дополнительно требует Communicate. Добавлены интеграционные проверки отзыва этого права.
## BLACK OPS · права на ссылки отчёта

Сервер проверяет отдельные права на материалы, задачи, матрицу, поверхность, сообщения и согласования при сохранении, чтении и сравнении версий.

## BLACK OPS · предел ссылок сохранённых версий

История и сравнение возвращают ошибку целостности при превышении лимита ссылок даже при совпадающем SHA-256.

## BLACK OPS · проверка сохранённых ссылок

Чтение и сравнение версий выполняют предварительную проверку формата. Некорректные ссылки возвращают ошибку 409.

## BLACK OPS · выбор ссылок

Desktop предлагает поиск по типу и ID доступных записей и копирование ссылки в формате отчёта. Показаны первые 100 совпадений.

## HYDRA · безопасный импорт

Добавлен потоковый импорт с ограничением размера и проверкой UTF-8.

## SPECTRE · просмотр хронологии

Добавлен локальный график первых 60 наблюдаемых минут с числом пакетов в подсказках.

## SPECTRE · навигация графика

Добавлены переходы между страницами графика с единым масштабом.

## SPECTRE · доступные подписи

Добавлены имена столбцов для средств доступности.

## Резервные копии · проверка расписания

Исправлен шаблон службы. Каталог архивов доступен только для чтения. На VPS изменения не устанавливались.

## Black Vault · проверка ключей

Добавлены проверки идентификаторов с пробелами, переводом строки и превышением длины.

## NEMESIS · отмена до чтения

Добавлена проверка отмены перед импортом и регрессионный тест позиции потока.

## HYDRA · однозначный формат

Добавлена проверка повторяющихся и неизвестных полей сценария.

## HYDRA · отмена до чтения

Добавлена проверка отмены до первого чтения и тест позиции потока.

## Arsenal · единый XML-парсер

Проверка XML использует ограничения основного обработчика. Добавлены тесты DTD.

## Arsenal · отзывчивость интерфейса

Предварительная проверка больше не выполняется синхронно в потоке интерфейса.

## Arsenal · переход к выполнению

Добавлен тест отмены при переходе к выполнению.

## Arsenal · освобождение JSON

Предварительная проверка освобождает JsonDocument после разбора.

## Web Lab · результаты занятия

Desktop показывает прогресс и число верных прогнозов. Повторный ответ обновляет результат, доступен сброс.

## Web Lab · навигация

Доступен переход к следующей комбинации сценария, варианта и режима.

## Web Lab · прогресс по сценариям

Desktop показывает число выполненных упражнений для каждого сценария. Проверяется завершение всей навигации.

## Web Lab · восстановление

Desktop сохраняет прогресс в локальную базу по явному действию. Импорт проверяет версию, варианты и дубликаты перед объединением.

## Web Lab · проверка формата

Восстановление отклоняет неполные и неоднозначные записи до изменения состояния.

## Web Lab · исправление ответов

Счётчики сценариев показывают верные ответы, доступен повтор ошибок.

## Operation Workflow · частичный цикл

Самая длинная цепочка рассчитывается среди упорядоченных задач даже при наличии отдельного цикла.

## Operation Workflow · неполный граф

Граф исключает цепочки с отсутствующими предпосылками и сохраняет независимые задачи.

## Публичное описание · Web Lab

Каталоги GitHub и исходники сайта отражают локальное сохранение и повтор ошибок. Полная веб-среда остаётся незавершённой.

## Release SBOM · регрессия

Проверяется привязка SHA-256, отклонение неверного пути и пустого инвентаря.

## Portable · целостность

Проверяются отсутствующие, лишние, дублирующиеся и изменённые файлы Desktop.

## Связанные пакеты · инвентарь

Локальная сборка Desktop включает SBOM. Проверка набора сравнивает его с сайтом и манифестом. Полный набор зависит от юридического допуска.

## Operation Center · список

Desktop фильтрует доступные операции по статусу. Переход к конкретной операции сбрасывает фильтр.

## Operation list refresh verification

Stale asynchronous operation loads no longer add rows after a newer filter selection. Desktop Smoke checks the generation guard. GitHub Quality 52612156932 and Portable x64 52612156942 passed for bbb08624e52b619026d98061422c437fe11f37d7. Production unchanged.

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

## Support localization and legal retention review

Desktop Support strings now use application resources. Accessibility and website regression checks follow the resource references. All local website checks passed, as did backup rotation, journal and Nginx retention tests. Quality 52679853820 and Portable x64 52679853892 passed for e736813151a03d0075669974ac5a436affc5c04a. Czech law and the 30-day target are recorded in bilingual drafts. Actual VPS retention and schedule installation remain unverified. Production unchanged.

## Named support resources

All 59 Desktop Support resources have descriptive keys. Resource references and uniqueness were checked. Website regressions, Quality 52681023124 and Portable x64 52681023084 passed for 19647730c7c7929118c53b9da1dcabcec9113729. Production unchanged.

## Profile editor localization

Profile editor labels, visibility settings and messages now use 28 named resources. Local website checks and resource reference validation passed. Quality 52682810336 and Portable x64 52682810803 passed for dc943a467ac07e744556b360c19ce4dbbc287849. Production unchanged.

## Profile image localization

Profile image actions and confirmations now use named resources. Resource references and website regressions passed. Quality 52684552885 and Portable x64 52684552966 passed for c8429ffa0a1a207dc07840fad51564199f8f5ef8. Production unchanged.

## Desktop resource reference validation

Smoke checks now validate literal resource lookups, conditional branches, navigation groups and unique resource names. Quality 52686890839 and Portable x64 52686891043 passed for 69258d1f5192f05d894be0de08d06393d00fa281. Local build was interrupted after a prolonged wait. Production unchanged.

## Report comparison response validation

Desktop rejects duplicate and unexpected comparison response fields, including version metadata. Regression checks cover these cases. Quality 52688674520 and Portable x64 52688674583 passed for 57f89ca7df90cb108f4decebb9abb4a741485d28. Production unchanged.

## Iterative JSON field validation

Duplicate field validation now walks nested JSON iteratively. Regression checks cover 2000 levels with and without duplicates. Quality 52690299780 and Portable x64 52690299816 passed for f69d0d3b86b85acdab275fcb77c39bce15c0fd99. Production unchanged.

## Task dependency operation scope

PostgreSQL composite foreign keys bind both tasks to the dependency operation. Integration checks reject direct cross-operation inserts in both directions. Existing invalid rows would require operator review before migration can validate. Quality 52696297397 and Portable x64 52696297381 passed for f2c1b82a1bdb17933d374c8298b5f7161b15102a. Production unchanged.

## BLACK OPS site manifest validation

The candidate verifier rejects unexpected root and file metadata fields. Local candidate packaging and negative tests passed. Quality 52699815500 and Portable x64 52699815468 passed for 4dde95a4df6d0c7922c09352230314cefac97b33. Production unchanged.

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

## ASTAT BLACK OPS — экспорт сравнения SPECTRE

Desktop экспортирует сравнение двух локальных захватов в JSON с SHA-256 обоих файлов, количествами протоколов и скоростями по наблюдаемому интервалу. Адреса и содержимое пакетов исключены. Совпадение фильтров и канального уровня проверяется до экспорта.

## ASTAT BLACK OPS — сравнение планов NEMESIS

Desktop сравнивает два проверенных локальных JSON-плана по полям вариантов, решению и повторной проверке. Варианты сопоставляются по позиции, поэтому перестановка отражается как изменение полей. Сравнение не изменяет текущий план.

## ASTAT BLACK OPS — отчёт передачи NEMESIS

Desktop показывает локальный Markdown-отчёт перед сохранением. Отчёт включает варианты, решение, повторную проверку и SHA-256 сериализованного плана. Действия не выполняются.

## ASTAT BLACK OPS — шаги экспорта Arsenal

JSON-экспорт цепочки Arsenal содержит идентификаторы шагов и длины входа и выхода каждого шага. Исходный ввод отдельно не включается.

## ASTAT BLACK OPS — Версия статуса операции

Смена статуса требует актуальную версию операции. Сервер проверяет её под блокировкой строки и возвращает конфликт при устаревшей версии. Добавлена проверка PostgreSQL.

Версия операции при редактировании и смене статуса строго увеличивается даже при одновременных запросах. Интеграционный тест проверяет продвижение версии.

## ASTAT BLACK OPS - Operation listing

Server supports paired timestamp and ID cursors for operations. Desktop loads up to 100 pages and detects duplicate IDs. Integration checks cover cursor boundaries and invalid cursors.

## ASTAT BLACK OPS - Desktop operation navigation

Desktop limits operation cards to ten per page. Status filters and page navigation reuse the loaded list. Opening a linked operation selects its page. Desktop build succeeded with four existing nullable warnings.

Редактор цепочек Arsenal поддерживает импорт и экспорт JSON-файлов с проверкой размера и структуры перед заменой шагов. Сборка Desktop прошла без предупреждений.

Arsenal показывает этапный прогресс зарегистрированных локальных операций. Во время выполнения с неизвестным объёмом индикатор остаётся неопределённым. Desktop собран без предупреждений.

HYDRA показывает интерактивный граф ручного сценария со стрелками, выбором шага и подсветкой соседних связей. Последующие проверки отображаются в деталях. Desktop собран без ошибок и предупреждений.

HYDRA review imports now enforce a byte limit and strict UTF-8, reject duplicate JSON fields and validate the scenario fingerprint before loading. Desktop uses the same bounded reader for comparisons. Desktop build succeeded. Smoke coverage includes malformed and oversized files.

HYDRA positions graph nodes by dependency depth. Independent steps share a row, and directed predecessors appear above successors. Core and Desktop builds succeeded. Smoke tests cover branching and independent steps.

NEMESIS records whether a manual review occurred before, at or after its scheduled deadline. The timing appears in the handoff and plan comparison. Core build succeeded. Full CI verification pending.

SPECTRE comparison now identifies each limitation, including truncated timelines, in the desktop view and JSON export. Core build succeeded. Regression coverage added.

Public site source now describes SPECTRE limitations, HYDRA dependency layout and review files, and NEMESIS review timing in Russian and English. Production unchanged.

Workflow task paging now rejects empty IDs before modifying the accumulated page and explicitly identifies capped results. Desktop marks capped task sections as incomplete. Core build succeeded. Added smoke tests.

Forensic timeline review identifies duplicate entries, conflicting descriptions and gaps of at least one hour. Gaps do not establish that no events occurred. Desktop offers a local review dialog. Core build succeeded. Smoke tests added.

Forensic timeline review can export aggregate findings and a SHA-256 of the serialized timeline. The export omits note contents and titles. Core build succeeded. Smoke tests cover the export.

Credential Security Lab exports manual storage-control self-assessments as JSON without passwords or hashes. Corrected the local length recommendation to match the 15-character threshold. Core build succeeded. Smoke tests added.

Credential Security Lab exports structural metadata findings without identifiers or salts. The export does not verify KDF security.

Report material review now processes each analyst section separately, so three full sections can be reviewed without exceeding the combined input limit. Regression coverage includes long sections.

Tactical review excerpts preserve Unicode scalar boundaries when shortening titles and source fields. Added regression coverage for supplementary characters.

Material review warnings now accept separate analyst sections, matching the report status check for long reports.

Forensic timeline CSV exports use explicitly marked escaped columns to preserve original text on reimport while protecting spreadsheet cells. Legacy CSV headers remain supported. Exports enforce the import byte limit.

TCP prefix analysis preserves buffered data when the same SYN is retransmitted. A new initial sequence still resets the stream.

BLACK OPS room streams recheck the session, operation membership and capability in one database query at each poll. Integration coverage expires a fixture session while the stream is open.

Защищённые запросы BLACK OPS удерживают блокировку действующей сессии до завершения ответа. Интеграционный тест проверяет порядок отзыва сессии и последующий отказ.

SPECTRE рассчитывает скорость по временным границам пакетов сводки после фильтрации. При отсутствии временных меток скорость не выводится. Добавлены проверки PCAP и PCAP-NG.

SPECTRE оценивает точные коды ответов DNS и HTTP. Экспорт различает число групп наблюдений и число пакетов в них. Проверены случаи совпадения имени домена с кодом ошибки.

Повторная сверка Digital Forensics отдельно показывает выбранные файлы, отсутствующие в отчёте. Такие файлы не читаются. Добавлена проверка недопустимых имён.

Повторная сверка Digital Forensics экспортирует неподписанные статусы с SHA-256 исходного отчёта. Происхождение отчёта остаётся непроверенным.

Отчёт повторной сверки содержит записанный и вычисленный SHA-256 и размер прочитанного файла, когда чтение успешно. Экспорт проверяет согласованность статуса и хешей.

Digital Forensics открывает отчёт повторной сверки со строгой проверкой структуры и позволяет сверить SHA-256 исходного отчёта. Совпадение хеша не подтверждает подлинность.

Проверка отчёта повторной сверки отклоняет статусы отсутствующего файла и ошибки чтения без записанного хеша, а также хеш для файла вне отчёта.

Black Vault возвращает сохранённую версию решения о хранении. Версия обновления строго возрастает при изменении решения. Добавлена проверка в интеграционный сценарий.

Desktop сообщает о конфликте версии плана хранения и предлагает заново открыть план для проверки актуального решения.

Списки Black Vault для пересмотра и материалов без плана отклоняют страницы с повторяющимися или пустыми ID и пустые страницы с признаком продолжения до отображения записей.

Сравнение экспортов цепочки хранения проверяет совпадение идентификаторов операций, если они присутствуют. Метаданные операции не входят в хеш события и не удостоверяются этой проверкой.

Desktop проверяет последовательность версий отчёта при загрузке истории, отклоняя пропуски, повторы и неверные страницы.

SHADOW проверяет идентификаторы наблюдений при загрузке истории для сверки и сравнения. Повторные и некорректные записи отклоняются до добавления страницы; DNS и CT имеют отдельные последовательности ID.

Desktop показывает оценку вывода ключей Black Vault с учётом текущих файлов и выбранной исторической сводки. Оценка не разрешает удаление ключа и требует независимой проверки восстановления.

История SHADOW поддерживает курсор времени, ID и типа. Проверка и сравнение в Desktop используют его, чтобы новые наблюдения не сдвигали следующие страницы.

## ASTAT BLACK OPS — страницы Vulnerability Hunter

Desktop позволяет просматривать следующие и предыдущие страницы совпадений NVD для точного CPE актива. Сервер проверяет границы индекса и доступ к активу при каждом запросе. Страницы отражают текущую выдачу NVD и могут меняться между запросами. Production не изменялся.

## ASTAT SPECTRE — повторные пакеты завершённого потока

Локальный анализ PCAP сохраняет ограниченный список завершённых TCP-префиксов, чтобы повторная передача не увеличивала число обнаруженных HTTP/DNS/TLS заголовков. Новый SYN с другой последовательностью начинает новый поток. После вытеснения из списка распознавание старого повтора не гарантируется.

## ASTAT SPECTRE — направление связей графа

Граф соединений Desktop показывает стрелки от источника к получателю. Геометрия учитывает границы узлов и не рисует стрелку для совпадающих или слишком близких узлов. Полное направление остаётся в текстовом списке и JSON. Добавлена проверка прямого, обратного и вырожденного ребра.

## ASTAT NEMESIS — пакет передачи

Desktop экспортирует локальный JSON-пакет с планом и отчётом. Проверка сверяет SHA-256 обоих документов и повторно формирует отчёт из плана. Авторство не удостоверяется, действия не выполняются. Добавлены проверки изменения и повторяющихся полей.

## ASTAT HYDRA — пакет защитного обсуждения

Desktop экспортирует сценарий, ручные отметки и сводку одним локальным пакетом. Проверка сверяет хеш, привязку отметок к сценарию и заново вычисляет сводку. Авторство не удостоверяется, импорт не меняет текущий сценарий.

## Black Vault — проверка набора копий

Desktop проверяет до 32 выбранных архивов с общим паролем, выявляет повторные ID и показывает результат каждого архива. Расшифрованные байты очищаются из памяти после проверки. Полнота набора и авторство не подтверждаются.

## Black Vault — отчёт проверки восстановления

Результаты проверки выбранных архивов можно экспортировать в JSON. Экспорт проверяет согласованность статусов и идентификаторов. Отчёт не удостоверяет авторство или полноту резервного набора.

## Black Vault — сравнение отчёта восстановления

Desktop сравнивает сохранённый отчёт с новой проверкой архивов по ID операции и материала, размеру и SHA-256. Учитываются только успешно проверенные копии. Авторство отчёта не удостоверяется.

## SHADOW — обработка ошибок DNS

Снимки сохраняются только для завершённых ответов NOERROR и NXDOMAIN. Ошибки и усечённые ответы не меняют историю. Проверки сервера прошли локально.

## SHADOW — целостность ответов DNS

Некорректные и слишком большие ответы отклоняются целиком. Регистр значений TXT сохраняется при сравнении. Серверные проверки прошли локально.

## SHADOW — проверка ответов CT

Сервер отклоняет повреждённые и неоднозначные ответы CT до сохранения. Имена ограничены запрошенным доменом. Локальные проверки прошли.

## SHADOW — серверное расписание DNS

Участник с UseTools может включить и остановить мониторинг точного домена из активной операции. Desktop запрашивает согласие на 24 часа. Сервер повторно проверяет роль, MFA, членство и область операции, сохраняет снимки и уведомляет об изменениях. Расписание ограничено 30 днями, минимальный интервал 15 минут. При ошибках применяется задержка, после повторных ошибок расписание останавливается. CT остаётся доступным в ручных сериях.

## ThreatFox — проверка ответа

Scoped-запрос принимает только корректный ответ с точным совпадением индикатора. Ошибочные и неоднозначные ответы отклоняются. Локальные серверные проверки прошли.

## URLhaus — проверка ответа

Scoped-запрос проверяет точное совпадение URL или SHA-256 в ответе. Ошибочные ответы отклоняются. Локальные серверные проверки прошли.

## VirusTotal — проверка числовых полей

Некорректные числовые поля игнорируются, повторяющиеся JSON-поля отклоняются. Локальные проверки прошли.

## SHADOW — серверное расписание CT

Отдельное согласие включает мониторинг CT для точного домена операции. Desktop позволяет остановить его. Сервер сохраняет проверенные снимки, аудит и уведомления об изменениях.

## SHADOW — состояние расписания

Список расписаний показывает последнее состояние и время проверки. Остановка, истечение срока и ошибки отражаются в состоянии сервера. Локальные сборки и серверные проверки прошли.

## HYDRA — раунды обсуждения

Desktop группирует ожидающие проверки и неподтверждённые контроли по глубине зависимостей графа. Завершённые и исключённые проверки не включаются. Desktop и серверные проверки собраны локально.

## CERBERUS — сравнение журналов

Desktop сравнивает количества событий двух локально импортированных журналов по категориям и показывает их SHA-256 и отметки завершения. Подлинность журналов не подтверждается. Сборка Desktop и локальные проверки прошли.

## Digital Forensics — настраиваемые интервалы

Порог пробела задаётся при проверке и экспорте отчёта. Значение по умолчанию 60 минут. Пробел не доказывает отсутствие активности.

## Digital Forensics — сравнение повторных сверок

Сравнение проверяет совпадение SHA-256 исходного отчёта и показывает изменения статуса, хеша и размера. Подлинность отчётов не подтверждается. Локальные проверки и сборка Desktop прошли.

## NEMESIS — актуальность проверки

Изменение результата или пояснения сбрасывает записанную проверку в форме. Desktop собран.

## SPECTRE — экспорт всплесков

Desktop позволяет настроить пороги и экспортировать результаты в JSON без адресов и содержимого пакетов. Сохранены пороги, хеш и ограничения. Локальные проверки прошли.

## Vulnerability Hunter — границы поиска

Поля производителя, продукта и версии не принимают встроенные подстановочные знаки и процентные коды. Серверные проверки прошли.

## BLACK OPS — ограничения аккаунта

После получения блокировки аккаунта проверяется актуальное состояние модерации. Добавлена проверка в интеграционный сценарий PostgreSQL. Локальные серверные проверки прошли.

## Ограничение запросов — проверка времени

Начало окна фиксируется отдельно от значения часов. Проверки нулевой отметки и границы окна прошли.

## Operation Report — скрытые символы

При отказе предварительной проверки Desktop показывает до 50 номеров строк со скрытыми символами. Серверные проверки и сборка Desktop прошли.

## Black Vault — проверка набора ключей

Для набора сводок показываются отсутствующие ключи и число ссылок на файлы. Ссылки могут повторяться между копиями. Расшифрование требует отдельной проверки. Локальные проверки и Desktop прошли.

## Tool Engine — длительность преобразований

Структурированный результат цепочки включает время каждого шага. Desktop показывает суммарное время. Локальные проверки прошли.

## Tool Engine — длительность операции

Локальные сеансы измеряют время операции с проверкой ввода. Цепочки показывают сумму времени шагов. Серверные проверки прошли.

## Arsenal — импорт результатов

Добавлен локальный просмотр JSON с ограничением размера, проверкой операций и шагов. Серверные проверки и сборка Desktop прошли. Архивы не подписаны.

## Portable Windows x64 — проверка c33189a

Собран отдельный архив AstatRadon-0.5.0-win-x64.zip на D:. Проверены структура, отсутствие закрытых файлов и целостность манифеста. SHA-256 06320F1257063EB73DD7A7A1E62166E47DC63D7A0E0FE9392E57FF5BF62D5394. Сборка не опубликована как production-релиз.

Импорт результатов Arsenal требует обязательные поля результата и каждого шага. Добавлены проверки восстановления цепочки и отказа при неполном файле. ServerChecks прошли.

Просмотр архива Arsenal показывает время и размеры каждого шага. Сборка Desktop прошла.

YARA перед запуском проверяется по закреплённому SHA-256 версии 4.6.0. Файл удерживается открытым на чтение до завершения процесса. Проверки штатного и изменённого файла прошли.

Portable x64 для 9313ff3 собран в D:\AstatRadon-Portable-audit-9313ff3\artifacts\portable-ci. Размер 191110276 байт, SHA-256 EAC555FC01D16EB86A074412ADB3AF3F6C747BCA75C6495FB195B8A6E6506970. Проверка структуры и закрытых файлов прошла. Production не изменён.

Проверка portable-архива требует встроенный YARA с закреплённым SHA-256 и файл лицензии. Тесты подмены и отсутствующей лицензии прошли. Упакованный launcher --inspect завершился с кодом 0.

YARA отклоняет ссылки в пути к файлу правил. Windows-проверки запускают встроенный сканер на синтетических файлах с совпадением и без него, проверяя хеши. ServerChecks прошли.

Пакетная сверка SHA-256 показывает число завершённых файлов и объём успешно проверенных данных. Ошибки учитываются в числе завершённых файлов. ServerChecks и Desktop собраны успешно.

Пакетная сверка показывает байты текущего файла отдельно от завершённых проверок. ServerChecks и Desktop прошли.

Пакетная сверка принимает JSON astatradon-reference-list-v1 с именами и SHA-256. Список ограничен 128 КиБ и 100 записями, дубликаты запрещены. Ручной ввод сохранён. Источник эталонов требует независимой проверки. ServerChecks и Desktop прошли.

Desktop позволяет сохранить вручную введённые эталоны пакетной проверки SHA-256 в JSON для повторного использования. Desktop собран успешно.

Экспорт эталонов SHA-256 проверяет имена, хеши и размер списка до сохранения. ServerChecks прошли.

Публичная проверка ASTAT SHADOW обновлена с учётом реализованного серверного мониторинга по согласию. Проверки исходников и браузера прошли на четырёх ширинах RU/EN.

GitHub Quality теперь запускает проверки публичных описаний BLACK OPS, Intelligence Transfer и CVE для RU/EN. Локальные проверки прошли.

Проверка BLACK OPS подтверждает отклонение небезопасных ссылок официальных контактов и запускается в Quality.

Для fa8879e GitHub Portable x64 и PostgreSQL integration завершились успешно. Локальная сборка решения была остановлена после длительного отсутствия вывода; отдельно восстановлен и успешно собран Startup. Windows Quality на момент проверки выполнялся.

Quality останавливается при ошибке любого из публичных тестов BLACK OPS, включая промежуточные проверки. Все четыре проверки прошли локально.
Добавлено локальное сравнение двух JSON-списков эталонов SHA-256. Интерфейс показывает добавленные, удалённые, изменённые и неизменённые записи. Проверки ServerChecks и сборка Desktop прошли. Происхождение эталонов автоматически не подтверждается.
Отчёт сравнения списков эталонов экспортируется в JSON с датой, изменениями и SHA-256 нормализованного содержимого каждого списка. Это не подтверждает происхождение исходных файлов. ServerChecks и Desktop собраны успешно.
Отчёт сравнения эталонов можно повторно сверить с двумя выбранными списками. Проверяются результаты и обе контрольные суммы содержимого. Подлинность и время создания отчёта не подтверждаются. ServerChecks и Desktop прошли сборку.
Portable x64 для 4cfc079 собран локально в artifacts/portable-ci. Проверка структуры, закрытых файлов и встроенного YARA прошла, запуск --inspect завершился с кодом 0. Размер ZIP 191121640 байт, SHA-256 6AB0CBC857CA4679746BE80C8EBB90C11B8EDB4A31DA0C711592FD223D1EC555. Production не изменён.

Публичная сводка BLACK OPS RU/EN уточнена с учётом комнат, зашифрованных вложений и локального YARA. Ограничения активных действий сохранены. Изменения сайта подготовлены в репозитории, production не развёртывался.
Шаблон межотдельской передачи требует независимого одобрения на этапах REVIEW, RESPONSE и REPORT. Зависимые задачи не начинают работу до одобрения. Добавлены проверки правил шаблона, ServerChecks прошли.
Интеграционный сценарий PostgreSQL проверяет сохранение трёх обязательных согласований межотдельской передачи, запрет отмены и завершение шагов с независимым участником. Синтаксис проверен локально. Полный запуск требует тестового PostgreSQL и выполняется в Quality.
Исправлена тёмная тема окна просмотра сохранённого результата и списка расписаний SHADOW. Локальная проверка исходников подтвердила оформление всех 125 диалогов и 239 полей. Полный smoke повторно проверяется в Quality.
Исправлено доступное имя списка расписаний SHADOW. Локальная проверка исходников подтвердила подсказки или доступные имена всех 236 переменных полей. Полный smoke ожидает повторного запуска в Quality.
API создания процесса возвращает признак независимой проверки каждого шага. Desktop проверяет обязательные согласования REVIEW, RESPONSE и REPORT в ответе сервера. Интеграционный тест проверяет эти признаки. Server и Desktop собраны успешно.
Desktop проверяет идентификаторы, последовательность зависимостей и признаки согласования в ответе создания межотдельского процесса. ServerChecks проверяет отклонение изменённой зависимости. Проверки и сборка Desktop прошли.
Проверка квитанции создания пользовательского процесса сверяет названия, описания, приоритеты, зависимости и обязательные согласования. Desktop обновляет список при расхождении. ServerChecks и сборка Desktop прошли.

Добавлены поля смещения времени и долей секунды JPEG EXIF. Core Release и отдельная проверка смещения времени прошли. Portable x64 для 53b208c собран в GitHub Actions. Локальная полная Smoke-сборка остановлена из-за длительной компиляции; результат Quality проверяется отдельно.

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

## Report comparison API

The comparison API now returns a verified line-ending-only change flag. Desktop validates the flag when present and accepts older responses. Server and core release builds passed.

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

Поиск пути Target Matrix исключает отклонённые сущности в обоих режимах. Добавлен тест фильтрации; Desktop Release собран.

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



## ASTAT BLACK OPS — принятие фактов связей

Сервер отклоняет принятие связи как факта без двух принятых узлов-фактов с источниками. Добавлен интеграционный сценарий отказа. Server Release собран.


## ASTAT BLACK OPS — строгий экспорт матрицы

Экспорт проверяет наличие источника у каждого принятого узла-факта. Исправлено оформление полей поиска. Desktop Release и локальные smoke-проверки прошли.
## ASTAT BLACK OPS — проверка материалов при закрытии

Сервер проверяет независимое принятие материалов, упомянутых в итоговом отчёте. Добавлен интеграционный сценарий отказа.
## ASTAT BLACK OPS — передача проверенных материалов

Сервер отклоняет передачу материала с отсутствующим или совпадающим с автором проверяющим. Добавлен интеграционный сценарий.
## ASTAT BLACK OPS — целостность материалов при закрытии

При закрытии операции сервер проверяет цепочку хранения каждого процитированного материала. Повреждённая или неполная цепочка блокирует закрытие. Добавлен интеграционный сценарий изменения события.
## ASTAT BLACK OPS — ссылки комнат

Сервер отклоняет ссылки сообщений на материалы, принятые их авторами. Добавлен интеграционный сценарий для старых записей.
## ASTAT BLACK OPS — страницы материалов комнаты

Выбор материалов для сообщения загружает до 5000 записей, проверяет повторные ID и показывает число принятых материалов. Desktop Release собран.

## ASTAT BLACK OPS — порядок страниц материалов

Экспорт отчёта и выбор материалов комнаты проверяют порядок времени и ID на границах страниц. Добавлены проверки нарушения порядка.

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

При потере ответа Desktop предлагает повторить запрос с тем же идентификатором. Сервер возвращает сохранённое подтверждение при совпадении автора и содержимого. При закрытии диалога следует проверить список задач перед новой попыткой.

## ASTAT BLACK OPS — ошибки ответа процесса

Desktop предлагает повтор при ошибках шлюза и повреждённом JSON. Целевой тест подтвердил сохранение идентификатора и тела запроса. Полный локальный набор проверок не завершил сборку в доступное время.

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

## Публичные заметки выпуска 0.5.0

CHANGELOG содержит обзор продукта. Подробная техническая история сохранена в DEVELOPMENT_GOAL. Регрессии сайта выполнены локально.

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

## Digital Forensics — проверка импортируемого текста

CSV и JSON отклоняют скрытое форматирование и опасные управляющие символы в исходных полях до нормализации названия. Добавлены проверки импорта.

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
