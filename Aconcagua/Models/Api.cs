using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Text.Json.Serialization;

namespace Aconcagua.Models {
    public class ApiResponse<T> {

        [JsonPropertyName("data")]
        [AllowNull]
        public T Data { get; set; }

        public ApiResponse() { }

    }
}
