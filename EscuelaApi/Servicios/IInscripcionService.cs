using EscuelaApi.Entidades;

namespace EscuelaApi.Servicios
{
    public interface IInscripcionService
    {
        Task<(ResultadoInscripcion Resultado, Inscripcion? Inscripcion)> CrearAsync(int idEstudiante, int idCurso);
    }

    /* Estados para saber qué código HTTP responder en el controlador */
    public enum ResultadoInscripcion
    {
        Creada,                  // 201 Created
        EstudianteNoEncontrado,  // 404 NotFound
        CursoNoEncontrado,       // 404 NotFound
        Duplicada                // 400 BadRequest (ya está inscrito en este curso)
    }
}
