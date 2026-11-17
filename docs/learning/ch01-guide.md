# Chapter 1 — Project Setup and System Architecture
# 第 1 章 — 项目搭建与系统架构

> **How to read this file:** Each section has simple English first, then Chinese. Code and diagrams are shown once.
> Sections A–H are the lesson. Section I (Knowledge Check) and J (Summary) happen after you finish the exercises.
> Questions asked while learning are saved in [ch01-qa.md](ch01-qa.md).
>
> **阅读方式：** 每一节先是简单英文，然后是中文。代码和图只出现一次。
> A–H 是学习内容。I（Knowledge Check）和 J（Summary）在你完成练习后进行。
> 学习过程中的问答记录在 [ch01-qa.md](ch01-qa.md)。

---

## A. What You'll Learn / 学习目标

**English**

After this chapter you should be able to:

1. Draw and explain the full **request flow**: React → Vite proxy → ASP.NET Core → Controller → Service → (database, from Chapter 2).
2. Explain the two phases of `Program.cs`: **registering services** (build phase) and **building the middleware pipeline** (request phase).
3. Explain what a **Controller** does, what a **Service** does, and why we keep them apart.
4. Explain the three **DI lifetimes** — `Singleton`, `Scoped`, `Transient` — and the "captive dependency" problem.
5. Use **strongly typed configuration** (`IOptions<T>`) and explain which configuration source wins.
6. Explain why we use a **modular monolith** with layered projects, and which way the dependencies point.
7. Write a C# endpoint yourself and check it with a unit test and an integration test.

**中文**

完成本章后，你应该能够：

1. 画出并讲清楚完整的 **request flow**：React → Vite proxy → ASP.NET Core → Controller → Service →（Chapter 2 起加入数据库）。
2. 解释 `Program.cs` 的两个阶段：**service registration（build phase）** 和 **middleware pipeline（request phase）**。
3. 区分 **Controller** 和 **Service** 的职责，并说明为什么要分开。
4. 理解 **DI** 的三种 lifetime：`Singleton` / `Scoped` / `Transient`，以及 *captive dependency* 问题。
5. 使用 **strongly typed configuration**（`IOptions<T>`），并说明不同配置来源的优先级。
6. 说明为什么采用 **modular monolith** + 分层项目，以及项目之间的依赖方向。
7. 独立写出一个 C# endpoint，并用 unit test 和 integration test 验证。

---

## B. Why It Matters / 为什么重要

**English**

- **Real work:** When you join a .NET team, the first files you read are `Program.cs` and the project structure. Wrong DI lifetimes and configuration that does not load are common causes of production bugs.
- **Interviews:** These questions come up often:
  - "Walk me through what happens when a request hits your API."
  - "What's the difference between `AddScoped` and `AddSingleton`? When would you use each?"
  - "Why put logic in a service instead of the controller?"
  - "How do you manage configuration and secrets across environments?"
  - "Monolith vs microservices — why did you choose a modular monolith?"
- These questions do not test syntax. They test whether you understand **who is responsible for what**, and the **trade-offs**.

**中文**

- **真实工作**：加入一个 .NET 团队后，第一件事就是读懂 `Program.cs` 和项目结构。DI lifetime 用错、配置没有生效，是生产事故的常见原因。
- **面试高频问题**：见上面列出的英文问题（面试时通常就是用英文问）。
- 这些问题考的不是语法，而是你是否理解 **职责划分** 和 **trade-offs**。

---

## C. Core Concepts / 核心概念

### C1. React SPA architecture / React 单页应用架构

**English**

You already know React. These are the points that matter when working with a backend:

- After a build, a SPA is only static files (HTML, JS, CSS) that run in the browser. It has **no server logic**. All data comes from the API over HTTP.
- So **security and business rules must run on the backend**. Checks in the frontend only make the user experience nicer. The backend is what really enforces the rules. (Example: the "cannot close a matter" rule in Chapter 6.)
- When deployed, the frontend and backend are two separate things: frontend → Amplify (static hosting / CDN), backend → Elastic Beanstalk (runs the .NET process).

**中文**

你已经熟悉 React，这里只强调和后端协作相关的点：

- SPA 构建后只是在浏览器里运行的静态文件（HTML/JS/CSS），**没有服务器端逻辑**。所有数据都通过 HTTP 从 API 获取。
- 因此 **安全和业务规则必须在后端执行**。前端校验只是改善用户体验，真正执行规则的是后端（例如 Chapter 6 的 "cannot close matter" 规则）。
- 部署时前后端是两个独立的东西：前端 → Amplify（静态托管 / CDN），后端 → Elastic Beanstalk（运行 .NET 进程）。

