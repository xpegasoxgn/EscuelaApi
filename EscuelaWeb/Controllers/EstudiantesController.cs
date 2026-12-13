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

        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            try
            {
                var estudiante = await _api.ObtenerPorIdAsync(id);
                if (estudiante == null)
                {
                    return NotFound("el estudiante no existe");
                }
                var modelo = new EditarEstudianteViewModel
                {
                    IdEstudiante = estudiante.IdEstudiante,
                    Nombre = estudiante.Nombre
                };
                return View(modelo);

            }
            catch (HttpRequestException)
            {
                return StatusCode(503, "No se pudo conectar con la API. Por favor, inténtelo más tarde.");
            }
            catch (TaskCanceledException)
            {
                return StatusCode(503, "La solicitud tardó demasiado tiempo. Por favor, inténtelo más tarde.");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Editar(int id, EditarEstudianteViewModel solicitud)
        {
            if (!ModelState.IsValid)
            {
                return View(solicitud);
            }
            try
            {
                bool actualizado = await _api.ActualizarAsync(id, solicitud);
                
                if (!actualizado)
                {
                    return NotFound("el estudiante ya no existe");
                }

                return RedirectToAction(nameof(Index));

            }
            catch (HttpRequestException ex)
            {
                ModelState.AddModelError(string.Empty, "erroral actualizar :" + ex.Message);
                
            }
            catch (TaskCanceledException)
            {
                return StatusCode(503, "La solicitud tardó demasiado tiempo. Por favor, inténtelo más tarde.");
            }
            return View(solicitud);
        }
    }
}
