using PMS.Domain.Entities;

namespace PMS.Application.Features.WorkTaskTypes.Common;

/// <summary>Проекция типа задачи.</summary>
/// <param name="Id">Идентификатор.</param>
/// <param name="Name">Название.</param>
/// <param name="Description">Описание.</param>
/// <param name="IsActive">Признак активности.</param>
/// <param name="CreatedAtUtc">Момент создания в UTC.</param>
/// <param name="UpdatedAtUtc">Момент изменения в UTC.</param>
public sealed record WorkTaskTypeResult(
    Guid Id,
    string Name,
    string? Description,
    bool IsActive,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc)
{
    /// <summary>Преобразует доменную сущность в проекцию.</summary>
    /// <param name="type">Тип задачи.</param>
    public static WorkTaskTypeResult From(WorkTaskType type)
    {
        ArgumentNullException.ThrowIfNull(type);
        return new WorkTaskTypeResult(
            type.Id, type.Name, type.Description, type.IsActive,
            type.CreatedAtUtc, type.UpdatedAtUtc);
    }
}
