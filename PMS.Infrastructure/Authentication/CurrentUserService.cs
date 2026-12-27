using System.Security.Claims;

using Microsoft.AspNetCore.Http;

using PMS.Application.Abstractions.Services;
using PMS.Domain.Enums;

namespace PMS.Infrastructure.Authentication;

/// <summary>
/// Предоставляет информацию о текущем аутентифицированном пользователе
/// из <see cref="HttpContext.User"/>.
/// </summary>
public sealed class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _accessor;

    /// <summary>Создаёт сервис.</summary>
    /// <param name="accessor">Аксессор <see cref="HttpContext"/>.</param>
    public CurrentUserService(IHttpContextAccessor accessor)
    {
        ArgumentNullException.ThrowIfNull(accessor);
        _accessor = accessor;
    }

    /// <inheritdoc />
    public Guid UserId
    {
        get
        {
            var value = _accessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.TryParse(value, out var id) ? id : Guid.Empty;
        }
    }

    /// <inheritdoc />
    public UserRole Role
    {
        get
        {
            var value = _accessor.HttpContext?.User.FindFirstValue(ClaimTypes.Role);
            return Enum.TryParse<UserRole>(value, ignoreCase: false, out var role)
                ? role
                : UserRole.Employee;
        }
    }

    /// <inheritdoc />
    public bool IsAuthenticated =>
        _accessor.HttpContext?.User?.Identity?.IsAuthenticated ?? false;
}
