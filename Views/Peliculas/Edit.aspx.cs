using System;
using videoclub.Controllers;
using videoclub.Models;

namespace videoclub.Views.Peliculas
{
    public partial class Edit : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // SI NO PONÉS ESTE IF, EL MODIFICAR NO ANDA NUNCA
            if (!IsPostBack)
            {
                CargarDatos();
            }
        }

        private void CargarDatos()
        {
            if (int.TryParse(Request.QueryString["id"], out int idEditar))
            {
                PeliculaC control = new PeliculaC();
                var p = control.Leer().Find(x => x.Id == idEditar);
                if (p != null)
                {
                    txtTitulo.Text = p.Titulo;
                    txtGenero.Text = p.Genero;
                    txtPrecio.Text = p.Precio.ToString();
                    txtFecha.Text = p.FechaEstreno.ToString("yyyy-MM-dd");
                }
            }
        }

        protected void btnActualizar_Click(object sender, EventArgs e)
        {
            if (int.TryParse(Request.QueryString["id"], out int id))
            {
                Pelicula pModificada = new Pelicula()
                {
                    Id = id,
                    Titulo = txtTitulo.Text,
                    Genero = txtGenero.Text,
                    Precio = decimal.Parse(txtPrecio.Text),
                    FechaEstreno = DateTime.Parse(txtFecha.Text)
                };

                PeliculaC control = new PeliculaC();
                control.Actualizar(pModificada);

                Response.Redirect("Index.aspx");
            }
        }
    }
}