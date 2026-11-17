# Chapter 01 — Summary / 第 1 章总结

> **Chapter / 章节:** Project Setup and System Architecture / 项目搭建与系统架构
> **Status / 状态:** **Completed** — 2026-11-17 (started 2026-11-16) / 已完成
> **English:** Simple English first, then Chinese. Code appears once.
> **中文：** 先英文，后中文。代码只出现一次。

---

## 1. Learning Objectives / 学习目标

**English**

- Understand how a React SPA and an ASP.NET Core Web API work together, and how one request travels through both.
- Understand what `Program.cs` does: service registration (DI) and the middleware pipeline.
- Separate responsibilities: Controller (HTTP) vs Service (application logic).
- Use configuration safely with the Options pattern.
- Write a small endpoint end to end, with tests, and connect React to it.

**中文**

- 理解 React SPA 和 ASP.NET Core Web API 如何协作，以及一个请求如何穿过两端。
- 理解 `Program.cs` 的作用：服务注册（DI）和 middleware pipeline。
- 分清职责：Controller（HTTP）与 Service（应用逻辑）。
- 用 Options pattern 安全地使用配置。
- 端到端实现一个小 endpoint，带测试，并让 React 调用它。

---

## 2. Concepts Covered / 涵盖的概念

**English**

| Concept | Key idea |
|---|---|
| Layered modular monolith | Api → Application → Domain; Infrastructure implements Application interfaces. One process, layers enforced by project references (ADR-002). |
| `Program.cs` | Composition root. Build phase registers services and loads configuration; `builder.Build()`; pipeline phase adds middleware and maps endpoints; `app.Run()` starts Kestrel. |
| Dependency Injection | Register an interface → implementation; the container creates objects when needed. Depend on interfaces, not concrete classes. |
| DI lifetimes | Singleton (one for the app), Scoped (one per request), Transient (new every time). A service must not live longer than its dependencies (captive dependency). |
| Options pattern | `IOptions<T>` binds a config section to a class. `ValidateDataAnnotations` + `ValidateOnStart` fail fast at host start. |
| Configuration priority | `appsettings.json` → `appsettings.{Environment}.json` → user secrets → environment variables (`__`) → command-line args (highest). |
| `TimeProvider` | Inject the clock instead of calling `DateTime.UtcNow`, so tests are deterministic. |
| Records, `sealed` | `record` gives value equality and immutability for DTOs; `sealed` blocks inheritance. |
| Unit vs integration tests | Unit test: plain objects, no DI or server. Integration test: `WebApplicationFactory` runs the real `Program.cs` on an in-memory TestServer. |
| `fetch` + `AbortController` | `fetch` does not reject on HTTP 4xx/5xx — check `response.ok`. Abort rejects with `AbortError`; ignore it in `catch`. |
| Vite dev proxy | The browser calls same-origin `/api/*`; Vite forwards to :5080 (ADR-005). |

**中文**

| 概念 | 要点 |
|---|---|
| 分层 modular monolith | Api → Application → Domain；Infrastructure 实现 Application 的 interface。一个进程，分层由项目引用强制（ADR-002）。 |
| `Program.cs` | Composition root。build phase 注册服务、加载配置；`builder.Build()`；pipeline phase 添加 middleware、映射 endpoint；`app.Run()` 启动 Kestrel。 |
| 依赖注入 | 注册 interface → 实现；容器在需要时创建对象。依赖接口，而不是具体类。 |
| DI 生命周期 | Singleton（整个应用一个）、Scoped（每个请求一个）、Transient（每次新建）。服务的生命周期不能长于它的依赖（captive dependency）。 |
| Options pattern | `IOptions<T>` 把配置节绑定到类。`ValidateDataAnnotations` + `ValidateOnStart` 在 host 启动时 fail fast。 |
| 配置优先级 | `appsettings.json` → `appsettings.{Environment}.json` → user secrets → 环境变量（`__`）→ 命令行参数（最高）。 |
| `TimeProvider` | 注入时钟，而不是调用 `DateTime.UtcNow`，让测试结果确定。 |
| Record、`sealed` | `record` 为 DTO 提供值相等和不可变性；`sealed` 禁止继承。 |
| Unit vs integration test | Unit test：普通对象，没有 DI 和服务器。Integration test：`WebApplicationFactory` 在内存 TestServer 上运行真实的 `Program.cs`。 |
| `fetch` + `AbortController` | `fetch` 遇到 HTTP 4xx/5xx 不会 reject——要检查 `response.ok`。abort 会以 `AbortError` reject；在 `catch` 中忽略它。 |
| Vite dev proxy | 浏览器调用同源的 `/api/*`；Vite 转发到 :5080（ADR-005）。 |

