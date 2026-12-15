using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using PMS.Domain.Entities;

namespace PMS.Infrastructure.Persistence.Configurations;

/// <summary>Настраивает зависимости между рабочими задачами.</summary>
public sealed class WorkTaskDependencyConfiguration : IEntityTypeConfiguration<WorkTaskDependency>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<WorkTaskDependency> builder)
    {
        builder.ToTable("WorkTaskDependencies", table =>
        {
            table.HasCheckConstraint("CK_WorkTaskDependencies_NoSelf",
                "[WorkTaskId] <> [DependsOnWorkTaskId]");
        });

        builder.HasKey(x => x.Id);
        builder.HasIndex(x => new { x.WorkTaskId, x.DependsOnWorkTaskId }).IsUnique();
    }
}
