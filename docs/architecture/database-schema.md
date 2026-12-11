# Database Schema / 数据库结构

> **English:** Simple English first, then Chinese. Tables and diagrams are shown once.
> **中文：** 先英文，后中文。表格和图只出现一次。
>
> **Status labels / 状态标签:** **Implemented** (已实现) · **Tested** (已测试) · **Planned** (计划中) · **Not Implemented** (未实现)
>
> **Current status / 当前状态 (2026-12-03):** Model and migrations are **Implemented**. Relationships and unique Reference are **Tested** against SQL Server; all 9 backend tests pass. Exercise completion and understanding are tracked separately in `docs/learning/progress.md`.
> 模型和 migrations **已实现**。关系和 Reference 唯一约束已在 SQL Server 上 **测试**；后端 9 个测试全部通过。练习验收和理解程度单独记录在 `docs/learning/progress.md`。

---

## 1. Entity-relationship diagram / ER 图

```mermaid
erDiagram
    Matters ||--o{ MatterTasks : "has"
    Matters ||--o{ Deadlines : "has"
    Matters |o--o{ ActivityEvents : "has"

    Matters {
        int Id PK
        varchar32 Reference "unique"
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
        int MatterId FK "nullable"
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
| MatterTasks | `MatterId → Matters.Id` | Yes / 是 | Cascade | Remove tasks with their matter / 随 Matter 删除任务 | Tested |
| Deadlines | `MatterId → Matters.Id` | Yes / 是 | Cascade | Remove deadlines with their matter / 随 Matter 删除期限 | Tested |
| ActivityEvents | `MatterId → Matters.Id` | No / 否 | SetNull | Preserve events and clear the link / 保留记录并清空关联 | Tested |

---

## 3. Constraints and indexes / 约束与索引 _(Developer — Exercises 2–3)_

| Table / 表 | Index / 索引 | Columns / 列 | Unique | Query it supports / 支持的查询 | Status |
|---|---|---|---|---|---|
| Matters | PK (clustered) | `Id` | yes | Lookup by id | Implemented (scaffold) |
| Matters | `IX_Matters_Reference` | `Reference` | yes | Duplicate check (stops concurrent duplicate inserts), lookup by reference | Implemented in model and migration (AI, at developer's request) |
| Matters | `IX_Matters_Status_Reference` | `Status`, `Reference` | no | `WHERE Status = 'Active' ORDER BY Reference` — Ex5 report, Ch3 status filter | Implemented in model and migration (AI, at developer's request) |
| MatterTasks | `IX_MatterTasks_MatterId_Status` | `MatterId`, `Status` | no | Incomplete tasks of a matter — Ex5 count, Ch6 close rule. Replaces the automatic `IX_MatterTasks_MatterId` | Implemented in model and migration (AI, at developer's request) |
| Deadlines | `IX_Deadlines_DueDate` | `DueDate` | no | Dashboard overdue / upcoming deadlines across all matters | Implemented in model and migration (AI, at developer's request) |

---

## 4. Seed data (Development only) / 种子数据（仅 Development）

**English:** `DevelopmentDataSeeder` inserts fictional data when the database has no matters: 6 matters (`MAT-1001` … `MAT-1006`), 10 tasks, 6 deadlines, 7 activity events. `MAT-1001` is the Chapter 6 closure-rule scenario (an incomplete critical task). `MAT-1006` has no tasks (zero-count case). Dates are relative to the day the seeder ran. **Implemented** (verified in a throw-away database).

**中文：** 当数据库中没有任何 matter 时，`DevelopmentDataSeeder` 插入虚构数据：6 个 matter（`MAT-1001` … `MAT-1006`）、10 个 task、6 个 deadline、7 个 activity event。`MAT-1001` 是 Chapter 6 关闭规则的场景（有一个未完成的关键任务）。`MAT-1006` 没有任务（计数为 0 的情况）。日期相对于种子运行当天。**已实现**（已在临时数据库中验证）。

---

## 5. Migrations / 迁移 _(Developer — Exercise 4)_

| Migration | What it does / 内容 | Status |
|---|---|---|
| `InitialSchema` | Creates tables, FKs and indexes / 创建表、FK 和索引 | Tested |
| `PreserveActivityEventsOnMatterDeletion` | Nullable event FK with SET NULL / event FK 可为空，删除时 SET NULL | Tested |

**Not Implemented:** A permanent matter identity snapshot for retained events. `SetNull` preserves rows but removes their FK link. Rolling back this migration requires resolving events with null `MatterId` first.

**未实现：** 为保留的 events 保存永久 Matter 标识快照。`SetNull` 保留记录，但会清空 FK 关联。回滚此 migration 前，必须先处理 `MatterId` 为 null 的 events。
