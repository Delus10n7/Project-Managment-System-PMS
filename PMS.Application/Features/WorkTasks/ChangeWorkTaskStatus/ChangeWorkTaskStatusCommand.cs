using MediatR;

using PMS.Application.Common;
using PMS.Application.Features.WorkTasks.Common;
using PMS.Domain.Enums;

namespace PMS.Application.Features.WorkTasks.ChangeWorkTaskStatus;

/// <summary>
/// Команда изменения статуса рабочей задачи.
/// Руководитель/Администратор может изменить статус любой задачи;
/// сотрудник — только задачи, назначенной ему (проверяется в хендлере).
/// </summary>
/// <param name="WorkTaskId">Идентификатор задачи.</param>
/// <param name="NewStatus">Новый статус.</param>
public sealed record ChangeWorkTaskStatusCommand(
    Guid WorkTaskId,
    WorkTaskStatus NewStatus) : IRequest<Result<WorkTaskResult>>;
