using MediatR;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Abstractions.Services;
using PMS.Application.Common;
using PMS.Application.Features.WorkTasks.Common;

namespace PMS.Application.Features.WorkTasks.GetMyTasks;

/// <summary>
/// Обработчик запроса задач текущего пользователя.
/// Отменённые задачи не возвращаются (фильтр в репозитории).
/// </summary>
internal sealed class GetMyTasksQueryHandler
    : IRequestHandler<GetMyTasksQuery, Result<IReadOnlyList<WorkTaskResult>>>
{
    private readonly IWorkTaskRepository _tasks;
    private readonly ICurrentUserService _currentUser;

    /// <summary>Создаёт обработчик.</summary>
    public GetMyTasksQueryHandler(
        IWorkTaskRepository tasks,
        ICurrentUserService currentUser)
    {
        _tasks = tasks;
        _currentUser = currentUser;
    }

    /// <inheritdoc />
    public async Task<Result<IReadOnlyList<WorkTaskResult>>> Handle(
        GetMyTasksQuery request, CancellationToken cancellationToken)
    {
        if (!_currentUser.IsAuthenticated || _currentUser.UserId == Guid.Empty)
            return Result<IReadOnlyList<WorkTaskResult>>.Fail(
                Errors.Unauthorized("Пользователь не аутентифицирован."));

        var tasks = await _tasks.GetByAssigneeAsync(_currentUser.UserId, cancellationToken);
        var result = tasks.Select(WorkTaskResult.From).ToList();

        return Result<IReadOnlyList<WorkTaskResult>>.Success(result);
    }
}
