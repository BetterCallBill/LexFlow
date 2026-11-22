# LexFlow

**English:** Legal matter and deadline management — a learning-first full-stack project (React + TypeScript, ASP.NET Core 10, EF Core, SQL Server, AWS). All client and matter data is fictional. LexFlow does not calculate legally required deadlines.

**中文：** 法律案件与期限管理系统——一个以学习为主的全栈项目（React + TypeScript、ASP.NET Core 10、EF Core、SQL Server、AWS）。所有客户和案件数据均为虚构。LexFlow 不会自动计算法定期限。

> **Status / 状态:** Chapter 1 — Project Setup: **Completed** / 第 1 章——项目搭建：**已完成**。Chapter 2 — Database & EF Core: **in progress** / 第 2 章——数据库与 EF Core：**进行中**。See / 见 [docs/learning/progress.md](docs/learning/progress.md).

---

## Prerequisites / 前置条件

| Tool / 工具 | Version used / 使用版本 |
|---|---|
| .NET SDK | 10.0.x (pinned in `backend/global.json` / 在 `backend/global.json` 中固定) |
| Node.js | 26.x |
| npm | 11.x |
| Docker | Needed from Chapter 2 for SQL Server / Chapter 2 起用于运行 SQL Server |

---

## Run locally / 本地运行

**English:** First start SQL Server and give the API its connection string (one-time setup, details in [ch02-guide.md § F0](docs/learning/ch02-guide.md)). Then use two terminals — one for the API, one for the React app.
**中文：** 先启动 SQL Server，并为 API 设置连接字符串（一次性设置，详见 [ch02-guide.md § F0](docs/learning/ch02-guide.md)）。然后打开两个终端——一个运行 API，一个运行 React 应用。

```bash
# Repo root / 仓库根目录 — SQL Server on localhost:1433
cp .env.example .env            # then set your own MSSQL_SA_PASSWORD / 设置自己的密码
docker compose up -d
cd backend
dotnet tool restore
dotnet user-secrets set "ConnectionStrings:LexFlow" \
  "Server=localhost,1433;Database=LexFlow;User Id=sa;Password=<from .env>;TrustServerCertificate=True" \
  --project LexFlow.Api
dotnet ef database update --project LexFlow.Infrastructure --startup-project LexFlow.Api
```

```bash
# Terminal 1 / 终端 1 — API on http://localhost:5080
cd backend
dotnet run --project LexFlow.Api
```

```bash
# Terminal 2 / 终端 2 — React on http://localhost:5173
cd frontend
npm install
npm run dev
```

**English:** Open http://localhost:5173. API docs (Development only): http://localhost:5080/scalar
**中文：** 打开 http://localhost:5173。API 文档（仅 Development 环境）：http://localhost:5080/scalar

---

## Checks / 检查

```bash
cd backend  && dotnet build && dotnet test && dotnet format --verify-no-changes
cd frontend && npm run typecheck && npm run lint && npm run format:check && npm run build
```

**English:** Run these before every commit.
**中文：** 每次 commit 前运行这些检查。

---

## Repository layout / 仓库结构

```text
backend/    ASP.NET Core solution (Api, Application, Domain, Infrastructure, Tests)
frontend/   React + TypeScript + Vite + Tailwind CSS
docs/       Architecture, decisions, learning notes / 架构、决策、学习笔记
```

**English:** See [docs/architecture/system-overview.md](docs/architecture/system-overview.md) for the architecture.
**中文：** 架构说明见 [docs/architecture/system-overview.md](docs/architecture/system-overview.md)。
