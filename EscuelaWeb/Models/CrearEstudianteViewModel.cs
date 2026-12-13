using System.ComponentModel.DataAnnotations;

namespace EscuelaWeb.Models
{
    public class CrearEstudianteViewModel
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(50, ErrorMessage = "El nombre no puede tener más de 50 caracteres")]
        [Display(Name = "Nombre del estudiante")]
        public string Nombre { get; set; } = string.Empty;
    }
}
