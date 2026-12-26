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

        [HttpGet]
        public IActionResult Crear()
        {
            return View(new CrearEstudianteViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(CrearEstudianteViewModel modelo)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            try
            {
                await _api.CrearAsync(modelo);
                return RedirectToAction(nameof(Index));
            }
            catch (HttpRequestException ex)
            {
                ModelState.AddModelError(string.Empty, $"No se pudo registrar el estudiante en EscuelaApi ({ex.Message}).");
            }
            catch (TaskCanceledException)
            {
                ModelState.AddModelError(string.Empty, "La consulta tardó demasiado tiempo o la API no está disponible.");
            }

            return View(modelo);
        }

        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            try
            {
                var estudiante = await _api.ObtenerPorIdAsync(id);
                if (estudiante == null)
                {
                    return NotFound("El estudiante no existe");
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
        [ValidateAntiForgeryToken]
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
                    return NotFound("El estudiante ya no existe");
                }
                return RedirectToAction(nameof(Index));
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
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int id)
        {
            try
            {
                var resultado = await _api.EliminarAsync(id);
                switch (resultado)
                {
                    case ResultadoEliminarEstudianteWeb.Eliminado:
                        TempData["Exito"] = "Estudiante eliminado correctamente.";
                        break;
                    case ResultadoEliminarEstudianteWeb.NoEncontrado:
                        TempData["Error"] = "El estudiante no existe o ya fue eliminado.";
                        break;
                    case ResultadoEliminarEstudianteWeb.TieneInscripciones:
                        TempData["Error"] = "No se puede eliminar el estudiante porque tiene inscripciones asociadas.";
                        break;
                }
            }
            catch (HttpRequestException)
            {
                TempData["Error"] = "No se pudo conectar con la API para eliminar el estudiante.";
            }
            catch (TaskCanceledException)
            {
                TempData["Error"] = "La solicitud tardó demasiado tiempo o la API no está disponible.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
