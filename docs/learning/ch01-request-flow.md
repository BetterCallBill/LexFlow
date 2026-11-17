# Chapter 1 — Request Flow Study Notes / 请求流程学习笔记

> **English:** Study notes for `GET /api/app-info`: the developer's own write-up (Task 6), an easy-to-remember version, and a diagram. The architecture reference is section 5 of [system-overview.md](../architecture/system-overview.md).
> **中文：** `GET /api/app-info` 的学习笔记：开发者自己写的说明（Task 6）、好记版和一张图。架构参考见 [system-overview.md](../architecture/system-overview.md) 第 5 节。
>
> **Status / 状态:** **Implemented** and **Tested** (`AppInfoEndpointTests`; manual check through the Vite proxy). Chapter 2 adds the database step. / 已实现并已测试（`AppInfoEndpointTests`；经 Vite proxy 手动验证）。Chapter 2 会补充数据库这一步。

---

## 1. Developer's write-up (reviewed) / 开发者的说明（已评审）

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

## 2. Easy-to-remember version / 好记版

**English**

Think of it as **ordering takeaway**. Eight verbs:

> **Order → Forward → Enter → Route → Hire → Cook → Pack → Serve**

| # | Step | What really happens |
|---|---|---|
| 0 | 🌅 **Open** (startup, once) | `Program.cs` writes the staff list (DI registrations), checks the recipe book (`ValidateOnStart`), Kestrel opens the door on :5080 |
| 1 | 🧑 **Order** | `AppInfoCard` shows "Loading…", then `useEffect` → `getAppInfo()` → `getJson()` → `fetch('/api/app-info')` |
| 2 | 🛎️ **Forward** | Vite (:5173) sees `/api` and forwards it to the API (:5080) |
| 3 | 🏰 **Enter** | Kestrel receives it; the middleware pipeline runs |
| 4 | 🚦 **Route** | Routing matches `GET api/app-info` → `AppInfoController.Get()` |
| 5 | 🏢 **Hire** | DI creates a new controller (per request) and injects the singleton `AppInfoService` |
| 6 | 👨‍🍳 **Cook** | The service reads `IOptions` (config) + `TimeProvider` (clock) → `AppInfoDto` |
| 7 | 📦 **Pack** | `Ok(dto)` → System.Text.Json → camelCase JSON → HTTP 200 → back through Vite |
| 8 | 🍽️ **Serve** | `getJson` checks `response.ok`, `response.json()` parses it → `setState` → React re-renders |

**One-sentence interview answer:** "The component's effect calls `fetch` on a relative URL; the Vite proxy forwards it to Kestrel; routing picks the controller; DI injects the service; the service builds a DTO from configuration and the clock; ASP.NET Core serialises it to camelCase JSON; and React parses it, sets state and re-renders."

**中文**

把它想成**点外卖**。记住八个动词：

> **点单 → 转交 → 进门 → 分桌 → 派人 → 做菜 → 打包 → 上桌**

| # | 步骤 | 实际发生了什么 |
|---|---|---|
| 0 | 🌅 **开门**（启动时，一次） | `Program.cs` 写好员工名单（DI 注册），检查菜谱（`ValidateOnStart`），Kestrel 在 :5080 开门 |
| 1 | 🧑 **点单** | `AppInfoCard` 先显示 "Loading…"，然后 `useEffect` → `getAppInfo()` → `getJson()` → `fetch('/api/app-info')` |
| 2 | 🛎️ **转交** | Vite（:5173）看到 `/api`，转发给 API（:5080） |
| 3 | 🏰 **进门** | Kestrel 接收请求，经过 middleware pipeline |
| 4 | 🚦 **分桌** | Routing 把 `GET api/app-info` 匹配到 `AppInfoController.Get()` |
| 5 | 🏢 **派人** | DI 新建一个 controller（每个请求一个），注入 singleton 的 `AppInfoService` |
| 6 | 👨‍🍳 **做菜** | service 读取 `IOptions`（配置）+ `TimeProvider`（时钟）→ `AppInfoDto` |
| 7 | 📦 **打包** | `Ok(dto)` → System.Text.Json → camelCase JSON → HTTP 200 → 经 Vite 返回 |
| 8 | 🍽️ **上桌** | `getJson` 检查 `response.ok`，`response.json()` 解析 → `setState` → React 重新渲染 |

**面试一句话版本：** 组件的 effect 用相对 URL 调用 `fetch`；Vite proxy 转发给 Kestrel；routing 选中 controller；DI 注入 service；service 用配置和时钟组装 DTO；ASP.NET Core 把它序列化成 camelCase JSON；React 解析数据、设置 state 并重新渲染。

