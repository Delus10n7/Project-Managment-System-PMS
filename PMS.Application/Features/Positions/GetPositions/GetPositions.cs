using MediatR;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Common;
using PMS.Application.Features.Positions.Common;

namespace PMS.Application.Features.Positions.GetPositions;

/// <summary>Запрос списка должностей.</summary>
/// <param name="IncludeInactive">Включать неактивные.</param>
public sealed record GetPositionsQuery(bool IncludeInactive = false)
    : IRequest<Result<IReadOnlyList<PositionResult>>>;

/// <summary>Обработчик запроса списка должностей.</summary>
internal sealed class GetPositionsQueryHandler
    : IRequestHandler<GetPositionsQuery, Result<IReadOnlyList<PositionResult>>>
{
    private readonly IPositionRepository _positions;

    /// <summary>Создаёт обработчик.</summary>
    public GetPositionsQueryHandler(IPositionRepository positions)
    {
        ArgumentNullException.ThrowIfNull(positions);
        _positions = positions;
    }

    /// <inheritdoc />
    public async Task<Result<IReadOnlyList<PositionResult>>> Handle(
        GetPositionsQuery request, CancellationToken cancellationToken)
    {
        var positions = await _positions.GetAllAsync(request.IncludeInactive, cancellationToken);
        var result = positions.Select(PositionResult.From).ToList();
        return Result<IReadOnlyList<PositionResult>>.Success(result);
    }
}
