# AstatRadon Desktop

Рабочее пространство для Windows x64 на WinUI 3 и .NET 10. В составе проекта — локальные инструменты, заметки SQLite, полноэкранная заставка, сервер аккаунтов PostgreSQL и подтверждение электронной почты через SMTP.

## Сборка

Выполняйте команды из корня репозитория с установленным .NET SDK 10.

```powershell
dotnet build AstatRadon.sln -c Release
dotnet run --project tests/AstatRadon.Smoke -c Release
dotnet run --project tests/AstatRadon.ServerChecks -c Release
```

Клиент версии 0.1.5 использует исходную portable-поставку WinUI. В recovery/Desktop находится выгрузка C# для исследования. Редактируемый XAML окна пока не восстановлен. Скомпилированные ресурсы окна и приложения находятся в Assets.

## Подготовка клиента и загрузчика

Распакуйте AstatRadon-portable-x64.zip в original/portable. В этой папке должен находиться AstatRadon.Desktop.exe. SHA-256 архива — 7387D9CC4FF39BC026045DDD71141FC386418F74CE19F3DE8DFD1EA6B589CAD3.

```powershell
New-Item -ItemType Directory -Force artifacts/owner-profile | Out-Null
Copy-Item original/portable artifacts/owner-profile/desktop -Recurse
dotnet run --file scripts/Add-ProfileId.cs -- original/portable/AstatRadon.Desktop.dll artifacts/owner-profile/desktop/AstatRadon.Desktop.dll
dotnet publish src/AstatRadon.Server -c Release -o artifacts/owner-profile/server -p:UseAppHost=false
./scripts/Build-Startup.ps1
./scripts/Install-StartupShortcut.ps1
```

## Сервер аккаунтов

Нужны PostgreSQL 18, HTTPS и доступ к SMTP. Перед миграцией задайте на сервере ConnectionStrings__Accounts. Для отправки писем задайте PublicOrigin, Smtp__Host, Smtp__Port, Smtp__From, Smtp__Username и Smtp__Password через локальные секреты или переменные окружения.

```powershell
dotnet run --project src/AstatRadon.Server -- --migrate
dotnet run --project src/AstatRadon.Server
```

Для локального Gmail-лаунчера требуется подготовленный экземпляр PostgreSQL в .tools/services, доступный на 127.0.0.1:55432, и учётные данные текущего пользователя Windows в local-pg.xml. База приложения — astatradon_accounts. Первый запуск предлагает ввести почту и пароль приложения Google. Пользовательские БД, пароли и конфигурация конкретного компьютера в поставку не входят.

[Контракт HTTP-клиента](docs/ACCOUNT_API.md) · [Компоненты и лицензии](docs/THIRD_PARTY_NOTICES.md)

