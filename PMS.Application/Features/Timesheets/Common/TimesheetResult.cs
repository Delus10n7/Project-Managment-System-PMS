using PMS.Domain.Entities;
using PMS.Domain.Enums;

namespace PMS.Application.Features.Timesheets.Common;

/// <summary>
/// Проекция табеля с составом записей.
/// </summary>
/// <param name="Id">Идентификатор табеля.</param>
/// <param name="UserId">Идентификатор владельца.</param>
/// <param name="WeekStart">Начало отчётного периода.</param>
/// <param name="WeekEnd">Окончание отчётного периода.</param>
/// <param name="Status">Текущее состояние.</param>
/// <param name="SubmittedAtUtc">Момент отправки на утверждение в UTC.</param>
/// <param name="ApprovedAtUtc">Момент утверждения в UTC.</param>
/// <param name="ApprovedById">Идентификатор утвердившего пользователя.</param>
/// <param name="RejectionReason">Причина отклонения.</param>
/// <param name="TotalMinutes">Суммарное время в минутах.</param>
/// <param name="TotalHours">Суммарное время в часах.</param>
/// <param name="TotalCost">Суммарная стоимость.</param>
/// <param name="Entries">Состав табеля.</param>
/// <param name="CreatedAtUtc">Момент создания в UTC.</param>
/// <param name="UpdatedAtUtc">Момент последнего изменения в UTC.</param>
public sealed record TimesheetResult(
    Guid Id,
    Guid UserId,
    DateOnly WeekStart,
    DateOnly WeekEnd,
    TimesheetStatus Status,
    DateTime? SubmittedAtUtc,
    DateTime? ApprovedAtUtc,
    Guid? ApprovedById,
    string? RejectionReason,
    int TotalMinutes,
    decimal TotalHours,
    decimal TotalCost,
    IReadOnlyList<TimesheetEntryResult> Entries,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc)
{
    /// <summary>Преобразует доменную сущность в проекцию.</summary>
    /// <param name="timesheet">Табель.</param>
    public static TimesheetResult From(Timesheet timesheet)
    {
        ArgumentNullException.ThrowIfNull(timesheet);
        return new TimesheetResult(
            timesheet.Id,
            timesheet.UserId,
            timesheet.WeekStart,
            timesheet.WeekEnd,
            timesheet.Status,
            timesheet.SubmittedAtUtc,
            timesheet.ApprovedAtUtc,
            timesheet.ApprovedById,
            timesheet.RejectionReason,
            timesheet.TotalMinutes,
            timesheet.TotalHours,
            timesheet.TotalCost,
            timesheet.Entries.Select(TimesheetEntryResult.From).ToList(),
            timesheet.CreatedAtUtc,
            timesheet.UpdatedAtUtc);
    }
}
