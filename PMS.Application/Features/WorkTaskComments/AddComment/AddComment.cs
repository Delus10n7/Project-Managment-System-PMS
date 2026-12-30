using FluentValidation;

using MediatR;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Abstractions.Services;
using PMS.Application.Common;
using PMS.Application.Features.WorkTaskComments.Common;
using PMS.Domain.Entities;

namespace PMS.Application.Features.WorkTaskComments.AddComment;

/// <summary>Команда добавления комментария к задаче.</summary>
/// <param name="WorkTaskId">Идентификатор задачи.</param>
/// <param name="Content">Текст комментария.</param>
public sealed record AddCommentCommand(Guid WorkTaskId, string Content)
    : IRequest<Result<WorkTaskCommentResult>>;

/// <summary>Валидатор команды добавления комментария.</summary>
internal sealed class AddCommentCommandValidator : AbstractValidator<AddCommentCommand>
{
    /// <summary>Создаёт валидатор.</summary>
    public AddCommentCommandValidator()
    {
        RuleFor(x => x.WorkTaskId).NotEmpty().WithMessage("Идентификатор задачи обязателен.");
        RuleFor(x => x.Content)
            .NotEmpty().WithMessage("Комментарий не может быть пустым.")
            .MaximumLength(4000).WithMessage("Комментарий не должен превышать 4000 символов.");
    }
}

/// <summary>Обработчик команды добавления комментария.</summary>
internal sealed class AddCommentCommandHandler
    : IRequestHandler<AddCommentCommand, Result<WorkTaskCommentResult>>
{
    private readonly IWorkTaskCommentRepository _comments;
    private readonly IWorkTaskRepository _tasks;
    private readonly ICurrentUserService _currentUser;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>Создаёт обработчик.</summary>
    public AddCommentCommandHandler(
        IWorkTaskCommentRepository comments,
        IWorkTaskRepository tasks,
        ICurrentUserService currentUser,
        IUnitOfWork unitOfWork)
    {
        _comments = comments;
        _tasks = tasks;
        _currentUser = currentUser;
        _unitOfWork = unitOfWork;
    }

    /// <inheritdoc />
    public async Task<Result<WorkTaskCommentResult>> Handle(
        AddCommentCommand request, CancellationToken cancellationToken)
    {
        if (!_currentUser.IsAuthenticated || _currentUser.UserId == Guid.Empty)
            return Result<WorkTaskCommentResult>.Fail(
                Errors.Unauthorized("Пользователь не аутентифицирован."));

        var task = await _tasks.GetByIdAsync(request.WorkTaskId, cancellationToken);
        if (task is null)
            return Result<WorkTaskCommentResult>.Fail(Errors.NotFound("Задача не найдена."));

        var comment = new WorkTaskComment(
            request.WorkTaskId, _currentUser.UserId, request.Content);

        await _comments.AddAsync(comment, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Комментарий только что создан в памяти — Author ещё не подгружен.
        // Возвращаем DTO с пустым AuthorFullName; клиент может перечитать список.
        return Result<WorkTaskCommentResult>.Success(WorkTaskCommentResult.From(comment));
    }
}
