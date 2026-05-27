# Release- und Versionierungskonzept

## 1. Ziel

Das Projekt soll nachvollziehbar versioniert werden, damit Dokumentation, Code und Releases zusammenpassen.

## 2. Versionierung

Empfohlen:

- `0.1.0` technische Shell,
- `0.2.0` Feed-Verwaltung,
- `0.3.0` Feed-Import,
- `0.4.0` Lesen und Artikelstatus,
- `0.5.0` Archiv und Notizen,
- `0.6.0` Beobachtungen und Tags,
- `0.7.0` Quellenprofile,
- `0.8.0` Suche und Export,
- `1.0.0` erste stabile lokale Version.

## 3. Release-Kriterien

Ein Release sollte nur erstellt werden, wenn:

- `dotnet build` erfolgreich ist,
- `dotnet test` erfolgreich ist,
- Smoke-Test durchgeführt wurde,
- README aktuell ist,
- bekannte Einschränkungen dokumentiert sind.

## 4. Changelog

Eine Datei `CHANGELOG.md` sollte später gepflegt werden.

## 5. Datenmigration

Vor Releases mit Datenbankänderungen:

- Migration testen,
- Backup empfehlen,
- Testdatenbank migrieren,
- Rollback-Hinweise dokumentieren.
