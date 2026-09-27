using Aconcagua.Models.Api;
using Aconcagua.Models.Classic.Hydrology;
using Aconcagua.Services.Api;
using Aconcagua.Services.Api.Impl;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;

namespace Aconcagua.Services.Classic.Hydrology.Impl {
    public class NetworkStationServiceImpl : NetworkStationService {
        private readonly HttpClient _httpClient;
        private readonly AuthService _authService;
        private readonly ApiService _apiService;
        public NetworkStationServiceImpl(HttpClient httpClient, AuthService authService) {
            _httpClient = httpClient;
            _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
            _authService = authService;
            /* _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _authService.Token); //*/
            _apiService = new ApiServiceImpl(_httpClient, _authService);
        }
        public ApiRequest<SpringPageRes<EmbeddedNetworkStations>, Page<NetworkStation>> Search() {
            return _apiService
                .Get<SpringPageRes<EmbeddedNetworkStations>>("/api/networkStations")
                .Query(new { projection = "full" })
                .Map(res => {
                    var page = new Page<NetworkStation>();
                    foreach (var item in res.Embedded.NetworkStations) {
                        page.Content.Add(item);
                    }
                    page.Pageable = res.Page;
                    return page;
                })
                .Json().Debug();
        }

        public ApiRequest<SpringPageRes<EmbeddedNetworkStations>, Page<NetworkStation>> SearchSync(int page, int size) {
            return _apiService
                .Get<SpringPageRes<EmbeddedNetworkStations>>("/api/networkStations/search/findByStationsToSync_SyncTrue")
                .Query(new { projection = "full", page, size })
                .Map(res => {
                    var page = new Page<NetworkStation>();
                    foreach (var item in res.Embedded.NetworkStations) {
                        page.Content.Add(item);
                    }
                    page.Pageable = res.Page;
                    return page;
                })
                .Json().Debug();
        }

        public ApiRequest<SpringPageRes<EmbeddedNetworkStations>, Page<NetworkStation>> SearchBySource(long sourceId) {
            return _apiService
                .Get<SpringPageRes<EmbeddedNetworkStations>>("/api/networkStations/search/findBySource_Id")
                .Query(new { projection = "full", sourceId })
                .Map(res => {
                    var page = new Page<NetworkStation>();
                    foreach (var item in res.Embedded.NetworkStations) {
                        page.Content.Add(item);
                    }
                    return page;
                })
                .Json().Debug();
        }

        public ApiRequest<NetworkStation, NetworkStation> FindById(long id) {
            return _apiService
                .Get<NetworkStation>($"/api/networkStations/{id}")
                .Query(new { projection = "full" })
                .Json().Debug();
        }




    }
}
