using FrotaApp.Application.Input.Commands.VehicleContext;
using FrotaApp.Application.Input.Receivers.Interfaces;
using FrotaApp.Application.Input.Repositories;
using FrotaApp.Application.Output.DTOs;
using FrotaApp.Application.Output.Mappers;
using FrotaApp.Application.Shared.Exceptions;
using FrotaApp.Application.Shared.Response;
using FrotaApp.Domain.Entities;
using FrotaApp.Domain.Enums;
using FrotaApp.Domain.Specs.VehicleBusiness;
using Microsoft.Extensions.Logging;

namespace FrotaApp.Application.Input.Receivers;

public class InsertVehicleReceiver : IReceiver<VehicleCommand, ApiResponse<VehicleDetailedDTO>>
{
    private readonly IWriteVehicleRepository _repository;
    private readonly VehicleBusinessOrchestrator _orchestrator;
    private readonly ILogger<InsertVehicleReceiver> _logger;

    public InsertVehicleReceiver(
        IWriteVehicleRepository repository,
        VehicleBusinessOrchestrator orchestrator,
        ILogger<InsertVehicleReceiver> logger)
    {
        _repository = repository;
        _orchestrator = orchestrator;
        _logger = logger;
    }

    public ApiResponse<VehicleDetailedDTO> Action(VehicleCommand command)
    {
        _logger.LogInformation("📝 Inserindo novo veículo: {VehicleName}", command.Name);

        // 1. Criar entidade
        var vehicle = new VehicleEntity(
            command.Name,
            command.Color,
            command.ModelYear,
            (EVehicleCategory) command.CategoryId,
            command.Price,
            command.Type
        );

        // 2. Validação BÁSICA (dados obrigatórios)
        if (!vehicle.ValidateBasicData())
        {
            _logger.LogWarning(
                "❌ Validação básica falhou: {ErrorCount} erros",
                vehicle.Notifications.Count());

            return ApiResponse<VehicleDetailedDTO>.Error(
                "Dados do veículo inválidos.",
                vehicle.Notifications
            );
        }

        try
        {
            // 3. Processamento COMPLETO de regras de negócio
            var businessResult = _orchestrator.Process(vehicle);

            if (!businessResult.Success)
            {
                _logger.LogWarning(
                    "❌ Regras de negócio violadas: {ViolationsCount} violações",
                    businessResult.Errors.Count());

                return ApiResponse<VehicleDetailedDTO>.Error(
                    "Regras de negócio não atendidas.",
                    businessResult.Errors
                );
            }

            _logger.LogInformation(
                "✅ Processamento OK: {RulesCount} regras aplicadas, ajuste: {Adjustment:C}",
                businessResult.AppliedRules.Count, businessResult.TotalAdjustment);

            // 4. Persistir no banco
            vehicle.Id = _repository.InsertVehicle(vehicle);

            _logger.LogInformation(
                "💾 Veículo persistido com ID: {VehicleId}", vehicle.Id);

         
            // 5. Construir resposta DETALHADA com separação
            var detailedDto = new VehicleDetailedDTO
            {
                Vehicle = vehicle.ToDto(),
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
                "Veículo inserido com sucesso após processamento de regras de negócio.",
                detailedDto
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "💥 Erro ao inserir veículo: {VehicleName}", command.Name);

            var errors = ExceptionHandler.Handle(ex, _logger);
            return ApiResponse<VehicleDetailedDTO>.Error("Erro ao processar veículo", errors);
        }
    }
}