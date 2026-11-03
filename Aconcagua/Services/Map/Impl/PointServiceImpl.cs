using Aconcagua.Core.App;
using Aconcagua.Models.Api;
using Aconcagua.Models.Map;
using Aconcagua.Services.Api;
using Aconcagua.Services.Api.Impl;
using System.Globalization;
using System.Net.Http;
using System.Net.Http.Headers;

namespace Aconcagua.Services.Map.Impl {
    public class PointServiceImpl : PointService {
        private readonly HttpClient _httpClient;
        private readonly AuthService _authService;
        private readonly ApiService _apiService;
        public PointServiceImpl(HttpClient httpClient, AuthService authService) {
            _httpClient = httpClient;
            _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
            _authService = authService;
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _authService.Token);
            _apiService = new ApiServiceImpl(_httpClient, _authService);
        }
        public ApiRequest<Point, Point> Create(PointCreationRequest request) {
            return _apiService
                .Post<Point>($"/api/points")
                .SetPayload(request)
                .Json().Debug();
        }
        public ApiRequest<List<Point>, List<Point>> ListAll() {
            return _apiService
                .Get<List<Point>>($"/maps/points/all")
                .Json().Debug();
        }
        public ApiRequest<List<Point>, List<Point>> ListByVia(int viaId) {
            return _apiService
                .Get<List<Point>>($"/maps/points/filter")
                .Query(new { via = viaId.ToString() })
                .Json().Debug();
        }

        public ApiRequest<Point, Point> FindById(long id) {
            return _apiService
                .Get<Point>($"/api/points/{id}")
                .Json().Debug();
        }
        public ApiRequest<Point, Point> Edit(long id, PointUpdateRequest request) {
            return _apiService
                .Patch<Point>($"/api/points/{id}")
                .SetPayload(request)
                .Json().Debug();
        }

        public ApiRequest<Point, Point> ConnectNavigable(long originId, NavigableConnectionRequest request) {
            return _apiService
                .Post<Point>($"/maps/points/i/{originId}/navigable-routes")
                .SetPayload(request)
                .Json().Debug();
        }

        public ApiRequest<NavigablePointResponse, NavigablePointResponse> CreatePointAndNavigable(long originId, NavigablePointRequest request) {
            return _apiService
                .Post<NavigablePointResponse>($"/maps/points/i/{originId}/navigable-routes/new-target")
                .SetPayload(request)
                .Json().Debug();
        }

        public ApiRequest<Point, Point> ConnectWalkable(long originId, WalkableConnectionRequest request) {
            return _apiService
                .Post<Point>($"/maps/points/i/{originId}/walkable-routes")
                .SetPayload(request)
                .Json().Debug();
        }

        public ApiRequest<NavigablePointResponse, NavigablePointResponse> CreatePointAndWalkable(long originId, WalkablePointRequest request) {
            return _apiService
                .Post<NavigablePointResponse>($"/maps/points/i/{originId}/walkable-routes/new-target")
                .SetPayload(request)
                .Json().Debug();
        }

        public ApiRequest<object, object> Delete(long id) {
            return _apiService
                .Delete<object>($"/api/points/{id}")
                .Json().Debug();
        }

        public ApiRequest<List<Point>, List<Point>> FindInArea(double n, double s, double w, double e) {
            var inv = CultureInfo.InvariantCulture;
            return _apiService
                .Get<List<Point>>($"/maps/points/area?n={n.ToString(inv)}&s={s.ToString(inv)}&w={w.ToString(inv)}&e={e.ToString(inv)}")
                .Json().Debug();
        }

        public ApiRequest<List<Point>, List<Point>> BulkLoad(TnetFile tnetFile) {
            return _apiService
                .Post<List<Point>>($"/maps/points/bulk-load")
                .SetPayload(tnetFile)
                .Json().Debug();
        }


        public ApiRequest<object, object> UpdateNavigableDistance(long id, double distance) {
            return _apiService
                .Patch<object>($"/maps/edges/n/{id}")
                .SetPayload(new EdgeDistanceUpdateRequest { Distance = distance })
                .Json().Debug()
                .ExpectNoContent();
        }

        public ApiRequest<object, object> UpdateWalkableDistance(long id, double distance) {
            return _apiService
                .Patch<object>($"/maps/edges/w/{id}")
                .SetPayload(new EdgeDistanceUpdateRequest { Distance = distance })
                .Json().Debug()
                .ExpectNoContent();
        }

        public ApiRequest<List<Point>, List<Point>> LoadRouteServiceables(string routeId) {
            return _apiService
                .Get<List<Point>>($"/maps/points/routes/{routeId}/serviceable")
                .Json().Debug();
        }

        public ApiRequest<Point, Point> ConnectRoute(long originId, ServiceableRouteRequest request) {
            return _apiService
                .Post<Point>($"/maps/points/i/{originId}/serviceable-routes")
                .SetPayload(request)
                .Json().Debug();
        }

        public ApiRequest<object, object> DeleteServiceable(long id) {
            return _apiService
                .Delete<object>($"/maps/edges/s/{id}")
                .Json().Debug();
        }

        public ApiRequest<object, object> DeleteNavigable(long id) {
            return _apiService
                .Delete<object>($"/maps/edges/n/{id}")
                .Json().Debug();
        }

        public ApiRequest<object, object> DeleteWalkable(long id) {
            return _apiService
                .Delete<object>($"/maps/edges/w/{id}")
                .Json().Debug();
        }

    }
}
