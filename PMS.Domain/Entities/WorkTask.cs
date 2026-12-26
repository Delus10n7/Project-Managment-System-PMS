using PMS.Domain.Common;
using PMS.Domain.Enums;

namespace PMS.Domain.Entities;

/// <summary>
/// Рабочая задача проекта. Содержит исполнителя, сроки, приоритет,
/// состояние выполнения, иерархию подзадач и зависимости от других задач.
/// </summary>
public class WorkTask : AuditableEntity
{
    /// <summary>Идентификатор проекта.</summary>
    public Guid ProjectId { get; private set; }

    /// <summary>Проект, в рамках которого выполняется задача.</summary>
    public Project Project { get; private set; } = null!;

    /// <summary>Идентификатор этапа проекта.</summary>
    public Guid? ProjectStageId { get; private set; }

    /// <summary>Этап проекта, к которому относится задача.</summary>
    public ProjectStage? ProjectStage { get; private set; }

    /// <summary>Идентификатор спринта. Null — задача находится в бэклоге.</summary>
    public Guid? SprintId { get; private set; }

    /// <summary>Спринт, к которому относится задача.</summary>
    public Sprint? Sprint { get; private set; }

    /// <summary>Идентификатор родительской задачи для иерархии подзадач.</summary>
    public Guid? ParentWorkTaskId { get; private set; }

    /// <summary>Родительская задача.</summary>
    public WorkTask? ParentWorkTask { get; private set; }

    /// <summary>Дочерние задачи.</summary>
    public IReadOnlyCollection<WorkTask> Subtasks => _subtasks.AsReadOnly();

    /// <summary>Идентификатор типа задачи.</summary>
    public Guid? WorkTaskTypeId { get; private set; }

    /// <summary>Тип задачи.</summary>
    public WorkTaskType? WorkTaskType { get; private set; }

    /// <summary>Идентификатор назначенного исполнителя.</summary>
    public Guid? AssigneeId { get; private set; }

    /// <summary>Пользователь, назначенный исполнителем.</summary>
    public User? Assignee { get; private set; }

    /// <summary>Заголовок задачи.</summary>
    public string Title { get; private set; } = string.Empty;

    /// <summary>Подробное описание задачи.</summary>
    public string? Description { get; private set; }

    /// <summary>Планируемая дата начала для диаграммы Ганта.</summary>
    public DateOnly? PlannedStartDate { get; private set; }

    /// <summary>Планируемая дата окончания для диаграммы Ганта.</summary>
    public DateOnly? PlannedEndDate { get; private set; }

    /// <summary>Крайний срок выполнения.</summary>
    public DateOnly? Deadline { get; private set; }

    /// <summary>Оценка трудозатрат в часах.</summary>
    public decimal? EstimatedHours { get; private set; }

    /// <summary>Приоритет задачи.</summary>
    public WorkTaskPriority Priority { get; private set; } = WorkTaskPriority.Normal;

    /// <summary>Состояние выполнения задачи.</summary>
    public WorkTaskStatus Status { get; private set; } = WorkTaskStatus.New;

    /// <summary>Момент фактического завершения задачи в UTC.</summary>
    public DateTime? CompletedAtUtc { get; private set; }

    private readonly List<WorkTask> _subtasks = [];

    private readonly List<WorkTaskComment> _comments = [];

    /// <summary>Комментарии к задаче.</summary>
    public IReadOnlyCollection<WorkTaskComment> Comments => _comments.AsReadOnly();

    private readonly List<TimeEntry> _timeEntries = [];

    /// <summary>Записи рабочего времени по задаче.</summary>
    public IReadOnlyCollection<TimeEntry> TimeEntries => _timeEntries.AsReadOnly();

    private readonly List<WorkTaskDependency> _dependencies = [];

    /// <summary>Зависимости задачи: задачи, которые должны быть завершены до начала этой.</summary>
    public IReadOnlyCollection<WorkTaskDependency> Dependencies => _dependencies.AsReadOnly();

    private readonly List<WorkTaskDependency> _dependents = [];

    /// <summary>Задачи, которые зависят от этой: не могут начаться до её завершения.</summary>
    public IReadOnlyCollection<WorkTaskDependency> Dependents => _dependents.AsReadOnly();

    private WorkTask() { }

    /// <summary>Создаёт рабочую задачу.</summary>
    /// <param name="projectId">Идентификатор проекта.</param>
    /// <param name="title">Заголовок.</param>
    /// <param name="description">Описание.</param>
    /// <param name="assigneeId">Исполнитель.</param>
    /// <param name="projectStageId">Этап проекта.</param>
    /// <param name="workTaskTypeId">Тип задачи.</param>
    /// <param name="deadline">Крайний срок.</param>
    /// <param name="estimatedHours">Оценка трудозатрат.</param>
    /// <param name="priority">Приоритет.</param>
    /// <param name="parentWorkTaskId">Родительская задача.</param>
    public WorkTask(Guid projectId, string title, string? description = null, Guid? assigneeId = null,
        Guid? projectStageId = null, Guid? workTaskTypeId = null, DateOnly? deadline = null,
        decimal? estimatedHours = null, WorkTaskPriority priority = WorkTaskPriority.Normal,
        Guid? parentWorkTaskId = null)
    {
        if (projectId == Guid.Empty)
            throw new ArgumentException("Идентификатор проекта обязателен.", nameof(projectId));
        ProjectId = projectId;
        UpdateDetails(title, description, deadline, estimatedHours, priority);
        AssigneeId = assigneeId;
        ProjectStageId = projectStageId;
        WorkTaskTypeId = workTaskTypeId;
        ParentWorkTaskId = parentWorkTaskId;
    }

