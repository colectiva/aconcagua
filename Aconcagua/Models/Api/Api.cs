using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Text;
using System.Text.Json.Serialization;
using System.Windows.Controls;

namespace Aconcagua.Models.Api {

    public interface IEmbedded<T> {
        public List<T> Items { get; set; }
    }

    public class Page<T> {
        public List<T> Content { get; set; } = new List<T>();
        public PageData Pageable { get; set; }

        public Page() { }

        public static Page<T> Mapper<E>(SpringPageRes<IEmbedded<E>> data, Func<E, T> mapper) {
            var page = new Page<T>();
            page.Pageable = data.Page;
            if (data.Embedded != null && data.Embedded.Items != null) {
                foreach (var item in data.Embedded.Items) {
                    page.Content.Add(mapper(item));
                }
            }
            return page;
        }

        public static Page<T> Mapper<E, TEmbedded>(SpringPageRes<TEmbedded> data, Func<E, T> mapper)
        where TEmbedded : IEmbedded<E> {
            var page = new Page< T> { Pageable = data?.Page };
            if (data?.Embedded?.Items != null) {
                foreach (var item in data.Embedded.Items) {
                    page.Content.Add(mapper(item));
                }
            }
            return page;
        }

        // 2. Retornando la función para simplificar el .Map(...)
        public static Func<SpringPageRes<TEmbedded>, Page<T>> FromEmbedded<E,TEmbedded>(Func<E, T> mapper)
        where TEmbedded : IEmbedded<E>
            {
        return data => Mapper(data, mapper);
        }

        public static Func<SpringControlledPageRes<E>, Page<T>> MapControlled<E>(Func<E, T> mapper) {
            return data => {
                var page = new Page<T>();
                page.Pageable = data?.Page;
                if (data?.Content != null) {
                    foreach (var item in data.Content) {
                        page.Content.Add(mapper(item));
                    }
                }
                return page;
            };
        }

    }

    public class PageData {
        public int Number { get; set; }
        public int Size { get; set; }
        public int TotalElements { get; set; }
        public int TotalPages { get; set; }
        public PageData() { }

        public override string ToString() {
            return $"PageData {{ Number = {Number}, Size = {Size}, TotalElements = {TotalElements}, TotalPages = {TotalPages} }}";
        }
    }

    public class SpringPageRes<E> {
        [JsonPropertyName("_embedded")]
        public E Embedded { get; set; }
        [JsonPropertyName("page")]
        public PageData Page { get; set; }
        public SpringPageRes() { }

    }

    public class SpringControlledPageRes<E> {
        [Required]
        public List<E> Content { get; set; } = new List<E>();
        public bool Empty { get; set; }
        public bool First { get; set; }
        public bool Last { get; set; }
        public int Number { get; set; }
        public int NumberOfElements { get; set; }
        public int Size { get; set; }
        public int TotalElements { get; set; }
        public int TotalPages { get; set; }

        [JsonIgnore]
        public PageData Page { get {
                var p =  new PageData() {
                    Number = this.Number,
                    Size = this.Size,
                    TotalElements = this.TotalElements,
                    TotalPages = this.TotalPages
                };
                Debug.WriteLine($"129A: {p}");
                return p;
            } }

    }

    public class SpringRes<E> {
        [JsonPropertyName("_embedded")]
        public E Embedded { get; set; }

        public SpringRes() { }
    }





    public class ApiUnprocessableEntityErrorResponse {
        [JsonPropertyName("message")]
        public string? Message { get; set; }
        [JsonPropertyName("errors")]
        public Dictionary<string, string[]> Errors { get; set; }
    }

    public class ApiFatalErrorResponse {

        [JsonIgnore]
        public HttpStatusCode? Status { get; set; }

        public DateTime Timestamp { get; set; }

        public string? Error { get; set; }

        [JsonPropertyName("message")]
        public string? Message { get; set; }

        public string? Path { get; set; }

        [JsonPropertyName("trace")]
        public string? Trace { get; set; }



        public ApiFatalErrorResponse() { }

        public string PrintFullError() {
            return new StringBuilder()
                .AppendLine($"Código de error: {Status}")
                .AppendLine($"Error: {Error ?? "No informado."}")
                .AppendLine($"Mensaje: {Message ?? "No informado."}")
                .AppendLine(Timestamp.ToString())
                .AppendLine($"Origen: {Path ?? "No informado."}")
                .AppendLine($"Traza: ")
                .Append(Trace??"")
                .ToString();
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
