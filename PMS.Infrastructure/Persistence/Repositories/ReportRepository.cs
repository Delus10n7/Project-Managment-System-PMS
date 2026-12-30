using Microsoft.EntityFrameworkCore;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Abstractions.Persistence.ReadModels;
using PMS.Domain.Enums;

namespace PMS.Infrastructure.Persistence.Repositories;

/// <summary>
/// Репозиторий чтения агрегатов для отчётов (EF Core LINQ).
/// </summary>
public sealed class ReportRepository : IReportRepository
{
    private readonly ApplicationDbContext _context;

    /// <summary>Создаёт репозиторий.</summary>
    /// <param name="context">Контекст EF Core.</param>
    public ReportRepository(ApplicationDbContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        _context = context;
    }

    /// <inheritdoc />
    public async Task<ProjectDashboardData?> GetProjectDashboardAsync(
        Guid projectId, CancellationToken cancellationToken)
    {
        var project = await _context.Projects
            .AsNoTracking()
            .Where(p => p.Id == projectId)
            .Select(p => new { p.Id, p.Name, p.Status, p.StartDate, p.EndDate, p.ManagerId })
            .FirstOrDefaultAsync(cancellationToken);

        if (project is null)
            return null;

        // Агрегаты задач: план (сумма оценок) и распределение по статусам.
        var tasks = await _context.WorkTasks
            .AsNoTracking()
            .Where(t => t.ProjectId == projectId)
            .GroupBy(t => 1)
            .Select(g => new
            {
                Total = g.Count(),
                New = g.Count(t => t.Status == WorkTaskStatus.New),
                InProgress = g.Count(t => t.Status == WorkTaskStatus.InProgress),
                OnHold = g.Count(t => t.Status == WorkTaskStatus.OnHold),
                Completed = g.Count(t => t.Status == WorkTaskStatus.Completed),
                Cancelled = g.Count(t => t.Status == WorkTaskStatus.Cancelled),
                PlanHours = g.Sum(t => t.EstimatedHours ?? 0m),
            })
            .FirstOrDefaultAsync(cancellationToken);

        // Факт: только по утверждённым табелям.
        var time = await _context.TimesheetEntries
            .AsNoTracking()
            .Where(e => e.ProjectId == projectId
                        && e.Timesheet.Status == TimesheetStatus.Approved)
            .GroupBy(e => 1)
            .Select(g => new
            {
                FactMinutes = g.Sum(e => e.DurationMinutes),
                FactCost = g.Sum(e => (decimal)e.DurationMinutes / 60m
                                      * (e.HourlyRateSnapshot ?? 0m)),
            })
            .FirstOrDefaultAsync(cancellationToken);

        return new ProjectDashboardData(
            project.Id,
            project.Name,
            project.Status,
            project.StartDate,
            project.EndDate,
            project.ManagerId,
            tasks?.Total ?? 0,
            tasks?.New ?? 0,
            tasks?.InProgress ?? 0,
            tasks?.OnHold ?? 0,
            tasks?.Completed ?? 0,
            tasks?.Cancelled ?? 0,
            tasks?.PlanHours ?? 0m,
            time?.FactMinutes ?? 0,
            time?.FactCost ?? 0m);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<EmployeeWorkloadData>> GetEmployeeWorkloadAsync(
        DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        // 1. Агрегаты по времени: подтверждённые записи в периоде, сгруппированные по UserId.
        var aggregates = await _context.TimesheetEntries
            .AsNoTracking()
            .Where(e => e.WorkDate >= from && e.WorkDate <= to
                        && e.Timesheet.Status == TimesheetStatus.Approved)
            .GroupBy(e => e.UserId)
            .Select(g => new
            {
                UserId = g.Key,
                TotalMinutes = g.Sum(e => e.DurationMinutes),
                TotalCost = g.Sum(e => (decimal)e.DurationMinutes / 60m
                                       * (e.HourlyRateSnapshot ?? 0m)),
                TasksWorked = g.Select(e => e.WorkTaskId).Distinct().Count(),
            })
            .ToListAsync(cancellationToken);

        var aggregatesByUser = aggregates.ToDictionary(a => a.UserId);

        // 2. Активные пользователи — включаем даже без записей (нули).
        var users = await _context.Users
            .AsNoTracking()
            .Where(u => u.IsActive)
            .Select(u => new { u.Id, u.FirstName, u.LastName, u.Email, u.Role })
            .ToListAsync(cancellationToken);

        var result = new List<EmployeeWorkloadData>(users.Count);
        foreach (var u in users)
        {
            aggregatesByUser.TryGetValue(u.Id, out var agg);
            result.Add(new EmployeeWorkloadData(
                u.Id,
                $"{u.FirstName} {u.LastName}".Trim(),
                u.Email,
                u.Role,
                agg?.TotalMinutes ?? 0,
                agg?.TotalCost ?? 0m,
                agg?.TasksWorked ?? 0));
        }

        // Сортировка по убыванию трудозатрат — самые загруженные сверху.
        result.Sort((a, b) => b.TotalMinutes.CompareTo(a.TotalMinutes));
        return result;
    }
}
