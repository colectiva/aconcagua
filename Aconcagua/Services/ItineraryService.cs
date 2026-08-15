using Aconcagua.Models;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json.Serialization;

namespace Aconcagua.Services {
    public class ItineraryService: IItineraryService {

        private readonly HttpClient _httpClient;
        private readonly IAuthService _authService;

        public ItineraryService(HttpClient httpClient, IAuthService authService) {
            _httpClient = httpClient;
            _authService = authService;
        }

        public class ApiResponse {
            [JsonPropertyName("data")]
            public List<ItineraryDto> Data { get; set; }
        }

        private void ApplyAuthHeader() {
            if (_authService.IsAuthenticated) {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", _authService.Token);
            }
        }

        public async Task<List<ItineraryDto>> list() {
            ApplyAuthHeader();
            try {
                var response = await _httpClient.GetStreamAsync("http://localhost:8000/itineraries/");
                var options = new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var result = await System.Text.Json.JsonSerializer.DeserializeAsync<ApiResponse>(response, options);
                return result?.Data ?? new List<ItineraryDto>();
            } catch (HttpRequestException) {
                // Manejo de errores / logging
                return new List<ItineraryDto>();
            }
        }


    }
}
