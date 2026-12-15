using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PMS.Domain.Entities;

namespace PMS.Infrastructure.Persistence.Configurations;

/// <summary>Настраивает этапы проектов.</summary>
public sealed class ProjectStageConfiguration : IEntityTypeConfiguration<ProjectStage>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<ProjectStage> builder)
    {
        builder.ToTable("ProjectStages");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Description).HasMaxLength(2000);
        builder.Property(x => x.StartDate).HasColumnType("date");
        builder.Property(x => x.EndDate).HasColumnType("date");
        builder.Property(x => x.Order).IsRequired();

        builder.HasIndex(x => new { x.ProjectId, x.Order }).IsUnique();

        builder.HasOne(x => x.Project)
            .WithMany(x => x.Stages)
            .HasForeignKey(x => x.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(x => x.WorkTasks)
            .WithOne(x => x.ProjectStage)
            .HasForeignKey(x => x.ProjectStageId)
            .OnDelete(DeleteBehavior.NoAction);
        builder.Navigation(x => x.WorkTasks).HasField("_workTasks").UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
