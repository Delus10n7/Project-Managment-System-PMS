using MediatR;

using PMS.Application.Common;
using PMS.Application.Features.WorkTasks.Common;

namespace PMS.Application.Features.WorkTasks.AssignWorkTask;

/// <summary>
/// Команда назначения или снятия исполнителя задачи.
/// Доступна только ролям <c>Administrator</c> и <c>ProjectManager</c>.
/// </summary>
/// <param name="WorkTaskId">Идентификатор задачи.</param>
/// <param name="AssigneeId">Идентификатор исполнителя или <c>null</c>, чтобы снять назначение.</param>
public sealed record AssignWorkTaskCommand(
    Guid WorkTaskId,
    Guid? AssigneeId) : IRequest<Result<WorkTaskResult>>;