### C2. HTTP & REST fundamentals / HTTP 与 REST 基础

**English**

- **URLs name resources (nouns), not actions:** `/api/matters/42`, not `/api/getMatter?id=42`.
- **HTTP methods have meanings:**
  - `GET` reads data. It is *safe* (changes nothing) and *idempotent* (doing it twice = doing it once).
  - `POST` creates. Not idempotent (two calls create two items).
  - `PUT` replaces the whole resource. Idempotent.
  - `PATCH` updates part of a resource.
  - `DELETE` removes. Idempotent.
- **Status codes tell the result:** `200 OK`, `201 Created`, `204 No Content`, `400 Bad Request`, `404 Not Found`, `409 Conflict`, `500 Internal Server Error`.
- **JSON has no date type.** A C# `DateTimeOffset` is sent as an ISO 8601 string. The frontend receives a `string` and must call `new Date(...)`.
- ASP.NET Core turns C# `PascalCase` property names into `camelCase` JSON by default (`ApplicationName` → `applicationName`).

**中文**

- **URL 表示资源（名词），不是动作**：`/api/matters/42`，而不是 `/api/getMatter?id=42`。
- **Method 语义**：`GET` 读取（safe：不改变数据；idempotent：执行多次等于执行一次）；`POST` 创建（非 idempotent）；`PUT` 整体替换（idempotent）；`PATCH` 部分更新；`DELETE` 删除（idempotent）。
- **Status code 表达结果**：`200`、`201`、`204`、`400`、`404`、`409`、`500`。
- **JSON 没有 Date 类型**：C# 的 `DateTimeOffset` 会被序列化成 ISO 8601 字符串，前端拿到的是 `string`，需要 `new Date(...)`。
- ASP.NET Core 默认把 C# 的 `PascalCase` 属性序列化为 `camelCase` JSON（`ApplicationName` → `applicationName`）。

### C3. ASP.NET Core Web API — `Program.cs`

**English**

`Program.cs` is the **composition root**: the one place where all the app's objects are wired together. It has two phases:

```text
┌─ Build phase ────────────────────────────────┐
│ var builder = WebApplication.CreateBuilder()  │  ← loads configuration, logging, DI container
│ builder.Services.AddXxx(...)                  │  ← register services (the "menu")
│ var app = builder.Build();                    │  ← container is locked; no more registrations
└───────────────────────────────────────────────┘
┌─ Pipeline phase ─────────────────────────────┐
│ app.UseXxx() / app.MapXxx()                   │  ← middleware, in order
│ app.Run();                                    │  ← start Kestrel and listen on the port
└───────────────────────────────────────────────┘
```

Comparison with Express:

| Concept / 概念 | Express (Node) | ASP.NET Core |
|---|---|---|
| Entry point / 入口 | `app.js` / `server.ts` | `Program.cs` |
| Web server | Node `http` module | **Kestrel** |
| Middleware | `app.use((req, res, next) => …)` | `app.Use(async (context, next) => …)` / `app.UseXxx()` |
| Routing / 路由 | `app.get('/api/x', handler)` | `[HttpGet]` on a controller action, or Minimal API `app.MapGet` |
| Getting dependencies / 获取依赖 | `import` a module / pass by hand | **Constructor injection** by the DI container |
| Configuration / 配置 | `process.env.X` / `dotenv` | `IConfiguration` + `IOptions<T>` (many sources merged) |

**Middleware order matters.** A request goes *in* through middleware in the order you registered it. The response comes *out* in the reverse order (the "onion model", same as Koa). For example, `UseAuthentication` must come before `UseAuthorization`.

**中文**

`Program.cs` 是 **composition root**（组合根）：整个应用的对象在这里被"组装"。它分两个阶段（见上图）：

- **Build phase**：`CreateBuilder()` 加载配置、日志和 DI 容器；`builder.Services.AddXxx()` 注册服务；`builder.Build()` 之后容器锁定，不能再注册。
- **Pipeline phase**：`app.UseXxx()` / `app.MapXxx()` 按顺序组成 middleware pipeline；`app.Run()` 启动 Kestrel 并开始监听端口。

上表是和 Express 的对比。

**Middleware 的顺序很重要**：请求按注册顺序"进入"，响应按相反顺序"出去"（洋葱模型，和 Koa 一样）。例如 `UseAuthentication` 必须在 `UseAuthorization` 之前。

