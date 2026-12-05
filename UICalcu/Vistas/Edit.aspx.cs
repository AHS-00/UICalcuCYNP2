using System;
using System.Globalization;
using System.Net.Http;
using System.Web.UI.WebControls;
using UICalcu.Modelos;
using UICalcu.Servicios;

namespace UICalcu.Vistas
{
    /// <summary>
    /// Formulario para modificar un registro de historial existente (Edit.aspx?id=N).
    /// </summary>
    public partial class Edit : System.Web.UI.Page
    {
        private const string FormatoFecha = "dd/MM/yyyy HH:mm:ss";

        private readonly IHistorialConversionService _historialConversionService;

        public Edit()
        {
            _historialConversionService = new HistorialConversionService(new HttpClient { BaseAddress = new Uri("https://localhost:7048/") });
        }

        protected async void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                return;
            }

            foreach (var tipo in TiposConversion.Lista.Values)
            {
                ddlTipoOperacion.Items.Add(new ListItem(tipo, tipo));
            }

            int id;
            if (!int.TryParse(Request.QueryString["id"], out id) || id <= 0)
            {
                MostrarError("El Id del registro no es válido.");
                return;
            }

            try
            {
                var historial = await _historialConversionService.ObtenerHistorialConversionPorIdAsync(id);
                if (historial == null)
                {
                    MostrarError($"No existe un registro con Id {id}.");
                    return;
                }

                hdnId.Value = historial.Id.ToString();
                if (ddlTipoOperacion.Items.FindByValue(historial.Tipo_Operacion) == null)
                {
                    ddlTipoOperacion.Items.Add(new ListItem(historial.Tipo_Operacion, historial.Tipo_Operacion));
                }
                ddlTipoOperacion.SelectedValue = historial.Tipo_Operacion;
                txtValorEntrada.Text = historial.Valor_Entrada;
                txtValorSalida.Text = historial.Valor_Salida;
                txtFechaAdicion.Text = historial.Fecha_Adicion.ToString(FormatoFecha, CultureInfo.InvariantCulture);
                txtCreadoPor.Text = historial.Creado_Por;
            }
            catch (HttpRequestException ex)
            {
                MostrarError(ex.Message);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Error al cargar el registro {0}: {1}", id, ex);
                MostrarError("Ocurrió un error inesperado al cargar el registro.");
            }
        }

        protected async void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }

            try
            {
                var historial = new HistorialConversion
                {
                    Id = int.Parse(hdnId.Value),
                    Tipo_Operacion = ddlTipoOperacion.SelectedValue,
                    Valor_Entrada = txtValorEntrada.Text.Trim(),
                    Valor_Salida = txtValorSalida.Text.Trim(),
                    Fecha_Adicion = DateTime.ParseExact(txtFechaAdicion.Text, FormatoFecha, CultureInfo.InvariantCulture),
                    Creado_Por = txtCreadoPor.Text,
                    Fecha_Modificacion = DateTime.Now,
                    Modificado_Por = txtModificadoPor.Text.Trim()
                };

                await _historialConversionService.ModificarHistorialConversionAsync(historial);
                Response.Redirect("Index.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (HttpRequestException ex)
            {
                MostrarMensaje(ex.Message);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Error al modificar el registro: {0}", ex);
                MostrarMensaje("Ocurrió un error inesperado al guardar los cambios.");
            }
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            Response.Redirect("Index.aspx");
        }

        /// <summary>Muestra un error que impide editar y oculta el formulario.</summary>
        private void MostrarError(string mensaje)
        {
            MostrarMensaje(mensaje);
            pnlFormulario.Visible = false;
        }

        private void MostrarMensaje(string mensaje)
        {
            lblMensaje.Text = Server.HtmlEncode(mensaje);
            lblMensaje.Visible = true;
        }
    }
}
