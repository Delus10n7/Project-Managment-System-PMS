using MediatR;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Common;
using PMS.Application.Features.WorkTaskTypes.Common;

namespace PMS.Application.Features.WorkTaskTypes.SetWorkTaskTypeActive;

/// <summary>Команда смены активности типа задачи.</summary>
/// <param name="WorkTaskTypeId">Идентификатор типа.</param>
/// <param name="IsActive">Новое состояние.</param>
public sealed record SetWorkTaskTypeActiveCommand(Guid WorkTaskTypeId, bool IsActive)
    : IRequest<Result<WorkTaskTypeResult>>;

/// <summary>Обработчик команды смены активности типа задачи.</summary>
internal sealed class SetWorkTaskTypeActiveCommandHandler
    : IRequestHandler<SetWorkTaskTypeActiveCommand, Result<WorkTaskTypeResult>>
{
    private readonly IWorkTaskTypeRepository _types;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>Создаёт обработчик.</summary>
    public SetWorkTaskTypeActiveCommandHandler(
        IWorkTaskTypeRepository types,
        IUnitOfWork unitOfWork)
    {
        _types = types;
        _unitOfWork = unitOfWork;
    }

    /// <inheritdoc />
    public async Task<Result<WorkTaskTypeResult>> Handle(
        SetWorkTaskTypeActiveCommand request, CancellationToken cancellationToken)
    {
        var type = await _types.GetByIdAsync(request.WorkTaskTypeId, cancellationToken);
        if (type is null)
            return Result<WorkTaskTypeResult>.Fail(Errors.NotFound("Тип задачи не найден."));

        type.SetActive(request.IsActive);

        _types.Update(type);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<WorkTaskTypeResult>.Success(WorkTaskTypeResult.From(type));
    }
}
