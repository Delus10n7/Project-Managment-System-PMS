using MediatR;

using PMS.Application.Common;
using PMS.Application.Features.Projects.Common;

namespace PMS.Application.Features.Projects.CreateProject;

/// <summary>
/// Команда создания проекта. Руководителем проекта становится текущий пользователь.
/// Доступна только ролям <c>Administrator</c> и <c>ProjectManager</c>
/// (проверяется атрибутом <c>[Authorize(Roles = ...)]</c> в контроллере).
/// </summary>
/// <param name="Name">Название проекта.</param>
/// <param name="Description">Описание.</param>
/// <param name="StartDate">Дата начала.</param>
/// <param name="EndDate">Плановая дата окончания.</param>
/// <param name="Budget">Бюджет.</param>
public sealed record CreateProjectCommand(
    string Name,
    string? Description,
    DateOnly StartDate,
    DateOnly? EndDate,
    decimal? Budget) : IRequest<Result<ProjectResult>>;
