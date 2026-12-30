using PMS.Domain.Entities;
using PMS.Domain.Enums;

namespace PMS.Application.Features.Admin.Users.Common;

/// <summary>Проекция пользователя для административной панели.</summary>
/// <param name="Id">Идентификатор.</param>
/// <param name="FirstName">Имя.</param>
/// <param name="LastName">Фамилия.</param>
/// <param name="Email">Email.</param>
/// <param name="Role">Системная роль.</param>
/// <param name="PositionId">Должность (id).</param>
/// <param name="PositionName">Название должности (если задана).</param>
/// <param name="IsActive">Активность учётной записи.</param>
/// <param name="HourlyRate">Ставка за час.</param>
/// <param name="CreatedAtUtc">Дата создания в UTC.</param>
/// <param name="UpdatedAtUtc">Дата изменения в UTC.</param>
public sealed record UserListItemResult(
    Guid Id,
    string FirstName,
    string LastName,
    string Email,
    UserRole Role,
    Guid? PositionId,
    string? PositionName,
    bool IsActive,
    decimal? HourlyRate,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc)
{
    /// <summary>Преобразует доменную сущность в проекцию.</summary>
    /// <param name="user">Пользователь (с загруженной <see cref="User.Position"/>).</param>
    public static UserListItemResult From(User user)
    {
        ArgumentNullException.ThrowIfNull(user);
        return new UserListItemResult(
            user.Id,
            user.FirstName,
            user.LastName,
            user.Email,
            user.Role,
            user.PositionId,
            user.Position?.Name,
            user.IsActive,
            user.HourlyRate,
            user.CreatedAtUtc,
            user.UpdatedAtUtc);
    }
}
