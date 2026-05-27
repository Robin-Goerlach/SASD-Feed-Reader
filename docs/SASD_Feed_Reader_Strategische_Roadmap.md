
# SASD Feed Reader
# Strategische Produkt- und Entwicklungsroadmap
# Version 0.1

## Ziel dieses Dokuments

Dieses Dokument beschreibt eine realistische und kritisch überprüfte Roadmap für den SASD Feed Reader.

Die Roadmap soll helfen:

- Scope Creep zu vermeiden,
- Risiken früh zu erkennen,
- Architektur sauber wachsen zu lassen,
- das Science-Profil des Produkts sinnvoll aufzubauen,
- kleine, stabile und präsentierbare Releases zu erzeugen,
- und keine wichtigen Fundament-Schritte zu vergessen.

---

# 1. Kritische Gesamtbewertung des Projekts

## 1.1 Was das Projekt NICHT werden darf

Das Projekt darf nicht:
- ein überladener RSS-Monolith,
- ein halb fertiger KI-Spielplatz,
- ein Social-Media-Klon,
- oder ein unübersichtliches „Alleskönner-Tool“

werden.

Das größte Risiko besteht darin, zu früh:
- KI,
- Wissensgraphen,
- semantische Suche,
- Cloud-Sync,
- Teamfunktionen,
- Trendanalysen,
- oder komplexe Analytics

einzubauen.

Das würde:
- die Architektur destabilisieren,
- die UI überladen,
- die Wartbarkeit verschlechtern,
- und den Fokus zerstören.

---

## 1.2 Was das Projekt stattdessen werden soll

Das Produkt soll schrittweise wachsen:

```text
RSS Reader
→ Archivsystem
→ Research Reader
→ Knowledge Workbench
→ Intelligence System
```

Wichtig:
Jede Phase muss:
- eigenständig sinnvoll,
- stabil,
- testbar,
- dokumentierbar,
- und präsentierbar

sein.

---

# 2. Strategische Produktphasen

# Phase A — Fundament

Ziel:
- stabile technische Basis,
- gute Architektur,
- klare UI-Grundstruktur,
- robuste lokale Speicherung.

Dauer:
- relativ kurz,
- aber extrem wichtig.

Fehler in dieser Phase würden später teuer.

---

## V0.1 — Technical Shell

### Ziel

Erstellung einer robusten Desktop-Anwendungshülle.

### Enthalten

- WPF-Projektstruktur
- Solution-Struktur
- Logging
- MainWindow
- Navigation
- Panels/Layout
- Theme-Grundlage
- Dummy-Daten
- Startbare Anwendung
- Grundlegende Konfiguration
- Basis-Fehlerbehandlung
- Testprojekte

### Noch NICHT enthalten

- echte Feed-Imports
- SQLite
- echte Suche
- KI
- Beobachtungen
- Archivierung

### Kritische Architekturentscheidungen

Jetzt festlegen:

- WPF statt WinForms
- SQLite geplant
- Local-first
- Clean/Layered Architecture
- FeedItems langfristig als Wissensobjekte

### Risiken

Zu große Versuchung:
- sofort echte Features einzubauen.

### Erfolgskriterium

Eine stabile Anwendung startet sauber und zeigt das geplante Grundlayout.

---

## V0.2 — Persistence Foundation

### Ziel

Robuste lokale Speicherung.

### Enthalten

- SQLite
- Repository-Layer
- Konfiguration
- erste Migrationen
- lokale Settings
- einfache Persistenztests
- App-Zustand speichern

### Noch NICHT enthalten

- echter Feed-Import
- Archivierung
- Notizen

### Kritische Punkte

Jetzt:
- Datenmodell stabilisieren,
- Migrationen vorbereiten,
- Datenverlust verhindern.

### Risiken

Wenn SQLite zu spät integriert wird:
- entsteht technische Schuld.

### Erfolgskriterium

Daten bleiben nach Neustart erhalten.

---

## V0.3 — Feed Source Management

### Ziel

Feeds sauber verwalten.

### Enthalten

- Feed hinzufügen
- Feed bearbeiten
- Feed deaktivieren
- Kategorien
- Validierung
- Testfeeds
- Fehlerdialoge

### Noch NICHT enthalten

- komplexe Importlogik
- Archivierung
- Science-Features

### Kritischer Punkt

Nicht zu früh „intelligent“ werden.

### Erfolgskriterium

Feedquellen können robust verwaltet werden.

---

## V0.4 — Feed Import Engine

### Ziel

RSS/Atom zuverlässig importieren.

### Enthalten

- HTTP-Client
- RSS/Atom Parser
- Importstatus
- Fehlerbehandlung
- Duplikaterkennung
- Importprotokoll
- Feed-Refresh

### Kritische Punkte

Hier entstehen:
- viele Edge Cases,
- Stabilitätsprobleme,
- Parserfehler.

### Risiken

Zu aggressive Features:
- HTML Rendering,
- externe Inhalte,
- Multimedia.

### Erfolgskriterium

Feeds importieren zuverlässig und reproduzierbar.

---

# Phase B — Reader Experience

Jetzt wird das Produkt erstmals praktisch nutzbar.

---

## V0.5 — Reading Experience

### Ziel

Angenehme tägliche Nutzung.

### Enthalten

- Artikelliste
- Detailansicht
- gelesen/ungelesen
- markieren
- Browser öffnen
- Tastenkürzel
- bessere Navigation

### Kritischer Punkt

Die UI darf nicht überladen wirken.

### Erfolgskriterium

Die Anwendung eignet sich erstmals als echter Reader.

---

