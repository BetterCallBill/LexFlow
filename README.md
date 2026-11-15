# LexFlow

Legal matter and deadline management — a learning-first full-stack project
(React + TypeScript, ASP.NET Core 10, EF Core, SQL Server, AWS).

All client and matter data is fictional. LexFlow does not calculate legally prescribed deadlines.

> Status: **Chapter 1 — Project Setup** in progress. See [docs/learning/progress.md](docs/learning/progress.md).

## Prerequisites

| Tool | Version used |
|---|---|
| .NET SDK | 10.0.x (pinned in `backend/global.json`) |
| Node.js | 26.x |
| npm | 11.x |
| Docker | Needed from Chapter 2 (SQL Server) |

## Run locally

Two terminals:

```bash
# Terminal 1 — API on http://localhost:5080
cd backend
dotnet run --project LexFlow.Api
```

```bash
# Terminal 2 — React on http://localhost:5173
cd frontend
npm install
npm run dev
```

Open http://localhost:5173. API docs (Development only): http://localhost:5080/scalar

## Checks

```bash
cd backend  && dotnet build && dotnet test && dotnet format --verify-no-changes
cd frontend && npm run typecheck && npm run lint && npm run format:check && npm run build
```

## Repository layout

```text
backend/    ASP.NET Core solution (Api, Application, Domain, Infrastructure, Tests)
frontend/   React + TypeScript + Vite + Tailwind CSS
docs/       Architecture, decisions, learning notes
```

See [docs/architecture/system-overview.md](docs/architecture/system-overview.md).
