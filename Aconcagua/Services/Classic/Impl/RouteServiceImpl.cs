using Aconcagua.Models.Api;
using Aconcagua.Models.Classic;
using Aconcagua.Services.Api;
using Aconcagua.Services.Api.Impl;
using System.Net.Http;
using System.Net.Http.Headers;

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
        public string BuildBranchURI(int id) {
            return $"{_authService.BaseUrl}/api/branches/{id}";
        }
        public string BuildStationURI(int id) {
            return $"{_authService.BaseUrl}/api/networkStations/{id}";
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
                    page.Pageable = res.Page;
                    return page;
                });
        }

        public ApiRequest<SpringRes<EmbeddedRoute>, List<Route>> FindByBranch(int branchId) {
            return api
                .Get<SpringRes<EmbeddedRoute>>($"/api/branches/{branchId}/routes")
                .Query(new { projection = "populated" })
                .Json()
                .Debug()
                .Map(res => {
                    var page = new List<Route>();
                    foreach (var item in res.Embedded.Routes) {
                        page.Add(new Route(item));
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
                    description = request.Description,
                    name = request.Name,
                    startTime = request.StartTime,
                    branchId = request.BranchId,
                    original = request.Original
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
                    description = request.Description,
                    name = request.Name,
                    branch = BuildBranchURI(request.BranchId),
                    original = request.Original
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


        public ApiRequest<RouteConditionDto, RouteCondition> AddCondition(RouteConditionCreationRequest request) {
            return api
                .Post<RouteConditionDto>("/api/routeConditions")
                .Query(new { projection = "full" })
                .Json().SetPayload(new {
                    station = BuildStationURI(request.StationId),
                    minLevel = request.MinLevel,
                    maxLevel = request.MaxLevel,
                    route = BuildRouteURI(request.RouteId)
                })
                .Map(x => new RouteCondition(x))
                .Debug();
        }
        public ApiRequest<SpringRes<EmbeddedRouteCondition>, List<RouteCondition>> GetConditions(int routeId) {
            return api
                .Get<SpringRes<EmbeddedRouteCondition>>($"/api/routes/{routeId}/conditions")
                .Query(new { projection = "full" })
                .Json().Debug()
                .Map(x => {
                    var list = new List<RouteCondition>();
                    foreach (var item in x.Embedded.RouteConditions) {
                        list.Add(new RouteCondition(item));
                    }
                    return list;
                });
        }
        public ApiRequest<RouteConditionDto, RouteCondition> DeleteCondition(int conditionId) {
            return api
                .Delete<RouteConditionDto>($"/api/routeConditions/{conditionId}")
                .Query(new { projection = "full" })
                .Json().Debug()
                .Map(x => new RouteCondition(x));
        }

    }
}
