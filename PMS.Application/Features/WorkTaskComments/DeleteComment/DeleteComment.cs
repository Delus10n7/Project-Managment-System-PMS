using MediatR;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Abstractions.Services;
using PMS.Application.Common;
using PMS.Domain.Enums;

namespace PMS.Application.Features.WorkTaskComments.DeleteComment;

/// <summary>
/// Команда удаления комментария.
/// Доступна автору или Administrator. Жёсткое удаление — комментарии не
/// имеют дочерних сущностей и не влияют на другие данные.
/// </summary>
/// <param name="CommentId">Идентификатор комментария.</param>
public sealed record DeleteCommentCommand(Guid CommentId) : IRequest<Result<bool>>;

/// <summary>Обработчик команды удаления комментария.</summary>
internal sealed class DeleteCommentCommandHandler
    : IRequestHandler<DeleteCommentCommand, Result<bool>>
{
    private readonly IWorkTaskCommentRepository _comments;
    private readonly ICurrentUserService _currentUser;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>Создаёт обработчик.</summary>
    public DeleteCommentCommandHandler(
        IWorkTaskCommentRepository comments,
        ICurrentUserService currentUser,
        IUnitOfWork unitOfWork)
    {
        _comments = comments;
        _currentUser = currentUser;
        _unitOfWork = unitOfWork;
    }

    /// <inheritdoc />
    public async Task<Result<bool>> Handle(
        DeleteCommentCommand request, CancellationToken cancellationToken)
    {
        if (!_currentUser.IsAuthenticated || _currentUser.UserId == Guid.Empty)
            return Result<bool>.Fail(Errors.Unauthorized("Пользователь не аутентифицирован."));

        var comment = await _comments.GetByIdWithAuthorAsync(request.CommentId, cancellationToken);
        if (comment is null)
            return Result<bool>.Fail(Errors.NotFound("Комментарий не найден."));

        var isAdmin = _currentUser.Role == UserRole.Administrator;
        if (comment.AuthorId != _currentUser.UserId && !isAdmin)
            return Result<bool>.Fail(Errors.Forbidden("Нельзя удалить чужой комментарий."));

        _comments.Remove(comment);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<bool>.Success(true);
    }
}
