using System.Security.Claims;

using Microsoft.AspNetCore.SignalR;

namespace PMS.API.Hubs;

/// <summary>
/// Сопоставляет SignalR-соединение с идентификатором пользователя
/// на основе claim <see cref="ClaimTypes.NameIdentifier"/> из JWT.
/// Используется для адресной рассылки через <c>IHubContext.Clients.User(userId)</c>.
/// </summary>
public sealed class NameIdentifierUserIdProvider : IUserIdProvider
{
    /// <inheritdoc />
    public string? GetUserId(HubConnectionContext connection)
    {
        ArgumentNullException.ThrowIfNull(connection);
        return connection.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    }
}
