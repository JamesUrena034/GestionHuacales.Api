using GestionesHuacales.DAL;
using GestionesHuacales.Service;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Configurar cadena de conexión
var connectionString = "Data Source=Data/Huacales.db";

// Registrar el DbContext
var ConStr = builder.Configuration.GetConnectionString("SqlConnection");
builder.Services.AddDbContext<Contexto>(options => options.UseSqlite(connectionString));
builder.Services.AddScoped<EntradasHuacalesService>();
builder.Services.AddScoped<TiposHuacalesService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Gestion Huacales API v1");
    c.RoutePrefix = "swagger";
});

app.MapOpenApi();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
