using Cadence.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cadence.Infrastructure.Persistence.Configurations;

public class TaskConfiguration : IEntityTypeConfiguration<CadenceTask>
{
    public void Configure(EntityTypeBuilder<CadenceTask> builder)
    {
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Title).IsRequired().HasMaxLength(500);
        builder.Property(t => t.Notes).HasMaxLength(50000);
        builder.Property(t => t.Type).HasConversion<string>();
        builder.Property(t => t.Status).HasConversion<string>();
        builder.Property(t => t.Priority).HasConversion<string>();
        builder.HasOne(t => t.Assignee).WithMany(u => u.AssignedTasks).HasForeignKey(t => t.AssigneeId).OnDelete(DeleteBehavior.SetNull).IsRequired(false);
        builder.HasMany(t => t.Todos).WithOne(td => td.Task).HasForeignKey(td => td.TaskId).OnDelete(DeleteBehavior.Cascade);
    }
}
