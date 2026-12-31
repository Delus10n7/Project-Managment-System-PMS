using FluentValidation;

using MediatR;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Common;
using PMS.Application.Features.Stages.Common;
using PMS.Domain.Entities;

namespace PMS.Application.Features.Stages.CreateStage;

/// <summary>Команда создания этапа проекта.</summary>
/// <param name="ProjectId">Идентификатор проекта.</param>
/// <param name="Name">Название.</param>
/// <param name="Order">Порядковый номер (уникальный в проекте).</param>
/// <param name="Description">Описание.</param>
/// <param name="StartDate">Дата начала.</param>
/// <param name="EndDate">Дата окончания.</param>
public sealed record CreateStageCommand(
    Guid ProjectId,
    string Name,
    int Order,
    string? Description = null,
    DateOnly? StartDate = null,
    DateOnly? EndDate = null) : IRequest<Result<ProjectStageResult>>;

/// <summary>Валидатор команды создания этапа.</summary>
internal sealed class CreateStageCommandValidator : AbstractValidator<CreateStageCommand>
{
    /// <summary>Создаёт валидатор.</summary>
    public CreateStageCommandValidator()
    {
        RuleFor(x => x.ProjectId).NotEmpty().WithMessage("Идентификатор проекта обязателен.");
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Название этапа обязательно.")
            .MaximumLength(200).WithMessage("Название не должно превышать 200 символов.");
        RuleFor(x => x.Order)
            .GreaterThanOrEqualTo(0).WithMessage("Порядковый номер не может быть отрицательным.");
        RuleFor(x => x.Description)
            .MaximumLength(2000).WithMessage("Описание не должно превышать 2000 символов.");
        RuleFor(x => x)
            .Must(x => !x.StartDate.HasValue || !x.EndDate.HasValue || x.EndDate >= x.StartDate)
            .WithMessage("Дата окончания не может быть раньше даты начала.");
    }
}

/// <summary>Обработчик команды создания этапа.</summary>
internal sealed class CreateStageCommandHandler
    : IRequestHandler<CreateStageCommand, Result<ProjectStageResult>>
{
    private readonly IProjectStageRepository _stages;
    private readonly IProjectRepository _projects;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>Создаёт обработчик.</summary>
    public CreateStageCommandHandler(
        IProjectStageRepository stages,
        IProjectRepository projects,
        IUnitOfWork unitOfWork)
    {
        _stages = stages;
        _projects = projects;
        _unitOfWork = unitOfWork;
    }

    /// <inheritdoc />
    public async Task<Result<ProjectStageResult>> Handle(
        CreateStageCommand request, CancellationToken cancellationToken)
    {
        var project = await _projects.GetByIdAsync(request.ProjectId, cancellationToken);
        if (project is null)
            return Result<ProjectStageResult>.Fail(Errors.NotFound("Проект не найден."));

        // Уникальность (ProjectId, Order) — есть уникальный индекс в БД.
        // Проверяем заранее, чтобы вернуть 409, а не 500 от DbUpdateException.
        if (await _stages.ExistsWithOrderAsync(request.ProjectId, request.Order, cancellationToken))
            return Result<ProjectStageResult>.Fail(
                Errors.Conflict("Этап с таким порядковым номером уже существует в проекте."));

        var stage = new ProjectStage(
            request.ProjectId, request.Name, request.Order,
            request.Description, request.StartDate, request.EndDate);

        // Добавляем через репозиторий напрямую (не через project.AddStage),
        // чтобы не сработала проблема EF с navigation-tracked + Guid Id.
        await _stages.AddAsync(stage, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<ProjectStageResult>.Success(ProjectStageResult.From(stage));
    }
}
