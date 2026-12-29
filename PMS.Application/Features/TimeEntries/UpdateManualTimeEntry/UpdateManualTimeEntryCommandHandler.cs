using MediatR;

using PMS.Application.Abstractions.Persistence;
using PMS.Application.Abstractions.Services;
using PMS.Application.Common;
using PMS.Application.Features.TimeEntries.StartTimer;
using PMS.Domain.Enums;

namespace PMS.Application.Features.TimeEntries.UpdateManualTimeEntry;

/// <summary>
/// Обработчик команды изменения ручной записи времени.
/// </summary>
internal sealed class UpdateManualTimeEntryCommandHandler
    : IRequestHandler<UpdateManualTimeEntryCommand, Result<TimeEntryResult>>
{
    private readonly ITimeEntryRepository _timeEntries;
    private readonly ICurrentUserService _currentUser;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>Создаёт обработчик.</summary>
    public UpdateManualTimeEntryCommandHandler(
        ITimeEntryRepository timeEntries,
        ICurrentUserService currentUser,
        IUnitOfWork unitOfWork)
    {
        _timeEntries = timeEntries;
        _currentUser = currentUser;
        _unitOfWork = unitOfWork;
    }

    /// <inheritdoc />
    public async Task<Result<TimeEntryResult>> Handle(
        UpdateManualTimeEntryCommand request, CancellationToken cancellationToken)
    {
        if (!_currentUser.IsAuthenticated || _currentUser.UserId == Guid.Empty)
            return Result<TimeEntryResult>.Fail(
                Errors.Unauthorized("Пользователь не аутентифицирован."));

        var entry = await _timeEntries.GetByIdAsync(request.TimeEntryId, cancellationToken);
        if (entry is null)
            return Result<TimeEntryResult>.Fail(Errors.NotFound("Запись времени не найдена."));

        if (entry.UserId != _currentUser.UserId)
            return Result<TimeEntryResult>.Fail(
                Errors.Forbidden("Нельзя изменить чужую запись времени."));

        if (entry.Source != TimeEntrySource.Manual)
            return Result<TimeEntryResult>.Fail(
                Errors.Conflict("Можно изменять только ручные записи."));

        entry.UpdateManualEntry(request.WorkDate, request.DurationMinutes);
        entry.UpdateDescription(request.Description);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<TimeEntryResult>.Success(TimeEntryResult.From(entry));
    }
}
