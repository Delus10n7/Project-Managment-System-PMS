using PMS.Domain.Common;

namespace PMS.Domain.Entities;

/// <summary>
/// Должность сотрудника организации.
/// </summary>
public class Position : AuditableEntity
{
    /// <summary>Наименование должности.</summary>
    public string Name { get; private set; } = string.Empty;

    /// <summary>Описание должности.</summary>
    public string? Description { get; private set; }

    /// <summary>Признак активности должности.</summary>
    public bool IsActive { get; private set; } = true;

    /// <summary>Стоимость часа работы по умолчанию для сотрудников на этой должности.</summary>
    public decimal? DefaultHourlyRate { get; private set; }

    private readonly List<User> _users = [];

    /// <summary>Сотрудники, связанные с этой должностью.</summary>
    public IReadOnlyCollection<User> Users => _users.AsReadOnly();

    private Position() { }

    /// <summary>Создаёт должность.</summary>
    /// <param name="name">Наименование должности.</param>
    /// <param name="description">Описание должности.</param>
    public Position(string name, string? description = null) => Update(name, description);

    /// <summary>Изменяет сведения о должности.</summary>
    /// <param name="name">Новое наименование.</param>
    /// <param name="description">Новое описание.</param>
    public void Update(string name, string? description)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Название должности обязательно.", nameof(name));
        Name = name.Trim();
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        MarkAsUpdated();
    }

    /// <summary>Делает должность доступной или недоступной для назначения.</summary>
    /// <param name="isActive">Новое состояние активности.</param>
    public void SetActive(bool isActive) { IsActive = isActive; MarkAsUpdated(); }

    /// <summary>Устанавливает стоимость часа по умолчанию.</summary>
    /// <param name="hourlyRate">Стоимость часа или null для сброса.</param>
    public void SetDefaultHourlyRate(decimal? hourlyRate)
    {
        if (hourlyRate < 0) throw new ArgumentOutOfRangeException(nameof(hourlyRate), "Стоимость часа не может быть отрицательной.");
        DefaultHourlyRate = hourlyRate;
        MarkAsUpdated();
    }
}
