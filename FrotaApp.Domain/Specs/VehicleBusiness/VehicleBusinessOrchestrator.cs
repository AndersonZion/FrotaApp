using FrotaApp.Domain.Entities;
using FrotaApp.Domain.Notifications;
using FrotaApp.Domain.Specs.VehicleBusiness.Snapshot;
using Microsoft.Extensions.Logging;

namespace FrotaApp.Domain.Specs.VehicleBusiness
{
    /// <summary>
    /// ORQUESTRADOR COMPLETO do fluxo de negócio de veículos
    /// Coordena validação e aplicação de regras
    /// </summary>
    public class VehicleBusinessOrchestrator
    {
        private readonly VehicleBusinessSpecs _validator;
        private readonly VehicleBusinessRulesApplier _rulesApplier;
        private readonly ILogger<VehicleBusinessOrchestrator> _logger;

        public VehicleBusinessOrchestrator(
            VehicleBusinessSpecs validator,
            VehicleBusinessRulesApplier rulesApplier,
            ILogger<VehicleBusinessOrchestrator> logger = null)
        {
            _validator = validator ?? throw new ArgumentNullException(nameof(validator));
            _rulesApplier = rulesApplier ?? throw new ArgumentNullException(nameof(rulesApplier));
            _logger = logger;
        }

        /// <summary>
        /// Processamento COMPLETO do veículo
        /// 1. Valida regras de negócio
        /// 2. Aplica regras modificadoras
        /// </summary>
        public BusinessResult Process(VehicleEntity vehicle)
        {
            _logger?.LogInformation("🚀 Iniciando processamento do veículo: {VehicleName}", vehicle.Name);

            // 1. CAPTURAR ESTADO ORIGINAL
            var originalState = new VehicleSnapshot(vehicle);
            _logger?.LogDebug("Estado original capturado: {Snapshot}", originalState);

            // 2. VALIDAR regras de negócio
            var validationResult = _validator.Validate(vehicle);

            if (!validationResult.IsValid)
            {
                _logger?.LogWarning(
                    "❌ Validação falhou: {ViolationsCount} violações",
                    validationResult.Violations.Count);

                return BusinessResult.FailureResult(
                    vehicle,
                    validationResult.Violations.Select(v =>
                        new Notification(v.Property, v.Message))
                );
            }

            _logger?.LogInformation("✅ Validação passou sem violações");

            // 3. APLICAR regras de negócio (modificam estado)
            var appliedRules = _rulesApplier.ApplyBusinessRulesWithTracking(vehicle);

            _logger?.LogInformation(
                "🔧 {RulesCount} regras aplicadas, preço ajustado: {Original:C} → {Final:C}",
                appliedRules.Count, originalState.Price, vehicle.Price);

            // 4. RETORNAR resultado detalhado
            return BusinessResult.SuccessResult(vehicle,
                appliedRules.Select(r => r.ToString()).ToList(),
                originalState);
        }

        /// <summary>
        /// Apenas VALIDA (sem aplicar regras)
        /// </summary>
        public ValidationResult ValidateOnly(VehicleEntity vehicle)
        {
            _logger?.LogDebug("Validando veículo {VehicleId} (apenas validação)", vehicle.Id);
            return _validator.Validate(vehicle);
        }

        /// <summary>
        /// Obtém o total de regras de negócio configuradas (APLICAÇÃO)
        /// </summary>
        public int GetTotalBusinessRulesAvailable()
        {
            return _rulesApplier.GetTotalRulesAvailable();
        }

        /// <summary>
        /// Obtém o total de specs de validação configuradas (VALIDAÇÃO)
        /// </summary>
        public int GetTotalValidationSpecsAvailable()
        {
            return _validator.GetTotalSpecsAvailable();
        }

        /// <summary>
        /// Obtém estatísticas completas sobre regras
        /// </summary>
        public BusinessRulesStatistics GetRulesStatistics()
        {
            return new BusinessRulesStatistics
            {
                TotalBusinessRules = GetTotalBusinessRulesAvailable(),
                TotalValidationSpecs = GetTotalValidationSpecsAvailable(),
                TotalRules = GetTotalBusinessRulesAvailable() + GetTotalValidationSpecsAvailable(),
                LastUpdated = DateTime.UtcNow
            };
        }

        /// <summary>
        /// Obtém informações sobre as regras que seriam aplicadas
        /// </summary>
        public IEnumerable<RuleInfo> GetApplicableRulesInfo(VehicleEntity vehicle)
        {
            return _rulesApplier.GetRulesThatApply(vehicle);
        }

        /// <summary>
        /// Obtém todas as specs de validação configuradas
        /// </summary>
        public IEnumerable<ConfiguredSpec> GetValidationSpecs()
        {
            return _validator.GetConfiguredSpecs();
        }

        /// <summary>
        /// Processamento em lote (para múltiplos veículos)
        /// </summary>
        public List<BatchResult> ProcessBatch(IEnumerable<VehicleEntity> vehicles)
        {
            var results = new List<BatchResult>();

            _logger?.LogInformation("📦 Processando lote de {Count} veículos", vehicles.Count());

            foreach (var vehicle in vehicles)
            {
                var result = Process(vehicle);
                results.Add(new BatchResult(vehicle.Id, vehicle.Name, result));
            }

            var successCount = results.Count(r => r.Result.Success);
            _logger?.LogInformation(
                "✅ Lote processado: {Success}/{Total} sucessos",
                successCount, results.Count);

            return results;
        }
    }

    /// <summary>
    /// Resultado de processamento em lote
    /// </summary>
    public record BatchResult(int VehicleId, string VehicleName, BusinessResult Result);

    /// <summary>
    /// Estatísticas das regras de negócio
    /// </summary>
    public record BusinessRulesStatistics
    {
        public int TotalBusinessRules { get; init; }
        public int TotalValidationSpecs { get; init; }
        public int TotalRules { get; init; }
        public DateTime LastUpdated { get; init; }
    }
}