/* =============================================================================
   Chapter 2 — Exercise 6: hand-written SQL / 手写 SQL
   -----------------------------------------------------------------------------
   Run against the seeded `LexFlow` database (after Exercise 4).
   How to run: VS Code "SQL Server (mssql)" extension, or
     docker exec -it lexflow-sql /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -C -d LexFlow

   "Today" = CAST(SYSUTCDATETIME() AS date). The seed data's dates are relative to the day
   you ran `dotnet ef database update`. The expected results below assume you query on that
   same day; on a later day some deadlines move from "upcoming" to "overdue" — that's fine.
   ============================================================================= */

USE LexFlow;
GO

/* =============================================================================
   PART A — Write the queries / 编写查询
   ============================================================================= */

-- A1. Active matters with their number of INCOMPLETE tasks (Status <> 'Completed').
--     Include active matters with zero tasks. Columns: Reference, Title, IncompleteTaskCount.
--     Order by Reference.
--     Expected: MAT-1001 = 2, MAT-1002 = 1, MAT-1004 = 2, MAT-1006 = 0  (4 rows)
-- TODO(DEVELOPER): Exercise 6 — A1



-- A2. Deadlines due from today up to and including 14 days from today, for matters that are
--     NOT Closed. Columns: DueDate, deadline Title, matter Reference, ClientName.
--     Order by DueDate, then Reference.
--     Expected (2 rows): "Mediation conference" (MAT-1004, today+3), "File defence" (MAT-1001, today+5)
-- TODO(DEVELOPER): Exercise 6 — A2



-- A3. Overdue deadlines (DueDate before today) for matters that are NOT Closed, with how many
--     days overdue each one is (hint: DATEDIFF). Order by most overdue first.
--     Expected (2 rows): "Serve affidavit on other side" (MAT-1001, 2 days), "Lodge response with tribunal" (MAT-1004, 1 day)
-- TODO(DEVELOPER): Exercise 6 — A3



-- A4. For each matter that has at least one incomplete CRITICAL task: Reference and the number
--     of such tasks. Only matters with at least one (hint: think about WHERE vs HAVING —
--     which one do you actually need?). Order by the count descending, then Reference.
--     Expected: MAT-1004 = 2, MAT-1001 = 1, MAT-1002 = 1  (3 rows)
--     (This is the Chapter 6 closure rule seen from SQL.)
-- TODO(DEVELOPER): Exercise 6 — A4



/* =============================================================================
   PART B — LINQ vs SQL / 对比 EF Core 生成的 SQL
   -----------------------------------------------------------------------------
   1. Paste the SQL that EF Core generated for Exercise 5 (from ToQueryString() or the log).
   2. Compare it with your A1. In 3–5 short lines: same result? JOIN vs subquery? How does
      each handle a matter with zero tasks? Which would you rather maintain, and why?
   ============================================================================= */

-- TODO(DEVELOPER): Exercise 6 — paste EF Core's SQL here


-- TODO(DEVELOPER): Exercise 6 — your notes (English or Chinese)
--



/* =============================================================================
   PART C — See an index work / 观察索引效果
   -----------------------------------------------------------------------------
   With 6 deadlines every query is instant, and SQL Server may scan anyway (cheaper).
   C0 (AI-provided helper) adds 50,000 fictional deadlines so the difference is visible.
   ============================================================================= */

-- C0. Helper: bulk test data (fictional). Run once. Clean up with C9 when done.
INSERT INTO Deadlines (MatterId, Title, DueDate, Description)
SELECT m.Id,
       CONCAT('Bulk test deadline ', n.n),
       DATEADD(DAY, (n.n % 2000) - 1000, CAST(SYSUTCDATETIME() AS date)),
       NULL
FROM (SELECT TOP (50000) ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS n
      FROM sys.all_objects a CROSS JOIN sys.all_objects b) AS n
CROSS JOIN (SELECT Id FROM Matters WHERE Reference = 'MAT-1006') AS m;
GO

-- C1. List your indexes. Which ones did EF Core create automatically, which are yours?
EXEC sp_helpindex 'dbo.Deadlines';
EXEC sp_helpindex 'dbo.MatterTasks';
EXEC sp_helpindex 'dbo.Matters';

-- C2. Measure. Turn on statistics, then run one query that one of YOUR indexes should help
--     (for example A2 if you indexed DueDate). Read "logical reads" in the Messages output.
--     In VS Code you can also show the actual execution plan: look for "Index Seek" vs "Scan".
SET STATISTICS IO ON;
-- TODO(DEVELOPER): Exercise 6 — run your chosen query here

-- C3. Run the SAME query again, but force SQL Server to ignore your nonclustered index by adding
--     WITH (INDEX(0)) after the table name, e.g. `FROM Deadlines AS d WITH (INDEX(0))`.
-- TODO(DEVELOPER): Exercise 6 — same query with INDEX(0)

SET STATISTICS IO OFF;

-- C4. Your observation: logical reads with index = ___, without = ___ .
--     One sentence: why the difference? One sentence: what does that index cost on INSERT?
-- TODO(DEVELOPER): Exercise 6 — notes
--

-- C9. Clean up the bulk data.
-- DELETE FROM Deadlines WHERE Title LIKE 'Bulk test deadline %';
