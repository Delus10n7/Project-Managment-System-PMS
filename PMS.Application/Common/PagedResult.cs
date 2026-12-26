namespace PMS.Application.Common;

/// <summary>
/// Страница результатов с метаданными пагинации.
/// </summary>
/// <typeparam name="T">Тип элемента страницы.</typeparam>
/// <param name="Items">Элементы текущей страницы.</param>
/// <param name="Total">Общее количество элементов.</param>
/// <param name="Page">Номер текущей страницы (начиная с 1).</param>
/// <param name="PageSize">Размер страницы.</param>
public sealed record PagedResult<T>(
    IReadOnlyList<T> Items,
    int Total,
    int Page,
    int PageSize);
