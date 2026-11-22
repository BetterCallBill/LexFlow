using LexFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LexFlow.Infrastructure.Persistence.Configurations;

internal sealed class MatterTaskConfiguration : IEntityTypeConfiguration<MatterTask>
{
    public void Configure(EntityTypeBuilder<MatterTask> builder)
    {
        builder.ToTable("MatterTasks");
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Title).HasMaxLength(200);
        builder.Property(t => t.Status).HasConversion<string>().HasMaxLength(32);
        builder.Property(t => t.Assignee).HasMaxLength(100);

        // Exercise 3 — Index 2 of 3 (composite).
        // EN: Helps: "incomplete tasks of a matter" — WHERE MatterId = @id AND Status <> 'Completed'.
        //     Used by the Exercise 5 incomplete-task count and the Chapter 6 close-matter rule.
        //     MatterId first (equality) jumps to one matter's tasks; Status is in the key, so the
        //     count is answered from the index alone, without reading the table rows.
        //     It starts with MatterId, so EF Core drops the automatic IX_MatterTasks_MatterId
        //     (leftmost prefix): the FK is still indexed, with one index instead of two.
        // 中文：支持"某个 matter 的未完成任务"——WHERE MatterId = @id AND Status <> 'Completed'。
        //     Exercise 5 的未完成任务计数和 Chapter 6 的关闭 matter 规则都会用到。
        //     MatterId 在前（等值），直接跳到这个 matter 的任务；Status 也在索引键里，
        //     所以计数只读索引就能完成，不需要回表。
        //     因为以 MatterId 开头，EF Core 会去掉自动生成的 IX_MatterTasks_MatterId（最左前缀）：
        //     FK 仍然有索引，只是从两个变成一个。
        builder.HasIndex(t => new { t.MatterId, t.Status });
    }
}
