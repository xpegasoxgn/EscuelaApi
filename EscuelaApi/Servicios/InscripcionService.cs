using EscuelaApi.Entidades;
using EscuelaApi.Infrastructura.Conexiones;
using Microsoft.EntityFrameworkCore;
using EscuelaApi.Dtos;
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

        public async Task<List<InscripcionRespuestaDto>> ListarAsync(int? idEstudiante = null,
            int? idCurso =null)
        {
            var consulta = from inscripcion in _db.Inscripciones
                           join estudiante in _db.Estudiantes
                            on inscripcion.IdEstudiante equals estudiante.IdEstudiante
                           join curso in _db.Cursos
                            on inscripcion.IdCurso equals curso.IdCurso
                           orderby inscripcion.IdInscripcion
                           select new InscripcionRespuestaDto
                           {
                               IdInscripcion = inscripcion.IdInscripcion,
                               IdEstudiante = estudiante.IdEstudiante,
                               NombreEstudiante = estudiante.Nombre,
                               IdCurso = curso.IdCurso,
                               NombreCurso = curso.Nombre,
                               FechaInscripcion = inscripcion.FechaInscripcion
                           };


            //consultando un servicio externo  digamos consultamos la base de la aduana 

            // async permite trabajar con esperas 
            // await indica en que punto necesitamos esperar el resultado para continuar  mientras la bd responde el servidor atender otras solictudes 
            if (idEstudiante.HasValue)
            {
                consulta = consulta.Where(inscripcion => inscripcion.IdEstudiante == idEstudiante.Value);
            }
            if(idCurso.HasValue)
            {
                consulta = consulta.Where(inscripcion => inscripcion.IdCurso == idCurso.Value);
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
            _db.Inscripciones.Remove(inscripcion);//preparando la elimininacion|    
            await _db.SaveChangesAsync();
            return ResultadoCancelarInscripcion.Cancelada;
        }
    }
}
