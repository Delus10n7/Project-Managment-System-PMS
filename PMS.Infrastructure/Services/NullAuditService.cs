using PMS.Application.Abstractions.Services;
using PMS.Domain.Enums;

namespace PMS.Infrastructure.Services;

/// <summary>
/// Заглушка сервиса аудита.
/// </summary>
internal sealed class NullAuditService : IAuditService
{
    /// <inheritdoc />
    public Task LogAsync(
        string entityType,
        Guid entityId,
        AuditAction action,
        string description,
        string? oldValues,
        string? newValues,
        CancellationToken cancellationToken)
        => Task.CompletedTask;
}
