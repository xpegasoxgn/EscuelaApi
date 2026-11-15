using EscuelaApi.Servicios;
using EscuelaAPI.DTO;
using Microsoft.AspNetCore.Mvc;

namespace EscuelaApi.Controllers
{
    [ApiController]
    [Route("api/inscripciones")]
    public class InscripcionController : ControllerBase
    {
        private readonly IInscripcionService _inscripcionService;

        public InscripcionController(IInscripcionService inscripcionService)
        {
            _inscripcionService = inscripcionService;
        }

        // POST: api/inscripciones
        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] CrearInscripcionDTO solicitud)
        {
            var (resultado, inscripcion) = await _inscripcionService.CrearAsync(solicitud.IdEstudiante, solicitud.IdCurso);

            return resultado switch
            {
                ResultadoInscripcion.Creada => StatusCode(StatusCodes.Status201Created, inscripcion),
                ResultadoInscripcion.EstudianteNoEncontrado => NotFound(new { mensaje = $"No existe un estudiante con ID {solicitud.IdEstudiante}. Favor de revisar." }),
                ResultadoInscripcion.CursoNoEncontrado => NotFound(new { mensaje = $"No existe un curso con ID {solicitud.IdCurso}. Favor de revisar." }),
                ResultadoInscripcion.Duplicada => BadRequest(new { mensaje = $"El estudiante con ID {solicitud.IdEstudiante} ya está inscrito en el curso con ID {solicitud.IdCurso}." }),
                _ => StatusCode(StatusCodes.Status500InternalServerError, new { mensaje = "Ocurrió un error inesperado al crear la inscripción." })
            };
        }
    }
}
