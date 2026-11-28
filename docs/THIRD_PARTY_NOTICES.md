# Dependency license inventory

Inventory from the restored NuGet package metadata, 2026-10-31. Preserve the notices and license files supplied with redistributed binaries. This summary is not a replacement for the complete dependency notices.

| Direct dependency | Version | Package metadata |
|---|---|---|
| CommunityToolkit.Mvvm | 8.4.2 | MIT |
| MailKit | 4.18.2 | MIT |
| Microsoft.AspNetCore.Identity.EntityFrameworkCore | 10.0.14 | MIT |
| Microsoft.Data.Sqlite | 10.0.14 | MIT |
| Microsoft.EntityFrameworkCore.Design / Sqlite | 10.0.14 | MIT |
| Microsoft.Extensions.DependencyInjection / Http / Logging | 10.0.14 | MIT |
| System.Security.Cryptography.ProtectedData | 10.0.14 | MIT |
| Npgsql.EntityFrameworkCore.PostgreSQL | 10.0.3 | PostgreSQL license |
| Microsoft.WindowsAppSDK | 2.6.4 | License file supplied by package: license.txt |
| Microsoft.Windows.SDK.BuildTools | 10.0.28000.2957 | Microsoft SDK terms supplied with package; build dependency |
| Microsoft.AspNetCore.Mvc.Testing | 10.0.14 | MIT; tests only |
| Microsoft.NET.Test.Sdk | 18.11.0 | MIT; tests only |
| xunit / xunit.runner.visualstudio | 2.9.3 / 4.0.1 | Apache-2.0; tests only |

Full restored dependency graph is recorded in each project's `obj/project.assets.json` after restore. Run `dotnet list PROJECT package --include-transitive` and collect licenses of transitive runtime/native packages before public distribution. The self-contained portable includes .NET and Windows App SDK components. Their distribution terms and notices also apply.

No third-party visual assets are used. The AR SVG and generated PNG/ICO are original project assets.
