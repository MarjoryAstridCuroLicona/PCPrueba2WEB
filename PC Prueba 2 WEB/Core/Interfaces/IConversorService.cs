
namespace PC_Prueba_2_WEB.Core.Interfaces
{
    /// <summary>
    /// Define el contrato para un servicio que maneja operaciones de conversión de moneda.
    /// </summary>
    public interface IConversorService
    {
        /// <summary>
        /// Obtiene un diccionario con los códigos de moneda y sus nombres.
        /// </summary>
        /// <returns>Un diccionario donde la clave es el código de la moneda (ej. "USD") y el valor es el nombre (ej. "United States Dollar").</returns>
        Task<Dictionary<string, string>> GetCurrenciesAsync();

        /// <summary>
        /// Convierte un monto de una moneda de origen a una de destino.
        /// </summary>
        /// <param name="amount">El monto a convertir.</param>
        /// <param name="fromCurrency">El código de la moneda de origen.</param>
        /// <param name="toCurrency">El código de la moneda de destino.</param>
        /// <returns>El monto convertido.</returns>
        Task<decimal> ConvertAsync(decimal amount, string fromCurrency, string toCurrency);
    }
}
