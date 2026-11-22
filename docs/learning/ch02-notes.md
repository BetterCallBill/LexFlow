# Chapter 2 — Relational Database Design and EF Core

> [!NOTE]
> **Status:** 🟡 **Learning / Coding** (started 2026-11-18) · **Last updated:** 2026-11-20
>
> **Where things stand:** the `InitialSchema` migration is created and applied to the local `LexFlow` database. The 5 Chapter 2 tests are still **skipped**. Exercise 5 is in progress; Exercise 6 and Task 7 are not started. See [Coding Tasks](#4-coding-tasks) for each exercise.
>
> This file is the single study file for Chapter 2. It combines [ch02-guide.md](ch02-guide.md) and [ch02-qa.md](ch02-qa.md). The SQL exercises stay in [ch02-sql-practice.sql](ch02-sql-practice.sql). A `ch02-summary.md` is written when the chapter is completed.

## Contents

1. [Goals](#1-goals)
2. [Core Concepts](#2-core-concepts)
3. [Small Code Examples](#3-small-code-examples)
4. [Coding Tasks](#4-coding-tasks)
5. [Q&A Notes](#5-qa-notes)
6. [Reference Links](#6-reference-links)

---

## 1. Goals

```mermaid
mindmap
  root((Chapter 2))
    Relational model
      Tables and keys
      One-to-many
      Normalisation
    Constraints
      NOT NULL
      UNIQUE
      FOREIGN KEY
    Indexes
      B-tree
      Seek vs scan
      Composite and leftmost prefix
    SQL
      JOIN and LEFT JOIN
      GROUP BY and HAVING
      Logical order
    EF Core
      DbContext and DbSet
      Fluent API
      Relationships and OnDelete
      Migrations
      LINQ to SQL
      Tracking
      Transactions
    Secrets
      User secrets
      Connection strings
```

After this chapter you can:

- [ ] Model a small domain as **tables, primary keys, foreign keys and one-to-many relationships**, and explain basic **normalisation**.
- [ ] Explain why **constraints** (NOT NULL, UNIQUE, FOREIGN KEY) belong in the database, not only in C# code.
- [ ] Explain how a **B-tree index** works, when it helps (seek) and when it only costs you.
- [ ] Write SQL with **JOIN, LEFT JOIN, WHERE, GROUP BY and ORDER BY**.
- [ ] Configure EF Core with a **DbContext**, **DbSet**s and the **Fluent API**, including relationships and delete behaviour.
- [ ] Create, read and apply **migrations**, and explain the model snapshot.
- [ ] Explain how **LINQ becomes SQL** (`IQueryable` vs `IEnumerable`).
- [ ] Explain **tracking vs `AsNoTracking`**, and when you need an explicit **transaction**.
- [ ] Keep a connection string out of git with **user secrets**.

> Boxes are ticked only after the knowledge check, not when the code exists.

**Why it matters:** most production incidents in CRUD systems are data problems — duplicate rows, orphan rows, slow queries, a migration that locks a big table. Common interview questions:

- "How would you design the tables for X? Where do the foreign keys go?"
- "What is an index? Why not index every column?"
- "INNER JOIN vs LEFT JOIN?"
- "What is the N+1 problem? How do you see the SQL EF Core runs?"
- "`IQueryable` vs `IEnumerable`?" / "What does `AsNoTracking` do?"
- "How do you deploy database changes safely?"

Interviewers want to see that you **think in sets and constraints**, not that you remember syntax.

---

## 2. Core Concepts

### 2.1 The local setup

```mermaid
flowchart LR
    subgraph Mac["💻 Your machine"]
        ENV[".env (git-ignored)<br/>MSSQL_SA_PASSWORD"] --> DC["🐳 docker compose"]
        US["🔐 user secrets<br/>ConnectionStrings:LexFlow"] --> API["🏢 LexFlow.Api"]
        US --> EF["🛠️ dotnet ef<br/>design time"]
        US --> TST["🧪 integration tests"]
    end
    DC --> SQL[("🗄️ SQL Server 2022<br/>lexflow-sql<br/>127.0.0.1:1433")]
    API --> SQL
    EF --> SQL
    TST -->|"throw-away database<br/>per test class"| SQL
```

- SQL Server runs in Docker (`compose.yaml`), bound to `127.0.0.1` only, with a named data volume.
- The `sa` password lives in `.env`. The **connection string** (which contains that password) lives in **user secrets**.
- The API, `dotnet ef` and the integration tests all read the **same** user secret. If it is wrong, all three fail with `Login failed for user 'sa'` (see Q8 in [Q&A Notes](#5-qa-notes)).

### 2.2 Relational modelling

```mermaid
erDiagram
    Matters ||--o{ MatterTasks : "has"
    Matters ||--o{ Deadlines : "has"
    Matters ||--o{ ActivityEvents : "has"

    Matters {
        int Id PK "IDENTITY"
        varchar32 Reference UK "business key, MAT-1001"
        nvarchar200 Title
        nvarchar200 ClientName "deliberate denormalisation"
        nvarchar32 Status "Active | OnHold | Closed"
        nvarchar32 Priority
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

- A **table** stores one kind of thing; a **row** is one instance; a **column** is one attribute with one type.
- A **primary key (PK)** identifies a row. LexFlow uses a **surrogate key** (`int Id`, `IDENTITY`). `Reference` is a **business key**: humans use it and it must be unique, but it is not the PK, because business keys can change (ADR-011).
- A **foreign key (FK)** is a column whose value must exist as a PK in another table.
- **One-to-many:** the FK always lives on the **"many"** side. Many-to-many needs a third "join" table.
- **Normalisation** = store each fact once. 1NF: one value per cell. 2NF/3NF: every non-key column depends on the key, the whole key and nothing but the key.
- `ClientName` is a plain column on `Matter`. A fully normalised design would have a `Clients` table. This is a **deliberate denormalisation** for the MVP — a good interview talking point.

### 2.3 Constraints — let the database protect the data

| Constraint | Meaning | In LexFlow |
|---|---|---|
| `NOT NULL` | The column must have a value | `Title`, `Reference`, `ClientName` … |
| `PRIMARY KEY` | Unique + not null; identifies the row | `Id` on every table |
| `UNIQUE` | No two rows share the value | `Matters.Reference` (Exercise 2) |
| `FOREIGN KEY` | The value must exist in the parent table | `MatterId` columns (Exercise 1) |
| `CHECK` | Any boolean rule on the row | Not used yet |

**Why in the database and not only in C#?**

```mermaid
sequenceDiagram
    participant A as Request A
    participant B as Request B
    participant DB as 🗄️ SQL Server
    A->>DB: Does MAT-2001 exist?
    B->>DB: Does MAT-2001 exist?
    DB-->>A: no
    DB-->>B: no
    A->>DB: INSERT MAT-2001
    DB-->>A: ✅ OK
    B->>DB: INSERT MAT-2001
    alt without a unique index
        DB-->>B: ✅ OK — duplicate stored 😱
    else with a unique index
        DB-->>B: ❌ error 2601 → DbUpdateException → 409 Conflict (Ch3)
    end
```

Application checks give a nice error message; database constraints give a **guarantee**. You want both. In SQL Server a unique constraint **is** a unique index, so EF Core configures it with `HasIndex(...).IsUnique()`.

### 2.4 Indexes

```mermaid
flowchart TD
    Root["🌳 Root page<br/>A–M | N–Z"] --> L1["Branch<br/>A–F | G–M"]
    Root --> L2["Branch<br/>N–S | T–Z"]
    L1 --> P1["Leaf: Active, MAT-1001 → row"]
    L1 --> P2["Leaf: Active, MAT-1002 → row"]
    L2 --> P3["Leaf: OnHold, MAT-1004 → row"]
    L2 --> P4["Leaf: ..."]
```

- An index is a **sorted copy of some columns** plus a pointer to the row, stored as a **B-tree**. Finding a value takes about log(n) steps instead of reading every row — like the index at the back of a book.
- **Clustered index:** the table itself is stored sorted by this key. One per table; by default the PK.
- **Nonclustered index:** a separate structure. You can have many.
- **Seek vs scan:** a *seek* jumps straight to the matching range; a *scan* reads everything. The query plan shows which one SQL Server chose.
- **Covering index:** if the index already contains every column the query needs, SQL Server never touches the table.
- **The cost:** every `INSERT`/`UPDATE`/`DELETE` must update every index. More disk, slower writes. Indexes on **low-selectivity** columns (a `bool` that is 50% true) are often ignored.
- EF Core **automatically creates an index on every FK column**. Your own indexes must serve real queries on top of that.
- With only a few seed rows, SQL Server may still choose a scan — reading 6 rows is cheaper than using an index. That is cost-based optimisation, not a bug.

#### Composite indexes and the leftmost-prefix rule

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

```mermaid
flowchart LR
    Q["📝 A real query<br/>WHERE … ORDER BY …"] --> E["1️⃣ Columns compared with =<br/>go FIRST"]
    E --> R["2️⃣ Then the range<br/>or ORDER BY column"]
    R --> P["3️⃣ Check the leftmost prefix:<br/>can other queries reuse it?"]
    P --> C["4️⃣ Write the query<br/>in a comment above HasIndex"]
```

- A composite index `(A, B)` is a phone book sorted by surname, then first name. It helps `WHERE A = …` and `WHERE A = … AND B = …`, but **not** `WHERE B = …` alone.
- If a composite index starts with an FK column, EF Core drops its automatic single-column FK index — the composite one already serves the FK.
- `ASC`/`DESC` rarely matters for one sort column: SQL Server can read an index backwards.

### 2.5 SQL — JOIN, GROUP BY and the logical order

```mermaid
flowchart LR
    F["FROM / JOIN"] --> W["WHERE"] --> G["GROUP BY"] --> H["HAVING"] --> S["SELECT"] --> O["ORDER BY"] --> T["OFFSET / FETCH (TOP)"]
```

This is the order SQL Server **processes** a query, not the order you write it. That is why you cannot use a `SELECT` alias in `WHERE`, and why `HAVING` (not `WHERE`) filters aggregates.

```mermaid
flowchart TB
    subgraph IJ["INNER JOIN — only matches"]
        direction LR
        m1["MAT-1001"] --- t1["task a"]
        m2["MAT-1002"] --- t2["task b"]
        m6["MAT-1006 ❌ dropped<br/>no tasks"]
    end
    subgraph LJ["LEFT JOIN — every left row"]
        direction LR
        n1["MAT-1001"] --- u1["task a"]
        n2["MAT-1002"] --- u2["task b"]
        n6["MAT-1006 ✅ kept"] --- u6["NULL"]
    end
```

- `INNER JOIN` keeps only rows that match on both sides. `LEFT JOIN` keeps **every row from the left table**, with `NULL`s when there is no match.
- `COUNT(*)` counts rows; `COUNT(column)` counts **non-NULL** values. After a `LEFT JOIN`, this decides whether a matter with no tasks shows `1` or `0`.
- **Classic trap:** a condition on the right-hand table in `WHERE` after a `LEFT JOIN` silently turns it back into an `INNER JOIN` (the `NULL` rows fail the condition). Put it in the `ON` clause.
- `WHERE` is the bouncer at the door (filters rows **before** grouping); `HAVING` checks which tables in the room have enough people (filters groups **after** grouping).

### 2.6 EF Core building blocks

| EF Core | What it is | TS/JS analogy |
|---|---|---|
| `DbContext` | A session with the database: change tracker + unit of work. **Scoped** (one per request). Not thread-safe. | A Prisma client, transaction-scoped |
| `DbSet<T>` | A queryable "table". `db.Matters.Where(...)` builds SQL | `prisma.matter` |
| Entity | A plain C# class mapped to a table | A Prisma model / TypeORM entity |
| Model | EF Core's in-memory description of tables, columns, keys | `schema.prisma` |
| Provider | Translates to one database dialect | Prisma's `provider = "sqlserver"` |

```mermaid
flowchart LR
    C1["1️⃣ Conventions<br/>Id → PK · string → nvarchar(max)<br/>navigation + XxxId → FK"] --> C2["2️⃣ Data annotations<br/>[MaxLength], [Required]"]
    C2 --> C3["3️⃣ Fluent API<br/>IEntityTypeConfiguration of T<br/>✅ LexFlow uses only this"]
    C3 --> M["🧠 The model"]
```

Each layer overrides the previous one. LexFlow uses the **Fluent API only**, so `LexFlow.Domain` has no EF Core dependency (ADR-002).

> [!IMPORTANT]
> EF Core discovers a relationship from **navigation properties** (or explicit Fluent configuration). A bare `int MatterId` with neither is **just an int** — no FK is created. The scaffold proved this: `sys.foreign_keys` was empty before Exercise 1.

### 2.7 Relationships and delete behaviour

```mermaid
classDiagram
    class Matter {
        int Id
        ICollection~MatterTask~ MatterTasks
    }
    class MatterTask {
        int Id
        int MatterId
        Matter Matter
    }
    Matter "1" --> "*" MatterTask : collection navigation
    MatterTask --> Matter : reference navigation + FK MatterId
```

- **Collection navigation** on the parent (`ICollection<MatterTask> MatterTasks`), **reference navigation** on the child (`Matter Matter`), **FK property** on the child (`int MatterId`).
- Non-nullable `int MatterId` → **required** relationship (`NOT NULL` FK). `int?` → optional.
- Fluent shape: `HasOne(...).WithMany(...).HasForeignKey(...)`, or the mirror `HasMany(...).WithOne(...)`. Configure each relationship **once**, from either side.

```mermaid
flowchart TD
    Q{"The parent row is deleted.<br/>Without the parent, does the child<br/>still have meaning or value?"}
    Q -->|"No — it is part of the parent"| CA["Cascade<br/>children deleted too"]
    Q -->|"Yes — it is evidence / history"| RE["Restrict / NoAction<br/>delete FAILS while children exist<br/>→ usually soft delete instead"]
    Q -->|"Yes — it can live alone"| SN["SetNull<br/>FK becomes NULL<br/>FK must be nullable"]
```

| Behaviour | Database effect | Use when |
|---|---|---|
| `Cascade` | Children are deleted too | Children have no meaning without the parent |
| `Restrict` / `NoAction` | Delete fails while children exist (SQL error 547). On SQL Server both become `ON DELETE NO ACTION` | Children are valuable; deletion must be deliberate |
| `SetNull` | FK set to `NULL` | The child can live alone |

- EF Core's default for a required relationship is `Cascade`. Writing `OnDelete(...)` **explicitly**, with a one-line reason, makes the decision visible and reviewable.
- SQL Server refuses **multiple cascade paths** to the same table — not a problem in LexFlow's star-shaped schema, but a common interview story.
- Think like a lawyer: if someone deletes a matter, should the **audit history** silently vanish? The MVP has no "delete matter" endpoint — what is the safest default?

### 2.8 Migrations

```mermaid
flowchart LR
    M["🧠 Current model<br/>entities + Fluent config"] --> D{"diff"}
    S["📸 Model snapshot<br/>LexFlowDbContextModelSnapshot.cs"] --> D
    D --> MG["📄 Migration<br/>Up() + Down()"]
    MG -->|"👀 READ IT"| U["dotnet ef database update"]
    U --> DB[("🗄️ Database")]
    U --> H["__EFMigrationsHistory<br/>records it ran"]
    MG --> S2["📸 Snapshot updated"]
```

```mermaid
stateDiagram-v2
    [*] --> ModelChanged: edit entities / configuration
    ModelChanged --> MigrationCreated: migrations add
    MigrationCreated --> ModelChanged: migrations remove (only if NOT applied)
    MigrationCreated --> Applied: database update
    Applied --> ModelChanged: next change → add a NEW migration
    Applied --> MigrationCreated: database update 0 + remove (local only, nothing shared)
```

- A **migration** is a C# class with `Up()` (apply) and `Down()` (undo). It is generated by **comparing the current model with the snapshot** — EF Core's memory of what the database looks like after all migrations.
- SQL Server records which migrations ran in `__EFMigrationsHistory`.
- `--project` = where the migrations live (Infrastructure). `--startup-project` = the app EF Core runs to get the `DbContext` and its configuration (Api — that is why user secrets work at design time).
- **Rules:** always read the generated migration before applying it. Never edit a migration that is already applied somewhere else — add a new one. Commit migrations; they are code.
- **Production (Chapter 9):** don't call `Migrate()` at startup with several instances. Prefer a reviewed SQL script (`--idempotent`) or a migration bundle run by the pipeline.
- In LexFlow, `dotnet ef database update` also runs the **development seeder** (`UseSeeding`).

### 2.9 LINQ → SQL: `IQueryable` vs `IEnumerable`

```mermaid
flowchart LR
    subgraph SERVER["🗄️ Runs in SQL Server"]
        Q1["db.Matters"] --> Q2[".Where(m => …)<br/>expression tree"] --> Q3[".Select(m => new Dto …)"]
    end
    Q3 -->|"ToListAsync()<br/>= materialise<br/>ONE SQL statement"| MEM["💻 C# memory<br/>List of Dto"]
    MEM --> L[".Where(...) here runs in C#<br/>on rows already downloaded"]
```

This is the most important concept of the chapter for a JavaScript developer.

- In JS, `array.filter(x => ...)` **runs immediately in memory**.
- In C#, `db.Matters.Where(m => ...)` returns an **`IQueryable<Matter>`**. The lambda is stored as an **expression tree** (data describing the code). Nothing hits the database yet — **deferred execution**.
- The query runs when you **materialise** it: `ToListAsync()`, `FirstOrDefaultAsync()`, `CountAsync()`, `AnyAsync()`, `foreach`. EF Core translates the whole tree into **one SQL statement**.
- After `.AsEnumerable()` or `.ToList()`, you have an **in-memory list**. Every later `.Where()` runs in C#.
- **Projection** with `Select` into a DTO fetches only the columns you need. Navigations inside `Select` (`m.Tasks.Count(...)`) become a subquery or join.
- If EF Core cannot translate something (your own C# method inside `Where`), it **throws** instead of silently running it in memory.
- **See the SQL:** `query.ToQueryString()` before executing, or the console log (`Microsoft.EntityFrameworkCore.Database.Command` is `Information` in Development).

#### The N+1 problem

```mermaid
sequenceDiagram
    participant App as 💻 App
    participant DB as 🗄️ SQL Server
    App->>DB: SELECT * FROM Matters (1 query)
    DB-->>App: 50 matters
    loop for each matter (lazy loading)
        App->>DB: SELECT * FROM MatterTasks WHERE MatterId = @id
        DB-->>App: tasks
    end
    Note over App,DB: 1 + 50 round trips 🐢<br/>Fix: a Select projection or Include → 1 query
```

### 2.10 Tracking vs `AsNoTracking`

```mermaid
stateDiagram-v2
    [*] --> Unchanged: query (tracked)
    [*] --> Added: db.Add(entity)
    Unchanged --> Modified: change a property
    Unchanged --> Deleted: db.Remove(entity)
    Added --> Unchanged: SaveChanges → INSERT
    Modified --> Unchanged: SaveChanges → UPDATE changed columns
    Deleted --> [*]: SaveChanges → DELETE
    [*] --> Detached: AsNoTracking / DTO projection
    Detached --> Detached: changes are ignored by SaveChanges
```

- By default, query results are **tracked**: the `DbContext` keeps a snapshot of original values and generates `UPDATE`s for what changed on `SaveChangesAsync()` (dirty checking).
- **`AsNoTracking()`**: no snapshot, faster, less memory — for **read-only** queries.
- **Projections into DTOs are never tracked.** `Select(m => new SomeDto(...))` is already "no tracking".
- Tracking gives **identity resolution**: the same row loaded twice in one context is the same C# object.
- Tracking + a long-lived context = memory growth and stale data — one reason `DbContext` is Scoped.

### 2.11 Transactions

```mermaid
sequenceDiagram
    participant S as 🌱 DevelopmentDataSeeder
    participant DB as 🗄️ SQL Server
    S->>DB: BEGIN TRANSACTION
    S->>DB: first SaveChanges — INSERT matters
    DB-->>S: IDENTITY ids generated
    S->>DB: second SaveChanges — INSERT tasks, deadlines, events using the ids
    alt both succeed
        S->>DB: COMMIT ✅
    else anything fails
        S->>DB: ROLLBACK — nothing is half-saved
    end
```

- **ACID:** Atomic, Consistent, Isolated, Durable.
- **One `SaveChangesAsync()` call is already a transaction.** Adding a matter + 3 tasks + 1 event in one context and saving once is atomic.
- You need an **explicit transaction** (`Database.BeginTransactionAsync()`) when you call `SaveChangesAsync()` **more than once** and the calls must succeed together, or when you mix EF Core with raw SQL. The seeder above is the example in this repo.
- Isolation levels (SQL Server default: `READ COMMITTED`) are a Chapter 6 topic.

### 2.12 Secrets and user secrets

```mermaid
flowchart LR
    CMD["dotnet user-secrets set<br/>ConnectionStrings:LexFlow …<br/>--project LexFlow.Api"] --> FILE["📄 ~/.microsoft/usersecrets/<br/>UserSecretsId/secrets.json<br/>OUTSIDE the repo · NOT encrypted"]
    FILE -->|"loaded only in Development"| CFG["⚙️ IConfiguration"]
    CFG --> GCS["GetConnectionString(LexFlow)"]
    GCS --> AI["AddInfrastructure(...)"]
    AI --> USE["UseSqlServer(connectionString)"]
```

- The connection string contains a password → it must **never** be in `appsettings*.json` (those are committed).
- **User secrets** = a JSON file outside the repo. The folder name is `<UserSecretsId>` from `LexFlow.Api.csproj`.
- Loaded **only in `Development`**, and **not encrypted** — they only keep secrets out of git.
- In AWS (Chapter 9) the same key comes from an environment variable: `ConnectionStrings__LexFlow`.
- The `sa` password itself lives in the git-ignored `.env` file that Docker Compose reads.

### 2.13 C# syntax in this chapter

| C# | TypeScript equivalent | Note |
|---|---|---|
| `public required string Title { get; set; }` | `title: string` | `required` = must be set in the object initializer |
| `string? Assignee` | `assignee?: string \| null` | Nullable reference type → `NULL` column |
| `DateOnly` | `"2026-11-18"` / Temporal `PlainDate` | Date without time → SQL `date` |
| `DateTimeOffset` | `Date` / ISO string with offset | An instant → SQL `datetimeoffset` |
| `enum MatterStatus { Active, … }` | `type MatterStatus = "Active" \| …` | Stored as a string here (ADR-012) |
| `m => m.Status == X` inside `IQueryable` | — | An expression tree, translated to SQL |
| `ICollection<T>` | `T[]` | Collection navigation type |
| `[a, b, c]` | `[a, b, c]` | C# 12 collection expression |
| `IReadOnlyList<T>` | `readonly T[]` | Read-only view of a list |

> [!CAUTION]
> **Pitfalls met in this chapter**
>
> 1. A bare `int MatterId` without navigation or Fluent config → no FK at all.
> 2. Checking for duplicates only in C# → a race condition lets duplicates in.
> 3. Indexing "just in case" → slower writes, often unused.
> 4. A composite index in the wrong column order → the query can't seek.
> 5. Calling `.ToList()` too early → filtering happens in C# on every row.
> 6. Synchronous LINQ like `db.Matters.All(...)` → runs a query immediately and blocks a thread.
> 7. Editing an applied migration → environments drift apart. Add a new one.
> 8. A wrong password in user secrets → `Login failed for user 'sa'` everywhere.

---

## 3. Small Code Examples

> These use unrelated domains (a **library** and an **online shop**). They show the shapes, not the LexFlow answers.

### 3.1 Entities with navigation properties

```csharp
public class Author
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public string? Country { get; set; }

    public ICollection<Book> Books { get; set; } = new List<Book>();  // collection navigation, never null
}

public class Book
{
    public int Id { get; set; }
    public required string Isbn { get; set; }
    public required string Title { get; set; }
    public int PublishedYear { get; set; }

    public int AuthorId { get; set; }            // FK property (non-nullable → required relationship)
    public Author Author { get; set; } = null!;  // reference navigation; EF Core fills it when loaded
}
```

`= null!` tells the compiler "trust me, this won't be null when used". EF Core sets it when you load or `Include` the author.

### 3.2 Fluent API: relationship, unique index, composite index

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

```csharp
// Generated migration (simplified)
migrationBuilder.CreateIndex("IX_Books_Isbn", "Books", "Isbn", unique: true);
migrationBuilder.CreateIndex("IX_Books_AuthorId_PublishedYear", "Books", new[] { "AuthorId", "PublishedYear" });
// No IX_Books_AuthorId: the composite index starts with AuthorId (leftmost prefix).
```

### 3.3 Three delete behaviours side by side (online shop)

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

### 3.4 Indexes chosen from queries (online shop)

```csharp
// Helps: customer "My orders" page — WHERE CustomerId = @id ORDER BY PlacedAt DESC.
// CustomerId first (equality), PlacedAt second (sort). Also replaces the automatic IX_Orders_CustomerId.
builder.HasIndex(o => new { o.CustomerId, o.PlacedAt });

// Helps: warehouse queue — WHERE Status = 'Paid' ORDER BY PlacedAt.
// Status alone has only 4 values (low selectivity); adding PlacedAt makes the index also deliver the sort.
builder.HasIndex(o => new { o.Status, o.PlacedAt });
```

### 3.5 A LINQ projection and its SQL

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

`Where`/`OrderBy` become `WHERE`/`ORDER BY`; the navigation `a.Books.Max(...)` becomes a **correlated subquery**; only two columns are selected; nothing is tracked (it's a DTO). One round trip.

### 3.6 Tracking in action

```csharp
var author = await db.Authors.FirstAsync(a => a.Id == 1, ct);   // tracked
author.Country = "NZ";
await db.SaveChangesAsync(ct);   // UPDATE [Authors] SET [Country] = @p0 WHERE [Id] = @p1 — only the changed column

var readOnly = await db.Authors.AsNoTracking().FirstAsync(a => a.Id == 1, ct);
readOnly.Country = "UK";
await db.SaveChangesAsync(ct);   // does nothing: the context doesn't know this object
```

### 3.7 `IQueryable` vs early `ToList`

```csharp
// SQL does the filtering: WHERE [m].[Status] = 'Active'
var active = await db.Matters.Where(m => m.Status == MatterStatus.Active).ToListAsync(ct);

// Downloads EVERY matter, then filters in memory. Works, but slow on a big table.
var activeSlow = (await db.Matters.ToListAsync(ct)).Where(m => m.Status == MatterStatus.Active).ToList();
```

### 3.8 Inspect the database yourself

```sql
-- Which indexes does a table have?
EXEC sp_helpindex 'dbo.Matters';

-- Which foreign keys exist, and what do they do on delete?
SELECT name, OBJECT_NAME(parent_object_id) AS child_table, delete_referential_action_desc
FROM sys.foreign_keys;

-- Which migrations ran?
SELECT * FROM __EFMigrationsHistory;

-- How much work did a query do? Look at "logical reads" in the Messages output.
SET STATISTICS IO ON;
```

---

## 4. Coding Tasks

> Snippets are the real code in the repository on 2026-11-20. Comments starting with `// ←` are study notes added here.

| # | Task | Status | Tests |
|---|---|---|---|
| F0 | Setup: SQL Server + user secrets | ✅ Done (the secret was fixed after a login failure — see Q8 in [Q&A Notes](#5-qa-notes)) | — |
| Ex1 | Relationships and foreign keys | 🟡 **Implemented** — 3 FKs in the applied migration. Pending: a one-line `OnDelete` reason for each relationship; renaming `a`/`b` lambdas | ⏸️ Skipped |
| Ex2 | Unique `Matter.Reference` | 🟡 **Implemented** by AI at the developer's explicit request (2026-11-20) — the developer must still explain it | ⏸️ Skipped |
| Ex3 | Two meaningful indexes | 🟡 **Implemented** by AI at the developer's explicit request (2026-11-20) — three indexes | ⏸️ Skipped |
| Ex4 | Create, read and apply the migration | 🟡 `InitialSchema` created and applied. Pending: remove the `Skip`s and run the tests | ⏸️ Skipped |
| Ex5 | EF Core query: active matters + incomplete task counts | 🟡 In progress | ⏸️ Skipped (3) |
| Ex6 | Hand-written SQL | ⬜ Not started | — |
| Task 7 | Git commits | ⬜ Not started (Chapter 2 work is uncommitted) | — |

```mermaid
flowchart LR
    F0["F0<br/>setup"] --> E1["Ex1<br/>relationships"]
    E1 --> E2["Ex2<br/>unique"]
    E2 --> E3["Ex3<br/>indexes"]
    E3 --> E4["Ex4<br/>migration"]
    E4 --> E5["Ex5<br/>LINQ query"]
    E4 --> E6["Ex6<br/>SQL"]
    E5 --> T7["Task 7<br/>commits"]
    E6 --> T7
    classDef done fill:#d1fae5,stroke:#059669,color:#064e3b
    classDef partial fill:#fef3c7,stroke:#d97706,color:#78350f
    classDef todo fill:#f1f5f9,stroke:#94a3b8,color:#334155
    class F0 done
    class E1,E2,E3,E4,E5 partial
    class E6,T7 todo
```

### F0 — Setup

```bash
# From the repo root
docker compose up -d
docker compose ps                      # wait for "healthy"

# Store the connection string, reading the password from .env (never type or paste it)
PW=$(grep -E '^MSSQL_SA_PASSWORD=' .env | cut -d= -f2-)
echo "length: ${#PW}"                  # 0 means .env was not found — stop
dotnet user-secrets set "ConnectionStrings:LexFlow" \
  "Server=localhost,1433;Database=LexFlow;User Id=sa;Password=$PW;TrustServerCertificate=True" \
  --project backend/LexFlow.Api
unset PW
```

`TrustServerCertificate=True` skips certificate validation. It is fine for the self-signed Docker certificate, but **never** against AWS RDS (no protection from man-in-the-middle).

### Ex1 — Relationships and foreign keys

**Objective:** make `Matter 1 ──< * MatterTask`, `Matter 1 ──< * Deadline` and `Matter 1 ──< * ActivityEvent` real relationships. **Constraints:** Fluent API only; an explicit `OnDelete(...)` **with a one-line reason**; collection navigations never `null`.

```csharp
// Matter.cs — collection navigations, initialised so they are never null
public ICollection<ActivityEvent> ActivityEvents { get; set; } = [];
public ICollection<MatterTask> MatterTasks { get; set; } = [];
public ICollection<Deadline> Deadlines { get; set; } = [];

// MatterTask.cs (same shape in Deadline and ActivityEvent)
public int MatterId { get; set; }              // ← FK column
public Matter Matter { get; set; } = null!;    // ← reference navigation
```

```csharp
// MatterConfiguration.cs — current code
builder.HasMany(a => a.MatterTasks)            // ← TODO: rename a/b to m/t
.WithOne(b => b.Matter)                        // ← TODO: indent the chained calls
.HasForeignKey(a => a.MatterId)                // ← this "a" is the CHILD, not the Matter
.OnDelete(DeleteBehavior.Cascade);             // ← TODO: one-line reason

builder.HasMany(a => a.ActivityEvents)
.WithOne(b => b.Matter)
.HasForeignKey(a => a.MatterId)
.OnDelete(DeleteBehavior.Cascade);             // ← TODO: audit history — Cascade or Restrict? Decide and explain

builder.HasMany(a => a.Deadlines)
.WithOne(b => b.Matter)
.HasForeignKey(a => a.MatterId)
.OnDelete(DeleteBehavior.Cascade);             // ← TODO: one-line reason
```

**Acceptance:** 3 rows in `sys.foreign_keys`; `SaveChanges_TaskWithUnknownMatterId_IsRejectedByForeignKey` passes.

### Ex2 — Unique `Matter.Reference`

> [!NOTE]
> Written by AI at the developer's explicit request. Recorded as such in [progress.md](progress.md).

```csharp
// MatterConfiguration.cs
builder.Property(m => m.Reference)
    .HasMaxLength(32)          // ← needed first: nvarchar(max) cannot be an index key
    .IsUnicode(false);         // ← varchar(32): references are ASCII

// Two requests can both pass a "does MAT-1001 exist?" check and both insert.
// Only a unique index stops the second insert (DbUpdateException, SQL error 2601;
// Chapter 3 maps it to 409 Conflict). It also serves lookups by Reference.
// The default collation is case-insensitive, so "mat-1001" is a duplicate of "MAT-1001".
builder.HasIndex(m => m.Reference).IsUnique();
```

**Acceptance:** the migration contains `IX_Matters_Reference` with `unique: true`; `SaveChanges_DuplicateMatterReference_IsRejectedByUniqueIndex` passes.

### Ex3 — Meaningful indexes

> [!NOTE]
> Written by AI at the developer's explicit request. Be ready to explain each choice in the knowledge check.

| Index | Columns | Query it serves | Why this shape |
|---|---|---|---|
| `IX_Matters_Status_Reference` | `Status`, `Reference` | `WHERE Status = 'Active' ORDER BY Reference` (Ex5 report, Ch3 status filter) | Equality first, sort second → seek, no sort. `Status` alone is too unselective |
| `IX_MatterTasks_MatterId_Status` | `MatterId`, `Status` | Incomplete tasks of a matter (Ex5 count, Ch6 close rule) | Seek to one matter; `Status` in the key → count from the index alone. **Replaces** `IX_MatterTasks_MatterId` |
| `IX_Deadlines_DueDate` | `DueDate` | Dashboard overdue / upcoming deadlines across **all** matters | Range + sort on one column; the FK index on `MatterId` can't help |

```csharp
// MatterConfiguration.cs — index 1 of 3 (composite)
builder.HasIndex(m => new { m.Status, m.Reference });

// MatterTaskConfiguration.cs — index 2 of 3 (composite, starts with the FK)
builder.HasIndex(t => new { t.MatterId, t.Status });

// DeadlineConfiguration.cs — index 3 of 3 (single column)
builder.HasIndex(d => d.DueDate);
```

### Ex4 — Create, read and apply the migration

```bash
# From backend/
dotnet ef migrations add InitialSchema --project LexFlow.Infrastructure --startup-project LexFlow.Api --output-dir Persistence/Migrations
dotnet ef migrations script            --project LexFlow.Infrastructure --startup-project LexFlow.Api   # read the SQL
dotnet ef database update              --project LexFlow.Infrastructure --startup-project LexFlow.Api   # also seeds dev data
```

```csharp
// 20261120035305_InitialSchema.cs — the part to check (excerpt)
migrationBuilder.CreateIndex(name: "IX_ActivityEvents_MatterId", table: "ActivityEvents", column: "MatterId");
migrationBuilder.CreateIndex(name: "IX_Deadlines_DueDate",       table: "Deadlines",      column: "DueDate");
migrationBuilder.CreateIndex(name: "IX_Deadlines_MatterId",      table: "Deadlines",      column: "MatterId");
migrationBuilder.CreateIndex(name: "IX_Matters_Reference",       table: "Matters",        column: "Reference", unique: true);
migrationBuilder.CreateIndex(name: "IX_Matters_Status_Reference", table: "Matters",       columns: new[] { "Status", "Reference" });
migrationBuilder.CreateIndex(name: "IX_MatterTasks_MatterId_Status", table: "MatterTasks", columns: new[] { "MatterId", "Status" });
// ← no IX_MatterTasks_MatterId: the composite index starts with MatterId
// ← all three foreign keys: onDelete: ReferentialAction.Cascade
```

**Review checklist:**

- [x] 4 tables with the right column types (`varchar(32)`, `nvarchar(200)`, `date`, `datetimeoffset`)
- [x] 3 FKs with `onDelete`
- [x] The unique index on `Reference`
- [x] The extra indexes
- [x] Applied: `__EFMigrationsHistory` contains `20261120035305_InitialSchema`
- [ ] `SchemaConstraintTests` un-skipped and passing

> [!TIP]
> **What happened on the way:** the first migration (`InitialCreate`) had the FKs but no unique index and no extra indexes. Because it was **not applied yet**, the fix was `migrations remove` → change the model → `migrations add` again. After a migration is applied and shared, always add a **new** migration instead.

### Ex5 — EF Core query (in progress)

**Objective:** implement `GetActiveMattersWithIncompleteTaskCountsAsync` in `backend/LexFlow.Infrastructure/Persistence/Queries/MatterReportQueries.cs`.

```csharp
// The contract (AI scaffold) — Application layer
public interface IMatterReportQueries
{
    /// Every matter with status Active, ordered by Reference, each with the count of its
    /// tasks that are not Completed (0 when the matter has no tasks).
    Task<IReadOnlyList<ActiveMatterSummaryDto>> GetActiveMattersWithIncompleteTaskCountsAsync(
        CancellationToken cancellationToken);
}

public sealed record ActiveMatterSummaryDto(
    int Id, string Reference, string Title, string ClientName,
    MatterPriority Priority, int IncompleteTaskCount);
```

| Rule | Why |
|---|---|
| **One** LINQ query, executed with an `...Async` method | One round trip; no blocked thread |
| Counting happens **in SQL** | Don't load `MatterTask` entities into memory |
| Pass `cancellationToken` on | Cancel the SQL when the request is aborted |
| Copy the generated SQL into Part B of `ch02-sql-practice.sql` | Compare LINQ with hand-written SQL |

**Expected with the seed data:** MAT-1001 → 2, MAT-1002 → 1, MAT-1004 → 2, MAT-1006 → 0.

**Hints (Level 1):** which C# expression, inside a `Select`, does EF Core translate into a `COUNT` subquery? What happens to a `GroupBy` over the tasks table for a matter with no tasks? Is your result tracked — do you need `AsNoTracking()`?

**Acceptance:** the three `MatterReportQueriesTests` pass after removing their `Skip`.

### Ex6 — Hand-written SQL (not started)

Open [ch02-sql-practice.sql](ch02-sql-practice.sql):

| Part | What you write | Expected |
|---|---|---|
| A1 | Active matters with incomplete task counts, **including zero** | MAT-1001 = 2, MAT-1002 = 1, MAT-1004 = 2, MAT-1006 = 0 |
| A2 | Deadlines due in the next 14 days for matters that are not Closed | 2 rows |
| A3 | Overdue deadlines with days overdue, most overdue first | 2 rows |
| B | Paste EF Core's SQL from Ex5 and compare | Your notes |
| C | Index experiment with `SET STATISTICS IO ON` and `WITH (INDEX(0))` | Before/after logical reads |

### Task 7 — Git

Commit the AI scaffold first (`chore: scaffold Chapter 2 persistence`), then each exercise separately (`feat(db): configure matter relationships`, `feat(db): add InitialSchema migration`, …). Check `git status` first — `.env` must **not** appear.

### Chapter acceptance criteria

| # | Criterion | How to verify | Now |
|---|---|---|---|
| 1 | Schema created by a migration | `__EFMigrationsHistory` has `InitialSchema` | ✅ |
| 2 | Relationships work | 3 rows in `sys.foreign_keys`; FK test passes | 🟡 test skipped |
| 3 | Constraints work | Unique test passes; `sp_helpindex 'dbo.Matters'` | 🟡 test skipped |
| 4 | Two+ meaningful indexes | In the migration, with a justification comment | ✅ |
| 5 | Query with EF Core | 3 `MatterReportQueriesTests` pass | ⬜ |
| 6 | Query with SQL | `ch02-sql-practice.sql` Part A | ⬜ |
| 7 | LINQ vs SQL compared | Part B notes | ⬜ |
| 8 | All checks | `dotnet build`, `dotnet test` (8 passed, 0 skipped), `dotnet format --verify-no-changes` | ⬜ |
| 9 | Understanding | Knowledge check | ⬜ |

---

## 5. Q&A Notes

<details>
<summary><strong>Q1. <code>dotnet user-secret set &lt;password&gt;</code> fails — why?</strong></summary>

```bash
# ❌ What was run
dotnet user-secret set <password>
# -> "Could not execute because the specified command or file was not found."

# ✅ Correct (from backend/)
dotnet user-secrets set "ConnectionStrings:LexFlow" "Server=...;Password=...;..." --project LexFlow.Api
```

1. **The command is `user-secrets` (plural).** `dotnet` looks for a tool called `dotnet-<command>`; `dotnet-user-secret` does not exist.
2. **`set` takes a key and a value.** Store the **whole connection string** under `ConnectionStrings:LexFlow`, not only the password. `--project` picks the project's `UserSecretsId`.

The `:` in the key means nesting — the same as `{ "ConnectionStrings": { "LexFlow": "..." } }`. As an environment variable it is `ConnectionStrings__LexFlow`. Habit: never paste real secrets into chats, issues or logs.

</details>

<details>
<summary><strong>Q2. What does <code>dotnet user-secrets set</code> actually do?</strong></summary>

```json
// ~/.microsoft/usersecrets/<UserSecretsId>/secrets.json
{
  "ConnectionStrings:LexFlow": "Server=localhost,1433;Database=LexFlow;User Id=sa;Password=...;TrustServerCertificate=True"
}
```

| Part | Meaning |
|---|---|
| `Server=localhost,1433` | Host and port — SQL Server uses a **comma** before the port |
| `Database=LexFlow` | Created by `dotnet ef database update` |
| `User Id=sa;Password=...` | SQL login. `sa` is the admin — local only; Chapter 9 uses a least-privilege login |
| `TrustServerCertificate=True` | Skip certificate validation — fine for Docker's self-signed cert, never for RDS |

Other commands: `list`, `remove "<key>"`, `clear` (all with `--project LexFlow.Api`).

</details>

<details>
<summary><strong>Q3. What is a reference navigation?</strong></summary>

```csharp
public class Book
{
    public int AuthorId { get; set; }            // (1) FK property: a real column
    public Author Author { get; set; } = null!;  // (2) reference navigation: ONE related object
}
```

- A **reference navigation** points to **one** related entity (`book.Author`). It is **not a column** — only `AuthorId` is stored. It tells EF Core a relationship exists.
- It is **not loaded automatically**: `Include(...)` fills it, or it is already tracked. Inside a `Select`, `b.Author.Name` becomes a SQL `JOIN`.
- Having **both** the FK property and the navigation is convenient: set `AuthorId = 5` without loading the author, and still write readable queries.
- TS/Prisma analogy: `authorId: number` + `author?: Author` (filled only when you `include` it).

</details>

<details>
<summary><strong>Q4. What is a collection navigation, and how do I keep it from being null?</strong></summary>

```csharp
public ICollection<Book> Books { get; set; } = new List<Book>();  // or = [];  or = new HashSet<Book>();

var author = new Author { Name = "A. Writer" };
author.Books.Add(book);          // without an initializer: NullReferenceException + warning CS8618

var loaded = await db.Authors.FirstAsync(a => a.Id == 1, ct);
var count = loaded.Books.Count;  // 0 — not because there are no books, but because nothing was Included
```

- Initialise it so it is **never null**. Use `ICollection<T>`: EF Core needs `Add` to attach loaded children ("fixup").
- Don't make it nullable: every caller must check, and null is ambiguous ("no children" or "not loaded"?).
- ⚠️ An empty collection does **not** mean "no rows". Use `Include(...)`, or better, let SQL count inside a `Select` projection.

</details>

<details>
<summary><strong>Q5. Plain-language glossary for Exercises 1–6</strong></summary>

| Exercise | In one breath |
|---|---|
| Ex1 `OnDelete` | "When a parent row is deleted, what happens to its children?" Cascade = the building is demolished with every flat; Restrict = "you can't close the account while money is in it"; SetNull = the author leaves, the books stay as "author unknown". |
| Ex2 unique | Two people can share a name, but not a passport number. The app check is polite; the unique index is the guarantee. |
| Ex3 indexes | The index at the back of a book: jump to the page (seek) instead of reading every page (scan). Every index costs a catalogue card on every insert. |
| Ex4 migration | A "Git commit" for the schema: create → **read** → apply. `__EFMigrationsHistory` stops it running twice. |
| Ex5 LINQ | You write the order in C#; EF Core translates it for the SQL Server kitchen. Project into the DTO and let SQL count. CS9113 "parameter `db` is unread" just means you haven't used `db` yet. |
| Ex6 SQL | `JOIN` connects rows through the FK; `LEFT JOIN` keeps parents with no children; `WHERE` is the bouncer, `HAVING` checks the groups. `SET STATISTICS IO ON` counts 8 KB pages read. |

</details>

<details>
<summary><strong>Q6. Unique index, extra indexes and <code>OnDelete</code> — what goes wrong without each, and how do I write it?</strong></summary>

| Topic | What goes wrong without it | How to write it |
|---|---|---|
| **Unique index** | Two concurrent requests both pass the C# check → a duplicate business key; `SingleAsync` throws later | `HasIndex(x => x.Key).IsUnique()` → migration shows `unique: true` |
| **Meaningful indexes** | Full table scan + an in-memory sort on every page load; wrong column order can't seek; too many indexes slow every write | Start from the query: `=` columns first, then range / `ORDER BY`; write the query in a comment |
| **Explicit `OnDelete` + reason** | The `Cascade` default silently deletes audit history; a reviewer can't tell a decision from a copy-paste | `.OnDelete(DeleteBehavior.X)` with `// X: <business reason>` above it |
| **Lambda names** | `HasMany(a => …).HasForeignKey(a => …)` — the same name for two entities → easy to point the FK the wrong way | `HasMany(o => o.Lines).WithOne(l => l.Order).HasForeignKey(l => l.OrderId)` |
| **Format check** | CI's `dotnet format --verify-no-changes` fails; whitespace-only diffs hide real changes | Run `dotnet format`; mark generated migrations with `generated_code = true` in `.editorconfig` |

Full worked examples are in [3.3](#33-three-delete-behaviours-side-by-side-online-shop) and [3.4](#34-indexes-chosen-from-queries-online-shop).

</details>

<details>
<summary><strong>Q7. In <code>HasIndex(m =&gt; new { m.Status, m.Reference })</code>, does the column order matter?</strong></summary>

**Yes.** The order inside `new { ... }` is the index key order (`IX_Matters_Status_Reference`). See the side-by-side picture in [2.4](#composite-indexes-and-the-leftmost-prefix-rule).

| Index | `WHERE Status = 'Active' ORDER BY Reference` |
|---|---|
| `(Status, Reference)` | **Seek** to the `Active` block, read it in order, stop. No sort |
| `(Reference, Status)` | `Active` rows are scattered → **scan** everything. And since `Reference` is already unique, it duplicates `IX_Matters_Reference` |

`(Status, Reference)` helps `WHERE Status = @s`, `… ORDER BY Reference` and `… AND Reference = @r`. It does **not** help `WHERE Reference = @r` alone (leftmost prefix) — the unique index covers that.

</details>

<details>
<summary><strong>Q8. <code>SqlException: Login failed for user 'sa'</code> — why?</strong></summary>

```mermaid
flowchart TD
    E(["❌ Login failed for user 'sa'"]) --> C1{"Container running<br/>and healthy?"}
    C1 -->|"No"| F1["docker compose up -d"]
    C1 -->|"Yes"| C2{"Does the .env password<br/>log in? (sqlcmd in container)"}
    C2 -->|"No"| F2["Volume was created with an OLD password<br/>→ ALTER LOGIN sa … or docker compose down -v"]
    C2 -->|"Yes"| C3{"Does the user-secrets<br/>password match .env?"}
    C3 -->|"No ← root cause here"| F3["Re-set the secret, reading the password from .env"]
    C3 -->|"Yes"| C4["Check for a ConnectionStrings__LexFlow<br/>environment variable overriding it"]
```

**Root cause (verified 2026-11-20):** the password in user secrets was different from the real `sa` password in `.env`. Login with the `.env` password worked; login with the secret's password failed. No environment variable was overriding it. The API, `dotnet ef` and the tests all read the same secret, so one fix repaired all three. The fix command is in [F0](#f0--setup).

**Trap:** SQL Server applies `MSSQL_SA_PASSWORD` **only when the data volume is first created**. Changing `.env` later does not change the password.

**Second trap:** running the fix from the wrong folder gave `grep: .env: No such file or directory`, which would have stored an **empty** password. The `echo "length: ${#PW}"` line catches this.

</details>

<details>
<summary><strong>Q9. <code>dotnet ef migrations add</code> says "No project was found" — why?</strong></summary>

`dotnet ef` looks for a `.csproj` in the **current folder**. LexFlow has several projects, so EF needs two answers, and a migration name:

| Option | Points to | Why |
|---|---|---|
| `--project` | `LexFlow.Infrastructure` | `LexFlowDbContext` lives here; migrations are written here |
| `--startup-project` | `LexFlow.Api` | EF runs `Program.cs` to get the `DbContext` from DI and reads the connection string from user secrets |
| `<Name>` | e.g. `InitialSchema` | Required — names the migration |

Common follow-up errors: `Build failed` (`migrations add` builds first, so any compile error blocks it) and `Unable to create a 'DbContext'` (wrong startup project or no `AddDbContext`).

</details>

<details>
<summary><strong>Q10. Tooling: snippets, Prettier and format-on-save for C# in VS Code</strong></summary>

| Question | Answer |
|---|---|
| How do I quickly insert `public DateOnly? DueDate { get; set; }`? | Type `prop` and press `Tab` (C# extension snippet), or `Ctrl+Space` to open suggestions. `propfull`, `ctor`, `class` also exist. A user snippet with a type picker (`${1\|string,int,DateOnly\|}`) is even faster |
| `prop` did nothing | `editor.quickSuggestions.other` was `"inline"`, which hides the suggestion list. Fixed with a `[csharp]` override: `quickSuggestions.other = "on"` and `tabCompletion = "on"` |
| C# Dev Kit features missing | `dotnet.server.useOmnisharp: true` forced the old OmniSharp server; removed so the Roslyn server runs |
| Prettier says it ignores C# files | Correct — Prettier does not support C#. `.cs` files are formatted by the C# extension, which reads the same `.editorconfig` as `dotnet format` |
| Format on auto-save? | VS Code does **not** format when `files.autoSave` is `afterDelay`. Options: `onFocusChange`, or keep `afterDelay` and press `Cmd+S` / `Shift+Option+F`. The developer kept `afterDelay` |

</details>

---

## 6. Reference Links

**EF Core**

- [EF Core overview](https://learn.microsoft.com/ef/core/)
- [Creating a model / Fluent API](https://learn.microsoft.com/ef/core/modeling/)
- [Relationships](https://learn.microsoft.com/ef/core/modeling/relationships)
- [Cascade delete](https://learn.microsoft.com/ef/core/saving/cascade-delete)
- [Indexes](https://learn.microsoft.com/ef/core/modeling/indexes)
- [Value conversions (enum to string)](https://learn.microsoft.com/ef/core/modeling/value-conversions)
- [Migrations](https://learn.microsoft.com/ef/core/managing-schemas/migrations/)
- [Applying migrations in production](https://learn.microsoft.com/ef/core/managing-schemas/migrations/applying)
- [Data seeding (`UseSeeding`)](https://learn.microsoft.com/ef/core/modeling/data-seeding)
- [How queries work / client vs server evaluation](https://learn.microsoft.com/ef/core/querying/how-query-works)
- [Tracking vs no-tracking](https://learn.microsoft.com/ef/core/querying/tracking)
- [Transactions](https://learn.microsoft.com/ef/core/saving/transactions)

**SQL Server**

- [Index design guide](https://learn.microsoft.com/sql/relational-databases/sql-server-index-design-guide)
- [SQL Server in Docker](https://learn.microsoft.com/sql/linux/quickstart-install-connect-docker)

**ASP.NET Core**

- [Safe storage of app secrets (user secrets)](https://learn.microsoft.com/aspnet/core/security/app-secrets)

**Project files**

- [ch02-sql-practice.sql](ch02-sql-practice.sql) · [database-schema.md](../architecture/database-schema.md) · [architectural-decisions.md](../decisions/architectural-decisions.md) (ADR-010 – ADR-012) · [progress.md](progress.md)
- Code: `backend/LexFlow.Domain/Entities/`, `backend/LexFlow.Infrastructure/Persistence/`, `backend/LexFlow.Tests/Infrastructure/`
