using MediatR;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Common;
using PMS.Application.Features.WorkTaskComments.Common;

namespace PMS.Application.Features.WorkTaskComments.GetCommentsByTask;

/// <summary>Запрос списка комментариев задачи.</summary>
/// <param name="WorkTaskId">Идентификатор задачи.</param>
public sealed record GetCommentsByTaskQuery(Guid WorkTaskId)
    : IRequest<Result<IReadOnlyList<WorkTaskCommentResult>>>;

/// <summary>Обработчик запроса списка комментариев задачи.</summary>
internal sealed class GetCommentsByTaskQueryHandler
    : IRequestHandler<GetCommentsByTaskQuery, Result<IReadOnlyList<WorkTaskCommentResult>>>
{
    private readonly IWorkTaskCommentRepository _comments;
    private readonly IWorkTaskRepository _tasks;

    /// <summary>Создаёт обработчик.</summary>
    public GetCommentsByTaskQueryHandler(
        IWorkTaskCommentRepository comments,
        IWorkTaskRepository tasks)
    {
        _comments = comments;
        _tasks = tasks;
    }

    /// <inheritdoc />
    public async Task<Result<IReadOnlyList<WorkTaskCommentResult>>> Handle(
        GetCommentsByTaskQuery request, CancellationToken cancellationToken)
    {
        var task = await _tasks.GetByIdAsync(request.WorkTaskId, cancellationToken);
        if (task is null)
            return Result<IReadOnlyList<WorkTaskCommentResult>>.Fail(
                Errors.NotFound("Задача не найдена."));

        var comments = await _comments.GetByTaskAsync(request.WorkTaskId, cancellationToken);
        var result = comments.Select(WorkTaskCommentResult.From).ToList();
        return Result<IReadOnlyList<WorkTaskCommentResult>>.Success(result);
    }
}
