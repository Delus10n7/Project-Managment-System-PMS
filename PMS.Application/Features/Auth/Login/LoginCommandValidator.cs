using FluentValidation;

namespace PMS.Application.Features.Auth.Login;

/// <summary>Валидатор команды входа.</summary>
internal sealed class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    /// <summary>Создаёт валидатор с правилами.</summary>
    public LoginCommandValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email обязателен.")
            .EmailAddress().WithMessage("Email имеет неверный формат.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Пароль обязателен.");
    }
}
