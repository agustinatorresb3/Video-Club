<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Create.aspx.cs" Inherits="videoclub.Views.Peliculas.Create" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Nueva Película</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet">
</head>
<body class="container mt-5">
    <form id="form1" runat="server">
        <div class="col-md-6 mx-auto card p-4 shadow-sm">
            <h2 class="mb-4 text-center">Agregar Nueva Película</h2>
            
            <div class="mb-3">
                <label class="form-label">Título:</label>
                <asp:TextBox ID="txtTitulo" runat="server" CssClass="form-control"></asp:TextBox>
            </div>
            
            <div class="mb-3">
                <label class="form-label">Género:</label>
                <asp:TextBox ID="txtGenero" runat="server" CssClass="form-control"></asp:TextBox>
            </div>

            <div class="mb-3">
                <label class="form-label">Precio:</label>
                <asp:TextBox ID="txtPrecio" runat="server" CssClass="form-control"></asp:TextBox>
            </div>

            <div class="mb-3">
                <label class="form-label">Fecha:</label>
                <asp:TextBox ID="txtFecha" runat="server" TextMode="Date" CssClass="form-control"></asp:TextBox>
            </div>

            <div class="d-flex justify-content-between align-items-center">
                <asp:Button ID="btnGuardar" runat="server" Text="Guardar Película" 
                    CssClass="btn btn-primary" OnClick="btnGuardar_Click" />
                <a href="Index.aspx" class="text-decoration-none">Volver al listado</a>
            </div>
        </div>
    </form>
</body>
</html>