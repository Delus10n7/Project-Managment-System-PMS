namespace PMS.Domain.Enums;

/// <summary>
/// Способ регистрации затраченного рабочего времени.
/// </summary>
public enum TimeEntrySource
{
    /// <summary>Время зарегистрировано таймером.</summary>
    Timer = 1,
    /// <summary>Время внесено пользователем вручную.</summary>
    Manual = 2
}
