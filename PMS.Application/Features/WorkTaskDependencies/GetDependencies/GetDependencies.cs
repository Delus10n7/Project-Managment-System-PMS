using MediatR;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Common;
using PMS.Application.Features.WorkTaskDependencies.Common;

namespace PMS.Application.Features.WorkTaskDependencies.GetDependencies;

/// <summary>Запрос зависимостей задачи (в обе стороны).</summary>
/// <param name="WorkTaskId">Идентификатор задачи.</param>
public sealed record GetWorkTaskDependenciesQuery(Guid WorkTaskId)
    : IRequest<Result<WorkTaskDependenciesResult>>;

/// <summary>Обработчик запроса зависимостей задачи.</summary>
internal sealed class GetWorkTaskDependenciesQueryHandler
    : IRequestHandler<GetWorkTaskDependenciesQuery, Result<WorkTaskDependenciesResult>>
{
    private readonly IWorkTaskRepository _tasks;
    private readonly IWorkTaskDependencyRepository _dependencies;

    /// <summary>Создаёт обработчик.</summary>
    public GetWorkTaskDependenciesQueryHandler(
        IWorkTaskRepository tasks,
        IWorkTaskDependencyRepository dependencies)
    {
        _tasks = tasks;
        _dependencies = dependencies;
    }

    /// <inheritdoc />
    public async Task<Result<WorkTaskDependenciesResult>> Handle(
        GetWorkTaskDependenciesQuery request, CancellationToken cancellationToken)
    {
        var task = await _tasks.GetByIdAsync(request.WorkTaskId, cancellationToken);
        if (task is null)
            return Result<WorkTaskDependenciesResult>.Fail(
                Errors.NotFound("Задача не найдена."));

        var dependencies = await _dependencies.GetDependenciesAsync(
            request.WorkTaskId, cancellationToken);
        var dependents = await _dependencies.GetDependentsAsync(
            request.WorkTaskId, cancellationToken);

        return Result<WorkTaskDependenciesResult>.Success(new WorkTaskDependenciesResult(
            dependencies.Select(WorkTaskDependencyResult.From).ToList(),
            dependents.Select(WorkTaskDependencyResult.From).ToList()));
    }
}
