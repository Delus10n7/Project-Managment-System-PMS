using PMS.Domain.Common;
using PMS.Domain.Enums;

namespace PMS.Domain.Entities;

/// <summary>
/// Проект, объединяющий этапы, участников, спринты и рабочие задачи.
/// </summary>
public class Project : AuditableEntity
{
    /// <summary>Название проекта.</summary>
    public string Name { get; private set; } = string.Empty;

    /// <summary>Описание проекта.</summary>
    public string? Description { get; private set; }

    /// <summary>Дата начала проекта.</summary>
    public DateOnly StartDate { get; private set; }

    /// <summary>Плановая дата окончания проекта.</summary>
    public DateOnly? EndDate { get; private set; }

    /// <summary>Бюджет проекта.</summary>
    public decimal? Budget { get; private set; }

    /// <summary>Идентификатор руководителя проекта.</summary>
    public Guid ManagerId { get; private set; }

    /// <summary>Руководитель проекта.</summary>
    public User Manager { get; private set; } = null!;

    /// <summary>Текущее состояние проекта.</summary>
    public ProjectStatus Status { get; private set; } = ProjectStatus.Draft;

    private readonly List<ProjectMember> _members = [];

    /// <summary>Участники проекта.</summary>
    public IReadOnlyCollection<ProjectMember> Members => _members.AsReadOnly();

    private readonly List<ProjectStage> _stages = [];

    /// <summary>Этапы проекта.</summary>
    public IReadOnlyCollection<ProjectStage> Stages => _stages.AsReadOnly();

    private readonly List<WorkTask> _workTasks = [];

    /// <summary>Рабочие задачи проекта.</summary>
    public IReadOnlyCollection<WorkTask> WorkTasks => _workTasks.AsReadOnly();

    private readonly List<Sprint> _sprints = [];

    /// <summary>Спринты проекта.</summary>
    public IReadOnlyCollection<Sprint> Sprints => _sprints.AsReadOnly();

    private Project() { }

    /// <summary>Создаёт проект.</summary>
    /// <param name="name">Название проекта.</param>
    /// <param name="managerId">Идентификатор руководителя.</param>
    /// <param name="startDate">Дата начала.</param>
    /// <param name="description">Описание.</param>
    /// <param name="endDate">Плановая дата окончания.</param>
    /// <param name="budget">Бюджет.</param>
    public Project(string name, Guid managerId, DateOnly startDate, string? description = null,
        DateOnly? endDate = null, decimal? budget = null)
    {
        UpdateDetails(name, description, startDate, endDate, budget);
        if (managerId == Guid.Empty) throw new ArgumentException("Руководитель обязателен.", nameof(managerId));
        ManagerId = managerId;
    }

    /// <summary>Изменяет основные параметры проекта.</summary>
    /// <param name="name">Название.</param>
    /// <param name="description">Описание.</param>
    /// <param name="startDate">Дата начала.</param>
    /// <param name="endDate">Дата окончания.</param>
    /// <param name="budget">Бюджет.</param>
    public void UpdateDetails(string name, string? description, DateOnly startDate, DateOnly? endDate, decimal? budget)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Название проекта обязательно.", nameof(name));
        if (endDate.HasValue && endDate.Value < startDate) throw new ArgumentException("Дата окончания не может быть раньше даты начала.");
        if (budget < 0) throw new ArgumentOutOfRangeException(nameof(budget), "Бюджет не может быть отрицательным.");
        Name = name.Trim();
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        StartDate = startDate;
        EndDate = endDate;
        Budget = budget;
        MarkAsUpdated();
    }

    /// <summary>Назначает нового руководителя проекта.</summary>
    /// <param name="managerId">Идентификатор нового руководителя.</param>
    public void ChangeManager(Guid managerId)
    {
        if (managerId == Guid.Empty) throw new ArgumentException("Руководитель обязателен.", nameof(managerId));
        ManagerId = managerId;
        MarkAsUpdated();
    }

    /// <summary>Изменяет состояние проекта.</summary>
    /// <param name="status">Новое состояние.</param>
    public void ChangeStatus(ProjectStatus status) { Status = status; MarkAsUpdated(); }

    /// <summary>Добавляет участника в проект.</summary>
    /// <param name="member">Участие пользователя в проекте.</param>
    public void AddMember(ProjectMember member)
    {
        ArgumentNullException.ThrowIfNull(member);
        if (member.ProjectId != Id) throw new InvalidOperationException("Участник относится к другому проекту.");
        if (_members.Any(x => x.UserId == member.UserId)) throw new InvalidOperationException("Пользователь уже состоит в проекте.");
        _members.Add(member);
        MarkAsUpdated();
    }

    /// <summary>Удаляет участника из проекта.</summary>
    /// <param name="member">Участник для удаления.</param>
    public void RemoveMember(ProjectMember member)
    {
        ArgumentNullException.ThrowIfNull(member);
        if (member.Role == ProjectMemberRole.Owner) throw new InvalidOperationException("Нельзя удалить владельца проекта.");
        _members.Remove(member);
        MarkAsUpdated();
    }

    /// <summary>Добавляет этап проекта.</summary>
    /// <param name="stage">Этап для добавления.</param>
    public void AddStage(ProjectStage stage)
    {
        ArgumentNullException.ThrowIfNull(stage);
        if (stage.ProjectId != Id) throw new InvalidOperationException("Этап относится к другому проекту.");
        _stages.Add(stage);
        MarkAsUpdated();
    }

    /// <summary>Добавляет рабочую задачу в проект.</summary>
    /// <param name="workTask">Рабочая задача.</param>
    public void AddWorkTask(WorkTask workTask)
    {
        ArgumentNullException.ThrowIfNull(workTask);
        if (workTask.ProjectId != Id) throw new InvalidOperationException("Задача относится к другому проекту.");
        _workTasks.Add(workTask);
        MarkAsUpdated();
    }

    /// <summary>Добавляет спринт в проект.</summary>
    /// <param name="sprint">Спринт для добавления.</param>
    public void AddSprint(Sprint sprint)
    {
        ArgumentNullException.ThrowIfNull(sprint);
        if (sprint.ProjectId != Id) throw new InvalidOperationException("Спринт относится к другому проекту.");
        _sprints.Add(sprint);
        MarkAsUpdated();
    }
}
