using Cadence.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cadence.Infrastructure.Persistence.Configurations;

public class SprintConfiguration : IEntityTypeConfiguration<Sprint>
{
    public void Configure(EntityTypeBuilder<Sprint> builder)
    {
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Name).IsRequired().HasMaxLength(300);
        builder.Property(s => s.Description).HasMaxLength(2000);
        builder.HasOne(s => s.Owner).WithMany(u => u.Sprints).HasForeignKey(s => s.OwnerId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(s => s.Tasks).WithOne(t => t.Sprint).HasForeignKey(t => t.SprintId).OnDelete(DeleteBehavior.Cascade);
    }
}
