using System.ComponentModel.DataAnnotations;
namespace EscuelaApi.Dtos
{
    public class CrearEstudiantesDto
    {
        [Required(ErrorMessage = "el nombre es obligatorio")]
        [StringLength(50, ErrorMessage = "el nombre no puede superar los 50 caracteres")]
        public string Nombre { get; set; } = string.Empty;

    }
}
