using PMS.Domain.Entities;

namespace PMS.Application.Abstractions.Persistence;

/// <summary>Репозиторий типов рабочих задач (справочник).</summary>
public interface IWorkTaskTypeRepository
{
    /// <summary>Возвращает тип задачи по идентификатору.</summary>
    /// <param name="id">Идентификатор типа.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task<WorkTaskType?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>Возвращает все типы задач (опционально только активные).</summary>
    /// <param name="includeInactive">Включать неактивные.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task<IReadOnlyList<WorkTaskType>> GetAllAsync(
        bool includeInactive, CancellationToken cancellationToken);

    /// <summary>Добавляет тип задачи.</summary>
    /// <param name="workTaskType">Тип задачи.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task AddAsync(WorkTaskType workTaskType, CancellationToken cancellationToken);

    /// <summary>Обновляет тип задачи.</summary>
    /// <param name="workTaskType">Тип задачи.</param>
    void Update(WorkTaskType workTaskType);
}
