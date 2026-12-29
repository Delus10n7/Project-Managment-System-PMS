using Microsoft.EntityFrameworkCore;

using PMS.Application.Abstractions.Persistence;
using PMS.Domain.Entities;
using PMS.Domain.Enums;

namespace PMS.Infrastructure.Persistence.Repositories;

/// <summary>
/// Репозиторий табелей на EF Core.
/// </summary>
public sealed class TimesheetRepository : ITimesheetRepository
{
    private readonly ApplicationDbContext _context;

    /// <summary>Создаёт репозиторий.</summary>
    /// <param name="context">Контекст EF Core.</param>
    public TimesheetRepository(ApplicationDbContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        _context = context;
    }

    /// <inheritdoc />
    public Task<Timesheet?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => _context.Timesheets.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

    /// <inheritdoc />
    public Task<Timesheet?> GetByIdWithEntriesAsync(Guid id, CancellationToken cancellationToken)
        => _context.Timesheets
            .Include(t => t.Entries)
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

    /// <inheritdoc />
    public Task<Timesheet?> GetByUserAndPeriodAsync(
        Guid userId, DateOnly weekStart, DateOnly weekEnd, CancellationToken cancellationToken)
        => _context.Timesheets
            .FirstOrDefaultAsync(
                t => t.UserId == userId && t.WeekStart == weekStart && t.WeekEnd == weekEnd,
                cancellationToken);

    /// <inheritdoc />
    public async Task<IReadOnlyList<Timesheet>> GetByUserAsync(
        Guid userId, CancellationToken cancellationToken)
    {
        var timesheets = await _context.Timesheets
            .Include(t => t.Entries)
            .Where(t => t.UserId == userId)
            .OrderByDescending(t => t.WeekStart)
            .ToListAsync(cancellationToken);

        return timesheets;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Timesheet>> GetByStatusAsync(
        TimesheetStatus status, CancellationToken cancellationToken)
    {
        var timesheets = await _context.Timesheets
            .Include(t => t.Entries)
            .Where(t => t.Status == status)
            .OrderBy(t => t.SubmittedAtUtc)
            .ToListAsync(cancellationToken);

        return timesheets;
    }

    /// <inheritdoc />
    public async Task AddAsync(Timesheet timesheet, CancellationToken cancellationToken)
        => await _context.Timesheets.AddAsync(timesheet, cancellationToken);

    /// <inheritdoc />
    public void Update(Timesheet timesheet) => _context.Timesheets.Update(timesheet);
}
