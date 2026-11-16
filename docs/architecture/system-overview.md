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
| `LexFlow.Api` | HTTP endpoints, request/response contracts, DI wiring, middleware | Implemented (health) |
| `LexFlow.Application` | Use-case services, interfaces, DTOs, options | Implemented (`AppInfoService`) |
| `LexFlow.Domain` | Entities (Matter, MatterTask, Deadline, ActivityEvent), business rules | Planned — Ch2/Ch6 |
| `LexFlow.Infrastructure` | EF Core DbContext, migrations, persistence | Planned — Ch2 |
| `LexFlow.Tests` | xUnit unit and integration tests | Implemented (health test, `AppInfoService` test) |

**中文**

规则：依赖方向**指向内层**，即指向 `Domain`。`Domain` 不引用任何项目。`Application` 定义 interface，`Infrastructure` 实现它们。`Api` 是 composition root，在 `Program.cs` 中把所有部分组装起来。

| 项目 | 职责 | 状态 |
|---|---|---|
| `LexFlow.Api` | HTTP endpoints、请求/响应契约、DI 组装、middleware | 已实现（health） |
| `LexFlow.Application` | 用例 service、interface、DTO、options | 已实现（`AppInfoService`） |
| `LexFlow.Domain` | 实体（Matter、MatterTask、Deadline、ActivityEvent）、业务规则 | 计划中——Ch2/Ch6 |
| `LexFlow.Infrastructure` | EF Core DbContext、migrations、持久化 | 计划中——Ch2 |
| `LexFlow.Tests` | xUnit unit test 和 integration test | 已实现（health test、`AppInfoService` test） |

---

## 3. Endpoints / 接口

| Method | Path | Owner / 负责人 | Status (English) | 状态（中文） |
|---|---|---|---|---|
| GET | `/api/health` | AI | Implemented, Tested | 已实现、已测试 |
| GET | `/api/app-info` | Developer (Ch1 exercise) / 开发者（Ch1 练习） | Not Implemented (service done; DI registration and controller pending) | 未实现（service 已完成；DI 注册和 controller 待完成） |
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

## 5. Request flow (in your own words) / Request flow（用你自己的话）

<!--
TODO(DEVELOPER): Developer Task 6.

English: Describe, step by step, what happens when the System Status page loads and calls
GET /api/app-info — from the browser, through Vite, into ASP.NET Core, through the controller
and service, and back. Include: which process handles each step, where DI creates objects,
where configuration values come from, and how C# objects become JSON.
In Chapter 2, add the database step.

中文：一步一步描述 System Status 页面加载并调用 GET /api/app-info 时发生了什么——从浏览器、
经过 Vite、进入 ASP.NET Core、经过 controller 和 service，再返回。包括：每一步由哪个进程处理、
DI 在哪里创建对象、配置值从哪里来、C# 对象如何变成 JSON。Chapter 2 中补充数据库这一步。
-->

_To be written by the developer. / 由开发者编写。_
