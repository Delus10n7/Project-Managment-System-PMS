using System.Text.Json;

using MediatR;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Abstractions.Services;
using PMS.Application.Common;
using PMS.Application.Features.Timesheets.Common;
using PMS.Domain.Entities;
using PMS.Domain.Enums;

namespace PMS.Application.Features.Timesheets.CorrectTimesheetEntry;

/// <summary>
/// Обработчик команды корректировки продолжительности записи табеля.
/// Пишет событие аудита <see cref="AuditAction.TimeEntryCorrected"/>
/// со старыми и новыми значениями.
/// </summary>
internal sealed class CorrectTimesheetEntryCommandHandler
    : IRequestHandler<CorrectTimesheetEntryCommand, Result<TimesheetResult>>
{
    private readonly ITimesheetRepository _timesheets;
    private readonly ICurrentUserService _currentUser;
    private readonly IAuditService _audit;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>Создаёт обработчик.</summary>
    public CorrectTimesheetEntryCommandHandler(
        ITimesheetRepository timesheets,
        ICurrentUserService currentUser,
        IAuditService audit,
        IUnitOfWork unitOfWork)
    {
        _timesheets = timesheets;
        _currentUser = currentUser;
        _audit = audit;
        _unitOfWork = unitOfWork;
    }

    /// <inheritdoc />
    public async Task<Result<TimesheetResult>> Handle(
        CorrectTimesheetEntryCommand request, CancellationToken cancellationToken)
    {
        if (!_currentUser.IsAuthenticated || _currentUser.UserId == Guid.Empty)
            return Result<TimesheetResult>.Fail(
                Errors.Unauthorized("Пользователь не аутентифицирован."));

        var timesheet = await _timesheets.GetByIdWithEntriesAsync(
            request.TimesheetId, cancellationToken);
        if (timesheet is null)
            return Result<TimesheetResult>.Fail(Errors.NotFound("Табель не найден."));

        // Доменный метод допускает корректировку только в статусе Submitted —
        // проверяем заранее, чтобы вернуть 409 с понятным сообщением.
        if (timesheet.Status != TimesheetStatus.Submitted)
            return Result<TimesheetResult>.Fail(
                Errors.Conflict("Корректировать записи можно только в отправленном табеле."));

        var entry = timesheet.Entries.FirstOrDefault(e => e.Id == request.EntryId);
        if (entry is null)
            return Result<TimesheetResult>.Fail(
                Errors.NotFound("Элемент табеля не найден."));

        var oldDurationMinutes = entry.DurationMinutes;

        try
        {
            timesheet.CorrectEntry(entry, request.NewDurationMinutes);
        }
        catch (InvalidOperationException ex)
        {
            return Result<TimesheetResult>.Fail(Errors.Conflict(ex.Message));
        }

        await _audit.LogAsync(
            nameof(TimesheetEntry),
            entry.Id,
            AuditAction.TimeEntryCorrected,
            $"Корректировка продолжительности записи в табеле {timesheet.Id}: {oldDurationMinutes} → {request.NewDurationMinutes} мин.",
            oldValues: JsonSerializer.Serialize(new { DurationMinutes = oldDurationMinutes }),
            newValues: JsonSerializer.Serialize(new { DurationMinutes = request.NewDurationMinutes }),
            cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<TimesheetResult>.Success(TimesheetResult.From(timesheet));
    }
}
