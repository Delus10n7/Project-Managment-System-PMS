using MediatR;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Common;
using PMS.Application.Features.Admin.Users.Common;

namespace PMS.Application.Features.Admin.Users.AssignUserPosition;

/// <summary>
/// Команда назначения пользователю должности.
/// </summary>
/// <param name="UserId">Идентификатор пользователя.</param>
/// <param name="PositionId">Идентификатор должности или <c>null</c> для снятия.</param>
public sealed record AssignUserPositionCommand(Guid UserId, Guid? PositionId)
    : IRequest<Result<UserListItemResult>>;

/// <summary>Обработчик команды назначения должности.</summary>
internal sealed class AssignUserPositionCommandHandler
    : IRequestHandler<AssignUserPositionCommand, Result<UserListItemResult>>
{
    private readonly IUserRepository _users;
    private readonly IPositionRepository _positions;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>Создаёт обработчик.</summary>
    public AssignUserPositionCommandHandler(
        IUserRepository users,
        IPositionRepository positions,
        IUnitOfWork unitOfWork)
    {
        _users = users;
        _positions = positions;
        _unitOfWork = unitOfWork;
    }

    /// <inheritdoc />
    public async Task<Result<UserListItemResult>> Handle(
        AssignUserPositionCommand request, CancellationToken cancellationToken)
    {
        var user = await _users.GetByIdAsync(request.UserId, cancellationToken);
        if (user is null)
            return Result<UserListItemResult>.Fail(Errors.NotFound("Пользователь не найден."));

        if (request.PositionId.HasValue)
        {
            var position = await _positions.GetByIdAsync(request.PositionId.Value, cancellationToken);
            if (position is null)
                return Result<UserListItemResult>.Fail(Errors.NotFound("Должность не найдена."));
        }

        user.AssignPosition(request.PositionId);

        _users.Update(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<UserListItemResult>.Success(UserListItemResult.From(user));
    }
}
