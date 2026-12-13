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
        [HttpGet]
        public IActionResult Crear()
        {
            return View(new CrearEstudianteViewModel());
            
        }
        [HttpPost]
        [ValidateAntiForgeryToken]//validar
        public async Task<IActionResult> Crear(CrearEstudianteViewModel solicitud)
        {
            if(!ModelState.IsValid)
            {
                return View(solicitud);
            }
            try
            {
                await _api.CrearAsync(solicitud);
                return RedirectToAction(nameof(Index));
            }
            catch(HttpRequestException)
            {
                ModelState.AddModelError(string.Empty, "No se pudo conectar con la API. Por favor, inténtelo más tarde.");
            }
            catch (TaskCanceledException)
            {
                ModelState.AddModelError(string.Empty, "La solicitud tardó demasiado tiempo. Por favor, inténtelo más tarde.");
            }
            return View(solicitud);
        }

    }
}
