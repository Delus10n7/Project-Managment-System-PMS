namespace PMS.Domain.Enums;

/// <summary>
/// Приоритет рабочей задачи.
/// </summary>
public enum WorkTaskPriority
{
    /// <summary>Низкий приоритет.</summary>
    Low = 1,
    /// <summary>Обычный приоритет.</summary>
    Normal = 2,
    /// <summary>Высокий приоритет.</summary>
    High = 3,
    /// <summary>Критический приоритет.</summary>
    Critical = 4
}
