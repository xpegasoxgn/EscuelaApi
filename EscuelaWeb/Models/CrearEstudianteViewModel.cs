using System.ComponentModel.DataAnnotations;

namespace EscuelaWeb.Models
{
    public class CrearEstudianteViewModel
    {
        [Required(ErrorMessage = "El nombre del estudiante es obligatorio.")]
        [Display(Name = "Nombre del estudiante")]
        public string Nombre { get; set; } = string.Empty;
    }
}
