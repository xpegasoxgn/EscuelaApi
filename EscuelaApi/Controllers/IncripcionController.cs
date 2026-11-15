using Microsoft.AspNetCore.Mvc;
using EscuelaApi.Servicios;
using EscuelaApi.Dtos;
namespace EscuelaApi.Controllers
{
    [ApiController]
    [Route("api/inscripciones")]
    public class IncripcionController:ControllerBase
    {
        private readonly IInscripcionService _inscripcionService;
        public IncripcionController(IInscripcionService inscripcionService)
        {
            _inscripcionService = inscripcionService;
        }

        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] CrearInscripcionDto solicitud)
        {
            var (resultado, inscripcion) = await _inscripcionService.CrearAsync
                (solicitud.IdEstudiante, solicitud.IdCurso);
            return resultado switch
            {
                ResultadoInscripcion.Creada => StatusCode(StatusCodes.Status201Created, inscripcion),
                ResultadoInscripcion.EstudianteNoEncontrado => NotFound(new { mensaje = $"No existe un estudiante con ID {solicitud.IdEstudiante}. favor de revisar" }),
                ResultadoInscripcion.CursoNoEncontrado => NotFound(new { mensaje = $"No existe un curso con ID {solicitud.IdCurso}. favor de revisar" }),
                ResultadoInscripcion.Duplicada => BadRequest(new { mensaje = $"El estudiante con ID {solicitud.IdEstudiante} ya está inscrito en el curso con ID {solicitud.IdCurso}" }),
                _ => StatusCode(StatusCodes.Status500InternalServerError, new { mensaje = "Ocurrió un error inesperado al crear la inscripción." })
            };
        }

    }
}
