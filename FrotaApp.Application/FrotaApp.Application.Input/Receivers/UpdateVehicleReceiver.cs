using FrotaApp.Application.Input.Commands.VehicleContext;
using FrotaApp.Application.Input.Receivers.Interfaces;
using FrotaApp.Application.Input.Repositories;
using FrotaApp.Application.Output.DTOs;
using FrotaApp.Application.Output.Interfaces;
using FrotaApp.Application.Output.Mappers;
using FrotaApp.Application.Shared.Exceptions;
using FrotaApp.Application.Shared.Response;
using FrotaApp.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace FrotaApp.Application.Input.Receivers
{
    public class UpdateVehicleReceiver : IReceiver<UpdateVehicleCommand, ApiResponse<VehicleDTO>>
    {
        private readonly IWriteVehicleRepository _repository;
        private readonly IReadVehicleRepository _readRepository;
        private readonly ILogger<UpdateVehicleReceiver> _logger;

        public UpdateVehicleReceiver(
            IWriteVehicleRepository repository,
            IReadVehicleRepository readRepository,
            ILogger<UpdateVehicleReceiver> logger)
        {
            _repository = repository;
            _readRepository = readRepository;
            _logger = logger;
        }

        public ApiResponse<VehicleDTO> Action(UpdateVehicleCommand command)
        {
            // Deve existir
            var existing = _readRepository.FindById(command.Id);
            if (existing == null)
            {
                _logger.LogWarning("Veículo não encontrado para update. ID: {Id}", command.Id);
                return ApiResponse<VehicleDTO>.Error(
                    "Falha ao atualizar veículo.",
                    "Veículo não encontrado"
                );
            }

            // Cria entidade atualizada
            var vehicle = new VehicleEntity(
                command.Id,
                command.Name,
                command.Color,
                command.ModelYear,
                command.CategoryId,
                command.Price,
                command.Type
            );


            if (!vehicle.IsValid())
            {
                _logger.LogWarning("Validação falhou no update: {Errors}", vehicle.Notifications);
                return ApiResponse<VehicleDTO>.Error(
                    "Falha ao atualizar veículo. Verifique os campos.",
                    vehicle.Notifications
                );
            }

            try
            {
                // Aplica regras de negócio se houver
                vehicle.ApplyBusinessRules();

                _repository.UpdateVehicle(vehicle);

                _logger.LogInformation("Veículo atualizado com sucesso. ID: {VehicleId}", command.Id);

                // Retorna DTO atualizado
                var updatedDto = vehicle.ToDto();

                return ApiResponse<VehicleDTO>.Ok(
                    "Veículo atualizado com sucesso.",
                    updatedDto
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao atualizar veículo");
                var errors = ExceptionHandler.Handle(ex, _logger);

                return ApiResponse<VehicleDTO>.Error("Erro ao processar a atualização.", errors);
            }
        }
    }
}
