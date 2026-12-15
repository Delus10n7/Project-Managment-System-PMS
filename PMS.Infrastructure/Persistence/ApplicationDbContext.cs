using Microsoft.EntityFrameworkCore;

using PMS.Domain.Entities;

namespace PMS.Infrastructure.Persistence;

/// <summary>
/// Контекст Entity Framework Core, представляющий сессию работы с базой данных PMS.
/// </summary>
public sealed class ApplicationDbContext : DbContext
{
    /// <summary>
    /// Создаёт контекст с параметрами, переданными контейнером зависимостей.
    /// </summary>
    /// <param name="options">Параметры конфигурации контекста.</param>
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    /// <summary>Пользователи системы.</summary>
    public DbSet<User> Users => Set<User>();

    /// <summary>Должности пользователей.</summary>
    public DbSet<Position> Positions => Set<Position>();

    /// <summary>Типы рабочих задач.</summary>
    public DbSet<WorkTaskType> WorkTaskTypes => Set<WorkTaskType>();

    /// <summary>Проекты.</summary>
    public DbSet<Project> Projects => Set<Project>();

    /// <summary>Участники проектов.</summary>
    public DbSet<ProjectMember> ProjectMembers => Set<ProjectMember>();

    /// <summary>Этапы проектов.</summary>
    public DbSet<ProjectStage> ProjectStages => Set<ProjectStage>();

    /// <summary>Спринты проектов.</summary>
    public DbSet<Sprint> Sprints => Set<Sprint>();

    /// <summary>Рабочие задачи.</summary>
    public DbSet<WorkTask> WorkTasks => Set<WorkTask>();

    /// <summary>Зависимости между рабочими задачами.</summary>
    public DbSet<WorkTaskDependency> WorkTaskDependencies => Set<WorkTaskDependency>();

    /// <summary>Комментарии к рабочим задачам.</summary>
    public DbSet<WorkTaskComment> WorkTaskComments => Set<WorkTaskComment>();

    /// <summary>Записи учёта рабочего времени.</summary>
    public DbSet<TimeEntry> TimeEntries => Set<TimeEntry>();

    /// <summary>Табели учёта рабочего времени.</summary>
    public DbSet<Timesheet> Timesheets => Set<Timesheet>();

    /// <summary>Строки табелей.</summary>
    public DbSet<TimesheetEntry> TimesheetEntries => Set<TimesheetEntry>();

    /// <summary>Журнал аудита.</summary>
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    /// <summary>Токены обновления сессий.</summary>
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    /// <summary>
    /// Применяет конфигурации сущностей, расположенные в текущей сборке.
    /// </summary>
    /// <param name="modelBuilder">Построитель модели EF Core.</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(ApplicationDbContext).Assembly);
    }
}
