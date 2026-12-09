# Manufacturing Demo

A small manufacturing information system for a simulated fiberglass production line.
Simulated equipment streams telemetry to a .NET API, which stores it in SQL and
pushes live updates to a Blazor dashboard.

## Why I built this
<!-- 2–3 sentences in your own words: the plant-floor problem this addresses -->

## Tech stack
- C# / .NET 10, ASP.NET Core
- Blazor (Interactive Server)
- PostgreSQL + Entity Framework Core
- Docker Compose
- xUnit

## Architecture
<!-- diagram goes here once phase 1 works -->

## Roadmap
- [ ] Phase 1: Simulator → API → SQL → live dashboard
- [ ] Phase 2: SPC rules, legacy SOAP integration, anomaly detection
- [ ] Phase 3: Kubernetes/Helm, mTLS, AI shift summary, MAUI operator app

## Running locally
<!-- fill in once Docker Compose is set up -->