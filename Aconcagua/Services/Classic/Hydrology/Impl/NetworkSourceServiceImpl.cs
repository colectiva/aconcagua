using Aconcagua.Models.Api;
using Aconcagua.Models.Classic.Hydrology;
using Aconcagua.Services.Api;
using Aconcagua.Services.Api.Impl;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;

namespace Aconcagua.Services.Classic.Hydrology.Impl {
    public class NetworkSourceServiceImpl : NetworkSourceService {
        private readonly HttpClient _httpClient;
        private readonly AuthService _authService;
        private readonly ApiService _apiService;
        public NetworkSourceServiceImpl(HttpClient httpClient, AuthService authService) {
            _httpClient = httpClient;
            _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
            _authService = authService;
            /* _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _authService.Token); //*/
            _apiService = new ApiServiceImpl(_httpClient, _authService);
        }
        public ApiRequest<SpringPageRes<EmbeddedNetworkSource>, Page<NetworkSource>> Search() {
            return _apiService
                .Get<SpringPageRes<EmbeddedNetworkSource>>("/api/networkSources")
                .Query(new { projection = "full" })
                .Map(res => {
                    var page = new Page<NetworkSource>();
                    foreach (var item in res.Embedded.NetworkSources) {
                        page.Content.Add(item);
                    }
                    return page;
                })
                .Json().Debug();
        }
        public ApiRequest<NetworkSource, NetworkSource> FindById(long id) {
            return _apiService
                .Get<NetworkSource>($"/api/networkSources/{id}")
                .Query(new { projection = "full" })
                .Json().Debug();
        }
    }
}
