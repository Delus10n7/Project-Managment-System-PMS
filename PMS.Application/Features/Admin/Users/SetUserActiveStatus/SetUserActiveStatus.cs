using System.Text.Json;

using MediatR;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Abstractions.Services;
using PMS.Application.Common;
using PMS.Application.Features.Admin.Users.Common;
using PMS.Domain.Entities;
using PMS.Domain.Enums;

namespace PMS.Application.Features.Admin.Users.SetUserActiveStatus;

/// <summary>
/// Команда активации/деактивации учётной записи.
/// </summary>
/// <param name="UserId">Идентификатор пользователя.</param>
/// <param name="IsActive">Новое состояние.</param>
public sealed record SetUserActiveStatusCommand(Guid UserId, bool IsActive)
    : IRequest<Result<UserListItemResult>>;

/// <summary>
/// Обработчик команды смены активности пользователя.
/// Запрещает администратору деактивировать самого себя.
/// </summary>
internal sealed class SetUserActiveStatusCommandHandler
    : IRequestHandler<SetUserActiveStatusCommand, Result<UserListItemResult>>
{
    private readonly IUserRepository _users;
    private readonly ICurrentUserService _currentUser;
    private readonly IAuditService _audit;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>Создаёт обработчик.</summary>
    public SetUserActiveStatusCommandHandler(
        IUserRepository users,
        ICurrentUserService currentUser,
        IAuditService audit,
        IUnitOfWork unitOfWork)
    {
        _users = users;
        _currentUser = currentUser;
        _audit = audit;
        _unitOfWork = unitOfWork;
    }

    /// <inheritdoc />
    public async Task<Result<UserListItemResult>> Handle(
        SetUserActiveStatusCommand request, CancellationToken cancellationToken)
    {
        var user = await _users.GetByIdAsync(request.UserId, cancellationToken);
        if (user is null)
            return Result<UserListItemResult>.Fail(Errors.NotFound("Пользователь не найден."));

        if (!request.IsActive && user.Id == _currentUser.UserId)
            return Result<UserListItemResult>.Fail(
                Errors.Conflict("Нельзя деактивировать собственную учётную запись."));

        if (user.IsActive == request.IsActive)
            return Result<UserListItemResult>.Success(UserListItemResult.From(user));

        var oldActive = user.IsActive;
        if (request.IsActive)
            user.Activate();
        else
            user.Deactivate();

        await _audit.LogAsync(
            nameof(User),
            user.Id,
            AuditAction.Updated,
            $"Изменение активности пользователя {user.Email}: {oldActive} → {request.IsActive}.",
            oldValues: JsonSerializer.Serialize(new { IsActive = oldActive }),
            newValues: JsonSerializer.Serialize(new { IsActive = request.IsActive }),
            cancellationToken);

        _users.Update(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<UserListItemResult>.Success(UserListItemResult.From(user));
    }
}
