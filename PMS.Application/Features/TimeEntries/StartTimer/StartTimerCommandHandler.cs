using MediatR;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Abstractions.Services;
using PMS.Application.Common;
using PMS.Domain.Entities;
using PMS.Domain.Enums;

namespace PMS.Application.Features.TimeEntries.StartTimer;

/// <summary>
/// Обработчик команды запуска таймера.
/// Проверяет, что у пользователя нет активного таймера и что задача открыта.
/// </summary>
internal sealed class StartTimerCommandHandler
    : IRequestHandler<StartTimerCommand, Result<TimeEntryResult>>
{
    private readonly ITimeEntryRepository _timeEntries;
    private readonly IWorkTaskRepository _tasks;
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTimeProvider _clock;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>Создаёт обработчик.</summary>
    public StartTimerCommandHandler(
        ITimeEntryRepository timeEntries,
        IWorkTaskRepository tasks,
        ICurrentUserService currentUser,
        IDateTimeProvider clock,
        IUnitOfWork unitOfWork)
    {
        _timeEntries = timeEntries;
        _tasks = tasks;
        _currentUser = currentUser;
        _clock = clock;
        _unitOfWork = unitOfWork;
    }

    /// <inheritdoc />
    public async Task<Result<TimeEntryResult>> Handle(
        StartTimerCommand request, CancellationToken cancellationToken)
    {
        if (!_currentUser.IsAuthenticated || _currentUser.UserId == Guid.Empty)
            return Result<TimeEntryResult>.Fail(
                Errors.Unauthorized("Пользователь не аутентифицирован."));

        var userId = _currentUser.UserId;

        // Правило: у сотрудника не может быть двух активных таймеров.
        // Защищено также filtered unique index UX_TimeEntries_ActiveTimer_PerUser.
        var active = await _timeEntries.GetActiveTimerAsync(userId, cancellationToken);
        if (active is not null)
            return Result<TimeEntryResult>.Fail(
                Errors.Conflict("У пользователя уже есть активный таймер."));

        var task = await _tasks.GetByIdAsync(request.WorkTaskId, cancellationToken);
        if (task is null)
            return Result<TimeEntryResult>.Fail(Errors.NotFound("Задача не найдена."));

        if (task.Status is WorkTaskStatus.Completed or WorkTaskStatus.Cancelled)
            return Result<TimeEntryResult>.Fail(
                Errors.Conflict("Нельзя фиксировать время по закрытой задаче."));

        // Время передаём из IDateTimeProvider — для тестируемости сценария.
        var entry = TimeEntry.StartTimer(
            request.WorkTaskId, userId, request.Description, _clock.UtcNow);

        await _timeEntries.AddAsync(entry, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<TimeEntryResult>.Success(Map(entry));
    }

    /// <summary>Преобразует доменную сущность в результат сценария.</summary>
    private static TimeEntryResult Map(TimeEntry e) => new(
        e.Id, e.WorkTaskId, e.UserId, e.WorkDate,
        e.DurationMinutes, e.IsRunning, e.StartedAtUtc, e.EndedAtUtc, e.Description);
}
