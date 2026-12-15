using PMS.Domain.Common;

namespace PMS.Domain.Entities;

/// <summary>
/// Зависимость рабочей задачи от другой задачи.
/// Задача <see cref="WorkTaskId"/> не может быть начата до завершения <see cref="DependsOnWorkTaskId"/>.
/// </summary>
public class WorkTaskDependency : BaseEntity
{
    /// <summary>Идентификатор задачи, которая зависит от другой.</summary>
    public Guid WorkTaskId { get; private set; }

    /// <summary>Зависимая задача.</summary>
    public WorkTask WorkTask { get; private set; } = null!;

    /// <summary>Идентификатор задачи, от которой зависит текущая.</summary>
    public Guid DependsOnWorkTaskId { get; private set; }

    /// <summary>Задача, от которой зависит текущая.</summary>
    public WorkTask DependsOnWorkTask { get; private set; } = null!;

    private WorkTaskDependency() { }

    /// <summary>Создаёт зависимость между задачами.</summary>
    /// <param name="workTaskId">Идентификатор зависимой задачи.</param>
    /// <param name="dependsOnWorkTaskId">Идентификатор задачи, от которой зависит текущая.</param>
    public WorkTaskDependency(Guid workTaskId, Guid dependsOnWorkTaskId)
    {
        if (workTaskId == Guid.Empty) throw new ArgumentException("Задача обязательна.", nameof(workTaskId));
        if (dependsOnWorkTaskId == Guid.Empty) throw new ArgumentException("Зависимая задача обязательна.", nameof(dependsOnWorkTaskId));
        if (workTaskId == dependsOnWorkTaskId) throw new ArgumentException("Задача не может зависеть от самой себя.");
        WorkTaskId = workTaskId;
        DependsOnWorkTaskId = dependsOnWorkTaskId;
    }
}
