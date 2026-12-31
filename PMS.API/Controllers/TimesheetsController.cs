using MediatR;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using PMS.API.Extensions;
using PMS.Application.Features.Timesheets.AddTimesheetEntry;
using PMS.Application.Features.Timesheets.ApproveTimesheet;
using PMS.Application.Features.Timesheets.Common;
using PMS.Application.Features.Timesheets.CorrectTimesheetEntry;
using PMS.Application.Features.Timesheets.CreateTimesheet;
using PMS.Application.Features.Timesheets.GetMyTimesheets;
using PMS.Application.Features.Timesheets.GetPendingTimesheets;
using PMS.Application.Features.Timesheets.GetTimesheetById;
using PMS.Application.Features.Timesheets.RejectTimesheet;
using PMS.Application.Features.Timesheets.RemoveTimesheetEntry;
using PMS.Application.Features.Timesheets.ReopenTimesheet;
using PMS.Application.Features.Timesheets.SubmitTimesheet;

using Swashbuckle.AspNetCore.Annotations;

namespace PMS.API.Controllers;

/// <summary>
/// Табели учёта рабочего времени.
/// Сотрудник работает со своими табелями; Manager/Administrator —
/// просматривает отправленные и утверждает их.
/// </summary>
[ApiController]
[Route("api/timesheets")]
[Tags("Timesheets")]
[Authorize]
public sealed class TimesheetsController : ControllerBase
{
    private readonly IMediator _mediator;

    /// <summary>Создаёт контроллер.</summary>
    /// <param name="mediator">MediatR.</param>
    public TimesheetsController(IMediator mediator)
    {
        ArgumentNullException.ThrowIfNull(mediator);
        _mediator = mediator;
    }

    /// <summary>Создаёт табель за неделю.</summary>
    /// <param name="command">Параметры периода.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpPost]
    [SwaggerOperation(OperationId = "Timesheets_Create")]
    [ProducesResponseType(typeof(TimesheetResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(
        [FromBody] CreateTimesheetCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Возвращает табель по идентификатору.</summary>
    /// <param name="id">Идентификатор табеля.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpGet("{id:guid}")]
    [SwaggerOperation(OperationId = "Timesheets_GetById")]
    [ProducesResponseType(typeof(TimesheetResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetTimesheetByIdQuery(id), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Возвращает список своих табелей.</summary>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpGet("my")]
    [SwaggerOperation(OperationId = "Timesheets_GetMy")]
    [ProducesResponseType(typeof(IReadOnlyList<TimesheetResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetMy(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetMyTimesheetsQuery(), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Возвращает список отправленных табелей (Manager/Administrator).</summary>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpGet("pending")]
    [SwaggerOperation(OperationId = "Timesheets_GetPending")]
    [Authorize(Roles = "Administrator,ProjectManager")]
    [ProducesResponseType(typeof(IReadOnlyList<TimesheetResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetPending(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetPendingTimesheetsQuery(), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Добавляет запись времени в табель.</summary>
    /// <param name="id">Идентификатор табеля.</param>
    /// <param name="command">Команда добавления.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpPost("{id:guid}/entries")]
    [SwaggerOperation(OperationId = "Timesheets_AddEntry")]
    [ProducesResponseType(typeof(TimesheetResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> AddEntry(
        Guid id,
        [FromBody] AddTimesheetEntryCommand command,
        CancellationToken cancellationToken)
    {
        var effectiveCommand = command with { TimesheetId = id };
        var result = await _mediator.Send(effectiveCommand, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Удаляет запись из табеля.</summary>
    /// <param name="id">Идентификатор табеля.</param>
    /// <param name="entryId">Идентификатор элемента табеля.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpDelete("{id:guid}/entries/{entryId:guid}")]
    [SwaggerOperation(OperationId = "Timesheets_RemoveEntry")]
    [ProducesResponseType(typeof(TimesheetResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> RemoveEntry(
        Guid id,
        Guid entryId,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new RemoveTimesheetEntryCommand(id, entryId), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Отправляет табель на утверждение.</summary>
    /// <param name="id">Идентификатор табеля.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpPost("{id:guid}/submit")]
    [SwaggerOperation(OperationId = "Timesheets_Submit")]
    [ProducesResponseType(typeof(TimesheetResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Submit(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new SubmitTimesheetCommand(id), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Утверждает отправленный табель (Manager/Administrator).</summary>
    /// <param name="id">Идентификатор табеля.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpPost("{id:guid}/approve")]
    [SwaggerOperation(OperationId = "Timesheets_Approve")]
    [Authorize(Roles = "Administrator,ProjectManager")]
    [ProducesResponseType(typeof(TimesheetResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Approve(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new ApproveTimesheetCommand(id), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Отклоняет отправленный табель с указанием причины (Manager/Administrator).</summary>
    /// <param name="id">Идентификатор табеля.</param>
    /// <param name="command">Команда отклонения.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpPost("{id:guid}/reject")]
    [SwaggerOperation(OperationId = "Timesheets_Reject")]
    [Authorize(Roles = "Administrator,ProjectManager")]
    [ProducesResponseType(typeof(TimesheetResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Reject(
        Guid id,
        [FromBody] RejectTimesheetCommand command,
        CancellationToken cancellationToken)
    {
        var effectiveCommand = command with { TimesheetId = id };
        var result = await _mediator.Send(effectiveCommand, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Корректирует продолжительность записи в отправленном табеле (Manager/Administrator).</summary>
    /// <param name="id">Идентификатор табеля.</param>
    /// <param name="entryId">Идентификатор элемента табеля.</param>
    /// <param name="command">Команда корректировки.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpPatch("{id:guid}/entries/{entryId:guid}")]
    [SwaggerOperation(OperationId = "Timesheets_CorrectEntry")]
    [Authorize(Roles = "Administrator,ProjectManager")]
    [ProducesResponseType(typeof(TimesheetResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CorrectEntry(
        Guid id,
        Guid entryId,
        [FromBody] CorrectTimesheetEntryCommand command,
        CancellationToken cancellationToken)
    {
        var effectiveCommand = command with { TimesheetId = id, EntryId = entryId };
        var result = await _mediator.Send(effectiveCommand, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Возвращает табель в черновик (Manager/Administrator).</summary>
    /// <param name="id">Идентификатор табеля.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpPost("{id:guid}/reopen")]
    [SwaggerOperation(OperationId = "Timesheets_Reopen")]
    [Authorize(Roles = "Administrator,ProjectManager")]
    [ProducesResponseType(typeof(TimesheetResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Reopen(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new ReopenTimesheetCommand(id), cancellationToken);
        return result.ToActionResult();
    }
}
