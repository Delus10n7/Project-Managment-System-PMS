using PMS.Domain.Common;
using PMS.Domain.Enums;

namespace PMS.Domain.Entities;

/// <summary>
/// Пользователь системы управления проектами.
/// Содержит учётные данные (хеш пароля) и ссылки на refresh-токены.
/// </summary>
public class User : AuditableEntity
{
    /// <summary>Имя пользователя.</summary>
    public string FirstName { get; private set; } = string.Empty;

    /// <summary>Фамилия пользователя.</summary>
    public string LastName { get; private set; } = string.Empty;

    /// <summary>Полное имя пользователя.</summary>
    public string FullName => $"{FirstName} {LastName}".Trim();

    /// <summary>Адрес электронной почты.</summary>
    public string Email { get; private set; } = string.Empty;

    /// <summary>Роль пользователя в системе.</summary>
    public UserRole Role { get; private set; }

    /// <summary>Внешний ключ должности.</summary>
    public Guid? PositionId { get; private set; }

    /// <summary>Должность пользователя.</summary>
    public Position? Position { get; private set; }

    /// <summary>Признак активности учётной записи.</summary>
    public bool IsActive { get; private set; } = true;

    /// <summary>Хеш пароля пользователя. Null, пока пароль не задан.</summary>
    public string? PasswordHash { get; private set; }

    /// <summary>Стоимость часа работы пользователя для расчёта бюджета.</summary>
    public decimal? HourlyRate { get; private set; }

    private readonly List<Project> _managedProjects = [];

    /// <summary>Проекты, которыми руководит пользователь.</summary>
    public IReadOnlyCollection<Project> ManagedProjects => _managedProjects.AsReadOnly();

    private readonly List<ProjectMember> _projectMemberships = [];

    /// <summary>Участия пользователя в проектах.</summary>
    public IReadOnlyCollection<ProjectMember> ProjectMemberships => _projectMemberships.AsReadOnly();

    private readonly List<WorkTask> _assignedWorkTasks = [];

    /// <summary>Рабочие задачи, назначенные пользователю.</summary>
    public IReadOnlyCollection<WorkTask> AssignedWorkTasks => _assignedWorkTasks.AsReadOnly();

    private readonly List<WorkTaskComment> _workTaskComments = [];

    /// <summary>Комментарии пользователя к рабочим задачам.</summary>
    public IReadOnlyCollection<WorkTaskComment> WorkTaskComments => _workTaskComments.AsReadOnly();

    private readonly List<TimeEntry> _timeEntries = [];

    /// <summary>Записи рабочего времени пользователя.</summary>
    public IReadOnlyCollection<TimeEntry> TimeEntries => _timeEntries.AsReadOnly();

    private readonly List<Timesheet> _timesheets = [];

    /// <summary>Табели пользователя.</summary>
    public IReadOnlyCollection<Timesheet> Timesheets => _timesheets.AsReadOnly();

    private readonly List<RefreshToken> _refreshTokens = [];

    /// <summary>Токены обновления сессий пользователя.</summary>
    public IReadOnlyCollection<RefreshToken> RefreshTokens => _refreshTokens.AsReadOnly();

    private User() { }

    /// <summary>Создаёт пользователя.</summary>
    /// <param name="firstName">Имя.</param>
    /// <param name="lastName">Фамилия.</param>
    /// <param name="email">Электронная почта.</param>
    /// <param name="role">Системная роль.</param>
    /// <param name="positionId">Идентификатор должности.</param>
    public User(string firstName, string lastName, string email, UserRole role, Guid? positionId = null)
    {
        UpdateProfile(firstName, lastName, email);
        Role = role;
        PositionId = positionId;
    }

    /// <summary>Изменяет основные сведения пользователя.</summary>
    /// <param name="firstName">Имя.</param>
    /// <param name="lastName">Фамилия.</param>
    /// <param name="email">Электронная почта.</param>
    public void UpdateProfile(string firstName, string lastName, string email)
    {
        if (string.IsNullOrWhiteSpace(firstName)) throw new ArgumentException("Имя обязательно.", nameof(firstName));
        if (string.IsNullOrWhiteSpace(lastName)) throw new ArgumentException("Фамилия обязательна.", nameof(lastName));
        if (string.IsNullOrWhiteSpace(email)) throw new ArgumentException("Email обязателен.", nameof(email));
        FirstName = firstName.Trim();
        LastName = lastName.Trim();
        Email = email.Trim().ToLowerInvariant();
        MarkAsUpdated();
    }

    /// <summary>Изменяет системную роль пользователя.</summary>
    /// <param name="role">Новая роль.</param>
    public void ChangeRole(UserRole role) { Role = role; MarkAsUpdated(); }

    /// <summary>Назначает пользователю должность.</summary>
    /// <param name="positionId">Идентификатор должности или null для снятия должности.</param>
    public void AssignPosition(Guid? positionId) { PositionId = positionId; MarkAsUpdated(); }

    /// <summary>Активирует учётную запись.</summary>
    public void Activate() { IsActive = true; MarkAsUpdated(); }

    /// <summary>Деактивирует учётную запись.</summary>
    public void Deactivate() { IsActive = false; MarkAsUpdated(); }

    /// <summary>Устанавливает хеш пароля пользователя.</summary>
    /// <param name="passwordHash">Хеш пароля, вычисленный в слое приложения.</param>
    public void SetPasswordHash(string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(passwordHash)) throw new ArgumentException("Хеш пароля обязателен.", nameof(passwordHash));
        PasswordHash = passwordHash;
        MarkAsUpdated();
    }

    /// <summary>Устанавливает стоимость часа работы.</summary>
    /// <param name="hourlyRate">Стоимость часа или null для сброса.</param>
    public void SetHourlyRate(decimal? hourlyRate)
    {
        if (hourlyRate < 0) throw new ArgumentOutOfRangeException(nameof(hourlyRate), "Стоимость часа не может быть отрицательной.");
        HourlyRate = hourlyRate;
        MarkAsUpdated();
    }

    /// <summary>Добавляет refresh-токен пользователю.</summary>
    /// <param name="token">Токен обновления.</param>
    public void AddRefreshToken(RefreshToken token)
    {
        ArgumentNullException.ThrowIfNull(token);
        if (token.UserId != Id) throw new InvalidOperationException("Токен относится к другому пользователю.");
        _refreshTokens.Add(token);
        MarkAsUpdated();
    }
}
