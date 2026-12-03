namespace UICalcu.Modelos
{
    /// <summary>
    /// Datos que se envían a los endpoints de conversión de APICalcu.
    /// </summary>
    public class SolicitudConversion
    {
        /// <summary>Número que se desea convertir.</summary>
        public string Valor { get; set; }

        /// <summary>Usuario que solicita la conversión (queda como Creado_Por en el historial).</summary>
        public string Usuario { get; set; }
    }
}
