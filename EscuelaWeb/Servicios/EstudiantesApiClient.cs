using EscuelaWeb.Models;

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
            var estudiantes = await _http.GetFromJsonAsync<List<EstudianteViewModel>>("api/estudiantes");
            return estudiantes ?? new List<EstudianteViewModel>();
        }
    }
}
