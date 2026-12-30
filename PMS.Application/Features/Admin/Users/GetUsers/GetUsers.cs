using MediatR;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Common;
using PMS.Application.Features.Admin.Users.Common;
using PMS.Domain.Enums;

namespace PMS.Application.Features.Admin.Users.GetUsers;

/// <summary>
/// Запрос страницы пользователей (административная панель).
/// </summary>
/// <param name="Search">Подстрока поиска по имени/фамилии/email.</param>
/// <param name="Role">Фильтр по роли.</param>
/// <param name="IsActive">Фильтр по активности.</param>
/// <param name="Page">Номер страницы (с 1).</param>
/// <param name="PageSize">Размер страницы (1..200).</param>
public sealed record GetUsersQuery(
    string? Search = null,
    UserRole? Role = null,
    bool? IsActive = null,
    int Page = 1,
    int PageSize = 50) : IRequest<Result<PagedResult<UserListItemResult>>>;

/// <summary>Обработчик запроса списка пользователей.</summary>
internal sealed class GetUsersQueryHandler
    : IRequestHandler<GetUsersQuery, Result<PagedResult<UserListItemResult>>>
{
    private const int MaxPageSize = 200;
    private readonly IUserRepository _users;

    /// <summary>Создаёт обработчик.</summary>
    /// <param name="users">Репозиторий пользователей.</param>
    public GetUsersQueryHandler(IUserRepository users)
    {
        ArgumentNullException.ThrowIfNull(users);
        _users = users;
    }

    /// <inheritdoc />
    public async Task<Result<PagedResult<UserListItemResult>>> Handle(
        GetUsersQuery request, CancellationToken cancellationToken)
    {
        if (request.Page < 1)
            return Result<PagedResult<UserListItemResult>>.Fail(
                Errors.Validation("Номер страницы должен быть не меньше 1."));
        if (request.PageSize < 1 || request.PageSize > MaxPageSize)
            return Result<PagedResult<UserListItemResult>>.Fail(
                Errors.Validation($"Размер страницы должен быть от 1 до {MaxPageSize}."));

        var page = await _users.GetPagedAsync(
            request.Search, request.Role, request.IsActive,
            request.Page, request.PageSize, cancellationToken);

        var items = page.Items.Select(UserListItemResult.From).ToList();
        var result = new PagedResult<UserListItemResult>(items, page.Total, page.Page, page.PageSize);

        return Result<PagedResult<UserListItemResult>>.Success(result);
    }
}
