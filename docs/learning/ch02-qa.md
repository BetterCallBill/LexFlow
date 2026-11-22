# Chapter 2 — Q&A Notes / 问答笔记

> **English:** Questions asked while learning, with answers. Each answer has simple English first, then Chinese. Code is shown once.
>
> **中文：** 学习过程中提出的问题与解答。每个回答先是简单英文，然后是中文。代码只出现一次。

**Contents / 目录**

1. [Q1. `dotnet user-secret set <password>` fails — why? / 为什么 `dotnet user-secret set <密码>` 会失败？](#q1-dotnet-user-secret-set-password-fails--why--为什么-dotnet-user-secret-set-密码-会失败)
2. [Q2. What does `dotnet user-secrets set` actually do? / `dotnet user-secrets set` 到底做了什么？](#q2-what-does-dotnet-user-secrets-set-actually-do--dotnet-user-secrets-set-到底做了什么)
3. [Q3. What is a reference navigation? / 什么是 reference navigation？](#q3-what-is-a-reference-navigation--什么是-reference-navigation)
4. [Q4. What is a collection navigation, and how do I keep it from being null? / 什么是 collection navigation，如何让它不为 null？](#q4-what-is-a-collection-navigation-and-how-do-i-keep-it-from-being-null--什么是-collection-navigation如何让它不为-null)
5. [Q5. Plain-language glossary for Exercises 1–6 / 练习 1–6 概念速查](#q5-plain-language-glossary-for-exercises-16--练习-16-概念速查)
6. [Q6. How do I write the unique index, the extra indexes and the OnDelete comments? / 唯一索引、额外索引和 OnDelete 注释怎么写？](#q6-how-do-i-write-the-unique-index-the-extra-indexes-and-the-ondelete-comments--唯一索引额外索引和-ondelete-注释怎么写)
7. [Q7. In `HasIndex(m => new { m.Status, m.Reference })`, does the column order matter? / 复合索引的列顺序重要吗？](#q7-in-hasindexm--new--mstatus-mreference--does-the-column-order-matter--复合索引的列顺序重要吗)
8. [Q8. `SqlException: Login failed for user 'sa'` — why? / 为什么报 `Login failed for user 'sa'`？](#q8-sqlexception-login-failed-for-user-sa--why--为什么报-login-failed-for-user-sa)
9. [Q9. Exercise 5 step by step (guided, no answer) / Exercise 5 分步讲解（引导，不含答案）](#q9-exercise-5-step-by-step-guided-no-answer--exercise-5-分步讲解引导不含答案)

---

## Q1. `dotnet user-secret set <password>` fails — why? / 为什么 `dotnet user-secret set <密码>` 会失败？

```bash
# ❌ What was run
dotnet user-secret set <password>
# -> "Could not execute because the specified command or file was not found."

# ✅ Correct (from backend/)
dotnet user-secrets set "ConnectionStrings:LexFlow" \
  "Server=localhost,1433;Database=LexFlow;User Id=sa;Password=<from .env>;TrustServerCertificate=True" \
  --project LexFlow.Api
dotnet user-secrets list --project LexFlow.Api
```

**English**

Two mistakes:

1. **The command is `user-secrets` (plural).** When `dotnet` does not know a command, it looks for a tool called `dotnet-<command>`. There is no `dotnet-user-secret`, so you get "command not found".
2. **`set` takes a key and a value.** We store the **whole connection string** under the key `ConnectionStrings:LexFlow`, not only the password. `--project` tells the tool which project's `UserSecretsId` to use (it is in `LexFlow.Api.csproj`).

The `:` in the key means nesting. It is the same as `{ "ConnectionStrings": { "LexFlow": "..." } }` in JSON, and it is what `GetConnectionString("LexFlow")` reads. As an environment variable (AWS), the same key is `ConnectionStrings__LexFlow`.

Habit: never paste real secrets into chats, issues or logs. A local Docker password bound to `127.0.0.1` is low risk, but the habit matters.

**中文**

两个错误：

1. **命令是 `user-secrets`（复数）。** `dotnet` 遇到不认识的命令时，会去找名为 `dotnet-<命令>` 的工具；`dotnet-user-secret` 不存在，所以报 "command not found"。
2. **`set` 需要 key 和 value。** 我们把 **整条连接字符串** 存在 key `ConnectionStrings:LexFlow` 下，而不是只存密码。`--project` 指定使用哪个项目的 `UserSecretsId`（在 `LexFlow.Api.csproj` 中）。

key 中的 `:` 表示层级，等同于 JSON 中的 `{ "ConnectionStrings": { "LexFlow": "..." } }`，也正是 `GetConnectionString("LexFlow")` 读取的位置。作为环境变量（AWS）时，同一个 key 写成 `ConnectionStrings__LexFlow`。

习惯：真实的机密不要贴到聊天、issue 或日志中。绑定在 `127.0.0.1` 的本地 Docker 密码风险很低，但习惯很重要。

---

## Q2. What does `dotnet user-secrets set` actually do? / `dotnet user-secrets set` 到底做了什么？

```bash
dotnet user-secrets set "ConnectionStrings:LexFlow" "Server=...;..." --project LexFlow.Api
```

```json
// ~/.microsoft/usersecrets/604060f6-72ef-4a0f-926d-eb4704523f1e/secrets.json
{
  "ConnectionStrings:LexFlow": "Server=localhost,1433;Database=LexFlow;User Id=sa;Password=...;TrustServerCertificate=True"
}
```

```text
WebApplication.CreateBuilder()          <- in Development, adds user secrets as a configuration source
  -> Configuration.GetConnectionString("LexFlow")   <- reads "ConnectionStrings:LexFlow"
  -> AddInfrastructure(connectionString, ...)
  -> UseSqlServer(connectionString)
```

**English**

- `dotnet user-secrets` is the Secret Manager tool that ships with the .NET SDK.
- `set <key> <value>` writes one entry into `secrets.json` (created if missing). The file is in your home folder, **outside the repo**, so git never sees it. It is **not encrypted** — it only keeps secrets out of git.
- `--project LexFlow.Api` reads `<UserSecretsId>` from the `.csproj`. That id is the folder name, so each project has its own secrets.
- Connection string parts:
  - `Server=localhost,1433` — host and port (SQL Server uses a **comma** before the port).
  - `Database=LexFlow` — created by `dotnet ef database update` (Exercise 4).
  - `User Id=sa;Password=...` — SQL login. `sa` is the admin; OK locally only. Chapter 9 uses a least-privilege login.
  - `TrustServerCertificate=True` — `Microsoft.Data.SqlClient` encrypts and validates the server certificate by default. The Docker SQL Server uses a self-signed certificate, so validation would fail. Skipping validation is fine locally, but never against RDS (no protection from man-in-the-middle).
- Priority (later wins): `appsettings.json` → `appsettings.Development.json` → user secrets → environment variables → command line.
- Other commands: `list`, `remove "<key>"`, `clear` (all with `--project LexFlow.Api`).

**中文**

- `dotnet user-secrets` 是 .NET SDK 自带的 Secret Manager 工具。
- `set <key> <value>` 向 `secrets.json` 写入一条记录（不存在则创建）。文件在用户目录下、**仓库之外**，git 看不到它。它 **没有加密**——只是让机密不进入 git。
- `--project LexFlow.Api` 读取 `.csproj` 中的 `<UserSecretsId>`，这个 id 就是文件夹名，所以每个项目的 secrets 互相独立。
- 连接字符串各部分：
  - `Server=localhost,1433`——主机和端口（SQL Server 在端口前用 **逗号**）。
  - `Database=LexFlow`——由 `dotnet ef database update` 创建（Exercise 4）。
  - `User Id=sa;Password=...`——SQL 登录账号。`sa` 是管理员，只适合本地；Chapter 9 使用最小权限账号。
  - `TrustServerCertificate=True`——`Microsoft.Data.SqlClient` 默认加密并校验服务器证书。Docker 中的 SQL Server 使用自签名证书，校验会失败。本地跳过校验可以，但连接 RDS 时绝不能这样（无法防御中间人攻击）。
- 优先级（后者覆盖前者）：`appsettings.json` → `appsettings.Development.json` → user secrets → 环境变量 → 命令行。
- 其他命令：`list`、`remove "<key>"`、`clear`（都要加 `--project LexFlow.Api`）。

---

## Q3. What is a reference navigation? / 什么是 reference navigation？

```csharp
// Unrelated example (library domain), same as ch02-guide.md D1.
public class Book
{
    public int AuthorId { get; set; }            // (1) FK property: a real column
    public Author Author { get; set; } = null!;  // (2) reference navigation: ONE related object
}

public class Author
{
    public ICollection<Book> Books { get; set; } = new List<Book>();  // (3) collection navigation: MANY related objects
}
```

```ts
// TypeScript / Prisma analogy
type Book = {
  authorId: number;  // (1) the foreign key value
  author?: Author;   // (2) relation field, only filled when you `include` it
};
```

**English**

- A **reference navigation** is a property on an entity that points to **one** related entity (`book.Author`). A **collection navigation** points to **many** (`author.Books`).
- Navigations are **not columns**. Only the FK property (`AuthorId`) is stored. Navigations tell EF Core that a **relationship** exists — that is how EF Core knows to create the FK constraint. (With only `int MatterId` and no navigation or Fluent config, no FK is created.)
- They are **not loaded automatically**. `book.Author` is filled by `Include(...)` or when the author is already tracked by the same `DbContext`. Inside a `Select` projection, `b.Author.Name` becomes a SQL `JOIN` — no object is loaded.
- `= null!` on a required reference navigation tells the compiler "this won't be null when used". EF Core sets it on load. Common, accepted pattern.
- Having **both** the FK property and the navigation is convenient: set `AuthorId = 5` without loading the author, and still write readable queries with `b.Author`.
- Open questions for Exercise 1 (your decision): does each LexFlow child need a reference navigation? Should it be nullable?

**中文**

- **Reference navigation** 是实体上指向 **一个** 相关实体的属性（`book.Author`）。**Collection navigation** 指向 **多个**（`author.Books`）。
- Navigation **不是列**。只有 FK 属性（`AuthorId`）会存到数据库。Navigation 告诉 EF Core 存在一个 **关系**——EF Core 因此才会创建 FK 约束。（只有 `int MatterId`、没有 navigation 也没有 Fluent 配置时，不会创建 FK。）
- 它们 **不会自动加载**。`book.Author` 只有在 `Include(...)` 或该 author 已被同一个 `DbContext` 跟踪时才有值。在 `Select` 投影中，`b.Author.Name` 会变成 SQL `JOIN`——不加载对象。
- 必需的 reference navigation 上写 `= null!`，是告诉编译器"使用时不会是 null"，加载时由 EF Core 赋值。这是常见且被接受的写法。
- **同时** 拥有 FK 属性和 navigation 很方便：不加载 author 也能设置 `AuthorId = 5`，查询时又能用可读性好的 `b.Author`。
- 留给 Exercise 1 的问题（由你决定）：LexFlow 的每个子实体都需要 reference navigation 吗？应该可空吗？

---

## Q4. What is a collection navigation, and how do I keep it from being null? / 什么是 collection navigation，如何让它不为 null？

```csharp
// Unrelated example (library domain).
public class Author
{
    public ICollection<Book> Books { get; set; } = new List<Book>();  // collection navigation, never null
}

// Without an initializer:
var author = new Author { Name = "A. Writer" };
author.Books.Add(book);          // NullReferenceException — and compiler warning CS8618

// Initialised, but NOT loaded:
var loaded = await db.Authors.FirstAsync(a => a.Id == 1, ct);
var count = loaded.Books.Count;  // 0 — not because there are no books, but because nothing was Included
```

| Initializer / 初始化方式 | Note / 说明 |
|---|---|
| `= new List<Book>();` | Most common / 最常见 |
| `= [];` | C# 12 collection expression; creates a `List<T>` for `ICollection<T>` / C# 12 集合表达式，对 `ICollection<T>` 创建 `List<T>` |
| `= new HashSet<Book>();` | No duplicates, fast `Contains` / 不允许重复，`Contains` 快 |

**English**

- A **collection navigation** is a property on the **parent** that points to **many** children (`author.Books`). Like a reference navigation, it is **not a column** — the FK column lives in the child table. TS analogy: `books: Book[]` / Prisma `books Book[]`.
- Reference types default to `null`. Without an initializer, `author.Books.Add(...)` throws, and with nullable reference types enabled the compiler warns (CS8618).
- Initialise it (`= new List<T>()`, `= []` or `= new HashSet<T>()`) so it is **never null**. Use `ICollection<T>`: EF Core needs `Add` to attach loaded children ("fixup"). `IEnumerable<T>` would need a backing field (Chapter 6 topic).
- Don't make it nullable (`ICollection<T>?`): every caller must check for null, and null is ambiguous ("no children" or "not loaded"?).
- **Trap:** an empty collection does **not** mean "no rows in the database". Navigations are not loaded by default. Use `Include(...)`, or better, let SQL count inside a `Select` projection (`a.Books.Count()`).

**中文**

- **Collection navigation** 是 **父实体** 上指向 **多个** 子实体的属性（`author.Books`）。和 reference navigation 一样，它 **不是列**——FK 列在子表中。TS 类比：`books: Book[]` / Prisma `books Book[]`。
- 引用类型默认是 `null`。不初始化时，`author.Books.Add(...)` 会抛异常；开启 nullable reference types 后编译器还会警告（CS8618）。
- 初始化（`= new List<T>()`、`= []` 或 `= new HashSet<T>()`）让它 **永远不为 null**。类型用 `ICollection<T>`：EF Core 需要 `Add` 来挂载加载的子对象（"fixup"）。`IEnumerable<T>` 需要 backing field（Chapter 6 话题）。
- 不要写成可空（`ICollection<T>?`）：所有调用方都要判空，而且 null 含义不清（"没有子项"还是"没加载"？）。
- **陷阱：** 空集合 **不代表** 数据库里没有记录。navigation 默认不加载。用 `Include(...)`，或者更好的方式：在 `Select` 投影中让 SQL 计数（`a.Books.Count()`）。

---

## Q5. Plain-language glossary for Exercises 1–6 / 练习 1–6 概念速查

> English only, at the developer's request. Concepts only — no exercise answers. Examples use the unrelated Author/Book model.

### Ex1 — Explicit `OnDelete`

- **Delete behaviour** answers one question: *when a parent row is deleted, what happens to its child rows?*
- The main options:

  | Option | What happens to the children | Analogy |
  |---|---|---|
  | `Cascade` | Deleted together with the parent | The landlord demolishes the building; every flat goes with it |
  | `Restrict` / `NoAction` | The delete is **refused** while children exist | "You can't close the account while it still has money in it" |
  | `SetNull` | Children stay, their FK becomes `NULL` (FK must be nullable) | The author leaves; the books stay as "author unknown" |

- **Explicit** means you write `.OnDelete(DeleteBehavior.X)` yourself instead of relying on EF Core's convention (required FK → `Cascade`, optional FK → `ClientSetNull`). The behaviour may even end up the same; the point is that the **decision is visible and reviewed**, not a silent default.
- On SQL Server, `Restrict` and `NoAction` both become `ON DELETE NO ACTION` in the database.
- The comment you add should say *why*, in business terms (for example: "is this data worthless without its parent, or is it a record we must keep?").

### Ex2 — Unique constraint on `Matter.Reference`

- A **unique constraint** (in EF Core: a unique index) makes the **database** reject a second row with the same value. Analogy: two people can have the same name, but not the same passport number.
- An app-level check ("look it up first, then insert") is not enough on its own: two requests can both check, both see "free", and both insert (a **race condition**). The unique index is the final guard; the app check only gives a friendlier error message.
- Bonus: a unique index is also an index, so lookups by that column become fast.

### Ex3 — Two meaningful indexes

- An **index** is the index at the back of a book: instead of reading every page (a **scan**), you jump to the right page (a **seek**).
- **Meaningful** means it supports a real query: a column used in `WHERE`, `ORDER BY` or `JOIN`. "Index every column" is wrong.
- Every index has a cost: each `INSERT`/`UPDATE`/`DELETE` must also update it, and it uses disk space. Like a library: every new book also needs a new catalogue card.
- **Composite index** `(A, B)`: works like a phone book sorted by surname, then first name. It helps queries on `A`, or `A + B`, but not on `B` alone (the **leftmost prefix** rule).
- EF Core already creates an index on every FK column automatically. An index on the FK column alone is therefore not "yours" — think about what to add on top of that.
- The comment above each index must name the query it serves.

### Ex4 — The `InitialSchema` migration

- A **migration** is a "Git commit" for the database schema: a C# file describing how to go from the old schema to the new one.
- Three steps:
  1. **Create** — `dotnet ef migrations add InitialSchema ...` compares your model with the **model snapshot** and writes `Up()` (apply) and `Down()` (undo).
  2. **Read** — check the generated code: are the FKs, the `ON DELETE` actions, the unique index and your indexes all there, with the right column types? Generated code is code you must review.
  3. **Apply** — `dotnet ef database update ...` runs `Up()` and records the migration in the `__EFMigrationsHistory` table, so it never runs twice. (In LexFlow, the development seeder also runs at this step.)

### Ex5 — LINQ query in `MatterReportQueries`

- **LINQ** on an `IQueryable` is not run in C#. EF Core translates the whole expression into **one SQL query** and runs it when you call something like `ToListAsync(...)`. Analogy: you write the order in C#; EF Core translates it for the SQL Server kitchen.
- Use a **projection** (`Select` into the DTO) so SQL returns only the columns you need, and the counting happens **in SQL** — not by loading every task into memory and counting in C#.
- Pass the `CancellationToken` to the async call.
- **CS9113** ("Parameter 'db' is unread") means: the primary constructor receives `db`, but no code uses it yet. Like hiring a chef who has not cooked anything yet. When your query uses `db`, the warning disappears. It is an intentional TODO marker.

### Ex6 — Hand-written SQL and the index experiment

- **`JOIN`** connects rows from two tables through the FK.
  - `INNER JOIN`: only rows that have a match on both sides. A matter with no tasks disappears.
  - `LEFT JOIN`: keeps every row from the left table, even with no match (the right side is `NULL`).
- **`GROUP BY`** puts rows into buckets (for example, one bucket per author), then aggregates (`COUNT`, `SUM`) per bucket.
  - `COUNT(*)` counts rows; `COUNT(column)` skips `NULL`s. This matters with `LEFT JOIN`.
- **`WHERE` vs `HAVING`**: `WHERE` filters **rows before** grouping; `HAVING` filters **groups after** grouping. Analogy: `WHERE` is the bouncer at the door; `HAVING` checks which tables in the room have enough people. Logical order: `FROM/JOIN → WHERE → GROUP BY → HAVING → SELECT → ORDER BY`.
- **Comparing with EF Core's SQL**: same result, but EF Core may write a correlated subquery where you wrote `LEFT JOIN + GROUP BY`. Compare readability and how each handles a parent with zero children.
- **Index experiment**:
  - `SET STATISTICS IO ON` shows **logical reads** = the number of 8 KB data pages read. Fewer pages = less work.
  - `WITH (INDEX(0))` forces SQL Server to ignore nonclustered indexes and scan the table. Compare the two numbers.
  - Then think about the other side: what does that index cost on every `INSERT`?

---

## Q6. How do I write the unique index, the extra indexes and the OnDelete comments? / 唯一索引、额外索引和 OnDelete 注释怎么写？

> **English:** Asked after the first `InitialCreate` review. The migration had the three FKs, but no unique index, no extra indexes and no `OnDelete` comments. Each topic answers two questions: **What goes wrong without it?** and **How do I write it?** The examples use an unrelated **online shop** (Customer 1 ──< * Order 1 ──< * OrderLine). Map the ideas to LexFlow yourself.
>
> **中文：** 第一次 review `InitialCreate` 后提出。migration 里有三个 FK，但没有唯一索引、没有额外索引，`OnDelete` 也没有注释。每个知识点回答两个问题：**没有这个会有什么问题？** 和 **为了解决这个问题，可以怎么写？** 示例使用无关的 **网店** 领域（Customer 1 ──< * Order 1 ──< * OrderLine），请自己映射到 LexFlow。

The example entity / 示例实体：

```csharp
public class Order
{
    public int Id { get; set; }
    public required string OrderNumber { get; set; }   // "ORD-50001", business key
    public int CustomerId { get; set; }
    public OrderStatus Status { get; set; }             // Pending, Paid, Shipped, Cancelled
    public DateTimeOffset PlacedAt { get; set; }
    public int? CouponId { get; set; }                  // optional FK

    public Customer Customer { get; set; } = null!;
    public Coupon? Coupon { get; set; }
    public ICollection<OrderLine> Lines { get; set; } = [];
    public ICollection<OrderAuditEntry> AuditEntries { get; set; } = [];
}
```

---

### 1. Unique index / 唯一索引

#### What goes wrong without it? / 没有这个会有什么问题？

```csharp
// Service code — "check, then insert"
if (await db.Orders.AnyAsync(o => o.OrderNumber == request.OrderNumber, ct))
    throw new DuplicateOrderException();

db.Orders.Add(newOrder);
await db.SaveChangesAsync(ct);
```

```text
Request A: AnyAsync → false ┐
Request B: AnyAsync → false ┘  both checks run before either insert
Request A: INSERT ORD-50001  ✅
Request B: INSERT ORD-50001  ✅  ← duplicate in the database
```

**English**

- Two requests create `ORD-50001` at the same time. Both checks say "not found", so both insert.
- Now there are two `ORD-50001` rows. `SingleAsync` on the order number throws, and invoices and support can't tell the orders apart.
- A check in C# **cannot stop concurrent requests**. It only gives a friendly error message.

**中文**

- 两个请求同时创建 `ORD-50001`，两次检查都返回"不存在"，于是都插入成功。
- 数据库里出现两个 `ORD-50001`：按订单号 `SingleAsync` 会抛异常，发票和客服也分不清是哪一张订单。
- C# 里的检查 **挡不住并发**，它只能提供友好的错误提示。

#### How do I write it? / 为了解决这个问题，可以怎么写？

```csharp
// No two orders share an OrderNumber. Also the lookup for GET /orders/by-number/{number}.
builder.HasIndex(o => o.OrderNumber).IsUnique();
```

```csharp
// Generated migration
migrationBuilder.CreateIndex(
    name: "IX_Orders_OrderNumber",
    table: "Orders",
    column: "OrderNumber",
    unique: true);   // ← check this flag when reading the migration
```

**English**

- Now the **database** rejects the second insert: `DbUpdateException` (inner `SqlException` 2601). Chapter 3 turns it into `409 Conflict`.
- Keep **both**: the C# check gives a friendly message; the database constraint gives the guarantee.
- The column needs `HasMaxLength` first (`nvarchar(max)` cannot be an index key).
- The default collation is case-insensitive (CI), so `ord-50001` is a duplicate of `ORD-50001`.
- Composite unique: `HasIndex(p => new { p.StoreId, p.Sku }).IsUnique()`. On a nullable column, EF Core adds `WHERE [Col] IS NOT NULL` for you.

**中文**

- 现在由 **数据库** 拒绝第二次插入：抛出 `DbUpdateException`（内部是 `SqlException` 2601）。Chapter 3 会把它转换成 `409 Conflict`。
- 两者 **都要**：C# 检查给友好提示，数据库约束提供保证。
- 列必须先有 `HasMaxLength`（`nvarchar(max)` 不能作为索引键）。
- 默认 collation 不区分大小写（CI），所以 `ord-50001` 和 `ORD-50001` 算重复。
- 复合唯一：`HasIndex(p => new { p.StoreId, p.Sku }).IsUnique()`。可空列上，EF Core 会自动加 `WHERE [Col] IS NOT NULL`。

---

### 2. Meaningful indexes / 有意义的索引

#### What goes wrong without it? / 没有这个会有什么问题？

```sql
-- "My orders" page
SELECT * FROM Orders
WHERE CustomerId = 42
ORDER BY PlacedAt DESC;
```

**English**

- With 1 million orders and no suitable index, SQL Server **reads the whole table** (clustered index scan, thousands of 8 KB pages), then **sorts** the result in memory.
- More data → slower page. More users → more database CPU and IO.
- A badly chosen index doesn't help either:
  - **Wrong column order:** `(PlacedAt, CustomerId)` can't help `WHERE CustomerId = 42` — one customer's rows are spread across the whole index.
  - **Low selectivity alone:** an index on `Status` (4 values) is often ignored when `WHERE Status = 'Paid'` matches 30% of rows.
  - **Too many indexes:** every `INSERT`/`UPDATE`/`DELETE` must update all of them. Slower writes, more disk.

**中文**

- 100 万条订单又没有合适的索引时，SQL Server 只能 **从头读到尾**（clustered index scan，几万个 8 KB 页），读完还要在内存里 **再排序**。
- 数据越多越慢；用户越多，数据库 CPU 和 IO 越高。
- 索引选得不好也没用：
  - **列顺序错误**：`(PlacedAt, CustomerId)` 帮不了 `WHERE CustomerId = 42`——同一个 customer 的行分散在整个索引里。
  - **只给低选择性的列建索引**：`Status` 只有 4 个值，`WHERE Status = 'Paid'` 匹配 30% 的行时，optimizer 经常直接忽略这个索引。
  - **索引太多**：每次 `INSERT`/`UPDATE`/`DELETE` 都要更新所有索引，写入变慢，占用更多磁盘。

#### How do I write it? / 为了解决这个问题，可以怎么写？

```csharp
// Helps: customer "My orders" page — WHERE CustomerId = @id ORDER BY PlacedAt DESC.
// CustomerId first (equality), PlacedAt second (sort). Also replaces the automatic IX_Orders_CustomerId.
builder.HasIndex(o => new { o.CustomerId, o.PlacedAt });

// Helps: warehouse queue — WHERE Status = 'Paid' ORDER BY PlacedAt.
// Status alone has only 4 values (low selectivity); adding PlacedAt makes the index also deliver the sort.
builder.HasIndex(o => new { o.Status, o.PlacedAt });
```

```csharp
// Generated migration
migrationBuilder.CreateIndex(
    name: "IX_Orders_CustomerId_PlacedAt",
    table: "Orders",
    columns: new[] { "CustomerId", "PlacedAt" });

migrationBuilder.CreateIndex(
    name: "IX_Orders_Status_PlacedAt",
    table: "Orders",
    columns: new[] { "Status", "PlacedAt" });

// IX_Orders_CustomerId is gone: the composite index starts with CustomerId,
// so it already serves the FK (leftmost prefix).
```

**English**

- **Start from the query, not the column:**
  1. Write down a real query (a page, a filter, a dashboard card).
  2. Columns compared with `=` go **first**.
  3. Then the range (`<`, `>`, `BETWEEN`) or the `ORDER BY` column.
  4. Check the leftmost-prefix rule: can another query use this index too?
  5. Put the query in the comment above `HasIndex`.
- Result: SQL Server **jumps** to `CustomerId = 42` (index seek) and reads only a few pages. Those rows are already sorted by `PlacedAt`, so **no extra sort**.
- The comment always answers two questions: *which query does it help?* and *why these columns in this order?*

**中文**

- **从查询出发，而不是从列出发：**
  1. 写下一个真实查询（某个页面、筛选条件或 dashboard 卡片）。
  2. 用 `=` 比较的列放 **前面**。
  3. 然后是范围条件（`<`、`>`、`BETWEEN`）或 `ORDER BY` 的列。
  4. 检查最左前缀原则：别的查询能不能也用上这个索引？
  5. 把这个查询写进 `HasIndex` 上方的注释。
- 效果：SQL Server **直接跳到** `CustomerId = 42` 这一段（index seek），只读几页；这一段已经按 `PlacedAt` 排好序，**不需要再排序**。
- 注释固定回答两个问题：*它帮助哪个查询？* *为什么是这些列、这个顺序？*

---

### 3. Explicit `OnDelete` with a reason / 显式 `OnDelete` 并说明理由

#### What goes wrong without it? / 没有这个会有什么问题？

```csharp
// No OnDelete configured → EF Core default for a required FK is Cascade
db.Orders.Remove(order);
await db.SaveChangesAsync(ct);
// SQL Server also deletes every OrderAuditEntry of this order — silently.
```

**English**

- **Default behaviour may be wrong:** for a required relationship (non-nullable FK), EF Core uses `Cascade`. Deleting an order silently deletes its audit trail. No error, no warning, and the evidence is gone.
- **A choice with no reason is fragile:** if you write `.OnDelete(DeleteBehavior.Cascade)` with no comment:
  - a reviewer can't tell if it was deliberate or copy-pasted;
  - six months later someone changes it, and nobody knows why it was chosen;
  - in an interview, "why Cascade?" has no answer.

**中文**

- **默认行为可能不是你想要的**：必需关系（FK 不可空）时 EF Core 默认用 `Cascade`。删除订单会悄悄删掉它的审计记录——没有报错、没有警告，证据就没了。
- **有选择、没理由，很脆弱**：只写 `.OnDelete(DeleteBehavior.Cascade)`、不写注释的话：
  - review 的人分不清是 **故意** 选的还是复制粘贴的；
  - 半年后有人改掉它，没人知道当初为什么这么选；
  - 面试时被问"为什么用 Cascade"，答不上来。

#### How do I write it? / 为了解决这个问题，可以怎么写？

```csharp
builder.HasMany(o => o.Lines)
    .WithOne(l => l.Order)
    .HasForeignKey(l => l.OrderId)
    // Cascade: a line is part of its order and means nothing without it.
    .OnDelete(DeleteBehavior.Cascade);

builder.HasMany(o => o.AuditEntries)
    .WithOne(a => a.Order)
    .HasForeignKey(a => a.OrderId)
    // Restrict: audit entries are evidence; deleting an order must not silently erase its history.
    .OnDelete(DeleteBehavior.Restrict);

builder.HasOne(o => o.Coupon)
    .WithMany()
    .HasForeignKey(o => o.CouponId)
    // SetNull: retiring a coupon must not delete or block past orders.
    .OnDelete(DeleteBehavior.SetNull);
```

| Behaviour | When the parent is deleted / 删除父行时 | Use when / 适用场景 |
|---|---|---|
| `Cascade` | Children deleted too / 子行一起删除 | Child is part of the parent / 子行是父行的一部分 |
| `Restrict` | Delete **fails** while children exist (SqlException 547) / 有子行时 **删除失败** | Child is valuable (evidence, history) / 子行有价值（证据、历史） |
| `SetNull` | Child FK becomes `NULL` (FK must be nullable) / 子行 FK 变为 `NULL`（FK 必须可空） | Child can live alone / 子行可以独立存在 |

**English**

- Ask one question: **without the parent, does the child still have meaning or value?**
- Write `OnDelete` **explicitly** on every relationship, with a one-line reason.
- Choosing `Restrict` usually means the parent is never hard-deleted. Instead, its status changes to `Cancelled` / `Closed` (soft delete).

**中文**

- 问自己一句：**父行没了，子行还有意义、还有价值吗？**
- 每个关系都 **显式** 写 `OnDelete`，并用一行注释说明理由。
- 选 `Restrict` 通常意味着父行不会被真正删除（hard delete），而是把状态改成 `Cancelled` / `Closed`（soft delete）。

---

### 4. Lambda names and indentation / Lambda 命名和缩进

#### What goes wrong without it? / 没有这个会有什么问题？

```csharp
builder.HasMany(a => a.Lines)
.WithOne(b => b.Order)
.HasForeignKey(a => a.OrderId);
```

**English**

- The `a` on line 1 is an **Order**, but the `a` on line 3 is an **OrderLine**. One name, two entities, so it is easy to misread.
- If you misread it, you may point `HasForeignKey` at the wrong side. EF Core sometimes doesn't complain. It just builds a **strange schema**.
- With no indentation, you can't see which lines belong to one relationship.

**中文**

- 第 1 行的 `a` 是 **Order**，第 3 行的 `a` 却是 **OrderLine**。同一个名字指两种实体，很容易看混。
- 看混了就可能把 `HasForeignKey` 指错方向。EF Core 有时不会报错，而是生成一个 **奇怪的 schema**。
- 不缩进的话，看不出哪几行属于同一个关系配置。

#### How do I write it? / 为了解决这个问题，可以怎么写？

```csharp
builder.HasMany(o => o.Lines)       // o = Order
    .WithOne(l => l.Order)          // l = OrderLine
    .HasForeignKey(l => l.OrderId); // l again: the FK lives on the child
```

**English:** Use the entity's initial, and indent chained calls one level. You can see at a glance: the FK lives on `OrderLine` and points to `Order`.

**中文：** 用实体首字母命名，链式调用缩进一级。一眼就能看出：FK 在 `OrderLine` 上，指向 `Order`。

---

### 5. Whitespace and the format check / 空白和格式检查

#### What goes wrong without it? / 没有这个会有什么问题？

```text
Matter.cs(31,1): error WHITESPACE: Fix whitespace formatting.
InitialCreate.cs(1,1): error CHARSET: Fix file encoding.
```

**English**

- CI runs `dotnet format --verify-no-changes`. One whitespace problem → **the pipeline fails** and the PR can't merge.
- Different editor settings create "spaces only" diffs that hide the real change.
- In LexFlow: `Matter.cs` had spaces on blank lines and a missing blank line between `UpdatedAt` and `ActivityEvents`.

**中文**

- CI 会运行 `dotnet format --verify-no-changes`。一处空白问题 → **pipeline 失败**，PR 合不进去。
- 编辑器设置不同时，会产生很多"只改了空格"的 diff，真正的改动反而被淹没。
- 在 LexFlow 中：`Matter.cs` 的空行里有空格，`UpdatedAt` 和 `ActivityEvents` 之间少一个空行。

#### How do I write it? / 为了解决这个问题，可以怎么写？

```bash
cd backend
dotnet format                          # fixes whitespace in place
dotnet format --verify-no-changes      # what CI runs; no output = pass
```

```ini
# .editorconfig — EF Core generates migrations; don't format-check them
[**/Migrations/*.cs]
generated_code = true
```

**English**

- Let the tool fix your own code: run `dotnet format`.
- Don't hand-edit EF-generated migrations. The next migration would bring the same problems back. Mark them as generated code instead.

**中文**

- 自己写的代码让工具修：运行 `dotnet format`。
- EF 生成的 migration 不要手动改，下一次生成还会带来同样的问题。应该把它们标记为 generated code。

---

### Apply it to LexFlow / 应用到 LexFlow

**English**

1. Two lawyers create `MAT-1001` at the same time — what happens?
2. Dashboard "upcoming deadlines" and Chapter 3 "filter matters by status" — what are their `WHERE` and `ORDER BY`?
3. If someone deletes a matter, what should happen to its activity history?

Then: `migrations remove` → add the unique index, two indexes, `OnDelete` comments and better lambda names → `dotnet format` → `migrations add` → read `Up()`.

**中文**

1. 两个律师同时创建 `MAT-1001`，会发生什么？
2. Dashboard 的"即将到期的 deadline"和 Chapter 3 的"按状态筛选 matter"，各自的 `WHERE` 和 `ORDER BY` 是什么？
3. 如果有人删除了一个 matter，它的 activity history 应该怎么处理？

然后：`migrations remove` → 补上唯一索引、两个索引、`OnDelete` 注释和更好的 lambda 命名 → `dotnet format` → `migrations add` → 阅读 `Up()`。

---

## Q7. In `HasIndex(m => new { m.Status, m.Reference })`, does the column order matter? / 复合索引的列顺序重要吗？

**Yes. / 重要。** The order inside `new { ... }` becomes the index key order: `IX_Matters_Status_Reference`, `columns: new[] { "Status", "Reference" }`. / `new { ... }` 里的顺序就是索引键的顺序。

```text
(Status, Reference) — sorted by Status, then Reference   (Reference, Status) — sorted by Reference
┌──────────┬───────────┐                                  ┌───────────┬──────────┐
│ Active   │ MAT-1001  │ ┐                                │ MAT-1001  │ Active   │ ✓
│ Active   │ MAT-1002  │ │ one block, already in          │ MAT-1002  │ Active   │ ✓
│ Active   │ MAT-1005  │ ┘ Reference order → seek + stop  │ MAT-1003  │ Closed   │
│ Closed   │ MAT-1003  │                                  │ MAT-1004  │ OnHold   │
│ OnHold   │ MAT-1004  │                                  │ MAT-1005  │ Active   │ ✓ scattered → read everything
└──────────┴───────────┘                                  └───────────┴──────────┘
```

Query / 查询: `WHERE Status = 'Active' ORDER BY Reference`

| Index | What SQL Server does / SQL Server 怎么做 |
|---|---|
| `(Status, Reference)` | **Seek** to the `Active` block, read it in order, stop. No sort. / **Seek** 到 `Active` 那一段，按顺序读完就停，不用排序。 |
| `(Reference, Status)` | `Active` rows are spread across the whole index → **scan** everything. And since `Reference` is already unique, this index adds almost nothing beyond `IX_Matters_Reference`. / `Active` 的行分散在整个索引里 → 只能全部 **scan**。而且 `Reference` 本身已经唯一，这个索引和 `IX_Matters_Reference` 几乎重复。 |

**English**

- **Rule:** columns compared with `=` first, then the range or `ORDER BY` column.
- `(Status, Reference)` helps: `WHERE Status = @s`, `WHERE Status = @s ORDER BY Reference`, `WHERE Status = @s AND Reference = @r`.
- It does **not** help `WHERE Reference = @r` alone (leftmost-prefix rule) — the unique index `IX_Matters_Reference` covers that.
- `ASC`/`DESC` direction rarely matters for a single sort column: SQL Server can read an index backwards.

**中文**

- **规则**：用 `=` 比较的列放前面，然后是范围条件或 `ORDER BY` 的列。
- `(Status, Reference)` 能帮助：`WHERE Status = @s`、`WHERE Status = @s ORDER BY Reference`、`WHERE Status = @s AND Reference = @r`。
- 它 **帮不了** 单独的 `WHERE Reference = @r`（最左前缀原则）——这个查询由唯一索引 `IX_Matters_Reference` 负责。
- 只有一个排序列时，`ASC`/`DESC` 方向基本不重要：SQL Server 可以反向读取索引。

---

## Q8. `SqlException: Login failed for user 'sa'` — why? / 为什么报 `Login failed for user 'sa'`？

**English**

- **Root cause (verified 2026-11-20):** the password in the API's **user secrets** (`ConnectionStrings:LexFlow`) was different from the password SQL Server actually uses (`MSSQL_SA_PASSWORD` in `.env`). Login with the `.env` password worked; login with the user-secrets password failed. No `ConnectionStrings__LexFlow` environment variable was overriding it.
- The API, `dotnet ef` and the integration tests (`SqlServerTestDatabase`) all read the **same** user secret. Fix it once, and all three work.
- Fix: set the secret again, reading the password from `.env`, so you never type or paste it:

```bash
# from the repo root
PW=$(grep -E '^MSSQL_SA_PASSWORD=' .env | cut -d= -f2-)
dotnet user-secrets set "ConnectionStrings:LexFlow" \
  "Server=localhost,1433;Database=LexFlow;User Id=sa;Password=$PW;TrustServerCertificate=True" \
  --project backend/LexFlow.Api
unset PW
```

- Trap: SQL Server applies `MSSQL_SA_PASSWORD` **only when the data volume is first created**. If you change `.env` later, the container keeps the old password. Then either change the password with `ALTER LOGIN sa WITH PASSWORD = ...`, or run `docker compose down -v` (deletes all data) and start again.

**中文**

- **根本原因（2026-11-20 已验证）**：API 的 **user secrets**（`ConnectionStrings:LexFlow`）里的密码，和 SQL Server 实际使用的密码（`.env` 中的 `MSSQL_SA_PASSWORD`）不一致。用 `.env` 的密码登录成功，用 user secrets 的密码登录失败。也没有 `ConnectionStrings__LexFlow` 环境变量覆盖它。
- API、`dotnet ef` 和集成测试（`SqlServerTestDatabase`）读取的是 **同一个** user secret。修一次，三处都好。
- 修复：重新设置 secret，密码直接从 `.env` 读取，不用手动输入或粘贴（命令见上）。
- 陷阱：SQL Server **只在第一次创建数据卷时** 使用 `MSSQL_SA_PASSWORD`。之后再改 `.env`，容器仍然用旧密码。这时要么用 `ALTER LOGIN sa WITH PASSWORD = ...` 改密码，要么运行 `docker compose down -v`（会删除所有数据）重新开始。

---

## Q9. Exercise 5 step by step (guided, no answer) / Exercise 5 分步讲解（引导，不含答案）

**English**

1. **Build, don't run.** `db.Matters` is an `IQueryable`. `Where`, `OrderBy` and `Select` only *build* the query. `All`, `Any`, `Count`, `First` and `ToList` *run* it. `All(...)` asks "are **all** rows like this?" and returns a `bool`. It is not a filter; use `Where`.
2. **Filter** with the enum (`MatterStatus.Active`), not a string. The value converter turns it into `N'Active'` in SQL.
3. **Order** by `Reference`. This is easiest before `Select`, while you still have the entity.
4. **Project** with `Select` into `ActiveMatterSummaryDto`. It is a positional record, so pass the arguments in constructor order. For the count, use the **collection navigation** inside the projection, with the `Count` overload that takes a predicate. EF Core turns it into a correlated subquery. `COUNT` returns `0` when there are no rows, so no `(int?)` cast is needed (unlike `Max` in guide D3).
5. **Execute** with `ToListAsync(cancellationToken)`. It is an extension method in `Microsoft.EntityFrameworkCore`; without that `using`, it "does not exist". Make the method `async` and `await` the call. A `List<T>` can be returned as an `IReadOnlyList<T>`.
6. **See the SQL.** Keep the query in a local variable before executing it, then call `ToQueryString()` on it: in the debugger's Watch window, or on a temporary line you remove later. xUnit 2 does not show `Console.WriteLine` output.
7. **Test.** Remove the three `Skip`s, then run `dotnet test --filter MatterReportQueriesTests`.
8. **Think.** Is a DTO projection tracked? Do you need `AsNoTracking()`?

**中文**

1. **先构建，不执行。** `db.Matters` 是 `IQueryable`。`Where`、`OrderBy`、`Select` 只是 *构建* 查询；`All`、`Any`、`Count`、`First`、`ToList` 才会 *执行* 查询。`All(...)` 问的是"**所有**行都满足吗？"，返回 `bool`。它不是过滤，过滤要用 `Where`。
2. **过滤**用 enum（`MatterStatus.Active`），不要用字符串。value converter 会在 SQL 里把它变成 `N'Active'`。
3. **排序**按 `Reference`。在 `Select` 之前排最简单，因为那时手里还是实体。
4. **投影**：用 `Select` 生成 `ActiveMatterSummaryDto`。它是 positional record，参数要按构造函数的顺序传。计数时，在投影里用 **collection navigation** 加上带 predicate 的 `Count` 重载，EF Core 会把它翻译成相关子查询。没有行时 `COUNT` 返回 `0`，所以不需要 `(int?)` 转换（讲义 D3 的 `Max` 才需要）。
5. **执行**：用 `ToListAsync(cancellationToken)`。它是 `Microsoft.EntityFrameworkCore` 里的扩展方法，不加这个 `using` 就会"找不到"。方法要加 `async` 并 `await` 这个调用。`List<T>` 可以直接作为 `IReadOnlyList<T>` 返回。
6. **查看 SQL**：执行前先把查询存到一个局部变量，再对它调用 `ToQueryString()`。可以在调试器的 Watch 窗口里调用，也可以临时加一行代码，之后删掉。xUnit 2 不会显示 `Console.WriteLine` 的输出。
7. **测试**：删掉三个 `Skip`，然后运行 `dotnet test --filter MatterReportQueriesTests`。
8. **思考**：DTO 投影会被跟踪吗？需要 `AsNoTracking()` 吗？
