using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json.Serialization;

namespace Aconcagua.Services.Impl {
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
        public string Token { get; private set; }
        public bool IsAuthenticated => !string.IsNullOrEmpty(Token);

        public AuthServiceImpl(HttpClient httpClient) {
            _httpClient = httpClient;
        }

        public async Task<bool> LoginAsync(string email, string password) {
            var request = new LoginRequest { Email = email, Password = password };
            var response = await _httpClient.PostAsJsonAsync("login", request);

            if (!response.IsSuccessStatusCode)
                return false;

            var result = await response.Content.ReadFromJsonAsync<LoginResponse>();
            if (result?.Token != null) {
                Token = result.Token;
                return true;
            }

            return false;
        }

        public void Logout() {
            Token = null;
        }
    }
}
