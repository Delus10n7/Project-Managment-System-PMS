using MediatR;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Common;
using PMS.Application.Features.Sprints.Common;

namespace PMS.Application.Features.Sprints.CompleteSprint;

/// <summary>Команда завершения спринта (<c>Active → Completed</c>).</summary>
/// <param name="SprintId">Идентификатор спринта.</param>
public sealed record CompleteSprintCommand(Guid SprintId) : IRequest<Result<SprintResult>>;

/// <summary>Обработчик команды завершения спринта.</summary>
internal sealed class CompleteSprintCommandHandler
    : IRequestHandler<CompleteSprintCommand, Result<SprintResult>>
{
    private readonly ISprintRepository _sprints;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>Создаёт обработчик.</summary>
    public CompleteSprintCommandHandler(
        ISprintRepository sprints,
        IUnitOfWork unitOfWork)
    {
        _sprints = sprints;
        _unitOfWork = unitOfWork;
    }

    /// <inheritdoc />
    public async Task<Result<SprintResult>> Handle(
        CompleteSprintCommand request, CancellationToken cancellationToken)
    {
        var sprint = await _sprints.GetByIdAsync(request.SprintId, cancellationToken);
        if (sprint is null)
            return Result<SprintResult>.Fail(Errors.NotFound("Спринт не найден."));

        try
        {
            sprint.Complete();
        }
        catch (InvalidOperationException ex)
        {
            return Result<SprintResult>.Fail(Errors.Conflict(ex.Message));
        }

        _sprints.Update(sprint);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<SprintResult>.Success(SprintResult.From(sprint));
    }
}
