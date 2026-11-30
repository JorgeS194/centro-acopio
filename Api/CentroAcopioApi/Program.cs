
using CentroAcopioApi.Data;
using CentroAcopioApi.Exceptions;
using CentroAcopioApi.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// REGISTRO DE SERVICIOS

builder.Services.AddControllers(opciones => opciones.Filters.Add<FiltroExcepciones>());
builder.Services.AddOpenApi();

// Respuestas de error con formato estándar (ProblemDetails).
builder.Services.AddProblemDetails();

// El DbContext generado, con la cadena de conexión de appsettings.Development.json.
builder.Services.AddDbContext<CentroAcopioDbContext>(opciones =>
    opciones.UseSqlServer(builder.Configuration.GetConnectionString("CentroAcopioDb")));

// --- Servicios de Jorge: Productos, Donaciones, Stock ---
builder.Services.AddScoped<IStockService, StockService>();
builder.Services.AddScoped<IDonacionService, DonacionService>();
builder.Services.AddScoped<IProductoService, ProductoService>();

// --- Servicios de Moisés: Donantes, Beneficiarios, Entregas ---
builder.Services.AddScoped<IDonanteService, DonanteService>();
builder.Services.AddScoped<IBeneficiarioService, BeneficiarioService>();
builder.Services.AddScoped<IEntregaService, EntregaService>();

// --- Servicios de Moisés: Inventario, Reportes ---
builder.Services.AddScoped<IInventarioService, InventarioService>();
builder.Services.AddScoped<IReporteService, ReporteService>();

var app = builder.Build();

// PIPELINE HTTP

// Captura cualquier excepción no controlada y responde 500 sin exponer detalles internos.
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
        options.SwaggerEndpoint("/openapi/v1.json", "API Centro de Acopio v1"));
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
