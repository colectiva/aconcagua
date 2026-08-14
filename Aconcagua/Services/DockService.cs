using Aconcagua.Models;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aconcagua.Services {
    public class DockService : IDockService {
        private readonly HttpClient _httpClient;
        private readonly IAuthService _authService;

        public DockService(HttpClient httpClient, IAuthService authService) {
            _httpClient = httpClient;
            _authService = authService;
        }

        public class ApiResponse {
            [JsonPropertyName("data")]
            public List<DockDto> Data { get; set; }
        }

        private void ApplyAuthHeader() {
            if (_authService.IsAuthenticated) {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", _authService.Token);
            }
        }

        public async Task<List<Dock>> GetDocksAsync() {
            try {
                var response = await _httpClient.GetStreamAsync("http://localhost:8000/docks/");
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var result = await JsonSerializer.DeserializeAsync<ApiResponse>(response, options);
                var list = new List<Dock>();
                if (result == null) return list;
                foreach (var dock in result.Data) {
                    if (dock != null) list.Add(Dock.Create(dock));
                }
                return list;
            } catch (HttpRequestException) {
                // Manejo de errores / logging
                return new List<Dock>();
            }
        }
    }
}
