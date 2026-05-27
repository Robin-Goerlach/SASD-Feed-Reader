# ADR-0002: Feed Items als Wissensobjekte

## Status

Vorgeschlagen

## Kontext

Viele Feed Reader behandeln Artikel als flüchtige Cache-Daten. Für den SASD Feed Reader reicht das nicht aus, weil Nutzer Artikel speichern, kommentieren und Beobachtungen zuordnen sollen.

## Entscheidung

FeedItems werden als potenzielle Wissensobjekte modelliert. Sobald ein Artikel archiviert, kommentiert, getaggt oder einer Beobachtung zugeordnet wird, muss er dauerhaft erhalten bleiben.

## Konsequenzen

Vorteile:

- zuverlässiges Wissensarchiv,
- Notizen bleiben sinnvoll verknüpft,
- Beobachtungen werden langfristig nutzbar,
- Export und Suche werden stärker.

Nachteile:

- Datenbank wächst,
- Löschregeln müssen sauber sein,
- UI muss zwischen normalen und archivierten Artikeln unterscheiden.

## Begründung

Dieser Ansatz ist zentral für das Science-Profil des Produkts.
