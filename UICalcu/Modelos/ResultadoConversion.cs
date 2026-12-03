namespace UICalcu.Modelos
{
    /// <summary>
    /// Respuesta de los endpoints de conversión de APICalcu.
    /// </summary>
    public class ResultadoConversion
    {
        /// <summary>Id del registro que la conversión creó en el historial.</summary>
        public int Id_Historial { get; set; }
        public string Tipo_Operacion { get; set; }
        public string Valor_Entrada { get; set; }
        public string Valor_Salida { get; set; }
    }
}
