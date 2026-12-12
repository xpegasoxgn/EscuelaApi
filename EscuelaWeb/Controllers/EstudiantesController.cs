using EscuelaWeb.Models;

using Microsoft.AspNetCore.Mvc;
using EscuelaWeb.Servicios;

namespace EscuelaWeb.Controllers
{
    public class EstudiantesController:Controller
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
                ViewBag.Error= "no se pudo consultar escuelapi.revisa su ejecucoin y direccion";

               
            }
            catch (TaskCanceledException)
            {
                ViewBag.Error = "la consulta tardo demasiado tiempo o el api no esta disponible";
            }
            return View(new List<EstudianteViewModel>());


        }
    }
}
