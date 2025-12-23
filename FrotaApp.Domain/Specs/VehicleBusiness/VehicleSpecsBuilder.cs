using FrotaApp.Domain.Entities;
using FrotaApp.Domain.Specs.Interfaces;
using FrotaApp.Domain.Specs.VehicleRulesValidations;
using Microsoft.Extensions.Logging;

namespace FrotaApp.Domain.Specs.VehicleBusiness
{
    /// <summary>
    /// Builder para configuração flexível de VehicleBusinessSpecs
    /// </summary>
    public class VehicleSpecsBuilder
    {
        private readonly List<SpecConfiguration> _configurations;
        private readonly ILogger<VehicleBusinessSpecs> _logger;

        public VehicleSpecsBuilder(ILogger<VehicleBusinessSpecs> logger = null)
        {
            _configurations = new List<SpecConfiguration>();
            _logger = logger;
        }

        /// <summary>
        /// Adiciona uma spec com mensagem personalizada
        /// </summary>
        public VehicleSpecsBuilder AddSpec<T>(string property, string message)
            where T : ISpec<VehicleEntity>, new()
        {
            var spec = new T();
            _configurations.Add(new SpecConfiguration(spec, property, message));

            _logger?.LogDebug("Spec adicionada ao builder: {Type}", typeof(T).Name);
            return this;
        }

        /// <summary>
        /// Adiciona uma spec customizada
        /// </summary>
        public VehicleSpecsBuilder AddSpec(ISpec<VehicleEntity> spec, string property, string message)
        {
            if (spec == null)
                throw new ArgumentNullException(nameof(spec));

            _configurations.Add(new SpecConfiguration(spec, property, message));

            _logger?.LogDebug("Spec customizada adicionada ao builder: {Type}", spec.GetType().Name);
            return this;
        }

        /// <summary>
        /// Constrói a instância final de VehicleBusinessSpecs
        /// </summary>
        public VehicleBusinessSpecs Build()
        {
            if (!_configurations.Any())
            {
                throw new InvalidOperationException(
                    "Nenhuma spec configurada. Use CreateDefault() ou adicione specs.");
            }

            // Cria instância usando construtor INTERNAL
            var specs = new VehicleBusinessSpecs(_logger);

            // Adiciona todas as specs configuradas
            foreach (var config in _configurations)
            {
                specs.AddSpec(config.Spec, config.Property, config.Message);
            }

            // Valida a configuração interna
            specs.ValidateConfiguration();

            _logger?.LogInformation(
                "✅ VehicleBusinessSpecs construído com {Count} specs",
                _configurations.Count);

            return specs;
        }

        /// <summary>
        /// Retorna o número de specs configuradas no builder
        /// </summary>
        public int GetConfiguredSpecsCount() => _configurations.Count;

        /// <summary>
        /// Registro interno para configuração de specs
        /// </summary>
        private record SpecConfiguration(
            ISpec<VehicleEntity> Spec,
            string Property,
            string Message);
    }
}