using MediatR;

using PMS.Application.Common;
using PMS.Application.Features.TimeEntries.StartTimer;

namespace PMS.Application.Features.TimeEntries.StopTimer;

/// <summary>
/// Команда остановки таймера учёта времени.
/// </summary>
/// <param name="TimeEntryId">Идентификатор записи времени.</param>
public sealed record StopTimerCommand(Guid TimeEntryId)
    : IRequest<Result<TimeEntryResult>>;
