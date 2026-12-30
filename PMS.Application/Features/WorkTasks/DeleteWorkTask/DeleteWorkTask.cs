using MediatR;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Common;

namespace PMS.Application.Features.WorkTasks.DeleteWorkTask;

/// <summary>
/// Команда удаления задачи.
/// Задача не может быть удалена, если у неё есть подзадачи, зависимые задачи
/// или записи учёта времени. В таких случаях следует использовать отмену
/// статуса (<c>Cancelled</c>) через сценарий смены статуса.
/// </summary>
/// <param name="WorkTaskId">Идентификатор задачи.</param>
public sealed record DeleteWorkTaskCommand(Guid WorkTaskId) : IRequest<Result<bool>>;

/// <summary>Обработчик команды удаления задачи.</summary>
internal sealed class DeleteWorkTaskCommandHandler
    : IRequestHandler<DeleteWorkTaskCommand, Result<bool>>
{
    private readonly IWorkTaskRepository _tasks;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>Создаёт обработчик.</summary>
    public DeleteWorkTaskCommandHandler(
        IWorkTaskRepository tasks,
        IUnitOfWork unitOfWork)
    {
        _tasks = tasks;
        _unitOfWork = unitOfWork;
    }

    /// <inheritdoc />
    public async Task<Result<bool>> Handle(
        DeleteWorkTaskCommand request, CancellationToken cancellationToken)
    {
        var task = await _tasks.GetByIdAsync(request.WorkTaskId, cancellationToken);
        if (task is null)
            return Result<bool>.Fail(Errors.NotFound("Задача не найдена."));

        if (await _tasks.HasSubtasksAsync(task.Id, cancellationToken))
            return Result<bool>.Fail(
                Errors.Conflict("Нельзя удалить задачу с подзадачами. Снимите родителя у подзадач или отмените задачу."));

        if (await _tasks.HasDependentTasksAsync(task.Id, cancellationToken))
            return Result<bool>.Fail(
                Errors.Conflict("Нельзя удалить задачу, от которой зависят другие. Удалите зависимости."));

        if (await _tasks.HasTimeEntriesAsync(task.Id, cancellationToken))
            return Result<bool>.Fail(
                Errors.Conflict("Нельзя удалить задачу с учётом времени. Отмените задачу (статус Cancelled)."));

        _tasks.Remove(task);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<bool>.Success(true);
    }
}
