# System Overview / 系统概览

> **English:** Simple English first, then Chinese. Diagrams are shown once.
> **中文：** 先英文，后中文。图只出现一次。
>
> **Status labels / 状态标签:** **Implemented** (已实现) · **Tested** (已测试) · **Planned** (计划中，后续章节) · **Not Implemented** (未实现)

---

## 1. Architecture at a glance / 架构总览

```mermaid
flowchart LR
    subgraph Browser
        SPA["React SPA<br/>(Vite, TypeScript)"]
    end

    subgraph Dev["Local development"]
        Proxy["Vite dev server<br/>:5173<br/>proxy /api → :5080"]
    end

    subgraph API["ASP.NET Core API :5080 (one process)"]
        MW["Middleware pipeline<br/>(routing, OpenAPI, …)"]
        C["Controllers<br/>LexFlow.Api"]
        S["Services<br/>LexFlow.Application"]
        D["Entities<br/>LexFlow.Domain"]
        I["EF Core DbContext<br/>LexFlow.Infrastructure"]
    end

    DB[("SQL Server<br/>(Planned — Ch2)")]

    SPA -- "fetch('/api/...')" --> Proxy
    Proxy -- "HTTP" --> MW
    MW --> C
    C -- "calls interface" --> S
    S --> D
    S -. "via interface (Ch2+)" .-> I
    I -. "SQL" .-> DB
```

**English**

LexFlow is a **modular monolith**: one deployable ASP.NET Core API, split inside into layered projects, plus a React single-page application (SPA). The browser calls `/api/...`; in development the Vite dev server forwards those calls to the API. Inside the API, a request passes through the middleware pipeline to a controller, which calls a service. From Chapter 2, services reach the database through EF Core.

**中文**

LexFlow 是一个 **modular monolith**：一个可部署的 ASP.NET Core API（内部分为多个分层项目），加上一个 React 单页应用（SPA）。浏览器调用 `/api/...`；开发环境中由 Vite dev server 把这些请求转发给 API。在 API 内部，请求经过 middleware pipeline 到达 controller，controller 再调用 service。从 Chapter 2 开始，service 通过 EF Core 访问数据库。

---

## 2. Project dependency direction / 项目依赖方向

```mermaid
flowchart TD
    Api["LexFlow.Api<br/>HTTP: controllers, contracts, Program.cs"]
    App["LexFlow.Application<br/>use cases: services, interfaces, DTOs, options"]
    Dom["LexFlow.Domain<br/>entities & business rules (no dependencies)"]
    Inf["LexFlow.Infrastructure<br/>EF Core, external systems"]
    Tests["LexFlow.Tests"]

    Api --> App
    Api --> Inf
    Inf --> App
    Inf --> Dom
    App --> Dom
    Tests --> Api
    Tests --> App
```

**English**

Rule: dependencies point **inward**, toward `Domain`. `Domain` references nothing. `Application` defines interfaces; `Infrastructure` implements them. `Api` is the composition root that wires everything together in `Program.cs`.

| Project | Responsibility | Status |
|---|---|---|
| `LexFlow.Api` | HTTP endpoints, request/response contracts, DI wiring, middleware | Implemented (health, app-info) |
| `LexFlow.Application` | Use-case services, interfaces, DTOs, options | Implemented (`AppInfoService`) |
| `LexFlow.Domain` | Entities (Matter, MatterTask, Deadline, ActivityEvent), business rules | Planned — Ch2/Ch6 |
| `LexFlow.Infrastructure` | EF Core DbContext, migrations, persistence | Planned — Ch2 |
| `LexFlow.Tests` | xUnit unit and integration tests | Implemented (health test, `AppInfoService` test, app-info endpoint test) |

**中文**

规则：依赖方向**指向内层**，即指向 `Domain`。`Domain` 不引用任何项目。`Application` 定义 interface，`Infrastructure` 实现它们。`Api` 是 composition root，在 `Program.cs` 中把所有部分组装起来。

