using FrotaApp.Domain.Entities;
using FrotaApp.Domain.Specs.Interfaces;
using FrotaApp.Domain.Specs.VehicleRulesApplications;
using Microsoft.Extensions.Logging;

namespace FrotaApp.Domain.Specs.VehicleBusiness
{
    /// <summary>
    /// ORQUESTRADOR de Specs de APLICAÇÃO
    /// Responsável por executar todas as specs que MODIFICAM estado
    /// NÃO valida - apenas aplica regras de negócio
    /// </summary>
    public class VehicleBusinessRulesApplier
    {
        private readonly List<IBusinessRuleSpec<VehicleEntity>> _ruleSpecs;
        private readonly Dictionary<Type, RulePriority> _rulePriorities;
        private readonly ILogger<VehicleBusinessRulesApplier> _logger;

        public VehicleBusinessRulesApplier(ILogger<VehicleBusinessRulesApplier> logger = null)
        {
            _logger = logger;

            // Configura TODAS as specs de aplicação
            _ruleSpecs = new List<IBusinessRuleSpec<VehicleEntity>>
            {
                new PriceAdjustmentSpec(),            // Taxa de 6% para não isentos
                new SpecialDiscountSpec(),           // Desconto de 10% para elétricos
                new LuxuryVehicleTaxSpec(),         // Taxa de 15% para veículos de luxo
                new MileageBasedDepreciationSpec(), // Depreciação baseada em Mileage
            };

            // Definir prioridades (ordem de execução CRÍTICA)
            _rulePriorities = new Dictionary<Type, RulePriority>
            {
                { typeof(PriceAdjustmentSpec), new RulePriority(1, "Ajuste base") },
                { typeof(SpecialDiscountSpec), new RulePriority(2, "Descontos") },
                { typeof(LuxuryVehicleTaxSpec), new RulePriority(3, "Taxas") },
                { typeof(MileageBasedDepreciationSpec), new RulePriority(4, "Depreciação") }
            };

            ValidateConfiguration();

            _logger?.LogInformation("✅ VehicleBusinessRulesApplier configurado com {Count} regras", _ruleSpecs.Count);
        }

        /// <summary>
        /// APLICA regras de negócio com TRACKING completo
        /// </summary>
        public List<RuleApplicationResult> ApplyBusinessRulesWithTracking(VehicleEntity vehicle)
        {
            var results = new List<RuleApplicationResult>();
            var originalPrice = vehicle.Price;

            _logger?.LogDebug("Iniciando aplicação de regras para veículo {VehicleId}", vehicle.Id);

            // Ordenar por prioridade
            var orderedSpecs = _ruleSpecs
                .OrderBy(s => _rulePriorities[s.GetType()].Order)
                .ToList();

            foreach (var spec in orderedSpecs)
            {
                if (spec.IsSatisfiedBy(vehicle))
                {
                    var beforePrice = vehicle.Price;
                    spec.ApplyRule(vehicle);
                    var afterPrice = vehicle.Price;
                    var adjustment = afterPrice - beforePrice;

                    var result = new RuleApplicationResult(
                        spec.GetType().Name,
                        _rulePriorities[spec.GetType()].Description,
                        beforePrice,
                        afterPrice,
                        adjustment,
                        DateTime.UtcNow
                    );

                    results.Add(result);

                    _logger?.LogDebug(
                        "Regra {RuleName} aplicada: {Before:C} → {After:C} (Δ: {Adjustment:C})",
                        spec.GetType().Name, beforePrice, afterPrice, adjustment);
                }
            }

            _logger?.LogInformation(
                "✅ Aplicação concluída: {Count} regras aplicadas, preço final: {FinalPrice:C} (Δ: {TotalAdjustment:C})",
                results.Count, vehicle.Price, vehicle.Price - originalPrice);

            return results;
        }

        /// <summary>
        /// Versão simplificada (backward compatibility)
        /// </summary>
        public void ApplyBusinessRules(VehicleEntity vehicle)
        {
            ApplyBusinessRulesWithTracking(vehicle);
        }

        /// <summary>
        /// Retorna o total de regras de negócio configuradas
        /// </summary>
        public int GetTotalRulesAvailable() => _ruleSpecs.Count;

