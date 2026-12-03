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
    /// (ruta base api/HistorialConversiones).
    /// </summary>
    public class HistorialConversionesService : IHistorialConversionesService
    {
        private const string RutaBase = "api/HistorialConversiones";

        private readonly HttpClient _httpClient;

        public HistorialConversionesService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        /// <summary>GET api/HistorialConversiones: devuelve todo el historial.</summary>
        public async Task<List<HistorialConversion>> ObtenerHistorialAsync()
        {
            var response = await EnviarAsync(() => _httpClient.GetAsync(RutaBase));
            await ValidarRespuestaAsync(response);
            var json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<HistorialConversion>>(json);
        }

        /// <summary>GET api/HistorialConversiones/id/{id}: devuelve el registro o null si no existe.</summary>
        public async Task<HistorialConversion> ObtenerHistorialPorIdAsync(int id)
        {
            var response = await EnviarAsync(() => _httpClient.GetAsync($"{RutaBase}/id/{id}"));
            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return null;
            }

            await ValidarRespuestaAsync(response);
            var json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<HistorialConversion>(json);
        }

        /// <summary>GET api/HistorialConversiones/tipo/{tipo}: busca por tipo de operación (coincidencia parcial).</summary>
        public async Task<List<HistorialConversion>> ObtenerHistorialPorTipoAsync(string tipoOperacion)
        {
            var tipoCodificado = Uri.EscapeDataString(tipoOperacion.Trim());
            var response = await EnviarAsync(() => _httpClient.GetAsync($"{RutaBase}/tipo/{tipoCodificado}"));
            await ValidarRespuestaAsync(response);
            var json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<HistorialConversion>>(json);
        }

        /// <summary>POST api/HistorialConversiones: crea un registro.</summary>
        public async Task CrearHistorialAsync(HistorialConversion historial)
        {
            var json = JsonConvert.SerializeObject(historial);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await EnviarAsync(() => _httpClient.PostAsync(RutaBase, content));
            await ValidarRespuestaAsync(response);
        }

        /// <summary>PUT api/HistorialConversiones/{id}: modifica un registro.</summary>
        public async Task ModificarHistorialAsync(HistorialConversion historial)
        {
            var json = JsonConvert.SerializeObject(historial);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await EnviarAsync(() => _httpClient.PutAsync($"{RutaBase}/{historial.Id}", content));
            await ValidarRespuestaAsync(response);
        }

        /// <summary>DELETE api/HistorialConversiones/{id}: elimina un registro.</summary>
        public async Task EliminarHistorialAsync(int id)
        {
            var response = await EnviarAsync(() => _httpClient.DeleteAsync($"{RutaBase}/{id}"));
            await ValidarRespuestaAsync(response);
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
        private static async Task ValidarRespuestaAsync(HttpResponseMessage response)
        {
            if (!response.IsSuccessStatusCode)
            {
                var cuerpo = await response.Content.ReadAsStringAsync();
                var mensaje = ObtenerMensajeError(cuerpo) ?? $"APICalcu respondió con el código {(int)response.StatusCode}.";
                Trace.TraceError("APICalcu devolvió {0}: {1}", (int)response.StatusCode, cuerpo);
                throw new HttpRequestException(mensaje);
            }

            response.EnsureSuccessStatusCode();
        }

        /// <summary>Extrae el mensaje de error del JSON devuelto por el API, si lo hay.</summary>
        private static string ObtenerMensajeError(string cuerpo)
        {
            try
            {
                var json = JObject.Parse(cuerpo);
                var mensaje = (string)json["mensaje"];
                if (!string.IsNullOrWhiteSpace(mensaje))
                {
                    return mensaje;
                }

                var errores = json["errors"] as JObject;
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

                return (string)json["title"];
            }
            catch (JsonException)
            {
                return null;
            }
        }
    }
}