| 项目 | 职责 | 状态 |
|---|---|---|
| `LexFlow.Api` | HTTP endpoints、请求/响应契约、DI 组装、middleware | 已实现（health、app-info） |
| `LexFlow.Application` | 用例 service、interface、DTO、options | 已实现（`AppInfoService`） |
| `LexFlow.Domain` | 实体（Matter、MatterTask、Deadline、ActivityEvent）、业务规则 | 计划中——Ch2/Ch6 |
| `LexFlow.Infrastructure` | EF Core DbContext、migrations、持久化 | 计划中——Ch2 |
| `LexFlow.Tests` | xUnit unit test 和 integration test | 已实现（health test、`AppInfoService` test、app-info endpoint test） |

---

## 3. Endpoints / 接口

| Method | Path | Owner / 负责人 | Status (English) | 状态（中文） |
|---|---|---|---|---|
| GET | `/api/health` | AI | Implemented, Tested | 已实现、已测试 |
| GET | `/api/app-info` | Developer (Ch1 exercise) / 开发者（Ch1 练习） | Implemented, Tested | 已实现、已测试 |
| GET | `/openapi/v1.json` | Framework / 框架 | Implemented (Development only) | 已实现（仅 Development） |
| GET | `/scalar` | Framework / 框架 | Implemented (Development only) | 已实现（仅 Development） |

---

## 4. Local vs deployed / 本地与部署环境对比

**English**

| Concern | Local (now) | AWS (Planned — Ch9) |
|---|---|---|
| Frontend hosting | Vite dev server :5173 | Amplify Hosting |
| API hosting | Kestrel :5080 | Elastic Beanstalk |
| Cross-origin calls | Avoided by the Vite proxy (same origin) | CORS limited to the Amplify domain |
| HTTPS | Not used locally | Ended at the load balancer |
| Database | — | Amazon RDS for SQL Server (private subnet) |
| Config | `appsettings.Development.json` | Environment variables / secrets |

**中文**

| 关注点 | 本地（当前） | AWS（计划中——Ch9） |
|---|---|---|
| 前端托管 | Vite dev server :5173 | Amplify Hosting |
| API 托管 | Kestrel :5080 | Elastic Beanstalk |
| 跨域调用 | 通过 Vite proxy 避免（同源） | CORS 仅允许 Amplify 域名 |
| HTTPS | 本地不使用 | 在 load balancer 终止 |
| 数据库 | — | Amazon RDS for SQL Server（私有子网） |
| 配置 | `appsettings.Development.json` | 环境变量 / secrets |

---

## 5. Request flow: `GET /api/app-info` / 请求流程

> **Status / 状态:** **Implemented** and **Tested** (`AppInfoEndpointTests`; manual check through the Vite proxy). Chapter 2 adds the database step. / 已实现并已测试（`AppInfoEndpointTests`；经 Vite proxy 手动验证）。Chapter 2 会补充数据库这一步。

### 5.1 Developer's write-up (reviewed) / 开发者的说明（已评审）

**English**

_Written by the developer, corrected and completed after review._

**At startup (once)**

1. When the app starts, `Program.cs` runs its build phase on the .NET backend. We register our controllers with `builder.Services.AddControllers();` and our service with `builder.Services.AddSingleton<IAppInfoService, AppInfoService>();`. We also bind `AppInfoOptions` from configuration. These lines run only once, at startup. They only tell the DI container **how** to create objects — nothing is created yet.
2. `app.Run()` starts Kestrel, which listens on http://localhost:5080. `ValidateOnStart` checks the `AppInfo` settings at this point. Separately, `npm run dev` starts the Vite dev server on http://localhost:5173.

**On each request**

3. When the user opens the browser, Vite serves `index.html`, which loads `main.tsx`, which renders `App.tsx`. `App` contains `SystemStatusPage`, which contains `AppInfoCard`. The first render shows "Loading…".
4. After that render, `useEffect` runs and calls `getAppInfo()`, which goes through our HTTP GET wrapper, `getJson()`. `getJson()` uses `fetch` with the relative path `/api/app-info`.
5. Because the path is relative, the browser sends the request to the page's own origin: the Vite dev server on port 5173. In the Vite config we can see the proxy rule: anything under `/api` is forwarded to the backend on http://localhost:5080.
6. Kestrel receives the request. It goes through the middleware pipeline, and routing matches `GET` + `[Route("api/app-info")]` to `AppInfoController.Get()`.
7. DI creates a new `AppInfoController` for this request and injects `IAppInfoService`. Because the service is a singleton, the `AppInfoService` instance is created only once (the first time it is needed) and reused for every later request.
8. `Get()` calls `appInfoService.GetAppInfo()`. The service reads `ApplicationName`, `Version` and `EnvironmentLabel` from `IOptions<AppInfoOptions>` (from `appsettings.json`, overridden by `appsettings.Development.json`, environment variables or command-line arguments), gets the current time from `TimeProvider`, and returns an `AppInfoDto`.
9. `Get()` returns `Ok(dto)`, which is an `OkObjectResult`. ASP.NET Core uses System.Text.Json to serialise the DTO into JSON text with camelCase names (`ApplicationName` → `applicationName`) and sends back HTTP 200. The response travels back through Vite to the browser.
10. `getJson()` gets the response, checks `response.ok`, and parses the JSON text into a JavaScript object with `response.json()`.
11. Back in the `AppInfoCard` component, it receives the data and sets the state to `success`. Once the state changes, React re-renders the component and shows the values on the page, with the server time converted to local time.

