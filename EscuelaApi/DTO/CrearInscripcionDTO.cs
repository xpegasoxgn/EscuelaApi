using System.ComponentModel.DataAnnotations;

namespace EscuelaAPI.DTO
{
    public class CrearInscripcionDTO
    {
        [Range(1, int.MaxValue, ErrorMessage = "El ID del estudiante debe ser un valor mayor a 0.")]
        public int IdEstudiante { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "El ID del curso debe ser un valor mayor a 0.")]
        public int IdCurso { get; set; }
    }
}
