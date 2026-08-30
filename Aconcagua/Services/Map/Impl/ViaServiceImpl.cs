using Aconcagua.Models.Api;
using Aconcagua.Models.Map;
using Aconcagua.Services.Api;
using Aconcagua.Services.Api.Impl;
using System.Net.Http;
using System.Net.Http.Headers;

namespace Aconcagua.Services.Map.Impl {
    public class ViaServiceImpl: ViaService {
        private readonly HttpClient _httpClient;
        private readonly AuthService _authService;
        private readonly ApiService _apiService;
        public ViaServiceImpl(HttpClient httpClient, AuthService authService) {
            _httpClient = httpClient;
            _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
            _authService = authService;
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _authService.Token);
            _apiService = new ApiServiceImpl(_httpClient, _authService);
        }
        public ApiRequest<ViaDto, Via> Create(ViaCreationRequest request) {
            return _apiService
                .Post<ViaDto>($"/api/vias")
                .SetPayload(request)
                .Query(new { projection = "populated" })
                .Map(res => { return new Via(res); })
                .Json().Debug();
        }
        public ApiRequest<ViaDto, Via> FindById(int id) {
            return _apiService
                .Get<ViaDto>($"/api/vias/{id}")
                .Query(new { projection = "populated" })
                .Map(res => { return new Via(res); })
                .Json().Debug();
        }
        public ApiRequest<SpringPageRes<EmbeddedVias>, Page<Via>> Page(int page, int size) {
            return _apiService
                .Get<SpringPageRes<EmbeddedVias>>($"/api/vias")
                .Query(new { projection = "populated", page, size })
                .Map(res => {
                    var pg = new Page<Via>();
                    foreach (var item in res.Embedded.Vias) {
                        pg.Content.Add(new Via(item));
                    }
                    pg.Pageable = res.Page;
                    return pg;
                })
                .Json().Debug();
        }
        public ApiRequest<ViaDto, Via> Update(int id, ViaCreationRequest request) {
            return _apiService
                .Put<ViaDto>($"/api/vias/{id}")
                .SetPayload(request)
                .Query(new { projection = "populated" })
                .Map(res => { return new Via(res); })
                .Json().Debug();
        }
        public ApiRequest<ViaDto, Via> Remove(int id) {
            return _apiService
                .Delete<ViaDto>($"/api/vias/{id}")
                .Query(new { projection = "populated" })
                .Map(res => { return new Via(res); })
                .Json().Debug();
        }
    }
}
