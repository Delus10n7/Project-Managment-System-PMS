using MediatR;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Abstractions.Services;
using PMS.Application.Common;
using PMS.Application.Features.Timesheets.Common;

namespace PMS.Application.Features.Timesheets.ReopenTimesheet;

/// <summary>Обработчик команды возврата табеля в черновик.</summary>
internal sealed class ReopenTimesheetCommandHandler
    : IRequestHandler<ReopenTimesheetCommand, Result<TimesheetResult>>
{
    private readonly ITimesheetRepository _timesheets;
    private readonly ICurrentUserService _currentUser;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>Создаёт обработчик.</summary>
    public ReopenTimesheetCommandHandler(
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
        ReopenTimesheetCommand request, CancellationToken cancellationToken)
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
            timesheet.Reopen();
        }
        catch (InvalidOperationException ex)
        {
            return Result<TimesheetResult>.Fail(Errors.Conflict(ex.Message));
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<TimesheetResult>.Success(TimesheetResult.From(timesheet));
    }
}
