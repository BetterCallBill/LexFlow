# Chapter 1 — Project Setup and System Architecture（学习指南）

> 本文件是 Chapter 1 的学习材料（A–H）。I（Knowledge Check）和 J（Summary）在你完成练习后进行。

---

## A. What You'll Learn — 学习目标

完成本章后，你应该能够：

1. 画出并口述 **React → Vite proxy → ASP.NET Core → Controller → Service → (DB)** 的完整 request flow。
2. 解释 `Program.cs` 的两个阶段：**service registration（build phase）** 和 **middleware pipeline（request phase）**。
3. 区分 **Controller**（HTTP 关注点）和 **Service**（业务/用例逻辑）的职责边界。
4. 理解 **Dependency Injection (DI)** 的三种 lifetime：`Singleton` / `Scoped` / `Transient`，以及 *captive dependency* 问题。
5. 使用 **strongly typed configuration**（`IOptions<T>`），理解配置来源的优先级（appsettings → environment-specific → env vars）。
6. 理解为什么采用 **modular monolith** + 分层项目，以及项目间依赖方向。
7. 独立写出一个 C# endpoint，并用 unit test + integration test 验证。

## B. Why It Matters — 为什么重要

- **真实工作**：新加入一个 .NET 团队，第一件事就是读懂 `Program.cs` 和项目结构。DI 和 configuration 错误（lifetime 用错、环境变量没生效）是生产事故的常见来源。
- **面试高频**：
  - "Walk me through what happens when a request hits your API."
  - "What's the difference between `AddScoped` and `AddSingleton`? When would you use each?"
  - "Why put logic in a service instead of the controller?"
  - "How do you manage configuration and secrets across environments?"
  - "Monolith vs microservices — why did you choose a modular monolith?"
- 这些问题考的不是语法，而是你是否理解 **职责划分** 和 **trade-offs**。

---

## C. Core Concepts — 核心概念

### C1. React SPA architecture

你已经熟悉 React，这里只强调和后端协作相关的点：

- SPA 在浏览器里运行，构建后只是静态文件（HTML/JS/CSS）。它**没有服务器端逻辑**，所有数据都通过 HTTP 从 API 取。
- 因此 **安全和业务规则必须在后端执行**。前端校验只是 UX；后端校验才是 enforcement（Chapter 6 的 "cannot close matter" 规则就是例子）。
- 部署时前后端是两个独立的东西：前端 → Amplify（静态托管/CDN），后端 → Elastic Beanstalk（运行 .NET 进程）。

### C2. HTTP & REST fundamentals

- **Resource-oriented URL**：`/api/matters/42`，名词而非动词（不要 `/api/getMatter?id=42`）。
- **Method 语义**：`GET`（读取，safe + idempotent）、`POST`（创建，非 idempotent）、`PUT`（整体替换，idempotent）、`PATCH`（部分更新）、`DELETE`（idempotent）。
- **Status code** 表达结果：`200 OK`、`201 Created`、`204 No Content`、`400 Bad Request`、`404 Not Found`、`409 Conflict`、`500`。
- **JSON 没有 Date 类型**：C# 的 `DateTimeOffset` 会被序列化成 ISO 8601 字符串，前端拿到的是 `string`，需要 `new Date(...)`。
- ASP.NET Core 默认把 C# 的 `PascalCase` 属性序列化为 `camelCase` JSON（`ApplicationName` → `applicationName`）。

### C3. ASP.NET Core Web API — `Program.cs`

`Program.cs` 是 **composition root**（组合根）：整个应用的对象图在这里被"组装"。它分两段：

```text
┌─ Build phase ───────────────────────────────┐
│ var builder = WebApplication.CreateBuilder() │  ← 加载 configuration、logging、DI 容器
│ builder.Services.AddXxx(...)                 │  ← 注册 services（"菜单"）
│ var app = builder.Build();                   │  ← 容器锁定，之后不能再注册
└──────────────────────────────────────────────┘
┌─ Pipeline phase ────────────────────────────┐
│ app.UseXxx() / app.MapXxx()                  │  ← 按顺序组成 middleware pipeline
│ app.Run();                                   │  ← 启动 Kestrel，开始监听端口
└──────────────────────────────────────────────┘
```

**与 Express 对比：**

