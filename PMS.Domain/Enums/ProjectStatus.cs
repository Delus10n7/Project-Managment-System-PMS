namespace PMS.Domain.Enums;

/// <summary>
/// Состояния жизненного цикла проекта.
/// </summary>
public enum ProjectStatus
{
    /// <summary>Черновик проекта.</summary>
    Draft = 1,
    /// <summary>Проект выполняется.</summary>
    Active = 2,
    /// <summary>Проект временно приостановлен.</summary>
    OnHold = 3,
    /// <summary>Проект завершён.</summary>
    Completed = 4,
    /// <summary>Проект отменён.</summary>
    Cancelled = 5
}
