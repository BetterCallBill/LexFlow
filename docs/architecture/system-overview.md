# System Overview

Status legend: **Implemented** · **Planned** (later chapter)

## 1. Architecture at a glance

LexFlow is a **modular monolith**: one deployable ASP.NET Core API, internally split into
layered projects, plus a React single-page application (SPA).

```mermaid
flowchart LR
    subgraph Browser
        SPA["React SPA<br/>(Vite, TypeScript)"]
    end

    subgraph Dev["Local development"]
        Proxy["Vite dev server<br/>:5173<br/>proxy /api → :5080"]
    end

    subgraph API["ASP.NET Core API :5080 (one process)"]
        MW["Middleware pipeline<br/>(routing, OpenAPI, …)"]
        C["Controllers<br/>LexFlow.Api"]
        S["Services<br/>LexFlow.Application"]
        D["Entities<br/>LexFlow.Domain"]
        I["EF Core DbContext<br/>LexFlow.Infrastructure"]
    end

    DB[("SQL Server<br/>(Planned — Ch2)")]

    SPA -- "fetch('/api/...')" --> Proxy
    Proxy -- "HTTP" --> MW
    MW --> C
    C -- "calls interface" --> S
    S --> D
    S -. "via interface (Ch2+)" .-> I
    I -. "SQL" .-> DB
```

## 2. Project dependency direction

```mermaid
flowchart TD
    Api["LexFlow.Api<br/>HTTP: controllers, contracts, Program.cs"]
    App["LexFlow.Application<br/>use cases: services, interfaces, DTOs, options"]
    Dom["LexFlow.Domain<br/>entities & business rules (no dependencies)"]
    Inf["LexFlow.Infrastructure<br/>EF Core, external systems"]
    Tests["LexFlow.Tests"]

    Api --> App
    Api --> Inf
    Inf --> App
    Inf --> Dom
    App --> Dom
    Tests --> Api
    Tests --> App
```

Rule: dependencies point **inward** toward `Domain`. `Domain` references nothing.
`Application` defines interfaces; `Infrastructure` implements them. `Api` is the
composition root that wires them together in `Program.cs`.

| Project | Responsibility | Status |
|---|---|---|
| `LexFlow.Api` | HTTP endpoints, request/response contracts, DI composition, middleware | Implemented (health) |
| `LexFlow.Application` | Use-case services, interfaces, DTOs, options | Implemented (AppInfo scaffold) |
| `LexFlow.Domain` | Entities (Matter, MatterTask, Deadline, ActivityEvent), invariants | Planned — Ch2/Ch6 |
| `LexFlow.Infrastructure` | EF Core DbContext, migrations, persistence | Planned — Ch2 |
| `LexFlow.Tests` | xUnit unit + integration tests | Implemented (health test) |

## 3. Endpoints

| Method | Path | Owner | Status |
|---|---|---|---|
| GET | `/api/health` | AI | Implemented, Tested |
| GET | `/api/app-info` | Developer (Ch1 exercise) | Not Implemented |
| GET | `/openapi/v1.json` | Framework | Implemented (Development only) |
| GET | `/scalar` | Framework | Implemented (Development only) |

## 4. Local vs deployed topology

| Concern | Local (now) | AWS (Planned — Ch9) |
|---|---|---|
| Frontend hosting | Vite dev server :5173 | Amplify Hosting |
| API hosting | Kestrel :5080 | Elastic Beanstalk |
| Cross-origin calls | Avoided via Vite proxy (same origin) | CORS restricted to the Amplify domain |
| HTTPS | Not used locally | Terminated at load balancer |
| Database | — | Amazon RDS for SQL Server (private subnet) |
| Config | `appsettings.Development.json` | Environment variables / secrets |

## 5. Request flow (in your own words)

<!--
TODO(DEVELOPER): Developer Task 1.
Describe, step by step, what happens when the System Status page loads and calls
GET /api/app-info — from the browser, through Vite, into ASP.NET Core, through the
controller and service, and back. Include: which process handles each step, where DI
creates objects, where configuration values come from, and how C# objects become JSON.
In Chapter 2, extend it with the database hop.
-->

_To be written by the developer._
