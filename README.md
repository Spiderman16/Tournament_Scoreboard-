# Tournament Scoreboard

A layered MVC web app to manage tournaments, seed single-elimination brackets, run live matches, and show a display mode.

## Prereqs
- .NET 8 SDK

## One-time setup
```bash
dotnet new sln -n TournamentScoreboard
dotnet new classlib -n Core -o src/Core
dotnet new classlib -n Infra -o src/Infra
dotnet new mvc -n Web -o src/Web
dotnet new xunit -n UnitTests -o tests/UnitTests
dotnet new mstest -n UiTests -o tests/UiTests

dotnet sln add src/Core/Core.csproj
dotnet sln add src/Infra/Infra.csproj
dotnet sln add src/Web/Web.csproj
dotnet sln add tests/UnitTests/UnitTests.csproj
dotnet sln add tests/UiTests/UiTests.csproj

dotnet add src/Infra/Infra.csproj reference src/Core/Core.csproj
dotnet add src/Web/Web.csproj reference src/Core/Core.csproj
dotnet add src/Web/Web.csproj reference src/Infra/Infra.csproj

dotnet add src/Infra/Infra.csproj package Microsoft.EntityFrameworkCore.Sqlite
dotnet add src/Infra/Infra.csproj package Microsoft.EntityFrameworkCore.Design
dotnet add src/Web/Web.csproj package Microsoft.EntityFrameworkCore.Sqlite
dotnet add src/Web/Web.csproj package Microsoft.AspNetCore.SignalR.Client
```

## Run (SQLite file gets created automatically)
```bash
dotnet build
dotnet run --project src/Web/Web.csproj
```

Visit: http://localhost:5000 (or the URL from the console)
