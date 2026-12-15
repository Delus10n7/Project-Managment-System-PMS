using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PMS.Domain.Entities;

namespace PMS.Infrastructure.Persistence.Configurations;

/// <summary>Настраивает табели учёта рабочего времени.</summary>
public sealed class TimesheetConfiguration : IEntityTypeConfiguration<Timesheet>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Timesheet> builder)
    {
        builder.ToTable("Timesheets");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.WeekStart).HasColumnType("date").IsRequired();
        builder.Property(x => x.WeekEnd).HasColumnType("date").IsRequired();
        builder.Property(x => x.Status).HasConversion<int>().IsRequired();
        builder.Property(x => x.SubmittedAtUtc).HasColumnType("datetime2");
        builder.Property(x => x.ApprovedAtUtc).HasColumnType("datetime2");
        builder.Property(x => x.RejectionReason).HasMaxLength(2000);
        builder.Ignore(x => x.TotalMinutes);
        builder.Ignore(x => x.TotalHours);

        builder.HasIndex(x => new { x.UserId, x.WeekStart, x.WeekEnd }).IsUnique();

        builder.HasOne(x => x.User)
            .WithMany(x => x.Timesheets)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.ApprovedBy)
            .WithMany()
            .HasForeignKey(x => x.ApprovedById)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.Entries)
            .WithOne(x => x.Timesheet)
            .HasForeignKey(x => x.TimesheetId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(x => x.Entries).HasField("_entries").UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
