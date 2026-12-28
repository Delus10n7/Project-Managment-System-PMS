using MediatR;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Common;
using PMS.Application.Features.WorkTasks.Common;
using PMS.Domain.Entities;

namespace PMS.Application.Features.WorkTasks.CreateWorkTask;

/// <summary>
/// Обработчик команды создания рабочей задачи.
/// Проверяет существование проекта, исполнителя и согласованность
/// крайнего срока задачи со сроками проекта.
/// </summary>
internal sealed class CreateWorkTaskCommandHandler
    : IRequestHandler<CreateWorkTaskCommand, Result<WorkTaskResult>>
{
    private readonly IWorkTaskRepository _tasks;
    private readonly IProjectRepository _projects;
    private readonly IUserRepository _users;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>Создаёт обработчик.</summary>
    public CreateWorkTaskCommandHandler(
        IWorkTaskRepository tasks,
        IProjectRepository projects,
        IUserRepository users,
        IUnitOfWork unitOfWork)
    {
        _tasks = tasks;
        _projects = projects;
        _users = users;
        _unitOfWork = unitOfWork;
    }

    /// <inheritdoc />
    public async Task<Result<WorkTaskResult>> Handle(
        CreateWorkTaskCommand request, CancellationToken cancellationToken)
    {
        var project = await _projects.GetByIdAsync(request.ProjectId, cancellationToken);
        if (project is null)
            return Result<WorkTaskResult>.Fail(Errors.NotFound("Проект не найден."));

        // Кросс-сущностная проверка: крайний срок задачи должен попадать в сроки проекта. 
        var deadlineError = DeadlineValidator.Validate(request.Deadline, project);
        if (deadlineError is not null)
            return Result<WorkTaskResult>.Fail(deadlineError);

        if (request.AssigneeId.HasValue)
        {
            var assignee = await _users.GetByIdAsync(request.AssigneeId.Value, cancellationToken);
            if (assignee is null)
                return Result<WorkTaskResult>.Fail(Errors.NotFound("Исполнитель не найден."));
        }

        var task = new WorkTask(
            request.ProjectId,
            request.Title,
            request.Description,
            request.AssigneeId,
            request.ProjectStageId,
            request.WorkTaskTypeId,
            request.Deadline,
            request.EstimatedHours,
            request.Priority,
            request.ParentWorkTaskId);

        await _tasks.AddAsync(task, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<WorkTaskResult>.Success(WorkTaskResult.From(task));
    }
}
