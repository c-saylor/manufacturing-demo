# Manufacturing Demo

A small manufacturing information system for a simulated fiberglass production line.
Simulated equipment streams telemetry to a .NET API, which stores it in SQL and
pushes live updates to a Blazor dashboard.

## Tech stack
- C# / .NET 10, ASP.NET Core
- Blazor (Interactive Server)
- PostgreSQL + Entity Framework Core
- Docker Compose
- xUnit

## Architecture
<!-- diagram goes here once phase 1 works -->

## Running locally
Requires Docker Desktop.

```bash
docker compose up --build
```

Then open http://localhost:8080. The simulator starts streaming data immediately; machine faults appear every minute or two.

To reset the database: `docker compose down -v`