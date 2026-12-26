using System.Net;
using EscuelaWeb.Models;

namespace EscuelaWeb.Servicios
{
    public enum ResultadoEliminarEstudianteWeb
    {
        Eliminado,
        NoEncontrado,
        TieneInscripciones
    }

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

        public async Task<EstudianteViewModel> CrearAsync(CrearEstudianteViewModel solicitud)
        {
            var datos = new { Nombre = solicitud.Nombre.Trim() };
            using var response = await _http.PostAsJsonAsync("api/estudiantes", datos);
            response.EnsureSuccessStatusCode();

            var estudiante = await response.Content.ReadFromJsonAsync<EstudianteViewModel>();
            return estudiante ?? throw new InvalidOperationException("No se pudo crear el estudiante.");
        }

        public async Task<EstudianteViewModel?> ObtenerPorIdAsync(int id)
        {
            using var respuesta = await _http.GetAsync($"api/estudiantes/{id}");
            if (respuesta.StatusCode == HttpStatusCode.NotFound)
            {
                return null;
            }
            respuesta.EnsureSuccessStatusCode();
            return await respuesta.Content.ReadFromJsonAsync<EstudianteViewModel>();
        }

        public async Task<bool> ActualizarAsync(int id, EditarEstudianteViewModel solicitud)
        {
            var datos = new { Nombre = solicitud.Nombre.Trim() };
            using var response = await _http.PutAsJsonAsync($"api/estudiantes/{id}", datos);
            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return false;
            }
            response.EnsureSuccessStatusCode();
            return true;
        }

        public async Task<ResultadoEliminarEstudianteWeb> EliminarAsync(int id)
        {
            using var respuesta = await _http.DeleteAsync($"api/estudiantes/{id}");
            if (respuesta.StatusCode == HttpStatusCode.NotFound)
            {
                return ResultadoEliminarEstudianteWeb.NoEncontrado;
            }
            if (respuesta.StatusCode == HttpStatusCode.BadRequest || respuesta.StatusCode == HttpStatusCode.Conflict)
            {
                return ResultadoEliminarEstudianteWeb.TieneInscripciones;
            }
            respuesta.EnsureSuccessStatusCode();
            return ResultadoEliminarEstudianteWeb.Eliminado;
        }
    }
}
