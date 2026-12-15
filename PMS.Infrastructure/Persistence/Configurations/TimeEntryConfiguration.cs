using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using PMS.Domain.Entities;

namespace PMS.Infrastructure.Persistence.Configurations;

/// <summary>Настраивает записи рабочего времени.</summary>
public sealed class TimeEntryConfiguration : IEntityTypeConfiguration<TimeEntry>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<TimeEntry> builder)
    {
        builder.ToTable("TimeEntries", table =>
        {
            // Длительность не может быть отрицательной.
            table.HasCheckConstraint("CK_TimeEntries_Duration_NonNegative",
                "[DurationMinutes] >= 0");

            // Активный таймер: IsRunning=1, Source=Timer, StartedAtUtc задан, EndedAtUtc пуст.
            // Остановленная или ручная запись: IsRunning=0 и DurationMinutes > 0.
            table.HasCheckConstraint("CK_TimeEntries_RunningState",
                "(([IsRunning] = 1 AND [Source] = 1 AND [StartedAtUtc] IS NOT NULL AND [EndedAtUtc] IS NULL) " +
                "OR ([IsRunning] = 0 AND [DurationMinutes] > 0))");
        });

        builder.HasKey(x => x.Id);
        builder.Property(x => x.WorkDate).HasColumnType("date").IsRequired();
        builder.Property(x => x.DurationMinutes).IsRequired();
        builder.Property(x => x.StartedAtUtc).HasColumnType("datetime2");
        builder.Property(x => x.EndedAtUtc).HasColumnType("datetime2");
        builder.Property(x => x.Source).HasConversion<int>().IsRequired();
        builder.Property(x => x.Description).HasMaxLength(2000);
        builder.Property(x => x.IsRunning).IsRequired();

        builder.HasOne(x => x.WorkTask)
            .WithMany(x => x.TimeEntries)
            .HasForeignKey(x => x.WorkTaskId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.User)
            .WithMany(x => x.TimeEntries)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Индекс для выборок времени сотрудника за период.
        builder.HasIndex(x => new { x.UserId, x.WorkDate })
            .HasDatabaseName("IX_TimeEntries_UserId_WorkDate");

        // Уникальный фильтрованный индекс: у сотрудника не может быть
        // более одного активного таймера.
        builder.HasIndex(x => x.UserId)
            .IsUnique()
            .HasFilter("[IsRunning] = 1")
            .HasDatabaseName("UX_TimeEntries_ActiveTimer_PerUser");
    }
}
