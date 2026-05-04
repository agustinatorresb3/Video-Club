using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using videoclub.Controllers; 

namespace videoclub.Views.Peliculas
{
    public partial class Index : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                PeliculaC control = new PeliculaC();
                gvPeliculas.DataSource = control.Leer();
                gvPeliculas.DataBind();
            }
        }
        private void CargarGris()
        {
            PeliculaC control = new PeliculaC();
            gvPeliculas.DataSource = control.Leer(); // Así se llama ahora
            gvPeliculas.DataBind();
        }
    }
}