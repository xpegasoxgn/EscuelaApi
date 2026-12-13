using EscuelaWeb.Models;
using EscuelaWeb.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace EscuelaWeb.Controllers
{
    public class EstudiantesController : Controller
    {
        private readonly EstudiantesApiClient _api;

        public EstudiantesController(EstudiantesApiClient api)
        {
            _api = api;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var estudiantes = await _api.ListarAsync();
                return View(estudiantes);
            }
            catch (HttpRequestException)
            {
                ViewBag.Error = "No se pudo consultar EscuelaApi. Revisa su ejecución y dirección.";
            }
            catch (TaskCanceledException)
            {
                ViewBag.Error = "La consulta tardó demasiado tiempo o la API no está disponible.";
            }

            return View(new List<EstudianteViewModel>());
        }
    }
}
