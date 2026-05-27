# Architecture Overview

## Proposed Architecture Style

The project should use a clean layered architecture:

- App/UI
- Application
- Domain
- Infrastructure
- Import/Feed Parsing
- Export
- Tests

## Recommended Initial Technology

A suitable first implementation could use:

- C#/.NET 8 or later
- WPF or WinForms for the first desktop version
- SQLite for durable local storage
- xUnit for tests
- Markdown export for documentation output

Alternative later clients can be considered after the product model is stable.

## Important Architecture Rules

- No business logic in the UI layer.
- Feed items are not only cache entries; they are knowledge objects.
- Notes and observations must be first-class concepts.
- The local archive must not silently lose user data.
- Import errors should be visible and understandable.
- No cloud synchronization in V1 unless explicitly decided later.
- No sensitive user notes in logs.
- All future AI features must be optional and transparent.

## Suggested Modules

### Feed Subscription Module

Manages RSS/Atom feed subscriptions.

### Feed Import Module

Downloads and parses feed content.

### Article Archive Module

Stores selected feed items permanently.

### Research Notes Module

Stores user notes per article.

### Observation Module

Manages long-running topics.

### Source Trust Module

Stores source reliability and quality assessments.

### Search Module

Searches articles, notes, tags, sources and observations.

### Export Module

Exports saved research content as Markdown/PDF later.
