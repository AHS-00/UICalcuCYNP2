using System;

namespace UICalcu.Modelos
{
    /// <summary>
    /// Representa un registro de la tabla HistorialConversiones que devuelve APICalcu.
    /// Incluye los datos de la conversión y los campos de auditoría.
    /// </summary>
    public class HistorialConversion
    {
        public int Id { get; set; }
        public string Tipo_Operacion { get; set; }
        public string Valor_Entrada { get; set; }
        public string Valor_Salida { get; set; }
        public DateTime Fecha_Adicion { get; set; }
        public string Creado_Por { get; set; }
        public DateTime? Fecha_Modificacion { get; set; }
        public string Modificado_Por { get; set; }
    }
}
