using Aconcagua.Models.Api;
using Aconcagua.Services.Api.Impl;

namespace Aconcagua.Services.Api {
    public interface AuthService {
        string Token { get; }
        bool IsAuthenticated { get; }
        string BaseUrl { get; } 
        void SetBaseUrl(string url);
        Task<bool> LoginAsync(string email, string password, string BaseUrl);
        ApiRequest<LoginResponse, LoginResponse> Login(string email, string password, string baseUrl);
        void Logout();
    }
}
