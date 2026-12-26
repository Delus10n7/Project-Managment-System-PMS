using MediatR;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Abstractions.Services;
using PMS.Application.Common;
using PMS.Application.Features.TimeEntries.StartTimer;

namespace PMS.Application.Features.TimeEntries.GetActiveTimer;

/// <summary>
/// Обработчик запроса активного таймера.
/// </summary>
internal sealed class GetActiveTimerQueryHandler
    : IRequestHandler<GetActiveTimerQuery, Result<TimeEntryResult?>>
{
    private readonly ITimeEntryRepository _timeEntries;
    private readonly ICurrentUserService _currentUser;

    /// <summary>Создаёт обработчик.</summary>
    public GetActiveTimerQueryHandler(
        ITimeEntryRepository timeEntries,
        ICurrentUserService currentUser)
    {
        _timeEntries = timeEntries;
        _currentUser = currentUser;
    }

    /// <inheritdoc />
    public async Task<Result<TimeEntryResult?>> Handle(
        GetActiveTimerQuery request, CancellationToken cancellationToken)
    {
        // Единая проверка аутентификации — как в StartTimerCommandHandler.
        // Без токена UserId = Guid.Empty, иначе получили бы Success(null) вместо Unauthorized.
        if (!_currentUser.IsAuthenticated || _currentUser.UserId == Guid.Empty)
            return Result<TimeEntryResult?>.Fail(
                Errors.Unauthorized("Пользователь не аутентифицирован."));

        var entry = await _timeEntries.GetActiveTimerAsync(_currentUser.UserId, cancellationToken);
        if (entry is null)
            return Result<TimeEntryResult?>.Success(null);

        return Result<TimeEntryResult?>.Success(new TimeEntryResult(
            entry.Id, entry.WorkTaskId, entry.UserId, entry.WorkDate,
            entry.DurationMinutes, entry.IsRunning,
            entry.StartedAtUtc, entry.EndedAtUtc, entry.Description));
    }
}
