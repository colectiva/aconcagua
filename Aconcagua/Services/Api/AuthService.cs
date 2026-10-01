using Aconcagua.Models.Api;
using Aconcagua.Services.Api.Impl;

namespace Aconcagua.Services.Api {
    public interface AuthService {
        string Token { get; }
        bool IsAuthenticated { get; }
        string BaseUrl { get; } 
        Uri BaseUri { get; }
        void SetBaseUrl(string url);
        ApiRequest<LoginResponse, LoginResponse> Login(string email, string password, string baseUrl);
        void Logout();
    }
}
