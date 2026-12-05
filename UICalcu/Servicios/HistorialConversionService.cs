using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UICalcu.Modelos;

namespace UICalcu.Servicios
{
    /// <summary>
    /// Implementación del servicio que consume el CRUD de HistorialConversiones en APICalcu
    /// (ruta base api/HistorialConversion).
    /// </summary>
    public class HistorialConversionService : IHistorialConversionService
    {
        private const string RutaBase = "api/HistorialConversion";

        private readonly HttpClient _httpClient;

        public HistorialConversionService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        /// <summary>GET api/HistorialConversion: devuelve todo el historial.</summary>
        public async Task<List<HistorialConversion>> ObtenerHistorialConversionesAsync()
        {
            var respuesta = await EnviarAsync(() => _httpClient.GetAsync(RutaBase));
            await ValidarRespuestaAsync(respuesta);
            var contenidoJson = await respuesta.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<HistorialConversion>>(contenidoJson);
        }

        /// <summary>GET api/HistorialConversion/id/{id}: devuelve el registro o null si no existe.</summary>
        public async Task<HistorialConversion> ObtenerHistorialConversionPorIdAsync(int id)
        {
            var respuesta = await EnviarAsync(() => _httpClient.GetAsync($"{RutaBase}/id/{id}"));
            if (respuesta.StatusCode == HttpStatusCode.NotFound)
            {
                return null;
            }

            await ValidarRespuestaAsync(respuesta);
            var contenidoJson = await respuesta.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<HistorialConversion>(contenidoJson);
        }

        /// <summary>GET api/HistorialConversion/tipo/{tipo}: busca por tipo de operación (coincidencia parcial).</summary>
        public async Task<List<HistorialConversion>> ObtenerHistorialConversionPorTipoAsync(string tipoOperacion)
        {
            var tipoCodificado = Uri.EscapeDataString(tipoOperacion.Trim());
            var respuesta = await EnviarAsync(() => _httpClient.GetAsync($"{RutaBase}/tipo/{tipoCodificado}"));
            await ValidarRespuestaAsync(respuesta);
            var contenidoJson = await respuesta.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<HistorialConversion>>(contenidoJson);
        }

        /// <summary>POST api/HistorialConversion: crea un registro.</summary>
        public async Task CrearHistorialConversionAsync(HistorialConversion historial)
        {
            var contenidoJson = JsonConvert.SerializeObject(historial);
            var contenido = new StringContent(contenidoJson, Encoding.UTF8, "application/json");
            var respuesta = await EnviarAsync(() => _httpClient.PostAsync(RutaBase, contenido));
            await ValidarRespuestaAsync(respuesta);
        }

        /// <summary>PUT api/HistorialConversion/{id}: modifica un registro.</summary>
        public async Task ModificarHistorialConversionAsync(HistorialConversion historial)
        {
            var contenidoJson = JsonConvert.SerializeObject(historial);
            var contenido = new StringContent(contenidoJson, Encoding.UTF8, "application/json");
            var respuesta = await EnviarAsync(() => _httpClient.PutAsync($"{RutaBase}/{historial.Id}", contenido));
            await ValidarRespuestaAsync(respuesta);
        }

        /// <summary>DELETE api/HistorialConversion/{id}: elimina un registro.</summary>
        public async Task EliminarHistorialConversionAsync(int id)
        {
            var respuesta = await EnviarAsync(() => _httpClient.DeleteAsync($"{RutaBase}/{id}"));
            await ValidarRespuestaAsync(respuesta);
        }

        /// <summary>
        /// Envía la petición y traduce los fallos de red (API apagado, tiempo de espera agotado)
        /// a un mensaje claro para el usuario.
        /// </summary>
        private static async Task<HttpResponseMessage> EnviarAsync(Func<Task<HttpResponseMessage>> peticion)
        {
            try
            {
                return await peticion();
            }
            catch (Exception ex) when (ex is HttpRequestException || ex is TaskCanceledException)
            {
                Trace.TraceError("No se pudo conectar con APICalcu: {0}", ex);
                throw new HttpRequestException("No se pudo conectar con APICalcu. Verifique que el API esté en ejecución.", ex);
            }
        }

        /// <summary>
        /// Si la respuesta no es exitosa, lanza una excepción con el mensaje que envió el API
        /// (propiedad "mensaje" o errores de validación). Si es exitosa, EnsureSuccessStatusCode no hace nada.
        /// </summary>
        private static async Task ValidarRespuestaAsync(HttpResponseMessage respuesta)
        {
            if (!respuesta.IsSuccessStatusCode)
            {
                var cuerpo = await respuesta.Content.ReadAsStringAsync();
                var mensaje = ObtenerMensajeError(cuerpo) ?? $"APICalcu respondió con el código {(int)respuesta.StatusCode}.";
                Trace.TraceError("APICalcu devolvió {0}: {1}", (int)respuesta.StatusCode, cuerpo);
                throw new HttpRequestException(mensaje);
            }

            respuesta.EnsureSuccessStatusCode();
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
