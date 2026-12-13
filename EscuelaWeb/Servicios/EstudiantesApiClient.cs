using EscuelaWeb.Models;
using System.Net.Http.Json;
namespace EscuelaWeb.Servicios
{
    public class EstudiantesApiClient
    {
        private readonly HttpClient _http;
        public EstudiantesApiClient(HttpClient http)
        {
            _http = http;
        }
        public async Task<List<EstudianteViewModel>> ListarAsync()
        {
            var estudiates = await _http.GetFromJsonAsync<List<EstudianteViewModel>>("api/estudiantes");
            return estudiates ?? new List<EstudianteViewModel>();
        }
        public async Task<EstudianteViewModel> CrearAsync(CrearEstudianteViewModel solicitud)
        {
            var datos = new { Nombre = solicitud.Nombre.Trim() };

            using var response = await _http.PostAsJsonAsync("api/estudiantes", datos);

            response.EnsureSuccessStatusCode();

            var estudiante = await response.Content.ReadFromJsonAsync<EstudianteViewModel>();
            return estudiante ?? throw new InvalidOperationException("No se pudo crear el estudiante");
        }
 

}
}
