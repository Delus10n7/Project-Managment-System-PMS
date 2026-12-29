using MediatR;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Abstractions.Services;
using PMS.Application.Common;
using PMS.Application.Features.TimeEntries.StartTimer;

namespace PMS.Application.Features.TimeEntries.GetMyTimeEntries;

/// <summary>Обработчик запроса записей времени текущего пользователя.</summary>
internal sealed class GetMyTimeEntriesQueryHandler
    : IRequestHandler<GetMyTimeEntriesQuery, Result<IReadOnlyList<TimeEntryResult>>>
{
    private readonly ITimeEntryRepository _timeEntries;
    private readonly ICurrentUserService _currentUser;

    /// <summary>Создаёт обработчик.</summary>
    public GetMyTimeEntriesQueryHandler(
        ITimeEntryRepository timeEntries,
        ICurrentUserService currentUser)
    {
        _timeEntries = timeEntries;
        _currentUser = currentUser;
    }

    /// <inheritdoc />
    public async Task<Result<IReadOnlyList<TimeEntryResult>>> Handle(
        GetMyTimeEntriesQuery request, CancellationToken cancellationToken)
    {
        if (!_currentUser.IsAuthenticated || _currentUser.UserId == Guid.Empty)
            return Result<IReadOnlyList<TimeEntryResult>>.Fail(
                Errors.Unauthorized("Пользователь не аутентифицирован."));

        if (request.From > request.To)
            return Result<IReadOnlyList<TimeEntryResult>>.Fail(
                Errors.Validation("Начало периода не может быть позже окончания."));

        var entries = await _timeEntries.GetByUserAndPeriodAsync(
            _currentUser.UserId, request.From, request.To, cancellationToken);

        var result = entries.Select(TimeEntryResult.From).ToList();
        return Result<IReadOnlyList<TimeEntryResult>>.Success(result);
    }
}
