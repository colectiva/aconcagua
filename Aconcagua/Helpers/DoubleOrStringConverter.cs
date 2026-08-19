using System;
using System.Text.Json;
using System.Text.Json.Serialization;

public class DoubleOrStringConverter : JsonConverter<double> {
    public override double Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options) {
        if (reader.TokenType == JsonTokenType.Number) {
            return reader.GetDouble();
        }

        if (reader.TokenType == JsonTokenType.String) {
            var value = reader.GetString();

            if (double.TryParse(
                value,
                System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture,
                out var result)) {
                return result;
            }
        }

        throw new JsonException(
            $"No se pudo convertir {reader.TokenType} a double."
        );
    }

    public override void Write(
        Utf8JsonWriter writer,
        double value,
        JsonSerializerOptions options) {
        writer.WriteNumberValue(value);
    }
}