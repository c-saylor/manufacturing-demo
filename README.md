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
```mermaid
flowchart LR
    SIM["Equipment Simulator<br/>.NET Worker Service"]

    subgraph web["Web app (ASP.NET Core)"]
        API["REST API<br/>/api/telemetry, /api/status"]
        SVC["Ingestion Service<br/>downtime tracking"]
        LIVE["LiveDataService<br/>in-memory pub/sub"]
        UI["Blazor Server dashboard"]
    end

    DB[("PostgreSQL<br/>via EF Core")]
    USERS["Browsers"]

    SIM -->|"HTTP POST (JSON)"| API
    API --> SVC
    SVC -->|SaveChanges| DB
    SVC -->|publish| LIVE
    LIVE -->|events| UI
    UI -->|initial load| DB
    UI <-->|"SignalR (Blazor circuit)"| USERS
```

## Running locally
Requires Docker Desktop.

```bash
docker compose up --build
```

Then open http://localhost:8080. The simulator starts streaming data immediately; machine faults appear every minute or two.

To reset the database: `docker compose down -v`