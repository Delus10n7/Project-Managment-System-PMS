using MediatR;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using PMS.API.Extensions;
using PMS.Application.Features.Projects.AddProjectMember;
using PMS.Application.Features.Projects.ChangeProjectMemberRole;
using PMS.Application.Features.Projects.Common;
using PMS.Application.Features.Projects.CreateProject;
using PMS.Application.Features.Projects.GetProjectById;
using PMS.Application.Features.Projects.GetProjectMembers;
using PMS.Application.Features.Projects.RemoveProjectMember;
using PMS.Application.Features.Projects.UpdateProject;

using Swashbuckle.AspNetCore.Annotations;

namespace PMS.API.Controllers;

/// <summary>
/// Управление проектами и их участниками.
/// </summary>
[ApiController]
[Route("api/projects")]
[Tags("Projects")]
[Authorize]
public sealed class ProjectsController : ControllerBase
{
    private readonly IMediator _mediator;

    /// <summary>Создаёт контроллер.</summary>
    /// <param name="mediator">MediatR.</param>
    public ProjectsController(IMediator mediator)
    {
        ArgumentNullException.ThrowIfNull(mediator);
        _mediator = mediator;
    }

    /// <summary>Создаёт проект. Руководителем становится текущий пользователь.</summary>
    /// <param name="command">Параметры проекта.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpPost]
    [SwaggerOperation(OperationId = "Projects_Create")]
    [Authorize(Roles = "Administrator,ProjectManager")]
    [ProducesResponseType(typeof(ProjectResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Create(
        [FromBody] CreateProjectCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Возвращает проект по идентификатору.</summary>
    /// <param name="id">Идентификатор проекта.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpGet("{id:guid}")]
    [SwaggerOperation(OperationId = "Projects_GetById")]
    [ProducesResponseType(typeof(ProjectResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(
        Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetProjectByIdQuery(id), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Изменяет основные параметры проекта.</summary>
    /// <param name="id">Идентификатор проекта.</param>
    /// <param name="command">Команда изменения.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpPut("{id:guid}")]
    [SwaggerOperation(OperationId = "Projects_Update")]
    [Authorize(Roles = "Administrator,ProjectManager")]
    [ProducesResponseType(typeof(ProjectResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateProjectCommand command,
        CancellationToken cancellationToken)
    {
        var effective = command with { ProjectId = id };
        var result = await _mediator.Send(effective, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Возвращает список участников проекта.</summary>
    /// <param name="id">Идентификатор проекта.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpGet("{id:guid}/members")]
    [SwaggerOperation(OperationId = "Projects_GetMembers")]
    [ProducesResponseType(typeof(IReadOnlyList<ProjectMemberResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetMembers(
        Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetProjectMembersQuery(id), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Добавляет участника в проект.</summary>
    /// <param name="id">Идентификатор проекта.</param>
    /// <param name="command">Команда добавления.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpPost("{id:guid}/members")]
    [SwaggerOperation(OperationId = "Projects_AddMember")]
    [Authorize(Roles = "Administrator,ProjectManager")]
    [ProducesResponseType(typeof(ProjectMemberResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> AddMember(
        Guid id,
        [FromBody] AddProjectMemberCommand command,
        CancellationToken cancellationToken)
    {
        var effective = command with { ProjectId = id };
        var result = await _mediator.Send(effective, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Меняет роль участника проекта.</summary>
    /// <param name="id">Идентификатор проекта.</param>
    /// <param name="userId">Идентификатор пользователя.</param>
    /// <param name="command">Команда смены роли.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpPatch("{id:guid}/members/{userId:guid}/role")]
    [SwaggerOperation(OperationId = "Projects_ChangeMemberRole")]
    [Authorize(Roles = "Administrator,ProjectManager")]
    [ProducesResponseType(typeof(ProjectMemberResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ChangeMemberRole(
        Guid id,
        Guid userId,
        [FromBody] ChangeProjectMemberRoleCommand command,
        CancellationToken cancellationToken)
    {
        var effective = command with { ProjectId = id, UserId = userId };
        var result = await _mediator.Send(effective, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Удаляет участника из проекта.</summary>
    /// <param name="id">Идентификатор проекта.</param>
    /// <param name="userId">Идентификатор пользователя.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpDelete("{id:guid}/members/{userId:guid}")]
    [SwaggerOperation(OperationId = "Projects_RemoveMember")]
    [Authorize(Roles = "Administrator,ProjectManager")]
    [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> RemoveMember(
        Guid id,
        Guid userId,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new RemoveProjectMemberCommand(id, userId), cancellationToken);
        return result.ToActionResult();
    }
}
