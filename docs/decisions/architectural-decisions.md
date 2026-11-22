# Architectural Decisions / 架构决策记录

> **English:** A light ADR (Architecture Decision Record) log. Each entry: context → decision → trade-offs. Simple English first, then Chinese.
> **中文：** 轻量级 ADR（架构决策记录）。每条包括：背景 → 决策 → 权衡。先英文，后中文。

---

## ADR-001 — The repository root is the project root / 仓库根目录即项目根目录

**English**

- **Context:** The plan suggests a top-level `lexflow/` folder, but the workspace folder is already `LexFlow/`.
- **Decision:** Use the existing folder as the repository root, with `backend/`, `frontend/` and `docs/` directly inside.
- **Trade-offs:** One less folder level. No difference in how anything works.

**中文**

- **背景：** 计划建议使用顶层 `lexflow/` 文件夹，但工作区文件夹本身已是 `LexFlow/`。
- **决策：** 直接把现有文件夹作为仓库根目录，`backend/`、`frontend/`、`docs/` 放在其中。
- **权衡：** 少一层目录嵌套，功能上没有区别。

---

## ADR-002 — Layered modular monolith with four projects / 四个项目的分层模块化单体

**English**

- **Context:** We need a clear split between HTTP, use cases, domain and persistence, without the extra cost of microservices.
- **Decision:** `LexFlow.Api` → `LexFlow.Application` → `LexFlow.Domain`, with `LexFlow.Infrastructure` implementing Application interfaces. One deployable process.
- **Trade-offs:**
  - (+) The compiler enforces the dependency direction (Domain cannot use EF Core).
  - (+) One deployment, one database, simple transactions.
  - (−) More projects and setup than a single-project API. `Domain` and `Infrastructure` stay empty until Chapter 2.
  - Alternative considered: one project with folders. Simpler, but the layers are only kept by convention, not by the compiler.

**中文**

- **背景：** 需要清晰地分离 HTTP、用例、领域和持久化，同时不引入 microservices 的额外成本。
- **决策：** `LexFlow.Api` → `LexFlow.Application` → `LexFlow.Domain`，`LexFlow.Infrastructure` 实现 Application 中定义的 interface。只有一个可部署的进程。
- **权衡：**
  - (+) 编译器强制依赖方向（Domain 无法引用 EF Core）。
  - (+) 一次部署、一个数据库、事务简单。
  - (−) 比单项目 API 多一些项目和配置；`Domain` 和 `Infrastructure` 在 Chapter 2 之前是空的。
  - 考虑过的替代方案：单项目 + 文件夹。更简单，但分层只靠约定，编译器不检查。

---

## ADR-003 — Controllers instead of Minimal APIs / 使用 Controllers 而不是 Minimal APIs

**English**

- **Context:** ASP.NET Core supports both MVC controllers and Minimal APIs.
- **Decision:** Use controllers (`[ApiController]`), as the plan says.
- **Trade-offs:** (+) Common in enterprise codebases and interviews; built-in model validation and conventions. (−) A bit more boilerplate than Minimal APIs.

**中文**

- **背景：** ASP.NET Core 同时支持 MVC controllers 和 Minimal APIs。
- **决策：** 按计划使用 controllers（`[ApiController]`）。
- **权衡：** (+) 企业代码库和面试中常见；自带 model validation 和约定。(−) 比 Minimal APIs 多一些样板代码。

---

## ADR-004 — OpenAPI via Microsoft.AspNetCore.OpenApi + Scalar UI / 使用内置 OpenAPI + Scalar UI

**English**

- **Context:** Since .NET 9 the Web API template no longer includes Swashbuckle / Swagger UI. It generates the OpenAPI document with `Microsoft.AspNetCore.OpenApi` but has no UI.
- **Decision:** Use the built-in OpenAPI document (`/openapi/v1.json`) plus `Scalar.AspNetCore` for the interactive UI (`/scalar`). Development only.
- **Trade-offs:** (+) The generator is maintained by Microsoft. (−) The UI is a third-party dependency. Swashbuckle is still a valid alternative.
- **Security note:** `Microsoft.AspNetCore.OpenApi` 10.0.10 brought in a vulnerable `Microsoft.OpenApi` 2.0.0 (GHSA-v5pm-xwqc-g5wc). We added a direct reference to `Microsoft.OpenApi` 2.13.0 to override it.

