using Aconcagua.Models.Api;
using Aconcagua.Models.Classic;
using Aconcagua.Services.Api;
using Aconcagua.Services.Api.Impl;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;

namespace Aconcagua.Services.Classic.Impl {
    public class CompanyServiceImpl : CompanyService {
        private readonly HttpClient _httpClient;
        private readonly AuthService _authService;
        private readonly ApiService api;

        public CompanyServiceImpl(HttpClient httpClient, AuthService authService) {
            this._httpClient = httpClient;
            this._authService = authService;
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _authService.Token);
            this.api = new ApiServiceImpl(_httpClient, _authService);
        }

        public ApiRequest<SpringPageRes<EmbeddedCompanies>, Page<Company>> SpringList() {
            return api
                .Get<SpringPageRes<EmbeddedCompanies>>("/api/companies")
                .Json()
                .Map(res => {
                    var page = new Page<Company>();
                    foreach (var item in res.Embedded.Companies) {
                        page.Content.Add(item);
                    }
                    return page;
                });
        }

        [Obsolete]
        public async Task<List<Company>> List() {
            try {
                var response = await _httpClient.GetStreamAsync($"{_authService.BaseUrl}/companies/");
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var result = await JsonSerializer.DeserializeAsync<ApiResponse<List<Company>>>(response, options);
                if(result == null) { return new List<Company>(); }
                return result.Data;
            } catch (HttpRequestException) {
                return new List<Company>();
            }
        }



    }
}
