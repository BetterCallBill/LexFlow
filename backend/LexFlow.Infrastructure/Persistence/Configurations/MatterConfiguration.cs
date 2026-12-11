using LexFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LexFlow.Infrastructure.Persistence.Configurations;

internal sealed class MatterConfiguration : IEntityTypeConfiguration<Matter>
{
    public void Configure(EntityTypeBuilder<Matter> builder)
    {
        builder.ToTable("Matters");

        // Primary key. `int Id` is an IDENTITY column in SQL Server (ADR-011).
        builder.HasKey(m => m.Id);

        // Column shapes (AI scaffolding). Without HasMaxLength, strings become nvarchar(max),
        // which cannot be used as an index key.
        builder.Property(m => m.Reference)
            .HasMaxLength(32)
            .IsUnicode(false); // References are ASCII ("MAT-1001") -> varchar(32)

        builder.Property(m => m.Title).HasMaxLength(200);
        builder.Property(m => m.ClientName).HasMaxLength(200);

        // Enums are stored as readable strings ("Active"), not ints (ADR-012).
        builder.Property(m => m.Status).HasConversion<string>().HasMaxLength(32);
        builder.Property(m => m.Priority).HasConversion<string>().HasMaxLength(32);

        // Tasks belong to the matter and are removed when their matter is deleted.
        builder.HasMany(a => a.MatterTasks)
            .WithOne(b => b.Matter)
            .HasForeignKey(a => a.MatterId)
            .OnDelete(DeleteBehavior.Cascade);

        // Preserve activity history when a matter is deleted, clearing its optional link.
        builder.HasMany(a => a.ActivityEvents)
            .WithOne(b => b.Matter)
            .HasForeignKey(a => a.MatterId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.SetNull);

        // Deadlines belong to the matter and are removed when their matter is deleted.
        builder.HasMany(a => a.Deadlines)
            .WithOne(b => b.Matter)
            .HasForeignKey(a => a.MatterId)
            .OnDelete(DeleteBehavior.Cascade);

        // Exercise 2 — Unique business key.
        // EN: Two requests can both pass a "does MAT-1001 exist?" check and both insert.
        //     Only a unique index in the database stops the second insert (DbUpdateException,
        //     SQL error 2601; Chapter 3 maps it to 409 Conflict). It also serves lookups by Reference.
        //     The default collation is case-insensitive, so "mat-1001" counts as a duplicate of "MAT-1001".
        // 中文：两个请求可能同时通过"MAT-1001 是否存在？"的检查并都插入成功。
        //     只有数据库的唯一索引能挡住第二次插入（DbUpdateException，SQL 错误 2601；
        //     Chapter 3 会转换成 409 Conflict）。它同时支持按 Reference 查询。
        //     默认 collation 不区分大小写，所以 "mat-1001" 和 "MAT-1001" 算重复。
        builder.HasIndex(m => m.Reference).IsUnique();

        // Exercise 3 — Index 1 of 3 (composite).
        // EN: Helps: WHERE Status = 'Active' ORDER BY Reference — the Exercise 5 report
        //     (IMatterReportQueries) and the Chapter 3 "filter matters by status" list.
        //     Status first (equality), Reference second (sort), so SQL Server seeks one status range
        //     that is already in Reference order — no extra sort. Status alone (3 values) would be
        //     too unselective to be worth an index.
        // 中文：支持 WHERE Status = 'Active' ORDER BY Reference——Exercise 5 的报表
        //     （IMatterReportQueries）和 Chapter 3 的"按状态筛选 matter"列表。
        //     Status 在前（等值），Reference 在后（排序）：SQL Server 直接 seek 到某个状态的范围，
        //     这段数据已经按 Reference 排好序，不需要再排序。单独的 Status（只有 3 个值）
        //     选择性太低，不值得单独建索引。
        builder.HasIndex(m => new { m.Status, m.Reference });
    }
}
