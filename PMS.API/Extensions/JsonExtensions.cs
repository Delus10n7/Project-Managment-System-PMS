using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace PMS.API.Extensions;

/// <summary>
/// Глобальный JSON-конвертер для <see cref="DateTime"/> и <see cref="DateTime?"/>.
/// </summary>
public sealed class UtcDateTimeJsonConverter : JsonConverter<DateTime>
{
    /// <inheritdoc />
    public override DateTime Read(
        ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        // Входные даты уже приходят в UTC или с Z — стандартный парсинг.
        var value = reader.GetDateTime();
        return value.Kind == DateTimeKind.Unspecified
            ? DateTime.SpecifyKind(value, DateTimeKind.Utc)
            : value.ToUniversalTime();
    }

    /// <inheritdoc />
    public override void Write(
        Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
    {
        // Для Unspecified — трактуем как UTC (контракт: все DateTime в DTO — UTC).
        var utc = value.Kind switch
        {
            DateTimeKind.Utc => value,
            DateTimeKind.Local => value.ToUniversalTime(),
            _ => DateTime.SpecifyKind(value, DateTimeKind.Utc),
        };

        writer.WriteStringValue(utc.ToString("O", CultureInfo.InvariantCulture));
    }
}
