using EscuelaApi.Entidades;
using EscuelaApi.Infrastructura.Conexiones;
using Microsoft.EntityFrameworkCore;

namespace EscuelaApi.Servicios
{
    //paso 4 definir la service que implementa la interfaz
    public class ProfesorService : IProfesorService
    {
        private readonly EscuelaDbContext _db;
        public ProfesorService(EscuelaDbContext db)
        {
            _db = db;
        }
        public Task<List <Profesor>> ListarAsync()
        {
            return _db.Profesores
                .AsNoTracking()
                // define el orden en que queremos recibir los regitros de la bd
                .OrderBy(p => p.IdProfesor)
                // Ejecutar la consulta y traer los resultados como lista
                .ToListAsync();
        }
        public async Task<Profesor> CrearAsync(string nombre)
        {
            var profesor = new Profesor { Nombre = nombre.Trim() };
            _db.Profesores.Add(profesor); //preramos el registro.
            //Envia  a SQL los cambios pendientes insert update  o delete y EF core obtiene el id generado por la bd
            await _db.SaveChangesAsync();// lo guarda y obtiene el id generado
            return profesor;
        }
    }
}
