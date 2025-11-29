using FrotaApp.Application.Input.Commands.VehicleContext;
using FrotaApp.Application.Input.Receivers.Interfaces;
using FrotaApp.Application.Input.Repositories;
using FrotaApp.Application.Output.Interfaces;
using FrotaApp.Application.Output.Mappers;
using FrotaApp.Application.Shared.Exceptions;
using FrotaApp.Application.Shared.Response;
using Microsoft.Extensions.Logging;

namespace FrotaApp.Application.Input.Receivers
{
    public class DeleteVehicleReceiver : IReceiver<DeleteVehicleCommand, ApiResponse<object>>
    {
        private readonly IWriteVehicleRepository _repository;
        private readonly IReadVehicleRepository _readRepository;
        private readonly ILogger<DeleteVehicleReceiver> _logger;

        public DeleteVehicleReceiver(
            IWriteVehicleRepository repository,
            IReadVehicleRepository readRepository,
            ILogger<DeleteVehicleReceiver> logger)
        {
            _repository = repository;
            _readRepository = readRepository;
            _logger = logger;
        }

        public ApiResponse<object> Action(DeleteVehicleCommand command)
        {
            var vehicle = _readRepository.FindById(command.Id);

            if (vehicle == null)
                return ApiResponse<object>.Error(
                    "Falha ao deletar o veículo.",
                    "Veículo não encontrado"
                );


            try
            {
                _repository.DeleteVehicle(vehicle.ToEntity());

                _logger.LogInformation("Veículo deletado com sucesso. ID: {Id}", command.Id);

                return ApiResponse<object>.Ok(
                    "Veículo deletado com sucesso.",
                    new { id = command.Id }
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao deletar veículo.");
                var errors = ExceptionHandler.Handle(ex, _logger);

                return ApiResponse<object>.Error("Erro ao deletar veículo.", errors);
            }
        }
    }



}