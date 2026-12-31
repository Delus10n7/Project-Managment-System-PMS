using PMS.Domain.Entities;

namespace PMS.Application.Features.Stages.Common;

/// <summary>Проекция этапа проекта.</summary>
/// <param name="Id">Идентификатор.</param>
/// <param name="ProjectId">Идентификатор проекта.</param>
/// <param name="Name">Название.</param>
/// <param name="Description">Описание.</param>
/// <param name="StartDate">Дата начала.</param>
/// <param name="EndDate">Дата окончания.</param>
/// <param name="Order">Порядковый номер.</param>
/// <param name="CreatedAtUtc">Момент создания в UTC.</param>
/// <param name="UpdatedAtUtc">Момент изменения в UTC.</param>
public sealed record ProjectStageResult(
    Guid Id,
    Guid ProjectId,
    string Name,
    string? Description,
    DateOnly? StartDate,
    DateOnly? EndDate,
    int Order,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc)
{
    /// <summary>Преобразует доменную сущность в проекцию.</summary>
    /// <param name="stage">Этап проекта.</param>
    public static ProjectStageResult From(ProjectStage stage)
    {
        ArgumentNullException.ThrowIfNull(stage);
        return new ProjectStageResult(
            stage.Id,
            stage.ProjectId,
            stage.Name,
            stage.Description,
            stage.StartDate,
            stage.EndDate,
            stage.Order,
            stage.CreatedAtUtc,
            stage.UpdatedAtUtc);
    }
}
