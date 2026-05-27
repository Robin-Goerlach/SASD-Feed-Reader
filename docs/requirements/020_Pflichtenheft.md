# Pflichtenheft — SASD Feed Reader

## 1. Technische Zielsetzung

Der SASD Feed Reader soll als lokale Desktop-Anwendung mit klarer Schichtenarchitektur entwickelt werden. Feed-Daten, gespeicherte Artikel, Notizen und Beobachtungen sollen dauerhaft lokal gespeichert werden.

## 2. Architektur

Vorgeschlagene Schichten:

- UI/App
- Application Services
- Domain Model
- Infrastructure
- Feed Import
- Export
- Tests

## 3. Zentrale Domänenobjekte

- FeedSource
- FeedItem
- FeedItemNote
- Tag
- Observation
- SourceTrustProfile
- EvidenceMarker

## 4. Feed Import

Das System soll RSS/Atom-Feeds abrufen, parsen und neue Artikel speichern. Duplikate sollen über URL und ContentHash erkannt werden.

## 5. Artikelverwaltung

Artikel sollen angezeigt, gelesen, markiert, archiviert und gefiltert werden können.

## 6. Notizfunktion

Zu gespeicherten Artikeln sollen Notizen erstellt und bearbeitet werden können. Notizen sollen Zeitstempel enthalten und später durch Versionierung erweitert werden können.

## 7. Research-Funktionen

Das System soll Beobachtungslisten unterstützen. Artikel können einer Beobachtung zugeordnet werden. Dadurch entsteht ein langfristiges Research-Archiv.

## 8. Quellenbewertung

Für Feed-Quellen sollen Vertrauens- und Qualitätsprofile angelegt werden können. Diese Bewertungen sind zunächst manuell.

## 9. Suche

Die Suche soll mindestens Titel, Inhalt, Quelle, Tags und Notizen durchsuchen.

## 10. Export

Für V1 soll Markdown-Export vorbereitet werden. Später sind PDF, HTML und Research-Dossiers denkbar.

## 11. Speicherung

Für V1 wird SQLite empfohlen. Alternativ kann eine sehr frühe technische Shell mit JSON beginnen, sollte aber schnell auf SQLite wechseln, da Feed- und Notizdaten relational sind.

## 12. Sicherheit und Datenschutz

- lokale Speicherung,
- keine Cloud-Pflicht,
- keine Telemetrie,
- keine Notizinhalte in Logs,
- Backups vorbereiten,
- spätere Verschlüsselung prüfen.

## 13. Tests

Mindestens zu testen:

- FeedSource-Verwaltung,
- FeedItem-Duplikaterkennung,
- Notizen,
- Tags,
- Beobachtungen,
- Suche,
- Export,
- Repository-Persistenz.

## 14. UX-Anforderungen

Die UI soll professionell und ruhig wirken. Research-Funktionen sollen sichtbar sein, aber den Lesefluss nicht stören.

## 15. Erweiterbarkeit

Die Architektur soll spätere Funktionen ermöglichen:

- KI-Zusammenfassungen,
- semantische Suche,
- Trendanalyse,
- Evidence Matrix,
- Wissensgraph.
