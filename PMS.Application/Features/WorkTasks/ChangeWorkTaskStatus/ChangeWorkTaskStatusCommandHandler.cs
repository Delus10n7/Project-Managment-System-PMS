using MediatR;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Abstractions.Services;
using PMS.Application.Common;
using PMS.Application.Features.WorkTasks.Common;
using PMS.Domain.Enums;

namespace PMS.Application.Features.WorkTasks.ChangeWorkTaskStatus;

/// <summary>
/// Обработчик команды изменения статуса задачи.
/// Проверяет права: Manager/Administrator — для любой задачи; Employee —
/// только для задач, назначенных ему.
/// </summary>
internal sealed class ChangeWorkTaskStatusCommandHandler
    : IRequestHandler<ChangeWorkTaskStatusCommand, Result<WorkTaskResult>>
{
    private readonly IWorkTaskRepository _tasks;
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTimeProvider _clock;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>Создаёт обработчик.</summary>
    public ChangeWorkTaskStatusCommandHandler(
        IWorkTaskRepository tasks,
        ICurrentUserService currentUser,
        IDateTimeProvider clock,
        IUnitOfWork unitOfWork)
    {
        _tasks = tasks;
        _currentUser = currentUser;
        _clock = clock;
        _unitOfWork = unitOfWork;
    }

    /// <inheritdoc />
    public async Task<Result<WorkTaskResult>> Handle(
        ChangeWorkTaskStatusCommand request, CancellationToken cancellationToken)
    {
        if (!_currentUser.IsAuthenticated || _currentUser.UserId == Guid.Empty)
            return Result<WorkTaskResult>.Fail(
                Errors.Unauthorized("Пользователь не аутентифицирован."));

        var task = await _tasks.GetByIdAsync(request.WorkTaskId, cancellationToken);
        if (task is null)
            return Result<WorkTaskResult>.Fail(Errors.NotFound("Задача не найдена."));

        // Руководитель и администратор могут менять статус любой задачи.
        // Сотрудник — только задачи, назначенной ему.
        var isPrivileged = _currentUser.Role is UserRole.Administrator or UserRole.ProjectManager;
        if (!isPrivileged && task.AssigneeId != _currentUser.UserId)
            return Result<WorkTaskResult>.Fail(
                Errors.Forbidden("Нельзя изменить статус задачи, назначенной другому пользователю."));

        task.ChangeStatus(request.NewStatus, _clock.UtcNow);

        _tasks.Update(task);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<WorkTaskResult>.Success(WorkTaskResult.From(task));
    }
}
