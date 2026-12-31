using MediatR;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using PMS.API.Extensions;
using PMS.Application.Common;
using PMS.Application.Features.Admin.Users.AssignUserPosition;
using PMS.Application.Features.Admin.Users.ChangeUserRole;
using PMS.Application.Features.Admin.Users.Common;
using PMS.Application.Features.Admin.Users.GetUsers;
using PMS.Application.Features.Admin.Users.SetUserActiveStatus;
using PMS.Application.Features.Admin.Users.SetUserHourlyRate;
using PMS.Application.Features.Admin.Users.UpdateUserProfile;
using PMS.Domain.Enums;

using Swashbuckle.AspNetCore.Annotations;

namespace PMS.API.Controllers;

/// <summary>
/// Управление пользователями (только Administrator).
/// </summary>
[ApiController]
[Route("api/admin/users")]
[Tags("AdminUsers")]
[Authorize(Roles = "Administrator")]
public sealed class AdminUsersController : ControllerBase
{
    private readonly IMediator _mediator;

    /// <summary>Создаёт контроллер.</summary>
    /// <param name="mediator">MediatR.</param>
    public AdminUsersController(IMediator mediator)
    {
        ArgumentNullException.ThrowIfNull(mediator);
        _mediator = mediator;
    }

    /// <summary>Возвращает страницу пользователей с фильтрацией.</summary>
    /// <param name="search">Подстрока поиска по имени/фамилии/email.</param>
    /// <param name="role">Фильтр по роли.</param>
    /// <param name="isActive">Фильтр по активности.</param>
    /// <param name="page">Номер страницы (с 1).</param>
    /// <param name="pageSize">Размер страницы (1..200).</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpGet]
    [SwaggerOperation(OperationId = "AdminUsers_Get")]
    [ProducesResponseType(typeof(PagedResult<UserListItemResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Get(
        [FromQuery] string? search,
        [FromQuery] UserRole? role,
        [FromQuery] bool? isActive,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(
            new GetUsersQuery(search, role, isActive, page, pageSize), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Меняет системную роль пользователя.</summary>
    /// <param name="id">Идентификатор пользователя.</param>
    /// <param name="command">Команда смены роли.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpPatch("{id:guid}/role")]
    [SwaggerOperation(OperationId = "AdminUsers_ChangeRole")]
    [ProducesResponseType(typeof(UserListItemResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> ChangeRole(
        Guid id,
        [FromBody] ChangeUserRoleCommand command,
        CancellationToken cancellationToken)
    {
        var effective = command with { UserId = id };
        var result = await _mediator.Send(effective, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Активирует или деактивирует учётную запись.</summary>
    /// <param name="id">Идентификатор пользователя.</param>
    /// <param name="command">Команда смены активности.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpPatch("{id:guid}/status")]
    [SwaggerOperation(OperationId = "AdminUsers_SetStatus")]
    [ProducesResponseType(typeof(UserListItemResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> SetStatus(
        Guid id,
        [FromBody] SetUserActiveStatusCommand command,
        CancellationToken cancellationToken)
    {
        var effective = command with { UserId = id };
        var result = await _mediator.Send(effective, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Назначает пользователю должность или снимает её.</summary>
    /// <param name="id">Идентификатор пользователя.</param>
    /// <param name="command">Команда назначения должности.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpPatch("{id:guid}/position")]
    [SwaggerOperation(OperationId = "AdminUsers_AssignPosition")]
    [ProducesResponseType(typeof(UserListItemResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AssignPosition(
        Guid id,
        [FromBody] AssignUserPositionCommand command,
        CancellationToken cancellationToken)
    {
        var effective = command with { UserId = id };
        var result = await _mediator.Send(effective, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Изменяет базовый профиль пользователя.</summary>
    /// <param name="id">Идентификатор пользователя.</param>
    /// <param name="command">Команда изменения профиля.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpPut("{id:guid}/profile")]
    [SwaggerOperation(OperationId = "AdminUsers_UpdateProfile")]
    [ProducesResponseType(typeof(UserListItemResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> UpdateProfile(
        Guid id,
        [FromBody] UpdateUserProfileCommand command,
        CancellationToken cancellationToken)
    {
        var effective = command with { UserId = id };
        var result = await _mediator.Send(effective, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Устанавливает ставку за час.</summary>
    /// <param name="id">Идентификатор пользователя.</param>
    /// <param name="command">Команда установки ставки.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpPatch("{id:guid}/hourly-rate")]
    [SwaggerOperation(OperationId = "AdminUsers_SetHourlyRate")]
    [ProducesResponseType(typeof(UserListItemResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SetHourlyRate(
        Guid id,
        [FromBody] SetUserHourlyRateCommand command,
        CancellationToken cancellationToken)
    {
        var effective = command with { UserId = id };
        var result = await _mediator.Send(effective, cancellationToken);
        return result.ToActionResult();
    }
}
