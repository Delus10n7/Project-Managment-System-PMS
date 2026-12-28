using FluentValidation;

namespace PMS.Application.Features.Projects.CreateProject;

/// <summary>Валидатор команды создания проекта.</summary>
internal sealed class CreateProjectCommandValidator : AbstractValidator<CreateProjectCommand>
{
    /// <summary>Создаёт валидатор с правилами.</summary>
    public CreateProjectCommandValidator()
    {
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
