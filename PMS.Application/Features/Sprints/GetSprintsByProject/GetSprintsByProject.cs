using MediatR;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Common;
using PMS.Application.Features.Sprints.Common;

namespace PMS.Application.Features.Sprints.GetSprintsByProject;

/// <summary>Запрос списка спринтов проекта.</summary>
/// <param name="ProjectId">Идентификатор проекта.</param>
public sealed record GetSprintsByProjectQuery(Guid ProjectId)
    : IRequest<Result<IReadOnlyList<SprintResult>>>;

/// <summary>Обработчик запроса списка спринтов проекта.</summary>
internal sealed class GetSprintsByProjectQueryHandler
    : IRequestHandler<GetSprintsByProjectQuery, Result<IReadOnlyList<SprintResult>>>
{
    private readonly ISprintRepository _sprints;
    private readonly IProjectRepository _projects;

    /// <summary>Создаёт обработчик.</summary>
    public GetSprintsByProjectQueryHandler(
        ISprintRepository sprints,
        IProjectRepository projects)
    {
        _sprints = sprints;
        _projects = projects;
    }

    /// <inheritdoc />
    public async Task<Result<IReadOnlyList<SprintResult>>> Handle(
        GetSprintsByProjectQuery request, CancellationToken cancellationToken)
    {
        var project = await _projects.GetByIdAsync(request.ProjectId, cancellationToken);
        if (project is null)
            return Result<IReadOnlyList<SprintResult>>.Fail(
                Errors.NotFound("Проект не найден."));

        var sprints = await _sprints.GetByProjectAsync(request.ProjectId, cancellationToken);
        var result = sprints.Select(SprintResult.From).ToList();
        return Result<IReadOnlyList<SprintResult>>.Success(result);
    }
}
