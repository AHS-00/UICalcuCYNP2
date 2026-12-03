using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Web.UI.WebControls;
using UICalcu.Modelos;
using UICalcu.Servicios;

namespace UICalcu.Vistas
{
    /// <summary>
    /// Página principal: permite ejecutar cualquiera de las 10 conversiones de APICalcu
    /// y probar de una vez los 10 casos del examen.
    /// </summary>
    public partial class Conversiones : System.Web.UI.Page
    {
        /// <summary>Los 10 casos del examen: endpoint, valor de entrada y resultado esperado.</summary>
        private static readonly (string Endpoint, string Valor, string Esperado)[] PruebasExamen =
        {
            ("BinarioADecimal", "1100", "12"),
            ("BinarioAHexadecimal", "101010", "2A"),
            ("BinarioAOctal", "1111", "17"),
            ("DecimalABinario", "1500", "10111011100"),
            ("DecimalAHexadecimal", "3456", "D80"),
            ("DecimalAOctal", "3520", "6700"),
            ("HexadecimalABinario", "1616", "1011000010110"),
            ("HexadecimalADecimal", "25", "37"),
            ("OctalABinario", "34", "11100"),
            ("OctalADecimal", "500", "320")
        };

        private readonly IConversionesService _conversionesService;

        public Conversiones()
        {
            _conversionesService = new ConversionesService(ConexionApi.CrearCliente());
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
                var resultado = await _conversionesService.ConvertirAsync(ddlConversion.SelectedValue, solicitud);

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

        protected async void btnProbarTodas_Click(object sender, EventArgs e)
        {
            OcultarMensaje();
            var filas = new List<object>();
            var numero = 1;

            foreach (var prueba in PruebasExamen)
            {
                string obtenido;
                try
                {
                    var resultado = await _conversionesService.ConvertirAsync(
                        prueba.Endpoint,
                        new SolicitudConversion { Valor = prueba.Valor, Usuario = "PruebasExamen" });
                    obtenido = resultado.Valor_Salida;
                }
                catch (HttpRequestException ex)
                {
                    obtenido = ex.Message;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Trace.TraceError("Error en la prueba {0}: {1}", prueba.Endpoint, ex);
                    obtenido = "Error inesperado";
                }

                filas.Add(new
                {
                    Numero = numero++,
                    Conversion = TiposConversion.Lista[prueba.Endpoint],
                    Entrada = prueba.Valor,
                    Esperado = prueba.Esperado,
                    Obtenido = obtenido,
                    Estado = obtenido == prueba.Esperado ? "Correcto" : "Incorrecto"
                });
            }

            gvPruebas.DataSource = filas;
            gvPruebas.DataBind();
        }

        protected void gvPruebas_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                var celdaEstado = e.Row.Cells[5];
                celdaEstado.CssClass = celdaEstado.Text == "Correcto" ? "estado-ok" : "estado-error";
            }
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
