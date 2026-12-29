using MediatR;

using PMS.Application.Common;
using PMS.Application.Features.Timesheets.Common;

namespace PMS.Application.Features.Timesheets.GetMyTimesheets;

/// <summary>Запрос списка табелей текущего пользователя.</summary>
public sealed record GetMyTimesheetsQuery()
    : IRequest<Result<IReadOnlyList<TimesheetResult>>>;
