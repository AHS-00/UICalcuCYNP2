using System.Collections.Generic;
using System.Threading.Tasks;
using UICalcu.Modelos;

namespace UICalcu.Servicios
{
    /// <summary>
    /// Contrato del servicio que consume el CRUD de HistorialConversiones en APICalcu.
    /// </summary>
    public interface IHistorialConversionService
    {
        Task<List<HistorialConversion>> ObtenerHistorialConversionesAsync();
        Task<HistorialConversion> ObtenerHistorialConversionPorIdAsync(int id);
        Task<List<HistorialConversion>> ObtenerHistorialConversionPorTipoAsync(string tipoOperacion);
        Task CrearHistorialConversionAsync(HistorialConversion historial);
        Task ModificarHistorialConversionAsync(HistorialConversion historial);
        Task EliminarHistorialConversionAsync(int id);
    }
}