### C4. Controllers vs Services / 控制器与服务

**English**

| | Controller (`LexFlow.Api`) | Service (`LexFlow.Application`) |
|---|---|---|
| Cares about | HTTP: routes, status codes, request/response format, model binding | Business / use-case logic: rules, steps, data access |
| Knows about HTTP? | Yes | **Should not** (no `HttpContext`, no `IActionResult`) |
| Reusable? | Only through HTTP | By controllers, background jobs, and tests |
| How to test | Integration test (`WebApplicationFactory`) | Plain unit test — just `new` it |

Rule of thumb: **thin controller, fat service**. The controller is a translator: HTTP request → call the service → turn the result (or error) into an HTTP response.

**中文**

| | Controller（`LexFlow.Api`） | Service（`LexFlow.Application`） |
|---|---|---|
| 关心 | HTTP：route、status code、请求/响应格式、model binding | 业务/用例：规则、流程、数据访问编排 |
| 知道 HTTP 吗 | 是 | **不应该**（不引用 `HttpContext`、`IActionResult`） |
| 可复用 | 只能通过 HTTP 调用 | 可被 controller、background job、测试直接调用 |
| 测试方式 | Integration test（`WebApplicationFactory`） | 纯 unit test，直接 `new` 出来 |

原则：**thin controller, fat service**。Controller 只做"翻译"：HTTP 请求 → 调用 service → 把结果或错误翻译成 HTTP 响应。

### C5. Dependency Injection fundamentals / 依赖注入基础

**English**

**Why DI?** In JavaScript you usually write `import { db } from './db'`. The dependency is hard-coded, and in tests you must "hijack" the import with `jest.mock`. In C#, a class **declares** what it needs in its constructor (usually as an interface). The DI container creates those things and passes them in.

```csharp
// The class declares its dependencies. It does not care where they come from.
public sealed class InvoiceService(IClock clock, IInvoiceRepository repo) { ... }
```

Benefits: **loose coupling** (depend on an interface, not a concrete class), **testability** (pass a fake in tests), and **one place to manage object lifetimes**.

**The three lifetimes (very common interview question):**

| Lifetime | When is a new instance created? | Typical use |
|---|---|---|
| `Singleton` | Once for the whole app | Stateless, thread-safe services: `TimeProvider`, caches |
| `Scoped` | Once per HTTP request | **EF Core `DbContext`**, services that use `DbContext`, per-request state |
| `Transient` | Every time it is injected | Small, lightweight, stateless objects |

**Captive dependency (a trap):** If a `Singleton` depends on a `Scoped` service, that scoped instance gets "captured" and lives as long as the singleton. With a `DbContext` this causes shared connections across requests, thread-safety bugs and stale data. In Development, ASP.NET Core runs **scope validation** and throws an error. Rule: **a long-lived service must not depend on a shorter-lived one.**

**中文**

**为什么需要 DI？** 在 JS 里你通常直接 `import { db } from './db'`——依赖是硬编码的，测试时要用 `jest.mock` 去"劫持" import。C# 用 DI：类在构造函数中**声明**它需要什么（通常是 interface），由容器负责创建并传入（见上面的代码）。

好处：**松耦合**（依赖 interface 而非具体实现）、**可测试**（测试中传入 fake）、**生命周期统一管理**。

**三种 lifetime（面试必考）：**

| Lifetime | 实例何时创建 | 典型用途 |
|---|---|---|
| `Singleton` | 整个应用只有一个 | 无状态、线程安全的服务；`TimeProvider`、缓存 |
| `Scoped` | 每个 HTTP request 一个 | **EF Core `DbContext`**、依赖 DbContext 的 service、per-request 状态 |
| `Transient` | 每次注入都新建 | 轻量、无状态的小对象 |

**Captive dependency（陷阱）**：Singleton 依赖了 Scoped 服务 → 那个 Scoped 实例被"俘虏"，活得和 Singleton 一样久。对 `DbContext` 来说，这会导致跨请求共享连接、线程安全问题和数据陈旧。ASP.NET Core 在 Development 环境会做 **scope validation** 并直接报错。规则：**长生命周期不能依赖短生命周期**。

### C6. Configuration & environment variables / 配置与环境变量

**English**

ASP.NET Core **merges** many sources into one `IConfiguration`. **A source loaded later overrides earlier ones:**

```text
appsettings.json
  → appsettings.{Environment}.json   (Environment comes from ASPNETCORE_ENVIRONMENT)
    → User Secrets (Development only)
      → Environment variables
        → Command-line arguments       ← highest priority / 优先级最高
```

