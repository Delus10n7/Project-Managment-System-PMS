using MediatR;

using PMS.Application.Common;
using PMS.Application.Features.TimeEntries.StartTimer;

namespace PMS.Application.Features.TimeEntries.GetMyTimeEntries;

/// <summary>
/// Запрос записей времени текущего пользователя за период.
/// </summary>
/// <param name="From">Начало периода (включительно).</param>
/// <param name="To">Окончание периода (включительно).</param>
public sealed record GetMyTimeEntriesQuery(DateOnly From, DateOnly To)
    : IRequest<Result<IReadOnlyList<TimeEntryResult>>>;
