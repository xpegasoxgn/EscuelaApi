namespace EscuelaApi.Dtos
{
    public class InscripcionRespuestaDto
    {
        public int IdInscripcion { get; set; }
        public int IdEstudiante { get; set; }
        public string NombreEstudiante { get; set; } = string.Empty;
        public  int IdCurso { get; set; }
        public string NombreCurso { get; set; } = string.Empty;
        public DateOnly FechaInscripcion { get; set; }
    }
}
