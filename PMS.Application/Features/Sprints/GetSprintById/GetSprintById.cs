using MediatR;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Common;
using PMS.Application.Features.Sprints.Common;

namespace PMS.Application.Features.Sprints.GetSprintById;

/// <summary>Запрос спринта по идентификатору.</summary>
/// <param name="SprintId">Идентификатор спринта.</param>
public sealed record GetSprintByIdQuery(Guid SprintId) : IRequest<Result<SprintResult>>;

/// <summary>Обработчик запроса спринта по идентификатору.</summary>
internal sealed class GetSprintByIdQueryHandler
    : IRequestHandler<GetSprintByIdQuery, Result<SprintResult>>
{
    private readonly ISprintRepository _sprints;

    /// <summary>Создаёт обработчик.</summary>
    public GetSprintByIdQueryHandler(ISprintRepository sprints)
    {
        _sprints = sprints;
    }

    /// <inheritdoc />
    public async Task<Result<SprintResult>> Handle(
        GetSprintByIdQuery request, CancellationToken cancellationToken)
    {
        var sprint = await _sprints.GetByIdAsync(request.SprintId, cancellationToken);
        if (sprint is null)
            return Result<SprintResult>.Fail(Errors.NotFound("Спринт не найден."));

        return Result<SprintResult>.Success(SprintResult.From(sprint));
    }
}
