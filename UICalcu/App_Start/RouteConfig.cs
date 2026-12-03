using System.Web.Mvc;
using System.Web.Routing;

namespace UICalcu
{
    /// <summary>
    /// Configura las rutas de la aplicación.
    /// La raíz del sitio abre la página de conversiones.
    /// </summary>
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            routes.MapPageRoute("Inicio", "", "~/Vistas/Conversiones.aspx");
        }
    }
}
