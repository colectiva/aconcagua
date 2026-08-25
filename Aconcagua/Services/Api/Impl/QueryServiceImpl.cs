using Aconcagua.Models.Api;
using Aconcagua.Models.Api.Queries;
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
                    weekday = request.Weekday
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

        [Obsolete]
        public async Task<List<NextTrip>> FindNextTrip(NextTripRequest request) {
            try {
                var url = $"{_authService.BaseUrl}/trips/search?origin={request.OriginId}&destination={request.DestinationId}&time={request.Time.ToShortTimeString()}&weekday={request.Weekday}";
                Debug.WriteLine($"GET {url}");

                // 1. Hacemos la petición HTTP completa
                var response = await _httpClient.GetAsync(url);

                // 2. Leemos la respuesta como string para el log
                string jsonString = await response.Content.ReadAsStringAsync();
                Debug.WriteLine($"RESPONSE BODY:\n{jsonString}");

                // 3. Verificamos status de respuesta exitoso
                if (!response.IsSuccessStatusCode) {
                    Debug.WriteLine($"Error HTTP: {response.StatusCode}");
                    return new List<NextTrip>();
                }

                // 4. Deserializamos desde la cadena leída
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var result = JsonSerializer.Deserialize<List<NextTripDto>>(jsonString, options);

                var list = new List<NextTrip>();
                if (result == null) return list;

                foreach (var item in result) {
                    if (item != null) list.Add(new NextTrip(item));
                }
                return list;
            } catch (Exception ex) {
                Debug.WriteLine($"Excepción en FindNextTrip: {ex.Message}");
                return new List<NextTrip>();
            }
        }



    }
}
