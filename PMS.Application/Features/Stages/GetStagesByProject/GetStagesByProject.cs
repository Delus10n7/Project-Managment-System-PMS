using MediatR;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Common;
using PMS.Application.Features.Stages.Common;

namespace PMS.Application.Features.Stages.GetStagesByProject;

/// <summary>Запрос списка этапов проекта.</summary>
/// <param name="ProjectId">Идентификатор проекта.</param>
public sealed record GetStagesByProjectQuery(Guid ProjectId)
    : IRequest<Result<IReadOnlyList<ProjectStageResult>>>;

/// <summary>Обработчик запроса этапов проекта.</summary>
internal sealed class GetStagesByProjectQueryHandler
    : IRequestHandler<GetStagesByProjectQuery, Result<IReadOnlyList<ProjectStageResult>>>
{
    private readonly IProjectStageRepository _stages;
    private readonly IProjectRepository _projects;

    /// <summary>Создаёт обработчик.</summary>
    public GetStagesByProjectQueryHandler(
        IProjectStageRepository stages,
        IProjectRepository projects)
    {
        _stages = stages;
        _projects = projects;
    }

    /// <inheritdoc />
    public async Task<Result<IReadOnlyList<ProjectStageResult>>> Handle(
        GetStagesByProjectQuery request, CancellationToken cancellationToken)
    {
        var project = await _projects.GetByIdAsync(request.ProjectId, cancellationToken);
        if (project is null)
            return Result<IReadOnlyList<ProjectStageResult>>.Fail(
                Errors.NotFound("Проект не найден."));

        var stages = await _stages.GetByProjectAsync(request.ProjectId, cancellationToken);
        var result = stages.Select(ProjectStageResult.From).ToList();
        return Result<IReadOnlyList<ProjectStageResult>>.Success(result);
    }
}
