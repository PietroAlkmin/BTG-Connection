using Models;
using Microsoft.Extensions.Options;
using System.Text;
using System.Text.Json;

namespace Services
{
    public class BtgOAuthService : IBtgOAuthService
    {
        private readonly HttpClient _httpClient;
        private readonly BtgOAuthSettings _settings;

        public BtgOAuthService(HttpClient httpClient, IOptions<BtgOAuthSettings> options)
        {
            _httpClient = httpClient;
            _settings = options.Value;
        }

        public string GetAuthorizationUrl()
        {
            var queryParams = new Dictionary<string, string>
            {
                {"client_id", _settings.ClientId },
                {"response_type", "code"},
                {"redirect_uri", _settings.RedirectUri },
                {"scope", _settings.Scope },
                {"prompt", "login" }
            };
            
            var queryString = string.Join("&", queryParams.Select(x => $"{x.Key}={Uri.EscapeDataString(x.Value)}"));
            return $"{_settings.AuthorizationEndpoint}?{queryString}";
        }

        public async Task<TokenResponse?> ExchangeCodeForTokenAsync(string code)
        {
            var credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{_settings.ClientId}:{_settings.ClientSecret}"));

            var requestBody = new FormUrlEncodedContent(new Dictionary<string, string>{
                {"code", code},
                {"grant_type", "authorization_code"},
                {"redirect_uri", _settings.RedirectUri}
            });

            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Basic {credentials}");

            var response = await _httpClient.PostAsync(_settings.TokenEndpoint, requestBody);

            var content = await response.Content.ReadAsStringAsync();
            
            if (response.IsSuccessStatusCode)
            {
                return JsonSerializer.Deserialize<TokenResponse>(content);
            }

            // Log do erro para debug
            Console.WriteLine($"Error: {response.StatusCode}");
            Console.WriteLine($"Response: {content}");
            
            throw new Exception($"Failed to exchange code: {content}");
        }

        public async Task<TokenResponse?> RefreshTokenAsync(string refreshToken)
        {
            var credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{_settings.ClientId}:{_settings.ClientSecret}"));

            var requestBody = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                { "refresh_token", refreshToken },
                { "grant_type", "refresh_token" }
            });

            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Basic {credentials}");

            var response = await _httpClient.PostAsync(_settings.TokenEndpoint, requestBody);

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<TokenResponse>(content);
            }

            return null;
        }

    }
}