using MediatR;

using PMS.Application.Common;
using PMS.Application.Features.WorkTasks.Common;

namespace PMS.Application.Features.WorkTasks.GetMyTasks;

/// <summary>
/// Запрос задач, назначенных текущему пользователю.
/// </summary>
public sealed record GetMyTasksQuery()
    : IRequest<Result<IReadOnlyList<WorkTaskResult>>>;
