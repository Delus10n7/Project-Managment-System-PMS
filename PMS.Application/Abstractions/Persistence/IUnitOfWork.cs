namespace PMS.Application.Abstractions.Persistence;

/// <summary>
/// Единица работы, объединяющая доступ к репозиториям и управление транзакциями.
/// </summary>
public interface IUnitOfWork
{
    /// <summary>Сохраняет все изменения в базу данных.</summary>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Количество затронутых записей.</returns>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);

    /// <summary>Начинает транзакцию базы данных.</summary>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task<ITransaction> BeginTransactionAsync(CancellationToken cancellationToken);
}
