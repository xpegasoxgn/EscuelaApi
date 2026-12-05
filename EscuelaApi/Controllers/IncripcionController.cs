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

        [HttpGet]
        public async Task<IActionResult> Listar([FromQuery] int? idEstudiante = null, [FromQuery] int? idCurso = null)
        {
            if (idEstudiante.HasValue && idEstudiante.Value <= 0)
            {
                return BadRequest(new { mensaje = "El ID del estudiante debe ser un número positivo." });
            }
            if (idCurso.HasValue && idCurso.Value <= 0)
            {
                return BadRequest(new { mensaje = "El ID del curso  debe ser mayor a 0 o positivo." });
            }

            var inscripciones = await _inscripcionService.ListarAsync(idEstudiante, idCurso);
            

            return Ok(inscripciones);
        }
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Cancelar(int id)
        {
            if(id<=0)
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

        //La administración necesita consultar quiénes están inscritos en un curso.
        //También quiere comprobar las inscripciones de un estudiante en un curso específico
    }
}