- Nested keys use `:` (`AppInfo:Version`). In environment variables use a double underscore `__` (`AppInfo__Version`), because some systems do not allow `:`.
- **Options pattern:** bind a config section to a typed class. In TypeScript this is like parsing `process.env` with Zod to get a typed config object.
  - `IOptions<T>` — Singleton. The value does not change after startup.
  - `IOptionsSnapshot<T>` — Scoped. Re-read for every request (supports live config changes).
  - `IOptionsMonitor<T>` — Singleton. Can read the latest value and listen for changes.
- `ValidateDataAnnotations()` + `ValidateOnStart()` = **fail fast**. Bad configuration is found at startup, not when the first user gets a 500 error.
- **Never put secrets in `appsettings.json` or Git.** Locally use User Secrets; in AWS use environment variables or Secrets Manager (Chapter 9).

**中文**

ASP.NET Core 把多个来源**合并**成一个 `IConfiguration`，**后加载的覆盖先加载的**（见上图）。

- 嵌套 key 用 `:` 表示（`AppInfo:Version`）；环境变量里用双下划线 `__`（`AppInfo__Version`），因为有些系统不允许 `:`。
- **Options pattern**：把一个 section 绑定到强类型类，类似 TS 中用 Zod 解析 `process.env` 得到 typed config。
  - `IOptions<T>`：Singleton，启动后值不变。
  - `IOptionsSnapshot<T>`：Scoped，每个请求重新读取（支持热更新）。
  - `IOptionsMonitor<T>`：Singleton，可读取最新值并监听变化。
- `ValidateDataAnnotations()` + `ValidateOnStart()`：**fail fast**——配置错误在启动时就暴露，而不是等到第一个用户请求时才 500。
- **Secrets 永远不要放进 `appsettings.json` 或 Git**。本地用 User Secrets，AWS 用环境变量或 Secrets Manager（Chapter 9）。

### C7. Modular monolith / 模块化单体

**English**

- **Monolith:** one deployable unit, one process, one database.
- **Modular:** inside, the code is split into clear layers/modules. The compiler enforces the dependency direction through project references.
- Compared with microservices: no network calls between modules, no distributed transactions, simple to deploy and debug. The cost: you cannot deploy or scale one module on its own. For an MVP and a small team this is not a problem.
- Dependency direction: `Api → Application → Domain`, and `Infrastructure → Application`. `Domain` depends on no other project or framework, so business rules are not mixed with EF Core or HTTP details.

**中文**

- **Monolith**：一个部署单元、一个进程、一个数据库。
- **Modular**：内部按职责/模块清晰分层，依赖方向由编译器通过项目引用来约束。
- 相比 microservices：没有模块间网络调用、没有分布式事务，部署和调试都简单。代价是不能单独部署或扩展某个模块——但对 MVP 和小团队来说这不是问题。
- 依赖方向：`Api → Application → Domain`，`Infrastructure → Application`。`Domain` 不依赖任何项目和框架，这样业务规则不会混入 EF Core 或 HTTP 细节。

### C8. Git workflow / Git 工作流

**English**

- Make small, focused commits. Write the message as a command: `Add health check endpoint`. Optional style — Conventional Commits: `feat:`, `fix:`, `chore:`, `docs:`, `test:`.
- Run `git status` / `git diff --staged` before committing. Make sure `bin/`, `obj/`, `node_modules/` and secrets are not included (`.gitignore` already handles this).
- After every commit, the code should still build.

**中文**

- 小而聚焦的 commit；message 用祈使句（`Add health check endpoint`）。可选 Conventional Commits：`feat:`、`fix:`、`chore:`、`docs:`、`test:`。
- commit 前先 `git status` / `git diff --staged`，确认没有把 `bin/`、`obj/`、`node_modules/` 或 secrets 加进去（`.gitignore` 已配置）。
- 每个 commit 之后，代码都应该能成功构建。

### C9. C# vs TypeScript — syntax in this chapter / 本章出现的 C# 语法

