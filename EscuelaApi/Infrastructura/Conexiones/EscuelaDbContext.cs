using EscuelaApi.Entidades;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;


namespace EscuelaApi.Infrastructura.Conexiones
{
    // db context es la clase base de entity frameworck core.
    // escueladbcontext define que tablas vamos a manejar desde c#
    public class EscuelaDbContext: DbContext
    {

        //asp.net nos entrega las opciones que registramos en program.cs
        // base:option pasa esa configuracion al dbcontext en EF core
        public EscuelaDbContext(DbContextOptions<EscuelaDbContext> options) : base(options)
        {
        }

        //para consultar estudaintes por ejemplo : _db.Estudiantes.TolistAsync();
        // declara la propiedad no ejecuta ninguna consulta.

        public DbSet<Estudiantes> Estudiantes => Set<Estudiantes>();

        //aqui configuramos como se relaciona la clase c# con la tabla sql
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Estudiantes>().ToTable("Estudiante", "dbo");
            modelBuilder.Entity<Estudiantes>().HasKey(e=> e.IdEstudiante);

            modelBuilder.Entity<Curso>().ToTable("Curso", "dbo");
            modelBuilder.Entity<Curso>().HasKey(e => e.IdCurso);

            modelBuilder.Entity<Inscripcion>().ToTable("Inscripcion", "dbo");
            modelBuilder.Entity<Inscripcion>().HasKey(e => e.IdInscripcion);

            //paso 3 mapear la entidad en la tabla bd
            //indicamos a que tabla corresponde la entidad y que prouedad indentifica cada fila de la tabla. Esto es necesario para que EF core pueda generar las consultas sql correctas.
            modelBuilder.Entity<Profesor>().ToTable("Profesor", "dbo");
            modelBuilder.Entity<Profesor>().HasKey(e => e.IdProfesor);


        }

        public DbSet<Curso> Cursos => Set<Curso>();
        public DbSet<Inscripcion> Inscripciones => Set<Inscripcion>();

        // paso 2  definimo el array de profesores
        //es el punto de partida para consultar o guardar profesores desde C#. No es una lita que ya esta cargada 
        public DbSet<Profesor> Profesores => Set<Profesor>();

    }
}
