using MediatR;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Common;
using PMS.Application.Features.Positions.Common;

namespace PMS.Application.Features.Positions.SetPositionActive;

/// <summary>Команда смены активности должности.</summary>
/// <param name="PositionId">Идентификатор должности.</param>
/// <param name="IsActive">Новое состояние.</param>
public sealed record SetPositionActiveCommand(Guid PositionId, bool IsActive)
    : IRequest<Result<PositionResult>>;

/// <summary>Обработчик команды смены активности должности.</summary>
internal sealed class SetPositionActiveCommandHandler
    : IRequestHandler<SetPositionActiveCommand, Result<PositionResult>>
{
    private readonly IPositionRepository _positions;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>Создаёт обработчик.</summary>
    public SetPositionActiveCommandHandler(
        IPositionRepository positions,
        IUnitOfWork unitOfWork)
    {
        _positions = positions;
        _unitOfWork = unitOfWork;
    }

    /// <inheritdoc />
    public async Task<Result<PositionResult>> Handle(
        SetPositionActiveCommand request, CancellationToken cancellationToken)
    {
        var position = await _positions.GetByIdAsync(request.PositionId, cancellationToken);
        if (position is null)
            return Result<PositionResult>.Fail(Errors.NotFound("Должность не найдена."));

        position.SetActive(request.IsActive);

        _positions.Update(position);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<PositionResult>.Success(PositionResult.From(position));
    }
}
