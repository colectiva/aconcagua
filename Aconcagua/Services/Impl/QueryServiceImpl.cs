using Aconcagua.Models;
using Aconcagua.Models.Queries;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace Aconcagua.Services.Impl {
    public class QueryServiceImpl : QueryService {
        private readonly HttpClient _httpClient;
        private readonly AuthService _authService;

        public QueryServiceImpl(HttpClient httpClient, AuthService authService) {
            this._httpClient = httpClient;
            this._authService = authService;
        }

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
