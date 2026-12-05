# Campus Events Management System (CEMS)
ASP.NET Core MVC / Razor, .NET 10, EF Core SQL Server, Identity and xUnit.

## Local setup
Install .NET 10 SDK, SQL Server LocalDB and matching EF CLI. Start MSSQLLocalDB. From solution root:
```powershell
dotnet restore
dotnet user-secrets init --project src/CampusEvents
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=(localdb)\MSSQLLocalDB;Database=CampusEventsDb;Trusted_Connection=True" --project src/CampusEvents
dotnet ef database update --project src/CampusEvents
dotnet test -c Release
dotnet run --project src/CampusEvents
```
Configure Development seed account credentials privately using the existing Lesson 04 settings. Never commit passwords or production connection strings. Use HTTPS with trusted development certificate when appropriate.

Public catalog supports search, categories and pagination. Authenticated participants register and cancel; organizers manage owned events; administrators manage categories, organizer access and event oversight. Tests use isolated real SQL Server databases.

## Release
`dotnet publish src/CampusEvents -c Release -o publish` after successful tests. GitHub Actions produces a tested ZIP and SHA-256. Deployment and production policy approval remain pending.

- [Traceability](docs/Project1-Traceability.md)
- [Production readiness](docs/Production-Readiness.md)
- [Deployment SOP](docs/Operations-SOP.md)
- [Recovery and incident response](docs/Recovery-and-Incident-Response.md)
