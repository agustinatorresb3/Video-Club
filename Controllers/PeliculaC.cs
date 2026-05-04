using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Script.Serialization;
using videoclub.Models;

namespace videoclub.Controllers
{
    public class PeliculaC
    {
        private const string CookieName = "MisPeliculas";

        public List<Pelicula> Leer()
        {
            HttpCookie cookie = HttpContext.Current.Request.Cookies[CookieName];
            if (cookie == null || string.IsNullOrEmpty(cookie.Value)) return new List<Pelicula>();
            var serializer = new JavaScriptSerializer();
            return serializer.Deserialize<List<Pelicula>>(HttpUtility.UrlDecode(cookie.Value));
        }

        private void GuardarTodo(List<Pelicula> lista)
        {
            var serializer = new JavaScriptSerializer();
            string json = serializer.Serialize(lista);
            HttpCookie cookie = new HttpCookie(CookieName, HttpUtility.UrlEncode(json))
            {
                Expires = DateTime.Now.AddDays(7)
            };
            HttpContext.Current.Response.Cookies.Add(cookie);
        }

        public void Crear(Pelicula p)
        {
            List<Pelicula> lista = Leer();
            lista.Add(p);
            GuardarTodo(lista);
        }

        public void Actualizar(Pelicula pEditada)
        {
            List<Pelicula> lista = Leer();
            int index = lista.FindIndex(x => x.Id == pEditada.Id);
            if (index != -1)
            {
                lista[index] = pEditada; // Reemplaza la vieja por la nueva
                GuardarTodo(lista);      // ESTA LÍNEA ES LA QUE HACE QUE SE GUARDE
            }
        }

        public void Eliminar(int id)
        {
            List<Pelicula> lista = Leer();
            lista.RemoveAll(x => x.Id == id);
            GuardarTodo(lista);
        }
    }
}