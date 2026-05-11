using System.Text.Json;

namespace FrankfurterProxyAPI.Services
{
    public class FrankfurterService
    {
        private readonly HttpClient httpClient;

        public FrankfurterService(HttpClient httpClient) 
        {
            this.httpClient = httpClient;
            this.httpClient.BaseAddress = new Uri("https://api.frankfurter.app/");
        }

        public async Task<FrankfurterResponse?> GetLatestRatesAsync()
        {
            try
            {
                var response = await httpClient.GetAsync("latest");
                response.EnsureSuccessStatusCode();

                var content = await response.Content.ReadAsStringAsync();

                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

                return JsonSerializer.Deserialize<FrankfurterResponse>(content, options);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al conectar con Frankfurter: {ex.Message}");
                return null;
            }
        }
    }

    public class FrankfurterResponse
    {
        public decimal Amount { get; set; }
        public required string Base { get; set; }
        public required string Date { get; set; }
        public Dictionary<string, decimal> Rates { get; set; } = new Dictionary<string, decimal>();
    }
}
