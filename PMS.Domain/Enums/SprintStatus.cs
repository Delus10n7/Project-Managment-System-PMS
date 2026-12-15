namespace PMS.Domain.Enums;

/// <summary>
/// Состояния жизненного цикла спринта.
/// </summary>
public enum SprintStatus
{
    /// <summary>Спринт запланирован, но ещё не запущен.</summary>
    Planned = 1,

    /// <summary>Спринт выполняется.</summary>
    Active = 2,

    /// <summary>Спринт завершён.</summary>
    Completed = 3
}
