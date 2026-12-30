using FluentValidation;

using MediatR;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Common;
using PMS.Application.Features.Admin.Users.Common;
using PMS.Domain.Enums;

namespace PMS.Application.Features.Admin.Users.UpdateUserProfile;

/// <summary>
/// Команда изменения базового профиля пользователя администратором.
/// </summary>
/// <param name="UserId">Идентификатор пользователя.</param>
/// <param name="FirstName">Имя.</param>
/// <param name="LastName">Фамилия.</param>
/// <param name="Email">Email.</param>
public sealed record UpdateUserProfileCommand(
    Guid UserId,
    string FirstName,
    string LastName,
    string Email) : IRequest<Result<UserListItemResult>>;

/// <summary>Валидатор команды изменения профиля.</summary>
internal sealed class UpdateUserProfileCommandValidator
    : AbstractValidator<UpdateUserProfileCommand>
{
    /// <summary>Создаёт валидатор.</summary>
    public UpdateUserProfileCommandValidator()
    {
        RuleFor(x => x.UserId).NotEmpty().WithMessage("Идентификатор пользователя обязателен.");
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
    }
}

/// <summary>Обработчик команды изменения профиля.</summary>
internal sealed class UpdateUserProfileCommandHandler
    : IRequestHandler<UpdateUserProfileCommand, Result<UserListItemResult>>
{
    private readonly IUserRepository _users;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>Создаёт обработчик.</summary>
    public UpdateUserProfileCommandHandler(
        IUserRepository users,
        IUnitOfWork unitOfWork)
    {
        _users = users;
        _unitOfWork = unitOfWork;
    }

    /// <inheritdoc />
    public async Task<Result<UserListItemResult>> Handle(
        UpdateUserProfileCommand request, CancellationToken cancellationToken)
    {
        var user = await _users.GetByIdAsync(request.UserId, cancellationToken);
        if (user is null)
            return Result<UserListItemResult>.Fail(Errors.NotFound("Пользователь не найден."));

        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        if (!string.Equals(user.Email, normalizedEmail, StringComparison.OrdinalIgnoreCase))
        {
            if (await _users.EmailExistsAsync(normalizedEmail, cancellationToken))
                return Result<UserListItemResult>.Fail(
                    Errors.Conflict("Пользователь с таким email уже существует."));
        }

        user.UpdateProfile(request.FirstName, request.LastName, normalizedEmail);

        _users.Update(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<UserListItemResult>.Success(UserListItemResult.From(user));
    }
}
