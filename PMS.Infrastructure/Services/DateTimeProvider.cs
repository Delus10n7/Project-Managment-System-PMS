using PMS.Application.Abstractions.Services;

namespace PMS.Infrastructure.Services;

/// <summary>
/// Провайдер системного времени на основе <see cref="DateTime.UtcNow"/>.
/// </summary>
public sealed class DateTimeProvider : IDateTimeProvider
{
    /// <inheritdoc />
    public DateTime UtcNow => DateTime.UtcNow;

    /// <inheritdoc />
    public DateOnly UtcToday => DateOnly.FromDateTime(DateTime.UtcNow);
}
