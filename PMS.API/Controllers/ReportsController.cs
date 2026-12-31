using MediatR;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using PMS.API.Extensions;
using PMS.Application.Features.Reports.Common;
using PMS.Application.Features.Reports.GetEmployeeWorkload;
using PMS.Application.Features.Reports.GetProjectDashboard;

using Swashbuckle.AspNetCore.Annotations;

namespace PMS.API.Controllers;

/// <summary>
/// Отчётность: дашборд проекта (план/факт) и загрузка сотрудников.
/// Доступна ролям Administrator и ProjectManager.
/// </summary>
[ApiController]
[Route("api/reports")]
[Tags("Reports")]
[Authorize(Roles = "Administrator,ProjectManager")]
public sealed class ReportsController : ControllerBase
{
    private readonly IMediator _mediator;

    /// <summary>Создаёт контроллер.</summary>
    /// <param name="mediator">MediatR.</param>
    public ReportsController(IMediator mediator)
    {
        ArgumentNullException.ThrowIfNull(mediator);
        _mediator = mediator;
    }

    /// <summary>Возвращает дашборд проекта: план/факт, прогресс задач, стоимость.</summary>
    /// <param name="projectId">Идентификатор проекта.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpGet("projects/{projectId:guid}/dashboard")]
    [SwaggerOperation(OperationId = "Reports_GetProjectDashboard")]
    [ProducesResponseType(typeof(ProjectDashboardResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetProjectDashboard(
        Guid projectId,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetProjectDashboardQuery(projectId), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Возвращает отчёт по загрузке сотрудников за период.</summary>
    /// <param name="from">Начало периода (включительно).</param>
    /// <param name="to">Окончание периода (включительно).</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    [HttpGet("employees/workload")]
    [SwaggerOperation(OperationId = "Reports_GetEmployeeWorkload")]
    [ProducesResponseType(typeof(EmployeeWorkloadReportResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetEmployeeWorkload(
        [FromQuery] DateOnly from,
        [FromQuery] DateOnly to,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetEmployeeWorkloadQuery(from, to), cancellationToken);
        return result.ToActionResult();
    }
}