---

## 3. What I Implemented / 我实现的内容

**English**

| # | Work | Files | Status |
|---|---|---|---|
| Ex1 | `AppInfoService.GetAppInfo()` — reads options + `TimeProvider`, returns `AppInfoDto` | `backend/LexFlow.Application/Services/AppInfoService.cs` | **Tested** (unit) |
| Ex2 | Registered `IAppInfoService` → `AppInfoService` as Singleton, and explained why | `backend/LexFlow.Api/Program.cs` | **Tested** (integration) |
| Ex3 | `AppInfoController` — thin, depends on the interface, documents its response type | `backend/LexFlow.Api/Controllers/AppInfoController.cs` | **Tested** (integration) |
| Ex4 | `getAppInfo()` with `AbortSignal`; `AppInfoCard` renders a `<dl>` with local time | `frontend/src/api/appInfo.ts`, `frontend/src/features/system/AppInfoCard.tsx` | **Implemented**, checked manually (no frontend tests until Ch8) |
| Ex5 | Configuration experiments: env var override, `ValidateOnStart` with and without | — (observation only) | Done |
| Task 6 | Request-flow write-up | `docs/architecture/system-overview.md` §5.1 + study notes in `docs/learning/ch01-request-flow.md` | Done (two review rounds) |
| Task 7 | Own commits | `fc858de`, `31f3a24`, `bb7b7f3` | Done |

**中文**

| # | 工作 | 文件 | 状态 |
|---|---|---|---|
| Ex1 | `AppInfoService.GetAppInfo()`——读取 options + `TimeProvider`，返回 `AppInfoDto` | `AppInfoService.cs` | **已测试**（unit） |
| Ex2 | 把 `IAppInfoService` → `AppInfoService` 注册为 Singleton，并解释原因 | `Program.cs` | **已测试**（integration） |
| Ex3 | `AppInfoController`——保持 thin、依赖接口、声明响应类型 | `AppInfoController.cs` | **已测试**（integration） |
| Ex4 | 带 `AbortSignal` 的 `getAppInfo()`；`AppInfoCard` 用 `<dl>` 渲染，时间显示为本地时间 | `appInfo.ts`、`AppInfoCard.tsx` | **已实现**，手动验证（Ch8 前没有前端测试） |
| Ex5 | 配置实验：环境变量覆盖、有/无 `ValidateOnStart` 的区别 | ——（只观察） | 完成 |
| Task 6 | Request flow 书面说明 | `system-overview.md` 第 5.1 节 + 学习笔记 `docs/learning/ch01-request-flow.md` | 完成（两轮评审） |
| Task 7 | 自己完成的 commit | `fc858de`、`31f3a24`、`bb7b7f3` | 完成 |

---

## 4. What AI Generated / AI 生成的内容

**English**

- Solution and four layered projects, `Directory.Build.props`, `global.json`, `.editorconfig`, `.gitignore`.
- `Program.cs` skeleton, `HealthController` + `HealthResponse` (reference example), `AppInfoOptions`, `AppInfoDto`, `IAppInfoService`, appsettings files, launch settings.
- Test project, `HealthEndpointTests`, and the test expectations in `AppInfoEndpointTests` / `AppInfoServiceTests`.
- React shell: Vite, Tailwind, oxlint, Prettier, proxy, `http.ts` (`getJson`, `ApiError`), `HealthStatusCard` (reference example), `AppShell`, `Card`, `SystemStatusPage`, the `AppInfoCard` loading logic.
- Docs: guide, Q&A, progress, ADR-001 to ADR-009, system overview §1–4, §5.2–5.3 (easy version + diagram), this summary.
- An interactive "LexFlow Diner" page that animates the request flow (a private claude.ai artifact, outside the repository).

