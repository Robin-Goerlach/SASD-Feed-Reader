# Modularchitektur

## 1. Überblick

Die Anwendung soll modular aufgebaut sein, damit Feed-Verwaltung, Archiv, Notizen, Beobachtungen, Suche und Export unabhängig weiterentwickelt werden können.

## 2. Schichten

### 2.1 UI/App

Aufgaben:

- Fenster,
- Dialoge,
- Navigation,
- Eingabevalidierung auf UI-Ebene,
- Darstellung von Status und Fehlern.

Keine Geschäftslogik.

### 2.2 Application Layer

Aufgaben:

- Use Cases koordinieren,
- Services bereitstellen,
- Validierung fachlicher Regeln,
- Transaktionen koordinieren.

### 2.3 Domain Layer

Aufgaben:

- zentrale Entitäten,
- Wertobjekte,
- Domänenregeln,
- fachliche Invarianten.

### 2.4 Infrastructure Layer

Aufgaben:

- Datenbankzugriff,
- Dateisystem,
- HTTP-Client,
- Feed-Parser,
- Logging,
- Konfiguration.

## 3. Module

- FeedSourceModule
- FeedImportModule
- ArticleModule
- NotesModule
- TagModule
- ObservationModule
- SourceTrustModule
- SearchModule
- ExportModule

## 4. Datenfluss beim Feed-Import

1. FeedSource wird geladen.
2. HTTP-Client ruft Feed ab.
3. Feed-Parser erzeugt Rohartikel.
4. Duplikaterkennung prüft URL und Hash.
5. Neue FeedItems werden gespeichert.
6. Importstatus wird aktualisiert.
7. UI erhält aktualisierte Liste.

## 5. Datenfluss beim Speichern eines Artikels

1. Nutzer wählt „Archivieren“.
2. Application Service prüft Artikel.
3. Artikel wird als archiviert markiert.
4. Optional wird eine erste Notiz angelegt.
5. UI zeigt Archivstatus an.

## 6. Erweiterbarkeit

Spätere KI- oder Analysefunktionen sollen eigene Module erhalten und nicht direkt in FeedImport oder UI eingebaut werden.
