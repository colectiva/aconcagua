using Aconcagua.Helpers;
using Aconcagua.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aconcagua.Services {
    public class DockService : IDockService {
        private readonly HttpClient _httpClient;
        private readonly IAuthService _authService;

        public DockService(HttpClient httpClient, IAuthService authService) {
            _httpClient = httpClient;
            _authService = authService;
        }

        public class ApiResponse {
            [JsonPropertyName("data")]
            public List<DockDto> Data { get; set; }
        }

        private void ApplyAuthHeader() {
            if (_authService.IsAuthenticated) {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", _authService.Token);
            }
        }

        public async Task<List<Dock>> GetDocksAsync() {
            try {
                var response = await _httpClient.GetStreamAsync("http://localhost:8000/docks/");
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var result = await JsonSerializer.DeserializeAsync<ApiResponse>(response, options);
                var list = new List<Dock>();
                if (result == null) return list;
                foreach (var dock in result.Data) {
                    if (dock != null) list.Add(Dock.Create(dock));
                }
                return list;
            } catch (HttpRequestException) {
                // Manejo de errores / logging
                return new List<Dock>();
            }
        }

        public async Task<Boolean> deleteAsync(int dockId) {
            ApplyAuthHeader();
            try {
                var response = await _httpClient.DeleteAsync($"http://localhost:8000/docks/{dockId}/");
                response.EnsureSuccessStatusCode();
            } catch (HttpRequestException) {
                return false;
            }
            return true;
        }

        public async Task<List<Dock>> NearestDocks(GMap.NET.PointLatLng position, int count) {
            try {
                //var url = $"http://localhost:8000/docks/nearby/?latitude={position.Lat.ToString()}&longitude={position.Lng.ToString()}&size={count.ToString()}";
                
                string lat = position.Lat.ToString(CultureInfo.InvariantCulture);
                string lng = position.Lng.ToString(CultureInfo.InvariantCulture);

                var url = $"http://localhost:8000/docks/nearby/?latitude={lat}&longitude={lng}&size={count}";
                var response = await _httpClient.GetStreamAsync(url);
                Debug.WriteLine($"Requesting nearest docks from: {url}");
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var result = await JsonSerializer.DeserializeAsync<ApiResponse>(response, options);
                var list = new List<Dock>();
                if (result == null) return list;
                foreach (var dockDto in result.Data) {
                    if (dockDto != null) {
                        Debug.WriteLine($"Raw Distance DTO: '{dockDto.Distance}'");
                        var dock = Dock.Create(dockDto);
                        list.Add(dock);
                    }
                }
                return list;
            } catch (HttpRequestException) {
                // Manejo de errores / logging
                return new List<Dock>();
            }
        }

    }
}
