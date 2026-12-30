using MediatR;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Common;
using PMS.Application.Features.Projects.Common;
using PMS.Domain.Entities;
using PMS.Domain.Enums;

namespace PMS.Application.Features.Projects.AddProjectMember;

/// <summary>Команда добавления участника в проект.</summary>
/// <param name="ProjectId">Идентификатор проекта.</param>
/// <param name="UserId">Идентификатор пользователя.</param>
/// <param name="Role">Роль в проекте.</param>
public sealed record AddProjectMemberCommand(
    Guid ProjectId,
    Guid UserId,
    ProjectMemberRole Role) : IRequest<Result<ProjectMemberResult>>;

/// <summary>Обработчик команды добавления участника.</summary>
internal sealed class AddProjectMemberCommandHandler
    : IRequestHandler<AddProjectMemberCommand, Result<ProjectMemberResult>>
{
    private readonly IProjectRepository _projects;
    private readonly IUserRepository _users;
    private readonly IProjectMemberRepository _members;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>Создаёт обработчик.</summary>
    public AddProjectMemberCommandHandler(
        IProjectRepository projects,
        IUserRepository users,
        IProjectMemberRepository members,
        IUnitOfWork unitOfWork)
    {
        _projects = projects;
        _users = users;
        _members = members;
        _unitOfWork = unitOfWork;
    }

    /// <inheritdoc />
    public async Task<Result<ProjectMemberResult>> Handle(
        AddProjectMemberCommand request, CancellationToken cancellationToken)
    {
        var project = await _projects.GetByIdAsync(request.ProjectId, cancellationToken);
        if (project is null)
            return Result<ProjectMemberResult>.Fail(Errors.NotFound("Проект не найден."));

        var user = await _users.GetByIdAsync(request.UserId, cancellationToken);
        if (user is null)
            return Result<ProjectMemberResult>.Fail(Errors.NotFound("Пользователь не найден."));

        var existing = await _members.GetByProjectAndUserAsync(
            request.ProjectId, request.UserId, cancellationToken);
        if (existing is not null)
            return Result<ProjectMemberResult>.Fail(
                Errors.Conflict("Пользователь уже состоит в проекте."));

        var member = new ProjectMember(request.ProjectId, request.UserId, request.Role);

        await _members.AddAsync(member, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<ProjectMemberResult>.Success(ProjectMemberResult.From(member));
    }
}
