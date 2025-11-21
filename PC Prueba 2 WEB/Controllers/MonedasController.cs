
using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Threading.Tasks;

namespace PC_Prueba_2_WEB.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MonedasController : ControllerBase
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public MonedasController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        /// <summary>
        /// Endpoint que obtiene la lista de monedas disponibles desde la API de Frankfurter.
        /// </summary>
        [HttpGet("Currencies")]
        public async Task<IActionResult> GetCurrencies()
        {
            var client = _httpClientFactory.CreateClient();
            try
            {
                var response = await client.GetAsync("https://api.frankfurter.app/currencies");
                response.EnsureSuccessStatusCode();
                var content = await response.Content.ReadAsStringAsync();
                return Content(content, "application/json");
            }
            catch (HttpRequestException e)
            {
                return StatusCode(500, $"Error al comunicarse con la API externa: {e.Message}");
            }
        }

        /// <summary>
        /// Endpoint que realiza la conversión de una moneda a otra.
        /// </summary>
        [HttpGet("Convert")]
        public async Task<IActionResult> Convert(
            [FromQuery] decimal amount,
            [FromQuery] string from,
            [FromQuery] string to)
        {
            if (amount <= 0 || string.IsNullOrEmpty(from) || string.IsNullOrEmpty(to))
            {
                return BadRequest("Parámetros inválidos.");
            }

            var client = _httpClientFactory.CreateClient();
            var apiUrl = $"https://api.frankfurter.app/latest?amount={amount}&from={from}&to={to}";

            try
            {
                var response = await client.GetAsync(apiUrl);
                response.EnsureSuccessStatusCode();
                var content = await response.Content.ReadAsStringAsync();
                return Content(content, "application/json");
            }
            catch (HttpRequestException e)
            {
                return StatusCode(500, $"Error al realizar la conversión con la API externa: {e.Message}");
            }
        }
    }
}
