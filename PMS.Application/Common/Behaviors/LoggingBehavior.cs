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
    private static readonly Action<ILogger, string, Exception?> LogProcessing =
        LoggerMessage.Define<string>(
            LogLevel.Information,
            new EventId(1, nameof(LogProcessing)),
            "Обработка запроса {RequestName}");

    private static readonly Action<ILogger, string, long, bool, Exception?> LogCompleted =
        LoggerMessage.Define<string, long, bool>(
            LogLevel.Information,
            new EventId(2, nameof(LogCompleted)),
            "Запрос {RequestName} выполнен за {ElapsedMs} мс. Успех: {IsSuccess}");

    private static readonly Action<ILogger, string, long, Exception?> LogFailed =
        LoggerMessage.Define<string, long>(
            LogLevel.Error,
            new EventId(3, nameof(LogFailed)),
            "Ошибка при обработке {RequestName} за {ElapsedMs} мс");

    private readonly ILogger<LoggingBehavior<TRequest, TValue>> _logger;

    /// <summary>Создаёт поведение с логгером.</summary>
    /// <param name="logger">Логгер.</param>
    public LoggingBehavior(ILogger<LoggingBehavior<TRequest, TValue>> logger)
    {
        ArgumentNullException.ThrowIfNull(logger);
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<Result<TValue>> Handle(
        TRequest request,
        RequestHandlerDelegate<Result<TValue>> next,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(next);

        var requestName = typeof(TRequest).Name;
        LogProcessing(_logger, requestName, null);

        var stopwatch = Stopwatch.StartNew();
        try
        {
            var result = await next(cancellationToken);
            stopwatch.Stop();

            LogCompleted(_logger, requestName, stopwatch.ElapsedMilliseconds, result.IsSuccess, null);

            return result;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            LogFailed(_logger, requestName, stopwatch.ElapsedMilliseconds, ex);
            throw;
        }
    }
}
