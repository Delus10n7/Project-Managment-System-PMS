using FluentValidation;

namespace PMS.Application.Features.WorkTasks.ChangeWorkTaskStatus;

/// <summary>Валидатор команды изменения статуса задачи.</summary>
internal sealed class ChangeWorkTaskStatusCommandValidator
    : AbstractValidator<ChangeWorkTaskStatusCommand>
{
    /// <summary>Создаёт валидатор с правилами.</summary>
    public ChangeWorkTaskStatusCommandValidator()
    {
        RuleFor(x => x.WorkTaskId)
            .NotEmpty().WithMessage("Идентификатор задачи обязателен.");

        RuleFor(x => x.NewStatus)
            .IsInEnum().WithMessage("Некорректный статус задачи.");
    }
}
