using System.Diagnostics;

using MediatR;

using Microsoft.Extensions.Logging;

using PMS.Application.Common;

namespace PMS.Application.Common.Behaviors;

/// <summary>
/// Pipeline-поведение MediatR, логирующее имя запроса, длительность
/// выполнения и результат обработки.
/// </summary>
/// <typeparam name="TRequest">Тип запроса.</typeparam>
/// <typeparam name="TValue">Тип значения успешного результата.</typeparam>
public sealed class LoggingBehavior<TRequest, TValue>
    : IPipelineBehavior<TRequest, Result<TValue>>
    where TRequest : IRequest<Result<TValue>>
{
    private readonly ILogger<LoggingBehavior<TRequest, TValue>> _logger;

    /// <summary>Создаёт поведение с логгером.</summary>
    public LoggingBehavior(ILogger<LoggingBehavior<TRequest, TValue>> logger)
        => _logger = logger;

    /// <inheritdoc />
    public async Task<Result<TValue>> Handle(
        TRequest request,
        RequestHandlerDelegate<Result<TValue>> next,
        CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;
        _logger.LogInformation("Обработка запроса {RequestName}", requestName);

        var stopwatch = Stopwatch.StartNew();
        try
        {
            var result = await next();
            stopwatch.Stop();

            _logger.LogInformation(
                "Запрос {RequestName} выполнен за {ElapsedMs} мс. Успех: {IsSuccess}",
                requestName, stopwatch.ElapsedMilliseconds, result.IsSuccess);

            return result;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex,
                "Ошибка при обработке {RequestName} за {ElapsedMs} мс",
                requestName, stopwatch.ElapsedMilliseconds);
            throw;
        }
    }
}
