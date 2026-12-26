namespace PMS.Application.Abstractions.Services;

/// <summary>
/// Абстракция над системными часами для тестируемости сценариев.
/// </summary>
public interface IDateTimeProvider
{
    /// <summary>Текущее время в UTC.</summary>
    DateTime UtcNow { get; }

    /// <summary>Текущая дата в UTC.</summary>
    DateOnly UtcToday { get; }
}