| 概念 | Express (Node) | ASP.NET Core |
|---|---|---|
| 入口 | `app.js` / `server.ts` | `Program.cs` |
| Web server | Node `http` 模块 | **Kestrel** |
| Middleware | `app.use((req, res, next) => …)` | `app.Use(async (context, next) => …)` / `app.UseXxx()` |
| 路由 | `app.get('/api/x', handler)` | `[HttpGet]` attribute on controller action，或 Minimal API `app.MapGet` |
| 依赖获取 | `import` 模块 / 手动传参 | **构造函数注入（constructor injection）**，由 DI 容器创建 |
| 配置 | `process.env.X` / `dotenv` | `IConfiguration` + `IOptions<T>`（多来源合并） |

Middleware 的顺序很重要：请求按注册顺序"进入"，响应按相反顺序"出去"（洋葱模型，和 Koa 一样）。例如 `UseAuthentication` 必须在 `UseAuthorization` 之前。

### C4. Controllers vs Services

| | Controller (`LexFlow.Api`) | Service (`LexFlow.Application`) |
|---|---|---|
| 关心 | HTTP：route、status code、请求/响应格式、model binding | 业务/用例：规则、流程、数据访问编排 |
| 知道 HTTP 吗 | 是 | **不应该**（不引用 `HttpContext`、`IActionResult`） |
| 可复用 | 只能通过 HTTP 调用 | 可被 controller、background job、测试直接调用 |
| 测试 | Integration test（WebApplicationFactory） | 纯 unit test，`new` 出来即可 |

原则：**thin controller, fat service**。Controller 做"翻译"：HTTP 请求 → 调用 service → 把结果/异常翻译成 HTTP 响应。

### C5. Dependency Injection fundamentals

**为什么需要 DI？** 在 JS 里你通常直接 `import { db } from './db'`——依赖是硬编码的模块单例，测试时要用 `jest.mock` 去"劫持" import。C# 用 DI：类在构造函数中**声明**它需要什么（通常是 interface），由容器负责创建和传入。

```csharp
// 声明依赖，不关心它从哪来
public sealed class InvoiceService(IClock clock, IInvoiceRepository repo) { ... }
```

好处：**松耦合**（依赖 interface 而非具体实现）、**可测试**（测试中传入 fake）、**生命周期统一管理**。

**三种 lifetime（面试必考）：**

| Lifetime | 实例何时创建 | 典型用途 |
|---|---|---|
| `Singleton` | 整个应用只有一个 | 无状态、线程安全的服务；`TimeProvider`、缓存、`HttpClient` 工厂 |
| `Scoped` | 每个 HTTP request 一个 | **EF Core `DbContext`**、依赖 DbContext 的 service、per-request 状态 |
| `Transient` | 每次注入都新建 | 轻量、无状态的小对象 |

**Captive dependency（陷阱）**：Singleton 依赖了 Scoped 服务 → 那个 Scoped 实例被"俘虏"，活得和 Singleton 一样久。对 `DbContext` 来说这会导致跨请求共享连接、线程安全问题、数据陈旧。ASP.NET Core 在 Development 环境会做 **scope validation**，启动或解析时直接报错。规则：**长生命周期不能依赖短生命周期**。

### C6. Configuration & environment variables

ASP.NET Core 把多个来源**合并**成一个 `IConfiguration`，**后加载的覆盖先加载的**：

```text
appsettings.json
  → appsettings.{Environment}.json   (Environment 来自 ASPNETCORE_ENVIRONMENT)
    → User Secrets (仅 Development)
      → Environment variables
        → Command-line args            ← 优先级最高
```

- 嵌套 key 用 `:` 表示（`AppInfo:Version`）；环境变量里用双下划线 `__`（`AppInfo__Version`），因为有些系统不允许 `:`。
- **Options pattern**：把一个 section 绑定到强类型类，类比 TS 中用 Zod 解析 `process.env` 得到一个 typed config 对象。
  - `IOptions<T>`：Singleton，启动后值不变。
  - `IOptionsSnapshot<T>`：Scoped，每个请求重新读取（支持热更新）。
  - `IOptionsMonitor<T>`：Singleton，可监听变化。
- `ValidateDataAnnotations()` + `ValidateOnStart()`：**fail fast**——配置错误在启动时就暴露，而不是第一个用户请求时才 500。
- **Secrets 永远不要进 appsettings.json / Git**。本地用 User Secrets，AWS 用环境变量或 Secrets Manager（Chapter 9）。

