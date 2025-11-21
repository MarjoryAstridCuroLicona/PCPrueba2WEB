
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PC_Prueba_2_WEB.Core.Interfaces;

namespace PC_Prueba_2_WEB.Pages
{
    public class ConversorModel : PageModel
    {
        private readonly IConversorService _conversorService;

        // Propiedades para enlazar con los datos del formulario
        [BindProperty]
        public decimal? Monto { get; set; }

        [BindProperty]
        public string? MonedaOrigen { get; set; }

        [BindProperty]
        public string? MonedaDestino { get; set; }

        // Propiedades para mostrar resultados y manejar la UI
        public Dictionary<string, string> MonedasDisponibles { get; set; } = new();
        public string? ResultadoConversion { get; set; }
        public string? MensajeError { get; set; }

        // El PageModel ahora depende de la abstracción, no de la implementación.
        public ConversorModel(IConversorService conversorService)
        {
            _conversorService = conversorService;
        }

        public async Task OnGetAsync()
        {
            await CargarMonedas();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // La lógica de validación se mantiene en la página, 
            // ya que es una responsabilidad de la capa de presentación.
            if (!await ValidarInput())
            {
                return Page();
            }

            try
            {
                // Llama al servicio para realizar la conversión.
                var convertedValue = await _conversorService.ConvertAsync(Monto.Value, MonedaOrigen!, MonedaDestino!);
                ResultadoConversion = $"{Monto.Value} {MonedaOrigen} equivalen a {convertedValue:N2} {MonedaDestino}";
            }
            catch (Exception ex)
            {
                // Captura errores del servicio y los muestra en la UI.
                MensajeError = $"Error al realizar la conversión: {ex.Message}";
            }

            return Page();
        }

        /// <summary>
        /// Carga las monedas disponibles usando el servicio.
        /// </summary>
        private async Task CargarMonedas()
        {
            try
            {
                MonedasDisponibles = await _conversorService.GetCurrenciesAsync();
            }
            catch
            {
                MensajeError = "No se pudo cargar la lista de monedas. Verifique su conexión.";
            }
        }

        /// <summary>
        /// Realiza las validaciones del formulario y carga las monedas si es necesario.
        /// </summary>
        private async Task<bool> ValidarInput()
        {
            // Siempre se debe recargar la lista de monedas, incluso en un POST
            await CargarMonedas();

            if (Monto == null || Monto <= 0)
            {
                MensajeError = "El monto debe ser un número válido y mayor que cero.";
                return false;
            }

            if (string.IsNullOrEmpty(MonedaOrigen) || string.IsNullOrEmpty(MonedaDestino))
            {
                MensajeError = "Debe seleccionar una moneda de origen y una de destino.";
                return false;
            }

            if (MonedaOrigen == MonedaDestino)
            {
                MensajeError = "La moneda de origen y destino no pueden ser la misma.";
                return false;
            }

            return true;
        }
    }
}
