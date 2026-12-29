using MediatR;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using PMS.API.Extensions;
using PMS.Application.Features.TimeEntries.CreateManualTimeEntry;
using PMS.Application.Features.TimeEntries.GetActiveTimer;
using PMS.Application.Features.TimeEntries.GetMyTimeEntries;
using PMS.Application.Features.TimeEntries.StartTimer;
using PMS.Application.Features.TimeEntries.StopTimer;
using PMS.Application.Features.TimeEntries.UpdateManualTimeEntry;

namespace PMS.API.Controllers;

/// <summary>
/// Учёт рабочего времени: активный таймер, ручной ввод и чтение записей.
/// Все эндпоинты требуют аутентификации.
/// </summary>
[ApiController]
[Route("api/time-entries")]
[Authorize]
public sealed class TimeEntriesController : ControllerBase
{
    private readonly IMediator _mediator;

    /// <summary>Создаёт контроллер.</summary>
    /// <param name="mediator">MediatR.</param>
    public TimeEntriesController(IMediator mediator)
    {
        ArgumentNullException.ThrowIfNull(mediator);
        _mediator = mediator;
    }

    /// <summary>Возвращает активный таймер текущего пользователя.</summary>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpGet("active")]
    [ProducesResponseType(typeof(TimeEntryResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetActive(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetActiveTimerQuery(), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Запускает таймер на задаче.</summary>
    /// <param name="command">Команда запуска.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpPost("start")]
    [ProducesResponseType(typeof(TimeEntryResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Start(
        [FromBody] StartTimerCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Останавливает таймер.</summary>
    /// <param name="id">Идентификатор записи времени.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpPost("{id:guid}/stop")]
    [ProducesResponseType(typeof(TimeEntryResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Stop(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new StopTimerCommand(id), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Создаёт ручную запись времени.</summary>
    /// <param name="command">Команда ручного ввода.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpPost("manual")]
    [ProducesResponseType(typeof(TimeEntryResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateManual(
        [FromBody] CreateManualTimeEntryCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Изменяет ручную запись времени.</summary>
    /// <param name="id">Идентификатор записи времени.</param>
    /// <param name="command">Команда изменения.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpPatch("{id:guid}/manual")]
    [ProducesResponseType(typeof(TimeEntryResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> UpdateManual(
        Guid id,
        [FromBody] UpdateManualTimeEntryCommand command,
        CancellationToken cancellationToken)
    {
        var effectiveCommand = command with { TimeEntryId = id };
        var result = await _mediator.Send(effectiveCommand, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Возвращает записи времени текущего пользователя за период.</summary>
    /// <param name="from">Начало периода (включительно).</param>
    /// <param name="to">Окончание периода (включительно).</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpGet("my")]
    [ProducesResponseType(typeof(IReadOnlyList<TimeEntryResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetMy(
        [FromQuery] DateOnly from,
        [FromQuery] DateOnly to,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetMyTimeEntriesQuery(from, to), cancellationToken);
        return result.ToActionResult();
    }
}