### C7. Modular monolith

- **Monolith**：一个部署单元、一个进程、一个数据库。
- **Modular**：内部按职责/模块清晰分层，依赖方向受编译器约束（项目引用）。
- 相比 microservices：没有网络调用、没有分布式事务、部署和调试简单。代价是不能独立扩展/部署某个模块——但对一个 MVP 和小团队来说这不是问题。
- 依赖方向：`Api → Application → Domain`，`Infrastructure → Application`。`Domain` 不依赖任何项目和框架，这样业务规则不会被 EF Core 或 HTTP 细节污染。

### C8. Git workflow

- 小而聚焦的 commit；message 用祈使句（`Add health check endpoint`）。可选 Conventional Commits：`feat:`、`fix:`、`chore:`、`docs:`、`test:`。
- 先 `git status` / `git diff --staged` 再 commit，确认没有 `bin/`、`obj/`、`node_modules/`、secrets 被加入（`.gitignore` 已配置）。
- 一个 commit 应该让代码库处于可构建的状态。

### C9. C# vs TypeScript — 本章出现的语法

| C# | TypeScript 类比 | 说明 |
|---|---|---|
| `public sealed record AppInfoDto(string Name, …);` | `interface AppInfoDto { name: string }` | record = 不可变数据类型，自带值相等（value equality）。TS interface 只在编译期存在，record 是真实运行时类型 |
| `class Foo(IBar bar) { }`（primary constructor） | `constructor(private bar: IBar) {}` | C# 12 起支持；参数在整个类中可用 |
| `[HttpGet]`、`[Route("api/x")]`（attributes） | decorators `@Get()`（NestJS） | 元数据，框架通过反射读取 |
| `Nullable` enabled：`string` vs `string?` | `strictNullChecks`：`string` vs `string \| null` | 编译期 null 检查，只产生 warning |
| `sealed` | 无直接对应 | 禁止继承；对 DTO/服务是好的默认值 |
| `namespace X;`（file-scoped） | ES module 文件作用域 | C# 用 namespace 组织，而不是文件路径 |
| `ActionResult<T>` | Express 中 `res.status(200).json(t)` | 既能返回 `T`，也能返回 `NotFound()` 等 |
| `Task<T>` | `Promise<T>` | Chapter 4 深入 |

---

## D. Small Code Examples — 独立示例（不是练习答案）

### D1. 自定义 inline middleware（理解 pipeline 顺序）

```csharp
// 放在 app.MapControllers() 之前
app.Use(async (context, next) =>
{
    var started = Stopwatch.GetTimestamp();          // ① 请求"进入"
    await next(context);                             // ② 交给下一个 middleware
    var elapsed = Stopwatch.GetElapsedTime(started); // ③ 响应"出来"
    context.RequestServices
        .GetRequiredService<ILogger<Program>>()
        .LogInformation("{Method} {Path} -> {Status} in {Ms}ms",
            context.Request.Method, context.Request.Path,
            context.Response.StatusCode, elapsed.TotalMilliseconds);
});
```

逐行理解：
- `app.Use(...)`：注册一个 middleware，等价于 Express 的 `app.use((req, res, next) => …)`。
- `context` 是 `HttpContext`，包含 `Request`、`Response`、`RequestServices`（当前 request 的 DI scope）。
- `await next(context)` 之前的代码在请求阶段执行，之后的代码在响应阶段执行——洋葱模型。
- 日志使用 **message template**（`{Method}`）而不是字符串插值：这样日志系统（CloudWatch）可以按字段结构化查询。

### D2. 观察 DI lifetime 的差异

```csharp
public interface IOperationId { Guid Value { get; } }
public sealed class OperationId : IOperationId { public Guid Value { get; } = Guid.NewGuid(); }

// 尝试分别用三种注册方式：
builder.Services.AddScoped<IOperationId, OperationId>();
// builder.Services.AddSingleton<IOperationId, OperationId>();
// builder.Services.AddTransient<IOperationId, OperationId>();

app.MapGet("/demo/lifetime", (IOperationId a, IOperationId b) =>
    new { first = a.Value, second = b.Value });
```

- Singleton：多次请求，`first` 始终相同。
- Scoped：同一请求中 `first == second`，不同请求不同。
- Transient：`first != second`。

