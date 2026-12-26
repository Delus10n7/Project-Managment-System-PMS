using FluentValidation;

namespace PMS.Application.Features.Auth.Register;

/// <summary>Валидатор команды регистрации.</summary>
internal sealed class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    /// <summary>Создаёт валидатор с правилами.</summary>
    public RegisterCommandValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("Имя обязательно.")
            .MaximumLength(100).WithMessage("Имя не должно превышать 100 символов.");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Фамилия обязательна.")
            .MaximumLength(100).WithMessage("Фамилия не должна превышать 100 символов.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email обязателен.")
            .EmailAddress().WithMessage("Email имеет неверный формат.")
            .MaximumLength(256).WithMessage("Email не должен превышать 256 символов.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Пароль обязателен.")
            .MinimumLength(8).WithMessage("Пароль должен содержать минимум 8 символов.")
            .MaximumLength(128).WithMessage("Пароль не должен превышать 128 символов.");
    }
}
