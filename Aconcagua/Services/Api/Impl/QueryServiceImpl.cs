using Aconcagua.Models.Api;
using Aconcagua.Models.Api.Queries;
using Aconcagua.Models.Classic;
using Aconcagua.Services.Api;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace Aconcagua.Services.Api.Impl {
    public class QueryServiceImpl : QueryService {
        private readonly HttpClient _httpClient;
        private readonly AuthService _authService;
        private readonly ApiService api;

        public QueryServiceImpl(HttpClient httpClient, AuthService authService) {
            this._httpClient = httpClient;
            this._authService = authService;
            _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
            this.api = new ApiServiceImpl(_httpClient, _authService);
        }

        public ApiRequest<List<NextTripDto>, List<NextTrip>> SpringFindNextTrip(NextTripRequest request) {
            return api
                .Get<List<NextTripDto>>($"/api/next-trips")
                .Query(new {
                    origin = request.OriginId,
                    destination = request.DestinationId,
                    time = request.Time.ToShortTimeString(),
                    weekday = request.Weekday,
                    date = request.Date.ToString("yyyy-MM-dd")
                })
                .Json()
                .Debug()
                .Map(arr => {
                    var list = new List<NextTrip>();
                    foreach (var item in arr) {
                        list.Add(new NextTrip(item));
                    }
                    return list;
                });
        }

        public ApiRequest<DockRouteResponse, DockRouteResponse> FindDockRoute(int routeId, DockRouteRequest request) {
            return api
                .Post<DockRouteResponse>($"/routes/{routeId}/geometry")
                .Json()
                .SetPayload(request)
                .Debug();
        }

        public ApiRequest<List<TripDto>, List<Trip>> FindCombinedTrips(TripQuery query) {
            return api
                .Get<List<TripDto>>($"/api/combined-trips")
                .Query(new {
                    origin = query.Origin,
                    destination = query.Destination,
                    time = query.Time.ToString("HH:mm"),
                    date = query.Date.ToString("yyyy-MM-dd"),
                    minTransferMinutes = query.MinTransferMinutes,
                    maxTransfers = query.MaxTransfers,
                    limit = query.Limit
                })
                .Map(x => x.ConvertAll(Trip.Mapper))
                .Json().Debug();
        }

    }
}
