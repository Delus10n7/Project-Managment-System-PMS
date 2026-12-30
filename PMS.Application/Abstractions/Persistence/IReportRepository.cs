using PMS.Application.Abstractions.Persistence.ReadModels;

namespace PMS.Application.Abstractions.Persistence;

/// <summary>
/// Репозиторий чтения агрегатов для отчётов.
/// </summary>
public interface IReportRepository
{
    /// <summary>
    /// Возвращает агрегаты для дашборда проекта или <c>null</c>,
    /// если проект не найден.
    /// </summary>
    /// <param name="projectId">Идентификатор проекта.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task<ProjectDashboardData?> GetProjectDashboardAsync(
        Guid projectId, CancellationToken cancellationToken);

    /// <summary>
    /// Возвращает загрузку сотрудников за период: по каждому активному
    /// пользователю — суммарные подтверждённые часы, стоимость и число задач.
    /// Пользователи без записей в периоде возвращаются с нулями.
    /// </summary>
    /// <param name="from">Начало периода (включительно).</param>
    /// <param name="to">Окончание периода (включительно).</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task<IReadOnlyList<EmployeeWorkloadData>> GetEmployeeWorkloadAsync(
        DateOnly from, DateOnly to, CancellationToken cancellationToken);
}
