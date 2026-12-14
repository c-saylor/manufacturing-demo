# Manufacturing Demo
[![build](https://github.com/c-saylor/manufacturing-demo/actions/workflows/build.yaml/badge.svg)](https://github.com/c-saylor/manufacturing-demo/actions/workflows/build.yaml)

A small manufacturing information system for a simulated fiberglass production line.
Simulated equipment streams telemetry to a .NET API, which stores it in SQL and
pushes live updates to a Blazor dashboard.

![Live dashboard showing machine telemetry and a winder fault](docs/demo.gif)

## Why I built this
I applied for a software engineering role at a manufacturer and wanted hands-on
experience with the kind of system I'd be supporting. I hadn't written C# for a while and had never used Blazor, so I built a small plant-floor system in that
stack to get some hands-on practice.

The scenario is a fiberglass line with a furnace, two bushings and two winders.
A simulator sends sensor readings every two seconds and occasionally faults a
machine. The app records downtime automatically when a machine goes down and
closes it out when it comes back, so nobody has to reconstruct it at the end of
a shift. Supervisors get one screen that shows what's running and what isn't.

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

## Key design decisions

- The simulator and the web app share one project for their message types. If I
  change a field, both sides stop compiling until they match.
- The API endpoints only handle HTTP. The rules for opening and closing downtime
  live in a service class so they can be tested on their own.
- A status change and its downtime record are saved in one `SaveChanges` call.
  The database can't end up with a machine marked down and no downtime row.
- Blazor Server keeps a connection open for as long as a tab is open, so
  components get a fresh `DbContext` per operation from `IDbContextFactory`
  instead of holding one for hours.
- Live updates come from a singleton service that raises C# events. Blazor
  Server already has a SignalR connection to each browser, so I didn't add a
  separate hub. Pages unsubscribe when they're disposed. Otherwise every closed
  tab would stay in memory on a system that's supposed to run around the clock.
- The trend lines are about 20 lines of SVG. A charting library seemed like a
  lot for one line per metric.
- I used PostgreSQL because it's light to run in Docker. Data access goes
  through EF Core, so moving to SQL Server means swapping the provider and
  generating a new migration.
- I stayed on .NET 10 (LTS) rather than .NET 11. Plants usually don't want to
  upgrade production software every year.

## Known limitations

- Trend history is held in memory and resets when the web app restarts.
- With more than one web server, each would only see the data it received.
  That would need a shared backplane such as Redis.
- The web app runs database migrations on startup. That's fine for a demo; in
  production I'd run them as a separate deployment step.
- If the API is down when a machine changes state, the simulator logs it and
  moves on, so that change is lost. Retries or an outbox would fix it.
- There's no authentication yet.