using FluentValidation;

using MediatR;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Common;
using PMS.Application.Features.WorkTasks.Common;
using PMS.Domain.Entities;
using PMS.Domain.Enums;

namespace PMS.Application.Features.WorkTasks.UpdateWorkTask;

/// <summary>Команда изменения параметров задачи (кроме исполнителя и статуса).</summary>
/// <param name="WorkTaskId">Идентификатор задачи.</param>
/// <param name="Title">Заголовок.</param>
/// <param name="Description">Описание.</param>
/// <param name="Deadline">Крайний срок.</param>
/// <param name="EstimatedHours">Оценка в часах.</param>
/// <param name="Priority">Приоритет.</param>
public sealed record UpdateWorkTaskCommand(
    Guid WorkTaskId,
    string Title,
    string? Description,
    DateOnly? Deadline,
    decimal? EstimatedHours,
    WorkTaskPriority Priority) : IRequest<Result<WorkTaskResult>>;

/// <summary>Валидатор команды изменения задачи.</summary>
internal sealed class UpdateWorkTaskCommandValidator : AbstractValidator<UpdateWorkTaskCommand>
{
    /// <summary>Создаёт валидатор.</summary>
    public UpdateWorkTaskCommandValidator()
    {
        RuleFor(x => x.WorkTaskId).NotEmpty().WithMessage("Идентификатор задачи обязателен.");
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Заголовок задачи обязателен.")
            .MaximumLength(250).WithMessage("Заголовок не должен превышать 250 символов.");
        RuleFor(x => x.Description)
            .MaximumLength(4000).WithMessage("Описание не должно превышать 4000 символов.");
        RuleFor(x => x.EstimatedHours)
            .GreaterThanOrEqualTo(0).WithMessage("Оценка не может быть отрицательной.")
            .When(x => x.EstimatedHours.HasValue);
        RuleFor(x => x.Priority).IsInEnum().WithMessage("Некорректный приоритет.");
    }
}

/// <summary>
/// Обработчик команды изменения задачи.
/// Проверяет согласованность крайнего срока со сроками проекта.
/// </summary>
internal sealed class UpdateWorkTaskCommandHandler
    : IRequestHandler<UpdateWorkTaskCommand, Result<WorkTaskResult>>
{
    private readonly IWorkTaskRepository _tasks;
    private readonly IProjectRepository _projects;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>Создаёт обработчик.</summary>
    public UpdateWorkTaskCommandHandler(
        IWorkTaskRepository tasks,
        IProjectRepository projects,
        IUnitOfWork unitOfWork)
    {
        _tasks = tasks;
        _projects = projects;
        _unitOfWork = unitOfWork;
    }

    /// <inheritdoc />
    public async Task<Result<WorkTaskResult>> Handle(
        UpdateWorkTaskCommand request, CancellationToken cancellationToken)
    {
        var task = await _tasks.GetByIdAsync(request.WorkTaskId, cancellationToken);
        if (task is null)
            return Result<WorkTaskResult>.Fail(Errors.NotFound("Задача не найдена."));

        var project = await _projects.GetByIdAsync(task.ProjectId, cancellationToken);
        if (project is null)
            return Result<WorkTaskResult>.Fail(Errors.NotFound("Проект не найден."));

        var deadlineError = ValidateDeadline(request.Deadline, project);
        if (deadlineError is not null)
            return Result<WorkTaskResult>.Fail(deadlineError);

        task.UpdateDetails(
            request.Title, request.Description, request.Deadline,
            request.EstimatedHours, request.Priority);

        _tasks.Update(task);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<WorkTaskResult>.Success(WorkTaskResult.From(task));
    }

    /// <summary>Проверяет, что дедлайн укладывается в сроки проекта.</summary>
    private static Error? ValidateDeadline(DateOnly? deadline, Project project)
    {
        if (!deadline.HasValue)
            return null;

        if (deadline.Value < project.StartDate)
            return Errors.Validation(
                "Крайний срок задачи не может быть раньше даты начала проекта.");

        if (project.EndDate.HasValue && deadline.Value > project.EndDate.Value)
            return Errors.Validation(
                "Крайний срок задачи не может быть позже плановой даты окончания проекта.");

        return null;
    }
}
