using Microsoft.EntityFrameworkCore;

using PMS.Application.Abstractions.Persistence;
using PMS.Domain.Entities;

namespace PMS.Infrastructure.Persistence.Repositories;

/// <summary>
/// Репозиторий записей учёта рабочего времени на EF Core.
/// </summary>
public sealed class TimeEntryRepository : ITimeEntryRepository
{
    private readonly ApplicationDbContext _context;

    /// <summary>Создаёт репозиторий.</summary>
    /// <param name="context">Контекст EF Core.</param>
    public TimeEntryRepository(ApplicationDbContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        _context = context;
    }

    /// <inheritdoc />
    public Task<TimeEntry?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => _context.TimeEntries.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

    /// <inheritdoc />
    public Task<TimeEntry?> GetByIdWithWorkTaskAsync(Guid id, CancellationToken cancellationToken)
        => _context.TimeEntries
            .Include(t => t.WorkTask)
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

    /// <inheritdoc />
    public Task<TimeEntry?> GetActiveTimerAsync(Guid userId, CancellationToken cancellationToken)
        => _context.TimeEntries
            .FirstOrDefaultAsync(t => t.UserId == userId && t.IsRunning, cancellationToken);

    /// <inheritdoc />
    public async Task<IReadOnlyList<TimeEntry>> GetByUserAndPeriodAsync(
        Guid userId, DateOnly dateFrom, DateOnly dateTo, CancellationToken cancellationToken)
    {
        var entries = await _context.TimeEntries
            .Where(t => t.UserId == userId
                        && t.WorkDate >= dateFrom
                        && t.WorkDate <= dateTo)
            .OrderBy(t => t.WorkDate)
            .ThenBy(t => t.StartedAtUtc)
            .ToListAsync(cancellationToken);

        return entries;
    }

    /// <inheritdoc />
    public async Task AddAsync(TimeEntry entry, CancellationToken cancellationToken)
        => await _context.TimeEntries.AddAsync(entry, cancellationToken);

    /// <inheritdoc />
    public void Update(TimeEntry entry) => _context.TimeEntries.Update(entry);
}
