using Aconcagua.Models.Api;
using Aconcagua.Models.Classic;
using Aconcagua.Services.Api;
using Aconcagua.Services.Api.Impl;
using System.Diagnostics;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace Aconcagua.Services.Classic.Impl {
    public class RouteServiceImpl : RouteService {
        private readonly HttpClient _httpClient;
        private readonly AuthService _authService;
        private readonly ApiService api;

        public RouteServiceImpl(HttpClient httpClient, AuthService authService) {
            this._httpClient = httpClient;
            this._authService = authService;
            _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _authService.Token);
            this.api = new ApiServiceImpl(httpClient, authService);
        }

        private void ApplyAuthHeader() {
            if (_authService.IsAuthenticated) {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", _authService.Token);
            }
        }


        public string BuildDockURI(int dockId) {
            return $"{_authService.BaseUrl}/api/docks/{dockId}";
        }

        public string BuildItineraryURI(int itineraryId) {
            return $"{_authService.BaseUrl}/api/itineraries/{itineraryId}";
        }

        public string BuildRouteURI(int routeId) {
            return $"{_authService.BaseUrl}/api/routes/{routeId}";
        }

        public string BuildCompanyURI(int id) {
            return $"{_authService.BaseUrl}/api/companies/{id}";
        }

        public ApiRequest<RouteDto, Route> SpringFind(int id) {
            return api
                .Get<RouteDto>($"/api/routes/{id}")
                .Query(new { projection = "populated" })
                .Json().Debug()
                .Map(res => new Route(res));
        }
        public ApiRequest<SpringPageRes<EmbeddedRoute>, Page<Route>> SpringList() {
            return api
                .Get<SpringPageRes<EmbeddedRoute>>("/api/routes")
                .Query(new { projection = "populated" })
                .Json()
                .Debug()
                .Map(res => {
                    var page = new Page<Route>();
                    foreach (var item in res.Embedded.Routes) {
                        page.Content.Add(new Route(item));
                    }
                    return page;
                });
        }

        public ApiRequest<SpringPageRes<EmbeddedRoute>, Page<Route>> SpringPage(int page, int size) {
            return api
                .Get<SpringPageRes<EmbeddedRoute>>("/api/routes")
                .Query(new { projection = "populated", page, size })
                .Json()
                .Debug()
                .Map(res => {
                    var page = new Page<Route>();
                    foreach (var item in res.Embedded.Routes) {
                        page.Content.Add(new Route(item));
                    }
                    page.Pageable = res.Page;
                    return page;
                });
        }

        public ApiRequest<SpringPageRes<EmbeddedSchedules>, Page<Schedule>> SpringGetSchedules(int id) {
            return api
                .Get<SpringPageRes<EmbeddedSchedules>>($"/api/routes/{id}/schedules")
                .Json().Debug()
                .Query(new { projection = "populated" })
                .Map(res => {
                    var page = new Page<Schedule>();
                    foreach (var item in res.Embedded.Schedules) {
                        page.Content.Add(new Schedule(item));
                    }
                    return page;
                });
        }
        public ApiRequest<RouteDto, Route> SpringCreate(RouteCreationRequest request) {
            return api
                .Post<RouteDto>("/api/routes/generate")
                .SetPayload(new {
                    itineraryId = request.ItineraryId,
                    companyId = request.CompanyId,
                    description = request.Description,
                    availability = request.Availability,
                    name = request.Name,
                    startTime = request.StartTime
                })
                .Query(new { projection = "populated" })
                .Debug()
                .Map(res => new Route(res));
        }
        public ApiRequest<RouteDto, Route> SpringUpdate(int id, RouteUpdateRequest request) {
            return api
                .Put<RouteDto>($"/api/routes/{id}")
                .Json()
                .SetPayload(new {
                    itinerary = BuildItineraryURI(request.ItineraryId),
                    company = BuildCompanyURI(request.CompanyId),
                    description = request.Description,
                    availability = request.Availability,
                    name = request.Name
                })
                .Debug()
                .Query(new { projection = "populated" })
                .Map(raw => new Route(raw));
        }
        public ApiRequest<RouteDto, Route> SpringDelete(int id) {
            return api
                .Delete<RouteDto>($"/api/routes/{id}")
                .Query(new { projection = "populated" })
                .Json().Debug()
                .Map(res => new Route(res));
        }
        public ApiRequest<ScheduleDto, Schedule> SpringCreateSchedule(int routeId, int dockId, TimeOnly time) {
            return api
                .Post<ScheduleDto>("/api/schedules")
                .SetPayload(new {
                    route = BuildRouteURI(routeId),
                    dock = BuildDockURI(dockId),
                    time = time.ToShortTimeString()
                })
                .Json().Debug()
                .Map(x => new Schedule(x));
        }
        public ApiRequest<ScheduleDto, Schedule> SpringDeleteSchedule(int scheduleId) {
            return api
                .Delete<ScheduleDto>($"/api/schedules/{scheduleId}")
                .Json().Debug()
                .Map(x => new Schedule(x));
        }



        [Obsolete]
        public ApiRequest<ApiResponse<List<RouteDto>>, List<Route>> List() {
            return api
                .Get<ApiResponse<List<RouteDto>>>("/routes")
                .Json()
                .Map(data => {
                    var list = new List<Route>();
                    if (data == null) return list;
                    foreach (var routeDto in data.Data) {
                        list.Add(new Route(routeDto));
                    }
                    return list;
                });
        }
        [Obsolete]
        public ApiRequest<ApiResponse<RouteDto>, Route> Find(int id) {
            return api
                .Get<ApiResponse<RouteDto>>($"/routes/{id}")
                .Json()
                .Map(raw => {
                    return new Route(raw.Data);
                });
        }
        [Obsolete]
        public ApiRequest<ApiResponse<List<ScheduleDto>>, List<ScheduleDto>> GetSchedules(int id) {
            return api
                .Get<ApiResponse<List<ScheduleDto>>>($"/schedules?route={id}")
                .Json()
                .Map(raw => {
                    if (raw == null) 
                        return new List<ScheduleDto>(); 
                    return raw.Data;
                });
        }
        [Obsolete]
        public ApiRequest<RouteDto, Route> Create(RouteCreationRequest request) {
            return api
                .Post<RouteDto>("/routes")
                .SetPayload(request)
                .Map(raw => new Route(raw));
        }
        [Obsolete]
        public ApiRequest<ApiResponse<RouteDto>, Route> Update(int id, RouteUpdateRequest request) {
            return api
                .Put<ApiResponse<RouteDto>>($"/routes/{id}")
                .Json().SetPayload(request)
                .Map(raw => new Route(raw.Data));
        }
        [Obsolete]
        public ApiRequest<string, string> Delete(int id) {
            return api
                .Delete<string>($"/routes/{id}")
                .ExpectNoContent();
        }
        [Obsolete]
        public ApiRequest<ApiResponse<ScheduleDto>, ScheduleDto> CreateSchedule(int routeId, int dockId, TimeOnly time) {
            return api
                .Post<ApiResponse<ScheduleDto>>("/schedules")
                .SetPayload(new {
                    route_id = routeId,
                    dock_id = dockId,
                    time = time.ToShortTimeString()
                })
                .Map(x => x.Data);
        }
        [Obsolete]
        public ApiRequest<string, string> DeleteSchedule(int id) {
            return api
                .Delete<string>($"/schedules/{id}")
                .ExpectNoContent();
        }
        [Obsolete]
        public async Task<List<Route>> _List() {
            try {
                var response = await _httpClient.GetStreamAsync($"{_authService.BaseUrl}/routes/");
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
        [Obsolete]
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
        [Obsolete]
        public async Task<List<ScheduleDto>> GetSchedulesFrom(int id) {
            try {
                var response = await _httpClient.GetStreamAsync($"{_authService.BaseUrl}/schedules?route={id}");
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var result = await JsonSerializer.DeserializeAsync<ApiResponse<List<ScheduleDto>>>(response, options);
                var list = new List<ScheduleDto>();
                if (result != null || result.Data != null) return result.Data;
                else return list;
            } catch (HttpRequestException) {
                return new List<ScheduleDto>();
            }
        }
        [Obsolete]
        public async Task<Route?> _Create(RouteCreationRequest request) {
            ApplyAuthHeader();
            try {
                var response = await _httpClient.PostAsJsonAsync($"{_authService.BaseUrl}/routes", request);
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
        [Obsolete]
        public async Task<Route?> _Update(int id, RouteUpdateRequest request) {
            ApplyAuthHeader();
            try {
                var response = await _httpClient.PostAsJsonAsync($"{_authService.BaseUrl}/routes/{id}", request);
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
        [Obsolete]
        public async Task<bool> _Delete(int id) {
            ApplyAuthHeader();
            try {
                var response = await _httpClient.DeleteAsync($"{_authService.BaseUrl}/routes/{id}/");
                response.EnsureSuccessStatusCode();
            } catch (HttpRequestException) {
                return false;
            }
            return true;
        }
        [Obsolete]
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
                var response = await _httpClient.PostAsJsonAsync($"{_authService.BaseUrl}/schedules", payload);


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
        [Obsolete]
        public async Task<bool> deleteSchedule(int scheduleId) {
            Debug.WriteLine($"Id de horario a borrar: #{scheduleId}");
            ApplyAuthHeader();
            try {
                var response = await _httpClient.DeleteAsync($"{_authService.BaseUrl}/schedules/{scheduleId}");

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
