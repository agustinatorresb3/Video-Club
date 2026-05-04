<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Index.aspx.cs" Inherits="videoclub.Views.Peliculas.Index" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Listado de Películas</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet">
</head>
<body class="container mt-4">
    <form id="form1" runat="server">
        <div class="card shadow-sm">
            <div class="card-header bg-dark text-white">
                <h2 class="mb-0">MvcMovie</h2>
            </div>
            <div class="card-body">
                <a href="Create.aspx" class="btn btn-link px-0 mb-3">Create New</a>
                
                <asp:GridView ID="gvPeliculas" runat="server" AutoGenerateColumns="False" 
                    CssClass="table table-hover">
                    <Columns>
                        <asp:BoundField DataField="Titulo" HeaderText="Title" />
                        <asp:BoundField DataField="FechaEstreno" HeaderText="ReleaseDate" DataFormatString="{0:d}" />
                        <asp:BoundField DataField="Genero" HeaderText="Genre" />
                        <asp:BoundField DataField="Precio" HeaderText="Price" DataFormatString="{0:C}" />
                        <asp:TemplateField>
                            <ItemTemplate>
                                <a href='Edit.aspx?id=<%# Eval("Id") %>' class="text-primary text-decoration-none">Edit</a> |
                                <a href='Delete.aspx?id=<%# Eval("Id") %>' class="text-primary text-decoration-none">Delete</a>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </form>
</body>
</html>