| C# | TypeScript analogy / 类比 | Notes (English) | 说明（中文） |
|---|---|---|---|
| `public sealed record AppInfoDto(string Name, …);` | `interface AppInfoDto { name: string }` | A record is an immutable data type with value equality. A TS interface only exists at compile time; a record is a real runtime type. | record = 不可变数据类型，自带值相等。TS interface 只在编译期存在，record 是真实的运行时类型 |
| `class Foo(IBar bar) { }` (primary constructor) | `constructor(private bar: IBar) {}` | Available since C# 12. The parameter can be used anywhere in the class. | C# 12 起支持；参数在整个类中可用 |
| `[HttpGet]`, `[Route("api/x")]` (attributes) | Decorators `@Get()` (NestJS) | Metadata the framework reads with reflection. | 元数据，框架通过反射读取 |
| Nullable enabled: `string` vs `string?` | `strictNullChecks`: `string` vs `string \| null` | Compile-time null checks; they only produce warnings. | 编译期 null 检查，只产生 warning |
| `sealed` | No direct equivalent | The class cannot be inherited from. A good default for DTOs and services. | 禁止继承；对 DTO/服务是好的默认值 |
| `namespace X;` (file-scoped) | ES module file scope | C# organises code by namespace, not by file path. | C# 用 namespace 组织，而不是文件路径 |
| `ActionResult<T>` | `res.status(200).json(t)` in Express | Can return a `T`, or `NotFound()` etc. | 既能返回 `T`，也能返回 `NotFound()` 等 |
| `Task<T>` | `Promise<T>` | Covered in depth in Chapter 4. | Chapter 4 深入 |

---

## D. Small Code Examples / 独立示例（不是练习答案）

### D1. A custom inline middleware / 自定义 inline middleware（理解 pipeline 顺序）

```csharp
// Put this before app.MapControllers()
app.Use(async (context, next) =>
{
    var started = Stopwatch.GetTimestamp();          // ① request goes "in"
    await next(context);                             // ② pass to the next middleware
    var elapsed = Stopwatch.GetElapsedTime(started); // ③ response comes "out"
    context.RequestServices
        .GetRequiredService<ILogger<Program>>()
        .LogInformation("{Method} {Path} -> {Status} in {Ms}ms",
            context.Request.Method, context.Request.Path,
            context.Response.StatusCode, elapsed.TotalMilliseconds);
});
```

**English**

- `app.Use(...)` registers a middleware. It is the same idea as Express `app.use((req, res, next) => …)`.
- `context` is the `HttpContext`. It holds `Request`, `Response` and `RequestServices` (the DI scope for this request).
- Code **before** `await next(context)` runs on the way in. Code **after** it runs on the way out — the onion model.
- The log uses a **message template** (`{Method}`), not string interpolation. This lets log tools (like CloudWatch) search by field.

**中文**

- `app.Use(...)`：注册一个 middleware，等价于 Express 的 `app.use((req, res, next) => …)`。
- `context` 是 `HttpContext`，包含 `Request`、`Response`、`RequestServices`（当前 request 的 DI scope）。
- `await next(context)` **之前**的代码在请求进入时执行，**之后**的代码在响应返回时执行——洋葱模型。
- 日志使用 **message template**（`{Method}`）而不是字符串插值：这样日志系统（如 CloudWatch）可以按字段结构化查询。

### D2. See the difference between DI lifetimes / 观察 DI lifetime 的差异

```csharp
public interface IOperationId { Guid Value { get; } }
public sealed class OperationId : IOperationId { public Guid Value { get; } = Guid.NewGuid(); }

// Try each registration in turn:
builder.Services.AddScoped<IOperationId, OperationId>();
// builder.Services.AddSingleton<IOperationId, OperationId>();
// builder.Services.AddTransient<IOperationId, OperationId>();

app.MapGet("/demo/lifetime", (IOperationId a, IOperationId b) =>
    new { first = a.Value, second = b.Value });
```

**English**

- **Singleton:** `first` is the same for every request.
- **Scoped:** inside one request `first == second`; a new request gets a new value.
- **Transient:** `first != second`.

This is only a demo. You don't need to add it to the project. If you want to try it, use a temporary branch.

**中文**

- Singleton：多次请求，`first` 始终相同。
- Scoped：同一请求中 `first == second`，不同请求不同。
- Transient：`first != second`。

只是概念演示，不需要加入项目。想试的话可以在临时分支里加。

### D3. Configuration priority experiment / 配置优先级实验

```bash
# Override a value from appsettings with an environment variable (__ = nesting level)
AppInfo__EnvironmentLabel="From Env Var" dotnet run --project LexFlow.Api
```

**English**

This is the same idea as `PORT=4000 node server.js` in Node. The difference: .NET **merges** it into the same configuration tree, and it has higher priority than the JSON files.

**中文**

这和 Node 中 `PORT=4000 node server.js` 的思路一样，区别是 .NET 会把它**合并**进同一个配置树，并且优先级高于 JSON 文件。

