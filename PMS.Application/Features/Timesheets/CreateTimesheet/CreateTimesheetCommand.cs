using MediatR;

using PMS.Application.Common;
using PMS.Application.Features.Timesheets.Common;

namespace PMS.Application.Features.Timesheets.CreateTimesheet;

/// <summary>
/// Команда создания табеля за отчётный период.
/// Период — не более 7 дней (неделя). Владелец — текущий пользователь.
/// </summary>
/// <param name="WeekStart">Начало периода.</param>
/// <param name="WeekEnd">Окончание периода.</param>
public sealed record CreateTimesheetCommand(DateOnly WeekStart, DateOnly WeekEnd)
    : IRequest<Result<TimesheetResult>>;
