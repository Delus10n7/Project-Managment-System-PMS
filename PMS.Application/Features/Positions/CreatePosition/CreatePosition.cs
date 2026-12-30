using FluentValidation;

using MediatR;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Common;
using PMS.Application.Features.Positions.Common;
using PMS.Domain.Entities;

namespace PMS.Application.Features.Positions.CreatePosition;

/// <summary>Команда создания должности.</summary>
/// <param name="Name">Название.</param>
/// <param name="Description">Описание.</param>
/// <param name="DefaultHourlyRate">Ставка по умолчанию.</param>
public sealed record CreatePositionCommand(
    string Name,
    string? Description = null,
    decimal? DefaultHourlyRate = null) : IRequest<Result<PositionResult>>;

/// <summary>Валидатор команды создания должности.</summary>
internal sealed class CreatePositionCommandValidator : AbstractValidator<CreatePositionCommand>
{
    /// <summary>Создаёт валидатор.</summary>
    public CreatePositionCommandValidator()
    {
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

/// <summary>Обработчик команды создания должности.</summary>
internal sealed class CreatePositionCommandHandler
    : IRequestHandler<CreatePositionCommand, Result<PositionResult>>
{
    private readonly IPositionRepository _positions;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>Создаёт обработчик.</summary>
    public CreatePositionCommandHandler(
        IPositionRepository positions,
        IUnitOfWork unitOfWork)
    {
        _positions = positions;
        _unitOfWork = unitOfWork;
    }

    /// <inheritdoc />
    public async Task<Result<PositionResult>> Handle(
        CreatePositionCommand request, CancellationToken cancellationToken)
    {
        var position = new Position(request.Name, request.Description);
        if (request.DefaultHourlyRate.HasValue)
            position.SetDefaultHourlyRate(request.DefaultHourlyRate);

        await _positions.AddAsync(position, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<PositionResult>.Success(PositionResult.From(position));
    }
}
