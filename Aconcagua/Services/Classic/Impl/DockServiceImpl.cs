using Aconcagua.Core.Geo;
using Aconcagua.Models.Api;
using Aconcagua.Models.Classic;
using Aconcagua.Services.Api;
using Aconcagua.Services.Api.Impl;
using GMap.NET;
using System.Diagnostics;
using System.Globalization;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace Aconcagua.Services.Classic.Impl {
    public class DockServiceImpl : DockService {
        private readonly HttpClient _httpClient;
        private readonly AuthService _authService;
        private readonly ApiService _apiService;

        public DockServiceImpl(HttpClient httpClient, AuthService authService) {
            _httpClient = httpClient;
            _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
            _authService = authService;
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _authService.Token);
            _apiService = new ApiServiceImpl(_httpClient, _authService);
        }


        private void ApplyAuthHeader() {
            if (_authService.IsAuthenticated) {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", _authService.Token);
            }
        }

        public ApiRequest<DockDto, Dock> Create(DockCreationRequest request) {
            return _apiService
                .Post<DockDto>("/api/docks")
                .Json()
                .SetPayload(request)
                .Map(Dock.Create);
        }

        public ApiRequest<DockDto,Dock> Update(int id, DockCreationRequest request) {
            return _apiService
                .Put<DockDto>($"/api/docks/{id}")
                .Json()
                .SetPayload(request)
                .Map(Dock.Create);
        }

        public ApiRequest<string, string> Delete(int id) {
            return _apiService
                .Delete<string>($"/api/docks/{id}")
                .ExpectNoContent();
        }

        public ApiRequest<ApiResponse<List<DockDto>>, List<Dock>> List() {
            return _apiService
                .Get<ApiResponse<List<DockDto>>>("/api/docks")
                .Map(raw => {
                    var list = new List<Dock>();
                    foreach (var dock in raw.Data) {
                        if (dock != null)
                            list.Add(Dock.Create(dock));
                    }
                    return list;
                });
        }

        public ApiRequest<SpringPageRes<EmbeddedDocks>, Page<Dock>> SpringList() {
            return _apiService
                .Get<SpringPageRes<EmbeddedDocks>>("/api/docks")
                .Json()
                .Map(raw => {
                    var page = new Page<Dock>();
                    foreach (var dock in raw.Embedded.Docks) {
                        if (dock != null)
                            page.Content.Add(Dock.Create(dock));
                    }
                    page.Pageable = raw.Page;
                    return page;
                });
        }

        public ApiRequest<SpringPageRes<EmbeddedDocks>, Page<Dock>> SpringPage(int page, int size) {
            return _apiService
                .Get<SpringPageRes<EmbeddedDocks>>("/api/docks")
                .Query(new { page, size })
                .Json()
                .Map(raw => {
                    var page = new Page<Dock>();
                    foreach (var dock in raw.Embedded.Docks) {
                        if (dock != null)
                            page.Content.Add(Dock.Create(dock));
                    }
                    page.Pageable = raw.Page;
                    return page;
                });
        }


        [Obsolete]
        public async Task<Dock?> __deprecated_Create(DockCreationRequest request) {
            try {
                using var client = new HttpClient();
                var json = JsonSerializer.Serialize(request);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsJsonAsync($"{_authService.BaseUrl}/docks/", request);
                string responseBody = await response.Content.ReadAsStringAsync();
                Debug.WriteLine($"Status: {response.StatusCode} | Body: {responseBody}");
                if (response.IsSuccessStatusCode) {
                    var result = await response.Content.ReadFromJsonAsync<DockDto>();
                    if(result != null) return Dock.Create(result);
                }
                return null;
            } catch (Exception ex) {
                return null;
            }
        }

        [Obsolete]
        public async Task<Dock?> __deprecated_Update(int id, DockCreationRequest request) {
            try {
                using var client = new HttpClient();
                var json = JsonSerializer.Serialize(request);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PutAsJsonAsync($"{_authService.BaseUrl}/docks/{id}", request);
                string responseBody = await response.Content.ReadAsStringAsync();
                Debug.WriteLine($"Status: {response.StatusCode} | Body: {responseBody}");
                if (response.IsSuccessStatusCode) {
                    var result = await response.Content.ReadFromJsonAsync<DockDto>();
                    if (result != null) return Dock.Create(result);
                }
                return null;
            } catch (Exception ex) {
                return null;
            }
        }

        

        [Obsolete]
        public async Task<List<Dock>> GetDocksAsync() {
            try {
                Debug.WriteLine($"GET {_authService.BaseUrl}/docks/");
                var response = await _httpClient.GetStreamAsync($"{_authService.BaseUrl}/docks/");
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var result = await JsonSerializer.DeserializeAsync<ApiResponse<List<DockDto>>>(response, options);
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

        [Obsolete]
        public async Task<Boolean> deleteAsync(int dockId) {
            ApplyAuthHeader();
            try {
                var response = await _httpClient.DeleteAsync($"{_authService.BaseUrl}/docks/{dockId}/");
                response.EnsureSuccessStatusCode();
            } catch (HttpRequestException) {
                return false;
            }
            return true;
        }

        public ApiRequest<SpringPageRes<EmbeddedDocks>, Page<Dock>> FindNearestDocks(PointLatLng position, int size) {
            string latitude = position.Lat.ToString(CultureInfo.InvariantCulture);
            string longitude = position.Lng.ToString(CultureInfo.InvariantCulture);
            return _apiService
                .Get<SpringPageRes<EmbeddedDocks>>("/api/docks/search/findNearby")
                .Query(new { lat = latitude, lng = longitude, size })
                .Debug()
                .Map(raw => {
                    var page = new Page<Dock>();
                    foreach (var dock in raw.Embedded.Docks) {
                        if (dock != null){
                            var ds = Dock.Create(dock);
                            ds.Distance = new Distance(GeoCalculator.GetDistance(position, ds.Position));
                            page.Content.Add(ds);
                        }
                    }
                    page.Pageable = raw.Page;
                    return page;
                });
        }

        [Obsolete]
        public async Task<List<Dock>> NearestDocks(GMap.NET.PointLatLng position, int count) {
            try {
                //var url = $"http://localhost:8000/docks/nearby/?latitude={position.Lat.ToString()}&longitude={position.Lng.ToString()}&size={count.ToString()}";
                string lat = position.Lat.ToString(CultureInfo.InvariantCulture);
                string lng = position.Lng.ToString(CultureInfo.InvariantCulture);
                var url = $"{_authService.BaseUrl}/docks/nearby/?latitude={lat}&longitude={lng}&size={count}";
                var response = await _httpClient.GetStreamAsync(url);
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var result = await JsonSerializer.DeserializeAsync<ApiResponse<List<DockDto>>>(response, options);
                var list = new List<Dock>();
                if (result == null) return list;
                foreach (var dockDto in result.Data) {
                    if (dockDto != null) {
                        var dock = Dock.Create(dockDto);
                        list.Add(dock);
                    }
                }
                return list;
            } catch (HttpRequestException) {
                return new List<Dock>();
            }
        }

    }
}
