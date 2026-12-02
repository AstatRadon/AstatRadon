# AstatRadon Website

Статический сайт AstatRadon: главная страница, публичные профили, Academy и CTF, Rank, Achievements, Forum, инструменты, Support, Releases, Roadmap, System Status и Control Center.

HTML/CSS/JavaScript и данные страниц находятся в этом каталоге. `Build-SiteReleaseCandidate.ps1` копирует этот источник в отдельного кандидата, подставляет версию только в его `index.html` и создаёт манифест с чанками релизного архива; исходные страницы не изменяются. Кандидат публикуется отдельно от исходников.

Сайт использует существующий HTTPS backend и общую PostgreSQL базу аккаунтов. Секреты SMTP и сервера в исходники не включаются.
