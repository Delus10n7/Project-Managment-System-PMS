using MediatR;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Abstractions.Services;
using PMS.Application.Common;
using PMS.Application.Features.Timesheets.Common;
using PMS.Domain.Entities;
using PMS.Domain.Enums;

namespace PMS.Application.Features.Timesheets.RejectTimesheet;

/// <summary>Обработчик команды отклонения табеля.</summary>
internal sealed class RejectTimesheetCommandHandler
    : IRequestHandler<RejectTimesheetCommand, Result<TimesheetResult>>
{
    private readonly ITimesheetRepository _timesheets;
    private readonly ICurrentUserService _currentUser;
    private readonly IAuditService _audit;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>Создаёт обработчик.</summary>
    public RejectTimesheetCommandHandler(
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
        RejectTimesheetCommand request, CancellationToken cancellationToken)
    {
        if (!_currentUser.IsAuthenticated || _currentUser.UserId == Guid.Empty)
            return Result<TimesheetResult>.Fail(
                Errors.Unauthorized("Пользователь не аутентифицирован."));

        var timesheet = await _timesheets.GetByIdWithEntriesAsync(
            request.TimesheetId, cancellationToken);
        if (timesheet is null)
            return Result<TimesheetResult>.Fail(Errors.NotFound("Табель не найден."));

        try
        {
            timesheet.Reject(request.Reason);
        }
        catch (InvalidOperationException ex)
        {
            return Result<TimesheetResult>.Fail(Errors.Conflict(ex.Message));
        }

        await _audit.LogAsync(
            nameof(Timesheet),
            timesheet.Id,
            AuditAction.Rejected,
            $"Табель пользователя {timesheet.UserId} за {timesheet.WeekStart:yyyy-MM-dd}–{timesheet.WeekEnd:yyyy-MM-dd} отклонён: {request.Reason}",
            oldValues: null,
            newValues: null,
            cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<TimesheetResult>.Success(TimesheetResult.From(timesheet));
    }
}