## V0.6 — Archive & Notes

### Ziel

Transformation vom Reader zum Wissenssystem.

### Enthalten

- Artikel archivieren
- Notizen
- Notizbearbeitung
- Markdown-Unterstützung
- Archivansicht
- einfache Volltextsuche
- Tagging

### Warum das extrem wichtig ist

Hier beginnt:
- der echte SASD-Mehrwert,
- das Science-Profil,
- die Knowledge-Workbench-Idee.

### Kritischer Punkt

Notizen dürfen nicht „Nebenfunktion“ wirken.

### Erfolgskriterium

Benutzer beginnen echtes Wissen aufzubauen.

---

# Phase C — Research System

Jetzt wird das Produkt deutlich einzigartiger.

---

## V0.7 — Observation System

### Ziel

Langfristige Themenbeobachtung.

### Enthalten

- Beobachtungen
- Artikelzuordnung
- Beobachtungsansicht
- Verlauf
- Prioritäten
- Beobachtungsnotizen

### Beispiele

- Linux Security
- PostgreSQL
- KI-Agenten
- Open Source Alternativen
- Klimaforschung

### Kritischer Punkt

Beobachtungen müssen leicht nutzbar bleiben.

### Erfolgskriterium

Das Produkt wird erstmals ein echtes Research-Tool.

---

## V0.8 — Source Trust & Evidence

### Ziel

Quellenkritik und Evidenzsystem.

### Enthalten

- Quellenprofile
- Trust-Level
- Evidenztypen
- Relevanz
- Primär-/Sekundärquelle

### Kritischer Punkt

Nicht akademisch kompliziert werden.

### Risiken

Zu viele Kategorien.

### Erfolgskriterium

Quellenqualität wird sichtbar und hilfreich.

---

# Phase D — Knowledge Workbench

Jetzt entsteht das eigentliche SASD-Profil.

---

## V0.9 — Search & Research Workflows

### Ziel

Gespeichertes Wissen nutzbar machen.

### Enthalten

- Volltextsuche
- kombinierte Filter
- gespeicherte Suchen
- schnelle Navigation
- bessere Research-Ansichten

### Kritischer Punkt

Performance.

### Erfolgskriterium

Der Nutzer findet Wissen zuverlässig wieder.

---

## V1.0 — Stable Research Reader

### Ziel

Erste stabile Version.

### Enthalten

- stabile Architektur
- robuste Speicherung
- Reader
- Archiv
- Notizen
- Beobachtungen
- Quellenprofile
- Export
- Suche

### Noch NICHT enthalten

- KI
- Wissensgraph
- Team-Sync
- semantische Suche

### Warum das wichtig ist

V1.0 muss:
- klein genug,
- aber professionell genug

sein.

### Erfolgskriterium

Daily Driver für technische Wissensarbeit.

---

# Phase E — Advanced Intelligence

Erst jetzt werden komplexe Funktionen sinnvoll.

---

## V1.1 — Trend Analysis

### Enthalten

- Themenanstiege
- Zeitachsen
- Häufigkeiten
- Trendkarten

### Risiko

Zu frühe Analytics hätten vorher nur Komplexität erzeugt.

---

## V1.2 — Knowledge Graph

### Enthalten

- Themenbeziehungen
- Quellencluster
- Beobachtungsverbindungen

### Risiko

Sehr komplexe UX.

---

## V1.3 — Optional AI Features

### Enthalten

- lokale KI-Zusammenfassungen
- semantische Suche
- Clustering
- Zusammenfassungen
- intelligente Vorschläge

### Kritische Regel

Optional.
Transparent.
Keine Zwangs-Cloud.

### Warum erst jetzt

Vorher fehlt:
- stabile Datenbasis,
- Archiv,
- Beobachtungsstruktur,
- echte Nutzerworkflows.

---

# 3. Kritische Risiken des Gesamtprojekts

## 3.1 Scope Creep

Größtes Risiko.

Gegenmaßnahme:
- kleine Releases,
- klare Nicht-Ziele.

---

## 3.2 UI-Überladung

Gefahr:
- zu viele Panels,
- zu viele Metadaten.

Gegenmaßnahme:
- Research-Funktionen schrittweise sichtbar machen.

---

## 3.3 Zu frühe KI

Sehr gefährlich.

Gegenmaßnahme:
- KI erst nach stabiler Wissensbasis.

---

## 3.4 Datenverlust

Sehr kritisch.

Gegenmaßnahme:
- SQLite früh,
- Backups,
- Migrationen,
- Archivierungsregeln.

---

## 3.5 Performance

Große Archive können langsam werden.

Gegenmaßnahme:
- FTS später,
- Pagination,
- sinnvolle Caches.

---

# 4. Dokumente die zusätzlich noch erstellt werden sollten

## Wichtig

- Database Design
- Research Workflow Concept
- Backup & Recovery Concept
- UI Navigation Concept
- Feed Import Error Handling
- Export/Dossier Konzept

---

# 5. Strategische Gesamtbewertung

Der SASD Feed Reader hat Potential für:

- Portfolio-Projekt,
- internes SASD-Werkzeug,
- Open-Source-Projekt,
- Nischenprodukt,
- Research-Tool,
- Security-Monitor,
- Wissensplattform.

Die größte Stärke ist:
nicht RSS,
sondern:
die Verbindung aus:

- Reading,
- Research,
- Knowledge Work,
- Observation,
- und Local-first Intelligence.

Das Projekt sollte deshalb:
- ruhig,
- professionell,
- stabil,
- nachvollziehbar,
- und langfristig wartbar

entwickelt werden.
