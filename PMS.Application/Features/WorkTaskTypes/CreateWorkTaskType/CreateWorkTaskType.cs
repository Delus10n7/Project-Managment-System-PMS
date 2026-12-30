using FluentValidation;

using MediatR;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Common;
using PMS.Application.Features.WorkTaskTypes.Common;
using PMS.Domain.Entities;

namespace PMS.Application.Features.WorkTaskTypes.CreateWorkTaskType;

/// <summary>Команда создания типа задачи.</summary>
/// <param name="Name">Название.</param>
/// <param name="Description">Описание.</param>
public sealed record CreateWorkTaskTypeCommand(string Name, string? Description = null)
    : IRequest<Result<WorkTaskTypeResult>>;

/// <summary>Валидатор команды создания типа задачи.</summary>
internal sealed class CreateWorkTaskTypeCommandValidator
    : AbstractValidator<CreateWorkTaskTypeCommand>
{
    /// <summary>Создаёт валидатор.</summary>
    public CreateWorkTaskTypeCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Название типа обязательно.")
            .MaximumLength(100).WithMessage("Название не должно превышать 100 символов.");
        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("Описание не должно превышать 500 символов.");
    }
}

/// <summary>Обработчик команды создания типа задачи.</summary>
internal sealed class CreateWorkTaskTypeCommandHandler
    : IRequestHandler<CreateWorkTaskTypeCommand, Result<WorkTaskTypeResult>>
{
    private readonly IWorkTaskTypeRepository _types;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>Создаёт обработчик.</summary>
    public CreateWorkTaskTypeCommandHandler(
        IWorkTaskTypeRepository types,
        IUnitOfWork unitOfWork)
    {
        _types = types;
        _unitOfWork = unitOfWork;
    }

    /// <inheritdoc />
    public async Task<Result<WorkTaskTypeResult>> Handle(
        CreateWorkTaskTypeCommand request, CancellationToken cancellationToken)
    {
        var type = new WorkTaskType(request.Name, request.Description);
        await _types.AddAsync(type, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<WorkTaskTypeResult>.Success(WorkTaskTypeResult.From(type));
    }
}
