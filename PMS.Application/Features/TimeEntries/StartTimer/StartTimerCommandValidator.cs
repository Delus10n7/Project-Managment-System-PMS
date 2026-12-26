using FluentValidation;

namespace PMS.Application.Features.TimeEntries.StartTimer;

/// <summary>Валидатор команды запуска таймера.</summary>
internal sealed class StartTimerCommandValidator : AbstractValidator<StartTimerCommand>
{
    /// <summary>Создаёт валидатор с правилами.</summary>
    public StartTimerCommandValidator()
    {
        RuleFor(x => x.WorkTaskId)
            .NotEmpty().WithMessage("Идентификатор задачи обязателен.");

        RuleFor(x => x.Description)
            .MaximumLength(2000).WithMessage("Описание не должно превышать 2000 символов.");
    }
}
