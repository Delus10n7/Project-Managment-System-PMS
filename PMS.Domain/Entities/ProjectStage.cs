using PMS.Domain.Common;

namespace PMS.Domain.Entities;

/// <summary>
/// Этап проекта, позволяющий группировать работы по последовательным частям.
/// </summary>
public class ProjectStage : AuditableEntity
{
    /// <summary>Идентификатор проекта.</summary>
    public Guid ProjectId { get; private set; }
    /// <summary>Проект, которому принадлежит этап.</summary>
    public Project Project { get; private set; } = null!;
    /// <summary>Название этапа.</summary>
    public string Name { get; private set; } = string.Empty;
    /// <summary>Описание этапа.</summary>
    public string? Description { get; private set; }
    /// <summary>Дата начала этапа.</summary>
    public DateOnly? StartDate { get; private set; }
    /// <summary>Дата окончания этапа.</summary>
    public DateOnly? EndDate { get; private set; }
    /// <summary>Порядковый номер этапа в проекте.</summary>
    public int Order { get; private set; }

    private readonly List<WorkTask> _workTasks = [];
    /// <summary>Рабочие задачи этапа.</summary>
    public IReadOnlyCollection<WorkTask> WorkTasks => _workTasks.AsReadOnly();

    private ProjectStage() { }

    /// <summary>Создаёт этап проекта.</summary>
    /// <param name="projectId">Идентификатор проекта.</param>
    /// <param name="name">Название этапа.</param>
    /// <param name="order">Порядковый номер.</param>
    /// <param name="description">Описание.</param>
    /// <param name="startDate">Дата начала.</param>
    /// <param name="endDate">Дата окончания.</param>
    public ProjectStage(Guid projectId, string name, int order, string? description = null,
        DateOnly? startDate = null, DateOnly? endDate = null)
    {
        if (projectId == Guid.Empty) throw new ArgumentException("Идентификатор проекта обязателен.", nameof(projectId));
        ProjectId = projectId;
        UpdateDetails(name, order, description, startDate, endDate);
    }

    /// <summary>Изменяет параметры этапа.</summary>
    /// <param name="name">Название.</param>
    /// <param name="order">Порядок.</param>
    /// <param name="description">Описание.</param>
    /// <param name="startDate">Дата начала.</param>
    /// <param name="endDate">Дата окончания.</param>
    public void UpdateDetails(string name, int order, string? description, DateOnly? startDate, DateOnly? endDate)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Название этапа обязательно.", nameof(name));
        if (order < 0) throw new ArgumentOutOfRangeException(nameof(order));
        if (startDate.HasValue && endDate.HasValue && endDate < startDate)
            throw new ArgumentException("Дата окончания не может быть раньше даты начала.");
        Name = name.Trim();
        Order = order;
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        StartDate = startDate;
        EndDate = endDate;
        MarkAsUpdated();
    }
}
