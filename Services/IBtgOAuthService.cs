using Models;

namespace Services
{
    public interface IBtgOAuthService
    {
        string GetAuthorizationUrl();
        Task<TokenResponse?> ExchangeCodeForTokenAsync(string code);
        Task<TokenResponse?> RefreshTokenAsync(string refreshToken);
    }
}