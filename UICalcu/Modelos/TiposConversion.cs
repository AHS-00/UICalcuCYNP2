using System.Collections.Generic;

namespace UICalcu.Modelos
{
    /// <summary>
    /// Catálogo de las 10 conversiones que ofrece APICalcu.
    /// La clave es el nombre del endpoint (api/Conversiones/{clave})
    /// y el valor es el nombre que se muestra al usuario y se guarda en el historial.
    /// </summary>
    public static class TiposConversion
    {
        public static readonly IReadOnlyDictionary<string, string> Lista = new Dictionary<string, string>
        {
            { "BinarioADecimal", "Binario a decimal" },
            { "BinarioAHexadecimal", "Binario a hexadecimal" },
            { "BinarioAOctal", "Binario a octal" },
            { "DecimalABinario", "Decimal a binario" },
            { "DecimalAHexadecimal", "Decimal a hexadecimal" },
            { "DecimalAOctal", "Decimal a octal" },
            { "HexadecimalABinario", "Hexadecimal a binario" },
            { "HexadecimalADecimal", "Hexadecimal a decimal" },
            { "OctalABinario", "Octal a binario" },
            { "OctalADecimal", "Octal a decimal" }
        };

        /// <summary>Indica si el nombre corresponde a uno de los 10 endpoints válidos.</summary>
        public static bool EsValido(string endpoint)
        {
            return !string.IsNullOrWhiteSpace(endpoint) && Lista.ContainsKey(endpoint);
        }
    }
}