**中文**

- Solution 和四个分层项目、`Directory.Build.props`、`global.json`、`.editorconfig`、`.gitignore`。
- `Program.cs` 骨架、`HealthController` + `HealthResponse`（参考示例）、`AppInfoOptions`、`AppInfoDto`、`IAppInfoService`、appsettings 文件、launch settings。
- 测试项目、`HealthEndpointTests`，以及 `AppInfoEndpointTests` / `AppInfoServiceTests` 中的测试预期。
- React 外壳：Vite、Tailwind、oxlint、Prettier、proxy、`http.ts`（`getJson`、`ApiError`）、`HealthStatusCard`（参考示例）、`AppShell`、`Card`、`SystemStatusPage`、`AppInfoCard` 的加载逻辑。
- 文档：guide、Q&A、progress、ADR-001 到 ADR-009、system overview 第 1–4 节和 5.2–5.3 节（好记版 + 图）、本总结。
- 一个动画演示 request flow 的交互页面 "LexFlow Diner"（claude.ai 私有 artifact，不在仓库中）。

---

## 5. Technical Decisions / 技术决策

**English**

| Decision | Trade-off |
|---|---|
| Four projects instead of one (ADR-002) | The compiler enforces layers; more setup. |
| Controllers instead of Minimal APIs (ADR-003) | Common in enterprise code; a bit more boilerplate. |
| Built-in OpenAPI + Scalar UI; pinned `Microsoft.OpenApi` 2.13.0 to fix a vulnerability (ADR-004) | Microsoft-maintained generator; third-party UI. |
| Vite proxy instead of CORS locally (ADR-005) | Relative URLs; CORS must be handled in Ch9. |
| Stay on .NET 10 LTS (ADR-006) | Long-term support; pin `--version 10.0.x` for Microsoft packages. |
| `AppInfoService` as Singleton | Stateless with Singleton dependencies, so it is safe. It must become Scoped if it ever depends on `DbContext`. |
| Chapter 11 AI features as concepts only (ADR-009) | Protects core exercises; no running AI demo. |

**中文**

| 决策 | 权衡 |
|---|---|
| 四个项目而不是一个（ADR-002） | 编译器强制分层；配置更多。 |
| Controllers 而不是 Minimal APIs（ADR-003） | 企业代码常见；样板代码稍多。 |
| 内置 OpenAPI + Scalar UI；固定 `Microsoft.OpenApi` 2.13.0 修复漏洞（ADR-004） | 生成器由 Microsoft 维护；UI 是第三方。 |
| 本地用 Vite proxy 而不是 CORS（ADR-005） | 使用相对 URL；CORS 要在 Ch9 处理。 |
| 保持 .NET 10 LTS（ADR-006） | 长期支持；Microsoft 包要用 `--version 10.0.x` 固定版本。 |
| `AppInfoService` 用 Singleton | 无状态，依赖也都是 Singleton，所以安全。一旦依赖 `DbContext` 就必须改为 Scoped。 |
| Chapter 11 AI 功能只学概念（ADR-009） | 保护核心练习；没有可运行的 AI 演示。 |

---

## 6. Problems and Debugging / 问题与调试

**English**

| Problem | Cause | Fix |
|---|---|---|
| `Microsoft.AspNetCore.Mvc.Testing` would not restore | Latest version 11.0.0 targets .NET 11 | Pinned `--version 10.0.10` |
| NU1903 high-severity warning | `Microsoft.AspNetCore.OpenApi` pulled in vulnerable `Microsoft.OpenApi` 2.0.0 | Direct reference to 2.13.0 |
| CA1707 on test names | Analyzer dislikes underscores | Disabled for the Tests folder in `.editorconfig` |
| Test failed + CS9113 warning (TimeProvider experiment) | Service used `DateTimeOffset.UtcNow`, ignoring the injected clock | Reverted; learned about hidden static dependencies |
| CS1519 in `AppInfoController` | An assignment statement at class level | Used the primary-constructor parameter directly |
| HTTP 500 from `/api/app-info` | Controller asked for `AppInfoService`, but only `IAppInfoService` was registered | Depend on the interface |
| `format:check` failed | Trailing spaces and quote style | `npm run format` |
| Card values had no labels | `<dl>` used without `<dt>`/`<dd>`, inside a `<pre>` | Proper description-list markup |
| Error flash in dev (experiment) | Abort guard commented out; StrictMode aborts the first request | Restored `if (controller.signal.aborted) return` |

