using System.Net.Http.Headers;
using System.Text.Json;
using Models;

namespace Services
{
    public interface IBtgBankingService
    {
        Task<List<Account>?> GetAccountsAsync(string accessToken);
        Task<object?> GetTransactionsAsync(string accessToken, string accountId);
    }

    public class BtgBankingService : IBtgBankingService
    {
        private readonly HttpClient _httpClient;
        private const string BaseUrl = "https://api.sandbox.empresas.btgpactual.com";
        private const string SandboxCnpj = "30306294000145"; // CNPJ do sandbox

        public BtgBankingService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<Account>?> GetAccountsAsync(string accessToken)
        {
            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            var response = await _httpClient.GetAsync($"{BaseUrl}/{SandboxCnpj}/banking/accounts");

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<List<Account>>(content);
            }

            var error = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Error: {response.StatusCode} - {error}");
            return null;
        }

        public async Task<object?> GetTransactionsAsync(string accessToken, string accountId)
        {
            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            var response = await _httpClient.GetAsync($"{BaseUrl}/{SandboxCnpj}/banking/accounts/{accountId}/statements");

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<object>(content);
            }

            var error = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Error: {response.StatusCode} - {error}");
            return null;
        }
    }
}
