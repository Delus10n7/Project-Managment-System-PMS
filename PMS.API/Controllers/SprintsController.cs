using MediatR;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using PMS.API.Extensions;
using PMS.Application.Features.Sprints.Common;
using PMS.Application.Features.Sprints.CompleteSprint;
using PMS.Application.Features.Sprints.CreateSprint;
using PMS.Application.Features.Sprints.GetSprintById;
using PMS.Application.Features.Sprints.GetSprintsByProject;
using PMS.Application.Features.Sprints.StartSprint;
using PMS.Application.Features.Sprints.UpdateSprint;

using Swashbuckle.AspNetCore.Annotations;

namespace PMS.API.Controllers;

/// <summary>
/// Управление спринтами проектов.
/// Создание/изменение/lifecycle — Manager/Administrator; чтение — любой аутентифицированный.
/// </summary>
[ApiController]
[Route("api")]
[Tags("Sprints")]
[Authorize]
public sealed class SprintsController : ControllerBase
{
    private readonly IMediator _mediator;

    /// <summary>Создаёт контроллер.</summary>
    /// <param name="mediator">MediatR.</param>
    public SprintsController(IMediator mediator)
    {
        ArgumentNullException.ThrowIfNull(mediator);
        _mediator = mediator;
    }

    /// <summary>Возвращает список спринтов проекта.</summary>
    /// <param name="projectId">Идентификатор проекта.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpGet("projects/{projectId:guid}/sprints")]
    [SwaggerOperation(OperationId = "Sprints_GetByProject")]
    [ProducesResponseType(typeof(IReadOnlyList<SprintResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByProject(
        Guid projectId, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetSprintsByProjectQuery(projectId), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Возвращает спринт по идентификатору.</summary>
    /// <param name="id">Идентификатор спринта.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpGet("sprints/{id:guid}")]
    [SwaggerOperation(OperationId = "Sprints_GetById")]
    [ProducesResponseType(typeof(SprintResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetSprintByIdQuery(id), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Создаёт спринт в проекте.</summary>
    /// <param name="projectId">Идентификатор проекта.</param>
    /// <param name="command">Параметры спринта.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpPost("projects/{projectId:guid}/sprints")]
    [SwaggerOperation(OperationId = "Sprints_Create")]
    [Authorize(Roles = "Administrator,ProjectManager")]
    [ProducesResponseType(typeof(SprintResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Create(
        Guid projectId,
        [FromBody] CreateSprintCommand command,
        CancellationToken cancellationToken)
    {
        var effective = command with { ProjectId = projectId };
        var result = await _mediator.Send(effective, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Изменяет параметры спринта.</summary>
    /// <param name="id">Идентификатор спринта.</param>
    /// <param name="command">Команда изменения.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpPut("sprints/{id:guid}")]
    [SwaggerOperation(OperationId = "Sprints_Update")]
    [Authorize(Roles = "Administrator,ProjectManager")]
    [ProducesResponseType(typeof(SprintResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateSprintCommand command,
        CancellationToken cancellationToken)
    {
        var effective = command with { SprintId = id };
        var result = await _mediator.Send(effective, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Запускает спринт (Planned → Active).</summary>
    /// <param name="id">Идентификатор спринта.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpPost("sprints/{id:guid}/start")]
    [SwaggerOperation(OperationId = "Sprints_Start")]
    [Authorize(Roles = "Administrator,ProjectManager")]
    [ProducesResponseType(typeof(SprintResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Start(Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new StartSprintCommand(id), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Завершает спринт (Active → Completed).</summary>
    /// <param name="id">Идентификатор спринта.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpPost("sprints/{id:guid}/complete")]
    [SwaggerOperation(OperationId = "Sprints_Complete")]
    [Authorize(Roles = "Administrator,ProjectManager")]
    [ProducesResponseType(typeof(SprintResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Complete(Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new CompleteSprintCommand(id), cancellationToken);
        return result.ToActionResult();
    }
}
