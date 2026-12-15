using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using PMS.Domain.Entities;

namespace PMS.Infrastructure.Persistence.Configurations;

/// <summary>Настраивает рабочие задачи, иерархию подзадач, зависимости и связи с проектом.</summary>
public sealed class WorkTaskConfiguration : IEntityTypeConfiguration<WorkTask>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<WorkTask> builder)
    {
        builder.ToTable("WorkTasks", table =>
        {
            table.HasCheckConstraint("CK_WorkTasks_EstimatedHours_NonNegative",
                "[EstimatedHours] IS NULL OR [EstimatedHours] >= 0");
            table.HasCheckConstraint("CK_WorkTasks_PlannedDates",
                "[PlannedStartDate] IS NULL OR [PlannedEndDate] IS NULL OR [PlannedEndDate] >= [PlannedStartDate]");
        });

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Title).HasMaxLength(250).IsRequired();
        builder.Property(x => x.Description).HasMaxLength(4000);
        builder.Property(x => x.PlannedStartDate).HasColumnType("date");
        builder.Property(x => x.PlannedEndDate).HasColumnType("date");
        builder.Property(x => x.Deadline).HasColumnType("date");
        builder.Property(x => x.EstimatedHours).HasPrecision(10, 2);
        builder.Property(x => x.Priority).HasConversion<int>().IsRequired();
        builder.Property(x => x.Status).HasConversion<int>().IsRequired();
        builder.Property(x => x.CompletedAtUtc).HasColumnType("datetime2");

        builder.HasOne(x => x.Project)
            .WithMany(x => x.WorkTasks)
            .HasForeignKey(x => x.ProjectId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.ProjectStage)
            .WithMany(x => x.WorkTasks)
            .HasForeignKey(x => x.ProjectStageId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(x => x.Sprint)
            .WithMany(x => x.WorkTasks)
            .HasForeignKey(x => x.SprintId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(x => x.WorkTaskType)
            .WithMany(x => x.WorkTasks)
            .HasForeignKey(x => x.WorkTaskTypeId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(x => x.Assignee)
            .WithMany(x => x.AssignedWorkTasks)
            .HasForeignKey(x => x.AssigneeId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(x => x.ParentWorkTask)
            .WithMany(x => x.Subtasks)
            .HasForeignKey(x => x.ParentWorkTaskId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.Navigation(x => x.Subtasks).HasField("_subtasks").UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasMany(x => x.Comments)
            .WithOne(x => x.WorkTask)
            .HasForeignKey(x => x.WorkTaskId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(x => x.Comments).HasField("_comments").UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasMany(x => x.TimeEntries)
            .WithOne(x => x.WorkTask)
            .HasForeignKey(x => x.WorkTaskId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.Navigation(x => x.TimeEntries).HasField("_timeEntries").UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasMany(x => x.Dependencies)
            .WithOne(x => x.WorkTask)
            .HasForeignKey(x => x.WorkTaskId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(x => x.Dependencies)
            .HasField("_dependencies")
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasMany(x => x.Dependents)
            .WithOne(x => x.DependsOnWorkTask)
            .HasForeignKey(x => x.DependsOnWorkTaskId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.Navigation(x => x.Dependents)
            .HasField("_dependents")
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasIndex(x => new { x.ProjectId, x.Status });
        builder.HasIndex(x => x.AssigneeId);
        builder.HasIndex(x => x.Deadline);
        builder.HasIndex(x => x.SprintId);
        builder.HasIndex(x => x.CompletedAtUtc);
    }
}
