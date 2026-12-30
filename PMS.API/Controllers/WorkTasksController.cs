using MediatR;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using PMS.API.Extensions;
using PMS.Application.Features.WorkTasks.AssignWorkTask;
using PMS.Application.Features.WorkTasks.ChangeWorkTaskStatus;
using PMS.Application.Features.WorkTasks.Common;
using PMS.Application.Features.WorkTasks.CreateWorkTask;
using PMS.Application.Features.WorkTasks.DeleteWorkTask;
using PMS.Application.Features.WorkTasks.GetMyTasks;
using PMS.Application.Features.WorkTasks.GetWorkTaskById;
using PMS.Application.Features.WorkTasks.SetPlannedDates;
using PMS.Application.Features.WorkTasks.UpdateWorkTask;

namespace PMS.API.Controllers;

/// <summary>
/// Управление рабочими задачами.
/// </summary>
[ApiController]
[Route("api/tasks")]
[Authorize]
public sealed class WorkTasksController : ControllerBase
{
    private readonly IMediator _mediator;

    /// <summary>Создаёт контроллер.</summary>
    /// <param name="mediator">MediatR.</param>
    public WorkTasksController(IMediator mediator)
    {
        ArgumentNullException.ThrowIfNull(mediator);
        _mediator = mediator;
    }

    /// <summary>Создаёт рабочую задачу в проекте.</summary>
    [HttpPost]
    [Authorize(Roles = "Administrator,ProjectManager")]
    [ProducesResponseType(typeof(WorkTaskResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Create(
        [FromBody] CreateWorkTaskCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Возвращает задачу по идентификатору.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(WorkTaskResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(
        Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetWorkTaskByIdQuery(id), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Возвращает задачи, назначенные текущему пользователю.</summary>
    [HttpGet("my")]
    [ProducesResponseType(typeof(IReadOnlyList<WorkTaskResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetMy(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetMyTasksQuery(), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Изменяет параметры задачи (заголовок, описание, дедлайн, оценка, приоритет).</summary>
    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Administrator,ProjectManager")]
    [ProducesResponseType(typeof(WorkTaskResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateWorkTaskCommand command,
        CancellationToken cancellationToken)
    {
        var effective = command with { WorkTaskId = id };
        var result = await _mediator.Send(effective, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Удаляет задачу (при отсутствии связанных данных).</summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Administrator,ProjectManager")]
    [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(
        Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new DeleteWorkTaskCommand(id), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Устанавливает плановые даты задачи (для диаграммы Ганта).</summary>
    [HttpPatch("{id:guid}/planned-dates")]
    [Authorize(Roles = "Administrator,ProjectManager")]
    [ProducesResponseType(typeof(WorkTaskResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SetPlannedDates(
        Guid id,
        [FromBody] SetPlannedDatesCommand command,
        CancellationToken cancellationToken)
    {
        var effective = command with { WorkTaskId = id };
        var result = await _mediator.Send(effective, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Изменяет статус задачи.</summary>
    [HttpPatch("{id:guid}/status")]
    [ProducesResponseType(typeof(WorkTaskResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ChangeStatus(
        Guid id,
        [FromBody] ChangeWorkTaskStatusCommand command,
        CancellationToken cancellationToken)
    {
        var effective = command with { WorkTaskId = id };
        var result = await _mediator.Send(effective, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Назначает или снимает исполнителя задачи.</summary>
    [HttpPatch("{id:guid}/assignee")]
    [Authorize(Roles = "Administrator,ProjectManager")]
    [ProducesResponseType(typeof(WorkTaskResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Assign(
        Guid id,
        [FromBody] AssignWorkTaskCommand command,
        CancellationToken cancellationToken)
    {
        var effective = command with { WorkTaskId = id };
        var result = await _mediator.Send(effective, cancellationToken);
        return result.ToActionResult();
    }
}
