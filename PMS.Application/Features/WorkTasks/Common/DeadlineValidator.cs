using PMS.Application.Common;
using PMS.Domain.Entities;

namespace PMS.Application.Features.WorkTasks.Common;

/// <summary>
/// Проверка согласованности крайнего срока задачи со сроками проекта.
/// Используется в сценариях создания и изменения задачи.
/// </summary>
internal static class DeadlineValidator
{
    /// <summary>
    /// Проверяет, что крайний срок задачи попадает в сроки проекта.
    /// Возвращает <c>null</c> при успехе или <see cref="Error"/> с кодом <c>Validation</c>.
    /// </summary>
    /// <param name="deadline">Крайний срок задачи (может быть не задан).</param>
    /// <param name="project">Проект.</param>
    public static Error? Validate(DateOnly? deadline, Project project)
    {
        if (!deadline.HasValue)
            return null;

        if (deadline.Value < project.StartDate)
            return Errors.Validation(
                "Крайний срок задачи не может быть раньше даты начала проекта.");

        if (project.EndDate.HasValue && deadline.Value > project.EndDate.Value)
            return Errors.Validation(
                "Крайний срок задачи не может быть позже плановой даты окончания проекта.");

        return null;
    }
}
