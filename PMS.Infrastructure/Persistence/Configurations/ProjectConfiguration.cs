using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using PMS.Domain.Entities;

namespace PMS.Infrastructure.Persistence.Configurations;

/// <summary>Настраивает таблицу проектов и принадлежащие проекту коллекции.</summary>
public sealed class ProjectConfiguration : IEntityTypeConfiguration<Project>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Project> builder)
    {
        builder.ToTable("Projects", table =>
        {
            table.HasCheckConstraint("CK_Projects_Budget_NonNegative",
                "[Budget] IS NULL OR [Budget] >= 0");
            table.HasCheckConstraint("CK_Projects_Dates",
                "[EndDate] IS NULL OR [EndDate] >= [StartDate]");
        });

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Description).HasMaxLength(4000);
        builder.Property(x => x.StartDate).HasColumnType("date").IsRequired();
        builder.Property(x => x.EndDate).HasColumnType("date");
        builder.Property(x => x.Budget).HasPrecision(18, 2);
        builder.Property(x => x.Status).HasConversion<int>().IsRequired();

        builder.HasOne(x => x.Manager)
            .WithMany(x => x.ManagedProjects)
            .HasForeignKey(x => x.ManagerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.Members)
            .WithOne(x => x.Project)
            .HasForeignKey(x => x.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(x => x.Members).HasField("_members").UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasMany(x => x.Stages)
            .WithOne(x => x.Project)
            .HasForeignKey(x => x.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(x => x.Stages).HasField("_stages").UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasMany(x => x.WorkTasks)
            .WithOne(x => x.Project)
            .HasForeignKey(x => x.ProjectId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.Navigation(x => x.WorkTasks).HasField("_workTasks").UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasMany(x => x.Sprints)
            .WithOne(x => x.Project)
            .HasForeignKey(x => x.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(x => x.Sprints).HasField("_sprints").UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
