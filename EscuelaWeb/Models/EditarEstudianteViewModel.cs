using System.ComponentModel.DataAnnotations;

namespace EscuelaWeb.Models
{
    public class EditarEstudianteViewModel
    {
        [Required]
        public int IdEstudiante { get; set; }

        [Required(ErrorMessage = "El nombre es requerido")]
        [StringLength(50, ErrorMessage = "El nombre no puede exceder los 50 caracteres")]
        public string Nombre { get; set; } = string.Empty;
    }
}
