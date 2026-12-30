using Microsoft.EntityFrameworkCore;

using PMS.Application.Abstractions.Persistence;
using PMS.Domain.Entities;

namespace PMS.Infrastructure.Persistence.Repositories;

/// <summary>Репозиторий должностей на EF Core.</summary>
public sealed class PositionRepository : IPositionRepository
{
    private readonly ApplicationDbContext _context;

    /// <summary>Создаёт репозиторий.</summary>
    /// <param name="context">Контекст EF Core.</param>
    public PositionRepository(ApplicationDbContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        _context = context;
    }

    /// <inheritdoc />
    public Task<Position?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => _context.Positions.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

    /// <inheritdoc />
    public async Task<IReadOnlyList<Position>> GetAllAsync(
        bool includeInactive, CancellationToken cancellationToken)
    {
        var query = _context.Positions.AsQueryable();
        if (!includeInactive)
            query = query.Where(p => p.IsActive);

        var items = await query
            .OrderBy(p => p.Name)
            .ToListAsync(cancellationToken);
        return items;
    }

    /// <inheritdoc />
    public async Task AddAsync(Position position, CancellationToken cancellationToken)
        => await _context.Positions.AddAsync(position, cancellationToken);

    /// <inheritdoc />
    public void Update(Position position) => _context.Positions.Update(position);
}
