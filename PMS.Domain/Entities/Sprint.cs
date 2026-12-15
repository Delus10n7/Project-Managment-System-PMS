using PMS.Domain.Common;
using PMS.Domain.Enums;

namespace PMS.Domain.Entities;

/// <summary>
/// Спринт — ограниченный по времени отрезок работы в рамках проекта.
/// Задачи спринта формируют текущую итерацию; задачи без спринта образуют бэклог.
/// </summary>
public class Sprint : AuditableEntity
{
    /// <summary>Идентификатор проекта, к которому относится спринт.</summary>
    public Guid ProjectId { get; private set; }

    /// <summary>Проект, которому принадлежит спринт.</summary>
    public Project Project { get; private set; } = null!;

    /// <summary>Название спринта.</summary>
    public string Name { get; private set; } = string.Empty;

    /// <summary>Цель спринта.</summary>
    public string? Goal { get; private set; }

    /// <summary>Дата начала спринта.</summary>
    public DateOnly StartDate { get; private set; }

    /// <summary>Дата окончания спринта.</summary>
    public DateOnly EndDate { get; private set; }

    /// <summary>Текущее состояние спринта.</summary>
    public SprintStatus Status { get; private set; } = SprintStatus.Planned;

    private readonly List<WorkTask> _workTasks = [];

    /// <summary>Рабочие задачи, включённые в спринт.</summary>
    public IReadOnlyCollection<WorkTask> WorkTasks => _workTasks.AsReadOnly();

    private Sprint() { }

    /// <summary>Создаёт спринт.</summary>
    /// <param name="projectId">Идентификатор проекта.</param>
    /// <param name="name">Название спринта.</param>
    /// <param name="startDate">Дата начала.</param>
    /// <param name="endDate">Дата окончания.</param>
    /// <param name="goal">Цель спринта.</param>
    public Sprint(Guid projectId, string name, DateOnly startDate, DateOnly endDate, string? goal = null)
    {
        if (projectId == Guid.Empty) throw new ArgumentException("Идентификатор проекта обязателен.", nameof(projectId));
        ProjectId = projectId;
        UpdateDetails(name, startDate, endDate, goal);
    }

    /// <summary>Изменяет параметры спринта.</summary>
    /// <param name="name">Название спринта.</param>
    /// <param name="startDate">Дата начала.</param>
    /// <param name="endDate">Дата окончания.</param>
    /// <param name="goal">Цель спринта.</param>
    public void UpdateDetails(string name, DateOnly startDate, DateOnly endDate, string? goal)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Название спринта обязательно.", nameof(name));
        if (endDate < startDate) throw new ArgumentException("Дата окончания не может быть раньше даты начала.");
        Name = name.Trim();
        StartDate = startDate;
        EndDate = endDate;
        Goal = string.IsNullOrWhiteSpace(goal) ? null : goal.Trim();
        MarkAsUpdated();
    }

    /// <summary>Запускает спринт.</summary>
    /// <exception cref="InvalidOperationException">Если спринт не в состоянии <see cref="SprintStatus.Planned"/>.</exception>
    public void Start()
    {
        if (Status != SprintStatus.Planned)
            throw new InvalidOperationException("Запустить можно только запланированный спринт.");
        Status = SprintStatus.Active;
        MarkAsUpdated();
    }

    /// <summary>Завершает спринт.</summary>
    /// <exception cref="InvalidOperationException">Если спринт не в состоянии <see cref="SprintStatus.Active"/>.</exception>
    public void Complete()
    {
        if (Status != SprintStatus.Active)
            throw new InvalidOperationException("Завершить можно только активный спринт.");
        Status = SprintStatus.Completed;
        MarkAsUpdated();
    }
}
