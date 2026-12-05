using EscuelaApi.Entidades;
using EscuelaApi.Dtos;

// paso 2 definir la interfaz de nuestro servicio de inscripcion
namespace EscuelaApi.Servicios
{
    public interface IInscripcionService
    {
        Task<(ResultadoInscripcion Resultado , Inscripcion? inscripcion)>
            CrearAsync(int idestudiante,int idcurso);
            Task<List<InscripcionRespuestaDto>> ListarAsync(int? idEstudiante=null, int? idCurso=null);
        Task <ResultadoCancelarInscripcion> CancelarAsync(int idInscripcion);


    }
    public enum ResultadoCancelarInscripcion
    {
        Cancelada,
        InscripcionNoEncontrada
    }
    public enum ResultadoInscripcion
    {
        Creada,
        EstudianteNoEncontrado,
        CursoNoEncontrado,
        InscripcionExistente,
        Duplicada
    }

    


}