**中文**

- **背景：** 从 .NET 9 开始，Web API 模板不再包含 Swashbuckle / Swagger UI。它用 `Microsoft.AspNetCore.OpenApi` 生成 OpenAPI 文档，但没有 UI。
- **决策：** 使用内置 OpenAPI 文档（`/openapi/v1.json`），加上 `Scalar.AspNetCore` 提供交互式 UI（`/scalar`）。仅在 Development 环境启用。
- **权衡：** (+) 生成器由 Microsoft 维护。(−) UI 是第三方依赖。Swashbuckle 仍是可行的替代方案。
- **安全说明：** `Microsoft.AspNetCore.OpenApi` 10.0.10 间接引入了有漏洞的 `Microsoft.OpenApi` 2.0.0（GHSA-v5pm-xwqc-g5wc）。我们直接引用 `Microsoft.OpenApi` 2.13.0 来覆盖它。

---

## ADR-005 — Vite dev proxy instead of CORS for local development / 本地开发用 Vite proxy 而不是 CORS

**English**

- **Context:** The SPA runs on port 5173 and the API on port 5080 — different origins.
- **Decision:** Configure Vite's `server.proxy` so the browser calls same-origin `/api/*`. No CORS policy in the API yet.
- **Trade-offs:** (+) Frontend code uses relative URLs, which also work behind a reverse proxy in production. (−) It hides CORS locally; Chapter 9 must add a restricted CORS policy (or same-origin hosting) for AWS.

**中文**

- **背景：** SPA 运行在 5173 端口，API 运行在 5080 端口——不同源（origin）。
- **决策：** 配置 Vite 的 `server.proxy`，让浏览器调用同源的 `/api/*`。API 暂不配置 CORS。
- **权衡：** (+) 前端代码使用相对 URL，在生产环境的反向代理后同样适用。(−) 本地看不到 CORS 问题；Chapter 9 部署到 AWS 时必须加上受限的 CORS 策略（或同源托管）。

---

## ADR-006 — Target .NET 10 (LTS) even though .NET 11 exists / 坚持 .NET 10（LTS）

**English**

- **Context:** The newest `Microsoft.AspNetCore.*` / `Microsoft.Extensions.*` packages on NuGet are 11.x, which target `net11.0`.
- **Decision:** Stay on `net10.0`, as the plan says; pin Microsoft packages to `10.0.x`. `global.json` pins SDK 10.0 with `latestFeature` roll-forward.
- **Trade-offs:** (+) Long-term support; matches the plan and most job descriptions. (−) You must pin versions when adding packages (`--version 10.0.x`).

**中文**

- **背景：** NuGet 上最新的 `Microsoft.AspNetCore.*` / `Microsoft.Extensions.*` 包是 11.x，目标框架为 `net11.0`。
- **决策：** 按计划保持 `net10.0`；Microsoft 包固定为 `10.0.x`。`global.json` 固定 SDK 10.0，并允许 `latestFeature` 前滚。
- **权衡：** (+) 长期支持（LTS），与计划和大多数职位要求一致。(−) 添加包时必须显式指定版本（`--version 10.0.x`）。

---

## ADR-007 — oxlint + Prettier for the frontend / 前端使用 oxlint + Prettier

**English**

- **Context:** The current `create-vite` React template ships oxlint (written in Rust) instead of ESLint.
- **Decision:** Keep oxlint for linting; add Prettier for formatting.
- **Trade-offs:** (+) Very fast, React/TS rules with no setup. (−) Fewer plugins than ESLint; revisit if we need a missing rule.

**中文**

- **背景：** 当前 `create-vite` 的 React 模板使用 oxlint（Rust 编写）而不是 ESLint。
- **决策：** 保留 oxlint 做 lint，增加 Prettier 做格式化。
- **权衡：** (+) 非常快，React/TS 规则开箱即用。(−) 插件生态比 ESLint 小；如果缺少需要的规则再重新评估。

---

## ADR-008 — Bilingual documentation / 双语文档

**English**

