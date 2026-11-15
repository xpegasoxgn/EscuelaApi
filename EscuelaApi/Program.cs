using EscuelaApi.Infraestructura.Conexiones;
using EscuelaApi.Servicios;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Leer la cadena de conexion desde appsettings.json
var cadenaConexion = builder.Configuration.GetConnectionString("EscuelaBD");

// Registra el contexto para que los controladores puedan recibirlo
builder.Services.AddDbContext<EscuelaDbContext>(options =>
{
    options.UseSqlServer(cadenaConexion);
});

// Registrar servicios de logica de negocio
builder.Services.AddScoped<IEstudianteService, EstudianteService>();
builder.Services.AddScoped<IProfesorService, ProfesorService>();
builder.Services.AddScoped<IInscripcionService, InscripcionService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
