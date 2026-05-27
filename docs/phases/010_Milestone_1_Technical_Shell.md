# Milestone 1 — Technical Shell

## Goal

Create a startable WPF application that demonstrates the planned SASD Feed Reader structure without implementing the full product yet.

## Included

- Solution with layered projects
- WPF application
- Demo dashboard
- Domain entities
- Application service
- Infrastructure demo data provider
- Simple file logger
- xUnit test projects
- README and build instructions

## Architectural Intent

Milestone 1 deliberately separates:

- UI,
- application services,
- domain model,
- infrastructure.

This keeps the project ready for later SQLite persistence and real feed import.

## Science/Product Intent

Even though Milestone 1 uses demo data, the right-side research panel already shows the future product identity:

- research notes,
- evidence thinking,
- source trust placeholder,
- observation workflow placeholder.

This is important because the product should not become a simple RSS list application.

## Next Milestone

Milestone 2 should implement persistence foundation before real feed import.
