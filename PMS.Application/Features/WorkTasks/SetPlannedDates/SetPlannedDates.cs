using MediatR;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Common;
using PMS.Application.Features.WorkTasks.Common;
using PMS.Domain.Entities;

namespace PMS.Application.Features.WorkTasks.SetPlannedDates;

/// <summary>
/// Команда установки плановых дат задачи (для диаграммы Ганта).
/// </summary>
/// <param name="WorkTaskId">Идентификатор задачи.</param>
/// <param name="PlannedStartDate">Плановая дата начала.</param>
/// <param name="PlannedEndDate">Плановая дата окончания.</param>
public sealed record SetPlannedDatesCommand(
    Guid WorkTaskId,
    DateOnly? PlannedStartDate,
    DateOnly? PlannedEndDate) : IRequest<Result<WorkTaskResult>>;

/// <summary>Обработчик команды установки плановых дат.</summary>
internal sealed class SetPlannedDatesCommandHandler
    : IRequestHandler<SetPlannedDatesCommand, Result<WorkTaskResult>>
{
    private readonly IWorkTaskRepository _tasks;
    private readonly IProjectRepository _projects;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>Создаёт обработчик.</summary>
    public SetPlannedDatesCommandHandler(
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
        SetPlannedDatesCommand request, CancellationToken cancellationToken)
    {
        var task = await _tasks.GetByIdAsync(request.WorkTaskId, cancellationToken);
        if (task is null)
            return Result<WorkTaskResult>.Fail(Errors.NotFound("Задача не найдена."));

        var project = await _projects.GetByIdAsync(task.ProjectId, cancellationToken);
        if (project is null)
            return Result<WorkTaskResult>.Fail(Errors.NotFound("Проект не найден."));

        var boundsError = ValidateProjectBounds(
            request.PlannedStartDate, request.PlannedEndDate, project);
        if (boundsError is not null)
            return Result<WorkTaskResult>.Fail(boundsError);

        try
        {
            task.SetPlannedDates(request.PlannedStartDate, request.PlannedEndDate);
        }
        catch (ArgumentException ex)
        {
            return Result<WorkTaskResult>.Fail(Errors.Validation(ex.Message));
        }

        _tasks.Update(task);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<WorkTaskResult>.Success(WorkTaskResult.From(task));
    }

    /// <summary>Проверяет, что плановые даты укладываются в сроки проекта.</summary>
    private static Error? ValidateProjectBounds(
        DateOnly? plannedStart, DateOnly? plannedEnd, Project project)
    {
        if (plannedStart.HasValue && plannedStart.Value < project.StartDate)
            return Errors.Validation(
                "Плановая дата начала не может быть раньше даты начала проекта.");
        if (plannedEnd.HasValue && project.EndDate.HasValue && plannedEnd.Value > project.EndDate.Value)
            return Errors.Validation(
                "Плановая дата окончания не может быть позже даты окончания проекта.");
        return null;
    }
}