- **Context:** The developer learns best with simple English explanations followed by Chinese.
- **Decision:** All docs under `docs/`, plus `README.md` and `AGENTS.md`, are bilingual: simple English first, then Chinese. Code, identifiers, code comments and commit messages stay in English.
- **Trade-offs:** (+) Builds technical English for interviews while keeping full understanding. (−) Docs are about twice as long and both languages must be kept in sync.

**中文**

- **背景：** 开发者在"先简单英文、后中文"的讲解方式下学习效果最好。
- **决策：** `docs/` 下所有文档以及 `README.md`、`AGENTS.md` 都采用双语：先简单英文，后中文。代码、标识符、代码注释和 commit message 保持英文。
- **权衡：** (+) 在完整理解的同时，锻炼面试所需的技术英语。(−) 文档长度约翻倍，且两种语言需要保持同步。

---

## ADR-009 — Add Chapter 11: AI Features (concepts + design only) / 新增第 11 章：AI 功能（只学概念和设计）

**English**

- **Context:** The developer wants to learn RAG, embedding fine-tuning, LLMs and prompt engineering. `PROJECT_PLAN.md` §7 lists "AI document analysis" as an optional enhancement, allowed only after the mandatory MVP is done.
- **Decision:**
  - Add **Chapter 11 — AI Features** after Chapter 10. Chapters 1–10 do not change. `PROJECT_PLAN.md` is not edited; this ADR records the change.
  - **Concepts and design only — no AI code in the project.** The chapter teaches the four techniques and how each one would apply to LexFlow. The output is a design document (`docs/architecture/ai-design.md`), a knowledge check and the summary.
  - Example uses to design: "Ask this matter" (RAG with citations over fictional notes), a matter status summary (prompt engineering), and suggested deadlines pulled from text that a **human must confirm** (LexFlow must never decide legal deadlines by itself).
  - Fine-tuning embeddings: learn when it is worth it and how to measure it (recall@k, MRR). No training.
- **Trade-offs:**
  - (+) Protects the core .NET / SQL / testing exercises. RAG builds on what Chapters 2–6 create (entities, queries, async, cancellation).
  - (+) No API keys, API costs or new infrastructure.
  - (−) No working AI feature to demo. The developer can explain the design and trade-offs, but not show it running. Building it later needs a new decision.
  - Progress now counts 11 chapters instead of 10.
- **Rules if this is ever built:** fictional data only (text is sent to an external API); answers must cite sources; deadline suggestions need human confirmation.

**中文**

- **背景：** 开发者想学习 RAG、embedding fine-tuning、LLM 和 prompt engineering。`PROJECT_PLAN.md` §7 把 "AI document analysis" 列为可选增强，只能在 mandatory MVP 完成后做。
- **决策：**
  - 在 Chapter 10 之后新增 **Chapter 11 — AI Features**。Chapter 1–10 不变。不修改 `PROJECT_PLAN.md`，变更记录在本 ADR 中。
  - **只学概念和设计——项目中不写 AI 代码。** 本章讲解这四项技术以及它们在 LexFlow 中如何应用。产出是设计文档（`docs/architecture/ai-design.md`）、knowledge check 和 summary。
  - 要设计的示例功能："Ask this matter"（基于虚构笔记、带引用的 RAG）、matter 状态摘要（prompt engineering）、从文本中提取期限建议并**必须由人确认**（LexFlow 绝不能自行认定法定期限）。
  - Fine-tuning embeddings：学习什么时候值得做、如何衡量效果（recall@k、MRR）。不做训练。
- **权衡：**
  - (+) 保护 .NET / SQL / 测试这些核心练习。RAG 建立在 Chapter 2–6 的成果之上（entity、查询、async、cancellation）。
  - (+) 不需要 API key、API 费用或新的基础设施。
  - (−) 没有可演示的 AI 功能。开发者能讲清设计和 trade-off，但无法现场运行。以后要实现需要重新决策。
  - 进度改为按 11 章计算，而不是 10 章。
- **如果将来要实现的规则：** 只用虚构数据（文本会发送到外部 API）；回答必须引用来源；期限建议必须经人工确认。

---

## ADR-010 — Local SQL Server 2022 in Docker; connection string in user secrets / 本地 Docker 运行 SQL Server 2022；连接字符串放在 user secrets

**English**

