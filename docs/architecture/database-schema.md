# Database Schema / 数据库结构

> **English:** Simple English first, then Chinese. Tables and diagrams are shown once.
> **中文：** 先英文，后中文。表格和图只出现一次。
>
> **Status labels / 状态标签:** **Implemented** (已实现) · **Tested** (已测试) · **Planned** (计划中) · **Not Implemented** (未实现)
>
> **Current status / 当前状态 (2026-11-18):** Entity classes, column shapes and seed data are **Implemented** (AI scaffold). Relationships, foreign keys, the unique constraint and indexes are **Planned** — Chapter 2 Exercises 1–3. No migration exists yet (Exercise 4). Sections marked _(Developer)_ are filled in after those exercises.
> 实体类、列定义和种子数据 **已实现**（AI 脚手架）。关系、外键、唯一约束和索引 **计划中**——Chapter 2 Exercise 1–3。尚无 migration（Exercise 4）。标记 _(Developer)_ 的部分在练习完成后填写。

---

## 1. Entity-relationship diagram / ER 图

```mermaid
erDiagram
    Matters ||--o{ MatterTasks : "has (Planned — Ex1)"
    Matters ||--o{ Deadlines : "has (Planned — Ex1)"
    Matters ||--o{ ActivityEvents : "has (Planned — Ex1)"

    Matters {
        int Id PK
        varchar32 Reference "unique (Planned — Ex2)"
        nvarchar200 Title
        nvarchar200 ClientName
        nvarchar32 Status "Active | OnHold | Closed"
        nvarchar32 Priority "Low | Medium | High | Urgent"
        datetimeoffset CreatedAt
        datetimeoffset UpdatedAt
    }
    MatterTasks {
        int Id PK
        int MatterId FK
        nvarchar200 Title
        nvarchar32 Status "Todo | InProgress | Completed"
        bit IsCritical
        nvarchar100 Assignee "nullable"
        date DueDate "nullable"
    }
    Deadlines {
        int Id PK
        int MatterId FK
        nvarchar200 Title
        date DueDate
        nvarchar1000 Description "nullable"
    }
    ActivityEvents {
        int Id PK
        int MatterId FK
        nvarchar64 EventType
        nvarchar500 Description
        datetimeoffset OccurredAt
    }
```

**English:** All four tables are in the `dbo` schema. Every `Id` is an `IDENTITY` column (ADR-011). Enums are stored as strings (ADR-012).

**中文：** 四张表都在 `dbo` schema 下。每个 `Id` 都是 `IDENTITY` 列（ADR-011）。enum 以字符串存储（ADR-012）。

---

## 2. Relationships and delete behaviour / 关系与删除行为 _(Developer — Exercise 1)_

| Child / 子表 | FK | Required / 必需 | OnDelete | Why / 理由 | Status |
|---|---|---|---|---|---|
| MatterTasks | `MatterId → Matters.Id` | | | | Planned |
| Deadlines | `MatterId → Matters.Id` | | | | Planned |
| ActivityEvents | `MatterId → Matters.Id` | | | | Planned |

---

## 3. Constraints and indexes / 约束与索引 _(Developer — Exercises 2–3)_

| Table / 表 | Index / 索引 | Columns / 列 | Unique | Query it supports / 支持的查询 | Status |
|---|---|---|---|---|---|
| Matters | PK (clustered) | `Id` | yes | Lookup by id | Implemented (scaffold) |
| Matters | `IX_Matters_Reference` | `Reference` | yes | Duplicate check (stops concurrent duplicate inserts), lookup by reference | Implemented in model (AI, at developer's request) — migration pending (Ex4) |
| Matters | `IX_Matters_Status_Reference` | `Status`, `Reference` | no | `WHERE Status = 'Active' ORDER BY Reference` — Ex5 report, Ch3 status filter | Implemented in model (AI, at developer's request) — migration pending (Ex4) |
| MatterTasks | `IX_MatterTasks_MatterId_Status` | `MatterId`, `Status` | no | Incomplete tasks of a matter — Ex5 count, Ch6 close rule. Replaces the automatic `IX_MatterTasks_MatterId` | Implemented in model (AI, at developer's request) — migration pending (Ex4) |
| Deadlines | `IX_Deadlines_DueDate` | `DueDate` | no | Dashboard overdue / upcoming deadlines across all matters | Implemented in model (AI, at developer's request) — migration pending (Ex4) |

---

## 4. Seed data (Development only) / 种子数据（仅 Development）

**English:** `DevelopmentDataSeeder` inserts fictional data when the database has no matters: 6 matters (`MAT-1001` … `MAT-1006`), 10 tasks, 6 deadlines, 7 activity events. `MAT-1001` is the Chapter 6 closure-rule scenario (an incomplete critical task). `MAT-1006` has no tasks (zero-count case). Dates are relative to the day the seeder ran. **Implemented** (verified in a throw-away database).

**中文：** 当数据库中没有任何 matter 时，`DevelopmentDataSeeder` 插入虚构数据：6 个 matter（`MAT-1001` … `MAT-1006`）、10 个 task、6 个 deadline、7 个 activity event。`MAT-1001` 是 Chapter 6 关闭规则的场景（有一个未完成的关键任务）。`MAT-1006` 没有任务（计数为 0 的情况）。日期相对于种子运行当天。**已实现**（已在临时数据库中验证）。

---

## 5. Migrations / 迁移 _(Developer — Exercise 4)_

| Migration | What it does / 内容 | Status |
|---|---|---|
| `InitialSchema` | | Planned |
