using Aconcagua.Core.App;
using Aconcagua.Models.Api;
using Aconcagua.Models.Classic;
using Aconcagua.Services.Api;
using Aconcagua.Services.Api.Impl;
using System.Diagnostics;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace Aconcagua.Services.Classic.Impl {
    public class ItineraryServiceImpl: ItineraryService {

        private readonly HttpClient _httpClient;
        private readonly AuthService _authService;
        private readonly ApiService api;

        private readonly Paginator<Itinerary> paginator;

        public ItineraryServiceImpl(HttpClient httpClient, AuthService authService) {
            _httpClient = httpClient;
            _authService = authService;
            _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _authService.Token);
            this.api = new ApiServiceImpl(httpClient, authService);


        }

        public string BuildDockURI(int dockId) {
            return $"{_authService.BaseUrl}/api/docks/{dockId}";
        }

        public string BuildItineraryURI(int dockId) {
            return $"{_authService.BaseUrl}/api/itineraries/{dockId}";
        }

        public ApiRequest<SpringPageRes<EmbeddedItineraries>, Page<Itinerary>> SpringList() {
            return api
                .Get<SpringPageRes<EmbeddedItineraries>>("/api/itineraries")
                .Json()
                .Map(raw => {
                    var page = new Page<Itinerary>();
                    foreach (var el in raw.Embedded.Itineraries) {
                        if (el != null)
                            page.Content.Add(new Itinerary(el));
                    }
                    page.Pageable = raw.Page;
                    return page;
                });
        }

        public ApiRequest<SpringPageRes<EmbeddedItineraries>, Page<Itinerary>> SpringPage(int page, int size) {
            return api
                .Get<SpringPageRes<EmbeddedItineraries>>("/api/itineraries")
                .Json()
                .Query(new { page, size })
                .Map(raw => {
                    var page = new Page<Itinerary>();
                    foreach (var el in raw.Embedded.Itineraries) {
                        if (el != null)
                            page.Content.Add(new Itinerary(el));
                    }
                    page.Pageable = raw.Page;
                    return page;
                });
        }
        public ApiRequest<ItineraryDto, Itinerary> SpringFind(int id) {
            return api
                .Get<ItineraryDto>($"/api/itineraries/{id}")
                .Query(new { projection = "populated" })
                .Json()
                .Map(raw => {
                    return new Itinerary(raw);
                });
        }
        public ApiRequest<ItineraryDto, Itinerary> SpringCreate(int dockId, string name, string description) {
            return api
                .Post<ItineraryDto>("/api/itineraries")
                .SetPayload(new { dock = BuildDockURI(dockId), name, description })
                .Map(x => {
                    return new Itinerary(x);
                })
                .Query(new { projection = "populated" })
                .Debug()
                .Json();
        }
        public ApiRequest<ItineraryDto, Itinerary> SpringUpdate(int id, int dockId, string name, string description) {
            return api
                .Put<ItineraryDto>($"/api/itineraries/{id}")
                .Query(new { projection = "populated" })
                .Debug()
                .SetPayload(new { dock = BuildDockURI(dockId), name, description })
                .Map(raw => new Itinerary(raw))
                .Json();
        }
        public ApiRequest<ItineraryDto, Itinerary> SpringDelete(int id) {
            return api
                .Delete<ItineraryDto>($"/api/itineraries/{id}")
                .Debug()
                .Map(raw => new Itinerary(raw));
        }

        public ApiRequest<SpringRes<EmbeddedStopovers>, List<Stopover>> SpringGetStopovers(int itineraryId) {
            return api
                .Get<SpringRes<EmbeddedStopovers>>($"/api/itineraries/{itineraryId}/stopovers")
                .Json()
                .Query(new { projection = "populated" })
                .Debug()
                .Map(raw => {
                    var list = new List<Stopover>();
                    if (raw != null) { foreach (var item in raw.Embedded.Stopovers) { list.Add(new Stopover(item)); } }
                    return list;
                });
        }
        public ApiRequest<StopoverDto, Stopover> SpringAddStopover(int itineraryId, int dockId, int distance) {
            return api
                .Post<StopoverDto>("/api/stopovers")
                .Query(new { projection = "populated" })
                .Debug()
                .SetPayload(new {
                    itinerary = BuildItineraryURI(itineraryId),
                    dock = BuildDockURI(dockId),
                    distance
                })
                .Json()
                .Map(x => new Stopover(x));
        }
        public ApiRequest<string, string> SpringDeleteStopover(int stopoverId) {
            return api
                .Delete<string>($"/api/stopovers/{stopoverId}")
                .Debug()
                .ExpectNoContent();
        }


        [Obsolete]
        public ApiRequest<ApiResponse<List<ItineraryDto>>, List<ItineraryDto>> List() {
            return api
                .Get<ApiResponse<List<ItineraryDto>>>("/itineraries")
                .Json()
                .Map(raw => {
                    var list = new List<ItineraryDto>();
                    if (raw != null) {
                        return raw.Data;
                    }
                    return list;
                });
        }
        [Obsolete]
        public ApiRequest<ApiResponse<ItineraryDto>, ItineraryDto> Find(int id) {
            return api
                .Get<ApiResponse<ItineraryDto>>($"/itineraries/{id}")
                .Query(new { projection = "populated" })
                .Json()
                .Map(raw => {
                    return raw.Data;
                });
        }
        [Obsolete]
        public ApiRequest<ApiResponse<ItineraryDto>, ItineraryDto> Create(int dockId, string name, string description) {
            return api
                .Post<ApiResponse<ItineraryDto>>("/itineraries")
                .SetPayload(new { dock_id = dockId, name, description })
                .Map(x => {
                    return x.Data;
                })
                .Json();
        }
        [Obsolete]
        public ApiRequest<ApiResponse<ItineraryDto>, ItineraryDto> Update(int id, int dockId, string name, string description) {
            return api
                .Put<ApiResponse<ItineraryDto>>($"/itineraries/{id}")
                .SetPayload(new { dock_id = dockId, name, description })
                .Map(raw => raw.Data)
                .Json();
        }
        [Obsolete]
        public ApiRequest<string, string> Delete(int id) {
            return api
                .Delete<string>($"/itineraries/{id}")
                .ExpectNoContent();
        }
        [Obsolete]
        public ApiRequest<ApiResponse<List<StopoverDto>>, List<Stopover>> GetStopovers(int itineraryId) {
            return api
                .Get<ApiResponse<List<StopoverDto>>>($"/stopovers?itinerary_id={itineraryId}")
                .Json()
                .Map(raw => {
                    var list = new List<Stopover>();
                    if (raw != null) { foreach (var item in raw.Data) { list.Add(new Stopover(item)); } }
                    return list;
                });
        }
        [Obsolete]
        public ApiRequest<ApiResponse<StopoverDto>, Stopover> AddStopover(int itineraryId, int dockId, int distance) {
            return api
                .Post<ApiResponse<StopoverDto>>("/stopovers")
                .SetPayload(new { itinerary_id = itineraryId, dock_id = dockId, distance })
                .Json()
                .Map(x => {
                    return new Stopover(x.Data);
                });
        }
        [Obsolete]
        public ApiRequest<string, string> DeleteStopover(int stopoverId) {
            return api
                .Delete<string>($"/stopovers/{stopoverId}")
                .ExpectNoContent();
        }
        [Obsolete]
        public class ApiResponse {
            [JsonPropertyName("data")]
            public List<ItineraryDto> Data { get; set; }
        }

        [Obsolete]
        public class ApiResponseOne {
            public ItineraryDto data { get; set; }
        }

        [Obsolete]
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

        [Obsolete]
        public async Task<List<ItineraryDto>> list() {
            ApplyAuthHeader();
            try {
                var response = await _httpClient.GetStreamAsync($"{_authService.BaseUrl}/itineraries/");
                var options = new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var result = await System.Text.Json.JsonSerializer.DeserializeAsync<ApiResponse>(response, options);
                return result?.Data ?? new List<ItineraryDto>();
            } catch (HttpRequestException) {
                // Manejo de errores / logging
                return new List<ItineraryDto>();
            }
        }

        [Obsolete]
        public async Task<List<Stopover>> list(int itineraryId) {
            ApplyAuthHeader();
            try {
                var response = await _httpClient.GetStreamAsync($"{_authService.BaseUrl}/stopovers?itinerary_id={itineraryId}");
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

        [Obsolete]
        public async Task<ItineraryDto?> findById(int id) {
            ApplyAuthHeader();
            try {
                var response = await _httpClient.GetStreamAsync($"{_authService.BaseUrl}/itineraries/{id}/");
                var options = new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var result = await System.Text.Json.JsonSerializer.DeserializeAsync<ApiResponseOne>(response, options);
                return result.data ?? null;
            } catch (HttpRequestException) {
                // Manejo de errores / logging
                return null;
            }
        }
        
        [Obsolete]
        public async Task<ItineraryDto?> create(int dockId, string name, string description) {
            ApplyAuthHeader();
            try {
                var payload = new {
                    dock_id = dockId,
                    name,
                    description
                };
                var response = await _httpClient.PostAsJsonAsync($"{_authService.BaseUrl}/itineraries", payload);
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

        [Obsolete]
        public async Task<ItineraryDto?> edit(int id, int dockId, string name, string description) {
            ApplyAuthHeader();
            try {
                var payload = new {
                    dock_id = dockId,
                    name,
                    description
                };
                var response = await _httpClient.PutAsJsonAsync($"{_authService.BaseUrl}/itineraries/{id}", payload);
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

        [Obsolete]
        public async Task<bool> createStopover(int itineraryId, int dockId, int distance) {
            ApplyAuthHeader();
            Debug.WriteLine($"Argumentos recibidos: Itinerario #{itineraryId}, Muelle #{dockId}, Distancia: {distance}");
            try {
                var payload = new {
                    itinerary_id = itineraryId,
                    dock_id = dockId,
                    distance = distance
                };

                var response = await _httpClient.PostAsJsonAsync($"{_authService.BaseUrl}/stopovers", payload);


                return response.IsSuccessStatusCode;
            } catch (Exception ex) {
                return false;
            }
        }

        [Obsolete]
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

        [Obsolete]
        public async Task<bool> delete(int id) {
            Debug.WriteLine($"Id de itinerario a borrar: #{id}");
            ApplyAuthHeader();
            try {
                var response = await _httpClient.DeleteAsync($"{_authService.BaseUrl}/itineraries/{id}");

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
