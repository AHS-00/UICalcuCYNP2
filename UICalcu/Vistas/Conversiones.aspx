<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Conversiones.aspx.cs" Inherits="UICalcu.Vistas.Conversiones" Async="true" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Calculadora de conversiones</title>
    <link runat="server" href="~/Vistas/Estilos.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="encabezado">
            <h1>Calculadora de conversiones</h1>
            <div class="navegacion">
                <asp:HyperLink ID="lnkConversiones" runat="server" NavigateUrl="~/Vistas/Conversiones.aspx" CssClass="activo">Conversiones</asp:HyperLink>
                <asp:HyperLink ID="lnkHistorial" runat="server" NavigateUrl="~/Vistas/Index.aspx">Historial</asp:HyperLink>
            </div>
        </div>

        <div class="contenedor">
            <asp:Label ID="lblMensaje" runat="server" CssClass="mensaje-error" Visible="false"></asp:Label>

            <div class="tarjeta">
                <h2>Convertir un número</h2>
                <p class="descripcion">Elija la conversión, escriba el número y presione Convertir. Cada conversión queda guardada en el historial.</p>

                <div class="campo">
                    <label for="ddlConversion">Conversión</label>
                    <asp:DropDownList ID="ddlConversion" runat="server" CssClass="entrada"></asp:DropDownList>
                </div>

                <div class="campo">
                    <label for="txtValor">Número a convertir</label>
                    <asp:TextBox ID="txtValor" runat="server" CssClass="entrada" MaxLength="64"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvValor" runat="server" ControlToValidate="txtValor"
                        ErrorMessage="Escriba el número que desea convertir." CssClass="validador" Display="Dynamic"
                        ValidationGroup="Convertir"></asp:RequiredFieldValidator>
                </div>

                <div class="campo">
                    <label for="txtUsuario">Usuario</label>
                    <asp:TextBox ID="txtUsuario" runat="server" CssClass="entrada" MaxLength="50" Text="Admin"></asp:TextBox>
                </div>

                <div class="acciones">
                    <asp:Button ID="btnConvertir" runat="server" Text="Convertir" CssClass="boton"
                        OnClick="btnConvertir_Click" ValidationGroup="Convertir" />
                    <asp:Button ID="btnLimpiar" runat="server" Text="Limpiar" CssClass="boton boton-secundario"
                        OnClick="btnLimpiar_Click" CausesValidation="false" />
                </div>

                <asp:Panel ID="pnlResultado" runat="server" CssClass="resultado" Visible="false">
                    <div><asp:Label ID="lblDetalle" runat="server"></asp:Label></div>
                    <div class="resultado-valor"><asp:Label ID="lblResultado" runat="server"></asp:Label></div>
                </asp:Panel>
            </div>

            <div class="tarjeta">
                <h2>Pruebas del examen</h2>
                <p class="descripcion">Ejecuta las 10 conversiones solicitadas en el examen contra APICalcu y compara el resultado obtenido con el esperado.</p>

                <asp:Button ID="btnProbarTodas" runat="server" Text="Probar las 10 conversiones" CssClass="boton"
                    OnClick="btnProbarTodas_Click" CausesValidation="false" />

                <asp:GridView ID="gvPruebas" runat="server" AutoGenerateColumns="false" CssClass="tabla"
                    GridLines="None" Style="margin-top: 14px;" OnRowDataBound="gvPruebas_RowDataBound">
                    <Columns>
                        <asp:BoundField DataField="Numero" HeaderText="#" />
                        <asp:BoundField DataField="Conversion" HeaderText="Conversión" />
                        <asp:BoundField DataField="Entrada" HeaderText="Entrada" />
                        <asp:BoundField DataField="Esperado" HeaderText="Esperado" />
                        <asp:BoundField DataField="Obtenido" HeaderText="Obtenido" />
                        <asp:BoundField DataField="Estado" HeaderText="Estado" />
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </form>
</body>
</html>
