using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

using PMS.Application.Common;

namespace PMS.API.Extensions;

/// <summary>
/// Расширения для преобразования <see cref="Result"/> и <see cref="Result{T}"/>
/// в <see cref="IActionResult"/> с корректными HTTP-кодами.
/// </summary>
public static class ResultExtensions
{
    /// <summary>
    /// Преобразует результат сценария с возвращаемым значением в HTTP-ответ.
    /// </summary>
    /// <typeparam name="T">Тип значения успешного результата.</typeparam>
    /// <param name="result">Результат сценария.</param>
    public static IActionResult ToActionResult<T>(this Result<T> result)
    {
        ArgumentNullException.ThrowIfNull(result);

        if (result.IsSuccess)
            return new OkObjectResult(result.Value);

        return MapError(result.Errors);
    }

    /// <summary>
    /// Преобразует результат сценария без значения в HTTP-ответ.
    /// </summary>
    /// <param name="result">Результат сценария.</param>
    public static IActionResult ToActionResult(this Result result)
    {
        ArgumentNullException.ThrowIfNull(result);

        if (result.IsSuccess)
            return new NoContentResult();

        return MapError(result.Errors);
    }

    /// <summary>
    /// Формирует <see cref="ProblemDetails"/> по списку ошибок сценария.
    /// Первая ошибка задаёт HTTP-код; полный список возвращается в <c>errors</c>.
    /// </summary>
    private static IActionResult MapError(IReadOnlyList<Error> errors)
    {
        if (errors.Count == 0)
            return new StatusCodeResult(StatusCodes.Status500InternalServerError);

        var first = errors[0];
        var statusCode = first.Code switch
        {
            "NotFound" => StatusCodes.Status404NotFound,
            "Conflict" => StatusCodes.Status409Conflict,
            "Validation" => StatusCodes.Status400BadRequest,
            "BadRequest" => StatusCodes.Status400BadRequest,
            "Unauthorized" => StatusCodes.Status401Unauthorized,
            "Forbidden" => StatusCodes.Status403Forbidden,
            _ => StatusCodes.Status500InternalServerError,
        };

        var problem = new ProblemDetails
        {
            Status = statusCode,
            Title = first.Code,
            Detail = first.Message,
        };
        problem.Extensions["errors"] = errors
            .Select(e => new { e.Code, e.Message })
            .ToArray();

        return new ObjectResult(problem) { StatusCode = statusCode };
    }
}
