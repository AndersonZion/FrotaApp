using FrotaApp.Application.Input.Receivers;
using FrotaApp.Domain.Specs.VehicleBusiness;
using Microsoft.Extensions.DependencyInjection;

namespace FrotaApp.API.Extensions
{
    public static class VehicleBusinessExtensions
    {
        public static IServiceCollection AddVehicleBusinessLayer(this IServiceCollection services)
        {
            // 1. Configurar VehicleBusinessSpecs (validação)
            services.AddSingleton<VehicleBusinessSpecs>(provider =>
            {
                return VehicleBusinessSpecs.CreateDefault();
            });

            // 2. Configurar VehicleBusinessRulesApplier (aplicação de regras)
            services.AddSingleton<VehicleBusinessRulesApplier>();

            // 3. Configurar VehicleBusinessOrchestrator (orquestração completa)
            services.AddSingleton<VehicleBusinessOrchestrator>();

            // 4. Configurar os Receivers com as dependências corretas
            services.AddTransient<InsertVehicleReceiver>();
            services.AddTransient<UpdateVehicleReceiver>();
            services.AddTransient<DeleteVehicleReceiver>();

            return services;
        }
    }
}