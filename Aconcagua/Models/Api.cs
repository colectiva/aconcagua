using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Text;
using System.Text.Json.Serialization;

namespace Aconcagua.Models {

    public class ApiUnprocessableEntityErrorResponse {
        [JsonPropertyName("message")]
        public string? Message { get; set; }
        [JsonPropertyName("errors")]
        public Dictionary<string, string[]> Errors { get; set; }
    }

    public class ApiFatalErrorResponse {
        [JsonIgnore]
        public HttpStatusCode? Status { get; set; }

        [JsonPropertyName("message")]
        public string? Message { get; set; }

        [JsonPropertyName("exception")]
        public string? Exception { get; set; }

        [JsonPropertyName("file")]
        public string? File { get; set; }

        [JsonPropertyName("line")]
        public int? Line { get; set; }

        [JsonPropertyName("trace")]
        public List<ApiErrorTrace>? Trace { get; set; }

        public ApiFatalErrorResponse() { }

        public string PrintFullError() {
            var header = $"[{Status?.ToString()??""}] {Message}\nExcepción: {Exception} en {File}:{Line}\n\nTraza:\n";
            var traceOutput = Trace != null ? string.Join(Environment.NewLine, Trace) : "Sin traza.";

            return header + traceOutput;
        }

    }

    public class ApiErrorTrace {
        [JsonPropertyName("file")]
        public string? File { get; set; }

        [JsonPropertyName("line")]
        public int? Line { get; set; }

        [JsonPropertyName("function")]
        public string? Function { get; set; }

        [JsonPropertyName("class")]
        public string? Class { get; set; }

        [JsonPropertyName("type")]
        public string? Type { get; set; }

        public override string ToString() {
            var location = File != null ? $"{File}:{Line??0}" : "Ubicación desconocida";
            var method = Class != null ? $"{Class}.{Function}()" : Function;

            return $"[{Type ?? "Error"}] {method} en {location}";
        }

    }
    public class ApiResponse<T> {

        [JsonPropertyName("data")]
        [AllowNull]
        public T Data { get; set; }

        public ApiResponse() { }

    }
}