### D4. Why inject `TimeProvider` instead of using `DateTime.UtcNow` / 为什么注入 `TimeProvider`

```csharp
// ❌ Hard to test: the result is different on every run
public bool IsOverdue(DateTimeOffset due) => due < DateTimeOffset.UtcNow;

// ✅ Testable: tests pass in a TimeProvider with a fixed time
public bool IsOverdue(DateTimeOffset due, TimeProvider clock) => due < clock.GetUtcNow();
```

**English**

In JS you might use `vi.useFakeTimers()` / `jest.setSystemTime()` to change time globally. C# prefers to make time an **explicit dependency** that you inject. The overdue-deadline logic in Chapter 6 will use this.

**中文**

JS 中你可能用 `vi.useFakeTimers()` / `jest.setSystemTime()` 全局"篡改"时间；C# 更倾向于把时间作为一个**显式依赖**注入。Chapter 6 的 overdue deadline 逻辑会用到这一点。

---

## E. AI Scaffolding — Code Already Generated / 已生成的代码

| Area / 区域 | Files / 文件 | Notes (English) | 说明（中文） |
|---|---|---|---|
| Solution | `backend/LexFlow.slnx`, `Directory.Build.props`, `global.json` | Shared .NET 10, nullable, analyzer and code-style settings | .NET 10、Nullable、analyzers、code style 统一配置 |
| Api | `Program.cs`, `Controllers/HealthController.cs`, `Contracts/HealthResponse.cs` | Composition root, OpenAPI + Scalar, health check (reference example) | Composition root、OpenAPI + Scalar、健康检查（参考示例） |
| Application | `Options/AppInfoOptions.cs`, `Dtos/AppInfoDto.cs`, `Interfaces/IAppInfoService.cs`, `Services/AppInfoService.cs` | Contracts and skeletons for the exercises | 练习用的契约和骨架 |
| Domain / Infrastructure | Empty projects | Filled from Chapter 2 | Chapter 2 开始填充 |
| Tests | `Api/HealthEndpointTests.cs`, `Api/AppInfoEndpointTests.cs`, `Application/AppInfoServiceTests.cs` | Acceptance tests for the exercises | 练习的验收测试 |
| Frontend | Vite + React 19 + TS 7 + Tailwind 4 + oxlint + Prettier; `vite.config.ts` proxy; `AppShell`, `Card`, `HealthStatusCard`, `AppInfoCard`, `api/http.ts`, `api/appInfo.ts` | App shell | 应用外壳 |
| Docs | `AGENTS.md`, `README.md`, `docs/architecture/system-overview.md`, `docs/decisions/architectural-decisions.md`, `docs/learning/progress.md` | Project documentation | 项目文档 |

---

## F. Your Coding Tasks / 你的练习

**English:** Suggested order: Exercise 1 → 2 → 3 → 4 → 5 → Task 6 → Task 7.
**中文：** 建议顺序：Exercise 1 → 2 → 3 → 4 → 5 → Task 6 → Task 7。

### Exercise 1 — Implement `AppInfoService.GetAppInfo()` ✅ Completed / 已完成

**English**

- **Objective:** Return an `AppInfoDto` built from configuration and the current UTC time.
- **Starting point:** [backend/LexFlow.Application/Services/AppInfoService.cs](../../backend/LexFlow.Application/Services/AppInfoService.cs)
- **Constraints:** Use `IOptions<T>.Value` and `TimeProvider.GetUtcNow()`. Do not use `DateTime.Now` / `DateTime.UtcNow`.
- **Acceptance criteria:** All four fields match the configuration and the injected time exactly.
- **Testing:** Remove `Skip = ...` from [AppInfoServiceTests.cs](../../backend/LexFlow.Tests/Application/AppInfoServiceTests.cs), then run `dotnet test`.
- **Think about:** Why does this test not need a web server?

**中文**

- **目标**：返回一个 `AppInfoDto`，内容来自配置和当前 UTC 时间。
- **起点**：上面链接的 `AppInfoService.cs`。
- **约束**：使用 `IOptions<T>.Value` 和 `TimeProvider.GetUtcNow()`；不要用 `DateTime.Now` / `DateTime.UtcNow`。
- **验收标准**：四个字段与配置、注入的时间完全一致。
- **测试**：删除 `AppInfoServiceTests.cs` 中的 `Skip = ...`，运行 `dotnet test`。
- **思考**：这个 test 为什么不需要启动 web server？

### Exercise 2 — Register the service in DI / 在 DI 中注册服务 ✅ Completed / 已完成

