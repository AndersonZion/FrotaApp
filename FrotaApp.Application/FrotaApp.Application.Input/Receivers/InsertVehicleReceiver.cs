using FrotaApp.Application.Input.Commands.VehicleContext;
using FrotaApp.Application.Input.Receivers.Interfaces;
using FrotaApp.Application.Input.Repositories;
using FrotaApp.Application.Output.DTOs;
using FrotaApp.Application.Output.Mappers;
using FrotaApp.Application.Shared.Exceptions;
using FrotaApp.Application.Shared.Response;
using FrotaApp.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace FrotaApp.Application.Input.Receivers
{
    public class InsertVehicleReceiver : IReceiver<VehicleCommand, ApiResponse<VehicleDTO>>
    {
        private readonly IWriteVehicleRepository _repository;
        private readonly ILogger<InsertVehicleReceiver> _logger;

        public InsertVehicleReceiver(IWriteVehicleRepository repository, ILogger<InsertVehicleReceiver> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public ApiResponse<VehicleDTO> Action(VehicleCommand command)
        {
            var vehicle = new VehicleEntity(
                command.Name,
                command.Color,
                command.ModelYear,
                command.CategoryId,
                command.Price,
                command.Type
            );

            // ✅ OPÇÃO 1: ValidateAndApplyRules já valida E aplica regras
            //if (!vehicle.ValidateAndApplyRules()) 
            //{
            //    _logger.LogWarning("Validação falhou: {Errors}", vehicle.Notifications);
            //    return ApiResponse<VehicleDTO>.Error(
            //        "Falha ao inserir veículo. Verifique os campos.",
            //        vehicle.Notifications
            //    );
            //}


            // ✅ OPÇÃO 2: IsValid 
            if (!vehicle.IsValid())
            {
                _logger.LogWarning("Validação falhou: {Errors}", vehicle.Notifications);
                return ApiResponse<VehicleDTO>.Error(
                    "Falha ao inserir veículo. Verifique os campos.",
                    vehicle.Notifications
                );
            }


            try
            {
                // ✅ OPÇÃO 2: ApplyBusinessRules 
                vehicle.ApplyBusinessRules();
                vehicle.Id = _repository.InsertVehicle(vehicle);


                _logger.LogInformation("Veículo inserido com ID: {VehicleId}", vehicle.Id);

                // Retorna DTO atualizado
                var updatedDto = vehicle.ToDto();

                return ApiResponse<VehicleDTO>.Ok(
                    "Veículo inserido com sucesso.",
                    updatedDto
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao inserir veículo");

                // ✅ CHAMADA CORRIGIDA: Passa o logger existente
                var errors = ExceptionHandler.Handle(ex, _logger);
                return ApiResponse<VehicleDTO>.Error("Erro ao processar", errors);
            }
        }
    }
}