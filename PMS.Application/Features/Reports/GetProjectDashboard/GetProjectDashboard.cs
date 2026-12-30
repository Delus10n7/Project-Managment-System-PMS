using MediatR;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Common;
using PMS.Application.Features.Reports.Common;

namespace PMS.Application.Features.Reports.GetProjectDashboard;

/// <summary>
/// Запрос дашборда проекта.
/// </summary>
/// <param name="ProjectId">Идентификатор проекта.</param>
public sealed record GetProjectDashboardQuery(Guid ProjectId)
    : IRequest<Result<ProjectDashboardResult>>;

/// <summary>Обработчик запроса дашборда проекта.</summary>
internal sealed class GetProjectDashboardQueryHandler
    : IRequestHandler<GetProjectDashboardQuery, Result<ProjectDashboardResult>>
{
    private readonly IReportRepository _reports;

    /// <summary>Создаёт обработчик.</summary>
    /// <param name="reports">Репозиторий отчётов.</param>
    public GetProjectDashboardQueryHandler(IReportRepository reports)
    {
        ArgumentNullException.ThrowIfNull(reports);
        _reports = reports;
    }

    /// <inheritdoc />
    public async Task<Result<ProjectDashboardResult>> Handle(
        GetProjectDashboardQuery request, CancellationToken cancellationToken)
    {
        var data = await _reports.GetProjectDashboardAsync(request.ProjectId, cancellationToken);
        if (data is null)
            return Result<ProjectDashboardResult>.Fail(Errors.NotFound("Проект не найден."));

        return Result<ProjectDashboardResult>.Success(ProjectDashboardResult.From(data));
    }
}
