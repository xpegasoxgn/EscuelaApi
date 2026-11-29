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

        // GET: api/inscripciones?idEstudiante=1&idCurso=2
        [HttpGet]
        public async Task<IActionResult> Listar([FromQuery] int? idEstudiante = null, [FromQuery] int? idCurso = null)
        {
            if (idEstudiante.HasValue && idEstudiante.Value <= 0)
            {
                return BadRequest(new { mensaje = "El ID del estudiante debe ser un número positivo." });
            }

            if (idCurso.HasValue && idCurso.Value <= 0)
            {
                return BadRequest(new { mensaje = "El ID del curso debe ser un número positivo." });
            }

            var inscripciones = await _inscripcionService.ListarAsync(idEstudiante, idCurso);
            return Ok(inscripciones);
        }

        // DELETE: api/inscripciones/{id}
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Cancelar(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new { mensaje = "El ID de la inscripción debe ser un número positivo." });
            }

            var resultado = await _inscripcionService.CancelarAsync(id);

            return resultado switch
            {
                ResultadoCancelarInscripcion.Cancelada => Ok(new { mensaje = "Inscripción cancelada exitosamente." }),
                ResultadoCancelarInscripcion.InscripcionNoEncontrada => NotFound(new { mensaje = "Inscripción no encontrada." }),
                _ => StatusCode(StatusCodes.Status500InternalServerError, new { mensaje = "Ocurrió un error inesperado al cancelar la inscripción." })
            };
        }
    }
}
