using PMS.Domain.Common;
using PMS.Domain.Enums;

namespace PMS.Domain.Entities;

/// <summary>
/// Связь пользователя с проектом и его роль в этом проекте.
/// </summary>
public class ProjectMember : AuditableEntity
{
    /// <summary>Идентификатор проекта.</summary>
    public Guid ProjectId { get; private set; }
    /// <summary>Проект, в котором состоит пользователь.</summary>
    public Project Project { get; private set; } = null!;
    /// <summary>Идентификатор пользователя.</summary>
    public Guid UserId { get; private set; }
    /// <summary>Пользователь — участник проекта.</summary>
    public User User { get; private set; } = null!;
    /// <summary>Роль пользователя в проекте.</summary>
    public ProjectMemberRole Role { get; private set; }
    /// <summary>Дата присоединения к проекту в UTC.</summary>
    public DateTime JoinedAtUtc { get; private set; } = DateTime.UtcNow;
    /// <summary>Признак активного участия.</summary>
    public bool IsActive { get; private set; } = true;

    private ProjectMember() { }

    /// <summary>Создаёт запись об участии пользователя в проекте.</summary>
    /// <param name="projectId">Идентификатор проекта.</param>
    /// <param name="userId">Идентификатор пользователя.</param>
    /// <param name="role">Роль в проекте.</param>
    public ProjectMember(Guid projectId, Guid userId, ProjectMemberRole role)
    {
        if (projectId == Guid.Empty) throw new ArgumentException("Идентификатор проекта обязателен.", nameof(projectId));
        if (userId == Guid.Empty) throw new ArgumentException("Идентификатор пользователя обязателен.", nameof(userId));
        ProjectId = projectId;
        UserId = userId;
        Role = role;
    }

    /// <summary>Изменяет роль участника.</summary>
    /// <param name="role">Новая роль.</param>
    public void ChangeRole(ProjectMemberRole role) { Role = role; MarkAsUpdated(); }

    /// <summary>Повторно активирует участие.</summary>
    public void Activate() { IsActive = true; MarkAsUpdated(); }

    /// <summary>Деактивирует участие пользователя в проекте.</summary>
    public void Deactivate() { IsActive = false; MarkAsUpdated(); }
}
