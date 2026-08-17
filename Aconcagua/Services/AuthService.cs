namespace Aconcagua.Services {
    public interface AuthService {
        string Token { get; }
        bool IsAuthenticated { get; }
        Task<bool> LoginAsync(string email, string password);
        void Logout();
    }
}
