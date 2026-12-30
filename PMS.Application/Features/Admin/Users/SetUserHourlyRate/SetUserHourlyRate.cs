using FluentValidation;

using MediatR;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Common;
using PMS.Application.Features.Admin.Users.Common;

namespace PMS.Application.Features.Admin.Users.SetUserHourlyRate;

/// <summary>
/// Команда установки стоимости часа пользователя.
/// </summary>
/// <param name="UserId">Идентификатор пользователя.</param>
/// <param name="HourlyRate">Ставка или <c>null</c> для сброса.</param>
public sealed record SetUserHourlyRateCommand(Guid UserId, decimal? HourlyRate)
    : IRequest<Result<UserListItemResult>>;

/// <summary>Валидатор команды установки ставки.</summary>
internal sealed class SetUserHourlyRateCommandValidator
    : AbstractValidator<SetUserHourlyRateCommand>
{
    /// <summary>Создаёт валидатор.</summary>
    public SetUserHourlyRateCommandValidator()
    {
        RuleFor(x => x.UserId).NotEmpty().WithMessage("Идентификатор пользователя обязателен.");
        RuleFor(x => x.HourlyRate)
            .GreaterThanOrEqualTo(0).WithMessage("Стоимость часа не может быть отрицательной.")
            .When(x => x.HourlyRate.HasValue);
    }
}

/// <summary>Обработчик команды установки ставки.</summary>
internal sealed class SetUserHourlyRateCommandHandler
    : IRequestHandler<SetUserHourlyRateCommand, Result<UserListItemResult>>
{
    private readonly IUserRepository _users;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>Создаёт обработчик.</summary>
    public SetUserHourlyRateCommandHandler(
        IUserRepository users,
        IUnitOfWork unitOfWork)
    {
        _users = users;
        _unitOfWork = unitOfWork;
    }

    /// <inheritdoc />
    public async Task<Result<UserListItemResult>> Handle(
        SetUserHourlyRateCommand request, CancellationToken cancellationToken)
    {
        var user = await _users.GetByIdAsync(request.UserId, cancellationToken);
        if (user is null)
            return Result<UserListItemResult>.Fail(Errors.NotFound("Пользователь не найден."));

        user.SetHourlyRate(request.HourlyRate);

        _users.Update(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<UserListItemResult>.Success(UserListItemResult.From(user));
    }
}
