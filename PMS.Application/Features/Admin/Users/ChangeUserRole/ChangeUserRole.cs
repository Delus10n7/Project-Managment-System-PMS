using System.Text.Json;

using FluentValidation;

using MediatR;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Abstractions.Services;
using PMS.Application.Common;
using PMS.Application.Features.Admin.Users.Common;
using PMS.Domain.Entities;
using PMS.Domain.Enums;

namespace PMS.Application.Features.Admin.Users.ChangeUserRole;

/// <summary>
/// Команда смены системной роли пользователя.
/// </summary>
/// <param name="UserId">Идентификатор пользователя.</param>
/// <param name="NewRole">Новая роль.</param>
public sealed record ChangeUserRoleCommand(Guid UserId, UserRole NewRole)
    : IRequest<Result<UserListItemResult>>;

/// <summary>Валидатор команды смены роли.</summary>
internal sealed class ChangeUserRoleCommandValidator
    : AbstractValidator<ChangeUserRoleCommand>
{
    /// <summary>Создаёт валидатор.</summary>
    public ChangeUserRoleCommandValidator()
    {
        RuleFor(x => x.UserId).NotEmpty().WithMessage("Идентификатор пользователя обязателен.");
        RuleFor(x => x.NewRole).IsInEnum().WithMessage("Некорректная роль.");
    }
}

/// <summary>
/// Обработчик команды смены роли.
/// Защищает от снятия роли администратора у последнего администратора.
/// </summary>
internal sealed class ChangeUserRoleCommandHandler
    : IRequestHandler<ChangeUserRoleCommand, Result<UserListItemResult>>
{
    private readonly IUserRepository _users;
    private readonly IAuditService _audit;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>Создаёт обработчик.</summary>
    public ChangeUserRoleCommandHandler(
        IUserRepository users,
        IAuditService audit,
        IUnitOfWork unitOfWork)
    {
        _users = users;
        _audit = audit;
        _unitOfWork = unitOfWork;
    }

    /// <inheritdoc />
    public async Task<Result<UserListItemResult>> Handle(
        ChangeUserRoleCommand request, CancellationToken cancellationToken)
    {
        var user = await _users.GetByIdAsync(request.UserId, cancellationToken);
        if (user is null)
            return Result<UserListItemResult>.Fail(Errors.NotFound("Пользователь не найден."));

        if (user.Role == request.NewRole)
            return Result<UserListItemResult>.Success(UserListItemResult.From(user));

        // Защита от снятия последнего администратора.
        if (user.Role == UserRole.Administrator
            && request.NewRole != UserRole.Administrator
            && !await _users.HasOtherAdminAsync(user.Id, cancellationToken))
            return Result<UserListItemResult>.Fail(
                Errors.Conflict("Нельзя снять роль администратора у последнего администратора."));

        var oldRole = user.Role;
        user.ChangeRole(request.NewRole);

        await _audit.LogAsync(
            nameof(User),
            user.Id,
            AuditAction.Updated,
            $"Смена роли пользователя {user.Email}: {oldRole} → {request.NewRole}.",
            oldValues: JsonSerializer.Serialize(new { Role = oldRole.ToString() }),
            newValues: JsonSerializer.Serialize(new { Role = request.NewRole.ToString() }),
            cancellationToken);

        _users.Update(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<UserListItemResult>.Success(UserListItemResult.From(user));
    }
}
