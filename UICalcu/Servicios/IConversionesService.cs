using System.Threading.Tasks;
using UICalcu.Modelos;

namespace UICalcu.Servicios
{
    /// <summary>
    /// Contrato del servicio que consume los 10 endpoints de conversión de APICalcu.
    /// </summary>
    public interface IConversionesService
    {
        /// <summary>
        /// Ejecuta la conversión indicada.
        /// </summary>
        /// <param name="tipoConversion">Nombre del endpoint, por ejemplo "BinarioADecimal" (ver TiposConversion).</param>
        /// <param name="solicitud">Valor a convertir y usuario.</param>
        Task<ResultadoConversion> ConvertirAsync(string tipoConversion, SolicitudConversion solicitud);
    }
}
