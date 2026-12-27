using PMS.Application.Abstractions.Persistence;

namespace PMS.Infrastructure.Persistence;

/// <summary>
/// Реализация единицы работы поверх <see cref="ApplicationDbContext"/>.
/// </summary>
public sealed class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;

    /// <summary>Создаёт единицу работы.</summary>
    /// <param name="context">Контекст EF Core.</param>
    public UnitOfWork(ApplicationDbContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        _context = context;
    }

    /// <inheritdoc />
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken)
        => _context.SaveChangesAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<ITransaction> BeginTransactionAsync(CancellationToken cancellationToken)
    {
        var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
        return new Transaction(transaction);
    }
}
