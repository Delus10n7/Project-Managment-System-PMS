using MediatR;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Abstractions.Services;
using PMS.Application.Common;
using PMS.Application.Features.TimeEntries.StartTimer;
using PMS.Domain.Entities;
using PMS.Domain.Enums;

namespace PMS.Application.Features.TimeEntries.CreateManualTimeEntry;

/// <summary>
/// Обработчик команды ручного ввода времени.
/// Проверяет существование задачи и что она не закрыта.
/// </summary>
internal sealed class CreateManualTimeEntryCommandHandler
    : IRequestHandler<CreateManualTimeEntryCommand, Result<TimeEntryResult>>
{
    private readonly ITimeEntryRepository _timeEntries;
    private readonly IWorkTaskRepository _tasks;
    private readonly ICurrentUserService _currentUser;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>Создаёт обработчик.</summary>
    public CreateManualTimeEntryCommandHandler(
        ITimeEntryRepository timeEntries,
        IWorkTaskRepository tasks,
        ICurrentUserService currentUser,
        IUnitOfWork unitOfWork)
    {
        _timeEntries = timeEntries;
        _tasks = tasks;
        _currentUser = currentUser;
        _unitOfWork = unitOfWork;
    }

    /// <inheritdoc />
    public async Task<Result<TimeEntryResult>> Handle(
        CreateManualTimeEntryCommand request, CancellationToken cancellationToken)
    {
        if (!_currentUser.IsAuthenticated || _currentUser.UserId == Guid.Empty)
            return Result<TimeEntryResult>.Fail(
                Errors.Unauthorized("Пользователь не аутентифицирован."));

        var task = await _tasks.GetByIdAsync(request.WorkTaskId, cancellationToken);
        if (task is null)
            return Result<TimeEntryResult>.Fail(Errors.NotFound("Задача не найдена."));

        if (task.Status is WorkTaskStatus.Completed or WorkTaskStatus.Cancelled)
            return Result<TimeEntryResult>.Fail(
                Errors.Conflict("Нельзя фиксировать время по закрытой задаче."));

        var entry = TimeEntry.CreateManual(
            request.WorkTaskId,
            _currentUser.UserId,
            request.WorkDate,
            request.DurationMinutes,
            request.Description);

        await _timeEntries.AddAsync(entry, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<TimeEntryResult>.Success(TimeEntryResult.From(entry));
    }
}
