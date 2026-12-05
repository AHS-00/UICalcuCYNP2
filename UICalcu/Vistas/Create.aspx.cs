using System;
using System.Net.Http;
using System.Web.UI.WebControls;
using UICalcu.Modelos;
using UICalcu.Servicios;

namespace UICalcu.Vistas
{
    /// <summary>
    /// Formulario para crear un registro de historial manualmente.
    /// </summary>
    public partial class Create : System.Web.UI.Page
    {
        private readonly IHistorialConversionService _historialConversionService;

        public Create()
        {
            _historialConversionService = new HistorialConversionService(new HttpClient { BaseAddress = new Uri("https://localhost:7048/") });
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                foreach (var tipo in TiposConversion.Lista.Values)
                {
                    ddlTipoOperacion.Items.Add(new ListItem(tipo, tipo));
                }
            }
        }

        protected async void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }

            var historial = new HistorialConversion
            {
                Tipo_Operacion = ddlTipoOperacion.SelectedValue,
                Valor_Entrada = txtValorEntrada.Text.Trim(),
                Valor_Salida = txtValorSalida.Text.Trim(),
                Fecha_Adicion = DateTime.Now,
                Creado_Por = txtCreadoPor.Text.Trim()
            };

            try
            {
                await _historialConversionService.CrearHistorialConversionAsync(historial);
                Response.Redirect("Index.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (HttpRequestException ex)
            {
                MostrarMensaje(ex.Message);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Error al crear el registro: {0}", ex);
                MostrarMensaje("Ocurrió un error inesperado al guardar el registro.");
            }
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            Response.Redirect("Index.aspx");
        }

        private void MostrarMensaje(string mensaje)
        {
            lblMensaje.Text = Server.HtmlEncode(mensaje);
            lblMensaje.Visible = true;
        }
    }
}
