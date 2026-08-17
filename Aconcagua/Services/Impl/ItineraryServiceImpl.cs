using Aconcagua.Helpers;
using Aconcagua.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aconcagua.Services.Impl {
    public class ItineraryServiceImpl: ItineraryService {

        private readonly HttpClient _httpClient;
        private readonly AuthService _authService;

        public ItineraryServiceImpl(HttpClient httpClient, AuthService authService) {
            _httpClient = httpClient;
            _authService = authService;
        }

        public class ApiResponse {
            [JsonPropertyName("data")]
            public List<ItineraryDto> Data { get; set; }
        }

        public class ApiResponseOne {
            public ItineraryDto data { get; set; }
        }

        public class ApiResponseStopover {
            [JsonPropertyName("data")]
            public List<StopoverDto> Data { get; set; }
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

        public async Task<List<Stopover>> list(int itineraryId) {
            ApplyAuthHeader();
            try {
                var response = await _httpClient.GetStreamAsync($"http://localhost:8000/stopovers?itinerary_id={itineraryId}");
                var options = new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var result = await System.Text.Json.JsonSerializer.DeserializeAsync<ApiResponseStopover>(response, options);
                var list = new List<Stopover>();
                foreach (var dto in result?.Data ?? new List<StopoverDto>()) {
                    var data = new Stopover(dto);
                    list.Add(data);
                }
                return list;
            } catch (HttpRequestException) {
                // Manejo de errores / logging
                return new List<Stopover>();
            }
        }

        public async Task<ItineraryDto?> findById(int id) {
            ApplyAuthHeader();
            try {
                var response = await _httpClient.GetStreamAsync($"http://localhost:8000/itineraries/{id}/");
                var options = new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var result = await System.Text.Json.JsonSerializer.DeserializeAsync<ApiResponseOne>(response, options);
                return result.data ?? null;
            } catch (HttpRequestException) {
                // Manejo de errores / logging
                return null;
            }
        }
        public async Task<ItineraryDto?> create(int dockId, string name, string description) {
            ApplyAuthHeader();
            try {
                var payload = new {
                    dock_id = dockId,
                    name,
                    description
                };
                var response = await _httpClient.PostAsJsonAsync("http://localhost:8000/itineraries", payload);
                string responseBody = await response.Content.ReadAsStringAsync();
                Debug.WriteLine($"Status: {response.StatusCode} | Body: {responseBody}");
                if (response.IsSuccessStatusCode) {
                    var result = await response.Content.ReadFromJsonAsync<ApiResponseOne>();
                    return result?.data;
                }

                string errorBody = await response.Content.ReadAsStringAsync();
                Debug.WriteLine($"Error {response.StatusCode}: {errorBody}");
                return null;
            } catch (Exception ex) {
                return null;
            }
        }

        public async Task<ItineraryDto?> edit(int id, int dockId, string name, string description) {
            ApplyAuthHeader();
            try {
                var payload = new {
                    dock_id = dockId,
                    name,
                    description
                };
                var response = await _httpClient.PutAsJsonAsync($"http://localhost:8000/itineraries/{id}", payload);
                string responseBody = await response.Content.ReadAsStringAsync();
                Debug.WriteLine($"Status: {response.StatusCode} | Body: {responseBody}");
                if (response.IsSuccessStatusCode) {
                    var result = await response.Content.ReadFromJsonAsync<ApiResponseOne>();
                    return result?.data;
                }

                string errorBody = await response.Content.ReadAsStringAsync();
                Debug.WriteLine($"Error {response.StatusCode}: {errorBody}");
                return null;
            } catch (Exception ex) {
                return null;
            }
        }

        public async Task<bool> createStopover(int itineraryId, int dockId, int distance) {
            ApplyAuthHeader();
            Debug.WriteLine($"Argumentos recibidos: Itinerario #{itineraryId}, Muelle #{dockId}, Distancia: {distance}");
            try {
                var payload = new {
                    itinerary_id = itineraryId,
                    dock_id = dockId,
                    distance = distance
                };

                // Opción Recomendada: Le pasas el objeto anónimo directamente
                var response = await _httpClient.PostAsJsonAsync("http://localhost:8000/stopovers", payload);

                // Forma correcta de leer el texto de la respuesta para debugear

                return response.IsSuccessStatusCode;
            } catch (Exception ex) {
                return false;
            }
        }

        public async Task<bool> deleteStopover(int stopoverId) {
            Debug.WriteLine($"Id de parada a borrar: #{stopoverId}");
            ApplyAuthHeader();
            try {
                var response = await _httpClient.DeleteAsync($"http://localhost:8000/stopovers/{stopoverId}");

                string responseBody = await response.Content.ReadAsStringAsync();
                Debug.WriteLine($"Status: {response.StatusCode} | Body: {responseBody}"); 
                if (response.IsSuccessStatusCode) {
                    return true;
                }
                return false;
            } catch(Exception ex) {
                return false;
            }
        }

        public async Task<bool> delete(int id) {
            Debug.WriteLine($"Id de itinerario a borrar: #{id}");
            ApplyAuthHeader();
            try {
                var response = await _httpClient.DeleteAsync($"http://localhost:8000/itineraries/{id}");

                string responseBody = await response.Content.ReadAsStringAsync();
                Debug.WriteLine($"Status: {response.StatusCode} | Body: {responseBody}");
                if (response.IsSuccessStatusCode) {
                    return true;
                }
                return false;
            } catch (Exception ex) {
                return false;
            }
        }


    }
}