        /// <summary>
        /// Retorna informações sobre todas as regras configuradas
        /// </summary>
        public IEnumerable<RuleInfo> GetAllRulesInfo()
        {
            return _ruleSpecs.Select(spec => new RuleInfo(
                spec.GetType().Name,
                _rulePriorities[spec.GetType()].Description,
                _rulePriorities[spec.GetType()].Order
            ));
        }

        /// <summary>
        /// Retorna as regras que seriam aplicadas ao veículo
        /// </summary>
        public IEnumerable<RuleInfo> GetRulesThatApply(VehicleEntity vehicle)
        {
            return _ruleSpecs
                .Where(spec => spec.IsSatisfiedBy(vehicle))
                .Select(spec => new RuleInfo(
                    spec.GetType().Name,
                    _rulePriorities[spec.GetType()].Description,
                    _rulePriorities[spec.GetType()].Order
                ));
        }

        /// <summary>
        /// Aplica regras seletivamente por tipo
        /// </summary>
        public List<RuleApplicationResult> ApplySelectedRules(
            VehicleEntity vehicle,
            params Type[] ruleTypes)
        {
            var results = new List<RuleApplicationResult>();

            foreach (var spec in _ruleSpecs)
            {
                if (ruleTypes.Contains(spec.GetType()) && spec.IsSatisfiedBy(vehicle))
                {
                    var beforePrice = vehicle.Price;
                    spec.ApplyRule(vehicle);
                    var afterPrice = vehicle.Price;

                    results.Add(new RuleApplicationResult(
                        spec.GetType().Name,
                        _rulePriorities[spec.GetType()].Description,
                        beforePrice,
                        afterPrice,
                        afterPrice - beforePrice,
                        DateTime.UtcNow
                    ));
                }
            }

            return results;
        }

        /// <summary>
        /// Retorna estatísticas das regras
        /// </summary>
        public RulesStatistics GetStatistics()
        {
            return new RulesStatistics
            {
                TotalRules = _ruleSpecs.Count,
                Rules = GetAllRulesInfo().ToList(),
                ConfiguredAt = DateTime.UtcNow
            };
        }

        private void ValidateConfiguration()
        {
            // Verifica se todas as specs têm prioridade definida
            var specsWithoutPriority = _ruleSpecs
                .Where(spec => !_rulePriorities.ContainsKey(spec.GetType()))
                .ToList();

            if (specsWithoutPriority.Any())
            {
                var specNames = string.Join(", ", specsWithoutPriority.Select(s => s.GetType().Name));
                throw new InvalidOperationException(
                    $"Configuração inválida: {specsWithoutPriority.Count} specs sem prioridade: {specNames}");
            }

            // Verifica prioridades duplicadas
            var duplicatePriorities = _rulePriorities.Values
                .GroupBy(p => p.Order)
                .Where(g => g.Count() > 1)
                .ToList();

            if (duplicatePriorities.Any())
            {
                throw new InvalidOperationException(
                    $"Prioridades duplicadas: {string.Join(", ", duplicatePriorities.Select(g => g.Key))}");
            }

            _logger?.LogDebug("Configuração de regras validada com sucesso");
        }
    }

    /// <summary>
    /// Registro para prioridade de regras
    /// </summary>
    public record RulePriority(int Order, string Description);

    /// <summary>
    /// Resultado detalhado da aplicação de uma regra
    /// </summary>
    public record RuleApplicationResult(
        string RuleName,
        string Description,
        decimal BeforePrice,
        decimal AfterPrice,
        decimal Adjustment,
        DateTime AppliedAt
    )
    {
        public override string ToString()
            => $"{RuleName}: {BeforePrice:C} → {AfterPrice:C} (Δ: {Adjustment:C})";
    }

    /// <summary>
    /// Informações sobre uma regra
    /// </summary>
    public record RuleInfo(string Name, string Description, int Priority);

    /// <summary>
    /// Estatísticas das regras
    /// </summary>
    public record RulesStatistics
    {
        public int TotalRules { get; init; }
        public List<RuleInfo> Rules { get; init; } = new();
        public DateTime ConfiguredAt { get; init; }
    }
}