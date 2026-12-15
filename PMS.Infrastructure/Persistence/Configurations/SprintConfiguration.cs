using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using PMS.Domain.Entities;

namespace PMS.Infrastructure.Persistence.Configurations;

/// <summary>Настраивает спринты проектов и их связь с задачами.</summary>
public sealed class SprintConfiguration : IEntityTypeConfiguration<Sprint>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Sprint> builder)
    {
        builder.ToTable("Sprints", table =>
        {
            table.HasCheckConstraint("CK_Sprints_Dates", "[EndDate] >= [StartDate]");
        });

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Goal).HasMaxLength(2000);
        builder.Property(x => x.StartDate).HasColumnType("date").IsRequired();
        builder.Property(x => x.EndDate).HasColumnType("date").IsRequired();
        builder.Property(x => x.Status).HasConversion<int>().IsRequired();

        builder.HasIndex(x => new { x.ProjectId, x.StartDate, x.EndDate });

        builder.HasOne(x => x.Project)
            .WithMany(x => x.Sprints)
            .HasForeignKey(x => x.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(x => x.WorkTasks)
            .WithOne(x => x.Sprint)
            .HasForeignKey(x => x.SprintId)
            .OnDelete(DeleteBehavior.NoAction);
        builder.Navigation(x => x.WorkTasks)
            .HasField("_workTasks")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
