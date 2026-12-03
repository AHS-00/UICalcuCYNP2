using System;
using System.Configuration;
using System.Net.Http;

namespace UICalcu.Servicios
{
    /// <summary>
    /// Conexión entre la interfaz y APICalcu.
    /// La dirección del API se lee de la clave UrlApi de Web.config
    /// (por defecto https://localhost:7048/, el perfil https de APICalcu).
    /// </summary>
    public static class ConexionApi
    {
        /// <summary>Crea el HttpClient que usan los servicios, apuntando a la dirección base del API.</summary>
        public static HttpClient CrearCliente()
        {
            var urlApi = ConfigurationManager.AppSettings["UrlApi"];
            if (string.IsNullOrWhiteSpace(urlApi))
            {
                throw new ConfigurationErrorsException("Falta la clave UrlApi en Web.config con la dirección de APICalcu.");
            }

            return new HttpClient
            {
                BaseAddress = new Uri(urlApi),
                Timeout = TimeSpan.FromSeconds(30)
            };
        }
    }
}
