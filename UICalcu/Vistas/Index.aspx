<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Index.aspx.cs" Inherits="UICalcu.Vistas.Index" Async="true" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Historial de conversiones</title>
    <link runat="server" href="~/Vistas/Estilos.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="encabezado">
            <h1>Historial de conversiones</h1>
            <div class="navegacion">
                <asp:HyperLink ID="lnkConversiones" runat="server" NavigateUrl="~/Vistas/Conversiones.aspx">Conversiones</asp:HyperLink>
                <asp:HyperLink ID="lnkHistorial" runat="server" NavigateUrl="~/Vistas/Index.aspx" CssClass="activo">Historial</asp:HyperLink>
            </div>
        </div>

        <div class="contenedor">
            <asp:Label ID="lblMensaje" runat="server" CssClass="mensaje-error" Visible="false"></asp:Label>

            <div class="tarjeta">
                <h2>Buscar</h2>
                <div class="fila">
                    <div>
                        <label for="txtTipoOperacion">Tipo de operación</label><br />
                        <asp:TextBox ID="txtTipoOperacion" runat="server" CssClass="entrada" MaxLength="100" placeholder="Ej.: Binario"></asp:TextBox>
                    </div>
                    <asp:Button ID="btnBuscar" runat="server" Text="Buscar por tipo" CssClass="boton" OnClick="btnBuscar_Click" />
                    <div>
                        <label for="txtId">Id</label><br />
                        <asp:TextBox ID="txtId" runat="server" CssClass="entrada" TextMode="Number" Width="90px"></asp:TextBox>
                    </div>
                    <asp:Button ID="btnBuscarId" runat="server" Text="Buscar por Id" CssClass="boton" OnClick="btnBuscarId_Click" />
                    <asp:Button ID="btnMostrarTodo" runat="server" Text="Mostrar todo" CssClass="boton boton-secundario" OnClick="btnMostrarTodo_Click" />
                </div>
            </div>

            <div class="tarjeta">
                <div class="fila" style="justify-content: space-between;">
                    <h2 style="margin: 0;">Registros</h2>
                    <asp:HyperLink ID="lnkCrear" runat="server" NavigateUrl="~/Vistas/Create.aspx" CssClass="boton">Nuevo registro</asp:HyperLink>
                </div>

                <asp:GridView ID="gvHistorial" runat="server" AutoGenerateColumns="false" CssClass="tabla"
                    GridLines="None" DataKeyNames="Id" OnRowCommand="gvHistorial_RowCommand"
                    EmptyDataText="No hay registros para mostrar.">
                    <Columns>
                        <asp:BoundField DataField="Id" HeaderText="Id" />
                        <asp:BoundField DataField="Tipo_Operacion" HeaderText="Tipo de operación" />
                        <asp:BoundField DataField="Valor_Entrada" HeaderText="Entrada" />
                        <asp:BoundField DataField="Valor_Salida" HeaderText="Salida" />
                        <asp:BoundField DataField="Fecha_Adicion" HeaderText="Fecha de adición" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
                        <asp:BoundField DataField="Creado_Por" HeaderText="Creado por" />
                        <asp:BoundField DataField="Fecha_Modificacion" HeaderText="Fecha de modificación" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
                        <asp:BoundField DataField="Modificado_Por" HeaderText="Modificado por" />
                        <asp:TemplateField HeaderText="Acciones">
                            <ItemTemplate>
                                <asp:HyperLink ID="lnkEditar" runat="server" NavigateUrl='<%# "~/Vistas/Edit.aspx?id=" + Eval("Id") %>'>Editar</asp:HyperLink>
                                <asp:LinkButton ID="btnEliminar" runat="server" CommandName="Eliminar" CommandArgument='<%# Eval("Id") %>'
                                    CssClass="eliminar" OnClientClick="return confirm('¿Desea eliminar este registro?');">Eliminar</asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </form>
</body>
</html>