---

## 3. The LexFlow Diner 🍜 / LexFlow 小餐馆

**English:** Who is who in the restaurant. An interactive version is at https://claude.ai/artifact/MU1uzwgZHjv83xhz9WtDss (private). **中文：** 餐馆里谁是谁。交互版见上面的链接（私有）。

| Code / 代码 | Role / 角色 | Why / 为什么 |
|---|---|---|
| `AppInfoCard` | 🧑 Hungry customer / 饿着肚子的顾客 | Orders, waits ("Loading…"), then eats / 点单、等待（"Loading…"）、开吃 |
| `getJson` + `fetch` | 📝 Order slip / 点菜单 | Carries the order and checks the food isn't burnt (`response.ok`) / 带着订单，并检查菜没烧糊（`response.ok`） |
| `AbortController` | 🙅 "Cancel my order!" / "我不要了！" | The customer leaves before the food arrives / 菜还没到，顾客就走了 |
| Vite proxy | 🛎️ Doorman / 门童 | Doesn't cook — walks `/api` orders next door / 不做饭，只把 `/api` 订单送到隔壁 |
| Kestrel + middleware | 🏰 Front door + security / 大门 + 保安 | Every order passes through, in order / 每个订单都按顺序经过 |
| Routing | 🚦 Host / 领位员 | Sends the order to the right table / 把订单送到正确的桌子 |
| DI container | 🏢 Staffing agency / 人力中介 | New waiter per order; one chef for life (singleton) / 每单一个新服务员；厨师终身只有一位（singleton） |
| `AppInfoController` | 🤵 Waiter / 服务员 | Takes orders, **never cooks** (thin controller) / 只接单，**从不下厨**（thin controller） |
| `AppInfoService` | 👨‍🍳 Chef / 厨师 | The real work (business logic) / 真正干活的人（业务逻辑） |
| `IOptions` + appsettings | 📖 Recipe book + sticky notes / 菜谱 + 便利贴 | Sticky notes (env vars, CLI) beat the printed recipe / 便利贴（环境变量、命令行）优先于印刷菜谱 |
| `TimeProvider` | ⏰ Kitchen clock / 厨房时钟 | Tests use a frozen clock 🧊 / 测试时用一个冻住的钟 🧊 |
| System.Text.Json | 📦 Takeaway box / 外卖盒 | Labels in camelCase / 标签用 camelCase |

```mermaid
sequenceDiagram
    autonumber
    actor C as 🧑 AppInfoCard<br/>hungry customer
    participant V as 🛎️ Vite :5173<br/>doorman
    participant K as 🏰 Kestrel :5080<br/>door + middleware
    participant R as 🚦 Routing<br/>host
    participant DI as 🏢 DI container<br/>staffing agency
    participant W as 🤵 AppInfoController<br/>waiter
    participant CH as 👨‍🍳 AppInfoService<br/>chef
    participant B as 📖 IOptions + ⏰ TimeProvider<br/>recipe book + clock

    Note over K,B: 🌅 Startup, once: Program.cs writes the staff list,<br/>ValidateOnStart checks the recipe book, Kestrel opens the door
    Note over C: First render: "Loading…" 🍽️ (tummy rumbling)
    C->>V: GET /api/app-info<br/>useEffect → getAppInfo → getJson → fetch
    Note right of V: "Not my kitchen!<br/>/api orders go next door" 🙅
    V->>K: forward to localhost:5080
    K->>R: through the middleware pipeline
    R->>DI: GET api/app-info → AppInfoController.Get
    DI->>W: a brand-new waiter for this order 🆕<br/>+ inject the chef
    Note right of DI: The chef is a Singleton:<br/>hired once, cooks forever 💪
    W->>CH: GetAppInfo() — "one app info, please!"
    CH->>B: options.Value + GetUtcNow()
    B-->>CH: "LexFlow", "0.1.0", "Local Development", ⏰ now
    CH-->>W: AppInfoDto 🍱
    W-->>K: Ok(dto) → 200 + JSON with camelCase labels 🏷️
    K-->>V: HTTP 200 application/json
    V-->>C: here's your takeaway 📦
    Note over C: response.ok? ✅ → response.json() unboxes 📦→🍱<br/>setState(success) → re-render → 😋 values on the page
```

> **English:** GitHub renders Mermaid diagrams. In VS Code, install the "Markdown Preview Mermaid Support" extension to see it in the Markdown preview.
> **中文：** GitHub 会渲染 Mermaid 图。在 VS Code 中，安装 "Markdown Preview Mermaid Support" 扩展即可在 Markdown 预览中看到。
