using Microsoft.EntityFrameworkCore.Storage;

using PMS.Application.Abstractions.Persistence;

namespace PMS.Infrastructure.Persistence;

/// <summary>
/// Обёртка над <see cref="IDbContextTransaction"/>, реализующая
/// <see cref="ITransaction"/> из слоя Application.
/// </summary>
internal sealed class Transaction : ITransaction
{
    private readonly IDbContextTransaction _transaction;

    /// <summary>Создаёт обёртку.</summary>
    /// <param name="transaction">Транзакция EF Core.</param>
    public Transaction(IDbContextTransaction transaction)
    {
        ArgumentNullException.ThrowIfNull(transaction);
        _transaction = transaction;
    }

    /// <inheritdoc />
    public Task CommitAsync(CancellationToken cancellationToken)
        => _transaction.CommitAsync(cancellationToken);

    /// <inheritdoc />
    public Task RollbackAsync(CancellationToken cancellationToken)
        => _transaction.RollbackAsync(cancellationToken);

    /// <inheritdoc />
    public ValueTask DisposeAsync() => _transaction.DisposeAsync();
}