（只是概念演示，不需要加入项目。想试的话可以在一个临时分支里加。）

### D3. 配置优先级实验

```bash
# 用环境变量覆盖 appsettings 中的值（双下划线 = 层级）
AppInfo__EnvironmentLabel="From Env Var" dotnet run --project LexFlow.Api
```

这和 Node 中 `PORT=4000 node server.js` 的思路完全一样，只是 .NET 会把它**合并**进同一个配置树，并且优先级高于 JSON 文件。

### D4. 为什么注入 `TimeProvider` 而不是用 `DateTime.UtcNow`

```csharp
// ❌ 难以测试：每次运行结果不同
public bool IsOverdue(DateTimeOffset due) => due < DateTimeOffset.UtcNow;

// ✅ 可测试：测试里传入一个固定时间的 TimeProvider
public bool IsOverdue(DateTimeOffset due, TimeProvider clock) => due < clock.GetUtcNow();
```

JS 中你可能用 `vi.useFakeTimers()` / `jest.setSystemTime()` 全局"篡改"时间；C# 更倾向于把时间作为一个**显式依赖**注入。Chapter 6 的 overdue deadline 逻辑会用到这一点。

---

## E. AI Scaffolding — 已生成的代码

| 区域 | 文件 | 说明 |
|---|---|---|
| Solution | `backend/LexFlow.slnx`、`Directory.Build.props`、`global.json` | .NET 10、Nullable、analyzers、code style 统一配置 |
| Api | `Program.cs`、`Controllers/HealthController.cs`、`Contracts/HealthResponse.cs` | Composition root、OpenAPI + Scalar、健康检查（参考示例） |
| Application | `Options/AppInfoOptions.cs`、`Dtos/AppInfoDto.cs`、`Interfaces/IAppInfoService.cs`、`Services/AppInfoService.cs`（TODO） | 契约和骨架 |
| Domain / Infrastructure | 空项目 | Chapter 2 开始填充 |
| Tests | `Api/HealthEndpointTests.cs`（通过）、`Api/AppInfoEndpointTests.cs`（Skip）、`Application/AppInfoServiceTests.cs`（Skip） | 练习的验收测试 |
| Frontend | Vite + React 19 + TS 7 + Tailwind 4 + oxlint + Prettier；`vite.config.ts` proxy；`AppShell`、`Card`、`HealthStatusCard`、`AppInfoCard`（TODO）、`api/http.ts`、`api/appInfo.ts`（TODO） | 应用外壳 |
| Docs | `AGENTS.md`、`README.md`、`docs/architecture/system-overview.md`、`docs/decisions/architectural-decisions.md`、`docs/learning/progress.md` | 文档 |

---

## F. Your Coding Tasks — 你的练习

建议顺序：Exercise 1 → 2 → 3 → 4 → 5 → Task 6 → Task 7。

### Exercise 1 — Implement `AppInfoService.GetAppInfo()`

- **Objective**：返回一个 `AppInfoDto`，内容来自配置和当前 UTC 时间。
- **Starting Point**：[backend/LexFlow.Application/Services/AppInfoService.cs](../../backend/LexFlow.Application/Services/AppInfoService.cs)
- **Constraints**：使用 `IOptions<T>.Value` 和 `TimeProvider.GetUtcNow()`；不要使用 `DateTime.Now` / `DateTime.UtcNow`。
- **Acceptance Criteria**：返回的四个字段与配置、注入的时间完全一致。
- **Testing**：删除 [AppInfoServiceTests.cs](../../backend/LexFlow.Tests/Application/AppInfoServiceTests.cs) 中的 `Skip = ...`，运行 `dotnet test`。
- **额外思考**：这个 test 为什么不需要启动 web server？

### Exercise 2 — Register the service in DI

- **Objective**：让容器知道 `IAppInfoService` 应该由 `AppInfoService` 提供。
- **Starting Point**：[backend/LexFlow.Api/Program.cs](../../backend/LexFlow.Api/Program.cs) 中的 `TODO(DEVELOPER): Exercise 2`。
- **Constraints**：自己选择 lifetime，并写一行注释说明理由。
- **Acceptance Criteria**：应用能启动；controller 能拿到 service。
- **思考题**：如果将来 `AppInfoService` 依赖一个 Scoped 的 `DbContext`，你的选择还成立吗？

