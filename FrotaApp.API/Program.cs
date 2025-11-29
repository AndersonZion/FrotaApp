using FrotaApp.API.Endpoints;
using FrotaApp.Application.Input.Receivers;
using FrotaApp.Application.Input.Repositories;
using FrotaApp.Application.Output.Interfaces;
using FrotaApp.Application.Output.Receivers;
using FrotaApp.Infrastructure.Input.Repositories;
using FrotaApp.Infrastructure.Output.Repositories;

var builder = WebApplication.CreateBuilder(args);

// ======================================================
// CONFIGURAÇÃO DE LOGS
// ======================================================
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

// ======================================================
// DEPENDÊNCIAS (Injeção de Serviços)
// ======================================================
builder.Services.AddTransient<IWriteVehicleRepository, WriteVehicleRepository>();
builder.Services.AddTransient<IReadVehicleRepository, ReadVehicleRepository>();

// Receivers de entrada (comandos)
builder.Services.AddTransient<InsertVehicleReceiver>();
builder.Services.AddTransient<DeleteVehicleReceiver>();
builder.Services.AddTransient<UpdateVehicleReceiver>();

// Receivers de saída (consultas)
builder.Services.AddTransient<GetVehiclesPagedReceiver>(); // ✅ Consulta paginada via Command

var app = builder.Build();

// ======================================================
// REGISTRA TODOS OS ENDPOINTS DE VEÍCULO
// ======================================================
app.MapVehicleEndpoints();

app.Run();

