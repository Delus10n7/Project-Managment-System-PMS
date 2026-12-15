namespace PMS.Domain.Enums;

/// <summary>
/// Роли пользователей системы.
/// </summary>
public enum UserRole
{
    /// <summary>Администратор системы.</summary>
    Administrator = 1,
    /// <summary>Руководитель проектов.</summary>
    ProjectManager = 2,
    /// <summary>Сотрудник, выполняющий задачи.</summary>
    Employee = 3
}
