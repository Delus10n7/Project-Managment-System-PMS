namespace PMS.Domain.Enums;

/// <summary>
/// Типы действий, фиксируемых в журнале аудита.
/// </summary>
public enum AuditAction
{
    /// <summary>Создание объекта.</summary>
    Created = 1,
    /// <summary>Изменение объекта.</summary>
    Updated = 2,
    /// <summary>Удаление объекта.</summary>
    Deleted = 3,
    /// <summary>Утверждение объекта.</summary>
    Approved = 4,
    /// <summary>Отклонение объекта.</summary>
    Rejected = 5,
    /// <summary>Корректировка записи рабочего времени.</summary>
    TimeEntryCorrected = 6
}
