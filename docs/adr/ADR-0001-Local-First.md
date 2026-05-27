# ADR-0001: Local-First als Grundprinzip

## Status

Vorgeschlagen

## Kontext

Der SASD Feed Reader speichert Feeds, Notizen, Quellenbewertungen und Beobachtungen. Diese Daten können persönliche, berufliche oder sensible Informationen enthalten.

## Entscheidung

Die Anwendung wird local-first geplant. Daten werden zunächst lokal gespeichert. Cloud-Synchronisation ist kein Bestandteil von V1.

## Konsequenzen

Vorteile:

- bessere Datenhoheit,
- einfacher Datenschutz,
- keine Serverpflicht,
- geringere Betriebskosten,
- offline nutzbar.

Nachteile:

- keine automatische Geräte-Synchronisation in V1,
- Backup liegt beim Nutzer,
- spätere Sync-Funktion muss bewusst entworfen werden.

## Begründung

Local-first passt zur SASD-Positionierung: professionelle Software, Datenschutz, Kontrolle, robuste lokale Werkzeuge.
