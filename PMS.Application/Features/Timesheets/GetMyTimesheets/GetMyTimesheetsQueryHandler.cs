using MediatR;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Abstractions.Services;
using PMS.Application.Common;
using PMS.Application.Features.Timesheets.Common;

namespace PMS.Application.Features.Timesheets.GetMyTimesheets;

/// <summary>Обработчик запроса списка табелей текущего пользователя.</summary>
internal sealed class GetMyTimesheetsQueryHandler
    : IRequestHandler<GetMyTimesheetsQuery, Result<IReadOnlyList<TimesheetResult>>>
{
    private readonly ITimesheetRepository _timesheets;
    private readonly ICurrentUserService _currentUser;

    /// <summary>Создаёт обработчик.</summary>
    public GetMyTimesheetsQueryHandler(
        ITimesheetRepository timesheets,
        ICurrentUserService currentUser)
    {
        _timesheets = timesheets;
        _currentUser = currentUser;
    }

    /// <inheritdoc />
    public async Task<Result<IReadOnlyList<TimesheetResult>>> Handle(
        GetMyTimesheetsQuery request, CancellationToken cancellationToken)
    {
        if (!_currentUser.IsAuthenticated || _currentUser.UserId == Guid.Empty)
            return Result<IReadOnlyList<TimesheetResult>>.Fail(
                Errors.Unauthorized("Пользователь не аутентифицирован."));

        var timesheets = await _timesheets.GetByUserAsync(_currentUser.UserId, cancellationToken);
        var result = timesheets.Select(TimesheetResult.From).ToList();
        return Result<IReadOnlyList<TimesheetResult>>.Success(result);
    }
}