    /// <summary>Изменяет содержание и плановые параметры задачи.</summary>
    /// <param name="title">Заголовок.</param>
    /// <param name="description">Описание.</param>
    /// <param name="deadline">Крайний срок.</param>
    /// <param name="estimatedHours">Плановые часы.</param>
    /// <param name="priority">Приоритет.</param>
    public void UpdateDetails(string title, string? description, DateOnly? deadline,
        decimal? estimatedHours, WorkTaskPriority priority)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Заголовок задачи обязателен.", nameof(title));
        if (estimatedHours < 0)
            throw new ArgumentOutOfRangeException(nameof(estimatedHours));

        Title = title.Trim();
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        Deadline = deadline;
        EstimatedHours = estimatedHours;
        Priority = priority;
        MarkAsUpdated();
    }

    /// <summary>Устанавливает плановые даты начала и окончания.</summary>
    /// <param name="plannedStartDate">Плановая дата начала.</param>
    /// <param name="plannedEndDate">Плановая дата окончания.</param>
    public void SetPlannedDates(DateOnly? plannedStartDate, DateOnly? plannedEndDate)
    {
        if (plannedStartDate.HasValue && plannedEndDate.HasValue && plannedEndDate < plannedStartDate)
            throw new ArgumentException(
                "Плановая дата окончания не может быть раньше плановой даты начала.");
        PlannedStartDate = plannedStartDate;
        PlannedEndDate = plannedEndDate;
        MarkAsUpdated();
    }

    /// <summary>Назначает исполнителя или снимает назначение.</summary>
    /// <param name="assigneeId">Идентификатор исполнителя.</param>
    public void AssignTo(Guid? assigneeId)
    {
        AssigneeId = assigneeId;
        MarkAsUpdated();
    }

    /// <summary>Переносит задачу на другой этап.</summary>
    /// <param name="projectStageId">Идентификатор этапа или null.</param>
    public void MoveToStage(Guid? projectStageId)
    {
        ProjectStageId = projectStageId;
        MarkAsUpdated();
    }

    /// <summary>Перемещает задачу в спринт или возвращает в бэклог.</summary>
    /// <param name="sprintId">Идентификатор спринта или null для бэклога.</param>
    public void MoveToSprint(Guid? sprintId)
    {
        SprintId = sprintId;
        MarkAsUpdated();
    }

    /// <summary>Изменяет тип задачи.</summary>
    /// <param name="workTaskTypeId">Идентификатор типа или null.</param>
    public void ChangeWorkTaskType(Guid? workTaskTypeId)
    {
        WorkTaskTypeId = workTaskTypeId;
        MarkAsUpdated();
    }

    /// <summary>
    /// Изменяет состояние выполнения.
    /// При переводе в <see cref="WorkTaskStatus.Completed"/> фиксирует
    /// <see cref="CompletedAtUtc"/>; при возврате в любой другой статус — очищает его.
    /// </summary>
    /// <param name="status">Новое состояние.</param>
    /// <param name="completedAtUtc">
    /// Момент завершения в UTC. Если не задан — используется <see cref="DateTime.UtcNow"/>.
    /// Передавайте значение из <c>IDateTimeProvider</c> для тестируемости сценариев.
    /// </param>
    public void ChangeStatus(WorkTaskStatus status, DateTime? completedAtUtc = null)
    {
        if (Status == status)
            return;

        if (completedAtUtc.HasValue && completedAtUtc.Value.Kind != DateTimeKind.Utc)
            throw new ArgumentException("Время должно быть в UTC.", nameof(completedAtUtc));

        Status = status;

        if (status == WorkTaskStatus.Completed)
            CompletedAtUtc = completedAtUtc ?? DateTime.UtcNow;
        else
            CompletedAtUtc = null;

        MarkAsUpdated();
    }

    /// <summary>Назначает родительскую задачу.</summary>
    /// <param name="parentWorkTaskId">Идентификатор родительской задачи или null.</param>
    public void SetParent(Guid? parentWorkTaskId)
    {
        if (parentWorkTaskId == Id)
            throw new InvalidOperationException("Задача не может быть родителем самой себя.");
        ParentWorkTaskId = parentWorkTaskId;
        MarkAsUpdated();
    }

    /// <summary>Добавляет комментарий к задаче.</summary>
    /// <param name="comment">Комментарий.</param>
    public void AddComment(WorkTaskComment comment)
    {
        ArgumentNullException.ThrowIfNull(comment);
        if (comment.WorkTaskId != Id)
            throw new InvalidOperationException("Комментарий относится к другой задаче.");
        _comments.Add(comment);
        MarkAsUpdated();
    }

    /// <summary>
    /// Добавляет зависимость от другой задачи.
    /// Проверяет, что задача не зависит от самой себя и что зависимость ещё не добавлена.
    /// </summary>
    /// <param name="dependency">Зависимость.</param>
    public void AddDependency(WorkTaskDependency dependency)
    {
        ArgumentNullException.ThrowIfNull(dependency);
        if (dependency.WorkTaskId != Id)
            throw new InvalidOperationException("Зависимость относится к другой задаче.");
        if (dependency.DependsOnWorkTaskId == Id)
            throw new InvalidOperationException("Задача не может зависеть от самой себя.");
        if (_dependencies.Any(x => x.DependsOnWorkTaskId == dependency.DependsOnWorkTaskId))
            throw new InvalidOperationException("Зависимость от этой задачи уже существует.");
        _dependencies.Add(dependency);
        MarkAsUpdated();
    }

    /// <summary>Удаляет зависимость от задачи.</summary>
    /// <param name="dependency">Зависимость для удаления.</param>
    public void RemoveDependency(WorkTaskDependency dependency)
    {
        ArgumentNullException.ThrowIfNull(dependency);
        _dependencies.Remove(dependency);
        MarkAsUpdated();
    }
}