**中文**

| 问题 | 原因 | 修复 |
|---|---|---|
| `Microsoft.AspNetCore.Mvc.Testing` 无法 restore | 最新版 11.0.0 面向 .NET 11 | 固定 `--version 10.0.10` |
| NU1903 高危警告 | `Microsoft.AspNetCore.OpenApi` 间接引入有漏洞的 `Microsoft.OpenApi` 2.0.0 | 直接引用 2.13.0 |
| 测试名触发 CA1707 | 分析器不喜欢下划线 | 在 `.editorconfig` 中对 Tests 目录禁用 |
| 测试失败 + CS9113 警告（TimeProvider 实验） | service 用了 `DateTimeOffset.UtcNow`，忽略了注入的时钟 | 改回；理解了隐藏的 static 依赖 |
| `AppInfoController` 中的 CS1519 | 在 class 层级写了赋值语句 | 直接使用 primary constructor 参数 |
| `/api/app-info` 返回 HTTP 500 | Controller 请求的是 `AppInfoService`，但只注册了 `IAppInfoService` | 改为依赖接口 |
| `format:check` 失败 | 行尾空格和引号风格 | `npm run format` |
| 卡片中的值没有标签 | `<dl>` 没有配 `<dt>`/`<dd>`，还放在 `<pre>` 里 | 使用正确的描述列表结构 |
| 开发模式下错误闪烁（实验） | abort 判断被注释掉；StrictMode 会取消第一个请求 | 恢复 `if (controller.signal.aborted) return` |

---

## 7. Common Pitfalls / 常见陷阱

**English**

1. Injecting a concrete class instead of the registered interface — it compiles, then fails at runtime with 500.
2. Calling `DateTime.UtcNow` inside logic — tests become non-deterministic.
3. A Singleton holding a Scoped dependency (captive dependency) — hidden in Production, where scope validation is off by default.
4. Assuming `fetch` rejects on 404/500 — it does not; check `response.ok`.
5. Forgetting that `launchSettings.json` is local only — deployed apps default to the `Production` environment.
6. Empty `try { } catch { throw; }` blocks in controllers — noise; let global error handling deal with it.

**中文**

1. 注入具体类而不是已注册的接口——能编译，运行时却返回 500。
2. 在逻辑中调用 `DateTime.UtcNow`——测试结果不确定。
3. Singleton 持有 Scoped 依赖（captive dependency）——在 Production 中被隐藏，因为那里默认不做 scope 校验。
4. 以为 `fetch` 遇到 404/500 会 reject——不会，要检查 `response.ok`。
5. 忘了 `launchSettings.json` 只在本地生效——部署后的应用默认是 `Production` 环境。
6. Controller 中空的 `try { } catch { throw; }`——只是噪音；交给全局错误处理。

---

## 8. Interview Questions / 面试题

**Q1. Walk me through what happens when the React page calls `GET /api/app-info`.**
**EN:** The component's effect calls `fetch` with a relative URL. In development the Vite proxy forwards it to Kestrel. The request passes the middleware pipeline, routing picks `AppInfoController.Get`, DI creates the controller and injects the singleton service. The service builds a DTO from `IOptions` and `TimeProvider`. ASP.NET Core serialises it to camelCase JSON and returns 200. React checks `response.ok`, parses the JSON, sets state and re-renders.
**中文：** 组件的 effect 用相对 URL 调用 `fetch`。开发环境中 Vite proxy 把它转发给 Kestrel。请求经过 middleware pipeline，routing 选中 `AppInfoController.Get`，DI 创建 controller 并注入 singleton service。service 用 `IOptions` 和 `TimeProvider` 组装 DTO。ASP.NET Core 把它序列化成 camelCase JSON 并返回 200。React 检查 `response.ok`、解析 JSON、设置 state 并重新渲染。

