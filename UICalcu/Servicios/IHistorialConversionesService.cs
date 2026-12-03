using System.Collections.Generic;
using System.Threading.Tasks;
using UICalcu.Modelos;

namespace UICalcu.Servicios
{
    /// <summary>
    /// Contrato del servicio que consume el CRUD de HistorialConversiones en APICalcu.
    /// </summary>
    public interface IHistorialConversionesService
    {
        Task<List<HistorialConversion>> ObtenerHistorialAsync();
        Task<HistorialConversion> ObtenerHistorialPorIdAsync(int id);
        Task<List<HistorialConversion>> ObtenerHistorialPorTipoAsync(string tipoOperacion);
        Task CrearHistorialAsync(HistorialConversion historial);
        Task ModificarHistorialAsync(HistorialConversion historial);
        Task EliminarHistorialAsync(int id);
    }
}
