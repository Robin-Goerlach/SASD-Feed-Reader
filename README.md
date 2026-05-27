# SASD Feed Reader — Milestone 1

Milestone 1 creates the first technical shell for the **SASD Feed Reader**.

The goal is not to implement a full RSS reader yet. The goal is a clean, understandable, startable WPF/.NET foundation that already shows the planned product shape:

- navigation sidebar,
- article list,
- reading panel,
- research panel,
- demo feed sources,
- demo articles,
- demo research notes,
- basic logging,
- layered project structure,
- XML documentation comments,
- first unit tests.

## Repository Structure

```text
src/
  Sasd.FeedReader.App/              WPF desktop application
  Sasd.FeedReader.Application/      application services and use-case boundaries
  Sasd.FeedReader.Domain/           domain entities and enums
  Sasd.FeedReader.Infrastructure/   demo data and technical services

tests/
  Sasd.FeedReader.Domain.Tests/
  Sasd.FeedReader.Application.Tests/
```

## Build

On Windows with .NET 8 SDK:

```powershell
dotnet restore
dotnet build
dotnet test
```

## Run

```powershell
dotnet run --project .\src\Sasd.FeedReader.App\Sasd.FeedReader.App.csproj
```

## Important Note

The WPF app targets `net8.0-windows`, so it must be built and run on Windows.

## What Milestone 1 intentionally does not include

- real RSS/Atom import,
- SQLite persistence,
- real article editing,
- real note editing,
- real source trust editing,
- AI features.

Those features belong to later milestones.

## Suggested Next Step

Milestone 2 should add persistence foundation:

- SQLite,
- repository interfaces,
- migrations,
- settings storage,
- persistence tests.
