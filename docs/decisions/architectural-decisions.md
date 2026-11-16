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
