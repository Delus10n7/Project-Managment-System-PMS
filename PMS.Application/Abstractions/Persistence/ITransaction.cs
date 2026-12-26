namespace PMS.Application.Abstractions.Persistence;

/// <summary>
/// Транзакция базы данных, управляемая из слоя Application.
/// </summary>
public interface ITransaction : IAsyncDisposable
{
    /// <summary>Фиксирует транзакцию.</summary>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task CommitAsync(CancellationToken cancellationToken);

    /// <summary>Откатывает транзакцию.</summary>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task RollbackAsync(CancellationToken cancellationToken);
}
