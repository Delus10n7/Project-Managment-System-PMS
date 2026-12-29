using FluentValidation;

namespace PMS.Application.Features.Timesheets.CreateTimesheet;

/// <summary>Валидатор команды создания табеля.</summary>
internal sealed class CreateTimesheetCommandValidator
    : AbstractValidator<CreateTimesheetCommand>
{
    /// <summary>Создаёт валидатор с правилами.</summary>
    public CreateTimesheetCommandValidator()
    {
        RuleFor(x => x.WeekEnd)
            .GreaterThanOrEqualTo(x => x.WeekStart)
            .WithMessage("Окончание периода не может быть раньше начала.");

        RuleFor(x => x)
            .Must(x => x.WeekEnd.DayNumber - x.WeekStart.DayNumber <= 6)
            .WithMessage("Период табеля не должен превышать 7 дней.");
    }
}
