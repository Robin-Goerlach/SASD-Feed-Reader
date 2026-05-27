# Import- und Feed-Parsing-Konzept

## 1. Ziel

Das System soll RSS- und Atom-Feeds zuverlässig abrufen, parsen, normalisieren und lokal speichern.

## 2. Unterstützte Formate

V1 sollte unterstützen:

- RSS 2.0,
- Atom,
- gängige Datumsformate,
- CDATA-Inhalte,
- einfache HTML-Inhalte.

Später:

- JSON Feed,
- Podcast-Metadaten,
- Media-Anhänge,
- Authentifizierung für private Feeds.

## 3. Importprozess

1. FeedSource auswählen.
2. HTTP GET ausführen.
3. Statuscode prüfen.
4. Feed-Format erkennen.
5. Einträge normalisieren.
6. Duplikate erkennen.
7. neue Artikel speichern.
8. Importprotokoll aktualisieren.

## 4. Fehlerfälle

Das System muss umgehen können mit:

- ungültigen URLs,
- nicht erreichbaren Servern,
- Timeouts,
- kaputtem XML,
- Zeichensatzproblemen,
- doppelten Artikeln,
- fehlenden Veröffentlichungsdaten,
- sehr großen Feeds.

## 5. Sicherheit beim Import

Zu beachten:

- keine Ausführung von HTML/JavaScript,
- HTML sanitizen,
- externe Ressourcen kontrolliert anzeigen,
- Timeouts setzen,
- keine sensiblen Daten in Logs,
- User-Agent definieren.

## 6. Importfrequenz

V1:

- manuelle Aktualisierung,
- optional automatischer Abruf beim Start.

Später:

- konfigurierbare Intervalle,
- Feed-spezifische Intervalle,
- Hintergrundabruf,
- Fehler-Backoff.
