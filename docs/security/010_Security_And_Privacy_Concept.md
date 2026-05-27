# Sicherheits- und Datenschutzkonzept

## 1. Grundsatz

Der SASD Feed Reader soll local-first sein. Feeds, Notizen, Beobachtungen und Quellenbewertungen bleiben lokal, solange der Nutzer nicht bewusst Export oder Synchronisation nutzt.

## 2. Schützenswerte Daten

Auch ein Feed Reader kann sensible Daten enthalten:

- private Notizen,
- berufliche Recherchen,
- Projektbezüge,
- Kundenbezug,
- politische oder gesundheitliche Themen,
- Sicherheitsanalysen,
- interne Einschätzungen.

## 3. Datenschutzprinzipien

- keine Telemetrie in V1,
- keine Cloud-Pflicht,
- keine automatische externe Analyse,
- klare Exportfunktionen,
- lokale Backups,
- später optionale Verschlüsselung.

## 4. Logging

Logs dürfen enthalten:

- Start/Stop,
- technische Fehler,
- Importstatus,
- Feed-IDs oder Quellnamen nach Abwägung.

Logs dürfen nicht enthalten:

- private Notiztexte,
- vollständige gespeicherte Artikelinhalte,
- vertrauliche Projektkommentare,
- Zugangsdaten,
- Tokens.

## 5. Feed-Import-Risiken

Risiken:

- bösartiges HTML,
- Tracking-Pixel,
- externe Bilder,
- JavaScript,
- manipulierte XML-Daten,
- sehr große Feeds zur Ressourcenerschöpfung.

Gegenmaßnahmen:

- HTML sanitizen,
- Scripts entfernen,
- externe Ressourcen optional blockieren,
- Größenlimits,
- Timeouts,
- sichere Parser verwenden.

## 6. KI-Funktionen

Spätere KI-Funktionen müssen optional sein.

Vor jeder externen KI-Verarbeitung muss klar sein:

- welche Daten übertragen werden,
- wohin sie übertragen werden,
- ob Notizen betroffen sind,
- wie der Nutzer zustimmt.

Für SASD passt langfristig besonders lokale oder selbst gehostete KI.
