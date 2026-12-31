using MediatR;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using PMS.API.Extensions;
using PMS.Application.Features.WorkTaskDependencies.AddDependency;
using PMS.Application.Features.WorkTaskDependencies.Common;
using PMS.Application.Features.WorkTaskDependencies.GetDependencies;

namespace PMS.API.Controllers;

/// <summary>
/// Зависимости между рабочими задачами.
/// Создание — Manager/Administrator; чтение — любой аутентифицированный.
/// </summary>
[ApiController]
[Route("api/tasks/{workTaskId:guid}/dependencies")]
[Authorize]
public sealed class WorkTaskDependenciesController : ControllerBase
{
    private readonly IMediator _mediator;

    /// <summary>Создаёт контроллер.</summary>
    /// <param name="mediator">MediatR.</param>
    public WorkTaskDependenciesController(IMediator mediator)
    {
        ArgumentNullException.ThrowIfNull(mediator);
        _mediator = mediator;
    }

    /// <summary>Возвращает зависимости и зависимые задачи.</summary>
    /// <param name="workTaskId">Идентификатор задачи.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpGet]
    [ProducesResponseType(typeof(WorkTaskDependenciesResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get(
        Guid workTaskId, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetWorkTaskDependenciesQuery(workTaskId), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Добавляет зависимость: текущая задача зависит от указанной.</summary>
    /// <param name="workTaskId">Идентификатор задачи.</param>
    /// <param name="command">Команда добавления.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpPost]
    [Authorize(Roles = "Administrator,ProjectManager")]
    [ProducesResponseType(typeof(WorkTaskDependencyResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Add(
        Guid workTaskId,
        [FromBody] AddWorkTaskDependencyCommand command,
        CancellationToken cancellationToken)
    {
        var effective = command with { WorkTaskId = workTaskId };
        var result = await _mediator.Send(effective, cancellationToken);
        return result.ToActionResult();
    }
}
