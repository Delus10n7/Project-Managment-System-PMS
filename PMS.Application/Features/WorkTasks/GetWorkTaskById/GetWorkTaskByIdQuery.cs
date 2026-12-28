using MediatR;

using PMS.Application.Common;
using PMS.Application.Features.WorkTasks.Common;

namespace PMS.Application.Features.WorkTasks.GetWorkTaskById;

/// <summary>
/// Запрос рабочей задачи по идентификатору.
/// </summary>
/// <param name="WorkTaskId">Идентификатор задачи.</param>
public sealed record GetWorkTaskByIdQuery(Guid WorkTaskId)
    : IRequest<Result<WorkTaskResult>>;
