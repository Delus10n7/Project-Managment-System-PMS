using FluentValidation;

using MediatR;

namespace PMS.Application.Common.Behaviors;

/// <summary>
/// Pipeline-поведение MediatR, выполняющее валидацию запроса
/// до вызова обработчика. При ошибках валидации возвращает
/// <see cref="Result{T}.Fail(Error[])"/> с перечислением ошибок.
/// </summary>
/// <typeparam name="TRequest">Тип запроса.</typeparam>
/// <typeparam name="TValue">Тип значения успешного результата.</typeparam>
public sealed class ValidationBehavior<TRequest, TValue>
    : IPipelineBehavior<TRequest, Result<TValue>>
    where TRequest : IRequest<Result<TValue>>
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    /// <summary>Создаёт поведение с коллекцией валидаторов.</summary>
    /// <param name="validators">Коллекция валидаторов запроса.</param>
    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        ArgumentNullException.ThrowIfNull(validators);
        _validators = validators;
    }

    /// <inheritdoc />
    public async Task<Result<TValue>> Handle(
        TRequest request,
        RequestHandlerDelegate<Result<TValue>> next,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(next);

        if (!_validators.Any())
            return await next(cancellationToken);

        var context = new ValidationContext<TRequest>(request);
        var results = await Task.WhenAll(
            _validators.Select(v => v.ValidateAsync(context, cancellationToken)));

        var errors = results
            .SelectMany(r => r.Errors)
            .Where(f => f is not null)
            .Select(f => new Error(
                string.IsNullOrWhiteSpace(f.ErrorCode) ? "Validation" : f.ErrorCode,
                f.ErrorMessage))
            .ToArray();

        if (errors.Length > 0)
            return Result<TValue>.Fail(errors);

        return await next(cancellationToken);
    }
}