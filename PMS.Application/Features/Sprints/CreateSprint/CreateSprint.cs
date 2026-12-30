using FluentValidation;

using MediatR;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Common;
using PMS.Application.Features.Sprints.Common;
using PMS.Domain.Entities;

namespace PMS.Application.Features.Sprints.CreateSprint;

/// <summary>Команда создания спринта в проекте.</summary>
/// <param name="ProjectId">Идентификатор проекта.</param>
/// <param name="Name">Название.</param>
/// <param name="StartDate">Дата начала.</param>
/// <param name="EndDate">Дата окончания.</param>
/// <param name="Goal">Цель спринта.</param>
public sealed record CreateSprintCommand(
    Guid ProjectId,
    string Name,
    DateOnly StartDate,
    DateOnly EndDate,
    string? Goal = null) : IRequest<Result<SprintResult>>;

/// <summary>Валидатор команды создания спринта.</summary>
internal sealed class CreateSprintCommandValidator : AbstractValidator<CreateSprintCommand>
{
    /// <summary>Создаёт валидатор с правилами.</summary>
    public CreateSprintCommandValidator()
    {
        RuleFor(x => x.ProjectId).NotEmpty().WithMessage("Идентификатор проекта обязателен.");
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Название спринта обязательно.")
            .MaximumLength(200).WithMessage("Название не должно превышать 200 символов.");
        RuleFor(x => x.EndDate)
            .GreaterThanOrEqualTo(x => x.StartDate)
            .WithMessage("Дата окончания не может быть раньше даты начала.");
        RuleFor(x => x.Goal)
            .MaximumLength(2000).WithMessage("Цель не должна превышать 2000 символов.");
    }
}

/// <summary>Обработчик команды создания спринта.</summary>
internal sealed class CreateSprintCommandHandler
    : IRequestHandler<CreateSprintCommand, Result<SprintResult>>
{
    private readonly ISprintRepository _sprints;
    private readonly IProjectRepository _projects;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>Создаёт обработчик.</summary>
    public CreateSprintCommandHandler(
        ISprintRepository sprints,
        IProjectRepository projects,
        IUnitOfWork unitOfWork)
    {
        _sprints = sprints;
        _projects = projects;
        _unitOfWork = unitOfWork;
    }

    /// <inheritdoc />
    public async Task<Result<SprintResult>> Handle(
        CreateSprintCommand request, CancellationToken cancellationToken)
    {
        var project = await _projects.GetByIdAsync(request.ProjectId, cancellationToken);
        if (project is null)
            return Result<SprintResult>.Fail(Errors.NotFound("Проект не найден."));

        var sprint = new Sprint(
            request.ProjectId, request.Name, request.StartDate, request.EndDate, request.Goal);

        await _sprints.AddAsync(sprint, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<SprintResult>.Success(SprintResult.From(sprint));
    }
}
