using Aconcagua.Models.Api;
using Aconcagua.Models.Api.Security;
using Aconcagua.Services.Map;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;

namespace Aconcagua.Services.Api.Impl {
    internal class BackupServiceImpl : BackupService {
        private readonly HttpClient _httpClient;
        private readonly AuthService _authService;
        private readonly ApiService _apiService;

        public BackupServiceImpl(HttpClient httpClient, AuthService authService) {
            _httpClient = httpClient;
            _authService = authService;
            _apiService = new ApiServiceImpl(_httpClient, _authService);
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _authService.Token);
        }


        public ApiRequest<List<Backup>, List<Backup>> GetBackups() {
            _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
            return _apiService
                .Get<List<Backup>>("/backups")
                .Json().Debug();
        }
        public ApiRequest<BackupMessage, BackupMessage> CreateBackup() {
            _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
            return _apiService
                .Post<BackupMessage>("/backups/export")
                .Json().Debug();
        }
        public ApiRequest<object, object> Download(string filename) {
            return _apiService
                .Get<object>($"/backups/download/{filename}")
                .Accept("application/octet-stream")
                .Debug();
        }

    }
}
