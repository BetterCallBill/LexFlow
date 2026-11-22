using LexFlow.Domain.Entities;
using LexFlow.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace LexFlow.Infrastructure.Persistence.Seeding;

/// <summary>
/// Inserts fictional sample data into an empty development database.
/// </summary>
/// <remarks>
/// Wired up with EF Core's <c>UseSeeding</c>/<c>UseAsyncSeeding</c> (Development only), so it runs
/// after <c>dotnet ef database update</c> and <c>Database.Migrate()</c>. It is idempotent: it does
/// nothing when any matter already exists. Dates are relative to "today" so the dashboard always has
/// overdue and upcoming items. All names are fictional.
/// </remarks>
public sealed class DevelopmentDataSeeder(TimeProvider timeProvider)
{
    public void Seed(DbContext context)
    {
        if (context.Set<Matter>().Any())
        {
            return;
        }

        // Two SaveChanges calls must succeed or fail together -> one explicit transaction.
        using var transaction = context.Database.BeginTransaction();

        var matters = CreateMatters();
        context.Set<Matter>().AddRange(matters);
        context.SaveChanges(); // SQL Server generates the IDENTITY ids here.

        AddChildren(context, matters);
        context.SaveChanges();

        transaction.Commit();
    }

    public async Task SeedAsync(DbContext context, CancellationToken cancellationToken)
    {
        if (await context.Set<Matter>().AnyAsync(cancellationToken))
        {
            return;
        }

        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

        var matters = CreateMatters();
        context.Set<Matter>().AddRange(matters);
        await context.SaveChangesAsync(cancellationToken);

        AddChildren(context, matters);
        await context.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);
    }

    private List<Matter> CreateMatters()
    {
        var now = timeProvider.GetUtcNow();

        Matter NewMatter(string reference, string title, string client, MatterStatus status,
            MatterPriority priority, int createdDaysAgo) => new()
            {
                Reference = reference,
                Title = title,
                ClientName = client,
                Status = status,
                Priority = priority,
                CreatedAt = now.AddDays(-createdDaysAgo),
                UpdatedAt = now.AddDays(-createdDaysAgo / 2),
            };

        return
        [
            NewMatter("MAT-1001", "Harbourview commercial lease dispute", "Northwind Cafe Pty Ltd",
                MatterStatus.Active, MatterPriority.High, 40),
            NewMatter("MAT-1002", "Estate administration — probate application", "Example Family Trust",
                MatterStatus.Active, MatterPriority.Medium, 30),
            NewMatter("MAT-1003", "Supply agreement review", "Contoso Manufacturing Ltd",
                MatterStatus.OnHold, MatterPriority.Low, 25),
            NewMatter("MAT-1004", "Unfair dismissal claim response", "Fabrikam Retail Group",
                MatterStatus.Active, MatterPriority.Urgent, 12),
            NewMatter("MAT-1005", "Trademark registration", "Tailspin Toys Pty Ltd",
                MatterStatus.Closed, MatterPriority.Low, 90),
            NewMatter("MAT-1006", "Residential property settlement", "Wingtip Holdings",
                MatterStatus.Active, MatterPriority.Medium, 3), // deliberately has no tasks
        ];
    }

    private void AddChildren(DbContext context, List<Matter> matters)
    {
        var now = timeProvider.GetUtcNow();
        var today = DateOnly.FromDateTime(now.UtcDateTime);
        int IdOf(string reference) => matters.Single(m => m.Reference == reference).Id;

        context.Set<MatterTask>().AddRange(
            // MAT-1001 is the Chapter 6 closure-rule scenario.
            Task("MAT-1001", "Prepare evidence bundle", MatterTaskStatus.Completed, isCritical: false, "A. Chen", -5),
            Task("MAT-1001", "Review affidavit", MatterTaskStatus.Todo, isCritical: true, "R. Patel", 2),
            Task("MAT-1001", "Client follow-up call", MatterTaskStatus.Todo, isCritical: false, null, null),
            Task("MAT-1002", "Collect death certificate copy", MatterTaskStatus.Completed, isCritical: true, "S. Murphy", -10),
            Task("MAT-1002", "Draft probate application", MatterTaskStatus.InProgress, isCritical: true, "S. Murphy", 7),
            Task("MAT-1003", "Mark up supplier terms", MatterTaskStatus.Todo, isCritical: false, "J. Lee", 14),
            Task("MAT-1004", "Draft response to claim", MatterTaskStatus.InProgress, isCritical: true, "R. Patel", 1),
            Task("MAT-1004", "Gather employment records", MatterTaskStatus.Todo, isCritical: true, "A. Chen", -1),
            Task("MAT-1004", "Book conference room for mediation", MatterTaskStatus.Completed, isCritical: false, null, null),
            Task("MAT-1005", "Lodge trademark application", MatterTaskStatus.Completed, isCritical: true, "J. Lee", -60));

        context.Set<Deadline>().AddRange(
            Deadline("MAT-1001", "File defence", 5, "Court-ordered date entered manually by the responsible lawyer."),
            Deadline("MAT-1001", "Serve affidavit on other side", -2, null),
            Deadline("MAT-1002", "Submit probate application", 20, null),
            Deadline("MAT-1004", "Lodge response with tribunal", -1, "Overdue sample item."),
            Deadline("MAT-1004", "Mediation conference", 3, null),
            Deadline("MAT-1006", "Settlement date", 40, null));

        context.Set<ActivityEvent>().AddRange(matters.Select(m => new ActivityEvent
        {
            MatterId = m.Id,
            EventType = ActivityEventType.MatterCreated,
            Description = $"Matter {m.Reference} created.",
            OccurredAt = m.CreatedAt,
        }));
        context.Set<ActivityEvent>().Add(new ActivityEvent
        {
            MatterId = IdOf("MAT-1005"),
            EventType = ActivityEventType.MatterStatusChanged,
            Description = "Status changed from Active to Closed.",
            OccurredAt = now.AddDays(-30),
        });

        MatterTask Task(string reference, string title, MatterTaskStatus status, bool isCritical,
            string? assignee, int? dueInDays) => new()
            {
                MatterId = IdOf(reference),
                Title = title,
                Status = status,
                IsCritical = isCritical,
                Assignee = assignee,
                DueDate = dueInDays is { } days ? today.AddDays(days) : null,
            };

        Deadline Deadline(string reference, string title, int dueInDays, string? description) => new()
        {
            MatterId = IdOf(reference),
            Title = title,
            DueDate = today.AddDays(dueInDays),
            Description = description,
        };
    }
}
