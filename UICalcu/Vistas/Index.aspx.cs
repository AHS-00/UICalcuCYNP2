using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using UICalcu.Modelos;
using UICalcu.Servicios;

namespace UICalcu.Vistas
{
    /// <summary>
    /// Lista el historial de conversiones y permite buscar, editar y eliminar registros.
    /// </summary>
    public partial class Index : System.Web.UI.Page
    {
        private readonly IHistorialConversionService _historialConversionService;

        public Index()
        {
            _historialConversionService = new HistorialConversionService(new HttpClient { BaseAddress = new Uri("https://localhost:7048/") });
        }

        protected async void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                await CargarHistorialAsync(() => _historialConversionService.ObtenerHistorialConversionesAsync());
            }
        }

        protected async void btnBuscar_Click(object sender, EventArgs e)
        {
            var tipo = txtTipoOperacion.Text.Trim();
            if (string.IsNullOrEmpty(tipo))
            {
                MostrarMensaje("Escriba el tipo de operación que desea buscar.");
                return;
            }

            await CargarHistorialAsync(() => _historialConversionService.ObtenerHistorialConversionPorTipoAsync(tipo));
        }

        protected async void btnBuscarId_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtId.Text.Trim(), out id) || id <= 0)
            {
                MostrarMensaje("Escriba un Id válido (número entero mayor que cero).");
                return;
            }

            await CargarHistorialAsync(async () =>
            {
                var historial = await _historialConversionService.ObtenerHistorialConversionPorIdAsync(id);
                if (historial == null)
                {
                    MostrarMensaje($"No existe un registro con Id {id}.");
                    return new List<HistorialConversion>();
                }
                return new List<HistorialConversion> { historial };
            });
        }

        protected async void btnMostrarTodo_Click(object sender, EventArgs e)
        {
            txtTipoOperacion.Text = string.Empty;
            txtId.Text = string.Empty;
            await CargarHistorialAsync(() => _historialConversionService.ObtenerHistorialConversionesAsync());
        }

        protected async void gvHistorial_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "Eliminar")
            {
                return;
            }

            try
            {
                var id = Convert.ToInt32(e.CommandArgument);
                await _historialConversionService.EliminarHistorialConversionAsync(id);
                Response.Redirect("Index.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (HttpRequestException ex)
            {
                MostrarMensaje(ex.Message);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Error al eliminar el registro: {0}", ex);
                MostrarMensaje("Ocurrió un error inesperado al eliminar el registro.");
            }
        }

        /// <summary>Obtiene los registros con la consulta indicada y los muestra en la tabla.</summary>
        private async Task CargarHistorialAsync(Func<Task<List<HistorialConversion>>> consulta)
        {
            OcultarMensaje();
            try
            {
                gvHistorial.DataSource = await consulta();
            }
            catch (HttpRequestException ex)
            {
                MostrarMensaje(ex.Message);
                gvHistorial.DataSource = new List<HistorialConversion>();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Error al cargar el historial: {0}", ex);
                MostrarMensaje("Ocurrió un error inesperado al cargar el historial.");
                gvHistorial.DataSource = new List<HistorialConversion>();
            }
            gvHistorial.DataBind();
        }

        private void MostrarMensaje(string mensaje)
        {
            lblMensaje.Text = Server.HtmlEncode(mensaje);
            lblMensaje.Visible = true;
        }

        private void OcultarMensaje()
        {
            lblMensaje.Text = string.Empty;
            lblMensaje.Visible = false;
        }
    }
}
