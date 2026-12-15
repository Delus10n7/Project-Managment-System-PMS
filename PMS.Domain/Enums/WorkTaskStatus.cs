namespace PMS.Domain.Enums;

/// <summary>
/// Состояния выполнения рабочей задачи.
/// </summary>
public enum WorkTaskStatus
{
    /// <summary>Задача создана и ожидает начала.</summary>
    New = 1,
    /// <summary>Задача выполняется.</summary>
    InProgress = 2,
    /// <summary>Выполнение задачи приостановлено.</summary>
    OnHold = 3,
    /// <summary>Задача выполнена.</summary>
    Completed = 4,
    /// <summary>Задача отменена.</summary>
    Cancelled = 5
}
