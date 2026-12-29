using MediatR;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Abstractions.Services;
using PMS.Application.Common;
using PMS.Application.Features.Timesheets.Common;

namespace PMS.Application.Features.Timesheets.RemoveTimesheetEntry;

/// <summary>Обработчик команды удаления элемента из табеля.</summary>
internal sealed class RemoveTimesheetEntryCommandHandler
    : IRequestHandler<RemoveTimesheetEntryCommand, Result<TimesheetResult>>
{
    private readonly ITimesheetRepository _timesheets;
    private readonly ICurrentUserService _currentUser;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>Создаёт обработчик.</summary>
    public RemoveTimesheetEntryCommandHandler(
        ITimesheetRepository timesheets,
        ICurrentUserService currentUser,
        IUnitOfWork unitOfWork)
    {
        _timesheets = timesheets;
        _currentUser = currentUser;
        _unitOfWork = unitOfWork;
    }

    /// <inheritdoc />
    public async Task<Result<TimesheetResult>> Handle(
        RemoveTimesheetEntryCommand request, CancellationToken cancellationToken)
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

        var entry = timesheet.Entries.FirstOrDefault(e => e.Id == request.EntryId);
        if (entry is null)
            return Result<TimesheetResult>.Fail(
                Errors.NotFound("Элемент табеля не найден."));

        try
        {
            timesheet.RemoveEntry(entry);
        }
        catch (InvalidOperationException ex)
        {
            return Result<TimesheetResult>.Fail(Errors.Conflict(ex.Message));
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<TimesheetResult>.Success(TimesheetResult.From(timesheet));
    }
}
