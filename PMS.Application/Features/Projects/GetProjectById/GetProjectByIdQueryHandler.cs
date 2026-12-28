using MediatR;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Common;
using PMS.Application.Features.Projects.Common;

namespace PMS.Application.Features.Projects.GetProjectById;

/// <summary>Обработчик запроса проекта по идентификатору.</summary>
internal sealed class GetProjectByIdQueryHandler
    : IRequestHandler<GetProjectByIdQuery, Result<ProjectResult>>
{
    private readonly IProjectRepository _projects;

    /// <summary>Создаёт обработчик.</summary>
    public GetProjectByIdQueryHandler(IProjectRepository projects)
    {
        _projects = projects;
    }

    /// <inheritdoc />
    public async Task<Result<ProjectResult>> Handle(
        GetProjectByIdQuery request, CancellationToken cancellationToken)
    {
        var project = await _projects.GetByIdAsync(request.ProjectId, cancellationToken);
        if (project is null)
            return Result<ProjectResult>.Fail(Errors.NotFound("Проект не найден."));

        return Result<ProjectResult>.Success(ProjectResult.From(project));
    }
}
