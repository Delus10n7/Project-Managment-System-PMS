using MediatR;

using PMS.Application.Common;
using PMS.Application.Features.TimeEntries.StartTimer;

namespace PMS.Application.Features.TimeEntries.GetActiveTimer;

/// <summary>
/// Запрос активного таймера текущего пользователя.
/// </summary>
public sealed record GetActiveTimerQuery()
    : IRequest<Result<TimeEntryResult?>>;
