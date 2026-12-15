namespace PMS.Domain.Enums;

/// <summary>
/// Состояния табеля учёта рабочего времени.
/// </summary>
public enum TimesheetStatus
{
    /// <summary>Табель редактируется.</summary>
    Draft = 1,
    /// <summary>Табель отправлен на утверждение.</summary>
    Submitted = 2,
    /// <summary>Табель утверждён.</summary>
    Approved = 3,
    /// <summary>Табель отклонён.</summary>
    Rejected = 4
}
