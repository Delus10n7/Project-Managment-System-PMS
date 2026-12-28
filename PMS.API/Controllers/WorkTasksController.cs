using MediatR;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using PMS.API.Extensions;
using PMS.Application.Features.WorkTasks.AssignWorkTask;
using PMS.Application.Features.WorkTasks.ChangeWorkTaskStatus;
using PMS.Application.Features.WorkTasks.Common;
using PMS.Application.Features.WorkTasks.CreateWorkTask;
using PMS.Application.Features.WorkTasks.GetMyTasks;
using PMS.Application.Features.WorkTasks.GetWorkTaskById;

namespace PMS.API.Controllers;

/// <summary>
/// Управление рабочими задачами.
/// Создание и назначение исполнителей — только Administrator и ProjectManager.
/// Просмотр — любой аутентифицированный пользователь.
/// Смена статуса — Administrator/ProjectManager для любой задачи;
/// сотрудник — только для задачи, назначенной ему.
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
    /// <param name="command">Параметры задачи.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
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
    /// <param name="id">Идентификатор задачи.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(WorkTaskResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetWorkTaskByIdQuery(id), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Возвращает задачи, назначенные текущему пользователю.</summary>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpGet("my")]
    [ProducesResponseType(typeof(IReadOnlyList<WorkTaskResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetMy(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetMyTasksQuery(), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Изменяет статус задачи.</summary>
    /// <param name="id">Идентификатор задачи.</param>
    /// <param name="command">Команда изменения статуса.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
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
        // ID из маршрута имеет приоритет над значением в теле — чтобы клиент
        // не мог «переключить» действие на чужую задачу, подставив её id в тело.
        var effectiveCommand = command with { WorkTaskId = id };
        var result = await _mediator.Send(effectiveCommand, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Назначает или снимает исполнителя задачи.</summary>
    /// <param name="id">Идентификатор задачи.</param>
    /// <param name="command">Команда назначения.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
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
        var effectiveCommand = command with { WorkTaskId = id };
        var result = await _mediator.Send(effectiveCommand, cancellationToken);
        return result.ToActionResult();
    }
}
