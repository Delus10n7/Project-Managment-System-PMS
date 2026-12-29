using MediatR;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Abstractions.Services;
using PMS.Application.Common;
using PMS.Application.Features.Timesheets.Common;

namespace PMS.Application.Features.Timesheets.AddTimesheetEntry;

/// <summary>
/// Обработчик команды добавления записи времени в табель.
/// </summary>
internal sealed class AddTimesheetEntryCommandHandler
    : IRequestHandler<AddTimesheetEntryCommand, Result<TimesheetResult>>
{
    private readonly ITimesheetRepository _timesheets;
    private readonly ITimeEntryRepository _timeEntries;
    private readonly IUserRepository _users;
    private readonly ICurrentUserService _currentUser;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>Создаёт обработчик.</summary>
    public AddTimesheetEntryCommandHandler(
        ITimesheetRepository timesheets,
        ITimeEntryRepository timeEntries,
        IUserRepository users,
        ICurrentUserService currentUser,
        IUnitOfWork unitOfWork)
    {
        _timesheets = timesheets;
        _timeEntries = timeEntries;
        _users = users;
        _currentUser = currentUser;
        _unitOfWork = unitOfWork;
    }

    /// <inheritdoc />
    public async Task<Result<TimesheetResult>> Handle(
        AddTimesheetEntryCommand request, CancellationToken cancellationToken)
    {
        if (!_currentUser.IsAuthenticated || _currentUser.UserId == Guid.Empty)
            return Result<TimesheetResult>.Fail(
                Errors.Unauthorized("Пользователь не аутентифицирован."));

        var timesheet = await _timesheets.GetByIdWithEntriesAsync(
            request.TimesheetId, cancellationToken);
        if (timesheet is null)
            return Result<TimesheetResult>.Fail(Errors.NotFound("Табель не найден."));

        if (timesheet.UserId != _currentUser.UserId)
            return Result<TimesheetResult>.Fail(
                Errors.Forbidden("Нельзя изменять чужой табель."));

        var timeEntry = await _timeEntries.GetByIdWithWorkTaskAsync(
            request.TimeEntryId, cancellationToken);
        if (timeEntry is null)
            return Result<TimesheetResult>.Fail(Errors.NotFound("Запись времени не найдена."));

        if (timeEntry.IsRunning)
            return Result<TimesheetResult>.Fail(
                Errors.Conflict("Нельзя добавить в табель активный таймер — сначала остановите его."));

        // Ставка берётся из профиля владельца табеля и фиксируется снимком.
        var user = await _users.GetByIdAsync(_currentUser.UserId, cancellationToken);
        if (user is null)
            return Result<TimesheetResult>.Fail(
                Errors.Unauthorized("Пользователь не найден."));

        try
        {
            timesheet.AddEntry(timeEntry, user.HourlyRate);
        }
        catch (InvalidOperationException ex)
        {
            // Доменные проверки (чужая запись, вне периода, дубль, недопустимый статус).
            return Result<TimesheetResult>.Fail(Errors.Conflict(ex.Message));
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<TimesheetResult>.Success(TimesheetResult.From(timesheet));
    }
}
