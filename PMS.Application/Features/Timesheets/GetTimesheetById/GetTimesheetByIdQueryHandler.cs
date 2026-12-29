using MediatR;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Abstractions.Services;
using PMS.Application.Common;
using PMS.Application.Features.Timesheets.Common;
using PMS.Domain.Enums;

namespace PMS.Application.Features.Timesheets.GetTimesheetById;

/// <summary>Обработчик запроса табеля по идентификатору.</summary>
internal sealed class GetTimesheetByIdQueryHandler
    : IRequestHandler<GetTimesheetByIdQuery, Result<TimesheetResult>>
{
    private readonly ITimesheetRepository _timesheets;
    private readonly ICurrentUserService _currentUser;

    /// <summary>Создаёт обработчик.</summary>
    public GetTimesheetByIdQueryHandler(
        ITimesheetRepository timesheets,
        ICurrentUserService currentUser)
    {
        _timesheets = timesheets;
        _currentUser = currentUser;
    }

    /// <inheritdoc />
    public async Task<Result<TimesheetResult>> Handle(
        GetTimesheetByIdQuery request, CancellationToken cancellationToken)
    {
        if (!_currentUser.IsAuthenticated || _currentUser.UserId == Guid.Empty)
            return Result<TimesheetResult>.Fail(
                Errors.Unauthorized("Пользователь не аутентифицирован."));

        var timesheet = await _timesheets.GetByIdWithEntriesAsync(
            request.TimesheetId, cancellationToken);
        if (timesheet is null)
            return Result<TimesheetResult>.Fail(Errors.NotFound("Табель не найден."));

        var isPrivileged = _currentUser.Role is UserRole.Administrator or UserRole.ProjectManager;
        if (!isPrivileged && timesheet.UserId != _currentUser.UserId)
            return Result<TimesheetResult>.Fail(
                Errors.Forbidden("Недостаточно прав для просмотра табеля."));

        return Result<TimesheetResult>.Success(TimesheetResult.From(timesheet));
    }
}
