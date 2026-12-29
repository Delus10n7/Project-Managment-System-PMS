using FluentValidation;

using PMS.Application.Abstractions.Services;

namespace PMS.Application.Features.TimeEntries.CreateManualTimeEntry;

/// <summary>Валидатор команды ручного ввода времени.</summary>
internal sealed class CreateManualTimeEntryCommandValidator
    : AbstractValidator<CreateManualTimeEntryCommand>
{
    /// <summary>Создаёт валидатор с правилами.</summary>
    /// <param name="clock">Провайдер времени — нужен для проверки «не в будущем».</param>
    public CreateManualTimeEntryCommandValidator(IDateTimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(clock);

        RuleFor(x => x.WorkTaskId)
            .NotEmpty().WithMessage("Идентификатор задачи обязателен.");

        RuleFor(x => x.WorkDate)
            .Must(d => d <= clock.UtcToday)
            .WithMessage("Нельзя вносить время за будущую дату.");

        RuleFor(x => x.DurationMinutes)
            .GreaterThan(0).WithMessage("Продолжительность должна быть больше нуля.")
            .LessThanOrEqualTo(1440).WithMessage("Продолжительность не может превышать 24 часа.");

        RuleFor(x => x.Description)
            .MaximumLength(2000).WithMessage("Описание не должно превышать 2000 символов.");
    }
}
