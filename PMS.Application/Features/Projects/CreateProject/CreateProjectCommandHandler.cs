using MediatR;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Abstractions.Services;
using PMS.Application.Common;
using PMS.Application.Features.Projects.Common;
using PMS.Domain.Entities;

namespace PMS.Application.Features.Projects.CreateProject;

/// <summary>
/// Обработчик команды создания проекта.
/// Руководителем проекта назначается текущий пользователь.
/// </summary>
internal sealed class CreateProjectCommandHandler
    : IRequestHandler<CreateProjectCommand, Result<ProjectResult>>
{
    private readonly IProjectRepository _projects;
    private readonly ICurrentUserService _currentUser;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>Создаёт обработчик.</summary>
    public CreateProjectCommandHandler(
        IProjectRepository projects,
        ICurrentUserService currentUser,
        IUnitOfWork unitOfWork)
    {
        _projects = projects;
        _currentUser = currentUser;
        _unitOfWork = unitOfWork;
    }

    /// <inheritdoc />
    public async Task<Result<ProjectResult>> Handle(
        CreateProjectCommand request, CancellationToken cancellationToken)
    {
        if (!_currentUser.IsAuthenticated || _currentUser.UserId == Guid.Empty)
            return Result<ProjectResult>.Fail(
                Errors.Unauthorized("Пользователь не аутентифицирован."));

        var project = new Project(
            request.Name,
            _currentUser.UserId,
            request.StartDate,
            request.Description,
            request.EndDate,
            request.Budget);

        await _projects.AddAsync(project, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<ProjectResult>.Success(ProjectResult.From(project));
    }
}
