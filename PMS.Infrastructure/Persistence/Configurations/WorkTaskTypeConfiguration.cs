using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PMS.Domain.Entities;

namespace PMS.Infrastructure.Persistence.Configurations;

/// <summary>Настраивает справочник типов рабочих задач.</summary>
public sealed class WorkTaskTypeConfiguration : IEntityTypeConfiguration<WorkTaskType>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<WorkTaskType> builder)
    {
        builder.ToTable("WorkTaskTypes");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Description).HasMaxLength(500);
        builder.Property(x => x.IsActive).IsRequired();

        builder.HasMany(x => x.WorkTasks)
            .WithOne(x => x.WorkTaskType)
            .HasForeignKey(x => x.WorkTaskTypeId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
