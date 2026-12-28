using MediatR;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Common;
using PMS.Application.Features.WorkTasks.Common;

namespace PMS.Application.Features.WorkTasks.AssignWorkTask;

/// <summary>
/// Обработчик команды назначения исполнителя задачи.
/// </summary>
internal sealed class AssignWorkTaskCommandHandler
    : IRequestHandler<AssignWorkTaskCommand, Result<WorkTaskResult>>
{
    private readonly IWorkTaskRepository _tasks;
    private readonly IUserRepository _users;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>Создаёт обработчик.</summary>
    public AssignWorkTaskCommandHandler(
        IWorkTaskRepository tasks,
        IUserRepository users,
        IUnitOfWork unitOfWork)
    {
        _tasks = tasks;
        _users = users;
        _unitOfWork = unitOfWork;
    }

    /// <inheritdoc />
    public async Task<Result<WorkTaskResult>> Handle(
        AssignWorkTaskCommand request, CancellationToken cancellationToken)
    {
        var task = await _tasks.GetByIdAsync(request.WorkTaskId, cancellationToken);
        if (task is null)
            return Result<WorkTaskResult>.Fail(Errors.NotFound("Задача не найдена."));

        if (request.AssigneeId.HasValue)
        {
            var assignee = await _users.GetByIdAsync(request.AssigneeId.Value, cancellationToken);
            if (assignee is null)
                return Result<WorkTaskResult>.Fail(Errors.NotFound("Исполнитель не найден."));
        }

        task.AssignTo(request.AssigneeId);

        _tasks.Update(task);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<WorkTaskResult>.Success(WorkTaskResult.From(task));
    }
}
