using Aconcagua.Models.Api;
using Aconcagua.Services.Api;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json.Serialization;
using System.Windows;

namespace Aconcagua.Services.Api.Impl {
    public class LoginRequest {
        [JsonPropertyName("email")]
        public string Email { get; set; }

        [JsonPropertyName("password")]
        public string Password { get; set; }
    }

    public class LoginResponse {
        [JsonPropertyName("token")]
        public string Token { get; set; }
    }

    public class AuthServiceImpl : AuthService {
        private readonly HttpClient _httpClient;
        public bool IsAuthenticated { get; private set; }
        public string Token { get; private set; }

        public string BaseUrl { get; private set; } = "http://localhost:8081";


        public void SetBaseUrl(string url) {
            BaseUrl = url.TrimEnd('/');
        }

        public AuthServiceImpl(HttpClient httpClient) {
            _httpClient = httpClient;
        }


        public async Task<bool> LoginAsync(string email, string password, string baseUrl) {
            try {
                var request = new LoginRequest { Email = email, Password = password };
                var response = await _httpClient.PostAsJsonAsync($"{baseUrl}/api/login", request);

                if (!response.IsSuccessStatusCode)
                    return false;

                var result = await response.Content.ReadFromJsonAsync<LoginResponse>();
                if (result?.Token != null) {
                    Token = result.Token;
                    SetBaseUrl(baseUrl);
                    IsAuthenticated = true;
                    return true;
                }

                return false;
            } catch(Exception err) {
                MessageBox.Show($"Error: {err.Message}", "Error");
                return false;
            }
        }

        public ApiRequest<LoginResponse, LoginResponse> Login(string email, string password, string baseUrl) {
            return ApiRequest
                .Create<LoginResponse, LoginResponse>(_httpClient, $"{baseUrl}/api/login", HttpMethod.Post)
                .SetPayload(new LoginRequest { Email = email, Password = password })
                .Json()
                .Debug()
                .Map<LoginResponse>(res => {
                    if (res?.Token != null) {
                        Token = res.Token;
                        SetBaseUrl(baseUrl);
                        IsAuthenticated = true;
                    }
                    return res;
                });

        }


        public void Logout() {
            Token = null;
        }
    }
}
