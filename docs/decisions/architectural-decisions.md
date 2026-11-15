# Architectural Decisions

Lightweight ADR log. Each entry: context → decision → trade-offs.

---

## ADR-001 — Repository root is the project root

**Context:** The plan suggests a `lexflow/` top-level folder. The workspace folder is already `LexFlow/`.

**Decision:** Use the existing folder as the repository root, with `backend/`, `frontend/` and `docs/` directly inside.

**Trade-offs:** One less nesting level. No functional difference.

---

## ADR-002 — Layered modular monolith with four projects

**Context:** Need clear separation of HTTP, use cases, domain and persistence without microservice overhead.

**Decision:** `LexFlow.Api` → `LexFlow.Application` → `LexFlow.Domain`, with `LexFlow.Infrastructure` implementing Application interfaces. One deployable process.

**Trade-offs:**
- (+) Compiler enforces dependency direction (Domain cannot reference EF Core).
- (+) Single deployment, single database, simple transactions.
- (−) More projects/ceremony than a single-project API; `Domain` and `Infrastructure` are empty until Chapter 2.
- Alternative considered: a single project with folders. Simpler, but layering is only by convention.

---

## ADR-003 — Controllers instead of Minimal APIs

**Context:** ASP.NET Core supports both MVC controllers and Minimal APIs.

**Decision:** Use controllers (`[ApiController]`), as listed in the plan.

**Trade-offs:** (+) Familiar in enterprise codebases and interviews; built-in model validation and conventions. (−) Slightly more boilerplate than Minimal APIs.

---

## ADR-004 — OpenAPI via Microsoft.AspNetCore.OpenApi + Scalar UI

**Context:** Since .NET 9 the Web API template no longer includes Swashbuckle/Swagger UI. It generates the OpenAPI document with `Microsoft.AspNetCore.OpenApi` but ships no UI.

**Decision:** Built-in OpenAPI document generation (`/openapi/v1.json`) plus `Scalar.AspNetCore` for the interactive UI (`/scalar`). Development only.

**Trade-offs:** (+) Uses the Microsoft-maintained generator. (−) Third-party UI dependency. Swashbuckle remains a valid alternative.

**Note:** `Microsoft.AspNetCore.OpenApi` 10.0.10 pulled a vulnerable transitive `Microsoft.OpenApi` 2.0.0 (GHSA-v5pm-xwqc-g5wc). Pinned a direct reference to `Microsoft.OpenApi` 2.13.0 to override it.

---

## ADR-005 — Vite dev proxy instead of CORS for local development

**Context:** The SPA runs on :5173 and the API on :5080 — different origins.

**Decision:** Configure Vite's `server.proxy` so the browser calls same-origin `/api/*`. No CORS policy is configured in the API yet.

**Trade-offs:** (+) Frontend code uses relative URLs that also work behind a reverse proxy in production. (−) Hides CORS locally; Chapter 9 must add a restricted CORS policy (or same-origin hosting) for AWS.

---

## ADR-006 — Target .NET 10 (LTS) even though .NET 11 is available

**Context:** NuGet's latest `Microsoft.AspNetCore.*` / `Microsoft.Extensions.*` packages are 11.x, which target `net11.0`.

**Decision:** Stay on `net10.0` per the plan; pin Microsoft packages to `10.0.x`. `global.json` pins SDK 10.0 with `latestFeature` roll-forward.

**Trade-offs:** (+) LTS support window; matches plan and most job descriptions. (−) Must pin versions explicitly when adding packages (`--version 10.0.x`).

---

## ADR-007 — oxlint + Prettier for the frontend

**Context:** The current `create-vite` React template ships oxlint (Rust-based) instead of ESLint.

**Decision:** Keep oxlint for linting; add Prettier for formatting.

**Trade-offs:** (+) Very fast, zero-config React/TS rules. (−) Smaller plugin ecosystem than ESLint; revisit if a needed rule is missing.
