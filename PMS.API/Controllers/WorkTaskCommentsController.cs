using MediatR;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using PMS.API.Extensions;
using PMS.Application.Features.WorkTaskComments.AddComment;
using PMS.Application.Features.WorkTaskComments.Common;
using PMS.Application.Features.WorkTaskComments.DeleteComment;
using PMS.Application.Features.WorkTaskComments.GetCommentsByTask;
using PMS.Application.Features.WorkTaskComments.UpdateComment;

namespace PMS.API.Controllers;

/// <summary>
/// Комментарии к рабочим задачам.
/// Любой аутентифицированный пользователь может добавлять комментарии,
/// редактировать/удалять — только свой (Admin — любые).
/// </summary>
[ApiController]
[Route("api/tasks/{taskId:guid}/comments")]
[Authorize]
public sealed class WorkTaskCommentsController : ControllerBase
{
    private readonly IMediator _mediator;

    /// <summary>Создаёт контроллер.</summary>
    /// <param name="mediator">MediatR.</param>
    public WorkTaskCommentsController(IMediator mediator)
    {
        ArgumentNullException.ThrowIfNull(mediator);
        _mediator = mediator;
    }

    /// <summary>Возвращает комментарии задачи.</summary>
    /// <param name="taskId">Идентификатор задачи.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<WorkTaskCommentResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByTask(
        Guid taskId, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetCommentsByTaskQuery(taskId), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Добавляет комментарий к задаче.</summary>
    /// <param name="taskId">Идентификатор задачи.</param>
    /// <param name="command">Команда добавления.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpPost]
    [ProducesResponseType(typeof(WorkTaskCommentResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Add(
        Guid taskId,
        [FromBody] AddCommentCommand command,
        CancellationToken cancellationToken)
    {
        var effective = command with { WorkTaskId = taskId };
        var result = await _mediator.Send(effective, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Изменяет текст комментария.</summary>
    /// <param name="taskId">Идентификатор задачи (для маршрута).</param>
    /// <param name="commentId">Идентификатор комментария.</param>
    /// <param name="command">Команда изменения.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpPut("{commentId:guid}")]
    [ProducesResponseType(typeof(WorkTaskCommentResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        Guid taskId,
        Guid commentId,
        [FromBody] UpdateCommentCommand command,
        CancellationToken cancellationToken)
    {
        var effective = command with { CommentId = commentId };
        var result = await _mediator.Send(effective, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Удаляет комментарий.</summary>
    /// <param name="taskId">Идентификатор задачи (для маршрута).</param>
    /// <param name="commentId">Идентификатор комментария.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpDelete("{commentId:guid}")]
    [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(
        Guid taskId,
        Guid commentId,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new DeleteCommentCommand(commentId), cancellationToken);
        return result.ToActionResult();
    }
}
