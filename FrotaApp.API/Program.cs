using FrotaApp.API.Endpoints;
using FrotaApp.API.Extensions; // Adicione este using
using FrotaApp.Application.Input.Receivers;
using FrotaApp.Application.Input.Repositories;
using FrotaApp.Application.Output.Interfaces;
using FrotaApp.Application.Output.Receivers;
using FrotaApp.Domain.Specs.VehicleBusiness;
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
// 1. Repositórios
builder.Services.AddTransient<IWriteVehicleRepository, WriteVehicleRepository>();
builder.Services.AddTransient<IReadVehicleRepository, ReadVehicleRepository>();

// 2. Camada de Business (ORQUESTRADOR + DEPENDÊNCIAS) - NOVO
builder.Services.AddVehicleBusinessLayer();

// 3. Receivers de entrada (já registrados no AddVehicleBusinessLayer, mas podemos manter)
// builder.Services.AddTransient<InsertVehicleReceiver>();
// builder.Services.AddTransient<UpdateVehicleReceiver>();
// builder.Services.AddTransient<DeleteVehicleReceiver>();

// 4. Receivers de saída (consultas)
builder.Services.AddTransient<GetVehiclesPagedReceiver>();

var app = builder.Build();

// ======================================================
// REGISTRA TODOS OS ENDPOINTS DE VEÍCULO
// ======================================================
app.MapVehicleEndpoints();

app.Run();




//    using FrotaApp.API.Endpoints;
//using FrotaApp.Application.Input.Receivers;
//using FrotaApp.Application.Input.Repositories;
//using FrotaApp.Application.Output.Receivers;
//using FrotaApp.Domain.Specs.VehicleBusiness; // Adicione este using
//using FrotaApp.Infrastructure.Input.Repositories;
//using FrotaApp.Infrastructure.Output.Repositories;

//var builder = WebApplication.CreateBuilder(args);

//// ======================================================
//// CONFIGURAÇÃO DE LOGS
//// ======================================================
//builder.Logging.ClearProviders();
//builder.Logging.AddConsole();
//builder.Logging.AddDebug();

//// ======================================================
//// DEPENDÊNCIAS (Injeção de Serviços)
//// ======================================================
//// 1. Repositórios
//builder.Services.AddTransient<IWriteVehicleRepository, WriteVehicleRepository>();
//builder.Services.AddTransient<IReadVehicleRepository, ReadVehicleRepository>();

//// 2. Camada de Business - ORQUESTRADOR E DEPENDÊNCIAS
//// VehicleBusinessSpecs (validação)
//builder.Services.AddSingleton<VehicleBusinessSpecs>(provider =>
//{
//    return VehicleBusinessSpecs.CreateDefault();
//});

//// VehicleBusinessRulesApplier (aplicação de regras)
//builder.Services.AddSingleton<VehicleBusinessRulesApplier>();

//// VehicleBusinessOrchestrator (orquestração completa)
//builder.Services.AddSingleton<VehicleBusinessOrchestrator>();

//// 3. Receivers de entrada
//builder.Services.AddTransient<InsertVehicleReceiver>();
//builder.Services.AddTransient<UpdateVehicleReceiver>();
//builder.Services.AddTransient<DeleteVehicleReceiver>();

//// 4. Receivers de saída (consultas)
//builder.Services.AddTransient<GetVehiclesPagedReceiver>();

//var app = builder.Build();

//// ======================================================
//// REGISTRA TODOS OS ENDPOINTS DE VEÍCULO
//// ======================================================
//app.MapVehicleEndpoints();

//app.Run();