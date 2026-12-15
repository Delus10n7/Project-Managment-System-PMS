namespace PMS.Domain.Enums;

/// <summary>
/// Роль пользователя внутри проекта.
/// </summary>
public enum ProjectMemberRole
{
    /// <summary>Владелец проекта. Полный доступ, включая управление участниками.</summary>
    Owner = 0,

    /// <summary>Руководитель проекта.</summary>
    Manager = 1,

    /// <summary>Участник проекта.</summary>
    Member = 2
}
