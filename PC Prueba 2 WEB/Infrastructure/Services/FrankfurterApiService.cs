
using PC_Prueba_2_WEB.Core.Interfaces;
using System.Text.Json;

// El namespace ahora refleja su ubicación en la capa de Infraestructura.
namespace PC_Prueba_2_WEB.Infrastructure.Services
{
    public class FrankfurterApiService : IConversorService
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public FrankfurterApiService(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<Dictionary<string, string>> GetCurrenciesAsync()
        {
            var client = _httpClientFactory.CreateClient("FrankfurterApi");
            try
            {
                var response = await client.GetAsync("currencies");
                response.EnsureSuccessStatusCode(); // Lanza una excepción si la respuesta no es exitosa.
                var jsonString = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<Dictionary<string, string>>(jsonString) ?? new Dictionary<string, string>();
            }
            catch (Exception ex)
            {
                // En un escenario real, aquí se registraría el error con un logger.
                // Se relanza la excepción para que la capa superior sepa que algo salió mal.
                throw new InvalidOperationException("No se pudo obtener la lista de monedas desde la API.", ex);
            }
        }

        public async Task<decimal> ConvertAsync(decimal amount, string fromCurrency, string toCurrency)
        {
            var client = _httpClientFactory.CreateClient("FrankfurterApi");
            var endpoint = $"latest?amount={amount}&from={fromCurrency}&to={toCurrency}";

            try
            {
                var response = await client.GetAsync(endpoint);
                response.EnsureSuccessStatusCode();
                var jsonString = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(jsonString);
                var rates = doc.RootElement.GetProperty("rates");
                return rates.GetProperty(toCurrency).GetDecimal();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Error al realizar la conversión a través de la API.", ex);
            }
        }
    }
}
