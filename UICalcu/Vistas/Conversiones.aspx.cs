using System;
using System.Net.Http;
using System.Web.UI.WebControls;
using UICalcu.Modelos;
using UICalcu.Servicios;

namespace UICalcu.Vistas
{
    /// <summary>
    /// Página principal: permite ejecutar cualquiera de las 10 conversiones de APICalcu.
    /// </summary>
    public partial class Conversiones : System.Web.UI.Page
    {
        private readonly IConversionService _conversionService;

        public Conversiones()
        {
            _conversionService = new ConversionService(new HttpClient { BaseAddress = new Uri("https://localhost:7048/") });
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarConversiones();
            }
        }

        protected async void btnConvertir_Click(object sender, EventArgs e)
        {
            OcultarMensaje();
            pnlResultado.Visible = false;

            if (!Page.IsValid)
            {
                return;
            }

            var solicitud = new SolicitudConversion
            {
                Valor = txtValor.Text.Trim(),
                Usuario = string.IsNullOrWhiteSpace(txtUsuario.Text) ? "Admin" : txtUsuario.Text.Trim()
            };

            try
            {
                var resultado = await _conversionService.ConvertirAsync(ddlConversion.SelectedValue, solicitud);

                lblDetalle.Text = $"{resultado.Tipo_Operacion}: {Server.HtmlEncode(resultado.Valor_Entrada)} =";
                lblResultado.Text = Server.HtmlEncode(resultado.Valor_Salida);
                pnlResultado.Visible = true;
            }
            catch (HttpRequestException ex)
            {
                MostrarMensaje(ex.Message);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Error al convertir: {0}", ex);
                MostrarMensaje("Ocurrió un error inesperado al realizar la conversión.");
            }
        }

        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtValor.Text = string.Empty;
            pnlResultado.Visible = false;
            OcultarMensaje();
        }

        private void CargarConversiones()
        {
            ddlConversion.Items.Clear();
            foreach (var tipo in TiposConversion.Lista)
            {
                ddlConversion.Items.Add(new ListItem(tipo.Value, tipo.Key));
            }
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
