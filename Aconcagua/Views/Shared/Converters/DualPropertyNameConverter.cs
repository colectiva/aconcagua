using Aconcagua.Models.Api;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aconcagua.Views.Shared.Converters {
    public class PageDataJsonConverter : DualPropertyNameConverter<PageData> {
        public PageDataJsonConverter() : base("pageable", "page") { }
    }
    public class DualPropertyNameConverter<T> : JsonConverter<T> {
        private readonly string _primaryName;
        private readonly string _secondaryName;

        public DualPropertyNameConverter(string primaryName, string secondaryName) {
            _primaryName = primaryName;
            _secondaryName = secondaryName;
        }

        public override T Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) {
            using (var doc = JsonDocument.ParseValue(ref reader)) {
                var root = doc.RootElement;

                if (root.TryGetProperty(_primaryName, out var element) ||
                    root.TryGetProperty(_secondaryName, out var secondaryElement) && (element = secondaryElement).ValueKind != JsonValueKind.Undefined) {
                    return JsonSerializer.Deserialize<T>(element.GetRawText(), options);
                }
            }
            return default;
        }

        public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options) {
            JsonSerializer.Serialize(writer, value, options);
        }
    }
}
