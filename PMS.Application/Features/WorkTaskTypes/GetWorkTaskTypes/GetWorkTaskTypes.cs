using MediatR;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Common;
using PMS.Application.Features.WorkTaskTypes.Common;

namespace PMS.Application.Features.WorkTaskTypes.GetWorkTaskTypes;

/// <summary>Запрос списка типов рабочих задач.</summary>
/// <param name="IncludeInactive">Включать неактивные.</param>
public sealed record GetWorkTaskTypesQuery(bool IncludeInactive = false)
    : IRequest<Result<IReadOnlyList<WorkTaskTypeResult>>>;

/// <summary>Обработчик запроса списка типов задач.</summary>
internal sealed class GetWorkTaskTypesQueryHandler
    : IRequestHandler<GetWorkTaskTypesQuery, Result<IReadOnlyList<WorkTaskTypeResult>>>
{
    private readonly IWorkTaskTypeRepository _types;

    /// <summary>Создаёт обработчик.</summary>
    public GetWorkTaskTypesQueryHandler(IWorkTaskTypeRepository types)
    {
        ArgumentNullException.ThrowIfNull(types);
        _types = types;
    }

    /// <inheritdoc />
    public async Task<Result<IReadOnlyList<WorkTaskTypeResult>>> Handle(
        GetWorkTaskTypesQuery request, CancellationToken cancellationToken)
    {
        var types = await _types.GetAllAsync(request.IncludeInactive, cancellationToken);
        var result = types.Select(WorkTaskTypeResult.From).ToList();
        return Result<IReadOnlyList<WorkTaskTypeResult>>.Success(result);
    }
}
