using MediatR;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Common;
using PMS.Application.Features.Reports.Common;

namespace PMS.Application.Features.Reports.GetEmployeeWorkload;

/// <summary>
/// Запрос отчёта по загрузке сотрудников за период.
/// </summary>
/// <param name="From">Начало периода.</param>
/// <param name="To">Окончание периода.</param>
public sealed record GetEmployeeWorkloadQuery(DateOnly From, DateOnly To)
    : IRequest<Result<EmployeeWorkloadReportResult>>;

/// <summary>Обработчик запроса отчёта по загрузке сотрудников.</summary>
internal sealed class GetEmployeeWorkloadQueryHandler
    : IRequestHandler<GetEmployeeWorkloadQuery, Result<EmployeeWorkloadReportResult>>
{
    private readonly IReportRepository _reports;

    /// <summary>Создаёт обработчик.</summary>
    /// <param name="reports">Репозиторий отчётов.</param>
    public GetEmployeeWorkloadQueryHandler(IReportRepository reports)
    {
        ArgumentNullException.ThrowIfNull(reports);
        _reports = reports;
    }

    /// <inheritdoc />
    public async Task<Result<EmployeeWorkloadReportResult>> Handle(
        GetEmployeeWorkloadQuery request, CancellationToken cancellationToken)
    {
        if (request.From > request.To)
            return Result<EmployeeWorkloadReportResult>.Fail(
                Errors.Validation("Начало периода не может быть позже окончания."));

        var days = request.To.DayNumber - request.From.DayNumber;
        if (days > 366)
            return Result<EmployeeWorkloadReportResult>.Fail(
                Errors.Validation("Период отчёта не должен превышать 1 год."));

        var data = await _reports.GetEmployeeWorkloadAsync(request.From, request.To, cancellationToken);

        var items = data.Select(d => new EmployeeWorkloadItemResult(
            d.UserId,
            d.FullName,
            d.Email,
            d.Role,
            d.TotalMinutes,
            Math.Round(d.TotalMinutes / 60m, 2),
            Math.Round(d.TotalCost, 2),
            d.TasksWorked)).ToList();

        return Result<EmployeeWorkloadReportResult>.Success(
            new EmployeeWorkloadReportResult(request.From, request.To, items));
    }
}
