using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using PMS.Domain.Entities;

namespace PMS.Infrastructure.Persistence.Configurations;

/// <summary>Настраивает отображение должностей на таблицу Positions.</summary>
public sealed class PositionConfiguration : IEntityTypeConfiguration<Position>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Position> builder)
    {
        builder.ToTable("Positions", table =>
        {
            table.HasCheckConstraint("CK_Positions_DefaultHourlyRate_NonNegative",
                "[DefaultHourlyRate] IS NULL OR [DefaultHourlyRate] >= 0");
        });

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Description).HasMaxLength(500);
        builder.Property(x => x.IsActive).IsRequired();
        builder.Property(x => x.DefaultHourlyRate).HasPrecision(18, 2);

        builder.HasMany(x => x.Users)
            .WithOne(x => x.Position)
            .HasForeignKey(x => x.PositionId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
