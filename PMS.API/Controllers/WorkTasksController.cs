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

using Swashbuckle.AspNetCore.Annotations;

namespace PMS.API.Controllers;

/// <summary>
/// Управление рабочими задачами.
/// </summary>
[ApiController]
[Route("api/tasks")]
[Tags("Tasks")]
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
    /// <param name="command">Параметры задачи.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpPost]
    [SwaggerOperation(OperationId = "Tasks_Create")]
    [Authorize(Roles = "Administrator,ProjectManager")]
    [ProducesResponseType(typeof(WorkTaskResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Create(
        [FromBody] CreateWorkTaskCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Возвращает задачу по идентификатору.</summary>
    /// <param name="id">Идентификатор задачи.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpGet("{id:guid}")]
    [SwaggerOperation(OperationId = "Tasks_GetById")]
    [ProducesResponseType(typeof(WorkTaskResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(
        Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetWorkTaskByIdQuery(id), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Возвращает задачи, назначенные текущему пользователю.</summary>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpGet("my")]
    [SwaggerOperation(OperationId = "Tasks_GetMy")]
    [ProducesResponseType(typeof(IReadOnlyList<WorkTaskResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetMy(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetMyTasksQuery(), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Изменяет параметры задачи (заголовок, описание, дедлайн, оценка, приоритет).</summary>
    /// <param name="id">Идентификатор задачи.</param>
    /// <param name="command">Команда изменения.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpPut("{id:guid}")]
    [SwaggerOperation(OperationId = "Tasks_Update")]
    [Authorize(Roles = "Administrator,ProjectManager")]
    [ProducesResponseType(typeof(WorkTaskResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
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
    /// <param name="id">Идентификатор задачи.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpDelete("{id:guid}")]
    [SwaggerOperation(OperationId = "Tasks_Delete")]
    [Authorize(Roles = "Administrator,ProjectManager")]
    [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(
        Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new DeleteWorkTaskCommand(id), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Устанавливает плановые даты задачи (для диаграммы Ганта).</summary>
    /// <param name="id">Идентификатор задачи.</param>
    /// <param name="command">Команда установки плановых дат.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpPatch("{id:guid}/planned-dates")]
    [SwaggerOperation(OperationId = "Tasks_SetPlannedDates")]
    [Authorize(Roles = "Administrator,ProjectManager")]
    [ProducesResponseType(typeof(WorkTaskResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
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
    /// <param name="id">Идентификатор задачи.</param>
    /// <param name="command">Команда изменения статуса.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpPatch("{id:guid}/status")]
    [SwaggerOperation(OperationId = "Tasks_ChangeStatus")]
    [ProducesResponseType(typeof(WorkTaskResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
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
    /// <param name="id">Идентификатор задачи.</param>
    /// <param name="command">Команда назначения.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpPatch("{id:guid}/assignee")]
    [SwaggerOperation(OperationId = "Tasks_Assign")]
    [Authorize(Roles = "Administrator,ProjectManager")]
    [ProducesResponseType(typeof(WorkTaskResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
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
