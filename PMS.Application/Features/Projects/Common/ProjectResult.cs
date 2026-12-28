using PMS.Domain.Entities;
using PMS.Domain.Enums;

namespace PMS.Application.Features.Projects.Common;

/// <summary>
/// Проекция проекта для возврата в API и для NSwag-клиента.
/// </summary>
/// <param name="Id">Идентификатор.</param>
/// <param name="Name">Название.</param>
/// <param name="Description">Описание.</param>
/// <param name="StartDate">Дата начала.</param>
/// <param name="EndDate">Плановая дата окончания.</param>
/// <param name="Budget">Бюджет.</param>
/// <param name="ManagerId">Идентификатор руководителя.</param>
/// <param name="Status">Текущее состояние.</param>
/// <param name="CreatedAtUtc">Дата создания в UTC.</param>
/// <param name="UpdatedAtUtc">Дата последнего изменения в UTC.</param>
public sealed record ProjectResult(
    Guid Id,
    string Name,
    string? Description,
    DateOnly StartDate,
    DateOnly? EndDate,
    decimal? Budget,
    Guid ManagerId,
    ProjectStatus Status,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc)
{
    /// <summary>Преобразует доменную сущность в результат сценария.</summary>
    /// <param name="project">Проект.</param>
    public static ProjectResult From(Project project)
    {
        ArgumentNullException.ThrowIfNull(project);
        return new ProjectResult(
            project.Id,
            project.Name,
            project.Description,
            project.StartDate,
            project.EndDate,
            project.Budget,
            project.ManagerId,
            project.Status,
            project.CreatedAtUtc,
            project.UpdatedAtUtc);
    }
}
