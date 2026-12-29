using MediatR;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Abstractions.Services;
using PMS.Application.Common;
using PMS.Application.Features.Timesheets.Common;
using PMS.Domain.Entities;

namespace PMS.Application.Features.Timesheets.CreateTimesheet;

/// <summary>
/// Обработчик команды создания табеля.
/// Проверяет, что за этот период табель у пользователя ещё не заведён
/// (уникальность <c>(UserId, WeekStart, WeekEnd)</c>).
/// </summary>
internal sealed class CreateTimesheetCommandHandler
    : IRequestHandler<CreateTimesheetCommand, Result<TimesheetResult>>
{
    private readonly ITimesheetRepository _timesheets;
    private readonly ICurrentUserService _currentUser;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>Создаёт обработчик.</summary>
    public CreateTimesheetCommandHandler(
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
        CreateTimesheetCommand request, CancellationToken cancellationToken)
    {
        if (!_currentUser.IsAuthenticated || _currentUser.UserId == Guid.Empty)
            return Result<TimesheetResult>.Fail(
                Errors.Unauthorized("Пользователь не аутентифицирован."));

        var existing = await _timesheets.GetByUserAndPeriodAsync(
            _currentUser.UserId, request.WeekStart, request.WeekEnd, cancellationToken);
        if (existing is not null)
            return Result<TimesheetResult>.Fail(
                Errors.Conflict("Табель за этот период уже существует."));

        var timesheet = new Timesheet(_currentUser.UserId, request.WeekStart, request.WeekEnd);

        await _timesheets.AddAsync(timesheet, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<TimesheetResult>.Success(TimesheetResult.From(timesheet));
    }
}
