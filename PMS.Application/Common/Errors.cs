namespace PMS.Application.Common;

/// <summary>
/// Фабрика типовых ошибок предметной области.
/// </summary>
public static class Errors
{
    /// <summary>Ресурс не найден.</summary>
    /// <param name="message">Описание ошибки.</param>
    public static Error NotFound(string message) => new("NotFound", message);

    /// <summary>Конфликт состояния или дублирование.</summary>
    /// <param name="message">Описание ошибки.</param>
    public static Error Conflict(string message) => new("Conflict", message);

    /// <summary>Ошибка валидации входных данных.</summary>
    /// <param name="message">Описание ошибки.</param>
    public static Error Validation(string message) => new("Validation", message);

    /// <summary>Ошибка аутентификации.</summary>
    /// <param name="message">Описание ошибки.</param>
    public static Error Unauthorized(string message) => new("Unauthorized", message);

    /// <summary>Недостаточно прав.</summary>
    /// <param name="message">Описание ошибки.</param>
    public static Error Forbidden(string message) => new("Forbidden", message);

    /// <summary>Некорректный запрос.</summary>
    /// <param name="message">Описание ошибки.</param>
    public static Error BadRequest(string message) => new("BadRequest", message);
}
