using FluentValidation;

using MediatR;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Common;
using PMS.Application.Features.Sprints.Common;

namespace PMS.Application.Features.Sprints.UpdateSprint;

/// <summary>Команда изменения параметров спринта.</summary>
/// <param name="SprintId">Идентификатор спринта.</param>
/// <param name="Name">Название.</param>
/// <param name="StartDate">Дата начала.</param>
/// <param name="EndDate">Дата окончания.</param>
/// <param name="Goal">Цель.</param>
public sealed record UpdateSprintCommand(
    Guid SprintId,
    string Name,
    DateOnly StartDate,
    DateOnly EndDate,
    string? Goal) : IRequest<Result<SprintResult>>;

/// <summary>Валидатор команды изменения спринта.</summary>
internal sealed class UpdateSprintCommandValidator : AbstractValidator<UpdateSprintCommand>
{
    /// <summary>Создаёт валидатор.</summary>
    public UpdateSprintCommandValidator()
    {
        RuleFor(x => x.SprintId).NotEmpty().WithMessage("Идентификатор спринта обязателен.");
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Название спринта обязательно.")
            .MaximumLength(200).WithMessage("Название не должно превышать 200 символов.");
        RuleFor(x => x.EndDate)
            .GreaterThanOrEqualTo(x => x.StartDate)
            .WithMessage("Дата окончания не может быть раньше даты начала.");
        RuleFor(x => x.Goal)
            .MaximumLength(2000).WithMessage("Цель не должна превышать 2000 символов.");
    }
}

/// <summary>Обработчик команды изменения спринта.</summary>
internal sealed class UpdateSprintCommandHandler
    : IRequestHandler<UpdateSprintCommand, Result<SprintResult>>
{
    private readonly ISprintRepository _sprints;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>Создаёт обработчик.</summary>
    public UpdateSprintCommandHandler(
        ISprintRepository sprints,
        IUnitOfWork unitOfWork)
    {
        _sprints = sprints;
        _unitOfWork = unitOfWork;
    }

    /// <inheritdoc />
    public async Task<Result<SprintResult>> Handle(
        UpdateSprintCommand request, CancellationToken cancellationToken)
    {
        var sprint = await _sprints.GetByIdAsync(request.SprintId, cancellationToken);
        if (sprint is null)
            return Result<SprintResult>.Fail(Errors.NotFound("Спринт не найден."));

        sprint.UpdateDetails(request.Name, request.StartDate, request.EndDate, request.Goal);

        _sprints.Update(sprint);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<SprintResult>.Success(SprintResult.From(sprint));
    }
}
