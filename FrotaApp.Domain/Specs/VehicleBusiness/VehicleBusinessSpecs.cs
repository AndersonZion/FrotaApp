using FrotaApp.Domain.Entities;
using FrotaApp.Domain.Specs.Interfaces;
using FrotaApp.Domain.Specs.VehicleRulesValidations;
using Microsoft.Extensions.Logging;

namespace FrotaApp.Domain.Specs.VehicleBusiness
{
    /// <summary>
    /// ORQUESTRADOR de Specs de VALIDAÇÃO
    /// Responsável por executar todas as specs que VALIDAM regras
    /// NÃO modifica estado - apenas adiciona notificações
    /// </summary>
    public class VehicleBusinessSpecs
    {
        private readonly List<ISpec<VehicleEntity>> _specs;
        private readonly Dictionary<Type, (string Property, string Message)> _specMessages;
        private readonly ILogger<VehicleBusinessSpecs> _logger;

        /// <summary>
        /// Construtor INTERNAL - permite criação pelo Builder mas não diretamente
        /// </summary>
        internal VehicleBusinessSpecs(ILogger<VehicleBusinessSpecs> logger = null)
        {
            _specs = new List<ISpec<VehicleEntity>>();
            _specMessages = new Dictionary<Type, (string Property, string Message)>();
            _logger = logger;

            _logger?.LogDebug("VehicleBusinessSpecs criado (construtor interno)");
        }

        /// <summary>
        /// Factory Method PRINCIPAL - cria instância com specs padrão
        /// </summary>
        public static VehicleBusinessSpecs CreateDefault(ILogger<VehicleBusinessSpecs> logger = null)
        {
           

            return new VehicleSpecsBuilder(logger)
                .AddSpec<MinimumPriceForUtilitySpec>("Price",
                    "Ônibus e caminhões devem ter preço mínimo de 50.000")
                .AddSpec<SpecialVehiclesNeedEvaluationSpec>("Price",
                    "Veículos anteriores a 1990 com preço acima de 100.000 necessitam de avaliação especial")
                .AddSpec<OldMotorcyclesNotAllowedSpec>("ModelYear",
                    "Motos anteriores a 2000 não são permitidas")
                .AddSpec<HighMileageVehicleSpec>("Inspection",
                    "Veículo com alta quilometragem ou idade necessita de vistoria técnica")
                .Build();
        }

        /// <summary>
        /// VALIDA o veículo contra todas as specs de validação
        /// </summary>
        public ValidationResult Validate(VehicleEntity vehicle)
        {
            var violations = new List<ValidationViolation>();

            _logger?.LogDebug("Iniciando validação de regras para veículo {VehicleId}", vehicle.Id);

            foreach (var spec in _specs)
            {
                // Se a spec NÃO for satisfeita (violação)
                if (!spec.IsSatisfiedBy(vehicle))
                {
                    // Obtém a mensagem do dicionário
                    var info = _specMessages[spec.GetType()];

                    // Adiciona notificação de violação
                    vehicle.AddNotification(info.Property, info.Message);

                    // Registra para retorno detalhado
                    violations.Add(new ValidationViolation(
                        spec.GetType().Name,
                        info.Property,
                        info.Message
                    ));

                    _logger?.LogWarning(
                        "Violação de regra: {RuleName} - {Property}: {Message}",
                        spec.GetType().Name, info.Property, info.Message);
                }
            }

            var isValid = !violations.Any();

            _logger?.LogInformation(
                "Validação concluída: {IsValid}, {ViolationsCount} violações",
                isValid ? "✅ Válido" : "❌ Inválido", violations.Count);

            return new ValidationResult(isValid, violations);
        }

        /// <summary>
        /// Retorna o total de specs de validação configuradas
        /// </summary>
        public int GetTotalSpecsAvailable() => _specs.Count;

        /// <summary>
        /// Retorna todas as specs configuradas
        /// </summary>
        public IEnumerable<ConfiguredSpec> GetConfiguredSpecs()
        {
            return _specs.Select(spec =>
            {
                var info = _specMessages[spec.GetType()];
                return new ConfiguredSpec(
                    spec.GetType().Name,
                    info.Property,
                    info.Message
                );
            });
        }

        /// <summary>
        /// Retorna estatísticas das specs
        /// </summary>
        public SpecsStatistics GetStatistics()
        {
            return new SpecsStatistics
            {
                TotalSpecs = _specs.Count,
                Specs = GetConfiguredSpecs().ToList(),
                ConfiguredAt = DateTime.UtcNow
            };
        }

        /// <summary>
        /// Verifica se uma spec específica seria violada pelo veículo
        /// </summary>
        public bool WouldViolateSpec<T>(VehicleEntity vehicle) where T : ISpec<VehicleEntity>
        {
            var spec = _specs.FirstOrDefault(s => s.GetType() == typeof(T));
            if (spec == null)
                return false;

            return !spec.IsSatisfiedBy(vehicle);
        }

        /// <summary>
        /// Adiciona spec com validação de parâmetros (INTERNAL - usado apenas pelo Builder)
        /// </summary>
        internal VehicleBusinessSpecs AddSpec(ISpec<VehicleEntity> spec, string property, string message)
        {
            if (spec == null)
                throw new ArgumentNullException(nameof(spec));

            if (string.IsNullOrWhiteSpace(property))
                throw new ArgumentException("Property não pode ser nula ou vazia", nameof(property));

            if (string.IsNullOrWhiteSpace(message))
                throw new ArgumentException("Message não pode ser nula ou vazia", nameof(message));

            // Verifica se já existe
            if (_specMessages.ContainsKey(spec.GetType()))
            {
                throw new InvalidOperationException(
                    $"Já existe uma spec do tipo {spec.GetType().Name} configurada");
            }

            _specs.Add(spec);
            _specMessages[spec.GetType()] = (property, message);

            _logger?.LogDebug("Spec adicionada: {SpecType} para propriedade {Property}",
                spec.GetType().Name, property);

            return this;
        }

        /// <summary>
        /// Valida a integridade interna da configuração (INTERNAL - usado apenas pelo Builder)
        /// </summary>
        internal void ValidateConfiguration()
        {
            var specsWithoutMessages = _specs
                .Where(spec => !_specMessages.ContainsKey(spec.GetType()))
                .ToList();

            if (specsWithoutMessages.Any())
            {
                var specNames = string.Join(", ", specsWithoutMessages.Select(s => s.GetType().Name));
                throw new InvalidOperationException(
                    $"Configuração inválida: {specsWithoutMessages.Count} specs sem mensagem: {specNames}");
            }

            _logger?.LogDebug("Configuração validada: {Count} specs configuradas", _specs.Count);
        }
    }

    /// <summary>
    /// Resultado detalhado da validação
    /// </summary>
    public record ValidationResult(
        bool IsValid,
        List<ValidationViolation> Violations
    );

    /// <summary>
    /// Detalhe de uma violação
    /// </summary>
    public record ValidationViolation(
        string RuleName,
        string Property,
        string Message
    );

    /// <summary>
    /// Spec configurada
    /// </summary>
    public record ConfiguredSpec(
        string RuleName,
        string Property,
        string Message
    );

    /// <summary>
    /// Estatísticas das specs
    /// </summary>
    public record SpecsStatistics
    {
        public int TotalSpecs { get; init; }
        public List<ConfiguredSpec> Specs { get; init; } = new();
        public DateTime ConfiguredAt { get; init; }
    }
}