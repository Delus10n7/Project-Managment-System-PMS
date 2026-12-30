using FluentValidation;

using MediatR;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Common;
using PMS.Application.Features.Projects.Common;
using PMS.Domain.Enums;

namespace PMS.Application.Features.Projects.ChangeProjectMemberRole;

/// <summary>Команда изменения роли участника в проекте.</summary>
/// <param name="ProjectId">Идентификатор проекта.</param>
/// <param name="UserId">Идентификатор пользователя.</param>
/// <param name="NewRole">Новая роль.</param>
public sealed record ChangeProjectMemberRoleCommand(
    Guid ProjectId,
    Guid UserId,
    ProjectMemberRole NewRole) : IRequest<Result<ProjectMemberResult>>;

/// <summary>Валидатор команды смены роли участника.</summary>
internal sealed class ChangeProjectMemberRoleCommandValidator
    : AbstractValidator<ChangeProjectMemberRoleCommand>
{
    /// <summary>Создаёт валидатор.</summary>
    public ChangeProjectMemberRoleCommandValidator()
    {
        RuleFor(x => x.ProjectId).NotEmpty().WithMessage("Идентификатор проекта обязателен.");
        RuleFor(x => x.UserId).NotEmpty().WithMessage("Идентификатор пользователя обязателен.");
        RuleFor(x => x.NewRole).IsInEnum().WithMessage("Некорректная роль.");
    }
}

/// <summary>Обработчик команды смены роли участника.</summary>
internal sealed class ChangeProjectMemberRoleCommandHandler
    : IRequestHandler<ChangeProjectMemberRoleCommand, Result<ProjectMemberResult>>
{
    private readonly IProjectMemberRepository _members;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>Создаёт обработчик.</summary>
    public ChangeProjectMemberRoleCommandHandler(
        IProjectMemberRepository members,
        IUnitOfWork unitOfWork)
    {
        _members = members;
        _unitOfWork = unitOfWork;
    }

    /// <inheritdoc />
    public async Task<Result<ProjectMemberResult>> Handle(
        ChangeProjectMemberRoleCommand request, CancellationToken cancellationToken)
    {
        var member = await _members.GetByProjectAndUserAsync(
            request.ProjectId, request.UserId, cancellationToken);
        if (member is null)
            return Result<ProjectMemberResult>.Fail(Errors.NotFound("Участник не найден."));

        if (member.Role == request.NewRole)
            return Result<ProjectMemberResult>.Success(ProjectMemberResult.From(member));

        member.ChangeRole(request.NewRole);

        _members.Update(member);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<ProjectMemberResult>.Success(ProjectMemberResult.From(member));
    }
}
