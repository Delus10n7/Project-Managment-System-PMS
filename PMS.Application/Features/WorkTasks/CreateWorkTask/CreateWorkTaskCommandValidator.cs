using FluentValidation;

namespace PMS.Application.Features.WorkTasks.CreateWorkTask;

/// <summary>Валидатор команды создания задачи.</summary>
internal sealed class CreateWorkTaskCommandValidator : AbstractValidator<CreateWorkTaskCommand>
{
    /// <summary>Создаёт валидатор с правилами.</summary>
    public CreateWorkTaskCommandValidator()
    {
        RuleFor(x => x.ProjectId)
            .NotEmpty().WithMessage("Идентификатор проекта обязателен.");

        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Заголовок задачи обязателен.")
            .MaximumLength(250).WithMessage("Заголовок не должен превышать 250 символов.");

        RuleFor(x => x.Description)
            .MaximumLength(4000).WithMessage("Описание не должно превышать 4000 символов.");

        RuleFor(x => x.EstimatedHours)
            .GreaterThanOrEqualTo(0).WithMessage("Оценка трудозатрат не может быть отрицательной.")
            .When(x => x.EstimatedHours.HasValue);
    }
}
