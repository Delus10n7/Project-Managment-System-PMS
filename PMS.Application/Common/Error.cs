namespace PMS.Application.Common;

/// <summary>
/// Описание ошибки, возвращаемой из сценария использования.
/// </summary>
/// <param name="Code">Машиночитаемый код ошибки (например, <c>NotFound</c>, <c>Conflict</c>).</param>
/// <param name="Message">Человекочитаемое описание ошибки.</param>
public sealed record Error(string Code, string Message);
