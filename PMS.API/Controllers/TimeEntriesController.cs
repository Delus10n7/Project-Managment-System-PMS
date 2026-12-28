using MediatR;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using PMS.API.Extensions;
using PMS.Application.Features.TimeEntries.GetActiveTimer;
using PMS.Application.Features.TimeEntries.StartTimer;
using PMS.Application.Features.TimeEntries.StopTimer;

namespace PMS.API.Controllers;

/// <summary>
/// Учёт рабочего времени: активный таймер, запуск и остановка.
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

    /// <summary>
    /// Возвращает активный таймер текущего пользователя.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>
    /// 200 OK с телом <see cref="TimeEntryResult"/> или <c>null</c>, если активного таймера нет;
    /// 401 Unauthorized без валидного JWT.
    /// </returns>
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
    /// <param name="id">Идентификатор записи времени (в маршруте).</param>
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
        // ID из маршрута — конструируем команду явно, чтобы клиент не мог
        // подставить произвольный id в теле запроса.
        var result = await _mediator.Send(new StopTimerCommand(id), cancellationToken);
        return result.ToActionResult();
    }
}
