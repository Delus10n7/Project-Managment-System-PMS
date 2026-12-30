namespace PMS.Application.Features.Reports.Common;

/// <summary>
/// Отчёт по загрузке сотрудников за период.
/// </summary>
/// <param name="From">Начало периода.</param>
/// <param name="To">Окончание периода.</param>
/// <param name="Items">Строки отчёта.</param>
public sealed record EmployeeWorkloadReportResult(
    DateOnly From,
    DateOnly To,
    IReadOnlyList<EmployeeWorkloadItemResult> Items);
