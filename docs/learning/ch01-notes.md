# Chapter 1 — Project Setup and System Architecture

> [!NOTE]
> **Status:** ✅ **Completed** (2026-11-16 → 2026-11-17) · **Tests:** backend 3/3 passed, 0 skipped · **Commits:** `18e6aa6` (scaffold), `fc858de`, `31f3a24`, `bb7b7f3`
>
> This file is the single study file for Chapter 1. It combines the guide, the Q&A notes, the request-flow notes, the handbook and the knowledge check. The formal chapter summary stays in [ch01-summary.md](ch01-summary.md).
>
> Diagrams use Mermaid. GitHub renders them. In VS Code, install **Markdown Preview Mermaid Support**.

## Contents

1. [Goals](#1-goals)
2. [Core Concepts](#2-core-concepts)
3. [Small Code Examples](#3-small-code-examples)
4. [Coding Tasks](#4-coding-tasks)
5. [Q&A Notes](#5-qa-notes)
6. [Self-Test and Interview Questions](#6-self-test-and-interview-questions)
7. [Reference Links](#7-reference-links)

---

## 1. Goals

```mermaid
mindmap
  root((Chapter 1))
    Big picture
      React SPA
      ASP.NET Core API
      Modular monolith
      Vite proxy
    Backend
      Program.cs
      Middleware
      Controller vs Service
      DI lifetimes
      Configuration
      TimeProvider
    CSharp syntax
      sealed
      record
      boxing
    Frontend
      fetch and getJson
      Generics
      AbortController
    Testing
      Unit test
      Integration test
    Ops
      Troubleshooting
      Git
```

Chapter 1 builds one tiny feature, `GET /api/app-info`, from the React card down to the C# service. Every topic in this file is one piece of that path.

After this chapter you can:

- [x] Draw and explain the full **request flow**: React → Vite proxy → ASP.NET Core → Controller → Service.
- [x] Explain the two phases of `Program.cs`: **registering services** and **building the middleware pipeline**.
- [x] Explain what a **Controller** does, what a **Service** does, and why they are kept apart.
- [x] Explain the three **DI lifetimes** and the **captive dependency** problem.
- [x] Use **strongly typed configuration** (`IOptions<T>`) and explain which configuration source wins.
- [x] Explain why LexFlow is a **modular monolith** and which way the project dependencies point.
- [x] Write a C# endpoint and check it with a unit test and an integration test.

**Why it matters:** the first files you read on any .NET team are `Program.cs` and the project structure. Wrong DI lifetimes and configuration that silently does not load are common causes of production bugs. These interview questions come up often:

- "Walk me through what happens when a request hits your API."
- "What's the difference between `AddScoped` and `AddSingleton`?"
- "Why put logic in a service instead of the controller?"
- "How do you manage configuration and secrets across environments?"
- "Monolith vs microservices — why a modular monolith?"

---

## 2. Core Concepts

### 2.1 Architecture: SPA + API + modular monolith

```mermaid
flowchart LR
    U["🧑 Browser<br/>React SPA"] -->|"fetch /api/..."| V["🛎️ Vite :5173<br/>dev proxy"]
    subgraph API["🏢 ASP.NET Core API — ONE process"]
        K["🏰 Kestrel :5080"] --> M["🧅 Middleware"]
        M --> C["🤵 Controller<br/>LexFlow.Api"]
        C --> S["👨‍🍳 Service<br/>LexFlow.Application"]
        S --> D["💎 Domain rules<br/>LexFlow.Domain"]
        S -.->|"Ch2+"| I["🔌 EF Core<br/>LexFlow.Infrastructure"]
    end
    V -->|"forward"| K
    I -.-> DB[("🗄️ SQL Server<br/>Ch2")]
```

```mermaid
flowchart TD
    Api["🌐 Api<br/>controllers, Program.cs"] --> App["⚙️ Application<br/>services, interfaces, DTOs"]
    Api --> Inf["🔌 Infrastructure<br/>EF Core"]
    Inf --> App
    App --> Dom["💎 Domain<br/>depends on NOTHING"]
    Inf --> Dom
```

- A **SPA** is only static files (HTML, JS, CSS) running in the browser. It has no server logic, so **real rules and security must live in the backend**. Frontend checks only make the UI nicer.
- **Monolith** = one deployable app, one process, one database. **Modular** = inside, the code is split into layers, and the compiler enforces the direction through project references.
- Arrows point **inward, toward Domain**. Domain knows nothing about HTTP or EF Core, so business rules stay clean.
- **vs microservices:** no network calls between modules, no distributed transactions, easy to debug. The cost: you can't deploy or scale one module alone. That is fine for an MVP and a small team.
- In deployment the two halves are separate: frontend → Amplify (static hosting / CDN), backend → Elastic Beanstalk (runs the .NET process).

### 2.2 Request flow in 8 verbs

> **Order → Forward → Enter → Route → Hire → Cook → Pack → Serve**

```mermaid
flowchart LR
    A["🧑 Order<br/>useEffect → fetch"] --> B["🛎️ Forward<br/>Vite proxy"]
    B --> C["🏰 Enter<br/>Kestrel + middleware"]
    C --> D["🚦 Route<br/>→ AppInfoController.Get"]
    D --> E["🏢 Hire<br/>DI creates controller"]
    E --> F["👨‍🍳 Cook<br/>service: options + clock"]
    F --> G["📦 Pack<br/>Ok dto → camelCase JSON"]
    G --> H["🍽️ Serve<br/>response.ok → setState"]
```

| # | Step | What really happens |
|---|---|---|
| 0 | 🌅 **Open** (startup, once) | `Program.cs` registers services (DI only learns **how** to create them), `ValidateOnStart` checks config, Kestrel listens on :5080 |
| 1 | 🧑 **Order** | `AppInfoCard` shows "Loading…", then `useEffect` → `getAppInfo()` → `getJson()` → `fetch('/api/app-info')` |
| 2 | 🛎️ **Forward** | Vite (:5173) sees `/api` and forwards it to the API (:5080) |
| 3 | 🏰 **Enter** | Kestrel receives it; the middleware pipeline runs |
| 4 | 🚦 **Route** | Routing matches `GET api/app-info` → `AppInfoController.Get()` |
| 5 | 🏢 **Hire** | DI creates a new controller (per request) and injects the singleton `AppInfoService` |
| 6 | 👨‍🍳 **Cook** | The service reads `IOptions` (config) + `TimeProvider` (clock) → `AppInfoDto` |
| 7 | 📦 **Pack** | `Ok(dto)` → System.Text.Json → camelCase JSON → HTTP 200 → back through Vite |
| 8 | 🍽️ **Serve** | `getJson` checks `response.ok`, `response.json()` parses it → `setState` → React re-renders |

> [!TIP]
> **One-sentence interview answer:** "The component's effect calls `fetch` on a relative URL; the Vite proxy forwards it to Kestrel; routing picks the controller; DI injects the service; the service builds a DTO from configuration and the clock; ASP.NET Core serialises it to camelCase JSON; and React parses it, sets state and re-renders."

#### The LexFlow Diner 🍜

| Code | Role | Why |
|---|---|---|
| `AppInfoCard` | 🧑 Hungry customer | Orders, waits ("Loading…"), then eats |
| `getJson` + `fetch` | 📝 Order slip | Carries the order and checks the food isn't burnt (`response.ok`) |
| `AbortController` | 🙅 "Cancel my order!" | The customer leaves before the food arrives |
| Vite proxy | 🛎️ Doorman | Doesn't cook — walks `/api` orders next door |
| Kestrel + middleware | 🏰 Front door + security | Every order passes through, in order |
| Routing | 🚦 Host | Sends the order to the right table |
| DI container | 🏢 Staffing agency | New waiter per order; one chef for life (singleton) |
| `AppInfoController` | 🤵 Waiter | Takes orders, **never cooks** (thin controller) |
| `AppInfoService` | 👨‍🍳 Chef | Does the real work (business logic) |
| `IOptions` + appsettings | 📖 Recipe book + sticky notes | Sticky notes (env vars, CLI) beat the printed recipe |
| `TimeProvider` | ⏰ Kitchen clock | Tests use a frozen clock 🧊 |
| System.Text.Json | 📦 Takeaway box | Labels in camelCase |

```mermaid
sequenceDiagram
    autonumber
    actor C as 🧑 AppInfoCard
    participant V as 🛎️ Vite :5173
    participant K as 🏰 Kestrel :5080
    participant R as 🚦 Routing
    participant DI as 🏢 DI container
    participant W as 🤵 AppInfoController
    participant CH as 👨‍🍳 AppInfoService
    participant B as 📖 IOptions + ⏰ TimeProvider

    Note over K,B: Startup, once: Program.cs writes the staff list,<br/>ValidateOnStart checks the recipe book, Kestrel opens the door
    Note over C: First render: "Loading…"
    C->>V: GET /api/app-info<br/>useEffect → getAppInfo → getJson → fetch
    Note right of V: "/api orders go next door"
    V->>K: forward to localhost:5080
    K->>R: through the middleware pipeline
    R->>DI: GET api/app-info → AppInfoController.Get
    DI->>W: a brand-new waiter for this order<br/>+ inject the chef
    Note right of DI: The chef is a Singleton:<br/>hired once, cooks forever
    W->>CH: GetAppInfo()
    CH->>B: options.Value + GetUtcNow()
    B-->>CH: "LexFlow", "0.1.0", "Local Development", now
    CH-->>W: AppInfoDto 🍱
    W-->>K: Ok(dto) → 200 + camelCase JSON
    K-->>V: HTTP 200 application/json
    V-->>C: here's your takeaway 📦
    Note over C: response.ok → response.json()<br/>setState(success) → re-render
```

### 2.3 `Program.cs`: two phases

```mermaid
flowchart LR
    subgraph P1["📋 Phase 1 — BUILD: write the staff list"]
        A["CreateBuilder<br/>load config + logging"] --> B["builder.Services.Add...<br/>register services"]
    end
    B --> C["🔒 builder.Build<br/>list is locked"]
    subgraph P2["🧅 Phase 2 — PIPELINE: set up the doors"]
        D["app.Use... / app.Map...<br/>middleware + endpoints"] --> E["🚪 app.Run<br/>Kestrel listens on :5080"]
    end
    C --> D
```

- `Program.cs` is the **composition root**: the one place where all the app's objects are wired together.
- **Phase 1** loads configuration and registers services. **Phase 2** builds the pipeline every request goes through. `builder.Build()` is the line between them — after it, no more registrations.
- **Delete `app.MapControllers()`?** It still compiles and starts, but every controller route returns **404**: the controllers exist, but no route points to them.

| Concept | Express (Node) | ASP.NET Core |
|---|---|---|
| Entry point | `app.js` / `server.ts` | `Program.cs` |
| Web server | Node `http` module | **Kestrel** |
| Middleware | `app.use((req, res, next) => …)` | `app.Use(async (context, next) => …)` / `app.UseXxx()` |
| Routing | `app.get('/api/x', handler)` | `[HttpGet]` on a controller action, or Minimal API `app.MapGet` |
| Getting dependencies | `import` a module | **Constructor injection** by the DI container |
| Configuration | `process.env.X` / `dotenv` | `IConfiguration` + `IOptions<T>` (many sources merged) |

### 2.4 Middleware: the onion

```mermaid
flowchart LR
    Req(["📨 Request"]) --> M1["🧅 Middleware 1<br/>before next"]
    M1 --> M2["🧅 Middleware 2<br/>before next"]
    M2 --> EP["🎯 Controller action"]
    EP --> M2b["🧅 Middleware 2<br/>after next"]
    M2b --> M1b["🧅 Middleware 1<br/>after next"]
    M1b --> Res(["📬 Response"])
```

- A request goes **in** through middleware in the order you registered it; the response comes **out** in reverse order — the onion model, same as Koa.
- Code before `await next(context)` runs on the way in; code after it runs on the way out.
- **Order matters:** `UseAuthentication` must come before `UseAuthorization`.

### 2.5 Controller vs Service

```mermaid
flowchart LR
    subgraph HTTP["🌐 HTTP world — LexFlow.Api"]
        W["🤵 Controller<br/>routes, status codes,<br/>request → response"]
    end
    subgraph BIZ["⚙️ Business world — LexFlow.Application"]
        CH["👨‍🍳 Service<br/>rules, steps, data<br/>knows NO HTTP"]
    end
    W -->|"calls the interface"| CH
    CH -->|"returns a DTO"| W
```

| | Controller (`LexFlow.Api`) | Service (`LexFlow.Application`) |
|---|---|---|
| Cares about | HTTP: routes, status codes, request/response format, model binding | Business / use-case logic: rules, steps, data access |
| Knows about HTTP? | Yes | **Should not** (no `HttpContext`, no `IActionResult`) |
| Reusable? | Only through HTTP | By controllers, background jobs and tests |
| How to test | Integration test (`WebApplicationFactory`) | Plain unit test — just `new` it |

- Rule of thumb: **thin controller, fat service**. The controller is a translator: HTTP request → call the service → turn the result (or error) into an HTTP response.
- **Where does a new rule go?** "Add `(Weekend)` to the label on weekends" → the **service**. It is business logic and can be unit tested without a web server.
- Don't wrap an action in an empty `try { } catch { throw; }`. It adds nothing; global error handling deals with exceptions.

### 2.6 Dependency injection

#### Why DI, and why depend on interfaces

```mermaid
flowchart LR
    C["🤵 Controller<br/>asks for IAppInfoService"] --> DIC{{"🏢 DI container<br/>a dictionary:<br/>type → how to build it"}}
    DIC -->|"production"| Real["👨‍🍳 AppInfoService"]
    DIC -.->|"tests or later"| Fake["🎭 Fake / cached / logging version"]
```

- In JS you `import { db } from './db'` — hard-wired, so tests need `jest.mock`. In C# a class **declares** what it needs in its constructor (usually an interface), and the container builds it and passes it in.
- Benefits: **loose coupling**, **testability** (pass a fake), and **one place to manage object lifetimes**.

> [!WARNING]
> **Controllers are not registered as services**, so startup validation does **not** check their constructor parameters. A missing registration shows up as a **500 on the first request**, in every environment. That is exactly what happened in Exercise 3.

#### Three lifetimes

```mermaid
flowchart TB
    subgraph APP["🏢 The whole app — from app.Run until shutdown"]
        S1["🟣 Singleton<br/>ONE for the whole app"]
        subgraph R1["📨 Request 1 = one scope"]
            SC1["🟢 Scoped #1"]
            T1["🟡 Transient a"]
            T2["🟡 Transient b"]
        end
        subgraph R2["📨 Request 2 = a new scope"]
            SC2["🟢 Scoped #2"]
            T3["🟡 Transient c"]
        end
    end
```

| Lifetime | New instance when? | Typical use |
|---|---|---|
| 🟣 `Singleton` | Once for the whole app | Stateless, thread-safe services: `TimeProvider`, caches, `AppInfoService` |
| 🟢 `Scoped` | Once per HTTP request | **EF Core `DbContext`** and services that use it |
| 🟡 `Transient` | Every time it is injected | Small, lightweight, stateless helpers |

#### Captive dependency — the trap

```mermaid
flowchart LR
    R1["📨 Request 1"] --> S["🟣 Singleton service<br/>lives forever"]
    R2["📨 Request 2"] --> S
    R3["📨 Request 3"] --> S
    S --> DB["🟢 DbContext 🔒<br/>should die after ONE request<br/>but is now trapped and SHARED"]
```

- **Rule: a long-lived service must not depend on a shorter-lived one.**
- A Singleton holding a Scoped `DbContext` keeps it forever, and many requests use it at once. `DbContext` is not thread-safe → random exceptions under load, stale data, one request's tracked changes leaking into another.
- Development catches it at startup (scope validation is on): `Cannot consume scoped service 'LexFlowDbContext' from singleton 'IAppInfoService'.`
- **Turning validation off is a bad idea** — it hides the bug until production.
- **Fix:** register the service as **Scoped**, or inject `IDbContextFactory<T>` / `IServiceScopeFactory` and create a short-lived context when needed.

### 2.7 Configuration

#### Who wins? The priority ladder

```mermaid
flowchart BT
    A["1️⃣ appsettings.json<br/>📖 printed recipe book"] --> B["2️⃣ appsettings.{Environment}.json"]
    B --> C["3️⃣ User secrets<br/>Development only"]
    C --> D["4️⃣ Environment variables<br/>🗒️ AppInfo__Version"]
    D --> E["5️⃣ Command-line args<br/>🏆 highest — wins"]
```

- ASP.NET Core **merges** all sources into one `IConfiguration`. **The later source wins.**
- Nested keys use `:` (`AppInfo:Version`). Environment variables use `__` (`AppInfo__Version`), because some systems don't allow `:`.
- **Never put secrets in `appsettings.json` or Git.** Locally: user secrets. AWS: environment variables or Secrets Manager (Chapter 9).

#### Options pattern and `.Value`

```text
IOptions<AppInfoOptions>      ← 🎁 the wrapper that DI injects
   └─ .Value                  ← 📦 the real AppInfoOptions, already bound from config
        ├─ .ApplicationName
        ├─ .Version
        └─ .EnvironmentLabel
```

| Interface | Lifetime | Behaviour |
|---|---|---|
| `IOptions<T>` | Singleton | Value does not change after startup |
| `IOptionsSnapshot<T>` | Scoped | Re-read for each request; supports live config changes |
| `IOptionsMonitor<T>` | Singleton | Reads the latest value and can listen for changes (`OnChange`) |

- Options pattern = bind a config section to a typed class. TS analogy: parse `process.env` with Zod to get a typed object.
- `ValidateDataAnnotations()` + `ValidateOnStart()` = **fail fast**. Bad config stops the app at startup instead of returning 500 to the first user.

#### Environments — why staging said "Default"

```mermaid
flowchart TD
    Q{"Is ASPNETCORE_ENVIRONMENT set?"}
    Q -->|"Locally: launchSettings.json sets Development"| Dev["Load appsettings.Development.json<br/>→ label = Local Development ✅"]
    Q -->|"On a server: nothing set"| Prod["Environment = Production 😮"]
    Prod --> NoFile["No appsettings.Production.json<br/>→ only appsettings.json<br/>→ label = Default"]
    Q -->|"Set to Staging"| Stg["Load appsettings.Staging.json<br/>→ label = Staging ✅"]
```

- `launchSettings.json` is used **only by `dotnet run` on your machine**. It is never deployed.
- On a server with no `ASPNETCORE_ENVIRONMENT`, the environment is **`Production`**.
- **Two fixes:** ① set `AppInfo__EnvironmentLabel=Staging` as an environment variable; ② add `appsettings.Staging.json` **and** set `ASPNETCORE_ENVIRONMENT=Staging`.
- Try it locally: `dotnet run --project LexFlow.Api --no-launch-profile` → `"Default"`.

### 2.8 `TimeProvider`: control "now"

```mermaid
flowchart LR
    S["👨‍🍳 Service<br/>what time is it?"] --> TP{{"⏰ TimeProvider"}}
    TP -->|"production"| Real["🌍 TimeProvider.System<br/>the real clock"]
    TP -->|"unit tests"| Fake["🧊 a frozen clock<br/>always the same time"]
```

- `DateTime.UtcNow` and `DateTimeOffset.UtcNow` have the **same problem**: they are hidden static calls to the system clock. Switching between them only changes the return type.
- Inject `TimeProvider`: production gets the real clock, tests get a frozen one → **deterministic** tests.
- JS comparison: `vi.useFakeTimers()` changes global time. C# makes time an **explicit dependency** instead.
- **Watch the time zone:** `GetUtcNow()` is UTC. "Saturday" or "9 am" for a law firm usually means **local** time. This returns in Chapter 6 (deadlines).

### 2.9 HTTP, REST and JSON

| Method | Meaning | Safe? | Idempotent? |
|---|---|---|---|
| `GET` | read | ✅ | ✅ |
| `POST` | create | ❌ | ❌ (two calls = two items) |
| `PUT` | replace all | ❌ | ✅ |
| `PATCH` | update part | ❌ | usually ❌ |
| `DELETE` | remove | ❌ | ✅ |

- URLs name **resources (nouns)**: `/api/matters/42`, not `/api/getMatter?id=42`.
- Status codes: `200 OK`, `201 Created`, `204 No Content`, `400 Bad Request`, `404 Not Found`, `409 Conflict`, `500 Internal Server Error`.
- ASP.NET Core turns `PascalCase` into **camelCase** JSON (`ApplicationName` → `applicationName`).
- **JSON has no date type.** A `DateTimeOffset` becomes an ISO 8601 **string**; the frontend calls `new Date(s)`.

```json
{
  "applicationName": "LexFlow",
  "version": "0.1.0",
  "environmentLabel": "Local Development",
  "serverTimeUtc": "2026-11-17T03:15:00+00:00"
}
```

### 2.10 Vite proxy: 5173 vs 5080

```mermaid
sequenceDiagram
    participant B as 🧑 Browser (page on :5173)
    participant V as 🛎️ Vite :5173
    participant K as 🏰 API :5080
    B->>V: GET /api/app-info (same origin)
    Note right of V: path starts with /api<br/>→ forward next door
    V->>K: GET http://localhost:5080/api/app-info
    K-->>V: 200 JSON
    V-->>B: 200 JSON
    Note over B: DevTools shows :5173 —<br/>the browser never talks to :5080
```

- The frontend uses **relative URLs**, so the browser calls the page's own origin, **:5173**. Vite forwards `/api/*` to **:5080**.
- Same origin → **no CORS** needed locally. In AWS (Chapter 9) the frontend and API are on different domains, so CORS must be configured and restricted.
- The proxy exists **only in development**. `npm run build` produces static files with no proxy.

### 2.11 `fetch` doesn't fail on 404/500

```mermaid
flowchart TD
    F["📡 fetch /api/x"] --> N{"Did the network work?"}
    N -->|"No: offline, DNS, CORS, aborted"| RJ["❌ Promise REJECTS"]
    N -->|"Yes"| RS["✅ Promise RESOLVES<br/>even for 404 or 500 😱"]
    RS --> OK{"response.ok?<br/>status 200–299"}
    OK -->|"No"| TH["💥 getJson throws ApiError"]
    OK -->|"Yes"| J["🎁 response.json → T"]
```

`getJson<T>` is the one shared place that checks `response.ok`, throws a typed `ApiError` and parses JSON. C# equivalent: `HttpClient` + `EnsureSuccessStatusCode()`.

```mermaid
flowchart LR
    A["getHealth"] --> G["🧰 getJson<br/>ONE place for<br/>fetch + ok + errors"]
    B["getAppInfo"] --> G
    C["getMatters (Ch5)"] --> G
    G --> F["📡 fetch"]
```

### 2.12 Unit test vs integration test

```mermaid
flowchart TB
    subgraph UT["🔬 Unit test — AppInfoServiceTests"]
        direction LR
        T1["🧪 test"] -->|"new AppInfoService(...)"| S1["👨‍🍳 service"]
        S1 --> F1["🧊 Options.Create + FixedTimeProvider<br/>passed by hand"]
    end
    subgraph IT["🌐 Integration test — AppInfoEndpointTests"]
        direction LR
        T2["🧪 test"] -->|"HTTP GET"| TS["🖥️ TestServer in memory<br/>runs the REAL Program.cs"]
        TS --> DI2["🏢 real DI"] --> C2["🤵 controller"] --> S2["👨‍🍳 service"] --> CFG["📖 real appsettings.json<br/>⏰ real clock"]
    end
```

| | Unit test | Integration test |
|---|---|---|
| Creates the object | you `new` it | `WebApplicationFactory` runs `Program.cs` |
| DI / config / HTTP | none / test values / none | real / real `appsettings.json` / in-memory TestServer (no port, not Kestrel) |
| Checks | the class's **logic** | the **wiring**: DI, routing, middleware, camelCase JSON |
| Speed, finding bugs | fast; points to the exact problem | slower; a failure could be any layer |

The integration test uses the **real** clock, so it can only check that `serverTimeUtc` **exists**. Only the unit test can check the exact time. End-to-end tests (Chapter 8) go one step further: a real browser clicks through the real app.

### 2.13 Troubleshooting a 500 on staging

**Scenario:** the API Health card is fine ✅, but Application Info shows `GET /api/app-info failed with HTTP 500` ❌.

```mermaid
flowchart TD
    S(["🚨 /api/app-info → 500<br/>/api/health → 200"]) --> L["1️⃣ Read the server logs + stack trace 📜"]
    L --> H{"Health works →<br/>the app STARTED"}
    H --> X["❎ Not a config validation error<br/>ValidateOnStart would stop the whole app"]
    H --> DI{"Log says<br/>Unable to resolve service?"}
    DI -->|"Yes"| F1["🔧 DI registration missing or wrong<br/>the Ex3 bug — fix Program.cs"]
    DI -->|"No"| EX["🔍 Exception inside the service<br/>follow the stack trace"]
    L --> C["2️⃣ curl the API directly<br/>bypass the frontend"]
    C --> P{"curl works?"}
    P -->|"Yes"| PX["🛎️ Problem is in the proxy / CDN / frontend layer"]
    P -->|"No"| API["🏰 Problem is in the API"]
```

1. **Logs first.** The stack trace usually names the cause.
2. **Use the clue "health works".** The app started, so `ValidateOnStart` errors are ruled out.
3. **Top suspect: DI** (`Unable to resolve service for type ...`).
4. **Exception inside the service** → follow the stack trace.
5. **`curl` the API directly** to split "API problem" from "proxy/frontend problem".
6. Don't guess causes that can't apply: `/api/app-info` doesn't touch a database.

### 2.14 Git and Conventional Commits

```mermaid
gitGraph
    commit id: "18e6aa6 chore: scaffold"
    commit id: "fc858de feat(api): app-info"
    commit id: "31f3a24 feat(web): info card"
    commit id: "bb7b7f3 docs: bilingual"
    commit id: "85bff0d docs: ch1 summary"
```

- Small, focused commits. Prefixes: `feat:`, `fix:`, `chore:`, `docs:`, `test:`, `refactor:`; optional scope like `feat(api):`.
- Before committing: `git status` and `git diff --staged`. No `bin/`, `obj/`, `node_modules/` or secrets.
- Every commit should still build.

### 2.15 C# syntax for TS/JS developers

| C# | TypeScript analogy | Note |
|---|---|---|
| `public sealed record AppInfoDto(string Name, …);` | `interface AppInfoDto { name: string }` | A real runtime type with value equality |
| `class Foo(IBar bar) { }` (primary constructor) | `constructor(private bar: IBar) {}` | C# 12+; `bar` is usable in the whole class |
| `[HttpGet]`, `[Route("api/x")]` | NestJS `@Get()` decorators | Metadata read by the framework |
| `string` vs `string?` | `string` vs `string \| null` | Nullable warnings at compile time |
| `sealed` | — | The class cannot be inherited |
| `namespace X;` | ES module scope | Organised by namespace, not file path |
| `ActionResult<T>` | `res.status(200).json(t)` | Return `T`, or `NotFound()` etc. |
| `Task<T>` | `Promise<T>` | Chapter 4 |
| `init` | `readonly` | Set only when the object is created |

> [!CAUTION]
> **Top pitfalls from this chapter**
>
> 1. Injecting a concrete class instead of the registered interface → compiles, then 500 at runtime.
> 2. `DateTime.UtcNow` inside logic → flaky tests.
> 3. A Singleton holding a Scoped dependency → hidden in Production.
> 4. Assuming `fetch` rejects on 404/500 → always check `response.ok`.
> 5. Forgetting `launchSettings.json` is local only → deployed = `Production`.
> 6. Empty `try { } catch { throw; }` in controllers.
> 7. Deleting the abort guard → a fake error flashes in development.
> 8. Writing a statement at class level (CS1519).
> 9. `options.Value.ToString()` → prints the type name, not the values.
> 10. A mutable `record struct` → use `readonly record struct`.

---

## 3. Small Code Examples

> These are independent examples, not exercise answers.

### 3.1 A timing middleware — see the pipeline order

```csharp
// Put this before app.MapControllers()
app.Use(async (context, next) =>
{
    var started = Stopwatch.GetTimestamp();          // ① request goes "in"
    await next(context);                             // ② pass to the next middleware
    var elapsed = Stopwatch.GetElapsedTime(started); // ③ response comes "out"
    context.RequestServices
        .GetRequiredService<ILogger<Program>>()
        .LogInformation("{Method} {Path} -> {Status} in {Ms}ms",   // message template, not $"..."
            context.Request.Method, context.Request.Path,
            context.Response.StatusCode, elapsed.TotalMilliseconds);
});
```

- `context` is the `HttpContext`: `Request`, `Response` and `RequestServices` (the DI scope for this request).
- The log uses a **message template** (`{Method}`), not string interpolation, so log tools (like CloudWatch) can search by field.

### 3.2 See the DI lifetimes yourself

```csharp
public sealed class OperationId { public Guid Value { get; } = Guid.NewGuid(); }

builder.Services.AddScoped<OperationId>();   // try AddSingleton / AddTransient too

app.MapGet("/demo/lifetime", (OperationId a, OperationId b) => new { a = a.Value, b = b.Value });
// Singleton: same on every request · Scoped: a == b, new per request · Transient: a != b
```

### 3.3 Configuration priority experiment

```bash
# Override a value from appsettings with an environment variable (__ = one nesting level)
AppInfo__EnvironmentLabel="From Env Var" dotnet run --project LexFlow.Api
```

Same idea as `PORT=4000 node server.js`, but .NET **merges** it into the same configuration tree, above the JSON files.

### 3.4 Options pattern with fail-fast validation

```csharp
public sealed class SmtpOptions
{
    [Required] public string Host { get; init; } = "";
    public int Port { get; init; }
}

builder.Services.AddOptions<SmtpOptions>()
    .Bind(builder.Configuration.GetSection("Smtp"))
    .ValidateDataAnnotations()           // check [Required] etc.
    .ValidateOnStart();                  // ...at startup, not on the first request

public sealed class EmailSender(IOptions<SmtpOptions> smtpOptions)
{
    public string Describe()
    {
        var smtp = smtpOptions.Value;          // ① open the wrapper
        return $"{smtp.Host}:{smtp.Port}";     // ② read the properties
    }
}
```

### 3.5 `TimeProvider` makes time testable

```csharp
public sealed class Greeter(TimeProvider clock)
{
    public string Greet() => clock.GetUtcNow().Hour < 12 ? "Good morning" : "Good afternoon";
}

// ❌ Hidden static dependency — a different result every run
public string GreetBad() => DateTimeOffset.UtcNow.Hour < 12 ? "Good morning" : "Good afternoon";
```

```csharp
// The test freezes time, so the result is always the same.
// FixedTimeProvider = a tiny TimeProvider subclass that always returns one time.
[Theory]
[InlineData(9, "Good morning")]
[InlineData(15, "Good afternoon")]
public void Greet_UsesTheInjectedClock(int hour, string expected)
{
    var clock = new FixedTimeProvider(new DateTimeOffset(2026, 1, 1, hour, 0, 0, TimeSpan.Zero));
    Assert.Equal(expected, new Greeter(clock).Greet());
}
```

`[Theory]` + `[InlineData]` runs one test with many inputs — good for edge cases like Friday 23:59.

### 3.6 `AbortController` in a React effect

```tsx
useEffect(() => {
  const controller = new AbortController()            // 🎮 the remote control
  loadSomething(controller.signal)                    // 📡 pass the signal all the way down
    .then((data) => setState({ kind: 'success', data }))
    .catch((error: unknown) => {
      if (controller.signal.aborted) return           // 🛡️ "I cancelled it myself" → ignore
      setState({ kind: 'error', message: String(error) })
    })
  return () => controller.abort()                     // cleanup: cancel on unmount
}, [])
```

| JavaScript | C# (Chapter 4) |
|---|---|
| `AbortController` | `CancellationTokenSource` |
| `AbortSignal` | `CancellationToken` |
| `controller.abort()` | `cts.Cancel()` |
| rejects with `AbortError` | throws `OperationCanceledException` |

---

## 4. Coding Tasks

> Snippets are the real code in the repository. Comments starting with `// ←` are study notes added here, not in the source.

| # | Task | Files | Status |
|---|---|---|---|
| Ex1 | `AppInfoService.GetAppInfo()` | `backend/LexFlow.Application/Services/AppInfoService.cs` | ✅ **Tested** (unit) |
| Ex2 | Register `IAppInfoService` in DI | `backend/LexFlow.Api/Program.cs` | ✅ **Tested** (integration) |
| Ex3 | `AppInfoController` from scratch | `backend/LexFlow.Api/Controllers/AppInfoController.cs` | ✅ **Tested** (integration) |
| Ex4 | Connect React to the endpoint | `frontend/src/api/appInfo.ts`, `frontend/src/features/system/AppInfoCard.tsx` | ✅ **Implemented**, checked manually (frontend tests come in Ch8) |
| Ex5 | Configuration experiments | — (observation only) | ✅ Done |
| Task 6 | Request-flow write-up | `docs/architecture/system-overview.md` §5 | ✅ Done (two review rounds) |
| Task 7 | Own commits | `fc858de`, `31f3a24`, `bb7b7f3` | ✅ Done |

```mermaid
flowchart LR
    E1["Ex1<br/>AppInfoService"] --> E2["Ex2<br/>DI registration"]
    E2 --> E3["Ex3<br/>AppInfoController"]
    E3 --> E4["Ex4<br/>React card"]
    E4 --> E5["Ex5<br/>config experiments"]
    E5 --> T6["Task 6<br/>request flow"]
    T6 --> T7["Task 7<br/>commits"]
```

### Ex1 — `AppInfoService.GetAppInfo()`

**Objective:** return an `AppInfoDto` built from configuration and the current UTC time. **Constraint:** use `IOptions<T>.Value` and `TimeProvider.GetUtcNow()`, never `DateTime.UtcNow`.

```csharp
public sealed class AppInfoService(
    IOptions<AppInfoOptions> options,   // ← config wrapper (Singleton)
    TimeProvider timeProvider)          // ← injected clock (Singleton) — tests pass a frozen one
    : IAppInfoService
{
    public AppInfoDto GetAppInfo()
    {
        var appInfoOptions = options.Value;        // ← open the wrapper first
        var utcTime = timeProvider.GetUtcNow();    // ← not DateTime.UtcNow: keeps the unit test deterministic

        var result = new AppInfoDto(
            appInfoOptions.ApplicationName,
            appInfoOptions.Version,
            appInfoOptions.EnvironmentLabel,
            utcTime
        );

        return result;
    }
}
```

**Why does this test need no web server?** The service has no HTTP code. The test creates it with `new` and passes `Options.Create(...)` and a `FixedTimeProvider` by hand.

### Ex2 — Register the service in DI

```csharp
// ← Singleton: AppInfoService holds no changing state, and both of its dependencies
//   (IOptions<T>, TimeProvider) are Singletons too. It must become Scoped
//   the day it depends on anything Scoped, such as LexFlowDbContext.
builder.Services.AddSingleton<IAppInfoService, AppInfoService>();
```

The options it depends on are bound and validated at startup:

```csharp
builder.Services
    .AddOptions<AppInfoOptions>()
    .Bind(builder.Configuration.GetSection(AppInfoOptions.SectionName))  // ← "AppInfo"
    .ValidateDataAnnotations()                                           // ← [Required] on each property
    .ValidateOnStart();                                                  // ← fail fast
```

### Ex3 — `AppInfoController`

```csharp
[ApiController]
[Route("api/app-info")]
public sealed class AppInfoController(IAppInfoService appInfoService)   // ← the INTERFACE, not AppInfoService
    : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<AppInfoDto>(StatusCodes.Status200OK)]         // ← documents the response for OpenAPI / Scalar
    public ActionResult<AppInfoDto> Get()
    {
        return Ok(appInfoService.GetAppInfo());                          // ← thin: translate HTTP ↔ service, no logic
    }
}
```

> [!IMPORTANT]
> **Bug found during Ex3:** the first version asked for `AppInfoService` (the concrete class). Only `IAppInfoService` was registered, so every request returned **500** with `Unable to resolve service for type ...`. The compiler could not catch it because DI resolves services at runtime. A second bug, **CS1519**, came from an assignment statement written at class level.

### Ex4 — Connect React to the endpoint

```ts
// frontend/src/api/appInfo.ts
export function getAppInfo(signal?: AbortSignal): Promise<AppInfo> {
  return getJson<AppInfo>('/api/app-info', signal)   // ← relative URL → Vite proxy; signal passed down to fetch
}
```

```tsx
// frontend/src/features/system/AppInfoCard.tsx (excerpt)
useEffect(() => {
  const controller = new AbortController()

  getAppInfo(controller.signal)
    .then((data) => setState({ kind: 'success', data }))
    .catch((error: unknown) => {
      if (controller.signal.aborted) return        // ← ignore our own cancel (StrictMode mounts twice in dev)
      setState({ kind: 'error', message: error instanceof Error ? error.message : String(error) })
    })

  return () => controller.abort()                  // ← cleanup cancels the request on unmount
}, [])

// ...
<dl className="text-xs grid grid-cols-[auto_1fr] gap-x-4 gap-y-1">
  <dt className="text-slate-500">Server Time</dt>
  <dd>{new Date(state.data.serverTimeUtc).toLocaleString()}</dd>   {/* ← ISO string → user's local time */}
</dl>
```

**In DevTools, is the request on :5173 or :5080?** :5173 — the URL is relative, and Vite forwards `/api` to :5080 behind the scenes.

### Ex5 — Configuration experiments (results)

| Experiment | What happened | Lesson |
|---|---|---|
| `AppInfo__EnvironmentLabel="From Env Var"` | The endpoint returned `"From Env Var"` | Environment variables beat the JSON files |
| `ApplicationName = ""` **with** `ValidateOnStart` | The app **refused to start**: `The ApplicationName field is required.` | Fail fast at deploy time |
| `ApplicationName = ""` **without** `ValidateOnStart` | The app started; the error appeared only when the endpoint was called | A real user would get a 500 |

### Task 6 — Request flow (the developer's write-up, reviewed)

**At startup (once)**

1. `Program.cs` runs its build phase: `AddControllers()`, `AddSingleton<IAppInfoService, AppInfoService>()`, and binds `AppInfoOptions`. Nothing is created yet — DI only knows **how** to create objects.
2. `app.Run()` starts Kestrel on :5080 and `ValidateOnStart` checks the `AppInfo` settings. Separately, `npm run dev` starts Vite on :5173.

**On each request**

3. Vite serves `index.html` → `main.tsx` → `App` → `SystemStatusPage` → `AppInfoCard`. The first render shows "Loading…".
4. `useEffect` calls `getAppInfo()` → `getJson()` → `fetch('/api/app-info')`.
5. The relative path goes to the page's own origin (:5173). The proxy rule forwards `/api` to :5080.
6. Kestrel → middleware pipeline → routing matches `GET` + `[Route("api/app-info")]` to `AppInfoController.Get()`.
7. DI creates a new controller for this request and injects the singleton `AppInfoService` (created once, on first use).
8. The service reads `IOptions<AppInfoOptions>` and `TimeProvider` and returns an `AppInfoDto`.
9. `Ok(dto)` → System.Text.Json → camelCase JSON → HTTP 200 → back through Vite.
10. `getJson()` checks `response.ok` and parses with `response.json()`.
11. `AppInfoCard` sets state to `success`; React re-renders and shows the values, with the server time in local time.

### Problems met and fixed

| Problem | Cause | Fix |
|---|---|---|
| `Microsoft.AspNetCore.Mvc.Testing` would not restore | Latest 11.0.0 targets .NET 11 | Pinned `--version 10.0.10` |
| NU1903 high-severity warning | `Microsoft.AspNetCore.OpenApi` pulled in vulnerable `Microsoft.OpenApi` 2.0.0 | Direct reference to 2.13.0 |
| CA1707 on test names | Analyzer dislikes underscores | Disabled for the Tests folder in `.editorconfig` |
| Test failed + CS9113 (TimeProvider experiment) | Service used `DateTimeOffset.UtcNow`, ignoring the injected clock | Reverted; learned about hidden static dependencies |
| CS1519 in `AppInfoController` | An assignment statement at class level | Used the primary-constructor parameter directly |
| HTTP 500 from `/api/app-info` | Controller asked for `AppInfoService` | Depend on `IAppInfoService` |
| `format:check` failed | Trailing spaces and quote style | `npm run format` |
| Card values had no labels | `<dl>` without `<dt>`/`<dd>`, inside a `<pre>` | Proper description-list markup |
| Error flash in dev (experiment) | Abort guard commented out | Restored `if (controller.signal.aborted) return` |

---

## 5. Q&A Notes

<details>
<summary><strong>Q1. What is <code>sealed</code>?</strong></summary>

```csharp
public sealed class AppInfoService { }
public class MyService : AppInfoService { }   // ❌ compile error CS0509
```

`sealed` means **no other class can inherit from this class**. JS/TS has no keyword for this.

Why make classes sealed by default:

- **Shows intent:** not designed for inheritance — use composition or an interface.
- **Safety:** nobody can change its behaviour by overriding methods.
- **Small speed gain:** the JIT knows there are no subclasses (devirtualization).
- The analyzer rule **CA1852** suggests sealing internal types with no subclasses.

</details>

<details>
<summary><strong>Q2. What is <code>record</code>? How is it different from <code>class</code> and <code>record struct</code>?</strong></summary>

```mermaid
flowchart LR
    subgraph CL["🏠 class — compares ADDRESSES"]
        c1["c1"] --> o1["📦 Name = Ann"]
        c2["c2"] --> o2["📦 Name = Ann"]
        n1["c1 == c2 → False ❌"]
    end
    subgraph RC["🔍 record — compares CONTENTS"]
        r1["r1"] --> p1["📦 Name = Ann"]
        r2["r2"] --> p2["📦 Name = Ann"]
        n2["r1 == r2 → True ✅"]
    end
```

```csharp
public record PersonRecord(string Name);    // one line generates a lot:
var r1 = new PersonRecord("Ann");
var r2 = r1 with { Name = "Bob" };          // copy + change, like { ...r1, name: "Bob" }
Console.WriteLine(r1);                      // PersonRecord { Name = Ann }
var (name) = r1;                            // deconstruct

public readonly record struct Coordinate(double Lat, double Lng);  // small value type
```

| | `class` | `record` (class) | `readonly record struct` |
|---|---|---|---|
| `==` compares | references | values | values |
| Lives on | heap | heap | stack / inline (copied on assignment) |
| Can be `null` | yes | yes | no (unless `Coordinate?`) |
| Positional properties | — | `{ get; init; }` immutable | `{ get; }` immutable (plain `record struct` is **mutable**) |
| Use for | services, **EF Core entities** | **DTOs**, API contracts | tiny values: coordinates, strongly typed IDs |

- ⚠️ `record struct Point(int X, int Y)` has **mutable** properties — almost always write `readonly record struct`.
- `record struct` is only worth it for small values (~16 bytes) created in large numbers; otherwise use `record`.
- **Why aren't EF Core entities records?** An entity's equality is its **`Id`**, and EF Core must track and change **the same instance**. Value equality and immutability fight that.

</details>

<details>
<summary><strong>Q3. How do I read a value from <code>IOptions&lt;T&gt;</code>?</strong></summary>

`IOptions<T>` is a **wrapper**. Step 1: get `.Value`. Step 2: read the property you need (see the tree in [2.7](#options-pattern-and-value)).

The extra `.Value` step exists because binding and validation are lazy, and it lets the framework offer `IOptionsSnapshot<T>` and `IOptionsMonitor<T>` variants.

| Wrong code | Result |
|---|---|
| `options.ToString()` / `options.Value.ToString()` | The type name, not the config values |
| `options.ApplicationName` | Compile error — use `.Value` first |
| A hard-coded `""` | The test fails, and config can no longer change the value |

</details>

<details>
<summary><strong>Q4. Is <code>options.Value</code> unboxing?</strong></summary>

```mermaid
flowchart LR
    subgraph ST["📚 Stack"]
        n["int n = 42"]
    end
    subgraph HP["🗄️ Heap"]
        b["📦 box holding 42"]
    end
    n -->|"object o = n<br/>BOXING: allocate + copy"| b
    b -->|"int m = (int)o<br/>UNBOXING: check + copy back"| m["int m = 42"]
```

**No.** Boxing only happens between a **value type** (`int`, `struct`) and `object` / an interface. `AppInfoOptions` is a class, `.Value` is a normal property returning a reference, and `IOptions<T>` requires `where T : class`. **Generics avoid boxing** (`List<int>`, not `ArrayList`).

</details>

<details>
<summary><strong>Q5. Why inject <code>TimeProvider</code> instead of <code>DateTime.UtcNow</code>?</strong></summary>

```text
DateTime.UtcNow / DateTimeOffset.UtcNow
   → hidden dependency, hard-wired to the system clock
   → different result on every run
   → a test cannot check "returned time == a known value"

TimeProvider (injected)
   → explicit dependency, visible in the constructor
   → production: TimeProvider.System (real clock)
   → tests: FixedTimeProvider (fixed clock)
```

Switching to `DateTimeOffset.UtcNow` does **not** help — only the return type changes. Chapter 6 needs "due yesterday → overdue" tests, which are impossible (or **flaky**) without control over "now".

</details>

<details>
<summary><strong>Q6. Unit test vs integration test?</strong></summary>

See [2.12](#212-unit-test-vs-integration-test). `AppInfoServiceTests` checks **logic** with hand-made dependencies. `AppInfoEndpointTests` runs the real `Program.cs` on an in-memory TestServer and checks **wiring** (DI, routing, camelCase JSON). They complement each other.

</details>

<details>
<summary><strong>Q7. Why depend on <code>IAppInfoService</code>, not <code>AppInfoService</code>?</strong></summary>

The DI container is like a dictionary: the **key** is the registered type. `AppInfoService` was not a key → `InvalidOperationException` → 500.

1. **Testability** — a test can pass a fake.
2. **Loose coupling** — know *what*, not *how*.
3. **Swap implementations** by changing one line in `Program.cs` (e.g. a cached or logging decorator).
4. **Dependency Inversion** (the "D" in SOLID).
5. **Layer boundary** — only the composition root knows the concrete class.
6. **Smaller blast radius** when the implementation changes.

**Nuance:** an interface with one implementation is sometimes called "ceremony", but it is the common .NET default — mocking libraries can only fake interfaces or `virtual` members. Skip interfaces for DTOs and simple value types.

</details>

<details>
<summary><strong>Q8. What does <code>Promise&lt;AppInfo&gt;</code> mean?</strong></summary>

A TypeScript **generic**: `Promise` is the box, `AppInfo` is what's inside when it resolves.

| TypeScript | C# |
|---|---|
| `Promise<AppInfo>` | `Task<AppInfoDto>` |
| `Promise<void>` | `Task` |
| `async function f(): Promise<T>` | `async Task<T> FAsync()` |
| `Array<T>` / `T[]` | `List<T>` |

⚠️ TS types are **erased at runtime**, so `as T` in `getJson<T>` checks nothing. C# generics still exist at runtime. Chapter 5 adds runtime validation with Zod.

</details>

<details>
<summary><strong>Q9. What is <code>getJson</code> and why use it?</strong></summary>

A shared wrapper around `fetch` that does what every GET needs: sends `Accept: application/json` and the `signal`; **checks `response.ok`** (because `fetch` resolves on 404/500); throws an `ApiError` with the status; parses JSON as `T`. One place for HTTP and error handling — the same split as Controller (HTTP) vs Service (logic).

</details>

<details>
<summary><strong>Q10. What is <code>signal</code> and why use it?</strong></summary>

An `AbortSignal` that lets you **cancel a request still running**. `AbortController` is the remote control; `controller.signal` goes to `fetch`. In React, a component can unmount before the response arrives; without cancelling you waste work and a late old response can overwrite newer state (a **race condition**). Pass the signal **all the way down**: component → `getAppInfo` → `getJson` → `fetch` (C#: Controller → Service → EF Core).

</details>

<details>
<summary><strong>Q11. What is DRY?</strong></summary>

**Don't Repeat Yourself** — each piece of **knowledge** has one source of truth (`getJson`, `AppInfoOptions.SectionName`, `Directory.Build.props`). ⚠️ DRY is about duplicated **knowledge**, not code that just **looks** the same. If two pieces change for different reasons, keep them apart. **Rule of Three:** abstract on the third copy — a wrong abstraction is worse than duplication.

</details>

<details>
<summary><strong>Q12. Why check <code>controller.signal.aborted</code> in <code>catch</code>?</strong></summary>

```mermaid
sequenceDiagram
    participant R as ⚛️ React StrictMode (dev)
    participant E as 🪝 useEffect
    participant A as 📡 Request A
    participant B as 📡 Request B
    R->>E: mount 1
    E->>A: start A
    R->>E: unmount → cleanup
    E-->>A: abort()
    R->>E: mount 2
    E->>B: start B
    A-->>E: rejects with AbortError ❌
    Note over E: no guard → setState(error) → error FLASH<br/>with guard → ignore
    B-->>E: data ✅ → setState(success)
```

Cleanup calls `abort()` → `fetch` **rejects** → `catch` runs. Without the guard, a request **you cancelled on purpose** looks like a real error. **Try it:** comment out the guard, set DevTools → Network to **Slow 4G**, reload, and watch the error flash and the **canceled** request.

</details>

---

## 6. Self-Test and Interview Questions

> Answer out loud first, then open the answer. ⭐ = asked in the knowledge check or a likely interview question.

<details>
<summary>⭐ 1. Walk me through what happens when React calls <code>GET /api/app-info</code>.</summary>

Effect → `getAppInfo` → `getJson` → `fetch('/api/app-info')` → Vite proxy (:5173 → :5080) → Kestrel → middleware → routing → DI creates the controller and injects the singleton service → service reads `IOptions` + `TimeProvider` → `AppInfoDto` → `Ok(dto)` → camelCase JSON, 200 → `response.ok` → `response.json()` → `setState` → re-render.

</details>

<details>
<summary>2. Why a modular monolith and not microservices?</summary>

One process: no network calls between modules, no distributed transactions, simple deploys and debugging. Layers are still enforced by project references. The cost — no independent scaling or deploys — doesn't matter for an MVP and a small team.

</details>

<details>
<summary>⭐ 3. What does <code>Program.cs</code> do? What if <code>app.MapControllers()</code> is deleted?</summary>

It's the composition root. Phase 1: load config, register services. `builder.Build()` locks the container. Phase 2: middleware and endpoints, then `app.Run()`. Without `MapControllers` it compiles and starts, but controller routes return **404**.

</details>

<details>
<summary>⭐ 4. A PM wants <code>" (Weekend)"</code> added to the label on weekends. Where does it go? How do you test it?</summary>

The **service** — business logic, unit testable without HTTP. Use the injected `TimeProvider`, pass a frozen clock, and use `[Theory]` + `[InlineData]` for Saturday, Sunday, Friday 23:59 and Monday. Ask **which time zone** defines "weekend".

</details>

<details>
<summary>⭐ 5. Explain Singleton, Scoped and Transient. What is a captive dependency?</summary>

Singleton: one per app. Scoped: one per HTTP request (e.g. `DbContext`). Transient: new on every injection. A captive dependency is a longer-lived service holding a shorter-lived one — e.g. a Singleton holding a Scoped `DbContext`, shared across concurrent requests. Fix: make the service Scoped, or use `IDbContextFactory<T>` / `IServiceScopeFactory`.

</details>

<details>
<summary>⭐ 6. A colleague adds a Scoped <code>LexFlowDbContext</code> to the Singleton <code>AppInfoService</code>, gets an error and turns off scope validation. What was the error? Why is that bad?</summary>

`Cannot consume scoped service 'LexFlowDbContext' from singleton 'IAppInfoService'.` Turning validation off hides the captive dependency until production: one `DbContext` shared by concurrent requests → not thread-safe, random exceptions, stale or leaked data.

</details>

<details>
<summary>7. Does startup DI validation catch a controller asking for an unregistered service?</summary>

No. Controllers aren't registered as services, so their constructors aren't checked. It fails as a 500 on the first request, in every environment.

</details>

<details>
<summary>⭐ 8. What is the configuration priority order? What does <code>ValidateOnStart</code> give you?</summary>

`appsettings.json` → `appsettings.{Environment}.json` → user secrets (Development) → environment variables (`__`) → command-line args. Later wins. `ValidateOnStart` makes bad config stop the app at startup instead of returning 500 to users later.

</details>

<details>
<summary>⭐ 9. Staging shows <code>environmentLabel = "Default"</code>. Why? Two fixes?</summary>

`launchSettings.json` is local only. With no `ASPNETCORE_ENVIRONMENT`, the server runs as **Production**, so only `appsettings.json` applies. Fix ① env var `AppInfo__EnvironmentLabel=Staging`; ② `appsettings.Staging.json` + `ASPNETCORE_ENVIRONMENT=Staging`.

</details>

<details>
<summary>⭐ 10. In DevTools, is the request URL on :5173 or :5080? Why?</summary>

:5173. The URL is relative, so the browser calls the page's origin; Vite forwards `/api` to :5080. Same origin → no CORS locally.

</details>

<details>
<summary>⭐ 11. Does <code>fetch</code> reject on 500? What is <code>getJson</code> for?</summary>

No — `fetch` only rejects on network failure. `getJson` is the one shared place that checks `response.ok`, throws `ApiError`, and parses JSON.

</details>

<details>
<summary>⭐ 12. Unit test vs integration test — using the project's tests.</summary>

`AppInfoServiceTests` creates the service with `new` and fake dependencies → checks logic, fast. `AppInfoEndpointTests` runs the real `Program.cs` on an in-memory TestServer → checks wiring (DI, routing, JSON).

</details>

<details>
<summary>⭐ 13. Staging: health is 200 but <code>/api/app-info</code> is 500. How do you investigate?</summary>

Logs and stack trace first. Health works → the app started → not a `ValidateOnStart` error. Top suspect: a DI registration (`Unable to resolve service`). Then an exception inside the service. `curl` the API directly to split API vs proxy/frontend.

</details>

<details>
<summary>14. How do you manage secrets across environments?</summary>

Never in `appsettings.json` or Git. Local: user secrets. Cloud: environment variables or a secrets manager (AWS Secrets Manager, Chapter 9).

</details>

### Knowledge assessment (from the chapter review)

| Topic | Level |
|---|---|
| `Program.cs` phases, `MapControllers` | 🟢 Confident |
| Controller vs Service | 🟢 Confident |
| `TimeProvider` / deterministic tests | 🟢 Confident |
| DI lifetimes / captive dependency | 🟢 Confident |
| Depending on interfaces | 🟡 Developing |
| Unit vs integration tests | 🟡 Developing |
| `AbortController` in React effects | 🟡 Developing |
| Request flow | 🟡 Developing |
| Configuration priority / environments | 🟡 Developing |
| Production troubleshooting | 🟡 Developing |

**Follow-up practice:** run the API with `--no-launch-profile` and with `ASPNETCORE_ENVIRONMENT=Staging`; remove the `IAppInfoService` registration and find the cause in the log; build the optional "(Weekend)" rule with a `[Theory]` test.

---

## 7. Reference Links

**ASP.NET Core**

- [Dependency injection (lifetimes, scope validation)](https://learn.microsoft.com/aspnet/core/fundamentals/dependency-injection)
- [Configuration](https://learn.microsoft.com/aspnet/core/fundamentals/configuration/)
- [Options pattern](https://learn.microsoft.com/aspnet/core/fundamentals/configuration/options)
- [Environments](https://learn.microsoft.com/aspnet/core/fundamentals/environments)
- [Middleware](https://learn.microsoft.com/aspnet/core/fundamentals/middleware/)
- [Controller-based web APIs](https://learn.microsoft.com/aspnet/core/web-api/)
- [OpenAPI in ASP.NET Core](https://learn.microsoft.com/aspnet/core/fundamentals/openapi/overview)
- [Integration tests](https://learn.microsoft.com/aspnet/core/test/integration-tests)

**C# and .NET**

- [TimeProvider](https://learn.microsoft.com/dotnet/standard/datetime/timeprovider-overview)
- [Records](https://learn.microsoft.com/dotnet/csharp/fundamentals/types/records)
- [Structure types](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/struct)
- [`sealed` modifier](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/sealed)
- [Boxing and unboxing](https://learn.microsoft.com/dotnet/csharp/programming-guide/types/boxing-and-unboxing)

**Frontend**

- [TypeScript generics](https://www.typescriptlang.org/docs/handbook/2/generics.html)
- [Using fetch and `response.ok`](https://developer.mozilla.org/docs/Web/API/Fetch_API/Using_Fetch)
- [AbortController](https://developer.mozilla.org/docs/Web/API/AbortController)
- [Vite `server.proxy`](https://vite.dev/config/server-options#server-proxy)
- [React effects and cleanup](https://react.dev/learn/synchronizing-with-effects)

**Project files**

- [ch01-summary.md](ch01-summary.md) · [system-overview.md](../architecture/system-overview.md) · [architectural-decisions.md](../decisions/architectural-decisions.md) · [progress.md](progress.md)
