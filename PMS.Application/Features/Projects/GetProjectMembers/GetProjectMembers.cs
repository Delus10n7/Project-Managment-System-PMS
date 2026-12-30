using MediatR;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Common;
using PMS.Application.Features.Projects.Common;

namespace PMS.Application.Features.Projects.GetProjectMembers;

/// <summary>Запрос списка участников проекта.</summary>
/// <param name="ProjectId">Идентификатор проекта.</param>
public sealed record GetProjectMembersQuery(Guid ProjectId)
    : IRequest<Result<IReadOnlyList<ProjectMemberResult>>>;

/// <summary>Обработчик запроса списка участников проекта.</summary>
internal sealed class GetProjectMembersQueryHandler
    : IRequestHandler<GetProjectMembersQuery, Result<IReadOnlyList<ProjectMemberResult>>>
{
    private readonly IProjectRepository _projects;
    private readonly IProjectMemberRepository _members;

    /// <summary>Создаёт обработчик.</summary>
    public GetProjectMembersQueryHandler(
        IProjectRepository projects,
        IProjectMemberRepository members)
    {
        _projects = projects;
        _members = members;
    }

    /// <inheritdoc />
    public async Task<Result<IReadOnlyList<ProjectMemberResult>>> Handle(
        GetProjectMembersQuery request, CancellationToken cancellationToken)
    {
        var project = await _projects.GetByIdAsync(request.ProjectId, cancellationToken);
        if (project is null)
            return Result<IReadOnlyList<ProjectMemberResult>>.Fail(
                Errors.NotFound("Проект не найден."));

        var members = await _members.GetByProjectAsync(request.ProjectId, cancellationToken);
        var result = members.Select(ProjectMemberResult.From).ToList();
        return Result<IReadOnlyList<ProjectMemberResult>>.Success(result);
    }
}
