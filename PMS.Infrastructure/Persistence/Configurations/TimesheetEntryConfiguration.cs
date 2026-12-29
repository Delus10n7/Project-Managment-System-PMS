using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using PMS.Domain.Entities;

namespace PMS.Infrastructure.Persistence.Configurations;

/// <summary>
/// Настраивает элементы табеля и их денормализованные снимки.
/// </summary>
public sealed class TimesheetEntryConfiguration : IEntityTypeConfiguration<TimesheetEntry>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<TimesheetEntry> builder)
    {
        builder.ToTable("TimesheetEntries", table =>
        {
            table.HasCheckConstraint("CK_TimesheetEntries_Duration_Positive", "[DurationMinutes] > 0");
            table.HasCheckConstraint("CK_TimesheetEntries_HourlyRate_NonNegative",
                "[HourlyRateSnapshot] IS NULL OR [HourlyRateSnapshot] >= 0");
        });

        builder.HasKey(x => x.Id);

        // Id генерируется в BaseEntity (Guid.NewGuid()).
        builder.Property(x => x.Id).ValueGeneratedNever();

        builder.Property(x => x.DurationMinutes).IsRequired();
        builder.Property(x => x.WorkDate).HasColumnType("date").IsRequired();
        builder.Property(x => x.HourlyRateSnapshot).HasPrecision(18, 2);

        builder.HasIndex(x => new { x.TimesheetId, x.TimeEntryId }).IsUnique();

        builder.HasIndex(x => new { x.ProjectId, x.WorkDate });
        builder.HasIndex(x => new { x.UserId, x.WorkDate });

        builder.HasOne(x => x.Timesheet)
            .WithMany(x => x.Entries)
            .HasForeignKey(x => x.TimesheetId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.TimeEntry)
            .WithMany()
            .HasForeignKey(x => x.TimeEntryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
