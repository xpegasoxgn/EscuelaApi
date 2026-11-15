using EscuelaApi.Entidades;
using EscuelaApi.Infraestructura.Conexiones;
using Microsoft.EntityFrameworkCore;

namespace EscuelaApi.Servicios
{
    public class InscripcionService : IInscripcionService
    {
        private readonly EscuelaDbContext _db;

        public InscripcionService(EscuelaDbContext db)
        {
            _db = db;
        }

        public async Task<(ResultadoInscripcion Resultado, Inscripcion? Inscripcion)> CrearAsync(int idEstudiante, int idCurso)
        {
            // 1. ¿Existe el estudiante?
            if (!await _db.Estudiantes.AnyAsync(e => e.IdEstudiante == idEstudiante))
            {
                return (ResultadoInscripcion.EstudianteNoEncontrado, null);
            }

            // 2. ¿Existe el curso?
            if (!await _db.Cursos.AnyAsync(c => c.IdCurso == idCurso))
            {
                return (ResultadoInscripcion.CursoNoEncontrado, null);
            }

            // 3. ¿El estudiante ya está inscrito en este curso?
            bool yaInscrito = await _db.Inscripciones.AnyAsync(i =>
                i.IdEstudiante == idEstudiante && i.IdCurso == idCurso);
            if (yaInscrito)
            {
                return (ResultadoInscripcion.Duplicada, null);
            }

            // 4. Crear la inscripción con la fecha actual del servidor
            var inscripcion = new Inscripcion
            {
                IdEstudiante = idEstudiante,
                IdCurso = idCurso,
                FechaInscripcion = DateOnly.FromDateTime(DateTime.Today)
            };

            _db.Inscripciones.Add(inscripcion);
            await _db.SaveChangesAsync();

            return (ResultadoInscripcion.Creada, inscripcion);
        }
    }
}
