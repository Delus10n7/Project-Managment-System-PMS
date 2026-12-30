using FluentValidation;

using MediatR;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Common;
using PMS.Application.Features.Projects.Common;

namespace PMS.Application.Features.Projects.UpdateProject;

/// <summary>Команда изменения основных параметров проекта.</summary>
/// <param name="ProjectId">Идентификатор проекта.</param>
/// <param name="Name">Название.</param>
/// <param name="Description">Описание.</param>
/// <param name="StartDate">Дата начала.</param>
/// <param name="EndDate">Плановая дата окончания.</param>
/// <param name="Budget">Бюджет.</param>
public sealed record UpdateProjectCommand(
    Guid ProjectId,
    string Name,
    string? Description,
    DateOnly StartDate,
    DateOnly? EndDate,
    decimal? Budget) : IRequest<Result<ProjectResult>>;

/// <summary>Валидатор команды изменения проекта.</summary>
internal sealed class UpdateProjectCommandValidator : AbstractValidator<UpdateProjectCommand>
{
    /// <summary>Создаёт валидатор.</summary>
    public UpdateProjectCommandValidator()
    {
        RuleFor(x => x.ProjectId).NotEmpty().WithMessage("Идентификатор проекта обязателен.");
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Название проекта обязательно.")
            .MaximumLength(200).WithMessage("Название не должно превышать 200 символов.");
        RuleFor(x => x.Description)
            .MaximumLength(4000).WithMessage("Описание не должно превышать 4000 символов.");
        RuleFor(x => x.Budget)
            .GreaterThanOrEqualTo(0).WithMessage("Бюджет не может быть отрицательным.")
            .When(x => x.Budget.HasValue);
        RuleFor(x => x.EndDate)
            .GreaterThanOrEqualTo(x => x.StartDate)
            .WithMessage("Дата окончания не может быть раньше даты начала.")
            .When(x => x.EndDate.HasValue);
    }
}

/// <summary>Обработчик команды изменения проекта.</summary>
internal sealed class UpdateProjectCommandHandler
    : IRequestHandler<UpdateProjectCommand, Result<ProjectResult>>
{
    private readonly IProjectRepository _projects;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>Создаёт обработчик.</summary>
    public UpdateProjectCommandHandler(
        IProjectRepository projects,
        IUnitOfWork unitOfWork)
    {
        _projects = projects;
        _unitOfWork = unitOfWork;
    }

    /// <inheritdoc />
    public async Task<Result<ProjectResult>> Handle(
        UpdateProjectCommand request, CancellationToken cancellationToken)
    {
        var project = await _projects.GetByIdAsync(request.ProjectId, cancellationToken);
        if (project is null)
            return Result<ProjectResult>.Fail(Errors.NotFound("Проект не найден."));

        try
        {
            project.UpdateDetails(
                request.Name, request.Description, request.StartDate,
                request.EndDate, request.Budget);
        }
        catch (ArgumentException ex)
        {
            return Result<ProjectResult>.Fail(Errors.Validation(ex.Message));
        }

        _projects.Update(project);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<ProjectResult>.Success(ProjectResult.From(project));
    }
}
