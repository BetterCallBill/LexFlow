# Chapter 1 Handbook — Everything in One Place / 第 1 章手册——全部内容汇总

> **English:** All Chapter 1 knowledge and questions in one file: the lesson ([ch01-guide.md](ch01-guide.md)), the Q&A ([ch01-qa.md](ch01-qa.md)), the request flow ([ch01-request-flow.md](ch01-request-flow.md)), the knowledge check and the interview questions ([ch01-summary.md](ch01-summary.md)). Each topic has a picture or code first, then simple English, then Chinese. Section 17 is a self-test: try to answer before you open each answer.
>
> **中文：** 把第 1 章的知识点和问题汇总在一个文件里：课程（ch01-guide）、问答（ch01-qa）、请求流程（ch01-request-flow）、知识检查和面试题（ch01-summary）。每个主题先给图或代码，然后是简单英文，最后是中文。第 17 节是自测题：先自己回答，再展开看答案。
>
> **Diagrams / 图：** Mermaid. GitHub renders them; in VS Code install "Markdown Preview Mermaid Support". / GitHub 会渲染；VS Code 需安装 "Markdown Preview Mermaid Support"。

---

## Contents / 目录

| Part / 部分 | Topics / 主题 |
|---|---|
| 🗺️ Big picture / 全局 | [0. Chapter map](#0-chapter-map--本章地图) · [1. Architecture](#1-architecture-spa--api--modular-monolith--架构) · [2. Request flow](#2-request-flow-in-8-verbs--8-个动词记住请求流程) |
| ⚙️ Backend / 后端 | [3. Program.cs](#3-programcs-two-phases--两个阶段) · [4. Middleware](#4-middleware-the-onion--洋葱模型) · [5. Controller vs Service](#5-controller-vs-service--控制器与服务) · [6. Dependency injection](#6-dependency-injection--依赖注入) · [7. Configuration](#7-configuration--配置) · [8. TimeProvider](#8-timeprovider-control-now--控制当前时间) |
| 🔤 C# & HTTP | [9. C# syntax](#9-c-syntax-for-tsjs-developers--给-tsjs-开发者的-c-语法) · [10. HTTP & JSON](#10-http-rest-and-json--http-rest-与-json) |
| ⚛️ Frontend / 前端 | [11. Vite proxy](#11-vite-proxy-5173-vs-5080--vite-代理) · [12. fetch, getJson, generics, DRY](#12-fetch-getjson-generics-and-dry) · [13. AbortController](#13-abortcontroller-and-the-abort-guard--取消请求) |
| 🧪 Testing & ops / 测试与运维 | [14. Unit vs integration tests](#14-unit-test-vs-integration-test) · [15. Troubleshooting](#15-troubleshooting-a-500-on-staging--排查-staging-上的-500) · [16. Git](#16-git-and-conventional-commits) |
| 📝 Review / 复习 | [17. Self-test](#17-self-test-question-bank--自测题库) · [18. Pitfalls](#18-top-pitfalls--常见陷阱) · [19. Docs](#19-official-docs--官方文档) |

---

## 0. Chapter map / 本章地图

```mermaid
mindmap
  root((Chapter 1))
    🗺️ Big picture
      React SPA
      ASP.NET Core API
      Modular monolith
      Vite proxy
    ⚙️ Backend
      Program.cs
      Middleware
      Controller vs Service
      DI lifetimes
      Configuration
      TimeProvider
    🔤 CSharp syntax
      sealed
      record
      boxing
    ⚛️ Frontend
      fetch and getJson
      Generics
      AbortController
    🧪 Testing
      Unit test
      Integration test
    🚑 Ops
      Troubleshooting
      Git
```

**English:** Chapter 1 builds one tiny feature, `GET /api/app-info`, from the React card to the C# service. Every topic in this handbook is a piece of that one path.

**中文：** 第 1 章只做了一个小功能 `GET /api/app-info`，从 React 卡片一直到 C# service。本手册的每个主题都是这条路径上的一块。

---

## 1. Architecture: SPA + API + modular monolith / 架构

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

**English**

- A **SPA** is just static files (HTML, JS, CSS) running in the browser. It has no server logic, so **real rules and security must live in the backend**. Frontend checks only make the UI nicer.
- **Monolith** = one deployable app, one process, one database. **Modular** = inside, the code is split into layers, and the compiler enforces the direction through project references.
- Arrows point **inward, toward Domain**. Domain knows nothing about HTTP or EF Core, so business rules stay clean.
- vs microservices: no network calls between modules, no distributed transactions, easy to debug. The cost: you can't deploy or scale one module alone — fine for an MVP and a small team.

**中文**

- **SPA** 只是在浏览器里运行的静态文件，没有服务器逻辑，所以**真正的规则和安全必须放在后端**。前端校验只是让界面更友好。
- **Monolith**：一个部署单元、一个进程、一个数据库。**Modular**：内部分层，依赖方向由编译器通过项目引用强制。
- 箭头**指向内层 Domain**。Domain 不知道 HTTP 和 EF Core，业务规则保持干净。
- 对比 microservices：模块间没有网络调用、没有分布式事务，调试简单。代价是不能单独部署或扩展某个模块——对 MVP 和小团队没问题。

---

## 2. Request flow in 8 verbs / 8 个动词记住请求流程

> **Order → Forward → Enter → Route → Hire → Cook → Pack → Serve**
> **点单 → 转交 → 进门 → 分桌 → 派人 → 做菜 → 打包 → 上桌**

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

**English**

- **Step 0 (startup, once):** `Program.cs` registers services and `app.Run()` opens the door. Nothing is created yet — DI only knows **how** to create things.
- **One-sentence interview answer:** "The component's effect calls `fetch` on a relative URL; the Vite proxy forwards it to Kestrel; routing picks the controller; DI injects the service; the service builds a DTO from configuration and the clock; ASP.NET Core serialises it to camelCase JSON; and React parses it, sets state and re-renders."
- The full 11-step write-up and the funny "LexFlow Diner" diagram are in [ch01-request-flow.md](ch01-request-flow.md).

**中文**

- **第 0 步（启动时一次）：** `Program.cs` 注册服务，`app.Run()` 开门。这时还没有创建任何对象——DI 只知道**如何**创建。
- **面试一句话：** 组件的 effect 用相对 URL 调用 `fetch`；Vite proxy 转发给 Kestrel；routing 选中 controller；DI 注入 service；service 用配置和时钟组装 DTO；ASP.NET Core 序列化成 camelCase JSON；React 解析、设置 state、重新渲染。
- 完整的 11 步说明和"LexFlow 小餐馆"图在 [ch01-request-flow.md](ch01-request-flow.md)。

---

## 3. `Program.cs`: two phases / 两个阶段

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

```csharp
var builder = WebApplication.CreateBuilder(args);          // config, logging, DI container

builder.Services.AddControllers();                          // ① register
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<IAppInfoService, AppInfoService>();

var app = builder.Build();                                  // 🔒 no more registrations

app.MapControllers();                                       // ② pipeline: connect routes
app.Run();                                                  // 🚪 start listening
```

**English**

- `Program.cs` is the **composition root**: the one place where everything is wired together.
- **Phase 1** registers services and loads configuration. **Phase 2** builds the pipeline every request goes through. `builder.Build()` is the line between them.
- **What if you delete `app.MapControllers()`?** It still compiles and starts, but every controller route returns **404**: the controllers exist, but no route points to them.
- Express comparison: `app.js` ≈ `Program.cs`, Node `http` ≈ **Kestrel**, `app.use` ≈ `app.Use`, `import` ≈ **constructor injection**, `process.env` ≈ `IConfiguration` + `IOptions<T>`.

**中文**

- `Program.cs` 是 **composition root**（组合根）：所有对象在这里组装。
- **阶段 1** 注册服务、加载配置。**阶段 2** 搭建每个请求都要经过的 pipeline。分界线是 `builder.Build()`。
- **删掉 `app.MapControllers()` 会怎样？** 能编译、能启动，但所有 controller 路由都返回 **404**：controller 存在，但没有路由指向它们。
- 和 Express 对比：`app.js` ≈ `Program.cs`，Node `http` ≈ **Kestrel**，`app.use` ≈ `app.Use`，`import` ≈ **构造函数注入**，`process.env` ≈ `IConfiguration` + `IOptions<T>`。

---

## 4. Middleware: the onion / 洋葱模型

```mermaid
flowchart LR
    Req(["📨 Request"]) --> M1["🧅 Middleware 1<br/>before next"]
    M1 --> M2["🧅 Middleware 2<br/>before next"]
    M2 --> EP["🎯 Controller action"]
    EP --> M2b["🧅 Middleware 2<br/>after next"]
    M2b --> M1b["🧅 Middleware 1<br/>after next"]
    M1b --> Res(["📬 Response"])
```

```csharp
// A timing middleware (demo only — not in the project)
app.Use(async (context, next) =>
{
    var started = Stopwatch.GetTimestamp();     // ① on the way IN
    await next(context);                        // ② call the next layer
    var ms = Stopwatch.GetElapsedTime(started); // ③ on the way OUT
    app.Logger.LogInformation("{Path} -> {Status} in {Ms}ms",
        context.Request.Path, context.Response.StatusCode, ms.TotalMilliseconds);
});
```

**English**

- A request goes **in** through middleware in the order you registered it, and the response comes **out** in reverse order — like peeling an onion, same as Koa.
- Code before `await next(context)` runs on the way in; code after it runs on the way out.
- **Order matters:** `UseAuthentication` must come before `UseAuthorization`.
- Use **message templates** (`{Path}`), not string interpolation, so log tools like CloudWatch can search by field.

**中文**

- 请求按注册顺序**进入** middleware，响应按相反顺序**出去**——像剥洋葱，和 Koa 一样。
- `await next(context)` 之前的代码在进入时执行，之后的代码在返回时执行。
- **顺序很重要：** `UseAuthentication` 必须在 `UseAuthorization` 之前。
- 日志用 **message template**（`{Path}`）而不是字符串插值，CloudWatch 等工具才能按字段搜索。

---

## 5. Controller vs Service / 控制器与服务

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

```csharp
[ApiController]
[Route("api/app-info")]
public sealed class AppInfoController(IAppInfoService appInfoService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<AppInfoDto>(StatusCodes.Status200OK)]
    public ActionResult<AppInfoDto> Get() => Ok(appInfoService.GetAppInfo());  // thin!
}
```

**English**

- Rule: **thin controller, fat service**. The controller is a translator: HTTP request → call the service → turn the result into an HTTP response.
- The service knows nothing about `HttpContext` or `IActionResult`, so controllers, background jobs and tests can all reuse it.
- **Where does a new rule go?** Example from the knowledge check: "add `(Weekend)` to the label on weekends" → the **service**. It is business logic, and it can be unit tested without a web server.
- Don't wrap the action in an empty `try { } catch { throw; }`. It adds nothing; global error handling deals with exceptions.

**中文**

- 原则：**thin controller, fat service**。Controller 只做翻译：HTTP 请求 → 调用 service → 把结果翻译成 HTTP 响应。
- Service 不知道 `HttpContext`、`IActionResult`，所以 controller、后台任务和测试都能复用它。
- **新规则放哪里？** 知识检查中的例子："周末在 label 后加 `(Weekend)`"→ 放在 **service**。它是业务逻辑，不用 web server 就能做 unit test。
- 不要在 action 外包一层空的 `try { } catch { throw; }`。没有任何作用；异常交给全局错误处理。

---

## 6. Dependency injection / 依赖注入

### 6.1 Why DI, and why depend on interfaces / 为什么用 DI、为什么依赖接口

```mermaid
flowchart LR
    C["🤵 Controller<br/>asks for IAppInfoService"] --> DIC{{"🏢 DI container<br/>a dictionary:<br/>type → how to build it"}}
    DIC -->|"production"| Real["👨‍🍳 AppInfoService"]
    DIC -.->|"tests or later"| Fake["🎭 Fake / cached / logging version"]
```

**English**

- In JS you `import { db } from './db'` — hard-wired, so tests need `jest.mock`. In C# a class **declares** what it needs in its constructor, and the container builds and passes it in.
- **Why the interface (Q7)?** ① Testability — pass a fake. ② Loose coupling — know *what*, not *how*. ③ Swap the implementation by changing one line in `Program.cs`. ④ SOLID's "D": both sides depend on an abstraction. ⑤ Layer boundary: only `Program.cs` knows the concrete class. ⑥ Smaller blast radius when the implementation changes.
- **The Ex3 bug:** the controller asked for `AppInfoService`, but only `IAppInfoService` was a key in the container → `Unable to resolve service for type ...` → **HTTP 500**. The compiler can't catch it: DI resolves **at runtime**.
- ⚠️ **Controllers are not registered as services**, so startup validation does **not** check their constructor parameters. A missing registration shows up as a 500 on the first request, in **every** environment (that's why Ex3 failed even in Development).

**中文**

- JS 里 `import { db } from './db'`——写死的，测试要 `jest.mock`。C# 里类在构造函数中**声明**需要什么，由容器创建并传入。
- **为什么依赖接口（Q7）？** ① 可测试——传入 fake。② 松耦合——只知道"做什么"，不知道"怎么做"。③ 改 `Program.cs` 一行就能换实现。④ SOLID 的 "D"：两边都依赖抽象。⑤ 分层边界：只有 `Program.cs` 知道具体类。⑥ 实现变化时影响范围更小。
- **Ex3 的 bug：** controller 要的是 `AppInfoService`，但容器里的 key 只有 `IAppInfoService` → `Unable to resolve service for type ...` → **HTTP 500**。编译器发现不了：DI 在**运行时**解析。
- ⚠️ **Controller 没有注册为服务**，所以启动时的校验**不会**检查它的构造函数参数。缺少注册会在第一次请求时变成 500，**任何环境**都一样（所以 Ex3 在 Development 下也是 500）。

### 6.2 Three lifetimes / 三种生命周期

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

```csharp
// Demo: see the lifetimes yourself (not in the project)
public sealed class OperationId { public Guid Value { get; } = Guid.NewGuid(); }

builder.Services.AddScoped<OperationId>();   // try AddSingleton / AddTransient too

app.MapGet("/demo", (OperationId a, OperationId b) => new { a = a.Value, b = b.Value });
// Singleton: same on every request · Scoped: a == b, new per request · Transient: a != b
```

**English**

| Lifetime | New instance when? | Typical use |
|---|---|---|
| 🟣 `Singleton` | Once for the app | Stateless, thread-safe: `TimeProvider`, caches, `AppInfoService` |
| 🟢 `Scoped` | Once per HTTP request | **EF Core `DbContext`** and services that use it |
| 🟡 `Transient` | Every time it's injected | Small, lightweight, stateless helpers |

**Why `AppInfoService` is a Singleton (Ex2):** it has no changing state, and its dependencies (`IOptions<T>`, `TimeProvider`) are Singletons too. If it ever needs a `DbContext`, it must become Scoped.

**中文**

| 生命周期 | 何时新建实例 | 典型用途 |
|---|---|---|
| 🟣 `Singleton` | 整个应用一次 | 无状态、线程安全：`TimeProvider`、缓存、`AppInfoService` |
| 🟢 `Scoped` | 每个 HTTP 请求一次 | **EF Core `DbContext`** 以及使用它的 service |
| 🟡 `Transient` | 每次注入都新建 | 轻量、无状态的小工具 |

**为什么 `AppInfoService` 用 Singleton（Ex2）：** 没有可变状态，依赖（`IOptions<T>`、`TimeProvider`）也都是 Singleton。一旦需要 `DbContext`，就必须改成 Scoped。

### 6.3 Captive dependency — the trap / 陷阱

```mermaid
flowchart LR
    R1["📨 Request 1"] --> S["🟣 Singleton service<br/>lives forever"]
    R2["📨 Request 2"] --> S
    R3["📨 Request 3"] --> S
    S --> DB["🟢 DbContext 🔒<br/>should die after ONE request<br/>but is now trapped and SHARED"]
```

**English**

- **Rule: a long-lived service must not depend on a shorter-lived one.** A Singleton holding a Scoped `DbContext` keeps it forever, and many requests use it at the same time.
- **What goes wrong:** `DbContext` is not thread-safe → random exceptions under load, stale data, one request's tracked changes leaking into another.
- **Development catches it at startup** (scope validation is on): `Cannot consume scoped service 'LexFlowDbContext' from singleton 'IAppInfoService'.`
- **Turning validation off is a bad idea** — it hides the bug until production, where it fails randomly.
- **Fix:** register the service as **Scoped**, or inject `IDbContextFactory<T>` / `IServiceScopeFactory` and create a short-lived context when needed.

**中文**

- **规则：长生命周期的服务不能依赖短生命周期的服务。** Singleton 持有 Scoped 的 `DbContext`，就会永远留着它，多个请求同时使用。
- **会出什么问题：** `DbContext` 不是线程安全的 → 高并发下随机报错、数据陈旧、一个请求追踪的修改泄漏到另一个请求。
- **Development 启动时就会报错**（开启了 scope 校验）：`Cannot consume scoped service 'LexFlowDbContext' from singleton 'IAppInfoService'.`
- **关掉校验是坏主意**——只是把 bug 藏到生产环境，然后随机出错。
- **修复：** 把 service 注册为 **Scoped**，或注入 `IDbContextFactory<T>` / `IServiceScopeFactory`，需要时创建短生命周期的 context。

---

## 7. Configuration / 配置

### 7.1 Who wins? The priority ladder / 优先级阶梯

```mermaid
flowchart BT
    A["1️⃣ appsettings.json<br/>📖 printed recipe book"] --> B["2️⃣ appsettings.Development.json<br/>or .Staging.json ..."]
    B --> C["3️⃣ User secrets<br/>Development only"]
    C --> D["4️⃣ Environment variables<br/>🗒️ AppInfo__Version"]
    D --> E["5️⃣ Command-line args<br/>🏆 highest — wins"]
```

```bash
# Override one value without touching any file (__ = one nesting level, like ":")
AppInfo__EnvironmentLabel="From Env Var" dotnet run --project LexFlow.Api
```

**English**

- ASP.NET Core **merges** all sources into one `IConfiguration`. **The later source wins** — sticky notes beat the printed recipe.
- Nested keys use `:` (`AppInfo:Version`). Environment variables use `__` (`AppInfo__Version`), because some systems don't allow `:`.
- Like `PORT=4000 node server.js` — but .NET merges it into the same config tree.
- **Never put secrets in `appsettings.json` or Git.** Locally: user secrets. AWS: environment variables or Secrets Manager (Ch9).

**中文**

- ASP.NET Core 把所有来源**合并**成一个 `IConfiguration`。**后面的覆盖前面的**——便利贴优先于印刷菜谱。
- 嵌套 key 用 `:`（`AppInfo:Version`），环境变量用 `__`（`AppInfo__Version`），因为有些系统不允许 `:`。
- 类似 `PORT=4000 node server.js`，但 .NET 会把它合并进同一个配置树。
- **Secrets 绝不放进 `appsettings.json` 或 Git。** 本地用 user secrets，AWS 用环境变量或 Secrets Manager（Ch9）。

### 7.2 Options pattern and `.Value` / Options pattern 与 `.Value`

```text
IOptions<AppInfoOptions>      ← 🎁 the wrapper that DI injects
   └─ .Value                  ← 📦 the real AppInfoOptions, already bound from config
        ├─ .ApplicationName
        ├─ .Version
        └─ .EnvironmentLabel
```

```csharp
public sealed class SmtpOptions          // unrelated example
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
    public string Describe() => $"{smtpOptions.Value.Host}:{smtpOptions.Value.Port}";
}
```

**English**

- Options pattern = bind a config section to a typed class. TS analogy: parse `process.env` with Zod to get a typed object.
- **Open the wrapper first:** `options.Value.Host`. Common mistakes: `options.Host` (compile error), `options.Value.ToString()` (prints the type name, not the values).
- Three flavours: `IOptions<T>` (Singleton, fixed after startup), `IOptionsSnapshot<T>` (Scoped, re-read per request), `IOptionsMonitor<T>` (Singleton, latest value + `OnChange`).
- **Is `.Value` unboxing? No.** It's a normal property returning a reference to a class. Boxing only happens between a **value type** and `object`/an interface (see 9.4).
- **`ValidateOnStart` = fail fast (Ex5).** With `ApplicationName = ""`, the app **refuses to start** with `The ApplicationName field is required.` Without it, the app starts and the error appears only when someone calls the endpoint → a 500 for a real user.

**中文**

- Options pattern：把配置节绑定到强类型类。TS 类比：用 Zod 解析 `process.env` 得到带类型的对象。
- **先打开包装：** `options.Value.Host`。常见错误：`options.Host`（编译错误）、`options.Value.ToString()`（打印类型名，不是配置值）。
- 三种变体：`IOptions<T>`（Singleton，启动后不变）、`IOptionsSnapshot<T>`（Scoped，每个请求重新读）、`IOptionsMonitor<T>`（Singleton，最新值 + `OnChange`）。
- **`.Value` 是 unboxing 吗？不是。** 它只是返回一个 class 引用的普通属性。boxing 只发生在**值类型**和 `object`/interface 之间（见 9.4）。
- **`ValidateOnStart` = fail fast（Ex5）。** `ApplicationName = ""` 时，应用**拒绝启动**，报 `The ApplicationName field is required.`。没有它的话，应用能启动，直到有人调用 endpoint 才报错 → 真实用户看到 500。

### 7.3 Environments — why staging said "Default" / 环境——为什么 staging 显示 "Default"

```mermaid
flowchart TD
    Q{"Is ASPNETCORE_ENVIRONMENT set?"}
    Q -->|"Locally: launchSettings.json sets Development"| Dev["Load appsettings.Development.json<br/>→ label = Local Development ✅"]
    Q -->|"On a server: nothing set"| Prod["Environment = Production 😮"]
    Prod --> NoFile["No appsettings.Production.json<br/>→ only appsettings.json<br/>→ label = Default"]
    Q -->|"Set to Staging"| Stg["Load appsettings.Staging.json<br/>→ label = Staging ✅"]
```

**English**

- `launchSettings.json` is used **only by `dotnet run` on your machine**. It is never deployed.
- On a server with no `ASPNETCORE_ENVIRONMENT`, the environment is **`Production`**. `appsettings.Development.json` is not loaded, so only the base value `"Default"` is left.
- **Two fixes:** ① set `AppInfo__EnvironmentLabel=Staging` as an environment variable; ② add `appsettings.Staging.json` **and** set `ASPNETCORE_ENVIRONMENT=Staging`.
- Try it locally: `dotnet run --project LexFlow.Api --no-launch-profile` → you'll see `"Default"`.

**中文**

- `launchSettings.json` **只在你本机的 `dotnet run` 中使用**，永远不会部署。
- 服务器上没有设置 `ASPNETCORE_ENVIRONMENT` 时，环境就是 **`Production`**。不会加载 `appsettings.Development.json`，只剩基础值 `"Default"`。
- **两种修复：** ① 设置环境变量 `AppInfo__EnvironmentLabel=Staging`；② 新建 `appsettings.Staging.json`，**并**设置 `ASPNETCORE_ENVIRONMENT=Staging`。
- 本地试一下：`dotnet run --project LexFlow.Api --no-launch-profile` → 你会看到 `"Default"`。

---

## 8. `TimeProvider`: control "now" / 控制当前时间

```mermaid
flowchart LR
    S["👨‍🍳 Service<br/>what time is it?"] --> TP{{"⏰ TimeProvider"}}
    TP -->|"production"| Real["🌍 TimeProvider.System<br/>the real clock"]
    TP -->|"unit tests"| Fake["🧊 a frozen clock<br/>always the same time"]
```

```csharp
// Unrelated example: a greeting that depends on the hour
public sealed class Greeter(TimeProvider clock)
{
    public string Greet() => clock.GetUtcNow().Hour < 12 ? "Good morning" : "Good afternoon";
}

// ❌ Hidden static dependency — a different result every run, so it can't be tested reliably
public string GreetBad() => DateTimeOffset.UtcNow.Hour < 12 ? "Good morning" : "Good afternoon";
```

```csharp
// The test freezes time, so the result is always the same.
// FixedTimeProvider = a tiny TimeProvider subclass that always returns one time
// (the same private helper as in AppInfoServiceTests.cs).
[Theory]
[InlineData(9, "Good morning")]
[InlineData(15, "Good afternoon")]
public void Greet_UsesTheInjectedClock(int hour, string expected)
{
    var clock = new FixedTimeProvider(new DateTimeOffset(2026, 1, 1, hour, 0, 0, TimeSpan.Zero));
    Assert.Equal(expected, new Greeter(clock).Greet());
}
```

**English**

- `DateTime.UtcNow` and `DateTimeOffset.UtcNow` have the **same problem**: they're static calls to the system clock. Switching between them only changes the return type.
- Inject `TimeProvider`: production gets the real clock, tests get a frozen one → **deterministic** tests (same result every run, on any day).
- JS comparison: `vi.useFakeTimers()` changes global time. C# makes time an **explicit dependency** instead.
- **Watch the time zone:** `GetUtcNow()` is UTC. "Saturday" or "9 am" for a law firm usually means **local** time. This comes back in Chapter 6 (deadlines).
- `[Theory]` + `[InlineData]` runs one test with many inputs — great for edge cases like Friday 23:59.

**中文**

- `DateTime.UtcNow` 和 `DateTimeOffset.UtcNow` 的**问题一样**：都是对系统时钟的 static 调用。两者互换只改变返回类型。
- 注入 `TimeProvider`：生产环境用真实时钟，测试用冻结的时钟 → 测试**确定**（任何一天运行结果都相同）。
- JS 对比：`vi.useFakeTimers()` 修改全局时间。C# 把时间作为**显式依赖**。
- **注意时区：** `GetUtcNow()` 是 UTC。律所说的"周六"或"早上 9 点"通常是**本地**时间。第 6 章（deadline）会再遇到。
- `[Theory]` + `[InlineData]` 用多组输入运行同一个测试——适合测周五 23:59 这样的边界。

---

## 9. C# syntax for TS/JS developers / 给 TS/JS 开发者的 C# 语法

### 9.1 Cheat sheet / 速查表

| C# | TypeScript analogy | Note / 说明 |
|---|---|---|
| `public sealed record AppInfoDto(string Name, …);` | `interface AppInfoDto { name: string }` | Real runtime type with value equality / 真实运行时类型，值相等 |
| `class Foo(IBar bar) { }` (primary constructor) | `constructor(private bar: IBar) {}` | C# 12+; `bar` usable in the whole class / 整个类都能用 `bar` |
| `[HttpGet]`, `[Route("api/x")]` | NestJS `@Get()` decorators | Metadata read by the framework / 框架读取的元数据 |
| `string` vs `string?` | `string` vs `string \| null` | Nullable warnings at compile time / 编译期 null 警告 |
| `sealed` | — (none) | Can't be inherited / 不能被继承 |
| `namespace X;` | ES module scope | Organised by namespace, not file path / 按 namespace 组织 |
| `ActionResult<T>` | `res.status(200).json(t)` | Return `T` or `NotFound()` etc. / 返回 `T` 或 `NotFound()` 等 |
| `Task<T>` | `Promise<T>` | Chapter 4 |
| `init` | `readonly` | Set only when the object is created / 只能在创建时赋值 |

### 9.2 `sealed` (Q1)

```csharp
public sealed class AppInfoService { }
public class MyService : AppInfoService { }   // ❌ CS0509: cannot derive from sealed type
```

**English:** `sealed` = **nobody can inherit from this class**. Make classes sealed by default: it shows intent ("use composition, not inheritance"), nobody can override its behaviour, the JIT can call methods directly (small speed gain), and analyzer **CA1852** suggests it.

**中文：** `sealed` = **不能被继承**。默认加上：表达意图（"用组合，不用继承"）、别人无法 override 它的行为、JIT 可以直接调用方法（少量性能收益），analyzer **CA1852** 也会建议。

### 9.3 `record` vs `class` vs `record struct` (Q2)

```mermaid
flowchart LR
    subgraph CL["🏠 class — compares ADDRESSES"]
        c1["c1"] --> o1["📦 Name = Ann"]
        c2["c2"] --> o2["📦 Name = Ann"]
        n1["c1 == c2 → False ❌<br/>two different boxes"]
    end
    subgraph RC["🔍 record — compares CONTENTS"]
        r1["r1"] --> p1["📦 Name = Ann"]
        r2["r2"] --> p2["📦 Name = Ann"]
        n2["r1 == r2 → True ✅<br/>same contents"]
    end
```

```csharp
public record PersonRecord(string Name);                 // one line generates a lot:
var r1 = new PersonRecord("Ann");
var r2 = r1 with { Name = "Bob" };                       // copy + change, like { ...r1, name: "Bob" }
Console.WriteLine(r1);                                   // PersonRecord { Name = Ann }
var (name) = r1;                                         // deconstruct

public readonly record struct Coordinate(double Lat, double Lng);  // small value type
```

**English**

| | `class` | `record` (class) | `readonly record struct` |
|---|---|---|---|
| `==` compares | references | values | values |
| Lives on | heap | heap | stack / inline (copied on assignment) |
| Can be `null` | yes | yes | no (unless `Coordinate?`) |
| Use for | services, **EF Core entities** | **DTOs**, API contracts | tiny values: coordinates, strongly typed IDs |

- ⚠️ `record struct Point(int X, int Y)` has **mutable** properties — almost always write `readonly record struct`.
- `record struct` is only worth it for small values (~16 bytes) created in large numbers; otherwise use `record`.
- **Why aren't EF Core entities records?** An entity's equality is its **`Id`**, and EF Core must track and change **the same instance**. Value equality + immutability fight that.
- JS comparison: JS has no custom value types — think of `readonly record struct` as "a primitive you define yourself".

**中文**

| | `class` | `record`（class） | `readonly record struct` |
|---|---|---|---|
| `==` 比较 | 引用 | 值 | 值 |
| 存储位置 | heap | heap | stack / 内联（赋值时复制） |
| 可以为 `null` | 可以 | 可以 | 不可以（除非 `Coordinate?`） |
| 用于 | service、**EF Core entity** | **DTO**、API 契约 | 很小的值：坐标、强类型 ID |

- ⚠️ `record struct Point(int X, int Y)` 的属性是**可变的**——几乎总是写 `readonly record struct`。
- `record struct` 只适合大量创建的小值（约 16 字节以内）；其他情况用 `record`。
- **EF Core entity 为什么不用 record？** entity 的相等由 **`Id`** 决定，EF Core 需要追踪并修改**同一个实例**。值相等 + 不可变和它冲突。
- JS 对比：JS 没有自定义值类型——把 `readonly record struct` 想成"你自己定义的 primitive"。

### 9.4 Boxing (Q4)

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

**English:** Boxing = putting a **value type** (`int`, `struct`) into an `object`/interface → a heap allocation. It happens with non-generic collections (`ArrayList`) or casting a struct to an interface. **Generics avoid it** (`List<int>`). `IOptions<T>.Value` is not boxing: `T` must be a class (`where T : class`).

**中文：** Boxing = 把**值类型**（`int`、`struct`）放进 `object`/interface → 一次 heap 分配。常见于非泛型集合（`ArrayList`）或把 struct 转成 interface。**泛型可以避免**（`List<int>`）。`IOptions<T>.Value` 不是 boxing：`T` 必须是 class（`where T : class`）。

---

## 10. HTTP, REST and JSON / HTTP、REST 与 JSON

| Method | Meaning | Safe? | Idempotent? |
|---|---|---|---|
| `GET` | read / 读取 | ✅ | ✅ |
| `POST` | create / 创建 | ❌ | ❌ (two calls = two items) |
| `PUT` | replace all / 整体替换 | ❌ | ✅ |
| `PATCH` | update part / 部分更新 | ❌ | usually ❌ |
| `DELETE` | remove / 删除 | ❌ | ✅ |

```json
// C#: new AppInfoDto("LexFlow", "0.1.0", "Local Development", DateTimeOffset)
{
  "applicationName": "LexFlow",
  "version": "0.1.0",
  "environmentLabel": "Local Development",
  "serverTimeUtc": "2026-11-17T03:15:00+00:00"
}
```

**English**

- URLs name **resources (nouns)**: `/api/matters/42`, not `/api/getMatter?id=42`.
- Status codes: `200 OK`, `201 Created`, `204 No Content`, `400 Bad Request`, `404 Not Found`, `409 Conflict`, `500 Internal Server Error`.
- ASP.NET Core turns `PascalCase` into **camelCase** JSON (`ApplicationName` → `applicationName`).
- **JSON has no date type.** A `DateTimeOffset` becomes an ISO 8601 **string**; the frontend calls `new Date(s).toLocaleString()` to show local time.

**中文**

- URL 表示**资源（名词）**：`/api/matters/42`，不是 `/api/getMatter?id=42`。
- 状态码：`200`、`201`、`204`、`400`、`404`、`409`、`500`。
- ASP.NET Core 把 `PascalCase` 变成 **camelCase** JSON（`ApplicationName` → `applicationName`）。
- **JSON 没有日期类型。** `DateTimeOffset` 变成 ISO 8601 **字符串**；前端用 `new Date(s).toLocaleString()` 显示本地时间。

---

## 11. Vite proxy: 5173 vs 5080 / Vite 代理

```mermaid
sequenceDiagram
    participant B as 🧑 Browser<br/>page on :5173
    participant V as 🛎️ Vite :5173
    participant K as 🏰 API :5080
    B->>V: GET /api/app-info (same origin ✅)
    Note right of V: path starts with /api<br/>→ "not my kitchen, next door!"
    V->>K: GET http://localhost:5080/api/app-info
    K-->>V: 200 JSON
    V-->>B: 200 JSON
    Note over B: DevTools Network shows :5173 —<br/>the browser never talks to :5080
```

```ts
// vite.config.ts
server: {
  port: 5173,
  proxy: { '/api': { target: 'http://localhost:5080', changeOrigin: true } },
}
```

**English**

- The frontend uses **relative URLs** (`/api/app-info`), so the browser sends them to the page's own origin, **:5173**. Vite forwards `/api/*` to **:5080**.
- Same origin → **no CORS** needed locally. In AWS (Ch9) the frontend and API are on different domains, so CORS must be configured and restricted.
- The proxy exists **only in development**. `npm run build` produces static files with no proxy.

**中文**

- 前端用**相对 URL**（`/api/app-info`），浏览器把请求发到页面自己的源 **:5173**，Vite 再把 `/api/*` 转发到 **:5080**。
- 同源 → 本地**不需要 CORS**。AWS 上（Ch9）前端和 API 在不同域名，必须配置并限制 CORS。
- proxy **只在开发时**存在。`npm run build` 产出的静态文件没有 proxy。

---

## 12. `fetch`, `getJson`, generics and DRY

### 12.1 `fetch` doesn't fail on 404/500 (Q9) / fetch 遇到 404/500 不会失败

```mermaid
flowchart TD
    F["📡 fetch /api/x"] --> N{"Did the network work?"}
    N -->|"No: offline, DNS, CORS, aborted"| RJ["❌ Promise REJECTS"]
    N -->|"Yes"| RS["✅ Promise RESOLVES<br/>even for 404 or 500 😱"]
    RS --> OK{"response.ok?<br/>status 200–299"}
    OK -->|"No"| TH["💥 getJson throws ApiError with status"]
    OK -->|"Yes"| J["🎁 response.json → T"]
```

```ts
export async function getJson<T>(path: string, signal?: AbortSignal): Promise<T> {
  const response = await fetch(path, { headers: { Accept: 'application/json' }, signal })
  if (!response.ok) {
    throw new ApiError(response.status, `GET ${path} failed with HTTP ${response.status}`)
  }
  return (await response.json()) as T
}

export const getAppInfo = (signal?: AbortSignal) => getJson<AppInfo>('/api/app-info', signal)
```

**English**

- `fetch` only rejects when the **network** fails. A 500 still resolves — without `response.ok`, an error page would be treated as data.
- `getJson` does what every GET needs: headers + signal, the `ok` check, a typed `ApiError`, JSON parsing. C# equivalent: `HttpClient` + `EnsureSuccessStatusCode()`.

**中文**

- `fetch` 只在**网络**失败时 reject。500 仍然会 resolve——不检查 `response.ok`，错误页面会被当成数据。
- `getJson` 做每个 GET 都需要的事：header + signal、`ok` 检查、带类型的 `ApiError`、解析 JSON。C# 对应：`HttpClient` + `EnsureSuccessStatusCode()`。

### 12.2 `Promise<AppInfo>` — generics (Q8) / 泛型

| TypeScript | C# |
|---|---|
| `Promise<AppInfo>` | `Task<AppInfoDto>` |
| `Promise<void>` | `Task` |
| `T[]` / `Array<T>` | `List<T>` |

**English:** `Promise` is the box, `AppInfo` is what's inside when it resolves. ⚠️ TS types are **erased at runtime**, so `as T` is only a promise to the compiler — nothing checks the JSON really matches. C# generics still exist at runtime. Chapter 5 adds runtime checks with Zod.

**中文：** `Promise` 是盒子，`AppInfo` 是 resolve 后盒子里的东西。⚠️ TS 类型在**运行时被擦除**，所以 `as T` 只是对编译器的承诺——没有任何东西检查 JSON 是否真的匹配。C# 泛型在运行时仍然存在。第 5 章用 Zod 做运行时校验。

### 12.3 DRY (Q11)

```mermaid
flowchart LR
    A["getHealth"] --> G["🧰 getJson<br/>ONE place for<br/>fetch + ok + errors"]
    B["getAppInfo"] --> G
    C["getMatters (Ch5)"] --> G
    G --> F["📡 fetch"]
```

**English:** **D**on't **R**epeat **Y**ourself — each piece of **knowledge** has one source of truth. Change error handling once, not ten times. Other examples: `AppInfoOptions.SectionName`, `Directory.Build.props`. ⚠️ DRY is about duplicated **knowledge**, not code that just **looks** the same. If two pieces change for different reasons, keep them apart. **Rule of Three:** abstract on the third copy — a wrong abstraction is worse than duplication.

**中文：** **D**on't **R**epeat **Y**ourself——每份**知识**只有一个权威来源。错误处理改一次，而不是十次。其他例子：`AppInfoOptions.SectionName`、`Directory.Build.props`。⚠️ DRY 针对的是**知识**重复，而不是代码**看起来**一样。两段代码改变的原因不同就分开放。**Rule of Three：** 第三次重复时再抽象——错误的抽象比重复更糟。

---

## 13. `AbortController` and the abort guard / 取消请求

### 13.1 What `signal` is (Q10)

```ts
const controller = new AbortController()          // 🎮 the remote control
fetch('/api/x', { signal: controller.signal })     // 📡 give the request the signal
controller.abort()                                 // 🙅 stop! → fetch rejects with AbortError
```

| JavaScript | C# (Chapter 4) |
|---|---|
| `AbortController` | `CancellationTokenSource` |
| `AbortSignal` | `CancellationToken` |
| `controller.abort()` | `cts.Cancel()` |
| rejects with `AbortError` | throws `OperationCanceledException` |

**English:** The component that starts a request holds the remote, and **passes the signal all the way down**: component → `getAppInfo` → `getJson` → `fetch`. (C#: Controller → Service → EF Core.) Don't drop it halfway.

**中文：** 发起请求的组件持有遥控器，并把信号**一路传下去**：组件 → `getAppInfo` → `getJson` → `fetch`（C#：Controller → Service → EF Core）。不要在中途断掉。

### 13.2 Why check `aborted` in `catch` (Q12)

```mermaid
sequenceDiagram
    participant R as ⚛️ React StrictMode (dev)
    participant E as 🪝 useEffect
    participant A as 📡 Request A
    participant B as 📡 Request B
    R->>E: mount 1
    E->>A: start A
    R->>E: unmount → cleanup
    E-->>A: abort() 🙅
    R->>E: mount 2
    E->>B: start B
    A-->>E: rejects with AbortError ❌
    Note over E: no guard → setState(error) → error FLASH 😱<br/>with guard → "I cancelled it myself" → ignore 😌
    B-->>E: data ✅ → setState(success)
```

```tsx
useEffect(() => {
  const controller = new AbortController()
  getAppInfo(controller.signal)
    .then((data) => setState({ kind: 'success', data }))
    .catch((error: unknown) => {
      if (controller.signal.aborted) return          // 🛡️ the abort guard
      setState({ kind: 'error', message: error instanceof Error ? error.message : String(error) })
    })
  return () => controller.abort()                  // cleanup: cancel on unmount
}, [])
```

**English**

- Cleanup calls `abort()` → `fetch` **rejects** → `catch` runs. Without the guard, a request **you cancelled on purpose** looks like a real error.
- Why cancel at all? The component can unmount before the response arrives (navigation, StrictMode). Cancelling saves work and stops a late old response from overwriting newer state (a **race condition** — matters in Ch5 when loading by `matterId`).
- Try it: comment out the guard, DevTools → Network → **Slow 4G**, reload, watch the error flash and the **canceled** request. Then restore it.

**中文**

- cleanup 调用 `abort()` → `fetch` **reject** → 进入 `catch`。没有这个判断，**你主动取消的请求**看起来就像真错误。
- 为什么要取消？组件可能在响应返回前卸载（切换页面、StrictMode）。取消可以节省资源，并防止晚到的旧响应覆盖新 state（**race condition**——第 5 章按 `matterId` 加载时很重要）。
- 动手：注释掉这行，DevTools → Network → **Slow 4G**，刷新，观察闪过的错误和 **canceled** 请求，然后恢复。

---

## 14. Unit test vs integration test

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

**English**

| | Unit test | Integration test |
|---|---|---|
| Creates the object | you `new` it | `WebApplicationFactory` runs `Program.cs` |
| DI / config / HTTP | none / test values / none | real / real `appsettings.json` / in-memory TestServer (no port, not Kestrel) |
| Checks | the class's **logic** | the **wiring**: DI, routing, middleware, camelCase JSON |
| Speed, finding bugs | fast, points to the exact problem | slower, failure could be any layer |

- **Why doesn't the unit test need a web server?** The service has no HTTP code. You just create it and pass its dependencies by hand.
- The integration test uses the **real** clock, so it can only check `serverTimeUtc` **exists**. Only the unit test can check the exact time. They complement each other.
- End-to-end tests (Ch8) go one step further: a real browser clicks through the real app.

**中文**

| | Unit test | Integration test |
|---|---|---|
| 创建对象 | 自己 `new` | `WebApplicationFactory` 运行 `Program.cs` |
| DI / 配置 / HTTP | 无 / 测试里的值 / 无 | 真实 / 真实 `appsettings.json` / 内存 TestServer（不开端口，不是 Kestrel） |
| 验证 | 类的**逻辑** | **wiring**：DI、路由、middleware、camelCase JSON |
| 速度、定位 | 快，失败点精确 | 较慢，失败可能来自任何一层 |

- **为什么 unit test 不需要 web server？** service 没有 HTTP 代码。直接创建它、手动传入依赖即可。
- integration test 用的是**真实**时钟，只能断言 `serverTimeUtc` **存在**。确切时间只有 unit test 能验证。两者互补。
- E2E 测试（Ch8）更进一步：真实浏览器在真实应用中点击。

---

## 15. Troubleshooting a 500 on staging / 排查 staging 上的 500

**Scenario / 场景：** API Health card is fine ✅, but Application Info shows `GET /api/app-info failed with HTTP 500` ❌. / Health 卡片正常，但 Application Info 显示 500。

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

**English**

1. **Logs first.** The stack trace usually names the cause.
2. **Use the clue "health works".** The app started, so `ValidateOnStart` config errors are ruled out — they would stop the whole app (Ex5).
3. **Top suspect: DI.** Look for `Unable to resolve service for type ...` (Ex3). Controllers aren't validated at startup, so this shows up only on request.
4. **Exception in the service** → follow the stack trace.
5. **`curl` the API directly** to split "API problem" from "proxy/frontend problem".
6. Don't guess causes that don't apply: `/api/app-info` doesn't touch a database yet.

**中文**

1. **先看日志。** stack trace 通常直接说明原因。
2. **利用"health 正常"这个线索。** 应用启动了，所以可以排除 `ValidateOnStart` 配置错误——那会让整个应用无法启动（Ex5）。
3. **首要嫌疑：DI。** 找 `Unable to resolve service for type ...`（Ex3）。controller 启动时不校验，所以只在请求时出现。
4. **service 内部异常** → 顺着 stack trace 找。
5. **直接 `curl` API**，区分是 API 问题还是 proxy/前端问题。
6. 不要猜不成立的原因：`/api/app-info` 目前不访问数据库。

---

## 16. Git and Conventional Commits

```mermaid
gitGraph
    commit id: "18e6aa6 chore: scaffold"
    commit id: "fc858de feat(api): app-info"
    commit id: "31f3a24 feat(web): info card"
    commit id: "bb7b7f3 docs: bilingual"
```

**English**

- Small, focused commits. Prefixes: `feat:`, `fix:`, `chore:`, `docs:`, `test:`, `refactor:`; optional scope like `feat(api):`.
- Before committing: `git status` and `git diff --staged`. No `bin/`, `obj/`, `node_modules/` or secrets.
- Every commit should still build.

**中文**

- 小而聚焦的 commit。前缀：`feat:`、`fix:`、`chore:`、`docs:`、`test:`、`refactor:`；可选 scope，如 `feat(api):`。
- 提交前：`git status` 和 `git diff --staged`。不要提交 `bin/`、`obj/`、`node_modules/` 或 secrets。
- 每个 commit 之后代码都应能构建。

---

## 17. Self-test question bank / 自测题库

> **English:** Answer out loud first, like in an interview, then click to check. ⭐ = asked in the knowledge check or a likely interview question.
> **中文：** 先像面试一样大声回答，再点开核对。⭐ = 知识检查中出现过，或面试常见。

### 🗺️ Big picture / 全局

<details>
<summary>⭐ 1. Walk me through what happens when React calls <code>GET /api/app-info</code>. / 讲讲 React 调用 <code>GET /api/app-info</code> 时发生了什么。</summary>

**EN:** Effect → `getAppInfo` → `getJson` → `fetch('/api/app-info')` → Vite proxy (:5173 → :5080) → Kestrel → middleware → routing → DI creates the controller and injects the singleton service → service reads `IOptions` + `TimeProvider` → `AppInfoDto` → `Ok(dto)` → camelCase JSON, 200 → `response.ok` → `response.json()` → `setState` → re-render. See [section 2](#2-request-flow-in-8-verbs--8-个动词记住请求流程).

**中文：** effect → `getAppInfo` → `getJson` → `fetch` → Vite proxy（:5173 → :5080）→ Kestrel → middleware → routing → DI 创建 controller 并注入 singleton service → service 读取 `IOptions` + `TimeProvider` → `AppInfoDto` → `Ok(dto)` → camelCase JSON、200 → `response.ok` → `response.json()` → `setState` → 重新渲染。
</details>

<details>
<summary>2. Why a modular monolith and not microservices? / 为什么用 modular monolith 而不是 microservices？</summary>

**EN:** One process: no network calls between modules, no distributed transactions, simple deploys and debugging. Layers are still enforced by project references. The cost — no independent scaling or deploys — doesn't matter for an MVP and a small team.

**中文：** 一个进程：模块间没有网络调用、没有分布式事务，部署和调试简单。分层仍由项目引用强制。代价（不能单独扩展或部署）对 MVP 和小团队无关紧要。
</details>

<details>
<summary>3. Why must business rules live in the backend? / 为什么业务规则必须放在后端？</summary>

**EN:** The SPA runs in the user's browser; anyone can skip it and call the API directly. Frontend checks are only for a nicer UX.

**中文：** SPA 运行在用户浏览器里，任何人都可以绕过它直接调用 API。前端校验只是为了体验更好。
</details>

### ⚙️ Backend / 后端

<details>
<summary>⭐ 4. What does <code>Program.cs</code> do? What are its two phases? What if <code>app.MapControllers()</code> is deleted? / <code>Program.cs</code> 做什么？两个阶段？删掉 <code>MapControllers</code> 会怎样？</summary>

**EN:** It's the composition root. Phase 1 (build): load config, register services. `builder.Build()` locks the container. Phase 2 (pipeline): middleware and endpoints, then `app.Run()` starts Kestrel. Without `MapControllers` it compiles and starts, but controller routes return **404**.

**中文：** 它是 composition root。阶段 1（build）：加载配置、注册服务。`builder.Build()` 锁定容器。阶段 2（pipeline）：middleware 和 endpoint，然后 `app.Run()` 启动 Kestrel。没有 `MapControllers` 能编译、能启动，但 controller 路由返回 **404**。
</details>

<details>
<summary>⭐ 5. A PM wants <code>" (Weekend)"</code> added to the label on weekends. Controller or service? How do you test it reliably? / 周末加 <code>" (Weekend)"</code>，放哪里？怎么可靠地测试？</summary>

**EN:** The **service** — it's business logic, and it can be unit tested without HTTP. Use the injected `TimeProvider` and pass a frozen clock in tests, with `[Theory]` + `[InlineData]` for Saturday, Sunday, Friday 23:59 and Monday. Ask: **which time zone** defines "weekend"? UTC is not the firm's local time.

**中文：** 放 **service**——它是业务逻辑，不需要 HTTP 就能 unit test。用注入的 `TimeProvider`，测试中传入冻结的时钟，用 `[Theory]` + `[InlineData]` 测周六、周日、周五 23:59、周一。要问：**按哪个时区**算周末？UTC 不是律所的本地时间。
</details>

<details>
<summary>6. Why does the controller depend on <code>IAppInfoService</code>, not <code>AppInfoService</code>? What happened in Ex3? / 为什么依赖接口？Ex3 发生了什么？</summary>

**EN:** Testability, loose coupling, swappable implementations, Dependency Inversion, a clear layer boundary, a smaller blast radius. In Ex3 the controller asked for the concrete class, which wasn't registered → `Unable to resolve service` → 500 at runtime.

**中文：** 可测试、松耦合、可替换实现、依赖倒置、清晰的分层边界、更小的影响范围。Ex3 中 controller 要的是具体类，而它没有注册 → `Unable to resolve service` → 运行时 500。
</details>

<details>
<summary>⭐ 7. Explain Singleton, Scoped and Transient. / 解释三种生命周期。</summary>

**EN:** Singleton: one per app. Scoped: one per HTTP request (e.g. `DbContext`). Transient: new every injection. See [6.2](#62-three-lifetimes--三种生命周期).

**中文：** Singleton：整个应用一个。Scoped：每个 HTTP 请求一个（如 `DbContext`）。Transient：每次注入都新建。
</details>

<details>
<summary>⭐ 8. A colleague adds a Scoped <code>LexFlowDbContext</code> to the Singleton <code>AppInfoService</code>, gets an error, and turns off scope validation. What was the error? Why is that bad? Fix? / 同事关掉 scope 校验，有什么问题？</summary>

**EN:** Error: `Cannot consume scoped service 'LexFlowDbContext' from singleton 'IAppInfoService'.` Turning validation off hides a **captive dependency**: one `DbContext` shared by concurrent requests → not thread-safe, random exceptions, stale or leaked data. Fix: register the service as Scoped, or use `IDbContextFactory<T>` / `IServiceScopeFactory`.

**中文：** 错误：`Cannot consume scoped service 'LexFlowDbContext' from singleton 'IAppInfoService'.` 关掉校验只是掩盖 **captive dependency**：一个 `DbContext` 被并发请求共享 → 线程不安全、随机报错、数据陈旧或泄漏。修复：把 service 注册为 Scoped，或用 `IDbContextFactory<T>` / `IServiceScopeFactory`。
</details>

<details>
<summary>9. Ex2: Why is Singleton right for <code>AppInfoService</code>? When would it stop being right? / 为什么 Singleton 合适？什么时候不再合适？</summary>

**EN:** No changing state, and its dependencies (`IOptions<T>`, `TimeProvider`) are Singletons. It must become Scoped once it depends on anything Scoped, like a `DbContext`.

**中文：** 没有可变状态，依赖（`IOptions<T>`、`TimeProvider`）也是 Singleton。一旦依赖 Scoped 的东西（如 `DbContext`）就必须改为 Scoped。
</details>

<details>
<summary>10. Does startup DI validation catch a controller asking for an unregistered service? / 启动时的 DI 校验能发现 controller 依赖没注册吗？</summary>

**EN:** No. Controllers aren't registered as services, so their constructors aren't checked. It fails as a 500 on the first request, in every environment.

**中文：** 不能。controller 没有注册为服务，构造函数不会被检查。会在第一次请求时以 500 失败，任何环境都一样。
</details>

<details>
<summary>⭐ 11. What is the configuration priority order? / 配置优先级是什么？</summary>

**EN:** `appsettings.json` → `appsettings.{Environment}.json` → user secrets (Development) → environment variables (`__`) → command-line args. Later wins.

**中文：** `appsettings.json` → `appsettings.{Environment}.json` → user secrets（Development）→ 环境变量（`__`）→ 命令行参数。后面的覆盖前面的。
</details>

<details>
<summary>12. Ex5: What happens with <code>ApplicationName = ""</code>, with and without <code>ValidateOnStart</code>? / Ex5：有/无 <code>ValidateOnStart</code> 的区别？</summary>

**EN:** With it: the app refuses to start — `The ApplicationName field is required.` Without it: the app starts, and the error appears only when the endpoint is called → a 500 for a user. Fail fast = find bad config at deploy time.

**中文：** 有：应用拒绝启动——`The ApplicationName field is required.`。没有：应用能启动，直到调用 endpoint 才报错 → 用户看到 500。Fail fast = 在部署时就发现错误配置。
</details>

<details>
<summary>13. How do you read a value from <code>IOptions&lt;T&gt;</code>? Is <code>.Value</code> unboxing? / 如何读取？<code>.Value</code> 是 unboxing 吗？</summary>

**EN:** `options.Value.Property`. Not unboxing — `.Value` is a normal property returning a class reference; `T` must be a class.

**中文：** `options.Value.属性`。不是 unboxing——`.Value` 是返回 class 引用的普通属性；`T` 必须是 class。
</details>

<details>
<summary>⭐ 14. Staging shows <code>environmentLabel = "Default"</code>. Why? Two fixes? / staging 显示 "Default"，为什么？两种修复？</summary>

**EN:** `launchSettings.json` is local only. With no `ASPNETCORE_ENVIRONMENT`, the server runs as **Production**, so only `appsettings.json` ("Default") applies. Fix ① env var `AppInfo__EnvironmentLabel=Staging`; ② `appsettings.Staging.json` + `ASPNETCORE_ENVIRONMENT=Staging`.

**中文：** `launchSettings.json` 只在本地生效。没有 `ASPNETCORE_ENVIRONMENT` 时服务器以 **Production** 运行，只剩 `appsettings.json`（"Default"）。修复 ① 环境变量 `AppInfo__EnvironmentLabel=Staging`；② `appsettings.Staging.json` + `ASPNETCORE_ENVIRONMENT=Staging`。
</details>

<details>
<summary>⭐ 15. Why inject <code>TimeProvider</code> instead of using <code>DateTime.UtcNow</code>? Does <code>DateTimeOffset.UtcNow</code> fix it? / 为什么注入 <code>TimeProvider</code>？换成 <code>DateTimeOffset.UtcNow</code> 行吗？</summary>

**EN:** `UtcNow` is a hidden static dependency — different every run, so tests are non-deterministic (flaky) and can't cover "weekend" or "overdue" cases. `DateTimeOffset.UtcNow` has the same problem; only the return type differs. Inject `TimeProvider`: real clock in production, frozen clock in tests.

**中文：** `UtcNow` 是隐藏的 static 依赖——每次结果不同，测试不确定（flaky），也无法覆盖"周末""逾期"等情况。`DateTimeOffset.UtcNow` 问题一样，只是返回类型不同。注入 `TimeProvider`：生产用真实时钟，测试用冻结时钟。
</details>

### 🔤 C# syntax / C# 语法

<details>
<summary>16. What is <code>sealed</code> and why use it by default? / <code>sealed</code> 是什么，为什么默认用？</summary>

**EN:** No inheritance. Shows intent, prevents behaviour changes via override, small JIT speed-up, recommended by CA1852.

**中文：** 禁止继承。表达意图、防止通过 override 改变行为、少量 JIT 性能收益、CA1852 推荐。
</details>

<details>
<summary>17. <code>record</code> vs <code>class</code>? When <code>readonly record struct</code>? Why aren't EF entities records? / 区别？何时用？为什么 entity 不用 record？</summary>

**EN:** Record: value equality, immutable, `with`, nice `ToString` → DTOs. Class: reference equality → services, entities. `readonly record struct`: tiny values created in large numbers (IDs, coordinates). Entities: equality is the `Id`, and EF Core must track and change the same instance.

**中文：** record：值相等、不可变、`with`、好用的 `ToString` → DTO。class：引用相等 → service、entity。`readonly record struct`：大量创建的小值（ID、坐标）。entity：相等由 `Id` 决定，EF Core 要追踪并修改同一个实例。
</details>

<details>
<summary>18. What is boxing and how do you avoid it? / 什么是 boxing，怎么避免？</summary>

**EN:** Converting a value type to `object`/an interface → heap allocation + copy. Avoid with generics (`List<int>`, not `ArrayList`).

**中文：** 把值类型转成 `object`/interface → heap 分配 + 复制。用泛型避免（`List<int>` 而不是 `ArrayList`）。
</details>

### ⚛️ Frontend / 前端

<details>
<summary>⭐ 19. In DevTools, is the request URL on :5173 or :5080? Why? / 请求 URL 是 :5173 还是 :5080？</summary>

**EN:** :5173. The URL is relative, so the browser calls the page's origin; Vite forwards `/api` to :5080 behind the scenes. Same origin → no CORS locally.

**中文：** :5173。URL 是相对的，浏览器请求页面自己的源；Vite 在后台把 `/api` 转发到 :5080。同源 → 本地不需要 CORS。
</details>

<details>
<summary>20. What does <code>Promise&lt;AppInfo&gt;</code> mean? Does <code>as T</code> check the data? / 是什么意思？<code>as T</code> 会检查数据吗？</summary>

**EN:** A generic: a promise that resolves to an `AppInfo` (C#: `Task<AppInfoDto>`). `as T` checks nothing at runtime — TS types are erased. Zod in Ch5.

**中文：** 泛型：resolve 后得到 `AppInfo` 的 Promise（C#：`Task<AppInfoDto>`）。`as T` 运行时什么都不检查——TS 类型被擦除。第 5 章用 Zod。
</details>

<details>
<summary>⭐ 21. What is <code>getJson</code> for? Does <code>fetch</code> reject on 500? / <code>getJson</code> 的作用？<code>fetch</code> 遇到 500 会 reject 吗？</summary>

**EN:** No — `fetch` only rejects on network failure. `getJson` is the one shared place that checks `response.ok`, throws `ApiError`, and parses JSON (DRY).

**中文：** 不会——`fetch` 只在网络失败时 reject。`getJson` 是唯一的共享位置：检查 `response.ok`、抛出 `ApiError`、解析 JSON（DRY）。
</details>

<details>
<summary>22. What is DRY, and when should you NOT merge similar code? / 什么是 DRY？什么时候不该合并相似代码？</summary>

**EN:** One source of truth per piece of knowledge. Don't merge code that only looks the same but changes for different reasons. Rule of Three.

**中文：** 每份知识只有一个权威来源。看起来一样但改变原因不同的代码不要合并。Rule of Three。
</details>

<details>
<summary>⭐ 23. What is <code>signal</code>? Why check <code>controller.signal.aborted</code> in <code>catch</code>? / <code>signal</code> 是什么？为什么在 <code>catch</code> 里判断 aborted？</summary>

**EN:** An `AbortSignal` that cancels a running request (C#: `CancellationToken`). Aborting makes `fetch` reject with `AbortError`, so `catch` runs. The guard ignores cancels you made yourself; without it StrictMode flashes a fake error.

**中文：** 用来取消进行中请求的 `AbortSignal`（C#：`CancellationToken`）。abort 让 `fetch` 以 `AbortError` reject，于是进入 `catch`。这个判断忽略你自己发起的取消；没有它，StrictMode 下会闪一个假错误。
</details>

### 🧪 Testing & ops / 测试与运维

<details>
<summary>⭐ 24. Unit test vs integration test — use the project's tests. Why doesn't the unit test need a web server? / 结合项目解释区别。</summary>

**EN:** `AppInfoServiceTests` creates the service with `new` and fake dependencies → checks logic, fast. `AppInfoEndpointTests` runs the real `Program.cs` on an in-memory TestServer → checks wiring (DI, routing, JSON). The service has no HTTP code, so no server is needed.

**中文：** `AppInfoServiceTests` 用 `new` 和假依赖创建 service → 验证逻辑，快。`AppInfoEndpointTests` 在内存 TestServer 上运行真实 `Program.cs` → 验证 wiring（DI、路由、JSON）。service 没有 HTTP 代码，所以不需要 server。
</details>

<details>
<summary>⭐ 25. Staging: health is 200 but <code>/api/app-info</code> is 500. How do you investigate? / 排查步骤？</summary>

**EN:** Logs and stack trace first. Health works → the app started → not a `ValidateOnStart` config error. Top suspect: a DI registration (`Unable to resolve service`). Then an exception inside the service. `curl` the API directly to split API vs proxy/frontend. See [section 15](#15-troubleshooting-a-500-on-staging--排查-staging-上的-500).

**中文：** 先看日志和 stack trace。health 正常 → 应用已启动 → 不是 `ValidateOnStart` 配置错误。首要嫌疑：DI 注册（`Unable to resolve service`）。其次是 service 内部异常。直接 `curl` API，区分 API 与 proxy/前端问题。
</details>

<details>
<summary>26. How do you manage secrets across environments? / 如何跨环境管理 secrets？</summary>

**EN:** Never in `appsettings.json` or Git. Local: user secrets. Cloud: environment variables or a secrets manager (AWS Secrets Manager, Ch9).

**中文：** 绝不放进 `appsettings.json` 或 Git。本地：user secrets。云端：环境变量或 secrets manager（AWS Secrets Manager，第 9 章）。
</details>

---

## 18. Top pitfalls / 常见陷阱

| # | Pitfall (English) | 陷阱（中文） |
|---|---|---|
| 1 | Injecting a concrete class instead of the registered interface → compiles, then 500 | 注入具体类而不是已注册的接口 → 能编译，运行时 500 |
| 2 | `DateTime.UtcNow` inside logic → flaky tests | 在逻辑中用 `DateTime.UtcNow` → 测试不稳定 |
| 3 | Singleton holding a Scoped dependency → hidden in Production | Singleton 持有 Scoped 依赖 → 在 Production 中被隐藏 |
| 4 | Assuming `fetch` rejects on 404/500 → check `response.ok` | 以为 `fetch` 遇到 404/500 会 reject → 要检查 `response.ok` |
| 5 | Forgetting `launchSettings.json` is local only → deployed = `Production` | 忘了 `launchSettings.json` 只在本地生效 → 部署后是 `Production` |
| 6 | Empty `try { } catch { throw; }` in controllers | controller 中空的 `try { } catch { throw; }` |
| 7 | Deleting the abort guard → fake error flash | 删掉 abort 判断 → 闪现假错误 |
| 8 | Writing a statement at class level (CS1519) | 在 class 层级写语句（CS1519） |
| 9 | `options.Value.ToString()` → prints the type name | `options.Value.ToString()` → 打印类型名 |
| 10 | Mutable `record struct` → use `readonly record struct` | 可变的 `record struct` → 用 `readonly record struct` |

---

## 19. Official docs / 官方文档

- Dependency injection: https://learn.microsoft.com/aspnet/core/fundamentals/dependency-injection
- Configuration: https://learn.microsoft.com/aspnet/core/fundamentals/configuration/
- Options pattern: https://learn.microsoft.com/aspnet/core/fundamentals/configuration/options
- Environments: https://learn.microsoft.com/aspnet/core/fundamentals/environments
- Middleware: https://learn.microsoft.com/aspnet/core/fundamentals/middleware/
- Controller-based web APIs: https://learn.microsoft.com/aspnet/core/web-api/
- Integration tests: https://learn.microsoft.com/aspnet/core/test/integration-tests
- TimeProvider: https://learn.microsoft.com/dotnet/standard/datetime/timeprovider-overview
- Records: https://learn.microsoft.com/dotnet/csharp/fundamentals/types/records
- Boxing and unboxing: https://learn.microsoft.com/dotnet/csharp/programming-guide/types/boxing-and-unboxing
- TypeScript generics: https://www.typescriptlang.org/docs/handbook/2/generics.html
- Using fetch: https://developer.mozilla.org/docs/Web/API/Fetch_API/Using_Fetch
- AbortController: https://developer.mozilla.org/docs/Web/API/AbortController
- Vite server.proxy: https://vite.dev/config/server-options#server-proxy
- React effects and cleanup: https://react.dev/learn/synchronizing-with-effects