**English**

- **Objective:** Tell the container that `IAppInfoService` is provided by `AppInfoService`.
- **Starting point:** `TODO(DEVELOPER): Exercise 2` in [backend/LexFlow.Api/Program.cs](../../backend/LexFlow.Api/Program.cs).
- **Constraints:** Choose the lifetime yourself and write a one-line comment explaining why.
- **Acceptance criteria:** The app starts, and the controller can receive the service.
- **Think about:** If `AppInfoService` later depends on a Scoped `DbContext`, is your choice still correct?

**中文**

- **目标**：让容器知道 `IAppInfoService` 由 `AppInfoService` 提供。
- **起点**：`Program.cs` 中的 `TODO(DEVELOPER): Exercise 2`。
- **约束**：自己选择 lifetime，并写一行注释说明理由。
- **验收标准**：应用能启动；controller 能拿到 service。
- **思考**：如果将来 `AppInfoService` 依赖一个 Scoped 的 `DbContext`，你的选择还成立吗？

### Exercise 3 — Write `AppInfoController` from scratch / 从零编写 `AppInfoController` ✅ Completed / 已完成

**English**

- **Objective:** Implement `GET /api/app-info` on your own.
- **Starting point:** [backend/LexFlow.Api/Controllers/AppInfoController.cs](../../backend/LexFlow.Api/Controllers/AppInfoController.cs) (only a spec comment — you write the class).
- **Constraints:** `[ApiController]` + attribute routing; constructor injection; declare the response type for OpenAPI; no business logic in the controller.
- **Acceptance criteria:** `curl http://localhost:5080/api/app-info` returns `200` with camelCase JSON; the endpoint appears in `/scalar`.
- **Testing:** Remove `Skip` from [AppInfoEndpointTests.cs](../../backend/LexFlow.Tests/Api/AppInfoEndpointTests.cs), then run `dotnet test`.

**中文**

- **目标**：独立实现 `GET /api/app-info`。
- **起点**：`AppInfoController.cs`（只有规格注释，class 由你写）。
- **约束**：`[ApiController]` + attribute routing；constructor injection；为 OpenAPI 声明 response type；controller 中不写业务逻辑。
- **验收标准**：`curl http://localhost:5080/api/app-info` 返回 `200` 和 camelCase JSON；`/scalar` 中能看到该 endpoint。
- **测试**：删除 `AppInfoEndpointTests.cs` 中的 `Skip`，运行 `dotnet test`。

### Exercise 4 — Connect React to the endpoint / 前端连接 endpoint ✅ Completed / 已完成

**English**

