using EscuelaApi.Entidades;

// paso 2 definir la interfaz de nuestro servicio de inscripcion
namespace EscuelaApi.Servicios
{
    public interface IInscripcionService
    {
        Task<(ResultadoInscripcion Resultado , Inscripcion? inscripcion)>
            CrearAsync(int idestudiante,int idcurso);
        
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