**中文**

_由开发者编写，评审后修正并补全。_

**启动时（只执行一次）**

1. 应用启动时，.NET 后端的 `Program.cs` 执行 build phase。我们用 `builder.Services.AddControllers();` 注册 controllers，用 `builder.Services.AddSingleton<IAppInfoService, AppInfoService>();` 注册 service，并从配置中绑定 `AppInfoOptions`。这些代码只在启动时执行一次。它们只是告诉 DI 容器**如何**创建对象——此时还没有创建任何对象。
2. `app.Run()` 启动 Kestrel，监听 http://localhost:5080。`ValidateOnStart` 在这时检查 `AppInfo` 配置。另外，`npm run dev` 会单独启动 Vite dev server，地址是 http://localhost:5173。

**每个请求**

3. 用户打开浏览器时，Vite 返回 `index.html`，它加载 `main.tsx`，`main.tsx` 再渲染 `App.tsx`。`App` 包含 `SystemStatusPage`，`SystemStatusPage` 包含 `AppInfoCard`。第一次渲染显示 "Loading…"。
4. 渲染完成后，`useEffect` 运行并调用 `getAppInfo()`，它经过我们的 HTTP GET 封装 `getJson()`。`getJson()` 用 `fetch` 请求相对路径 `/api/app-info`。
5. 因为是相对路径，浏览器会把请求发到页面自己的源：5173 端口上的 Vite dev server。从 Vite 配置可以看到 proxy 规则：所有 `/api` 开头的请求都转发到后端 http://localhost:5080。
6. Kestrel 接收请求，请求经过 middleware pipeline，routing 把 `GET` + `[Route("api/app-info")]` 匹配到 `AppInfoController.Get()`。
7. DI 为这个请求新建一个 `AppInfoController`，并注入 `IAppInfoService`。因为 service 是 singleton，`AppInfoService` 实例只在第一次需要时创建一次，之后的所有请求都复用它。
8. `Get()` 调用 `appInfoService.GetAppInfo()`。service 从 `IOptions<AppInfoOptions>` 读取 `ApplicationName`、`Version` 和 `EnvironmentLabel`（来自 `appsettings.json`，可被 `appsettings.Development.json`、环境变量或命令行参数覆盖），从 `TimeProvider` 获取当前时间，然后返回一个 `AppInfoDto`。
9. `Get()` 返回 `Ok(dto)`，也就是一个 `OkObjectResult`。ASP.NET Core 用 System.Text.Json 把 DTO 序列化成 camelCase 命名的 JSON 文本（`ApplicationName` → `applicationName`），并返回 HTTP 200。响应经过 Vite 回到浏览器。
10. `getJson()` 收到响应，检查 `response.ok`，然后用 `response.json()` 把 JSON 文本解析成 JavaScript 对象。
11. 回到 `AppInfoCard` 组件，它收到数据并把 state 设为 `success`。state 改变后，React 重新渲染组件，把这些值显示在页面上，服务器时间会转换成本地时间。

---

### 5.2 Study notes / 学习笔记

**English:** The easy-to-remember version (8 verbs), the one-sentence interview answer and the "LexFlow Diner" diagram are in [docs/learning/ch01.md#request-flow](../learning/ch01.md#request-flow).

**中文：** 好记版（8 个动词）、面试一句话版本和"LexFlow 小餐馆"图在 [docs/learning/ch01.md#request-flow](../learning/ch01.md#request-flow)。
