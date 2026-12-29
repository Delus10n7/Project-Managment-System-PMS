using FluentValidation;

namespace PMS.Application.Features.Timesheets.RejectTimesheet;

/// <summary>Валидатор команды отклонения табеля.</summary>
internal sealed class RejectTimesheetCommandValidator
    : AbstractValidator<RejectTimesheetCommand>
{
    /// <summary>Создаёт валидатор с правилами.</summary>
    public RejectTimesheetCommandValidator()
    {
        RuleFor(x => x.TimesheetId)
            .NotEmpty().WithMessage("Идентификатор табеля обязателен.");

        RuleFor(x => x.Reason)
            .NotEmpty().WithMessage("Укажите причину отклонения.")
            .MaximumLength(2000).WithMessage("Причина отклонения не должна превышать 2000 символов.");
    }
}
