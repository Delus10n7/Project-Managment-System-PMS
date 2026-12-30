using FluentValidation;

using MediatR;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Common;
using PMS.Application.Features.WorkTaskTypes.Common;

namespace PMS.Application.Features.WorkTaskTypes.UpdateWorkTaskType;

/// <summary>Команда изменения типа задачи.</summary>
/// <param name="WorkTaskTypeId">Идентификатор типа.</param>
/// <param name="Name">Название.</param>
/// <param name="Description">Описание.</param>
public sealed record UpdateWorkTaskTypeCommand(
    Guid WorkTaskTypeId,
    string Name,
    string? Description) : IRequest<Result<WorkTaskTypeResult>>;

/// <summary>Валидатор команды изменения типа задачи.</summary>
internal sealed class UpdateWorkTaskTypeCommandValidator
    : AbstractValidator<UpdateWorkTaskTypeCommand>
{
    /// <summary>Создаёт валидатор.</summary>
    public UpdateWorkTaskTypeCommandValidator()
    {
        RuleFor(x => x.WorkTaskTypeId).NotEmpty().WithMessage("Идентификатор типа обязателен.");
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Название типа обязательно.")
            .MaximumLength(100).WithMessage("Название не должно превышать 100 символов.");
        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("Описание не должно превышать 500 символов.");
    }
}

/// <summary>Обработчик команды изменения типа задачи.</summary>
internal sealed class UpdateWorkTaskTypeCommandHandler
    : IRequestHandler<UpdateWorkTaskTypeCommand, Result<WorkTaskTypeResult>>
{
    private readonly IWorkTaskTypeRepository _types;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>Создаёт обработчик.</summary>
    public UpdateWorkTaskTypeCommandHandler(
        IWorkTaskTypeRepository types,
        IUnitOfWork unitOfWork)
    {
        _types = types;
        _unitOfWork = unitOfWork;
    }

    /// <inheritdoc />
    public async Task<Result<WorkTaskTypeResult>> Handle(
        UpdateWorkTaskTypeCommand request, CancellationToken cancellationToken)
    {
        var type = await _types.GetByIdAsync(request.WorkTaskTypeId, cancellationToken);
        if (type is null)
            return Result<WorkTaskTypeResult>.Fail(Errors.NotFound("Тип задачи не найден."));

        type.Update(request.Name, request.Description);

        _types.Update(type);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<WorkTaskTypeResult>.Success(WorkTaskTypeResult.From(type));
    }
}
