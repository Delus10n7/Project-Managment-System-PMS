using MediatR;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Abstractions.Services;
using PMS.Application.Common;
using PMS.Application.Features.TimeEntries.StartTimer;
using PMS.Domain.Entities;

namespace PMS.Application.Features.TimeEntries.StopTimer;

/// <summary>
/// Обработчик команды остановки таймера.
/// </summary>
internal sealed class StopTimerCommandHandler
    : IRequestHandler<StopTimerCommand, Result<TimeEntryResult>>
{
    private readonly ITimeEntryRepository _timeEntries;
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTimeProvider _clock;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>Создаёт обработчик.</summary>
    public StopTimerCommandHandler(
        ITimeEntryRepository timeEntries,
        ICurrentUserService currentUser,
        IDateTimeProvider clock,
        IUnitOfWork unitOfWork)
    {
        _timeEntries = timeEntries;
        _currentUser = currentUser;
        _clock = clock;
        _unitOfWork = unitOfWork;
    }

    /// <inheritdoc />
    public async Task<Result<TimeEntryResult>> Handle(
        StopTimerCommand request, CancellationToken cancellationToken)
    {
        if (!_currentUser.IsAuthenticated || _currentUser.UserId == Guid.Empty)
            return Result<TimeEntryResult>.Fail(
                Errors.Unauthorized("Пользователь не аутентифицирован."));

        var userId = _currentUser.UserId;

        var entry = await _timeEntries.GetByIdAsync(request.TimeEntryId, cancellationToken);
        if (entry is null)
            return Result<TimeEntryResult>.Fail(Errors.NotFound("Запись времени не найдена."));

        if (entry.UserId != userId)
            return Result<TimeEntryResult>.Fail(Errors.Forbidden("Нельзя остановить чужой таймер."));

        if (!entry.IsRunning)
            return Result<TimeEntryResult>.Fail(Errors.Conflict("Таймер уже остановлен."));

        entry.StopTimer(_clock.UtcNow);

        _timeEntries.Update(entry);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<TimeEntryResult>.Success(Map(entry));
    }

    /// <summary>Преобразует доменную сущность в результат сценария.</summary>
    private static TimeEntryResult Map(TimeEntry e) => new(
        e.Id, e.WorkTaskId, e.UserId, e.WorkDate,
        e.DurationMinutes, e.IsRunning, e.StartedAtUtc, e.EndedAtUtc, e.Description);
}
