using PMS.Domain.Common;

namespace PMS.Domain.Entities;

/// <summary>
/// Справочник типов рабочих задач.
/// </summary>
public class WorkTaskType : AuditableEntity
{
    /// <summary>Название типа задачи.</summary>
    public string Name { get; private set; } = string.Empty;
    /// <summary>Описание типа задачи.</summary>
    public string? Description { get; private set; }
    /// <summary>Признак активности типа задачи.</summary>
    public bool IsActive { get; private set; } = true;

    private readonly List<WorkTask> _workTasks = [];
    /// <summary>Рабочие задачи данного типа.</summary>
    public IReadOnlyCollection<WorkTask> WorkTasks => _workTasks.AsReadOnly();

    private WorkTaskType() { }

    /// <summary>Создаёт тип рабочей задачи.</summary>
    /// <param name="name">Название типа.</param>
    /// <param name="description">Описание типа.</param>
    public WorkTaskType(string name, string? description = null) => Update(name, description);

    /// <summary>Изменяет название и описание типа.</summary>
    /// <param name="name">Новое название.</param>
    /// <param name="description">Новое описание.</param>
    public void Update(string name, string? description)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Название типа обязательно.", nameof(name));
        Name = name.Trim();
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        MarkAsUpdated();
    }

    /// <summary>Изменяет состояние активности типа.</summary>
    /// <param name="isActive">Новое состояние активности.</param>
    public void SetActive(bool isActive) { IsActive = isActive; MarkAsUpdated(); }
}
