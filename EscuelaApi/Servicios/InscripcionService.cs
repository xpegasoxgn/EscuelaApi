using EscuelaApi.Entidades;
using EscuelaApi.Infrastructura.Conexiones;
using Microsoft.EntityFrameworkCore;

namespace EscuelaApi.Servicios
{
    // paso 3 definir el service creando la inscripcion 
    public class InscripcionService : IInscripcionService
    {
        private readonly EscuelaDbContext _db;
        public InscripcionService(EscuelaDbContext db)
        {
            _db = db;
        }

        public async Task<(ResultadoInscripcion Resultado , Inscripcion? inscripcion)>
            CrearAsync(int idEstudiante, int idCurso)
        {
            // 1. existe el estudiante?
            if (!await _db.Estudiantes.AnyAsync(e => e.IdEstudiante == idEstudiante))
            {
                return (ResultadoInscripcion.EstudianteNoEncontrado, null);
            }

            // 2. existe el curso?
            if (!await _db.Cursos.AnyAsync(c => c.IdCurso == idCurso))
            {
                return (ResultadoInscripcion.CursoNoEncontrado, null);
            }

            // 3. este estudiante  ya esta incrito en este curso?
            bool yainscrito = await _db.Inscripciones.AnyAsync(i =>
                i.IdEstudiante == idEstudiante && i.IdCurso == idCurso);
            if (yainscrito)
            {
                return (ResultadoInscripcion.Duplicada, null);
            }


            var inscripcion = new Inscripcion
            {
                IdEstudiante = idEstudiante,
                IdCurso = idCurso,
                //fecha actual
                FechaInscripcion=DateOnly.FromDateTime(DateTime.Today)
            };
            _db.Inscripciones.Add(inscripcion);
            await _db.SaveChangesAsync();
            return (ResultadoInscripcion.Creada,inscripcion);
        }
    }
}
