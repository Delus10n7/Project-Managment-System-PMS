using FluentValidation;

using MediatR;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Common;
using PMS.Application.Features.Positions.Common;

namespace PMS.Application.Features.Positions.UpdatePosition;

/// <summary>Команда изменения должности.</summary>
/// <param name="PositionId">Идентификатор должности.</param>
/// <param name="Name">Название.</param>
/// <param name="Description">Описание.</param>
/// <param name="DefaultHourlyRate">Ставка по умолчанию.</param>
public sealed record UpdatePositionCommand(
    Guid PositionId,
    string Name,
    string? Description,
    decimal? DefaultHourlyRate) : IRequest<Result<PositionResult>>;

/// <summary>Валидатор команды изменения должности.</summary>
internal sealed class UpdatePositionCommandValidator : AbstractValidator<UpdatePositionCommand>
{
    /// <summary>Создаёт валидатор.</summary>
    public UpdatePositionCommandValidator()
    {
        RuleFor(x => x.PositionId).NotEmpty().WithMessage("Идентификатор должности обязателен.");
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Название должности обязательно.")
            .MaximumLength(100).WithMessage("Название не должно превышать 100 символов.");
        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("Описание не должно превышать 500 символов.");
        RuleFor(x => x.DefaultHourlyRate)
            .GreaterThanOrEqualTo(0).WithMessage("Ставка не может быть отрицательной.")
            .When(x => x.DefaultHourlyRate.HasValue);
    }
}

/// <summary>Обработчик команды изменения должности.</summary>
internal sealed class UpdatePositionCommandHandler
    : IRequestHandler<UpdatePositionCommand, Result<PositionResult>>
{
    private readonly IPositionRepository _positions;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>Создаёт обработчик.</summary>
    public UpdatePositionCommandHandler(
        IPositionRepository positions,
        IUnitOfWork unitOfWork)
    {
        _positions = positions;
        _unitOfWork = unitOfWork;
    }

    /// <inheritdoc />
    public async Task<Result<PositionResult>> Handle(
        UpdatePositionCommand request, CancellationToken cancellationToken)
    {
        var position = await _positions.GetByIdAsync(request.PositionId, cancellationToken);
        if (position is null)
            return Result<PositionResult>.Fail(Errors.NotFound("Должность не найдена."));

        position.Update(request.Name, request.Description);
        position.SetDefaultHourlyRate(request.DefaultHourlyRate);

        _positions.Update(position);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<PositionResult>.Success(PositionResult.From(position));
    }
}
