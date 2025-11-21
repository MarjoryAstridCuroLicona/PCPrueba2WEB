
using PC_Prueba_2_WEB.Core.Interfaces;
using System.Text.Json;

namespace PC_Prueba_2_WEB.Core.Services
{
    /// <summary>
    /// Implementación del servicio de conversión que utiliza la API pública de Frankfurter.
    /// </summary>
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
                if (response.IsSuccessStatusCode)
                {
                    var jsonString = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<Dictionary<string, string>>(jsonString) ?? new Dictionary<string, string>();
                }
                return new Dictionary<string, string>(); // Retorna vacío si la API falla
            }
            catch (Exception)
            {
                // En un caso real, aquí se loguearía el error.
                return new Dictionary<string, string>();
            }
        }

        public async Task<decimal> ConvertAsync(decimal amount, string fromCurrency, string toCurrency)
        {
            var client = _httpClientFactory.CreateClient("FrankfurterApi");
            var endpoint = $"latest?amount={amount}&from={fromCurrency}&to={toCurrency}";

            try
            {
                var response = await client.GetAsync(endpoint);
                if (response.IsSuccessStatusCode)
                {
                    var jsonString = await response.Content.ReadAsStringAsync();
                    using var doc = JsonDocument.Parse(jsonString);
                    var rates = doc.RootElement.GetProperty("rates");
                    var convertedValue = rates.GetProperty(toCurrency).GetDecimal();
                    return convertedValue;
                }
                throw new InvalidOperationException("La conversión de la API falló."); // Lanza excepción si la conversión no es exitosa
            }
            catch (Exception ex)
            {
                // Loguear el error real y lanzar una excepción más genérica para la capa de UI
                throw new InvalidOperationException("Error al contactar el servicio de conversión.", ex);
            }
        }
    }
}
