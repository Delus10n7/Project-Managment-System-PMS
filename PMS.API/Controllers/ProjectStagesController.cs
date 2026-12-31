using MediatR;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using PMS.API.Extensions;
using PMS.Application.Features.Stages.Common;
using PMS.Application.Features.Stages.CreateStage;
using PMS.Application.Features.Stages.GetStagesByProject;

namespace PMS.API.Controllers;

/// <summary>
/// Этапы проектов. Создание — Manager/Administrator; чтение — любой аутентифицированный.
/// </summary>
[ApiController]
[Route("api/projects/{projectId:guid}/stages")]
[Authorize]
public sealed class ProjectStagesController : ControllerBase
{
    private readonly IMediator _mediator;

    /// <summary>Создаёт контроллер.</summary>
    /// <param name="mediator">MediatR.</param>
    public ProjectStagesController(IMediator mediator)
    {
        ArgumentNullException.ThrowIfNull(mediator);
        _mediator = mediator;
    }

    /// <summary>Возвращает список этапов проекта.</summary>
    /// <param name="projectId">Идентификатор проекта.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ProjectStageResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByProject(
        Guid projectId, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetStagesByProjectQuery(projectId), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Создаёт этап в проекте.</summary>
    /// <param name="projectId">Идентификатор проекта.</param>
    /// <param name="command">Параметры этапа.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpPost]
    [Authorize(Roles = "Administrator,ProjectManager")]
    [ProducesResponseType(typeof(ProjectStageResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(
        Guid projectId,
        [FromBody] CreateStageCommand command,
        CancellationToken cancellationToken)
    {
        var effective = command with { ProjectId = projectId };
        var result = await _mediator.Send(effective, cancellationToken);
        return result.ToActionResult();
    }
}
