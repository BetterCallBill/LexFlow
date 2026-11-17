# Learning Progress / 学习进度

| Metric / 指标 | Progress / 进度 | % |
|---|---|---|
| Overall / 总体 | `[█░░░░░░░░░]` 1 / 11 chapters | **9%** |
| Chapters completed / 已完成章节 | `[█░░░░░░░░░]` 1 / 11 (Ch1 ✅) | **9%** |
| Chapter 2 exercises / Chapter 2 练习 | `[░░░░░░░░░░]` Not started / 未开始 | **0%** |

> **How it is calculated / 计算方式：** Overall = (completed chapters + current chapter's done exercises ÷ its total exercises) ÷ 11. A chapter counts as 1 only when it is **Completed**. (11 chapters since ADR-009.)
> 总体 = （已完成章节数 + 当前章节已完成练习数 ÷ 练习总数）÷ 11。章节只有在 **Completed** 时才算 1。（ADR-009 之后共 11 章。）

### Estimated finish / 预计完成日期

_Last updated / 最后更新：2026-11-17_

| Item / 项目 | Value / 值 |
|---|---|
| Start date / 开始日期 | 2026-11-16 (commit `18e6aa6`) |
| Planned finish / 计划完成 | 2026-11-29 for Ch1–10 (14-day plan) + ~1 day for Ch11 (concepts only) → ~2026-11-30 / Ch1–10 为 2026-11-29（14 天计划）+ Ch11 约 1 天（只学概念）→ 约 2026-11-30 |
| Days elapsed / 已用天数 | 2 |
| Overall progress / 总体进度 | 1 completed chapter ÷ 11 = 1/11 ≈ 9.1% |
| **Estimated finish (current pace) / 按当前速度预计完成** | **2026-12-07** (~22 days / 约 22 天) |

> **How it is calculated / 计算方式：** Total days needed = days elapsed ÷ overall progress = 2 ÷ (1/11) = 22. Estimated finish = start date + 22 − 1 days.
> 所需总天数 = 已用天数 ÷ 总体进度；预计完成日期 = 开始日期 + 所需总天数 − 1。
>
> ⚠️ **Low confidence / 可信度低：** Only 2 days of data and 1 completed chapter. Chapter 1 had extra setup and theory. The estimate will get more accurate after 3 chapters.
> 目前只有 2 天的数据和 1 个已完成章节，而且 Chapter 1 包含额外的环境搭建和理论内容。完成 3 章后估算会更准确。

> **English:** Simple English first, then Chinese.
> **中文：** 先英文，后中文。

## Legend / 图例

**English**

- **Status:** Not Started / Learning / Coding / Reviewing / Completed
- **Understanding:** Needs Practice / Developing / Confident — set only after the developer shows it in a knowledge check.
- A chapter is **Completed** only when: acceptance criteria are met, tests pass, developer exercises are done, the developer can explain the core concepts, and the summary exists.

**中文**

- **状态：** Not Started（未开始）/ Learning（学习中）/ Coding（编码中）/ Reviewing（评审中）/ Completed（已完成）
- **理解程度：** Needs Practice（需要练习）/ Developing（逐步掌握）/ Confident（熟练）——只有在 knowledge check 中展示出来后才会设置。
- 只有满足以下全部条件，章节才算 **Completed**：验收标准达成、测试通过、开发者练习完成、开发者能讲清核心概念、summary 已生成。

---

## Chapters (English)

| # | Chapter | Status | AI Code | Developer Code | Tests | Understanding | Weak Areas | Commit |
|---|---|---|---|---|---|---|---|---|
| 1 | Project Setup & System Architecture | **Completed** (2026-11-17) | Solution + 4 layered projects, `Program.cs`, `HealthController`, `AppInfoOptions`/DTO/interface, test project + health integration test, React shell (Vite, Tailwind, oxlint, Prettier), Vite proxy, docs, interactive "LexFlow Diner" page | All done: `AppInfoService.GetAppInfo` (Ex1), Singleton DI registration (Ex2), `AppInfoController` (Ex3), `getAppInfo()` + `AppInfoCard` (Ex4), config experiments (Ex5), request-flow write-up (Task 6), own commits (Task 7) | Pass — backend 3/3, 0 skipped; format clean; frontend typecheck/lint/format/build pass; `/api/app-info` via Vite proxy verified (HTTP 200). No frontend tests yet (Ch8) | **Confident:** `Program.cs` phases, Controller vs Service, `TimeProvider`/deterministic tests, DI lifetimes/captive dependency. **Developing:** depending on interfaces, unit vs integration tests, `AbortController`, request flow, configuration priority/environments, production troubleshooting. Details: `ch01-summary.md` §9 | Configuration & environments (`launchSettings.json` is local only; deployed default is `Production`) — recheck Ch2 user secrets + Ch9 AWS. Concrete troubleshooting (causes + how to verify) — Ch9. Weekend/time-zone logic — Ch6 | `18e6aa6` (scaffold), `fc858de`, `31f3a24`, `bb7b7f3` |
| 2 | Relational Database Design & EF Core | Not Started | — | — | — | — | — | — |
| 3 | ASP.NET Core REST APIs & CRUD | Not Started | — | — | — | — | — | — |
| 4 | Async Programming in C# & JavaScript | Not Started | — | — | — | — | — | — |
| 5 | React, TypeScript & API Integration | Not Started | — | — | — | — | — | — |
| 6 | Domain Modelling & Legal Business Logic | Not Started | — | — | — | — | — | — |
| 7 | Backend Unit & Integration Tests | Not Started | — | — | — | — | — | — |
| 8 | Frontend & E2E Testing | Not Started | — | — | — | — | — | — |
| 9 | AWS Deployment, CI/CD & Observability | Not Started | — | — | — | — | — | — |
| 10 | Final Review & Interview Prep | Not Started | — | — | — | — | — | — |
| 11 | AI Features: RAG, Embeddings, LLMs, Prompt Engineering (concepts + design only, ADR-009) | Not Started | — | — | — | — | — | — |

## 章节进度（中文）

| # | 章节 | 状态 | AI 代码 | 开发者代码 | 测试 | 理解程度 | 薄弱点 | Commit |
|---|---|---|---|---|---|---|---|---|
| 1 | 项目搭建与系统架构 | **已完成**（2026-11-17） | Solution + 4 个分层项目、`Program.cs`、`HealthController`、`AppInfoOptions`/DTO/interface、测试项目 + health integration test、React 外壳（Vite、Tailwind、oxlint、Prettier）、Vite proxy、文档、交互页面 "LexFlow Diner" | 全部完成：`AppInfoService.GetAppInfo`（Ex1）、Singleton DI 注册（Ex2）、`AppInfoController`（Ex3）、`getAppInfo()` + `AppInfoCard`（Ex4）、配置实验（Ex5）、request flow 书面说明（Task 6）、自己的 commit（Task 7） | 通过——后端 3/3，0 skipped；format 干净；前端 typecheck/lint/format/build 通过；经 Vite proxy 调用 `/api/app-info` 已验证（HTTP 200）。暂无前端测试（Ch8） | **熟练：** `Program.cs` 的阶段、Controller vs Service、`TimeProvider`/确定性测试、DI 生命周期/captive dependency。**逐步掌握：** 依赖接口、unit vs integration test、`AbortController`、request flow、配置优先级/环境、生产排查。详见 `ch01-summary.md` 第 9 节 | 配置与环境（`launchSettings.json` 只在本地生效；部署后默认是 `Production`）——Ch2 user secrets + Ch9 AWS 再确认。具体排查方法（原因 + 验证）——Ch9。周末/时区逻辑——Ch6 | `18e6aa6`（脚手架）、`fc858de`、`31f3a24`、`bb7b7f3` |
| 2 | 关系型数据库设计与 EF Core | 未开始 | — | — | — | — | — | — |
| 3 | ASP.NET Core REST API 与 CRUD | 未开始 | — | — | — | — | — | — |
| 4 | C# 与 JavaScript 异步编程 | 未开始 | — | — | — | — | — | — |
| 5 | React、TypeScript 与 API 集成 | 未开始 | — | — | — | — | — | — |
| 6 | 领域建模与法律业务逻辑 | 未开始 | — | — | — | — | — | — |
| 7 | 后端单元测试与集成测试 | 未开始 | — | — | — | — | — | — |
| 8 | 前端测试与 E2E 测试 | 未开始 | — | — | — | — | — | — |
| 9 | AWS 部署、CI/CD 与可观测性 | 未开始 | — | — | — | — | — | — |
| 10 | 最终复习与面试准备 | 未开始 | — | — | — | — | — | — |
| 11 | AI 功能：RAG、Embeddings、LLM、Prompt Engineering（只学概念和设计，ADR-009） | 未开始 | — | — | — | — | — | — |

---

## Environment notes / 环境说明

**English**

| Item | Status |
|---|---|
| .NET SDK 10.0.302, Node 26.10, npm 11.19, git 2.50, Docker 29.8 | Installed |
| Docker daemon | Not running at setup — start Docker Desktop before Chapter 2 |
| SQL Server on Apple Silicon (arm64) | `mcr.microsoft.com/mssql/server` is x64-only; it runs under Rosetta in Docker Desktop — check in Chapter 2 |
| `sqlcmd` | Not installed — needed in Chapter 2 (or use the VS Code MSSQL extension) |

**中文**

| 项目 | 状态 |
|---|---|
| .NET SDK 10.0.302、Node 26.10、npm 11.19、git 2.50、Docker 29.8 | 已安装 |
| Docker daemon | 搭建时未运行——Chapter 2 前请启动 Docker Desktop |
| Apple Silicon（arm64）上的 SQL Server | `mcr.microsoft.com/mssql/server` 只有 x64 版本，在 Docker Desktop 中通过 Rosetta 运行——Chapter 2 中验证 |
| `sqlcmd` | 未安装——Chapter 2 需要（或使用 VS Code MSSQL 扩展） |