- **4a:** Implement `getAppInfo()` in [frontend/src/api/appInfo.ts](../../frontend/src/api/appInfo.ts).
- **4b:** In [frontend/src/features/system/AppInfoCard.tsx](../../frontend/src/features/system/AppInfoCard.tsx), replace the `<pre>` with a proper display (four fields; show the time in the user's local time zone).
- **Acceptance criteria:** The "Application Info" card at http://localhost:5173 shows the data from the backend; `npm run typecheck && npm run lint && npm run format:check` pass.
- **Think about:** In the browser DevTools Network tab, is the request URL on port `5173` or `5080`? Why?

**中文**

- **4a**：实现 `appInfo.ts` 中的 `getAppInfo()`。
- **4b**：在 `AppInfoCard.tsx` 中把 `<pre>` 替换为正式的展示（四个字段，时间显示为用户本地时区）。
- **验收标准**：http://localhost:5173 的 "Application Info" 卡片显示后端返回的数据；`npm run typecheck && npm run lint && npm run format:check` 通过。
- **思考**：浏览器 DevTools Network 面板中，请求 URL 是 `:5173` 还是 `:5080`？为什么？

### Exercise 5 — Configuration experiments / 配置实验（只需观察，不用写代码） ✅ Completed / 已完成

**English**

1. Start the API with `AppInfo__EnvironmentLabel="From Env Var"`, call `/api/app-info`, and write down the result.
2. Temporarily set `ApplicationName` in `appsettings.json` to `""`, start the API, and see what happens. Then change it back.
3. In one or two sentences: what is the configuration priority order? What is the value of `ValidateOnStart`?

**中文**

1. 用 `AppInfo__EnvironmentLabel="From Env Var"` 启动 API，调用 `/api/app-info`，记录结果。
2. 临时把 `appsettings.json` 中的 `ApplicationName` 改为 `""`，启动 API，观察发生了什么，然后改回来。
3. 用一两句话写下：配置优先级是什么？`ValidateOnStart` 的价值是什么？

### Task 6 — Explain the request flow (written) / 书面解释 request flow ✅ Completed / 已完成

**English:** In section 5 of [docs/architecture/system-overview.md](../architecture/system-overview.md), describe in your own words the full path of `GET /api/app-info`.

**中文：** 在 `system-overview.md` 第 5 节，用你自己的话写出 `GET /api/app-info` 的完整路径。

### Task 7 — Git

**English**

The scaffold commit (`18e6aa6`) is already pushed to GitHub `main`. Your part:

1. Run `git status` and check what will be added.
2. Commit each exercise separately (for example `feat: implement AppInfoService.GetAppInfo`).

**中文**

脚手架 commit（`18e6aa6`）已推送到 GitHub `main`。你需要：

1. 用 `git status` 检查将要提交的文件。
2. 每个练习单独 commit（例如 `feat: implement AppInfoService.GetAppInfo`）。

---

## G. Acceptance Criteria / 本章验收标准

| # | Criterion (English) | 标准（中文） | How to verify / 如何验证 |
|---|---|---|---|
| 1 | Backend starts locally | 后端本地启动 | `dotnet run --project LexFlow.Api` → `/api/health` returns 200 |
| 2 | Frontend starts locally | 前端本地启动 | `npm run dev` → http://localhost:5173 shows the LexFlow shell |
| 3 | React page calls the backend | React 页面调用后端 | "API Health" card shows Healthy |
| 4 | Developer endpoint done | 开发者 endpoint 完成 | `GET /api/app-info` returns 200 + correct JSON; "Application Info" card shows data |
| 5 | Tests | 测试 | `dotnet test`: 3 passed, 0 skipped |
| 6 | Quality checks | 质量检查 | `dotnet format --verify-no-changes`; `npm run typecheck`, `lint`, `format:check`, `build` all pass |
| 7 | Understanding | 理解 | You can explain the request flow, `Program.cs`, Controller vs Service and DI lifetimes (Knowledge Check) |
| 8 | Docs | 文档 | You wrote section 5 of `system-overview.md` |

---

## H. Hints and Learning Resources / 提示与学习资源

### Level 1 hints (concepts only) / Level 1 概念提示

**English**

- **Ex1:** `IOptions<T>` is only a wrapper. The real configuration object is on one of its properties.
- **Ex2:** Think about the lifetime of each of `AppInfoService`'s dependencies, and whether the service itself holds any changing state.
- **Ex3:** `HealthController` shows how to write attribute routing and response types. The difference: you need to inject an interface and call it.
- **Ex4:** `health.ts` is a one-line function. The `AbortSignal` must be passed all the way to `fetch`.

Need a Level 2 hint (pseudocode / steps) or Level 3 hint (partial code)? Tell me the exercise number.

**中文**

- **Ex1**：`IOptions<T>` 本身只是一个包装，真正的配置对象在它的某个属性上。
- **Ex2**：想一想 `AppInfoService` 的每个依赖分别是什么 lifetime，以及它自己有没有可变状态。
- **Ex3**：`HealthController` 展示了 attribute routing 和 response type 的写法；区别在于你需要注入一个 interface 并调用它。
- **Ex4**：`health.ts` 是一行函数；`AbortSignal` 需要一路传到 `fetch`。

需要 Level 2（伪代码 / 步骤）或 Level 3（部分实现）提示时，告诉我是哪个练习。

### Official documentation / 官方文档

- Dependency injection: https://learn.microsoft.com/aspnet/core/fundamentals/dependency-injection
- Configuration: https://learn.microsoft.com/aspnet/core/fundamentals/configuration/
- Options pattern: https://learn.microsoft.com/aspnet/core/fundamentals/configuration/options
- Middleware: https://learn.microsoft.com/aspnet/core/fundamentals/middleware/
- Controller-based web APIs: https://learn.microsoft.com/aspnet/core/web-api/
- OpenAPI in ASP.NET Core: https://learn.microsoft.com/aspnet/core/fundamentals/openapi/overview
- Integration tests: https://learn.microsoft.com/aspnet/core/test/integration-tests
- TimeProvider: https://learn.microsoft.com/dotnet/standard/datetime/timeprovider-overview
- Vite server.proxy: https://vite.dev/config/server-options#server-proxy
- React effects & cleanup: https://react.dev/learn/synchronizing-with-effects
- AbortController: https://developer.mozilla.org/docs/Web/API/AbortController
