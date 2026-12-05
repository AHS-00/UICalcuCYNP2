using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UICalcu.Modelos;

namespace UICalcu.Servicios
{
    /// <summary>
    /// Implementación del servicio que consume los 10 endpoints de conversión de APICalcu
    /// (ruta base api/Conversion). Cada conversión exitosa queda guardada en el historial.
    /// </summary>
    public class ConversionService : IConversionService
    {
        private const string RutaBase = "api/Conversion";

        private readonly HttpClient _httpClient;

        public ConversionService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        /// <summary>POST api/Conversion/{tipoConversion}: convierte el valor y devuelve el resultado.</summary>
        public async Task<ResultadoConversion> ConvertirAsync(string tipoConversion, SolicitudConversion solicitud)
        {
            if (!TiposConversion.EsValido(tipoConversion))
            {
                throw new ArgumentException($"La conversión '{tipoConversion}' no existe.", nameof(tipoConversion));
            }

            var contenidoJson = JsonConvert.SerializeObject(solicitud);
            var contenido = new StringContent(contenidoJson, Encoding.UTF8, "application/json");

            HttpResponseMessage respuesta;
            try
            {
                respuesta = await _httpClient.PostAsync($"{RutaBase}/{tipoConversion}", contenido);
            }
            catch (Exception ex) when (ex is HttpRequestException || ex is TaskCanceledException)
            {
                Trace.TraceError("No se pudo conectar con APICalcu: {0}", ex);
                throw new HttpRequestException("No se pudo conectar con APICalcu. Verifique que el API esté en ejecución.", ex);
            }

            var cuerpo = await respuesta.Content.ReadAsStringAsync();
            if (!respuesta.IsSuccessStatusCode)
            {
                var mensaje = ObtenerMensajeError(cuerpo) ?? $"APICalcu respondió con el código {(int)respuesta.StatusCode}.";
                Trace.TraceError("APICalcu devolvió {0} en {1}: {2}", (int)respuesta.StatusCode, tipoConversion, cuerpo);
                throw new HttpRequestException(mensaje);
            }

            respuesta.EnsureSuccessStatusCode();
            return JsonConvert.DeserializeObject<ResultadoConversion>(cuerpo);
        }

        /// <summary>Extrae el mensaje de error del JSON devuelto por el API, si lo hay.</summary>
        private static string ObtenerMensajeError(string cuerpo)
        {
            try
            {
                var objetoJson = JObject.Parse(cuerpo);
                var mensaje = (string)objetoJson["mensaje"];
                if (!string.IsNullOrWhiteSpace(mensaje))
                {
                    return mensaje;
                }

                var errores = objetoJson["errors"] as JObject;
                if (errores != null)
                {
                    var detalles = new List<string>();
                    foreach (var propiedad in errores.Properties())
                    {
                        foreach (var detalle in propiedad.Value)
                        {
                            detalles.Add((string)detalle);
                        }
                    }
                    return string.Join(" ", detalles);
                }

                return (string)objetoJson["title"];
            }
            catch (JsonException)
            {
                return null;
            }
        }
    }
}
