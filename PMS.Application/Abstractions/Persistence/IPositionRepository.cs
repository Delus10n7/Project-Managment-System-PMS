using PMS.Domain.Entities;

namespace PMS.Application.Abstractions.Persistence;

/// <summary>Репозиторий должностей (справочник).</summary>
public interface IPositionRepository
{
    /// <summary>Возвращает должность по идентификатору.</summary>
    /// <param name="id">Идентификатор должности.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task<Position?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>Возвращает все должности (опционально только активные).</summary>
    /// <param name="includeInactive">Включать неактивные.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task<IReadOnlyList<Position>> GetAllAsync(
        bool includeInactive, CancellationToken cancellationToken);

    /// <summary>Добавляет должность.</summary>
    /// <param name="position">Должность.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task AddAsync(Position position, CancellationToken cancellationToken);

    /// <summary>Обновляет должность.</summary>
    /// <param name="position">Должность.</param>
    void Update(Position position);
}
