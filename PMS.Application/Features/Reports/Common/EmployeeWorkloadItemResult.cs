using PMS.Domain.Enums;

namespace PMS.Application.Features.Reports.Common;

/// <summary>
/// Строка отчёта по загрузке одного сотрудника.
/// </summary>
/// <param name="UserId">Идентификатор пользователя.</param>
/// <param name="FullName">Полное имя.</param>
/// <param name="Email">Email.</param>
/// <param name="Role">Системная роль.</param>
/// <param name="TotalMinutes">Подтверждённое время в минутах.</param>
/// <param name="TotalHours">Подтверждённое время в часах (2 знака).</param>
/// <param name="TotalCost">Стоимость по снимкам ставок.</param>
/// <param name="TasksWorked">Число различных задач, по которым было время.</param>
public sealed record EmployeeWorkloadItemResult(
    Guid UserId,
    string FullName,
    string Email,
    UserRole Role,
    int TotalMinutes,
    decimal TotalHours,
    decimal TotalCost,
    int TasksWorked);
