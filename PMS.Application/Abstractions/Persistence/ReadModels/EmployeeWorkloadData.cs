using PMS.Domain.Enums;

namespace PMS.Application.Abstractions.Persistence.ReadModels;

/// <summary>
/// Строка отчёта по загрузке одного сотрудника за период.
/// Возвращается из <see cref="IReportRepository"/>.
/// </summary>
/// <param name="UserId">Идентификатор пользователя.</param>
/// <param name="FullName">Полное имя.</param>
/// <param name="Email">Email.</param>
/// <param name="Role">Системная роль.</param>
/// <param name="TotalMinutes">Подтверждённое время в минутах.</param>
/// <param name="TotalCost">Стоимость по снимкам ставок.</param>
/// <param name="TasksWorked">Количество различных задач, по которым было время.</param>
public sealed record EmployeeWorkloadData(
    Guid UserId,
    string FullName,
    string Email,
    UserRole Role,
    int TotalMinutes,
    decimal TotalCost,
    int TasksWorked);
