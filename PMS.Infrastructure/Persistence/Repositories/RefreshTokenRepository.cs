using Microsoft.EntityFrameworkCore;

using PMS.Application.Abstractions.Persistence;
using PMS.Domain.Entities;

namespace PMS.Infrastructure.Persistence.Repositories;

/// <summary>
/// Репозиторий refresh-токенов на EF Core.
/// </summary>
public sealed class RefreshTokenRepository : IRefreshTokenRepository
{
    private readonly ApplicationDbContext _context;

    /// <summary>Создаёт репозиторий.</summary>
    /// <param name="context">Контекст EF Core.</param>
    public RefreshTokenRepository(ApplicationDbContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        _context = context;
    }

    /// <inheritdoc />
    public Task<RefreshToken?> GetByTokenAsync(string token, CancellationToken cancellationToken)
        => _context.RefreshTokens.SingleOrDefaultAsync(t => t.Token == token, cancellationToken);

    /// <inheritdoc />
    public async Task AddAsync(RefreshToken token, CancellationToken cancellationToken)
        => await _context.RefreshTokens.AddAsync(token, cancellationToken);

    /// <inheritdoc />
    public void Update(RefreshToken token)
        => _context.RefreshTokens.Update(token);
}
