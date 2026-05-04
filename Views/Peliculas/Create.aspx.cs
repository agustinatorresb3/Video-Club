using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using videoclub.Controllers;
using videoclub.Models;

namespace videoclub.Views.Peliculas
{
    public partial class Create : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            PeliculaC control = new PeliculaC();
            var listaActual = control.Leer(); 

            Pelicula nueva = new Pelicula()
            {
                Id = listaActual.Count + 1, 
                Titulo = txtTitulo.Text,
                Genero = txtGenero.Text,
                Precio = decimal.Parse(txtPrecio.Text),
                FechaEstreno = DateTime.Parse(txtFecha.Text)
            };

            control.Crear(nueva);

            Response.Redirect("Index.aspx");
        }
    }
}