**Q2. Controller vs Service — what goes where?**
**EN:** The controller handles HTTP only: routing, binding input, choosing status codes. The service holds application logic and can be unit tested without a web server. Keeping controllers thin keeps logic reusable and testable.
**中文：** Controller 只处理 HTTP：路由、绑定输入、选择状态码。Service 包含应用逻辑，可以在没有 Web 服务器的情况下做 unit test。保持 controller 精简，逻辑才能复用、可测试。

**Q3. Explain Singleton, Scoped and Transient. What is a captive dependency?**
**EN:** Singleton: one instance for the app. Scoped: one per request. Transient: new each time. A captive dependency is a longer-lived service holding a shorter-lived one — for example a Singleton holding a Scoped `DbContext`. The `DbContext` is then shared across concurrent requests, which is not thread-safe. Fix: make the service Scoped, or use `IDbContextFactory` / `IServiceScopeFactory`.
**中文：** Singleton：整个应用一个实例。Scoped：每个请求一个。Transient：每次新建。Captive dependency 是长生命周期的服务持有短生命周期的依赖，例如 Singleton 持有 Scoped 的 `DbContext`。这样 `DbContext` 会被并发请求共享，而它不是线程安全的。修复：把服务改为 Scoped，或使用 `IDbContextFactory` / `IServiceScopeFactory`。

**Q4. How does ASP.NET Core configuration work, and why use `ValidateOnStart`?**
**EN:** Sources are layered, and later ones win: `appsettings.json`, `appsettings.{Environment}.json`, user secrets, environment variables, command-line arguments. The Options pattern binds a section to a typed class. `ValidateOnStart` checks it at host start, so a missing setting fails the deployment instead of returning 500 to users later.
**中文：** 配置来源分层叠加，后面的覆盖前面的：`appsettings.json`、`appsettings.{Environment}.json`、user secrets、环境变量、命令行参数。Options pattern 把配置节绑定到强类型类。`ValidateOnStart` 在 host 启动时检查配置，所以缺少配置会让部署失败，而不是等到之后给用户返回 500。

**Q5. Why inject `TimeProvider` instead of using `DateTime.UtcNow`?**
**EN:** `DateTime.UtcNow` is a hidden static dependency: results change every run, so tests are non-deterministic and cannot cover cases like weekends or overdue dates. Injecting `TimeProvider` lets production use the real clock and tests use a fixed one.
**中文：** `DateTime.UtcNow` 是隐藏的 static 依赖：每次运行结果都不同，测试不确定，也无法覆盖周末、逾期等情况。注入 `TimeProvider` 后，生产环境用真实时钟，测试用固定时钟。

---

## 9. Knowledge Assessment / 知识评估

**English**

| Topic | Level | Evidence |
|---|---|---|
| `Program.cs` phases, `MapControllers` | Confident | Final check Q1: correct, including 404 without `MapControllers` |
| Controller vs Service | Confident | Final check Q2 |
| `TimeProvider` / deterministic tests | Confident | Missed non-determinism at first; explained it unprompted in final check Q2 |
| DI lifetimes / captive dependency | Confident | Needs Practice earlier; final check Q3 correct (did not name the startup error message) |
| Depending on interfaces | Developing | Named testability, loose coupling, swappable implementations |
| Unit vs integration tests | Developing | Explained the difference with the project's tests |
| `AbortController` in React effects | Developing | Knew why; did not know abort rejects with `AbortError` at first |
| Request flow | Developing | First draft missed the proxy, DI timing and serialisation; second draft fixed most |
| Configuration priority / environments | Developing | Missed the two ends of the order; could not explain the "Default" label on staging |
| Production troubleshooting | Developing | Final check Q4: right first step (logs), but generic causes |

**Gaps to recheck:** configuration and environments (Ch2 user secrets, Ch9 AWS); concrete troubleshooting (Ch9); weekend/time-zone logic (Ch6).

**中文**

