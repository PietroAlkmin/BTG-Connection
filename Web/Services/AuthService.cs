using System.Text.Json;
using System.Text.Json.Serialization;

namespace BTG.Web.Services;

public class TokenResponse
{
    [JsonPropertyName("access_token")]
    public string? AccessToken { get; set; }

    [JsonPropertyName("refresh_token")]
    public string? RefreshToken { get; set; }

    [JsonPropertyName("expires_in")]
    public int ExpiresIn { get; set; }

    [JsonPropertyName("token_type")]
    public string? TokenType { get; set; }

    [JsonPropertyName("scope")]
    public string? Scope { get; set; }
}

public class AuthService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private TokenResponse? _tokenResponse;

    public AuthService(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
    }

    public bool IsAuthenticated => _tokenResponse != null && !string.IsNullOrEmpty(_tokenResponse.AccessToken);

    public string? AccessToken => _tokenResponse?.AccessToken;

    public async Task<string> GetAuthorizationUrlAsync()
    {
        var apiUrl = _configuration["ApiSettings:BaseUrl"] ?? "http://localhost:5076";
        var response = await _httpClient.GetAsync($"{apiUrl}/api/Auth/login");
        response.EnsureSuccessStatusCode();
        
        var result = await response.Content.ReadFromJsonAsync<Dictionary<string, string>>();
        return result?["url"] ?? string.Empty;
    }

    public async Task<bool> ExchangeCodeForTokenAsync(string code)
    {
        var apiUrl = _configuration["ApiSettings:BaseUrl"] ?? "http://localhost:5076";
        var response = await _httpClient.GetAsync($"{apiUrl}/api/Auth/callback?code={code}");
        
        if (response.IsSuccessStatusCode)
        {
            _tokenResponse = await response.Content.ReadFromJsonAsync<TokenResponse>();
            return _tokenResponse != null;
        }
        
        return false;
    }

    public void ClearToken()
    {
        _tokenResponse = null;
    }

    public TokenResponse? GetToken()
    {
        return _tokenResponse;
    }
}
