using FluentValidation;

using MediatR;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Common;
using PMS.Application.Features.WorkTaskDependencies.Common;
using PMS.Domain.Entities;

namespace PMS.Application.Features.WorkTaskDependencies.AddDependency;

/// <summary>
/// Команда добавления зависимости: <paramref name="WorkTaskId"/> не может быть
/// начата до завершения <paramref name="DependsOnWorkTaskId"/>.
/// </summary>
/// <param name="WorkTaskId">Зависимая задача.</param>
/// <param name="DependsOnWorkTaskId">Задача, от которой зависит.</param>
public sealed record AddWorkTaskDependencyCommand(
    Guid WorkTaskId,
    Guid DependsOnWorkTaskId) : IRequest<Result<WorkTaskDependencyResult>>;

/// <summary>Валидатор команды добавления зависимости.</summary>
internal sealed class AddWorkTaskDependencyCommandValidator
    : AbstractValidator<AddWorkTaskDependencyCommand>
{
    /// <summary>Создаёт валидатор.</summary>
    public AddWorkTaskDependencyCommandValidator()
    {
        RuleFor(x => x.WorkTaskId)
            .NotEmpty().WithMessage("Идентификатор задачи обязателен.");
        RuleFor(x => x.DependsOnWorkTaskId)
            .NotEmpty().WithMessage("Идентификатор задачи-предшественника обязателен.");
        RuleFor(x => x)
            .Must(x => x.WorkTaskId != x.DependsOnWorkTaskId)
            .WithMessage("Задача не может зависеть от самой себя.");
    }
}

/// <summary>
/// Обработчик команды добавления зависимости.
/// Проверяет существование обеих задач, отсутствие дубля.
/// </summary>
/// <remarks>
/// Транзитивные циклы (A→B→C→A) на этом уровне не проверяются —
/// домен <see cref="WorkTask.AddDependency"/> ловит только прямые (A→A).
/// Для НИР это известное ограничение; при необходимости — рекурсивный
/// обход графа перед вставкой.
/// </remarks>
internal sealed class AddWorkTaskDependencyCommandHandler
    : IRequestHandler<AddWorkTaskDependencyCommand, Result<WorkTaskDependencyResult>>
{
    private readonly IWorkTaskRepository _tasks;
    private readonly IWorkTaskDependencyRepository _dependencies;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>Создаёт обработчик.</summary>
    public AddWorkTaskDependencyCommandHandler(
        IWorkTaskRepository tasks,
        IWorkTaskDependencyRepository dependencies,
        IUnitOfWork unitOfWork)
    {
        _tasks = tasks;
        _dependencies = dependencies;
        _unitOfWork = unitOfWork;
    }

    /// <inheritdoc />
    public async Task<Result<WorkTaskDependencyResult>> Handle(
        AddWorkTaskDependencyCommand request, CancellationToken cancellationToken)
    {
        if (request.WorkTaskId == request.DependsOnWorkTaskId)
            return Result<WorkTaskDependencyResult>.Fail(
                Errors.Validation("Задача не может зависеть от самой себя."));

        var workTask = await _tasks.GetByIdAsync(request.WorkTaskId, cancellationToken);
        if (workTask is null)
            return Result<WorkTaskDependencyResult>.Fail(Errors.NotFound("Задача не найдена."));

        var dependsOn = await _tasks.GetByIdAsync(
            request.DependsOnWorkTaskId, cancellationToken);
        if (dependsOn is null)
            return Result<WorkTaskDependencyResult>.Fail(
                Errors.NotFound("Задача-предшественник не найдена."));

        if (await _dependencies.ExistsAsync(
                request.WorkTaskId, request.DependsOnWorkTaskId, cancellationToken))
            return Result<WorkTaskDependencyResult>.Fail(
                Errors.Conflict("Такая зависимость уже существует."));

        var dependency = new WorkTaskDependency(
            request.WorkTaskId, request.DependsOnWorkTaskId);

        await _dependencies.AddAsync(dependency, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Заполняем навигации для DTO, чтобы не делать дополнительный запрос.
        // EF не отслеживает эти сущности как связанные (Add напрямую),
        // поэтому DTO формируем вручную из уже загруженных задач.
        return Result<WorkTaskDependencyResult>.Success(new WorkTaskDependencyResult(
            dependency.Id,
            workTask.Id,
            workTask.Title,
            dependsOn.Id,
            dependsOn.Title));
    }
}
