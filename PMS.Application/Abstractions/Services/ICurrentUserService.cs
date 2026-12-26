using PMS.Domain.Enums;

namespace PMS.Application.Abstractions.Services;

/// <summary>
/// Предоставляет информацию о текущем аутентифицированном пользователе.
/// </summary>
public interface ICurrentUserService
{
    /// <summary>Идентификатор текущего пользователя.</summary>
    Guid UserId { get; }

    /// <summary>Системная роль текущего пользователя.</summary>
    UserRole Role { get; }

    /// <summary>Признак того, что запрос выполняется аутентифицированным пользователем.</summary>
    bool IsAuthenticated { get; }
}
