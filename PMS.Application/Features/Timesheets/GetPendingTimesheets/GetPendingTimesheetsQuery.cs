using MediatR;

using PMS.Application.Common;
using PMS.Application.Features.Timesheets.Common;

namespace PMS.Application.Features.Timesheets.GetPendingTimesheets;

/// <summary>
/// Запрос списка табелей, отправленных на утверждение
/// (для руководителя/администратора).
/// </summary>
public sealed record GetPendingTimesheetsQuery()
    : IRequest<Result<IReadOnlyList<TimesheetResult>>>;