- **Context:** Chapter 2 needs SQL Server locally. The machine is Apple Silicon (arm64); Microsoft only ships the SQL Server image for x64. Azure SQL Edge (the old arm64 option) is retired. Chapter 9 deploys to Amazon RDS for SQL Server.
- **Decision:**
  - `compose.yaml` runs `mcr.microsoft.com/mssql/server:2022-latest` (Developer edition) with `platform: linux/amd64`, emulated by Rosetta in Docker Desktop. Verified: healthy in ~25 s.
  - The port is bound to `127.0.0.1` only. Data is kept in a named volume.
  - The `sa` password lives in the git-ignored `.env` file (`.env.example` is committed).
  - The API reads `ConnectionStrings:LexFlow` from **user secrets** locally and from the `ConnectionStrings__LexFlow` environment variable in AWS. `Program.cs` fails at startup when it is missing.
  - `dotnet-ef` is pinned in a local tool manifest (`backend/dotnet-tools.json`) so CI uses the same version.
- **Trade-offs:**
  - (+) Same engine family as production (RDS); real constraints, real SQL, real execution plans.
  - (−) Emulation is slower than native and uses more memory. The first start takes longer.
  - (−) Locally the app connects as `sa` (full admin). Acceptable on a laptop only; Chapter 9 uses a least-privilege login.
  - (−) Tests and the API now need the secret to start. CI (Chapter 9) must set the environment variable and run a SQL Server service container.
  - Alternatives considered: SQLite (different SQL dialect and behaviour), PostgreSQL (not the target stack), SQL Server 2025 image (newer than what RDS commonly offers today).

**中文**

- **背景：** Chapter 2 需要本地 SQL Server。机器是 Apple Silicon（arm64），而微软只提供 x64 的 SQL Server 镜像；以前的 arm64 方案 Azure SQL Edge 已退役。Chapter 9 部署到 Amazon RDS for SQL Server。
- **决策：**
  - `compose.yaml` 运行 `mcr.microsoft.com/mssql/server:2022-latest`（Developer 版），设置 `platform: linux/amd64`，由 Docker Desktop 的 Rosetta 模拟运行。已验证：约 25 秒后 healthy。
  - 端口只绑定 `127.0.0.1`；数据保存在命名 volume 中。
  - `sa` 密码放在 git-ignored 的 `.env` 文件中（提交的是 `.env.example`）。
  - API 在本地从 **user secrets** 读取 `ConnectionStrings:LexFlow`，在 AWS 中从环境变量 `ConnectionStrings__LexFlow` 读取。缺失时 `Program.cs` 在启动时直接失败。
  - `dotnet-ef` 固定在本地工具清单（`backend/dotnet-tools.json`）中，CI 使用相同版本。
- **权衡：**
  - (+) 与生产环境（RDS）同一数据库引擎；真实的约束、SQL 和执行计划。
  - (−) 模拟运行比原生慢、占用更多内存；首次启动更久。
  - (−) 本地应用以 `sa`（完全管理员）连接。只在笔记本上可以接受；Chapter 9 使用最小权限的登录账号。
  - (−) 测试和 API 现在需要这个机密才能启动。CI（Chapter 9）必须设置环境变量并运行 SQL Server service container。
  - 考虑过的替代方案：SQLite（SQL 方言和行为不同）、PostgreSQL（不是目标技术栈）、SQL Server 2025 镜像（比 RDS 目前常见的版本新）。

---

## ADR-011 — Data type choices: `int` identity keys, `DateOnly` dates, `DateTimeOffset` timestamps / 数据类型选择

**English**

- **Context:** Every table needs a primary key, and the schema stores both calendar dates (deadlines) and points in time (audit events).
- **Decision:**
  - Primary keys are `int` with SQL Server `IDENTITY`. `Matter.Reference` is a separate unique business key.
  - `Deadline.DueDate` and `MatterTask.DueDate` are `DateOnly` → SQL `date`. A legal deadline is a calendar day, not an instant.
  - `CreatedAt`, `UpdatedAt`, `OccurredAt` are `DateTimeOffset` (UTC) → SQL `datetimeoffset`.
