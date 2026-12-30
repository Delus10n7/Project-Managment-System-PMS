using PMS.Application.Abstractions.Persistence.ReadModels;
using PMS.Domain.Enums;

namespace PMS.Application.Features.Reports.Common;

/// <summary>
/// DTO дашборда проекта: план/факт по часам, прогресс задач, стоимость.
/// </summary>
/// <param name="ProjectId">Идентификатор проекта.</param>
/// <param name="Name">Название.</param>
/// <param name="Status">Состояние.</param>
/// <param name="StartDate">Дата начала.</param>
/// <param name="EndDate">Плановая дата окончания.</param>
/// <param name="ManagerId">Идентификатор руководителя.</param>
/// <param name="TotalTasks">Всего задач.</param>
/// <param name="NewTasks">Новых.</param>
/// <param name="InProgressTasks">В работе.</param>
/// <param name="OnHoldTasks">Приостановлено.</param>
/// <param name="CompletedTasks">Завершено.</param>
/// <param name="CancelledTasks">Отменено.</param>
/// <param name="PlanHours">План в часах (сумма оценок).</param>
/// <param name="FactHours">Факт в часах (утверждённые табели), округлён до 2 знаков.</param>
/// <param name="FactCost">Факт по стоимости (утверждённые табели).</param>
/// <param name="ProgressPercent">
/// Процент завершения задач: <c>Completed / (Total - Cancelled) × 100</c>.
/// 0, если знаменатель равен нулю.
/// </param>
/// <param name="PlanFactPercent">
/// Процент исполнения по часам: <c>Fact / Plan × 100</c>.
/// 0, если <c>Plan == 0</c>.
/// </param>
public sealed record ProjectDashboardResult(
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
    decimal FactHours,
    decimal FactCost,
    decimal ProgressPercent,
    decimal PlanFactPercent)
{
    /// <summary>Преобразует агрегированные данные в DTO.</summary>
    /// <param name="data">Данные из репозитория.</param>
    public static ProjectDashboardResult From(ProjectDashboardData data)
    {
        ArgumentNullException.ThrowIfNull(data);

        var factHours = Math.Round(data.FactMinutes / 60m, 2);

        var activeTasks = data.TotalTasks - data.CancelledTasks;
        var progressPercent = activeTasks > 0
            ? Math.Round(data.CompletedTasks * 100m / activeTasks, 2)
            : 0m;

        var planFactPercent = data.PlanHours > 0
            ? Math.Round(factHours * 100m / data.PlanHours, 2)
            : 0m;

        return new ProjectDashboardResult(
            data.ProjectId,
            data.Name,
            data.Status,
            data.StartDate,
            data.EndDate,
            data.ManagerId,
            data.TotalTasks,
            data.NewTasks,
            data.InProgressTasks,
            data.OnHoldTasks,
            data.CompletedTasks,
            data.CancelledTasks,
            data.PlanHours,
            factHours,
            Math.Round(data.FactCost, 2),
            progressPercent,
            planFactPercent);
    }
}
