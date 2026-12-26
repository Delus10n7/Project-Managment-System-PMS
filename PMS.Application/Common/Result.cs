namespace PMS.Application.Common;

/// <summary>
/// Результат выполнения сценария без возвращаемого значения.
/// </summary>
public class Result
{
    /// <summary>Признак успешного выполнения.</summary>
    public bool IsSuccess { get; }

    /// <summary>Список ошибок при неуспешном выполнении.</summary>
    public IReadOnlyList<Error> Errors { get; }

    /// <summary>Создаёт результат выполнения.</summary>
    protected Result(bool isSuccess, IReadOnlyList<Error> errors)
    {
        IsSuccess = isSuccess;
        Errors = errors;
    }

    /// <summary>Возвращает успешный результат.</summary>
    public static Result Success() => new(true, Array.Empty<Error>());

    /// <summary>Возвращает неуспешный результат с ошибками.</summary>
    /// <param name="errors">Список ошибок.</param>
    public static Result Fail(params Error[] errors) => new(false, errors);
}

/// <summary>
/// Результат выполнения сценария с возвращаемым значением.
/// </summary>
/// <typeparam name="T">Тип возвращаемого значения.</typeparam>
public sealed class Result<T> : Result
{
    /// <summary>Значение при успешном выполнении.</summary>
    public T? Value { get; }

    private Result(bool isSuccess, T? value, IReadOnlyList<Error> errors)
        : base(isSuccess, errors)
    {
        Value = value;
    }

    /// <summary>Возвращает успешный результат со значением.</summary>
    /// <param name="value">Значение.</param>
    public static Result<T> Success(T value) =>
        new(true, value, Array.Empty<Error>());

    /// <summary>Возвращает неуспешный результат с ошибками.</summary>
    /// <param name="errors">Список ошибок.</param>
    public static new Result<T> Fail(params Error[] errors) =>
        new(false, default, errors);
}
