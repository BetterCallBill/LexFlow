using LexFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LexFlow.Infrastructure.Persistence.Configurations;

internal sealed class DeadlineConfiguration : IEntityTypeConfiguration<Deadline>
{
    public void Configure(EntityTypeBuilder<Deadline> builder)
    {
        builder.ToTable("Deadlines");
        builder.HasKey(d => d.Id);

        builder.Property(d => d.Title).HasMaxLength(200);
        builder.Property(d => d.Description).HasMaxLength(1000);
        // DueDate is DateOnly -> SQL Server `date` by convention (ADR-011).

        // Exercise 3 — Index 3 of 3 (single column).
        // EN: Helps: the dashboard "overdue" and "upcoming deadlines" cards —
        //     WHERE DueDate < @today, or WHERE DueDate BETWEEN @today AND @in7Days, ORDER BY DueDate.
        //     These queries run across ALL matters, so the FK index on MatterId cannot help.
        //     DueDate is a range condition and the sort column, so one column is enough;
        //     a composite index is not needed here.
        // 中文：支持 dashboard 的"已逾期"和"即将到期的 deadline"卡片——
        //     WHERE DueDate < @today 或 WHERE DueDate BETWEEN @today AND @in7Days，ORDER BY DueDate。
        //     这些查询跨越所有 matter，所以 MatterId 上的 FK 索引帮不上忙。
        //     DueDate 既是范围条件又是排序列，一列就够了，这里不需要复合索引。
        builder.HasIndex(d => d.DueDate);
    }
}
