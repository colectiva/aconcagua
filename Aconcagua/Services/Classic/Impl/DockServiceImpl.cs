using Aconcagua.Core.Geo;
using Aconcagua.Models.Api;
using Aconcagua.Models.Classic;
using Aconcagua.Services.Api;
using Aconcagua.Services.Api.Impl;
using GMap.NET;
using System.Globalization;
using System.Net.Http;
using System.Net.Http.Headers;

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
        public ApiRequest<DockDto, Dock> Create(DockCreationRequest request) {
            return _apiService
                .Post<DockDto>("/api/docks")
                .Query(new { projection = "populated" })
                .Json()
                .SetPayload(request)
                .Map(Dock.Create);
        }
        public ApiRequest<DockDto,Dock> Update(int id, DockUpdateRequest request) {
            return _apiService
                .Put<DockDto>($"/docks/{id}")
                .Query(new { projection = "populated" })
                .Json().Debug()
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
                .Query(new { projection = "populated" })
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
                .Query(new { projection = "populated" })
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
                .Query(new { page, size, projection = "populated" })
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
        public ApiRequest<SpringPageRes<EmbeddedDocks>, Page<Dock>> FindNearestDocks(PointLatLng position, int size) {
            string latitude = position.Lat.ToString(CultureInfo.InvariantCulture);
            string longitude = position.Lng.ToString(CultureInfo.InvariantCulture);
            return _apiService
                .Get<SpringPageRes<EmbeddedDocks>>("/api/docks/search/findNearby")
                .Query(new { lat = latitude, lng = longitude, size, projection = "populated" })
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


        public ApiRequest<SpringPageRes<EmbeddedDocks>, Page<Dock>> Search(string q, PointLatLng position, int page, int size) {
            string latitude = position.Lat.ToString(CultureInfo.InvariantCulture);
            string longitude = position.Lng.ToString(CultureInfo.InvariantCulture);
            return _apiService
                .Get<SpringPageRes<EmbeddedDocks>>("/api/docks/search/findNearby")
                .Query(new { lat = latitude, lng = longitude, page, size, projection = "populated", q })
                .Debug()
                .Map(raw => {
                    var page = new Page<Dock>();
                    foreach (var dock in raw.Embedded.Docks) {
                        if (dock != null) {
                            var ds = Dock.Create(dock);
                            ds.Distance = new Distance(GeoCalculator.GetDistance(position, ds.Position));
                            page.Content.Add(ds);
                        }
                    }
                    page.Pageable = raw.Page;
                    return page;
                });
        }
    }
}
