using FluentValidation;

namespace PMS.Application.Features.Timesheets.CorrectTimesheetEntry;

/// <summary>Валидатор команды корректировки записи табеля.</summary>
internal sealed class CorrectTimesheetEntryCommandValidator
    : AbstractValidator<CorrectTimesheetEntryCommand>
{
    /// <summary>Создаёт валидатор с правилами.</summary>
    public CorrectTimesheetEntryCommandValidator()
    {
        RuleFor(x => x.TimesheetId)
            .NotEmpty().WithMessage("Идентификатор табеля обязателен.");

        RuleFor(x => x.EntryId)
            .NotEmpty().WithMessage("Идентификатор записи обязателен.");

        RuleFor(x => x.NewDurationMinutes)
            .GreaterThan(0).WithMessage("Продолжительность должна быть больше нуля.")
            .LessThanOrEqualTo(1440).WithMessage("Продолжительность не может превышать 24 часа.");
    }
}
