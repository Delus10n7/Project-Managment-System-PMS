using Microsoft.EntityFrameworkCore;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Common;
using PMS.Domain.Entities;
using PMS.Domain.Enums;

namespace PMS.Infrastructure.Persistence.Repositories;

/// <summary>
/// Репозиторий пользователей на EF Core.
/// </summary>
public sealed class UserRepository : IUserRepository
{
    private readonly ApplicationDbContext _context;

    /// <summary>Создаёт репозиторий.</summary>
    /// <param name="context">Контекст EF Core.</param>
    public UserRepository(ApplicationDbContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        _context = context;
    }

    /// <inheritdoc />
    public Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => _context.Users.FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

    /// <inheritdoc />
    public Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken)
    {
        var normalized = NormalizeEmail(email);
        return _context.Users.FirstOrDefaultAsync(u => u.Email == normalized, cancellationToken);
    }

    /// <inheritdoc />
    public Task<User?> GetWithRefreshTokensAsync(Guid id, CancellationToken cancellationToken)
        => _context.Users
            .Include(u => u.RefreshTokens)
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

    /// <inheritdoc />
    public Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken)
    {
        var normalized = NormalizeEmail(email);
        return _context.Users.AnyAsync(u => u.Email == normalized, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<PagedResult<User>> GetPagedAsync(
        string? search,
        UserRole? role,
        bool? isActive,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var query = _context.Users
            .Include(u => u.Position)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLowerInvariant();
            query = query.Where(u =>
                u.FirstName.ToLower().Contains(s) ||
                u.LastName.ToLower().Contains(s) ||
                u.Email.Contains(s));
        }

        if (role.HasValue)
            query = query.Where(u => u.Role == role.Value);

        if (isActive.HasValue)
            query = query.Where(u => u.IsActive == isActive.Value);

        var total = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(u => u.Email)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<User>(items, total, page, pageSize);
    }

    /// <inheritdoc />
    public Task<bool> HasOtherAdminAsync(Guid excludeUserId, CancellationToken cancellationToken)
        => _context.Users.AnyAsync(
            u => u.Id != excludeUserId
                 && u.Role == UserRole.Administrator
                 && u.IsActive,
            cancellationToken);

    /// <inheritdoc />
    public async Task AddAsync(User user, CancellationToken cancellationToken)
        => await _context.Users.AddAsync(user, cancellationToken);

    /// <inheritdoc />
    public void Update(User user) => _context.Users.Update(user);

    /// <summary>
    /// Приводит email к каноническому виду так же, как <see cref="User.UpdateProfile"/>.
    /// Согласованность нужна, чтобы индексы/выборки попадали в сохранённое значение.
    /// </summary>
    private static string NormalizeEmail(string email)
        => email.Trim().ToLowerInvariant();
}
