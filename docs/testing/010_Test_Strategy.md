# Teststrategie

## 1. Ziel

Die Anwendung soll robust, nachvollziehbar und wartbar entwickelt werden. Tests sollen besonders Datenverlust, fehlerhafte Importe und defekte Notiz-/Archivfunktionen verhindern.

## 2. Testebenen

### 2.1 Unit Tests

Für:

- Domain-Entitäten,
- Services,
- Duplikaterkennung,
- Suchlogik,
- Tag-Zuordnung,
- Beobachtungszuordnung.

### 2.2 Integration Tests

Für:

- SQLite-Repositories,
- Feed-Import,
- Export,
- Migrationen.

### 2.3 UI-nahe Tests

Für V1 reicht zunächst manuelles Testprotokoll. Automatisierte UI-Tests können später folgen.

## 3. Kritische Testbereiche

### Feed Import

Testfälle:

- gültiger RSS-Feed,
- gültiger Atom-Feed,
- kaputter Feed,
- leere Feed-Antwort,
- doppelter Artikel,
- fehlendes Datum,
- Sonderzeichen.

### Archiv

Testfälle:

- Artikel archivieren,
- archivierten Artikel erneut importieren,
- archivierter Artikel bleibt erhalten,
- Archivfilter funktioniert.

### Notizen

Testfälle:

- Notiz anlegen,
- Notiz bearbeiten,
- Notiz löschen,
- Notiz suchen,
- Notiz bleibt nach Neustart erhalten.

### Beobachtungen

Testfälle:

- Beobachtung anlegen,
- Artikel zuordnen,
- Zuordnung entfernen,
- Beobachtung exportieren.

## 4. Manuelles Smoke-Test-Protokoll

Vor jedem Release:

1. Anwendung startet.
2. Feed kann hinzugefügt werden.
3. Feed kann aktualisiert werden.
4. Artikel erscheint.
5. Artikel kann gelesen werden.
6. Artikel kann archiviert werden.
7. Notiz kann gespeichert werden.
8. Suche findet Artikel und Notiz.
9. Beobachtung kann erstellt werden.
10. Export funktioniert.
11. Anwendung neu starten.
12. Daten sind noch vorhanden.
