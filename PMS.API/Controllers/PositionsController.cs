using MediatR;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using PMS.API.Extensions;
using PMS.Application.Features.Positions.Common;
using PMS.Application.Features.Positions.CreatePosition;
using PMS.Application.Features.Positions.GetPositions;
using PMS.Application.Features.Positions.SetPositionActive;
using PMS.Application.Features.Positions.UpdatePosition;

using Swashbuckle.AspNetCore.Annotations;

namespace PMS.API.Controllers;

/// <summary>
/// Справочник должностей.
/// Чтение — Manager/Administrator; изменение — только Administrator.
/// </summary>
[ApiController]
[Route("api/positions")]
[Tags("Positions")]
[Authorize]
public sealed class PositionsController : ControllerBase
{
    private readonly IMediator _mediator;

    /// <summary>Создаёт контроллер.</summary>
    /// <param name="mediator">MediatR.</param>
    public PositionsController(IMediator mediator)
    {
        ArgumentNullException.ThrowIfNull(mediator);
        _mediator = mediator;
    }

    /// <summary>Возвращает список должностей.</summary>
    /// <param name="includeInactive">Включать неактивные.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpGet]
    [SwaggerOperation(OperationId = "Positions_Get")]
    [Authorize(Roles = "Administrator,ProjectManager")]
    [ProducesResponseType(typeof(IReadOnlyList<PositionResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Get(
        [FromQuery] bool includeInactive = false,
        CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(
            new GetPositionsQuery(includeInactive), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Создаёт должность.</summary>
    /// <param name="command">Команда создания.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpPost]
    [SwaggerOperation(OperationId = "Positions_Create")]
    [Authorize(Roles = "Administrator")]
    [ProducesResponseType(typeof(PositionResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Create(
        [FromBody] CreatePositionCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Изменяет должность.</summary>
    /// <param name="id">Идентификатор должности.</param>
    /// <param name="command">Команда изменения.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpPut("{id:guid}")]
    [SwaggerOperation(OperationId = "Positions_Update")]
    [Authorize(Roles = "Administrator")]
    [ProducesResponseType(typeof(PositionResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdatePositionCommand command,
        CancellationToken cancellationToken)
    {
        var effective = command with { PositionId = id };
        var result = await _mediator.Send(effective, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Меняет признак активности должности.</summary>
    /// <param name="id">Идентификатор должности.</param>
    /// <param name="command">Команда смены активности.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpPatch("{id:guid}/active")]
    [SwaggerOperation(OperationId = "Positions_SetActive")]
    [Authorize(Roles = "Administrator")]
    [ProducesResponseType(typeof(PositionResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SetActive(
        Guid id,
        [FromBody] SetPositionActiveCommand command,
        CancellationToken cancellationToken)
    {
        var effective = command with { PositionId = id };
        var result = await _mediator.Send(effective, cancellationToken);
        return result.ToActionResult();
    }
}
