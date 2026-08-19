using Aconcagua.Models;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace Aconcagua.Services.Impl {
    public class CompanyServiceImpl : CompanyService {
        private readonly HttpClient _httpClient;
        private readonly AuthService _authService;

        public CompanyServiceImpl(HttpClient httpClient, AuthService authService) {
            this._httpClient = httpClient;
            this._authService = authService;
        }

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
