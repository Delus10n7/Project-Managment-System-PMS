using MediatR;

using PMS.Application.Common;
using PMS.Application.Features.Projects.Common;

namespace PMS.Application.Features.Projects.GetProjectById;

/// <summary>
/// Запрос проекта по идентификатору.
/// </summary>
/// <param name="ProjectId">Идентификатор проекта.</param>
public sealed record GetProjectByIdQuery(Guid ProjectId)
    : IRequest<Result<ProjectResult>>;
