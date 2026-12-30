using PMS.Domain.Entities;
using PMS.Domain.Enums;

namespace PMS.Application.Features.Projects.Common;

/// <summary>Проекция участника проекта.</summary>
/// <param name="Id">Идентификатор участия.</param>
/// <param name="ProjectId">Идентификатор проекта.</param>
/// <param name="UserId">Идентификатор пользователя.</param>
/// <param name="UserFullName">Полное имя пользователя.</param>
/// <param name="UserEmail">Email.</param>
/// <param name="Role">Роль в проекте.</param>
/// <param name="IsActive">Признак активного участия.</param>
/// <param name="JoinedAtUtc">Момент присоединения в UTC.</param>
public sealed record ProjectMemberResult(
    Guid Id,
    Guid ProjectId,
    Guid UserId,
    string UserFullName,
    string UserEmail,
    ProjectMemberRole Role,
    bool IsActive,
    DateTime JoinedAtUtc)
{
    /// <summary>Преобразует доменную сущность в проекцию.</summary>
    /// <param name="member">Участие (с загруженным <see cref="ProjectMember.User"/>).</param>
    public static ProjectMemberResult From(ProjectMember member)
    {
        ArgumentNullException.ThrowIfNull(member);
        return new ProjectMemberResult(
            member.Id,
            member.ProjectId,
            member.UserId,
            member.User?.FullName ?? string.Empty,
            member.User?.Email ?? string.Empty,
            member.Role,
            member.IsActive,
            member.JoinedAtUtc);
    }
}
