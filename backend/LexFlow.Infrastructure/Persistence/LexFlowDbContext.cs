using LexFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LexFlow.Infrastructure.Persistence;

/// <summary>
/// The EF Core unit of work for LexFlow. One instance per HTTP request (Scoped).
/// Each <see cref="DbSet{TEntity}"/> maps to one table.
/// </summary>
public sealed class LexFlowDbContext(DbContextOptions<LexFlowDbContext> options) : DbContext(options)
{
    public DbSet<Matter> Matters => Set<Matter>();

    public DbSet<MatterTask> MatterTasks => Set<MatterTask>();

    public DbSet<Deadline> Deadlines => Set<Deadline>();

    public DbSet<ActivityEvent> ActivityEvents => Set<ActivityEvent>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Picks up every IEntityTypeConfiguration<T> class in this assembly
        // (see Persistence/Configurations), so this method stays short.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(LexFlowDbContext).Assembly);
    }
}
