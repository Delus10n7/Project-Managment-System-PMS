using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using PMS.API.Services;

using Swashbuckle.AspNetCore.Annotations;

namespace PMS.API.Controllers;

/// <summary>
/// Служебные операции над уведомлениями. Только Administrator.
/// </summary>
[ApiController]
[Route("api/notifications")]
[Tags("Notifications")]
[Authorize(Roles = "Administrator")]
public sealed class NotificationsController : ControllerBase
{
    private readonly DeadlineNotificationBackgroundService _deadlineService;

    /// <summary>Создаёт контроллер.</summary>
    /// <param name="deadlineService">Фоновый сервис проверки дедлайнов.</param>
    public NotificationsController(DeadlineNotificationBackgroundService deadlineService)
    {
        ArgumentNullException.ThrowIfNull(deadlineService);
        _deadlineService = deadlineService;
    }

    /// <summary>
    /// Принудительно запускает проверку дедлайнов и рассылку уведомлений
    /// (вне штатного расписания). Полезно для тестирования без ожидания
    /// 15-минутного интервала.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpPost("deadline/run")]
    [SwaggerOperation(OperationId = "Notifications_RunDeadlineCheck")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> RunDeadlineCheck(CancellationToken cancellationToken)
    {
        await _deadlineService.RunOnceAsync(cancellationToken);
        return NoContent();
    }
}
