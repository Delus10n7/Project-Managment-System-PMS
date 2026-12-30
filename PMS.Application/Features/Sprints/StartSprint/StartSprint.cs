using MediatR;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Common;
using PMS.Application.Features.Sprints.Common;

namespace PMS.Application.Features.Sprints.StartSprint;

/// <summary>Команда запуска спринта (<c>Planned → Active</c>).</summary>
/// <param name="SprintId">Идентификатор спринта.</param>
public sealed record StartSprintCommand(Guid SprintId) : IRequest<Result<SprintResult>>;

/// <summary>Обработчик команды запуска спринта.</summary>
internal sealed class StartSprintCommandHandler
    : IRequestHandler<StartSprintCommand, Result<SprintResult>>
{
    private readonly ISprintRepository _sprints;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>Создаёт обработчик.</summary>
    public StartSprintCommandHandler(
        ISprintRepository sprints,
        IUnitOfWork unitOfWork)
    {
        _sprints = sprints;
        _unitOfWork = unitOfWork;
    }

    /// <inheritdoc />
    public async Task<Result<SprintResult>> Handle(
        StartSprintCommand request, CancellationToken cancellationToken)
    {
        var sprint = await _sprints.GetByIdAsync(request.SprintId, cancellationToken);
        if (sprint is null)
            return Result<SprintResult>.Fail(Errors.NotFound("Спринт не найден."));

        try
        {
            sprint.Start();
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
