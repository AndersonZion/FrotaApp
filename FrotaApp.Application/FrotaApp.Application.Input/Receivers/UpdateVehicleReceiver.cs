using FrotaApp.Application.Input.Commands.VehicleContext;
using FrotaApp.Application.Input.Receivers.Interfaces;
using FrotaApp.Application.Input.Repositories;
using FrotaApp.Application.Output.DTOs;
using FrotaApp.Application.Output.Interfaces;
using FrotaApp.Application.Output.Mappers;
using FrotaApp.Application.Shared.Exceptions;
using FrotaApp.Application.Shared.Response;
using FrotaApp.Domain.Entities;
using FrotaApp.Domain.Enums;
using FrotaApp.Domain.Notifications;
using FrotaApp.Domain.Specs.VehicleBusiness;
using Microsoft.Extensions.Logging;

namespace FrotaApp.Application.Input.Receivers
{
    public class UpdateVehicleReceiver : IReceiver<UpdateVehicleCommand, ApiResponse<VehicleDetailedDTO>>
    {
        private readonly IWriteVehicleRepository _repository;
        private readonly IReadVehicleRepository _readRepository;
        private readonly VehicleBusinessOrchestrator _orchestrator;
        private readonly ILogger<UpdateVehicleReceiver> _logger;

        public UpdateVehicleReceiver(
            IWriteVehicleRepository repository,
            IReadVehicleRepository readRepository,
            VehicleBusinessOrchestrator orchestrator,
            ILogger<UpdateVehicleReceiver> logger)
        {
            _repository = repository;
            _readRepository = readRepository;
            _orchestrator = orchestrator;
            _logger = logger;
        }

        public ApiResponse<VehicleDetailedDTO> Action(UpdateVehicleCommand command)
        {
            _logger.LogInformation("🔄 Atualizando veículo ID: {VehicleId}", command.Id);

            try
            {
                // 1. Verificar se o veículo existe
                var existingVehicleDto = _readRepository.FindById(command.Id);
                if (existingVehicleDto == null)
                {
                    _logger.LogWarning("❌ Veículo não encontrado: ID {VehicleId}", command.Id);
                    return ApiResponse<VehicleDetailedDTO>.Error(
                        "Veículo não encontrado.",
                        new[] { new Notification("Id", $"Veículo com ID {command.Id} não encontrado") }
                    );
                }

                // 2. Converter DTO para Entity para obter o Mileage
                var existingVehicle = existingVehicleDto.ToEntity();

                // 3. Criar entidade com NOVOS dados (UPDATE COMPLETO)
                var vehicle = new VehicleEntity(
                    id: command.Id,
                    name: command.Name,
                    color: command.Color,
                    modelYear: command.ModelYear,
                     (EVehicleCategory)command.CategoryId,
                    price: command.Price,
                    type: command.Type,
                    mileage: existingVehicle.Mileage // Mantém a mileage existente
                );

                // 4. Validação BÁSICA
                if (!vehicle.ValidateBasicData())
                {
                    _logger.LogWarning("❌ Validação falhou: {ErrorCount} erros", vehicle.Notifications.Count());
                    return ApiResponse<VehicleDetailedDTO>.Error("Dados inválidos.", vehicle.Notifications);
                }

                // 5. Processar regras de negócio
                var businessResult = _orchestrator.Process(vehicle);

                if (!businessResult.Success)
                {
                    _logger.LogWarning("❌ Regras violadas: {Count} erros", businessResult.Errors.Count());
                    return ApiResponse<VehicleDetailedDTO>.Error("Regras não atendidas.", businessResult.Errors);
                }

                _logger.LogInformation("✅ {RulesCount} regras aplicadas, ajuste: {Adjustment:C}",
                    businessResult.AppliedRules.Count, businessResult.TotalAdjustment);

                // 6. Atualizar no banco
                _repository.UpdateVehicle(vehicle);
                _logger.LogInformation("💾 Veículo atualizado: ID {VehicleId}", command.Id);

                // 7. Buscar dados atualizados do banco
                var updatedVehicleDto = _readRepository.FindById(command.Id);

                // 8. Construir resposta DETALHADA
                VehicleDTO finalVehicleDto;

                if (updatedVehicleDto != null)
                {
                    // Usa o DTO do banco
                    finalVehicleDto = updatedVehicleDto;
                }
                else
                {
                    // Usa a entidade processada convertida para DTO
                    finalVehicleDto = vehicle.ToDto();
                    _logger.LogWarning("⚠️ Usando entidade processada (não encontrado no banco)");
                }

                // CORREÇÃO AQUI: Use finalVehicleDto em vez de entityForDto
                // No método Action, após obter businessResult:
                var detailedDto = new VehicleDetailedDTO
                {
                    Vehicle = finalVehicleDto,
                    DataRules = new BusinessRulesDataDTO
                    {
                        BusinessRulesApplied = businessResult.AppliedRules,
                        PriceAdjustment = businessResult.TotalAdjustment,
                        OriginalPrice = businessResult.OriginalState.Price,
                        FinalPrice = businessResult.Entity.Price,
                        ProcessedAt = DateTime.UtcNow,
                        HasBusinessRulesApplied = businessResult.AppliedRules.Any(),

                        // MESMA LÓGICA - OBTÉM DINAMICAMENTE
                        TotalRulesAvailable = _orchestrator.GetTotalBusinessRulesAvailable(),

                    }
                };

                return ApiResponse<VehicleDetailedDTO>.Ok(
                    "Veículo atualizado com sucesso após processamento de regras de negócio.",
                    detailedDto
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "💥 Erro ao atualizar veículo: ID {VehicleId}", command.Id);
                var errors = ExceptionHandler.Handle(ex, _logger);
                return ApiResponse<VehicleDetailedDTO>.Error("Erro ao processar atualização", errors);
            }
        }

     

       
    }

}