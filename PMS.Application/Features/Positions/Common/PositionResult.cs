using PMS.Domain.Entities;

namespace PMS.Application.Features.Positions.Common;

/// <summary>Проекция должности.</summary>
/// <param name="Id">Идентификатор.</param>
/// <param name="Name">Название.</param>
/// <param name="Description">Описание.</param>
/// <param name="IsActive">Признак активности.</param>
/// <param name="DefaultHourlyRate">Ставка по умолчанию.</param>
/// <param name="CreatedAtUtc">Момент создания в UTC.</param>
/// <param name="UpdatedAtUtc">Момент изменения в UTC.</param>
public sealed record PositionResult(
    Guid Id,
    string Name,
    string? Description,
    bool IsActive,
    decimal? DefaultHourlyRate,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc)
{
    /// <summary>Преобразует доменную сущность в проекцию.</summary>
    /// <param name="position">Должность.</param>
    public static PositionResult From(Position position)
    {
        ArgumentNullException.ThrowIfNull(position);
        return new PositionResult(
            position.Id,
            position.Name,
            position.Description,
            position.IsActive,
            position.DefaultHourlyRate,
            position.CreatedAtUtc,
            position.UpdatedAtUtc);
    }
}