| 主题 | 程度 | 依据 |
|---|---|---|
| `Program.cs` 的阶段、`MapControllers` | 熟练 | 章末 Q1：正确，包括没有 `MapControllers` 时返回 404 |
| Controller vs Service | 熟练 | 章末 Q2 |
| `TimeProvider` / 确定性测试 | 熟练 | 起初漏了不确定性；章末 Q2 主动说明 |
| DI 生命周期 / captive dependency | 熟练 | 之前需要练习；章末 Q3 正确（没说出启动错误信息） |
| 依赖接口 | 逐步掌握 | 说出了可测试性、松耦合、可替换实现 |
| Unit vs integration test | 逐步掌握 | 能结合项目测试解释区别 |
| React effect 中的 `AbortController` | 逐步掌握 | 知道原因；起初不知道 abort 会以 `AbortError` reject |
| Request flow | 逐步掌握 | 初稿漏了 proxy、DI 时机和序列化；第二稿修正了大部分 |
| 配置优先级 / 环境 | 逐步掌握 | 漏了顺序的两端；无法解释 staging 上的 "Default" |
| 生产排查 | 逐步掌握 | 章末 Q4：第一步（看日志）正确，但原因太泛 |

**待复查：** 配置与环境（Ch2 user secrets、Ch9 AWS）；具体排查方法（Ch9）；周末/时区逻辑（Ch6）。

---

## 10. Code and References / 代码与参考

**Commits / 提交:** `18e6aa6` (scaffold), `fc858de` (API), `31f3a24` (web), `bb7b7f3` (docs).

**Files / 文件:**
- `backend/LexFlow.Api/Program.cs`, `Controllers/AppInfoController.cs`, `Controllers/HealthController.cs`
- `backend/LexFlow.Application/Services/AppInfoService.cs`, `Options/AppInfoOptions.cs`, `Dtos/AppInfoDto.cs`
- `backend/LexFlow.Tests/Api/AppInfoEndpointTests.cs`, `Application/AppInfoServiceTests.cs`
- `frontend/src/api/http.ts`, `api/appInfo.ts`, `features/system/AppInfoCard.tsx`
- `docs/architecture/system-overview.md`, `docs/learning/ch01-guide.md`, `docs/learning/ch01-qa.md`, `docs/learning/ch01-request-flow.md`
- **All-in-one review / 全部汇总复习:** `docs/learning/ch01-handbook.md`

**Docs / 文档:**
- Dependency injection: https://learn.microsoft.com/aspnet/core/fundamentals/dependency-injection
- Configuration: https://learn.microsoft.com/aspnet/core/fundamentals/configuration
- Options pattern: https://learn.microsoft.com/aspnet/core/fundamentals/configuration/options
- Environments: https://learn.microsoft.com/aspnet/core/fundamentals/environments
- Integration tests: https://learn.microsoft.com/aspnet/core/test/integration-tests
- `AbortController`: https://developer.mozilla.org/docs/Web/API/AbortController

---

## 11. Follow-up Practice / 后续练习

**English**

1. **Environments (15 min):** run `dotnet run --project LexFlow.Api --no-launch-profile`, then again with `ASPNETCORE_ENVIRONMENT=Staging` and a temporary `appsettings.Staging.json`. Explain each `environmentLabel` you see.
2. **Troubleshooting drill (10 min):** temporarily remove the `IAppInfoService` registration, run with `--no-launch-profile` (Production), call `/api/app-info`, and find the cause in the console log. Note: the app still starts, even in Development — controllers are not registered as services, so DI validation at startup does not check their constructor dependencies.
3. **Weekend rule (optional, 20 min):** on a branch, add the "(Weekend)" rule from the knowledge check with a `[Theory]` test. Decide which time zone defines "weekend".

**中文**

1. **环境（15 分钟）：** 运行 `dotnet run --project LexFlow.Api --no-launch-profile`，再用 `ASPNETCORE_ENVIRONMENT=Staging` 和一个临时的 `appsettings.Staging.json` 运行一次。解释每次看到的 `environmentLabel`。
2. **排查演练（10 分钟）：** 临时删掉 `IAppInfoService` 的注册，用 `--no-launch-profile`（Production）运行，调用 `/api/app-info`，从控制台日志中找出原因。注意：即使在 Development 中应用也能启动——controller 没有注册为服务，所以启动时的 DI 校验不会检查它们的构造函数依赖。
3. **周末规则（可选，20 分钟）：** 在一个分支上实现知识检查里的 "(Weekend)" 规则，并写 `[Theory]` 测试。想清楚"周末"按哪个时区算。
