using Aconcagua.Models;
using System.Diagnostics;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace Aconcagua.Services.Impl {
    public class RouteServiceImpl : RouteService {
        private readonly HttpClient _httpClient;
        private readonly AuthService _authService;

        public RouteServiceImpl(HttpClient httpClient, AuthService authService) {
            this._httpClient = httpClient;
            this._authService = authService;
        }

        private void ApplyAuthHeader() {
            if (_authService.IsAuthenticated) {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", _authService.Token);
            }
        }

        public async Task<List<Route>> List() {
            try {
                var response = await _httpClient.GetStreamAsync("http://localhost:8000/routes/");
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var result = await JsonSerializer.DeserializeAsync<ApiResponse<List<RouteDto>>>(response, options);
                var list = new List<Route>();
                if (result == null) return list;
                foreach (var item in result.Data) {
                    if (item != null) list.Add(new Route(item));
                }
                return list;
            } catch (HttpRequestException) {
                return new List<Route>();
            }
        }

        public async Task<Route?> Get(int id) {
            ApplyAuthHeader();
            try {
                var response = await _httpClient.GetStreamAsync($"http://localhost:8000/routes/{id}/");
                var options = new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var result = await System.Text.Json.JsonSerializer.DeserializeAsync<ApiResponse<RouteDto>>(response, options);
                if (result == null || result.Data == null) return null;
                return new Route(result.Data);
            } catch (HttpRequestException) {
                return null;
            }
        }


        public async Task<List<ScheduleDto>> GetSchedulesFrom(int id) {
            try {
                var response = await _httpClient.GetStreamAsync($"http://localhost:8000/schedules?route={id}");
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var result = await JsonSerializer.DeserializeAsync<ApiResponse<List<ScheduleDto>>>(response, options);
                var list = new List<ScheduleDto>();
                if (result != null || result.Data != null) return result.Data;
                else return list;
            } catch (HttpRequestException) {
                return new List<ScheduleDto>();
            }
        }

        public async Task<Route?> Create(RouteCreationRequest request) {
            ApplyAuthHeader();
            try {
                var response = await _httpClient.PostAsJsonAsync("http://localhost:8000/routes", request);
                string responseBody = await response.Content.ReadAsStringAsync();
                Debug.WriteLine($"Status: {response.StatusCode} | Body: {responseBody}");
                if (response.IsSuccessStatusCode) {
                    var result = await response.Content.ReadFromJsonAsync<RouteDto?>();
                    if (result == null) return null;
                    return new Route(result);
                }

                string errorBody = await response.Content.ReadAsStringAsync();
                Debug.WriteLine($"Error {response.StatusCode}: {errorBody}");
                return null;
            } catch (Exception ex) {
                return null;
            }
        }

        public async Task<Route?> Update(int id, RouteUpdateRequest request) {
            ApplyAuthHeader();
            try {
                var response = await _httpClient.PostAsJsonAsync($"http://localhost:8000/routes/{id}", request);
                string responseBody = await response.Content.ReadAsStringAsync();
                Debug.WriteLine($"Status: {response.StatusCode} | Body: {responseBody}");
                if (response.IsSuccessStatusCode) {
                    var result = await response.Content.ReadFromJsonAsync<ApiResponse<RouteDto?>>();
                    if (result == null || result.Data == null) return null;
                    return new Route(result.Data);
                }

                string errorBody = await response.Content.ReadAsStringAsync();
                Debug.WriteLine($"Error {response.StatusCode}: {errorBody}");
                return null;
            } catch (Exception ex) {
                return null;
            }
        }

        public async Task<bool> Delete(int id) {
            ApplyAuthHeader();
            try {
                var response = await _httpClient.DeleteAsync($"http://localhost:8000/routes/{id}/");
                response.EnsureSuccessStatusCode();
            } catch (HttpRequestException) {
                return false;
            }
            return true;
        }

        public async Task<ScheduleDto?> createSchedule(int routeId, int dockId, TimeOnly time) {
            ApplyAuthHeader();
            Debug.WriteLine($"Argumentos recibidos: Ruta #{routeId}, Muelle #{dockId}, Hora: {time}");
            try {
                var payload = new {
                    route_id = routeId,
                    dock_id = dockId,
                    time = time.ToShortTimeString()
                };

                // Opción Recomendada: Le pasas el objeto anónimo directamente
                var response = await _httpClient.PostAsJsonAsync("http://localhost:8000/schedules", payload);


                if (response.IsSuccessStatusCode) {
                    var result = await response.Content.ReadFromJsonAsync<ApiResponse<ScheduleDto?>>();
                    if (result == null || result.Data == null) return null;
                    return result.Data;
                }

                string errorBody = await response.Content.ReadAsStringAsync();
                Debug.WriteLine($"Error {response.StatusCode}: {errorBody}");
                return null;
            } catch (Exception ex) {
                return null;
            }
        }

        public async Task<bool> deleteSchedule(int scheduleId) {
            Debug.WriteLine($"Id de horario a borrar: #{scheduleId}");
            ApplyAuthHeader();
            try {
                var response = await _httpClient.DeleteAsync($"http://localhost:8000/schedules/{scheduleId}");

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
