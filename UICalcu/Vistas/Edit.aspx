<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Edit.aspx.cs" Inherits="UICalcu.Vistas.Edit" Async="true" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Editar registro de historial</title>
    <link runat="server" href="~/Vistas/Estilos.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="encabezado">
            <h1>Editar registro de historial</h1>
            <div class="navegacion">
                <asp:HyperLink ID="lnkConversiones" runat="server" NavigateUrl="~/Vistas/Conversiones.aspx">Conversiones</asp:HyperLink>
                <asp:HyperLink ID="lnkHistorial" runat="server" NavigateUrl="~/Vistas/Index.aspx" CssClass="activo">Historial</asp:HyperLink>
            </div>
        </div>

        <div class="contenedor">
            <asp:Label ID="lblMensaje" runat="server" CssClass="mensaje-error" Visible="false"></asp:Label>

            <asp:Panel ID="pnlFormulario" runat="server" CssClass="tarjeta">
                <h2>Datos del registro</h2>
                <asp:HiddenField ID="hdnId" runat="server" />

                <div class="campo">
                    <label for="ddlTipoOperacion">Tipo de operación</label>
                    <asp:DropDownList ID="ddlTipoOperacion" runat="server" CssClass="entrada"></asp:DropDownList>
                </div>

                <div class="campo">
                    <label for="txtValorEntrada">Valor de entrada</label>
                    <asp:TextBox ID="txtValorEntrada" runat="server" CssClass="entrada" MaxLength="64"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvValorEntrada" runat="server" ControlToValidate="txtValorEntrada"
                        ErrorMessage="El valor de entrada es obligatorio." CssClass="validador" Display="Dynamic"></asp:RequiredFieldValidator>
                </div>

                <div class="campo">
                    <label for="txtValorSalida">Valor de salida</label>
                    <asp:TextBox ID="txtValorSalida" runat="server" CssClass="entrada" MaxLength="64"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvValorSalida" runat="server" ControlToValidate="txtValorSalida"
                        ErrorMessage="El valor de salida es obligatorio." CssClass="validador" Display="Dynamic"></asp:RequiredFieldValidator>
                </div>

                <div class="campo">
                    <label for="txtFechaAdicion">Fecha de adición</label>
                    <asp:TextBox ID="txtFechaAdicion" runat="server" CssClass="entrada" ReadOnly="true"></asp:TextBox>
                </div>

                <div class="campo">
                    <label for="txtCreadoPor">Creado por</label>
                    <asp:TextBox ID="txtCreadoPor" runat="server" CssClass="entrada" ReadOnly="true"></asp:TextBox>
                </div>

                <div class="campo">
                    <label for="txtModificadoPor">Modificado por</label>
                    <asp:TextBox ID="txtModificadoPor" runat="server" CssClass="entrada" MaxLength="50" Text="Admin"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvModificadoPor" runat="server" ControlToValidate="txtModificadoPor"
                        ErrorMessage="El usuario que modifica es obligatorio." CssClass="validador" Display="Dynamic"></asp:RequiredFieldValidator>
                </div>

                <div class="acciones">
                    <asp:Button ID="btnGuardar" runat="server" Text="Guardar cambios" CssClass="boton" OnClick="btnGuardar_Click" />
                    <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="boton boton-secundario"
                        OnClick="btnCancelar_Click" CausesValidation="false" />
                </div>
            </asp:Panel>
        </div>
    </form>
</body>
</html>
