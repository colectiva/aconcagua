using Aconcagua.Models.Api;
using Aconcagua.Models.Classic;
using Aconcagua.Services.Api;
using Aconcagua.Services.Api.Impl;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;

namespace Aconcagua.Services.Classic.Impl {
    public class DailyOperationServiceImpl : DailyOperationService {
        private readonly HttpClient _httpClient;
        private readonly AuthService _authService;
        private readonly ApiService api;

        public DailyOperationServiceImpl(HttpClient httpClient, AuthService authService) {
            this._httpClient = httpClient;
            this._authService = authService;
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _authService.Token);
            this.api = new ApiServiceImpl(_httpClient, _authService);
        }


        public ApiRequest<DailyOperationDto, DailyOperation> Emit(DailyOperationCreationDto dto) {
            return api.Post<DailyOperationDto>("/api/dailyOperations")
                .SetPayload(dto)
                .Map(DailyOperation.Mapper)
                .Json().Debug();
        }

        public ApiRequest<DailyOperationDto, DailyOperation> Delete(int id) {
            return api.Delete<DailyOperationDto>($"/api/dailyOperations/{id}")
                .Map(DailyOperation.Mapper)
                .Json().Debug();
        }
    }
}
