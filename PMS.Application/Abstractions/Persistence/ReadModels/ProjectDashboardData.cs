using PMS.Domain.Enums;

namespace PMS.Application.Abstractions.Persistence.ReadModels;

/// <summary>
/// Сырые агрегированные данные для дашборда проекта.
/// Возвращается из <see cref="IReportRepository"/>, преобразуется в DTO
/// в <c>GetProjectDashboardQueryHandler</c>.
/// </summary>
/// <param name="ProjectId">Идентификатор проекта.</param>
/// <param name="Name">Название.</param>
/// <param name="Status">Состояние.</param>
/// <param name="StartDate">Дата начала.</param>
/// <param name="EndDate">Плановая дата окончания.</param>
/// <param name="ManagerId">Идентификатор руководителя.</param>
/// <param name="TotalTasks">Всего задач.</param>
/// <param name="NewTasks">Задач в статусе <c>New</c>.</param>
/// <param name="InProgressTasks">Задач в статусе <c>InProgress</c>.</param>
/// <param name="OnHoldTasks">Задач в статусе <c>OnHold</c>.</param>
/// <param name="CompletedTasks">Задач в статусе <c>Completed</c>.</param>
/// <param name="CancelledTasks">Задач в статусе <c>Cancelled</c>.</param>
/// <param name="PlanHours">Сумма <c>WorkTask.EstimatedHours</c> по всем задачам.</param>
/// <param name="FactMinutes">Сумма <c>TimesheetEntry.DurationMinutes</c> по утверждённым табелям.</param>
/// <param name="FactCost">Сумма стоимости по утверждённым табелям.</param>
public sealed record ProjectDashboardData(
    Guid ProjectId,
    string Name,
    ProjectStatus Status,
    DateOnly StartDate,
    DateOnly? EndDate,
    Guid ManagerId,
    int TotalTasks,
    int NewTasks,
    int InProgressTasks,
    int OnHoldTasks,
    int CompletedTasks,
    int CancelledTasks,
    decimal PlanHours,
    int FactMinutes,
    decimal FactCost);
