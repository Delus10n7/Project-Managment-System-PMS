using MediatR;

using PMS.Application.Common;
using PMS.Application.Features.Timesheets.Common;

namespace PMS.Application.Features.Timesheets.GetTimesheetById;

/// <summary>
/// Запрос табеля по идентификатору.
/// Сотрудник видит только свои табели; Manager/Administrator — любые.
/// </summary>
/// <param name="TimesheetId">Идентификатор табеля.</param>
public sealed record GetTimesheetByIdQuery(Guid TimesheetId)
    : IRequest<Result<TimesheetResult>>;
