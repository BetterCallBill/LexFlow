# Chapter 2 — Relational Database Design and EF Core
# 第 2 章 — 关系型数据库设计与 EF Core

> **How to read this file:** Each section has simple English first, then Chinese. Code and diagrams are shown once.
> Sections A–H are the lesson. Section I (Knowledge Check) and J (Summary) happen after you finish the exercises.
> Questions asked while learning are saved in [ch02-qa.md](ch02-qa.md).
>
> **阅读方式：** 每一节先是简单英文，然后是中文。代码和图只出现一次。
> A–H 是学习内容。I（Knowledge Check）和 J（Summary）在你完成练习后进行。
> 学习过程中的问答记录在 [ch02-qa.md](ch02-qa.md)。
>
> **Start here / 从这里开始：** [F0. Setup](#f0-setup--sql-server--user-secrets--环境准备) — the API will not start until you finish it. / 完成之前 API 无法启动。

---

## A. What You'll Learn / 学习目标

**English**

After this chapter you should be able to:

1. Model a small business domain as **tables, primary keys, foreign keys and one-to-many relationships**, and explain basic **normalisation**.
2. Explain why **constraints** (NOT NULL, UNIQUE, FOREIGN KEY) belong in the database, not only in C# code.
3. Explain how a **B-tree index** works, when it helps (seek) and when it only costs you (writes, low selectivity).
4. Write SQL with **JOIN, LEFT JOIN, WHERE, GROUP BY and ORDER BY**.
5. Configure EF Core with a **DbContext**, **DbSet**s and the **Fluent API**, including relationships and delete behaviour.
6. Create, read and apply **migrations**, and explain what the model snapshot is for.
7. Explain how **LINQ becomes SQL** (`IQueryable` vs `IEnumerable`), and compare a LINQ query with the SQL it produces.
8. Explain **tracking vs `AsNoTracking`**, and when you need an explicit **transaction**.
9. Keep a connection string out of git with **user secrets** (a Chapter 1 weak area).

**中文**

完成本章后，你应该能够：

1. 把一个小型业务领域建模为 **表、主键、外键和一对多关系**，并解释基本的 **normalisation（规范化）**。
2. 解释为什么 **constraints**（NOT NULL、UNIQUE、FOREIGN KEY）应该放在数据库里，而不只是写在 C# 代码中。
3. 解释 **B-tree index** 的原理：什么时候有帮助（seek），什么时候只有成本（写入变慢、选择性低）。
4. 编写包含 **JOIN、LEFT JOIN、WHERE、GROUP BY、ORDER BY** 的 SQL。
5. 使用 **DbContext**、**DbSet** 和 **Fluent API** 配置 EF Core，包括关系和删除行为。
6. 创建、阅读并应用 **migration**，并说明 model snapshot 的作用。
7. 解释 **LINQ 如何变成 SQL**（`IQueryable` vs `IEnumerable`），并对比 LINQ 和它生成的 SQL。
8. 解释 **tracking vs `AsNoTracking`**，以及什么时候需要显式 **transaction**。
9. 使用 **user secrets** 让连接字符串不进入 git（Chapter 1 的薄弱点）。

---

## B. Why It Matters / 为什么重要

**English**

- **Real work:** Most production incidents in CRUD systems are data problems: duplicate rows, orphan rows, slow queries, a migration that locks a big table. A full-stack developer who understands the database is much more useful than one who only knows the ORM.
- **Interviews:** Very common questions:
  - "How would you design the tables for X? Where do the foreign keys go?"
  - "What is an index? Why not index every column?"
  - "INNER JOIN vs LEFT JOIN?"
  - "What is the N+1 problem? How do you see what SQL EF Core runs?"
  - "`IQueryable` vs `IEnumerable`?" / "What does `AsNoTracking` do?"
  - "How do you deploy database changes safely?"
- Interviewers want to see that you **think in sets and constraints**, not that you remember syntax.

**中文**

- **真实工作**：CRUD 系统中的大多数生产事故都是数据问题：重复数据、孤儿记录、慢查询、migration 锁住大表。懂数据库的全栈开发者，比只会用 ORM 的开发者有价值得多。
- **面试高频问题**：见上面的英文问题（面试时通常用英文问）。
- 面试官想看到的是你会 **用集合和约束的方式思考**，而不是背语法。

---

## C. Core Concepts / 核心概念

### C1. Relational modelling / 关系建模

**English**

- A **table** stores one kind of thing; a **row** is one instance; a **column** is one attribute with one type.
- A **primary key (PK)** identifies a row. LexFlow uses a surrogate key: `int Id` with `IDENTITY` (the database generates 1, 2, 3 …). `Reference` ("MAT-1001") is a **business key** — humans use it, and it must be unique, but it is not the PK (business keys can change; surrogate keys never do). See ADR-011.
- A **foreign key (FK)** is a column whose value must exist as a PK in another table. `MatterTasks.MatterId → Matters.Id`.
- **One-to-many:** one Matter has many MatterTasks. The FK always lives on the **"many"** side. (Many-to-many needs a third "join" table.)
- **Normalisation** = store each fact once.
  - 1NF: one value per cell (no `"task1, task2"` strings).
  - 2NF/3NF: every non-key column depends on the key, the whole key and nothing but the key.
  - In LexFlow, `ClientName` is a plain column on `Matter`. A fully normalised design would have a `Clients` table. We keep it simple on purpose (MVP scope) — this is a **deliberate denormalisation**, and a good interview talking point.

```text
Matters (1) ───< MatterTasks (many)
        (1) ───< Deadlines (many)
        (1) ───< ActivityEvents (many)
```

**中文**

- **table** 存一类事物；**row** 是一个实例；**column** 是一个有类型的属性。
- **主键（PK）** 唯一标识一行。LexFlow 使用 surrogate key：`int Id` + `IDENTITY`（数据库自动生成 1、2、3……）。`Reference`（"MAT-1001"）是 **business key**——给人看的、必须唯一，但不是 PK（业务键可能会变，surrogate key 永远不变）。见 ADR-011。
- **外键（FK）** 的值必须在另一个表的 PK 中存在：`MatterTasks.MatterId → Matters.Id`。
- **一对多**：一个 Matter 有多个 MatterTask。FK 永远放在 **"多"** 的一方。（多对多需要第三张 join table。）
- **Normalisation（规范化）** = 每个事实只存一次。1NF：一个格子只放一个值；2NF/3NF：每个非键列只依赖于键。
- LexFlow 中 `ClientName` 直接放在 `Matter` 上。完全规范化的设计应该有 `Clients` 表。我们为了 MVP 范围故意简化——这是一个 **有意识的反规范化**，也是很好的面试话题。

---

### C2. Constraints — let the database protect the data / 约束——让数据库保护数据

**English**

| Constraint | Meaning | In LexFlow |
|---|---|---|
| `NOT NULL` | The column must have a value | `Title`, `Reference`, `ClientName` … |
| `PRIMARY KEY` | Unique + not null, identifies the row | `Id` on every table |
| `UNIQUE` | No two rows share the value | `Matters.Reference` (Exercise 2) |
| `FOREIGN KEY` | Value must exist in the parent table | `MatterId` columns (Exercise 1) |
| `CHECK` | Any boolean rule on the row | Not used yet |

**Why in the database and not only in C#?** Imagine two HTTP requests create `MAT-2001` at the same time. Both run "does MAT-2001 exist?" → both get "no" → both insert. Only a **unique constraint** stops the second insert. Application checks give a nice error message; database constraints give a **guarantee**. You want both (Chapter 3 turns the database error into a `409 Conflict`).

In SQL Server, a unique constraint is implemented as a **unique index**. In EF Core you configure it as an index with `.IsUnique()`.

**中文**

- 上表列出了常见约束及其在 LexFlow 中的位置。
- **为什么要放在数据库，而不只是写在 C# 里？** 两个 HTTP 请求同时创建 `MAT-2001`：两个都查询"MAT-2001 存在吗？"→ 都得到"不存在"→ 都插入。只有 **unique constraint** 能挡住第二个插入。应用层检查给出友好的错误信息；数据库约束提供 **保证**。两者都需要（Chapter 3 会把数据库错误转换成 `409 Conflict`）。
- SQL Server 中 unique constraint 的实现方式就是 **unique index**。EF Core 中用 index + `.IsUnique()` 配置。

---

### C3. Indexes / 索引

**English**

- An index is a **sorted copy of some columns** plus a pointer to the row, stored as a **B-tree**. Finding a value takes about log(n) steps instead of reading every row. Think of the index at the back of a book.
- **Clustered index:** the table itself is stored sorted by this key. One per table. By default it is the PK (`Id`).
- **Nonclustered index:** a separate structure. You can have many.
- **Seek vs scan:** a *seek* jumps straight to the matching range; a *scan* reads everything. The query plan shows which one SQL Server chose.
- **Composite index** `(MatterId, Status)`: sorted by `MatterId`, then by `Status` inside each `MatterId`. It helps `WHERE MatterId = 5` and `WHERE MatterId = 5 AND Status = 'Todo'`, but **not** `WHERE Status = 'Todo'` alone (leftmost-prefix rule — like a phone book sorted by last name, then first name).
- **Covering index:** if the index already contains every column the query needs (`INCLUDE (...)`), SQL Server never touches the table.
- **The cost:** every `INSERT`/`UPDATE`/`DELETE` must also update every index. More disk, slower writes. Indexes on **low-selectivity** columns (e.g. a `bool` where 50% are true) are often ignored by the optimizer.
- **Good candidates:** foreign key columns (joins!), columns in frequent `WHERE`/`ORDER BY`, unique business keys.
- Note: EF Core **automatically creates an index on every FK column** by convention. Your Exercise 3 indexes must be *in addition* to those — so think about real queries (dashboard: "upcoming deadlines", "incomplete tasks per matter", "matters by status").
- With only a few seed rows, SQL Server may still choose a scan — reading 6 rows is cheaper than using an index. That's not a bug; it's cost-based optimisation.

**中文**

- 索引是 **部分列的有序副本** + 指向数据行的指针，以 **B-tree** 结构存储。查找只需约 log(n) 步，而不是读完所有行。就像书后面的索引。
- **Clustered index**：表本身按这个键排序存储，每张表只有一个，默认就是 PK（`Id`）。
- **Nonclustered index**：独立的结构，可以有多个。
- **Seek vs scan**：seek 直接跳到匹配范围；scan 读取全部数据。执行计划会显示 SQL Server 选择了哪一种。
- **复合索引** `(MatterId, Status)`：先按 `MatterId` 排序，再在每个 `MatterId` 内按 `Status` 排序。它对 `WHERE MatterId = 5` 和 `WHERE MatterId = 5 AND Status = 'Todo'` 有效，但对单独的 `WHERE Status = 'Todo'` **无效**（最左前缀原则——像按姓、再按名排序的电话簿）。
- **覆盖索引**：索引已包含查询需要的所有列（`INCLUDE (...)`），SQL Server 就不用回表。
- **成本**：每次 `INSERT`/`UPDATE`/`DELETE` 都要同时更新所有索引。占用更多磁盘、写入更慢。**选择性低** 的列（例如一半是 true 的 `bool`）上的索引经常被优化器忽略。
- **适合建索引的列**：外键列（JOIN!）、经常出现在 `WHERE`/`ORDER BY` 中的列、唯一业务键。
- 注意：EF Core 按约定 **自动为每个 FK 列创建索引**。Exercise 3 的索引必须是 *额外* 的——所以要思考真实的查询（dashboard："即将到期的 deadline"、"每个 matter 的未完成任务"、"按状态筛选 matter"）。
- 只有几行种子数据时，SQL Server 仍可能选择 scan——读 6 行比用索引更便宜。这不是 bug，而是基于成本的优化。

---

### C4. SQL — JOIN, GROUP BY and the logical order / SQL——JOIN、GROUP BY 与逻辑执行顺序

**English**

- `INNER JOIN` keeps only rows that match on both sides. `LEFT JOIN` keeps **every row from the left table**, with `NULL`s when there is no match. "Matters with their task count, *including matters with zero tasks*" needs a `LEFT JOIN` (or a subquery).
- `COUNT(*)` counts rows; `COUNT(column)` counts **non-NULL** values. This difference matters after a `LEFT JOIN`.
- **Logical processing order** (not the order you write it):

```text
FROM / JOIN → WHERE → GROUP BY → HAVING → SELECT → ORDER BY → OFFSET/FETCH (TOP)
```

  That's why you cannot use a `SELECT` alias inside `WHERE`, and why `HAVING` (not `WHERE`) filters on aggregates.
- A classic trap: putting a condition on the right-hand table in `WHERE` after a `LEFT JOIN` silently turns it back into an `INNER JOIN` (the `NULL` rows fail the condition). Put it in the `ON` clause instead.

**中文**

- `INNER JOIN` 只保留两边都匹配的行。`LEFT JOIN` 保留 **左表的每一行**，没有匹配时右侧为 `NULL`。"每个 matter 的任务数，*包括没有任务的 matter*"需要 `LEFT JOIN`（或子查询）。
- `COUNT(*)` 统计行数；`COUNT(column)` 只统计 **非 NULL** 的值。在 `LEFT JOIN` 之后这个区别很重要。
- **逻辑执行顺序**（不是书写顺序）见上面的代码块。所以 `WHERE` 里不能用 `SELECT` 中的别名，而对聚合结果过滤要用 `HAVING`。
- 经典陷阱：`LEFT JOIN` 之后在 `WHERE` 里对右表加条件，会悄悄变回 `INNER JOIN`（NULL 行不满足条件被过滤掉）。应该把条件放在 `ON` 子句中。

---

### C5. EF Core building blocks / EF Core 基本组成

**English**

| EF Core | What it is | TS/JS analogy |
|---|---|---|
| `DbContext` | A session with the database: change tracker + unit of work. **Scoped** (one per request). Not thread-safe. | A Prisma client *transaction-scoped* instance |
| `DbSet<T>` | A queryable "table". `db.Matters.Where(...)` builds SQL | `prisma.matter` |
| Entity | A plain C# class mapped to a table | A Prisma model / TypeORM entity |
| Model | EF Core's in-memory description of tables, columns, keys | `schema.prisma` |
| Provider | Translates to a specific database dialect | Prisma's `provider = "sqlserver"` |

**How EF Core builds the model** — three layers, each one overrides the previous:

1. **Conventions:** `Id` → PK; `int` → `int NOT NULL`; `string` → `nvarchar(max)` (nullable or not depending on `string?`); a navigation + `XxxId` → FK.
2. **Data annotations:** `[MaxLength(200)]`, `[Required]` on the entity class.
3. **Fluent API:** `IEntityTypeConfiguration<T>` classes. **LexFlow uses this only**, so `LexFlow.Domain` has no EF Core dependency (ADR-002).

**Important:** EF Core discovers a relationship from **navigation properties**. A bare `int MatterId` with no navigation and no Fluent configuration is **just an int** — no FK is created. (The scaffold verification confirmed this: `sys.foreign_keys` was empty.)

**中文**

- 上表对比了 EF Core 的组成部分和 TS/JS 中的类比。`DbContext` 是一次数据库会话：change tracker + unit of work，**Scoped**（每个请求一个），不是线程安全的。
- **EF Core 构建模型的三层**（后者覆盖前者）：
  1. **Conventions（约定）**：`Id` → PK；`int` → `int NOT NULL`；`string` → `nvarchar(max)`（是否可空取决于 `string?`）；navigation + `XxxId` → FK。
  2. **Data annotations**：在实体类上写 `[MaxLength(200)]`、`[Required]`。
  3. **Fluent API**：`IEntityTypeConfiguration<T>` 类。**LexFlow 只用这一种**，这样 `LexFlow.Domain` 不依赖 EF Core（ADR-002）。
- **重要**：EF Core 通过 **navigation property** 发现关系。只有一个 `int MatterId`、没有 navigation 也没有 Fluent 配置时，它 **只是一个 int**——不会创建 FK。（脚手架验证时确认过：`sys.foreign_keys` 为空。）

---

### C6. Relationships and delete behaviour / 关系与删除行为

**English**

- **Collection navigation** on the parent: `ICollection<MatterTask> Tasks`. **Reference navigation** on the child: `Matter Matter`. **FK property**: `int MatterId`.
- **Required vs optional:** non-nullable `int MatterId` → required relationship (`NOT NULL` FK). `int?` → optional.
- Fluent API shape: `HasOne(...).WithMany(...).HasForeignKey(...)` or the mirror `HasMany(...).WithOne(...)`. Configure each relationship **once**, from either side.
- **`OnDelete` — what happens to children when the parent row is deleted:**

| Behaviour | Database effect | Use when |
|---|---|---|
| `Cascade` | Children are deleted too | Children have no meaning without the parent |
| `Restrict` / `NoAction` | Delete fails while children exist | Children are valuable; deletion must be deliberate |
| `SetNull` | FK set to NULL (FK must be nullable) | Child can live alone |

  EF Core's default for a required relationship is `Cascade`. SQL Server refuses **multiple cascade paths** to the same table (an error at migration time) — not a problem in our star-shaped schema, but a common interview story.
- Think like a lawyer: if someone deletes a matter, should the **audit history** silently vanish? There is no "delete matter" endpoint in the MVP — so what is the safest default?

**中文**

- 父实体上的 **collection navigation**：`ICollection<MatterTask> Tasks`；子实体上的 **reference navigation**：`Matter Matter`；**FK 属性**：`int MatterId`。
- **必需 vs 可选**：不可空的 `int MatterId` → 必需关系（FK 为 `NOT NULL`）；`int?` → 可选。
- Fluent API 形式：`HasOne(...).WithMany(...).HasForeignKey(...)`，或反方向 `HasMany(...).WithOne(...)`。每个关系只配置 **一次**，从哪一边配置都可以。
- **`OnDelete`**——删除父行时子行怎么处理，见上表。必需关系的 EF Core 默认值是 `Cascade`。SQL Server 不允许到同一张表有 **多条级联路径**（migration 时报错）——我们的星型结构不会遇到，但这是常见的面试故事。
- 像律师一样思考：如果有人删除了 matter，**审计历史** 应该悄悄消失吗？MVP 没有"删除 matter"的 endpoint——那最安全的默认选择是什么？

---

### C7. Migrations / 迁移

**English**

- A **migration** is a C# class with `Up()` (apply) and `Down()` (undo) that changes the schema. It is generated by **comparing your current model with the model snapshot** (`LexFlowDbContextModelSnapshot.cs` — EF Core's memory of "what the database looks like after all migrations").
- SQL Server records which migrations ran in the `__EFMigrationsHistory` table.
- Commands (run from `backend/`; `dotnet ef` comes from the local tool manifest `dotnet-tools.json`):

```bash
dotnet tool restore                      # once, installs dotnet-ef 10.0.15 locally
dotnet ef migrations add <Name> --project LexFlow.Infrastructure --startup-project LexFlow.Api --output-dir Persistence/Migrations
dotnet ef migrations list   --project LexFlow.Infrastructure --startup-project LexFlow.Api
dotnet ef migrations script --project LexFlow.Infrastructure --startup-project LexFlow.Api   # show the SQL
dotnet ef database update   --project LexFlow.Infrastructure --startup-project LexFlow.Api
dotnet ef migrations remove --project LexFlow.Infrastructure --startup-project LexFlow.Api   # only if NOT applied yet
```

- `--project` = where the migrations live (Infrastructure). `--startup-project` = the app EF Core runs to get the `DbContext` and its configuration (Api — this is why user secrets work at design time).
- **Rules:** always read the generated migration before applying it. Never edit a migration that is already applied somewhere else — add a new one. Commit migrations to git; they are code.
- **Production (Chapter 9):** don't call `Migrate()` at app startup with several instances running. Prefer a reviewed SQL script (`--idempotent`) or a migration bundle run by the pipeline.
- In LexFlow, `dotnet ef database update` also runs the **development seeder** (EF Core's `UseSeeding`), so you get sample data straight away.

**中文**

- **Migration** 是一个包含 `Up()`（应用）和 `Down()`（撤销）的 C# 类，用于修改数据库结构。它是通过 **比较当前模型和 model snapshot** 生成的（`LexFlowDbContextModelSnapshot.cs`——EF Core 记住的"执行完所有 migration 后数据库的样子"）。
- SQL Server 在 `__EFMigrationsHistory` 表中记录哪些 migration 已执行。
- 常用命令见上面的代码块（在 `backend/` 目录运行；`dotnet ef` 来自本地工具清单 `dotnet-tools.json`）。
- `--project` = migration 所在的项目（Infrastructure）；`--startup-project` = EF Core 运行哪个应用来获得 `DbContext` 及其配置（Api——所以 design time 也能读取 user secrets）。
- **规则**：应用之前一定要阅读生成的 migration；已经在别处应用过的 migration 不要修改——新建一个；migration 要提交到 git，它就是代码。
- **生产环境（Chapter 9）**：多实例运行时不要在应用启动时调用 `Migrate()`。优先使用经过审查的 SQL 脚本（`--idempotent`）或由 pipeline 执行的 migration bundle。
- 在 LexFlow 中，`dotnet ef database update` 还会运行 **开发环境种子数据**（EF Core 的 `UseSeeding`），所以马上就能看到示例数据。

---

### C8. LINQ → SQL: `IQueryable` vs `IEnumerable` / LINQ 如何变成 SQL

**English**

This is the most important concept of the chapter for a JavaScript developer.

- In JS, `array.filter(x => ...)` **runs immediately in memory**.
- In C#, `db.Matters.Where(m => ...)` returns an **`IQueryable<Matter>`**. The lambda is not run; it is stored as an **expression tree** (data describing the code). Nothing hits the database yet — this is **deferred execution**.
- The query runs when you **materialise** it: `ToListAsync()`, `FirstOrDefaultAsync()`, `CountAsync()`, `AnyAsync()`, or a `foreach`. EF Core then translates the whole expression tree into **one SQL statement**.
- Once you call `.AsEnumerable()` or `.ToList()`, you have an **`IEnumerable`/list in memory**. Every later `.Where()` runs in C# — on all the rows you already downloaded.

```csharp
// SQL does the filtering: WHERE [m].[Status] = 'Active'
var active = await db.Matters.Where(m => m.Status == MatterStatus.Active).ToListAsync(ct);

// Downloads EVERY matter, then filters in memory. Works, but slow on a big table.
var activeSlow = (await db.Matters.ToListAsync(ct)).Where(m => m.Status == MatterStatus.Active).ToList();
```

- **Projection** with `Select` into a DTO fetches only the columns you need. Inside `Select` you can use navigations (`m.Tasks.Count(...)`) and EF Core turns them into a subquery or join.
- If EF Core cannot translate something (e.g. calling your own C# method inside `Where`), it **throws** at runtime instead of silently running it in memory (since EF Core 3).
- **N+1 problem:** load 50 matters, then access `matter.Tasks` in a loop → 1 + 50 queries (with lazy loading) or empty collections (without it). Fix with a projection or `Include`.
- **See the SQL:** `query.ToQueryString()` (before executing), or the console log — `appsettings.Development.json` sets `Microsoft.EntityFrameworkCore.Database.Command` to `Information`, so every SQL command is printed, with parameter values in Development.

**中文**

对 JavaScript 开发者来说，这是本章最重要的概念。

- JS 中 `array.filter(x => ...)` **立刻在内存中执行**。
- C# 中 `db.Matters.Where(m => ...)` 返回 **`IQueryable<Matter>`**。lambda 并不执行，而是被保存为 **expression tree**（描述代码的数据结构）。此时还没有访问数据库——这就是 **deferred execution（延迟执行）**。
- 在 **materialise（物化）** 时才执行：`ToListAsync()`、`FirstOrDefaultAsync()`、`CountAsync()`、`AnyAsync()` 或 `foreach`。EF Core 把整个 expression tree 翻译成 **一条 SQL**。
- 一旦调用 `.AsEnumerable()` 或 `.ToList()`，得到的就是 **内存中的 `IEnumerable`/list**，之后的 `.Where()` 都在 C# 中执行——对象是已经全部下载的行。见上面的代码对比。
- 用 `Select` **投影** 成 DTO 只取需要的列。`Select` 中可以使用 navigation（`m.Tasks.Count(...)`），EF Core 会把它变成子查询或 join。
- EF Core 无法翻译的内容（例如在 `Where` 中调用自己的 C# 方法）会在运行时 **抛异常**，而不是悄悄在内存中执行（EF Core 3 起）。
- **N+1 问题**：加载 50 个 matter，再在循环中访问 `matter.Tasks` → 1 + 50 次查询（lazy loading）或得到空集合（没有 lazy loading）。用投影或 `Include` 解决。
- **查看 SQL**：执行前调用 `query.ToQueryString()`，或看控制台日志——`appsettings.Development.json` 已把 `Microsoft.EntityFrameworkCore.Database.Command` 设为 `Information`，Development 下每条 SQL 及其参数值都会打印出来。

---

### C9. Tracking vs `AsNoTracking` / 跟踪查询与非跟踪查询

**English**

- By default, entities returned by a query are **tracked**: the `DbContext` keeps a snapshot of their original values. When you call `SaveChangesAsync()`, it compares and generates `UPDATE`s for what changed. Like a "dirty checking" store.
- **`AsNoTracking()`**: no snapshot, faster, less memory. Use it for **read-only** queries (lists, reports, GET endpoints).
- **Projections into DTOs are never tracked** — EF Core only tracks entity types. So `Select(m => new SomeDto(...))` is already "no tracking".
- Tracking also gives **identity resolution**: the same row loaded twice in one context is the same C# object.
- Tracking + a long-lived context = memory growth and stale data. This is one reason `DbContext` is Scoped (per request).

**中文**

- 默认情况下，查询返回的实体是 **被跟踪的**：`DbContext` 保存它们原始值的快照。调用 `SaveChangesAsync()` 时进行比较，为改变的部分生成 `UPDATE`。类似"脏检查"的 store。
- **`AsNoTracking()`**：不保存快照，更快、更省内存。用于 **只读** 查询（列表、报表、GET endpoint）。
- **投影成 DTO 的结果永远不会被跟踪**——EF Core 只跟踪实体类型。所以 `Select(m => new SomeDto(...))` 本身就是"no tracking"。
- Tracking 还提供 **identity resolution**：同一个 context 中两次加载同一行，得到的是同一个 C# 对象。
- Tracking + 生命周期很长的 context = 内存增长和数据过期。这也是 `DbContext` 是 Scoped（每请求一个）的原因之一。

---

### C10. Transactions / 事务

**English**

- **ACID:** Atomic (all or nothing), Consistent (constraints hold), Isolated (concurrent transactions don't see each other's half-done work), Durable (committed = survives a crash).
- **One `SaveChangesAsync()` call is already a transaction.** Adding a matter + 3 tasks + 1 activity event in one context and calling `SaveChangesAsync()` once is atomic.
- You need an **explicit transaction** (`Database.BeginTransactionAsync()`) when you call `SaveChangesAsync()` **more than once** and the calls must succeed together, or when you mix EF Core with raw SQL. Example: [DevelopmentDataSeeder.cs](../../backend/LexFlow.Infrastructure/Persistence/Seeding/DevelopmentDataSeeder.cs) saves matters first (to get their IDENTITY ids), then children — inside one transaction.
- Isolation levels (SQL Server default: `READ COMMITTED`) are a Chapter 6 topic.

**中文**

- **ACID**：Atomic（全有或全无）、Consistent（约束始终成立）、Isolated（并发事务看不到彼此未完成的修改）、Durable（提交后即使崩溃也不会丢失）。
- **一次 `SaveChangesAsync()` 调用本身就是一个事务。** 在同一个 context 中添加 matter + 3 个 task + 1 个 activity event，然后调用一次 `SaveChangesAsync()`，是原子性的。
- 需要 **显式事务**（`Database.BeginTransactionAsync()`）的情况：调用 **多次** `SaveChangesAsync()` 且必须一起成功，或混用 EF Core 和原生 SQL。例子：`DevelopmentDataSeeder.cs` 先保存 matter（拿到 IDENTITY id），再保存子记录——都在一个事务中。
- 隔离级别（SQL Server 默认 `READ COMMITTED`）放到 Chapter 6。

---

### C11. Secrets and user secrets (Chapter 1 weak area) / 机密与 user secrets（Chapter 1 薄弱点）

**English**

- The connection string contains a password → it must **never** be in `appsettings*.json` (those are committed).
- **User secrets** = a JSON file **outside the repo**: `~/.microsoft/usersecrets/604060f6-72ef-4a0f-926d-eb4704523f1e/secrets.json`. The id comes from `<UserSecretsId>` in `LexFlow.Api.csproj`.
- They are loaded **only when the environment is `Development`**, and they are **not encrypted** — they just keep secrets out of git.
- Priority (later wins): `appsettings.json` → `appsettings.Development.json` → **user secrets** → environment variables → command-line args.
- In AWS (Chapter 9) the same key comes from an environment variable: `ConnectionStrings__LexFlow` (`__` = `:`).
- The SQL Server `sa` password itself lives in the git-ignored `.env` file that Docker Compose reads.

**中文**

- 连接字符串包含密码 → **绝不能** 放进 `appsettings*.json`（这些文件会提交到 git）。
- **User secrets** = **仓库之外** 的一个 JSON 文件：`~/.microsoft/usersecrets/604060f6-72ef-4a0f-926d-eb4704523f1e/secrets.json`。id 来自 `LexFlow.Api.csproj` 中的 `<UserSecretsId>`。
- **只在 `Development` 环境加载**，并且 **没有加密**——它的作用只是让机密不进入 git。
- 优先级（后者覆盖前者）：`appsettings.json` → `appsettings.Development.json` → **user secrets** → 环境变量 → 命令行参数。
- 在 AWS（Chapter 9）中，同一个 key 来自环境变量 `ConnectionStrings__LexFlow`（`__` 等于 `:`）。
- SQL Server 的 `sa` 密码本身保存在 git-ignored 的 `.env` 文件中，由 Docker Compose 读取。

---

### C12. C# vs TypeScript — syntax in this chapter / 本章出现的 C# 语法

| C# | TypeScript equivalent / 对应 | Note (English) | 说明（中文） |
|---|---|---|---|
| `public required string Title { get; set; }` | `title: string` (required prop) | `required` = must be set in the object initializer | `required` = 对象初始化时必须赋值 |
| `string? Assignee` | `assignee?: string \| null` | Nullable reference type → `NULL` column | 可空引用类型 → 可为 `NULL` 的列 |
| `DateOnly` | `"2026-11-18"` string / Temporal `PlainDate` | Date without time → SQL `date` | 没有时间的日期 → SQL `date` |
| `DateTimeOffset` | `Date` / ISO string with offset | Instant in time → SQL `datetimeoffset` | 时间点 → SQL `datetimeoffset` |
| `enum MatterStatus { Active, … }` | `type MatterStatus = "Active" \| …` | Stored as string here (ADR-012) | 这里以字符串存储（ADR-012） |
| `m => m.Status == X` inside `IQueryable` | — (no JS equivalent) | An expression tree, translated to SQL | expression tree，被翻译成 SQL |
| `ICollection<T>` | `T[]` | Collection navigation type | collection navigation 的类型 |
| `[a, b, c]` (collection expression) | `[a, b, c]` | C# 12+ | C# 12 起 |
| `IReadOnlyList<T>` | `readonly T[]` | Read-only view of a list | 列表的只读视图 |

---

## D. Small Code Examples / 独立示例（不是练习答案）

> **English:** These use an unrelated **library** domain (Author 1 ──< * Book). Read them; don't copy them into LexFlow.
> **中文：** 以下示例使用无关的 **图书馆** 领域（Author 1 ──< * Book）。阅读理解即可，不要复制到 LexFlow。

### D1. Entities with navigation properties / 带 navigation 的实体

```csharp
public class Author
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public string? Country { get; set; }

    // Collection navigation: one author has many books.
    public ICollection<Book> Books { get; set; } = new List<Book>();
}

public class Book
{
    public int Id { get; set; }
    public required string Isbn { get; set; }
    public required string Title { get; set; }
    public int PublishedYear { get; set; }

    public int AuthorId { get; set; }          // FK property (non-nullable -> required relationship)
    public Author Author { get; set; } = null!; // Reference navigation; EF Core fills it in when loaded
}
```

**English:** `= null!` tells the compiler "trust me, this won't be null when used" — EF Core sets it when you load or `Include` the author. It is a common, accepted pattern for required reference navigations.

**中文：** `= null!` 告诉编译器"相信我，使用时不会是 null"——加载或 `Include` author 时 EF Core 会赋值。这是 required reference navigation 常见且被接受的写法。

### D2. Fluent API: relationship, unique index, composite index / 关系、唯一索引、复合索引

```csharp
internal sealed class BookConfiguration : IEntityTypeConfiguration<Book>
{
    public void Configure(EntityTypeBuilder<Book> builder)
    {
        builder.Property(b => b.Isbn).HasMaxLength(13).IsUnicode(false);
        builder.Property(b => b.Title).HasMaxLength(300);

        // Book * >── 1 Author, FK = AuthorId.
        builder.HasOne(b => b.Author)
            .WithMany(a => a.Books)
            .HasForeignKey(b => b.AuthorId)
            .OnDelete(DeleteBehavior.Restrict); // an author with books cannot be deleted

        // Business key: no two books with the same ISBN.
        builder.HasIndex(b => b.Isbn).IsUnique();

        // Helps: "books by this author, newest first".
        builder.HasIndex(b => new { b.AuthorId, b.PublishedYear });
    }
}
```

Generated migration (simplified) / 生成的 migration（简化）：

```csharp
migrationBuilder.CreateTable(
    name: "Books",
    columns: table => new
    {
        Id = table.Column<int>(nullable: false).Annotation("SqlServer:Identity", "1, 1"),
        Isbn = table.Column<string>(unicode: false, maxLength: 13, nullable: false),
        AuthorId = table.Column<int>(nullable: false),
        // ...
    },
    constraints: table =>
    {
        table.PrimaryKey("PK_Books", x => x.Id);
        table.ForeignKey("FK_Books_Authors_AuthorId", x => x.AuthorId,
            principalTable: "Authors", principalColumn: "Id", onDelete: ReferentialAction.Restrict);
    });
migrationBuilder.CreateIndex("IX_Books_Isbn", "Books", "Isbn", unique: true);
migrationBuilder.CreateIndex("IX_Books_AuthorId_PublishedYear", "Books", new[] { "AuthorId", "PublishedYear" });
```

**English:** Notice there is **no** separate `IX_Books_AuthorId` index: the composite index starts with `AuthorId`, so EF Core knows it already covers the FK (leftmost prefix).

**中文：** 注意这里 **没有** 单独的 `IX_Books_AuthorId` 索引：复合索引以 `AuthorId` 开头，EF Core 知道它已经覆盖了 FK（最左前缀）。

### D3. A LINQ projection and its SQL / LINQ 投影及其 SQL

```csharp
// Each author with the year of their latest book (null if they have none).
var query = db.Authors
    .Where(a => a.Country == "AU")
    .OrderBy(a => a.Name)
    .Select(a => new AuthorLatestBookDto(
        a.Name,
        a.Books.Max(b => (int?)b.PublishedYear)));   // (int?) so "no books" becomes NULL, not an error

Console.WriteLine(query.ToQueryString());           // inspect the SQL before running it
var result = await query.ToListAsync(cancellationToken);
```

```sql
SELECT [a].[Name], (
    SELECT MAX([b].[PublishedYear])
    FROM [Books] AS [b]
    WHERE [a].[Id] = [b].[AuthorId]) AS [LatestYear]
FROM [Authors] AS [a]
WHERE [a].[Country] = N'AU'
ORDER BY [a].[Name]
```

**English:** Line by line: `Where`/`OrderBy` become `WHERE`/`ORDER BY`; the navigation `a.Books.Max(...)` becomes a **correlated subquery**; only two columns are selected; nothing is tracked (it's a DTO). One round trip.

**中文：** 逐行看：`Where`/`OrderBy` 变成 `WHERE`/`ORDER BY`；navigation `a.Books.Max(...)` 变成 **相关子查询**；只查询两列；没有被跟踪（是 DTO）。只有一次数据库往返。

### D4. Tracking in action / Tracking 的效果

```csharp
var author = await db.Authors.FirstAsync(a => a.Id == 1, ct); // tracked
author.Country = "NZ";
await db.SaveChangesAsync(ct);   // UPDATE [Authors] SET [Country] = @p0 WHERE [Id] = @p1 — only the changed column

var readOnly = await db.Authors.AsNoTracking().FirstAsync(a => a.Id == 1, ct);
readOnly.Country = "UK";
await db.SaveChangesAsync(ct);   // does nothing: the context doesn't know this object
```

### D5. Run these yourself in SQL / 自己动手试 SQL

```sql
-- Which indexes does a table have?
EXEC sp_helpindex 'dbo.Books';

-- Which foreign keys exist?
SELECT name, OBJECT_NAME(parent_object_id) AS child_table, delete_referential_action_desc
FROM sys.foreign_keys;

-- How much work did a query do?
SET STATISTICS IO ON;   -- then look at "logical reads" in the Messages output
```

---

## E. AI Scaffolding — Code Already Generated / 已生成的代码

| Area / 区域 | Files / 文件 | Notes (English) | 说明（中文） |
|---|---|---|---|
| Local database | [compose.yaml](../../compose.yaml), [.env.example](../../.env.example), `.env` (git-ignored, already created with a random password) | SQL Server 2022 Developer in Docker (amd64 via Rosetta), bound to `127.0.0.1` only, named volume, health check | Docker 中的 SQL Server 2022 Developer（通过 Rosetta 运行 amd64），只绑定 `127.0.0.1`，命名 volume，健康检查 |
| Packages & tools | `Microsoft.EntityFrameworkCore.SqlServer` 10.0.15 (Infrastructure), `…Design` 10.0.15 (Api), [backend/dotnet-tools.json](../../backend/dotnet-tools.json) (`dotnet-ef` 10.0.15), `UserSecretsId` in `LexFlow.Api.csproj` | Pinned versions | 固定版本 |
| Domain | `Entities/Matter.cs`, `MatterTask.cs`, `Deadline.cs`, `ActivityEvent.cs`; `Enums/*` | Scalar properties only; navigation properties are `TODO(DEVELOPER)` | 只有标量属性；navigation 属性是 `TODO(DEVELOPER)` |
| Persistence | [LexFlowDbContext.cs](../../backend/LexFlow.Infrastructure/Persistence/LexFlowDbContext.cs), `Configurations/*Configuration.cs` | Table names, PKs, column lengths, enum-as-string. Relationships / unique / indexes are `TODO(DEVELOPER)` | 表名、PK、列长度、enum 存为字符串。关系 / 唯一约束 / 索引是 `TODO(DEVELOPER)` |
| Seed data | [DevelopmentDataSeeder.cs](../../backend/LexFlow.Infrastructure/Persistence/Seeding/DevelopmentDataSeeder.cs) | 6 fictional matters, 10 tasks, 6 deadlines, 7 activity events. Development only; idempotent; runs on `database update` | 6 个虚构 matter、10 个 task、6 个 deadline、7 个 activity event。仅 Development；幂等；在 `database update` 时运行 |
| DI | [DependencyInjection.cs](../../backend/LexFlow.Infrastructure/DependencyInjection.cs), `Program.cs` | `AddInfrastructure(...)`; fail-fast if the connection string is missing; SQL logging in Development | `AddInfrastructure(...)`；缺少连接字符串时启动即失败；Development 下打印 SQL |
| Query contract | `Application/Interfaces/IMatterReportQueries.cs`, `Application/Dtos/ActiveMatterSummaryDto.cs`, `Infrastructure/Persistence/Queries/MatterReportQueries.cs` (`TODO`) | For Exercise 5 | Exercise 5 使用 |
| Tests | [SqlServerTestDatabase.cs](../../backend/LexFlow.Tests/Infrastructure/SqlServerTestDatabase.cs), `SchemaConstraintTests.cs`, `MatterReportQueriesTests.cs` | Creates a throw-away database per test class, applies **your** migrations, drops it after. 5 tests are skipped (pending) | 每个测试类创建临时数据库、应用 **你的** migration、结束后删除。5 个测试处于 skipped（待完成） |
| Docs | this guide, [ch02-sql-practice.sql](ch02-sql-practice.sql), [database-schema.md](../architecture/database-schema.md), ADR-010 – ADR-012 | | |

**Verified by AI (in a throw-away copy, not in your repo) / AI 已在临时副本中验证（不是你的仓库）：** the design-time `DbContext` loads; a migration can be created and applied; the seeder inserts 6/10/6/7 rows; `sys.foreign_keys` is **empty** (no relationships configured yet — your Exercise 1); with the tests un-skipped, all 5 fail for the expected reason. `dotnet build` and `dotnet format --verify-no-changes` pass.
设计时 `DbContext` 可加载；migration 可创建并应用；种子数据插入 6/10/6/7 行；`sys.foreign_keys` **为空**（尚未配置关系——你的 Exercise 1）；去掉 Skip 后 5 个测试都按预期原因失败。`dotnet build` 和 `dotnet format --verify-no-changes` 通过。

---

## F. Your Coding Tasks / 你的练习

**English:** Suggested order: F0 Setup → Exercise 1 → 2 → 3 → 4 → 5 → 6 → Task 7. Exercises 1–3 change the model; Exercise 4 turns the model into a database; 5–6 query it.
**中文：** 建议顺序：F0 Setup → Exercise 1 → 2 → 3 → 4 → 5 → 6 → Task 7。Exercise 1–3 修改模型；Exercise 4 把模型变成数据库；5–6 查询它。

### F0. Setup — SQL Server + user secrets / 环境准备

**English**

1. **Start SQL Server** (from the repo root). The container is already running from the AI's verification; this is how you start it next time:
   ```bash
   docker compose up -d
   docker compose ps          # wait until STATUS shows "healthy" (~25 s)
   ```
   Your `sa` password is in `.env` (git-ignored). Use your own: edit `.env`, then `docker compose down -v && docker compose up -d` (`-v` deletes the data volume — the password is only applied when the volume is first created).
2. **Store the connection string in user secrets** — you do this yourself (it's a Chapter 1 weak area):
   ```bash
   cd backend
   dotnet user-secrets set "ConnectionStrings:LexFlow" \
     "Server=localhost,1433;Database=LexFlow;User Id=sa;Password=<password from .env>;TrustServerCertificate=True" \
     --project LexFlow.Api
   dotnet user-secrets list --project LexFlow.Api
   ```
3. **Check:** `dotnet test` → 3 passed, 5 skipped. (Before step 2, two API tests fail with *"Connection string 'LexFlow' is missing"* — that is the fail-fast check in `Program.cs`.)
4. **Optional GUI:** VS Code extension "SQL Server (mssql)" → server `localhost,1433`, user `sa`, trust server certificate. Or the CLI inside the container:
   ```bash
   docker exec -it lexflow-sql /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -C -d LexFlow
   ```
5. **Write down (for the knowledge check):** Where exactly is `secrets.json` on disk? Why is `TrustServerCertificate=True` OK locally but not against AWS RDS?

**中文**

1. **启动 SQL Server**（在仓库根目录）。容器在 AI 验证时已经启动；以后用上面的命令启动，等 `docker compose ps` 显示 "healthy"（约 25 秒）。`sa` 密码在 `.env` 中（git-ignored）。想换成自己的密码：修改 `.env`，然后 `docker compose down -v && docker compose up -d`（`-v` 会删除数据 volume——密码只在 volume 首次创建时生效）。
2. **把连接字符串存入 user secrets**——由你自己完成（Chapter 1 薄弱点），命令见上方。
3. **检查**：`dotnet test` → 3 passed、5 skipped。（完成第 2 步之前，两个 API 测试会因 *"Connection string 'LexFlow' is missing"* 失败——这是 `Program.cs` 中的 fail-fast 检查。）
4. **可选 GUI**：VS Code 扩展 "SQL Server (mssql)"，或使用容器内的 sqlcmd（命令见上方）。
5. **记下来（knowledge check 会问）**：`secrets.json` 在磁盘上的具体位置？为什么 `TrustServerCertificate=True` 在本地可以，但连接 AWS RDS 时不行？

### Exercise 1 — Relationships and foreign keys / 关系与外键

**English**

- **Objective:** Make `Matter 1 ──< * MatterTask`, `Matter 1 ──< * Deadline` and `Matter 1 ──< * ActivityEvent` real relationships with real FKs.
- **Starting point:** `TODO(DEVELOPER): Chapter 2, Exercise 1` in the four entity classes under `backend/LexFlow.Domain/Entities/` and the four classes under `backend/LexFlow.Infrastructure/Persistence/Configurations/`.
- **Constraints:** Fluent API only (no attributes in Domain). Every relationship has an **explicit** `OnDelete(...)` with a one-line comment explaining your choice. Collection navigations must never be `null`.
- **Acceptance criteria:** After Exercise 4, `sys.foreign_keys` lists three FKs; inserting a task with a non-existent `MatterId` fails.
- **Testing:** Remove `Skip` from `SaveChanges_TaskWithUnknownMatterId_IsRejectedByForeignKey` in [SchemaConstraintTests.cs](../../backend/LexFlow.Tests/Infrastructure/SchemaConstraintTests.cs) (after Exercise 4).
- **Think about:** Is the relationship from `ActivityEvent` to `Matter` the same kind of data as a task? Should it be deleted the same way?

**中文**

- **目标**：让 `Matter 1 ──< * MatterTask`、`Matter 1 ──< * Deadline`、`Matter 1 ──< * ActivityEvent` 成为带真实 FK 的关系。
- **起点**：`Domain/Entities/` 下四个实体类和 `Persistence/Configurations/` 下四个配置类中的 `TODO(DEVELOPER): Chapter 2, Exercise 1`。
- **约束**：只用 Fluent API（Domain 中不写 attribute）；每个关系都要有 **显式** 的 `OnDelete(...)` 并写一行注释说明理由；collection navigation 永远不能为 `null`。
- **验收标准**：完成 Exercise 4 后，`sys.foreign_keys` 中有三个 FK；插入不存在的 `MatterId` 的 task 会失败。
- **测试**：（Exercise 4 之后）删除 `SchemaConstraintTests.cs` 中 `SaveChanges_TaskWithUnknownMatterId_IsRejectedByForeignKey` 的 `Skip`。
- **思考**：`ActivityEvent` 和 task 是同一类数据吗？删除方式应该一样吗？

### Exercise 2 — Unique `Matter.Reference` / 唯一约束

**English**

- **Objective:** The database rejects a second matter with the same `Reference`.
- **Starting point:** `TODO(DEVELOPER): Chapter 2, Exercise 2` in `MatterConfiguration.cs`.
- **Acceptance criteria:** The migration contains a unique index on `Reference`; a duplicate insert throws `DbUpdateException`.
- **Testing:** Remove `Skip` from `SaveChanges_DuplicateMatterReference_IsRejectedByUniqueIndex`.
- **Think about:** Why does `Reference` need `HasMaxLength` before it can be indexed? Is `"mat-1001"` a duplicate of `"MAT-1001"` in SQL Server? (Hint: collation.)

**中文**

- **目标**：数据库拒绝第二个相同 `Reference` 的 matter。
- **起点**：`MatterConfiguration.cs` 中的 `TODO(DEVELOPER): Chapter 2, Exercise 2`。
- **验收标准**：migration 中包含 `Reference` 上的唯一索引；重复插入抛出 `DbUpdateException`。
- **测试**：删除 `SaveChanges_DuplicateMatterReference_IsRejectedByUniqueIndex` 的 `Skip`。
- **思考**：为什么 `Reference` 必须先有 `HasMaxLength` 才能建索引？在 SQL Server 中 `"mat-1001"` 和 `"MAT-1001"` 算重复吗？（提示：collation。）

### Exercise 3 — Two meaningful indexes / 两个有意义的索引

**English**

- **Objective:** Add **at least two** indexes (besides the unique one and the automatic FK indexes) that support real LexFlow queries.
- **Starting point:** `TODO(DEVELOPER): Chapter 2, Exercise 3` in `MatterConfiguration.cs` (you may put indexes in any configuration class).
- **Constraints:** For each index, a one-line comment: *which query does it help, and why these columns in this order?* At least one should be a **composite** index, or explain why you didn't need one.
- **Acceptance criteria:** The indexes appear in the migration and in `sp_helpindex`; your comments name a concrete query (e.g. from the dashboard or Chapter 3's filters).
- **Testing:** Part C of [ch02-sql-practice.sql](ch02-sql-practice.sql) (statistics / execution plan).
- **Think about:** If you add a composite index that starts with `MatterId`, what happens to EF Core's automatic `IX_..._MatterId` index? (See D2.)

**中文**

- **目标**：添加 **至少两个** 支持真实 LexFlow 查询的索引（不包括唯一索引和自动生成的 FK 索引）。
- **起点**：`MatterConfiguration.cs` 中的 `TODO(DEVELOPER): Chapter 2, Exercise 3`（索引可以放在任何配置类中）。
- **约束**：每个索引写一行注释：*它帮助哪个查询？为什么是这些列、这个顺序？* 至少一个是 **复合索引**，或者说明为什么不需要。
- **验收标准**：索引出现在 migration 和 `sp_helpindex` 中；注释指出具体的查询（例如 dashboard 或 Chapter 3 的筛选）。
- **测试**：`ch02-sql-practice.sql` 的 Part C（statistics / 执行计划）。
- **思考**：如果添加以 `MatterId` 开头的复合索引，EF Core 自动生成的 `IX_..._MatterId` 索引会怎样？（见 D2。）

### Exercise 4 — Create, read and apply the migration / 创建、阅读并应用 migration

**English**

- **Objective:** Turn your model into a real database.
- **Steps:**
  1. `dotnet ef migrations add InitialSchema --project LexFlow.Infrastructure --startup-project LexFlow.Api --output-dir Persistence/Migrations`
  2. **Read** the generated `*_InitialSchema.cs`. Check: 4 tables, 3 FKs with your `onDelete`, your unique index, your indexes, column types (`varchar(32)`, `date`, `datetimeoffset`, `nvarchar(200)`).
  3. `dotnet ef migrations script ...` — read the SQL.
  4. `dotnet ef database update ...` — the seeder also runs.
  5. In SQL: `SELECT * FROM __EFMigrationsHistory;`, `SELECT COUNT(*) FROM Matters;` (expect 6), `sys.foreign_keys` (expect 3).
- **Acceptance criteria:** Database `LexFlow` exists with the schema and seed data. The migration files are in git.
- **Testing:** Now remove the remaining `Skip`s from `SchemaConstraintTests` — both tests pass.
- **If you need to change the model after applying:** add a **new** migration (or, since nothing is shared yet: `database update 0` → `migrations remove` → fix → add again). Write down which one you used and why.

**中文**

- **目标**：把模型变成真正的数据库。
- **步骤**：见上方 1–5。重点是第 2 步 **阅读** 生成的 migration：4 张表、3 个带你选择的 `onDelete` 的 FK、唯一索引、你的索引、列类型（`varchar(32)`、`date`、`datetimeoffset`、`nvarchar(200)`）。
- **验收标准**：`LexFlow` 数据库存在，包含表结构和种子数据；migration 文件已加入 git。
- **测试**：删除 `SchemaConstraintTests` 剩下的 `Skip`——两个测试都通过。
- **应用后需要修改模型怎么办**：添加一个 **新的** migration（或者，因为还没有共享：`database update 0` → `migrations remove` → 修改 → 重新添加）。记下你用了哪种方式以及原因。

### Exercise 5 — EF Core query: active matters with incomplete task counts / EF Core 查询

**English**

- **Objective:** Implement `GetActiveMattersWithIncompleteTaskCountsAsync`.
- **Starting point:** `TODO(DEVELOPER): Chapter 2, Exercise 5` in [MatterReportQueries.cs](../../backend/LexFlow.Infrastructure/Persistence/Queries/MatterReportQueries.cs). Contract: [IMatterReportQueries.cs](../../backend/LexFlow.Application/Interfaces/IMatterReportQueries.cs).
- **Constraints:** One LINQ query; counting happens in SQL; no loading of whole `MatterTask` entities; async + `CancellationToken`.
- **Acceptance criteria:** Active matters only; correct count of non-Completed tasks; `0` for a matter without tasks; ordered by `Reference`.
- **Testing:** Remove `Skip` from the three tests in [MatterReportQueriesTests.cs](../../backend/LexFlow.Tests/Infrastructure/MatterReportQueriesTests.cs). Against the seed data you can also check by hand: MAT-1001 → 2, MAT-1002 → 1, MAT-1004 → 2, MAT-1006 → 0.
- **Then:** copy the generated SQL into Part B of `ch02-sql-practice.sql`.
- **Think about:** Is your result tracked? Do you need `AsNoTracking()` here? Why do the tests use a **fresh** `DbContext` for Act?

**中文**

- **目标**：实现 `GetActiveMattersWithIncompleteTaskCountsAsync`。
- **起点**：`MatterReportQueries.cs` 中的 `TODO(DEVELOPER): Chapter 2, Exercise 5`；契约见 `IMatterReportQueries.cs`。
- **约束**：一个 LINQ 查询；计数在 SQL 中完成；不加载完整的 `MatterTask` 实体；异步 + `CancellationToken`。
- **验收标准**：只返回 Active 的 matter；未完成任务数正确；没有任务的 matter 返回 `0`；按 `Reference` 排序。
- **测试**：删除 `MatterReportQueriesTests.cs` 中三个测试的 `Skip`。也可以用种子数据手动检查：MAT-1001 → 2，MAT-1002 → 1，MAT-1004 → 2，MAT-1006 → 0。
- **然后**：把生成的 SQL 复制到 `ch02-sql-practice.sql` 的 Part B。
- **思考**：你的结果被跟踪了吗？这里需要 `AsNoTracking()` 吗？为什么测试的 Act 阶段使用 **新的** `DbContext`？

### Exercise 6 — Hand-written SQL / 手写 SQL

**English**

- **Objective:** Write SQL queries with JOIN, WHERE, GROUP BY and ORDER BY; compare with EF Core's SQL; observe an index.
- **Starting point:** [docs/learning/ch02-sql-practice.sql](ch02-sql-practice.sql) — Parts A, B, C.
- **Acceptance criteria:** Each query runs against the seeded database and returns what the comment above it describes (expected results are given). Part B has your notes on the differences. Part C has your before/after observation.

**中文**

- **目标**：编写包含 JOIN、WHERE、GROUP BY、ORDER BY 的 SQL；与 EF Core 生成的 SQL 对比；观察索引效果。
- **起点**：`ch02-sql-practice.sql` 的 Part A、B、C。
- **验收标准**：每个查询都能在种子数据库上运行，结果与注释描述一致（文件中给出了预期结果）；Part B 写下差异分析；Part C 写下前后对比观察。

### Task 7 — Git

**English:** Commit each exercise separately (e.g. `feat(db): configure matter relationships`, `feat(db): add InitialSchema migration`). The AI scaffold is uncommitted — commit it first as its own commit (`chore: scaffold Chapter 2 persistence`) so your work is separate. Before committing, check `git status`: `.env` must **not** appear.

**中文：** 每个练习单独 commit（例如 `feat(db): configure matter relationships`、`feat(db): add InitialSchema migration`）。AI 生成的脚手架尚未提交——先单独提交（`chore: scaffold Chapter 2 persistence`），这样你的工作是分开的。提交前检查 `git status`：`.env` **不能** 出现。

---

## G. Acceptance Criteria / 本章验收标准

| # | Criterion (English) | 标准（中文） | How to verify / 如何验证 |
|---|---|---|---|
| 1 | Schema created by a migration | 由 migration 创建表结构 | `dotnet ef database update` succeeds; `__EFMigrationsHistory` has `InitialSchema` |
| 2 | Relationships work | 关系生效 | 3 rows in `sys.foreign_keys`; FK test passes |
| 3 | Constraints work | 约束生效 | Unique test passes; `sp_helpindex 'dbo.Matters'` shows the unique index |
| 4 | Two+ meaningful indexes | 至少两个有意义的索引 | Visible in the migration with a justification comment |
| 5 | Query with EF Core | 用 EF Core 查询 | 3 `MatterReportQueriesTests` pass |
| 6 | Query with SQL | 用 SQL 查询 | `ch02-sql-practice.sql` Part A complete |
| 7 | LINQ vs SQL compared | 对比 LINQ 与 SQL | Part B notes |
| 8 | All checks | 所有检查 | `dotnet build`, `dotnet test` (8 passed, 0 skipped), `dotnet format --verify-no-changes` |
| 9 | Understanding | 理解 | Knowledge check: indexes (when they help/hurt), IQueryable vs IEnumerable, tracking, migrations, delete behaviour |

---

## H. Hints and Learning Resources / 提示与学习资源

### Level 1 hints (concepts only) / Level 1 概念提示

**English**

- **Ex1:** Look at D1/D2 — the shape is the same, the delete decision is yours. A navigation on *one* side is enough for EF Core, but having both makes later queries easier to read.
- **Ex2:** In SQL Server a unique constraint *is* an index. What does EF Core call it?
- **Ex3:** Start from queries, not columns. Which `WHERE` + `ORDER BY` will the dashboard run every page load?
- **Ex4:** If the migration looks wrong, don't edit it by hand — fix the model and regenerate.
- **Ex5:** You want SQL to do the counting. Which C# expression, inside a `Select`, does EF Core translate into a `COUNT` subquery? What happens to a `GroupBy` over the tasks table for a matter with no tasks?
- **Ex6:** For "including matters with zero tasks", re-read C4 (`LEFT JOIN`, `COUNT(*)` vs `COUNT(column)`, and where to put the status condition).

Need a Level 2 hint (pseudocode / steps) or Level 3 hint (partial code)? Tell me the exercise number.

**中文**

- **Ex1**：参考 D1/D2——结构相同，删除行为由你决定。EF Core 只需要 *一侧* 有 navigation，但两侧都有会让之后的查询更易读。
- **Ex2**：在 SQL Server 中 unique constraint *就是* 一个 index。EF Core 中叫什么？
- **Ex3**：从查询出发，而不是从列出发。dashboard 每次加载会执行哪些 `WHERE` + `ORDER BY`？
- **Ex4**：如果 migration 看起来不对，不要手动修改——修改模型后重新生成。
- **Ex5**：你希望由 SQL 计数。`Select` 中的哪种 C# 表达式会被 EF Core 翻译成 `COUNT` 子查询？对 task 表做 `GroupBy` 时，没有任务的 matter 会怎样？
- **Ex6**："包括没有任务的 matter"——重读 C4（`LEFT JOIN`、`COUNT(*)` vs `COUNT(column)`、状态条件放在哪里）。

需要 Level 2（伪代码 / 步骤）或 Level 3（部分实现）提示时，告诉我是哪个练习。

### Official documentation / 官方文档

- EF Core overview: https://learn.microsoft.com/ef/core/
- Creating a model / Fluent API: https://learn.microsoft.com/ef/core/modeling/
- Relationships: https://learn.microsoft.com/ef/core/modeling/relationships
- Cascade delete: https://learn.microsoft.com/ef/core/saving/cascade-delete
- Indexes: https://learn.microsoft.com/ef/core/modeling/indexes
- Value conversions (enum to string): https://learn.microsoft.com/ef/core/modeling/value-conversions
- Migrations: https://learn.microsoft.com/ef/core/managing-schemas/migrations/
- Applying migrations (production): https://learn.microsoft.com/ef/core/managing-schemas/migrations/applying
- Data seeding (`UseSeeding`): https://learn.microsoft.com/ef/core/modeling/data-seeding
- How queries work / client vs server evaluation: https://learn.microsoft.com/ef/core/querying/how-query-works
- Tracking vs no-tracking: https://learn.microsoft.com/ef/core/querying/tracking
- Transactions: https://learn.microsoft.com/ef/core/saving/transactions
- Safe storage of app secrets (user secrets): https://learn.microsoft.com/aspnet/core/security/app-secrets
- SQL Server indexes design guide: https://learn.microsoft.com/sql/relational-databases/sql-server-index-design-guide
- SQL Server in Docker: https://learn.microsoft.com/sql/linux/quickstart-install-connect-docker
