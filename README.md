# VideoClub - Gestión de Películas

**Estudiante:** Agustina Torres  
**Institución:** Universidad Abierta Interamericana (UAI)  
**Carrera:** Ingeniería en Sistemas - 4to Año  
**Asignatura:** Desarrollo y Arquitecturas Web 

## Descripción del Proyecto
Este proyecto es una aplicación web desarrollada en **ASP.NET WebForms** que implementa un CRUD (Create, Read, Update, Delete) completo para un sistema de gestión de películas. La aplicación permite administrar un catálogo de títulos, géneros, precios y fechas de estreno.

## Tecnologías Utilizadas
*   **Lenguaje:** C# (.NET Framework 4.8)
*   **Interfaz:** ASP.NET WebForms con motor de diseño en HTML/CSS
*   **Persistencia:** Gestión de datos mediante **HttpCookies**
*   **Arquitectura:** Separación de responsabilidades mediante Controladores, Modelos y Vistas

## Funcionalidades Implementadas
*   **Index:** Visualización dinámica de películas mediante un control 
*   **Create:** Formulario para agregar nuevas películas 
*   **Edit:** Edición de registros existentes
*   **Delete:** Eliminación de registros de la cookie y redirección automática

## Arquitectura de Archivos
*   `/Models/Pelicula.cs`: Clase que define la entidad película
*   `/Controllers/PeliculaC.cs`: Lógica de negocio y persistencia de cookies (Lectura/Escritura JSON)
*   `/Views/Peliculas/`: Contiene los archivos `.aspx` y `.aspx.cs` para cada operación del CRUD
