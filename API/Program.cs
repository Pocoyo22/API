using System.Text.Json.Serialization;
using JobsApi.Data;
using JobsApi.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Inyección de dependencias: ASP.NET Core crea estos objetos
// y se los entrega a los constructores que los piden
builder.Services.AddSingleton<Database>();
builder.Services.AddScoped<JobRepository>();

builder.Services.AddControllers()
    .AddJsonOptions(options =>
        // React envía el id como texto ("1") en el PUT; esto permite leerlo como número
        options.JsonSerializerOptions.NumberHandling = JsonNumberHandling.AllowReadingFromString);

// PENDIENTE: CORS, solo si el frontend llama a la API sin el proxy de Vite
// PENDIENTE: documentación interactiva (OpenAPI / Swagger)
// PENDIENTE: manejo global de errores (hoy un error de base de datos responde 500)

var app = builder.Build();

app.MapControllers();

app.Run();
