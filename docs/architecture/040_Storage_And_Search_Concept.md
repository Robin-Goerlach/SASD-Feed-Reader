# Speicher- und Suchkonzept

## 1. Ziel

Der SASD Feed Reader benötigt eine zuverlässige lokale Speicherung für Feeds, Artikel, Notizen, Tags, Beobachtungen und Quellenprofile.

## 2. Empfehlung für V1

SQLite wird empfohlen.

Gründe:

- lokal,
- zuverlässig,
- keine Serverinstallation,
- gut testbar,
- relationale Daten passen gut zum Modell,
- Volltextsuche über FTS möglich.

## 3. Warum nicht nur JSON?

JSON ist für sehr frühe Prototypen möglich, wird aber schnell unpraktisch bei vielen Artikeln, Suche, Beziehungen zwischen Artikeln/Tags/Beobachtungen, Duplikaterkennung, Migrationen und Datenintegrität.

## 4. Tabellenentwurf grob

Empfohlene Tabellen:

- feed_sources
- feed_items
- feed_item_notes
- tags
- feed_item_tags
- observations
- feed_item_observations
- source_trust_profiles
- evidence_markers
- settings

## 5. Duplikaterkennung

Duplikate sollen über mehrere Kriterien erkannt werden:

- kanonische URL,
- FeedSourceId + ExternalId,
- ContentHash,
- Title + PublishedAt als Fallback.

## 6. Volltextsuche

V1:

- einfache LIKE-Suche über Titel, Summary, Content und Notizen.

Später:

- SQLite FTS5,
- Ranking,
- Filterkombinationen,
- gespeicherte Suchen.

## 7. Backup

Backups sollten mindestens enthalten:

- SQLite-Datenbank,
- Anhänge,
- Exportdateien,
- Konfiguration.

## 8. Datenverlust vermeiden

Wichtige Regeln:

- archivierte Artikel nicht automatisch löschen,
- Notizen nie still überschreiben,
- Löschaktionen bestätigen,
- Backups vor größeren Migrationen empfehlen.
