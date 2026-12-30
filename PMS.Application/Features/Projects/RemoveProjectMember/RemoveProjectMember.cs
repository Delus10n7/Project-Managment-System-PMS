using MediatR;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Common;
using PMS.Domain.Enums;

namespace PMS.Application.Features.Projects.RemoveProjectMember;

/// <summary>
/// Команда удаления участника из проекта.
/// Владелец проекта (<see cref="ProjectMemberRole.Owner"/>) не может быть удалён.
/// </summary>
/// <param name="ProjectId">Идентификатор проекта.</param>
/// <param name="UserId">Идентификатор пользователя.</param>
public sealed record RemoveProjectMemberCommand(Guid ProjectId, Guid UserId)
    : IRequest<Result<bool>>;

/// <summary>Обработчик команды удаления участника из проекта.</summary>
internal sealed class RemoveProjectMemberCommandHandler
    : IRequestHandler<RemoveProjectMemberCommand, Result<bool>>
{
    private readonly IProjectMemberRepository _members;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>Создаёт обработчик.</summary>
    public RemoveProjectMemberCommandHandler(
        IProjectMemberRepository members,
        IUnitOfWork unitOfWork)
    {
        _members = members;
        _unitOfWork = unitOfWork;
    }

    /// <inheritdoc />
    public async Task<Result<bool>> Handle(
        RemoveProjectMemberCommand request, CancellationToken cancellationToken)
    {
        var member = await _members.GetByProjectAndUserAsync(
            request.ProjectId, request.UserId, cancellationToken);
        if (member is null)
            return Result<bool>.Fail(Errors.NotFound("Участник не найден."));

        if (member.Role == ProjectMemberRole.Owner)
            return Result<bool>.Fail(Errors.Conflict("Нельзя удалить владельца проекта."));

        _members.Remove(member);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<bool>.Success(true);
    }
}
