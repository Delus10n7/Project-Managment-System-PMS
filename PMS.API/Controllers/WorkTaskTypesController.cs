using MediatR;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using PMS.API.Extensions;
using PMS.Application.Features.WorkTaskTypes.Common;
using PMS.Application.Features.WorkTaskTypes.CreateWorkTaskType;
using PMS.Application.Features.WorkTaskTypes.GetWorkTaskTypes;
using PMS.Application.Features.WorkTaskTypes.SetWorkTaskTypeActive;
using PMS.Application.Features.WorkTaskTypes.UpdateWorkTaskType;

using Swashbuckle.AspNetCore.Annotations;

namespace PMS.API.Controllers;

/// <summary>
/// Справочник типов рабочих задач.
/// Чтение — Manager/Administrator; изменение — только Administrator.
/// </summary>
[ApiController]
[Route("api/work-task-types")]
[Tags("WorkTaskTypes")]
[Authorize]
public sealed class WorkTaskTypesController : ControllerBase
{
    private readonly IMediator _mediator;

    /// <summary>Создаёт контроллер.</summary>
    /// <param name="mediator">MediatR.</param>
    public WorkTaskTypesController(IMediator mediator)
    {
        ArgumentNullException.ThrowIfNull(mediator);
        _mediator = mediator;
    }

    /// <summary>Возвращает список типов задач.</summary>
    /// <param name="includeInactive">Включать неактивные.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpGet]
    [SwaggerOperation(OperationId = "WorkTaskTypes_Get")]
    [Authorize(Roles = "Administrator,ProjectManager")]
    [ProducesResponseType(typeof(IReadOnlyList<WorkTaskTypeResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Get(
        [FromQuery] bool includeInactive = false,
        CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(
            new GetWorkTaskTypesQuery(includeInactive), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Создаёт тип задачи.</summary>
    /// <param name="command">Команда создания.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpPost]
    [SwaggerOperation(OperationId = "WorkTaskTypes_Create")]
    [Authorize(Roles = "Administrator")]
    [ProducesResponseType(typeof(WorkTaskTypeResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Create(
        [FromBody] CreateWorkTaskTypeCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Изменяет тип задачи.</summary>
    /// <param name="id">Идентификатор типа.</param>
    /// <param name="command">Команда изменения.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpPut("{id:guid}")]
    [SwaggerOperation(OperationId = "WorkTaskTypes_Update")]
    [Authorize(Roles = "Administrator")]
    [ProducesResponseType(typeof(WorkTaskTypeResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateWorkTaskTypeCommand command,
        CancellationToken cancellationToken)
    {
        var effective = command with { WorkTaskTypeId = id };
        var result = await _mediator.Send(effective, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Меняет признак активности типа задачи.</summary>
    /// <param name="id">Идентификатор типа.</param>
    /// <param name="command">Команда смены активности.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpPatch("{id:guid}/active")]
    [SwaggerOperation(OperationId = "WorkTaskTypes_SetActive")]
    [Authorize(Roles = "Administrator")]
    [ProducesResponseType(typeof(WorkTaskTypeResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SetActive(
        Guid id,
        [FromBody] SetWorkTaskTypeActiveCommand command,
        CancellationToken cancellationToken)
    {
        var effective = command with { WorkTaskTypeId = id };
        var result = await _mediator.Send(effective, cancellationToken);
        return result.ToActionResult();
    }
}
