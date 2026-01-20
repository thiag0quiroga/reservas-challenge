using Reservas.Application.Reservas.Buscar;
using Reservas.Application.Reservas.Crear;
using Reservas.Application.Reservas.Detalle;
using Reservas.Domain.Repositories;
using Reservas.Domain.Services;
using Reservas.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// Application
builder.Services.AddScoped<CrearReservaHandler>();
builder.Services.AddScoped<BuscarReservasHandler>();
builder.Services.AddScoped<ObtenerReservaDetalleHandler>();


// Infrastructure 
builder.Services.AddScoped<IReservaRepository, ReservaRepositoryInMemory>();
builder.Services.AddScoped<IDisponibilidadMesasService, DisponibilidadMesasServiceFake>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();
app.Run();