- **Trade-offs:**
  - (+) `int` keys are small, readable in SQL, and grow in order (good for the clustered index).
  - (−) `int` ids are guessable in URLs (`/api/matters/5`). Authorization (optional enhancement) must not depend on ids being secret. `Guid` keys avoid this but are 16 bytes, and random GUIDs fragment the clustered index.
  - (+) `DateOnly` avoids time-zone shifts turning "due 3 March" into "due 2 March".
  - (−) "Overdue" still depends on *whose* today (firm time zone vs UTC). Chapter 6 decides this.

**中文**

- **背景：** 每张表都需要主键；表结构中既有日历日期（deadline），也有时间点（审计事件）。
- **决策：**
  - 主键使用 `int` + SQL Server `IDENTITY`；`Matter.Reference` 是单独的唯一业务键。
  - `Deadline.DueDate`、`MatterTask.DueDate` 使用 `DateOnly` → SQL `date`。法律期限是某一天，而不是某个时间点。
  - `CreatedAt`、`UpdatedAt`、`OccurredAt` 使用 `DateTimeOffset`（UTC）→ SQL `datetimeoffset`。
- **权衡：**
  - (+) `int` 键占用小、在 SQL 中易读、按顺序增长（对 clustered index 友好）。
  - (−) `int` id 在 URL 中可以被猜到（`/api/matters/5`）。授权（可选增强）不能依赖 id 保密。`Guid` 可以避免这一点，但占 16 字节，而且随机 GUID 会让 clustered index 碎片化。
  - (+) `DateOnly` 避免时区转换把"3 月 3 日到期"变成"3 月 2 日到期"。
  - (−) "是否逾期"仍然取决于 *谁的* 今天（律所时区 vs UTC）。由 Chapter 6 决定。

---

## ADR-012 — Store enums as strings; seed development data with `UseSeeding` / enum 存为字符串；用 `UseSeeding` 填充开发数据

**English**

- **Context:** Status, priority and event-type enums must be stored, and developers need realistic sample data to query.
- **Decision:**
  - Enums are stored as `nvarchar` strings (`HasConversion<string>()`), e.g. `'Active'`.
  - Development sample data is inserted by `DevelopmentDataSeeder`, registered with EF Core's `UseSeeding`/`UseAsyncSeeding` only when the environment is Development. It runs after `dotnet ef database update` / `Migrate()`, is idempotent, and is wrapped in a transaction. Dates are relative to "today".
  - Not used: `HasData` (migration-managed seed data). It puts fixed rows into migrations, which suits lookup tables, not changing sample data.
- **Trade-offs:**
  - (+) Readable SQL (`WHERE Status = 'Active'`), safe if enum members are re-ordered.
  - (−) Larger than an `int` column. Renaming an enum member needs a data migration. `ORDER BY Priority` sorts alphabetically (`High, Low, Medium, Urgent`), not by importance.
  - (+) Seed data never reaches Production; test data stays separate (tests insert their own rows).
  - (−) Seeding is coupled to the DbContext options, so it runs on every `database update` in Development (cheap: it exits when any matter exists).

**中文**

- **背景：** 状态、优先级、事件类型这些 enum 需要存储；开发者需要真实的示例数据来练习查询。
- **决策：**
  - enum 以 `nvarchar` 字符串存储（`HasConversion<string>()`），例如 `'Active'`。
  - 开发示例数据由 `DevelopmentDataSeeder` 插入，只在 Development 环境下通过 EF Core 的 `UseSeeding`/`UseAsyncSeeding` 注册。它在 `dotnet ef database update` / `Migrate()` 之后运行，幂等，并包在一个事务中。日期相对于"今天"。
  - 未使用：`HasData`（由 migration 管理的种子数据）。它把固定行写进 migration，适合查找表，不适合会变化的示例数据。
- **权衡：**
  - (+) SQL 可读（`WHERE Status = 'Active'`），调整 enum 成员顺序也安全。
  - (−) 比 `int` 列占用大；重命名 enum 成员需要数据迁移；`ORDER BY Priority` 按字母排序（`High, Low, Medium, Urgent`），而不是按重要程度。
  - (+) 种子数据永远不会进入 Production；测试数据独立（测试自己插入数据）。
  - (−) 种子逻辑与 DbContext options 绑定，Development 下每次 `database update` 都会运行（成本很低：只要存在任意 matter 就直接返回）。
