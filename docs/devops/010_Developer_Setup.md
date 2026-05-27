# Developer Setup

## 1. Ziel

Dieses Dokument beschreibt einen möglichen Start für die spätere Entwicklung.

## 2. Empfohlene Umgebung

- Windows 10/11,
- Visual Studio 2022,
- .NET 8 oder neuer,
- Git,
- SQLite Browser optional,
- Markdown-Editor optional.

## 3. Empfohlene Projektstruktur

```text
src/
  Sasd.FeedReader.App/
  Sasd.FeedReader.Application/
  Sasd.FeedReader.Domain/
  Sasd.FeedReader.Infrastructure/
  Sasd.FeedReader.Import/
  Sasd.FeedReader.Export/

tests/
  Sasd.FeedReader.Domain.Tests/
  Sasd.FeedReader.Application.Tests/
  Sasd.FeedReader.Infrastructure.Tests/
```

## 4. Erste technische Entscheidung

Für eine Windows-Desktop-App bieten sich an:

- WPF: moderner und flexibler für komplexere UI,
- WinForms: einfacher und schneller für klassische Business-Tools.

Da der Screenshot und das Zielprodukt mehrere Panels und ein modernes Layout zeigen, ist WPF langfristig wahrscheinlich besser geeignet.

## 5. Build-Kommandos

Später:

```bash
dotnet restore
dotnet build
dotnet test
```

## 6. Coding-Regeln

- kleine Klassen,
- klare Namen,
- XML-Kommentare bei öffentlichen Typen,
- Geschäftslogik nicht in UI,
- Datenverlust vermeiden,
- Tests zu Services und Repositories,
- keine sensiblen Notizen ins Log schreiben.
