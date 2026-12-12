using EscuelaWeb.Models;   
using Microsoft.AspNetCore.Mvc;


namespace EscuelaWeb.Controllers
{
    public class EstudiantesController: Controller
    {
        public IActionResult Index()
        {
            var estudiantes = new List<EstudianteViewModel>
            {
                new EstudianteViewModel { IdEstudiante = 1, Nombre = "Juan" },
                new EstudianteViewModel { IdEstudiante = 2, Nombre = "María"},
                new EstudianteViewModel { IdEstudiante = 3, Nombre = "Carlos"}
            };
            return View(estudiantes);
        }
    }
}
