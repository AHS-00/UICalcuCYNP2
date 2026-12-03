using System;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace UICalcu
{
    /// <summary>
    /// Punto de entrada de la aplicación web: registra las rutas al iniciar
    /// y deja en la bitácora (Trace) cualquier error no controlado.
    /// </summary>
    public class Global : HttpApplication
    {
        protected void Application_Start(object sender, EventArgs e)
        {
            AreaRegistration.RegisterAllAreas();
            RouteConfig.RegisterRoutes(RouteTable.Routes);
        }

        protected void Application_Error(object sender, EventArgs e)
        {
            var error = Server.GetLastError();
            if (error != null)
            {
                System.Diagnostics.Trace.TraceError("Error no controlado en UICalcu: {0}", error);
            }
        }
    }
}
