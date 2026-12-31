using PMS.Domain.Entities;

namespace PMS.Application.Features.WorkTaskDependencies.Common;

/// <summary>Проекция зависимости между задачами с краткими сведениями о задаче-цели.</summary>
/// <param name="Id">Идентификатор зависимости.</param>
/// <param name="WorkTaskId">Зависимая задача.</param>
/// <param name="WorkTaskTitle">Заголовок зависимой задачи.</param>
/// <param name="DependsOnWorkTaskId">Задача, от которой зависит.</param>
/// <param name="DependsOnWorkTaskTitle">Заголовок задачи, от которой зависит.</param>
public sealed record WorkTaskDependencyResult(
    Guid Id,
    Guid WorkTaskId,
    string WorkTaskTitle,
    Guid DependsOnWorkTaskId,
    string DependsOnWorkTaskTitle)
{
    /// <summary>
    /// Преобразует доменную сущность в проекцию.
    /// Ожидается, что навигации <see cref="WorkTaskDependency.WorkTask"/> и
    /// <see cref="WorkTaskDependency.DependsOnWorkTask"/> загружены.
    /// </summary>
    /// <param name="dependency">Зависимость.</param>
    public static WorkTaskDependencyResult From(WorkTaskDependency dependency)
    {
        ArgumentNullException.ThrowIfNull(dependency);
        return new WorkTaskDependencyResult(
            dependency.Id,
            dependency.WorkTaskId,
            dependency.WorkTask?.Title ?? string.Empty,
            dependency.DependsOnWorkTaskId,
            dependency.DependsOnWorkTask?.Title ?? string.Empty);
    }
}

/// <summary>Результат запроса зависимостей задачи (в обе стороны).</summary>
/// <param name="Dependencies">
/// Задачи, которые должны быть завершены до текущей
/// (<c>WorkTaskId = current</c>).
/// </param>
/// <param name="Dependents">
/// Задачи, которые зависят от текущей
/// (<c>DependsOnWorkTaskId = current</c>).
/// </param>
public sealed record WorkTaskDependenciesResult(
    IReadOnlyList<WorkTaskDependencyResult> Dependencies,
    IReadOnlyList<WorkTaskDependencyResult> Dependents);
