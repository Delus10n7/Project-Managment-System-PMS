using MediatR;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Common;
using PMS.Application.Features.WorkTasks.Common;

namespace PMS.Application.Features.WorkTasks.GetWorkTaskById;

/// <summary>Обработчик запроса задачи по идентификатору.</summary>
internal sealed class GetWorkTaskByIdQueryHandler
    : IRequestHandler<GetWorkTaskByIdQuery, Result<WorkTaskResult>>
{
    private readonly IWorkTaskRepository _tasks;

    /// <summary>Создаёт обработчик.</summary>
    public GetWorkTaskByIdQueryHandler(IWorkTaskRepository tasks)
    {
        _tasks = tasks;
    }

    /// <inheritdoc />
    public async Task<Result<WorkTaskResult>> Handle(
        GetWorkTaskByIdQuery request, CancellationToken cancellationToken)
    {
        var task = await _tasks.GetByIdAsync(request.WorkTaskId, cancellationToken);
        if (task is null)
            return Result<WorkTaskResult>.Fail(Errors.NotFound("Задача не найдена."));

        return Result<WorkTaskResult>.Success(WorkTaskResult.From(task));
    }
}