### Exercise 3 — Write `AppInfoController` from scratch

- **Objective**：独立实现 `GET /api/app-info`。
- **Starting Point**：[backend/LexFlow.Api/Controllers/AppInfoController.cs](../../backend/LexFlow.Api/Controllers/AppInfoController.cs)（只有规格注释，class 由你写）。
- **Constraints**：`[ApiController]` + attribute routing；constructor injection；声明 response type 供 OpenAPI 使用；controller 中不写业务逻辑。
- **Acceptance Criteria**：`curl http://localhost:5080/api/app-info` 返回 `200` 和 camelCase JSON；`/scalar` 中能看到该 endpoint。
- **Testing**：删除 [AppInfoEndpointTests.cs](../../backend/LexFlow.Tests/Api/AppInfoEndpointTests.cs) 中的 `Skip`，运行 `dotnet test`。

### Exercise 4 — Connect React to the endpoint

- **4a**：实现 [frontend/src/api/appInfo.ts](../../frontend/src/api/appInfo.ts) 中的 `getAppInfo()`。
- **4b**：在 [frontend/src/features/system/AppInfoCard.tsx](../../frontend/src/features/system/AppInfoCard.tsx) 中把 `<pre>` 替换为正式的展示（四个字段，时间显示为本地时区）。
- **Acceptance Criteria**：http://localhost:5173 的 "Application Info" 卡片显示后端返回的数据；`npm run typecheck && npm run lint && npm run format:check` 通过。
- **思考题**：浏览器 DevTools Network 面板中，请求的 URL 是 `:5173` 还是 `:5080`？为什么？

### Exercise 5 — Configuration experiments（观察即可，不必写代码）

1. 用 `AppInfo__EnvironmentLabel="From Env Var"` 启动 API，调用 `/api/app-info`，记录结果。
2. 临时把 `appsettings.json` 中的 `ApplicationName` 改为 `""`，启动 API，观察发生了什么，再改回来。
3. 用一两句话写下：配置优先级是什么？`ValidateOnStart` 的价值是什么？

### Task 6 — Explain the request flow（书面）

在 [docs/architecture/system-overview.md](../architecture/system-overview.md) 第 5 节，用你自己的话（中英文皆可）写出 `GET /api/app-info` 的完整路径。

### Task 7 — Git

仓库已 `git init`，但 **还没有任何 commit**——由你来做：

1. `git status`，检查哪些文件会被加入，确认没有 `bin/`、`obj/`、`node_modules/`。
2. 把 AI 生成的 scaffolding 作为第一个 commit。
3. 你的练习用一个或多个独立 commit。

---

## G. Acceptance Criteria — 本章验收标准

| # | Criterion | How to verify |
|---|---|---|
| 1 | Backend 本地启动 | `dotnet run --project LexFlow.Api` → `/api/health` 返回 200 |
| 2 | Frontend 本地启动 | `npm run dev` → http://localhost:5173 显示 LexFlow shell |
| 3 | React 页面调用后端 | "API Health" 卡片显示 Healthy |
| 4 | Developer endpoint 完成 | `GET /api/app-info` 返回 200 + 正确 JSON；"Application Info" 卡片显示数据 |
| 5 | Tests | `dotnet test`：3 passed，0 skipped |
| 6 | Quality checks | `dotnet format --verify-no-changes`；`npm run typecheck`、`lint`、`format:check`、`build` 全部通过 |
| 7 | Understanding | 能口述 request flow、`Program.cs` 作用、Controller vs Service、DI lifetime（Knowledge Check） |
| 8 | Docs | `system-overview.md` 第 5 节由你完成 |

---

## H. Hints and Learning Resources

### Level 1 hints（概念提示）

- **Ex1**：`IOptions<T>` 本身只是一个包装；真正的配置对象在它的某个属性上。
- **Ex2**：想一想 `AppInfoService` 的所有依赖分别是什么 lifetime，以及它自己有没有可变状态。
- **Ex3**：`HealthController` 展示了 attribute routing 和 response type 的写法；区别在于你需要注入一个 interface 并调用它。
- **Ex4**：`health.ts` 是一行函数；`AbortSignal` 需要一路传到 `fetch`。

需要 Level 2（伪代码/步骤）或 Level 3（部分实现）提示时，直接告诉我是哪个练习。

### Official documentation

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
