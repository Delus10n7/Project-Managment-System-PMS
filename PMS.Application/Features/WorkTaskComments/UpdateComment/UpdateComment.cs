using FluentValidation;

using MediatR;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Abstractions.Services;
using PMS.Application.Common;
using PMS.Application.Features.WorkTaskComments.Common;
using PMS.Domain.Enums;

namespace PMS.Application.Features.WorkTaskComments.UpdateComment;

/// <summary>
/// Команда изменения текста комментария.
/// Доступна автору комментария (или Administrator).
/// </summary>
/// <param name="CommentId">Идентификатор комментария.</param>
/// <param name="Content">Новый текст.</param>
public sealed record UpdateCommentCommand(Guid CommentId, string Content)
    : IRequest<Result<WorkTaskCommentResult>>;

/// <summary>Валидатор команды изменения комментария.</summary>
internal sealed class UpdateCommentCommandValidator : AbstractValidator<UpdateCommentCommand>
{
    /// <summary>Создаёт валидатор.</summary>
    public UpdateCommentCommandValidator()
    {
        RuleFor(x => x.CommentId).NotEmpty().WithMessage("Идентификатор комментария обязателен.");
        RuleFor(x => x.Content)
            .NotEmpty().WithMessage("Комментарий не может быть пустым.")
            .MaximumLength(4000).WithMessage("Комментарий не должен превышать 4000 символов.");
    }
}

/// <summary>Обработчик команды изменения комментария.</summary>
internal sealed class UpdateCommentCommandHandler
    : IRequestHandler<UpdateCommentCommand, Result<WorkTaskCommentResult>>
{
    private readonly IWorkTaskCommentRepository _comments;
    private readonly ICurrentUserService _currentUser;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>Создаёт обработчик.</summary>
    public UpdateCommentCommandHandler(
        IWorkTaskCommentRepository comments,
        ICurrentUserService currentUser,
        IUnitOfWork unitOfWork)
    {
        _comments = comments;
        _currentUser = currentUser;
        _unitOfWork = unitOfWork;
    }

    /// <inheritdoc />
    public async Task<Result<WorkTaskCommentResult>> Handle(
        UpdateCommentCommand request, CancellationToken cancellationToken)
    {
        if (!_currentUser.IsAuthenticated || _currentUser.UserId == Guid.Empty)
            return Result<WorkTaskCommentResult>.Fail(
                Errors.Unauthorized("Пользователь не аутентифицирован."));

        var comment = await _comments.GetByIdWithAuthorAsync(request.CommentId, cancellationToken);
        if (comment is null)
            return Result<WorkTaskCommentResult>.Fail(Errors.NotFound("Комментарий не найден."));

        var isAdmin = _currentUser.Role == UserRole.Administrator;
        if (comment.AuthorId != _currentUser.UserId && !isAdmin)
            return Result<WorkTaskCommentResult>.Fail(
                Errors.Forbidden("Нельзя изменить чужой комментарий."));

        comment.UpdateContent(request.Content);

        _comments.Update(comment);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<WorkTaskCommentResult>.Success(WorkTaskCommentResult.From(comment));
    }
}
