using EscuelaApi.Entidades;
using EscuelaApi.Infraestructura.Conexiones;
using Microsoft.EntityFrameworkCore;
using EscuelaApi.DTO;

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

        public async Task<List<InscripcionRespuestaDTO>> ListarAsync(int? idEstudiante = null, int? idCurso = null)
        {
            var consulta = from inscripcion in _db.Inscripciones
                           join estudiante in _db.Estudiantes 
                            on inscripcion.IdEstudiante equals estudiante.IdEstudiante
                           join curso in _db.Cursos 
                            on inscripcion.IdCurso equals curso.IdCurso
                           orderby inscripcion.IdInscripcion
                           select new InscripcionRespuestaDTO
                           {
                               IdInscripcion = inscripcion.IdInscripcion,
                               IdEstudiante = estudiante.IdEstudiante,
                               NombreEstudiante = estudiante.Nombre,
                               IdCurso = curso.IdCurso,
                               NombreCurso = curso.Nombre,
                               FechaInscripcion = inscripcion.FechaInscripcion.ToDateTime(TimeOnly.MinValue)
                           };

            if (idEstudiante.HasValue)
            {
                consulta = consulta.Where(i => i.IdEstudiante == idEstudiante.Value);
            }
            if (idCurso.HasValue)
            {
                consulta = consulta.Where(i => i.IdCurso == idCurso.Value);
            }

            return await consulta.ToListAsync();
        }

        public async Task<ResultadoCancelarInscripcion> CancelarAsync(int idInscripcion)
        {
            var inscripcion = await _db.Inscripciones.FindAsync(idInscripcion);
            if (inscripcion == null)
            {
                return ResultadoCancelarInscripcion.InscripcionNoEncontrada;
            }

            _db.Inscripciones.Remove(inscripcion); // Preparando la eliminación de la inscripción
            await _db.SaveChangesAsync();
            return ResultadoCancelarInscripcion.Cancelada;
        }
    }
}
