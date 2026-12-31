using MediatR;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using PMS.API.Extensions;
using PMS.Application.Features.Auth.Login;
using PMS.Application.Features.Auth.Logout;
using PMS.Application.Features.Auth.Register;
using PMS.Application.Features.Auth.TokenRefresh;

using Swashbuckle.AspNetCore.Annotations;

namespace PMS.API.Controllers;

/// <summary>
/// Контроллер аутентификации: регистрация, вход, обновление токена, выход.
/// </summary>
[ApiController]
[Route("api/auth")]
[Tags("Auth")]
public sealed class AuthController : ControllerBase
{
    private readonly IMediator _mediator;

    /// <summary>Создаёт контроллер.</summary>
    /// <param name="mediator">MediatR.</param>
    public AuthController(IMediator mediator)
    {
        ArgumentNullException.ThrowIfNull(mediator);
        _mediator = mediator;
    }

    /// <summary>Регистрирует нового пользователя (роль <c>Employee</c>).</summary>
    /// <param name="command">Данные регистрации.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpPost("register")]
    [SwaggerOperation(OperationId = "Auth_Register")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(RegisterResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Register(
        [FromBody] RegisterCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Выполняет вход по email и паролю.</summary>
    /// <param name="command">Учётные данные.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpPost("login")]
    [SwaggerOperation(OperationId = "Auth_Login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(LoginResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Login(
        [FromBody] LoginCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Обновляет access-токен по refresh-токену (с ротацией).</summary>
    /// <param name="command">Значение refresh-токена.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpPost("refresh")]
    [SwaggerOperation(OperationId = "Auth_Refresh")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(RefreshTokenResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Refresh(
        [FromBody] RefreshTokenCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Отзывает refresh-токен (выход). Идемпотентен.</summary>
    /// <param name="command">Значение refresh-токена.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpPost("logout")]
    [SwaggerOperation(OperationId = "Auth_Logout")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Logout(
        [FromBody] LogoutCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return result.ToActionResult();
    }
}
