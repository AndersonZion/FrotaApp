using FrotaApp.Domain.Entities;
using FrotaApp.Domain.Specs.Interfaces;
using FrotaApp.Domain.Specs.VehicleRulesValidations;

namespace FrotaApp.Domain.Specs.VehicleBusiness;
/// <summary>
/// ORQUESTRADOR de Specs de VALIDAÇÃO
/// Responsável por executar todas as specs que VALIDAM regras
/// NÃO modifica estado - apenas adiciona notificações
/// </summary>
public class VehicleBusinessSpecs
{
    private readonly List<ISpec<VehicleEntity>> _specs;
    private readonly Dictionary<Type, (string Property, string Message)> _specMessages;

    /// <summary>
    /// Construtor PRIVADO - força uso do Factory Method
    /// </summary>
    private VehicleBusinessSpecs()
    {
        _specs = new List<ISpec<VehicleEntity>>();
        _specMessages = new Dictionary<Type, (string Property, string Message)>();
    }

    /// <summary>
    /// Factory Method PRINCIPAL - cria instância com specs padrão
    /// </summary>
    public static VehicleBusinessSpecs CreateDefault()
    {
        var specs = new VehicleBusinessSpecs();

        // Configura TODAS as specs de validação padrão
        specs.AddSpec(new MinimumPriceForUtilitySpec(),
            "Price", "Ônibus e caminhões devem ter preço mínimo de 50.000");

        specs.AddSpec(new SpecialVehiclesNeedEvaluationSpec(),
            "Price", "Veículos anteriores a 1990 com preço acima de 100.000 necessitam de avaliação especial");

        specs.AddSpec(new OldMotorcyclesNotAllowedSpec(),
            "ModelYear", "Motos anteriores a 2000 não são permitidas");

        specs.AddSpec(new HighMileageVehicleSpec(),
            "Inspection", "Veículo com alta quilometragem ou idade necessita de vistoria técnica");

        // VALIDA a integridade da configuração
        specs.ValidateConfiguration();

        return specs;
    }

    /// <summary>
    /// VALIDA o veículo contra todas as specs de validação
    /// </summary>
    public void Validate(VehicleEntity vehicle)
    {
        foreach (var spec in _specs)
        {
            // Se a spec NÃO for satisfeita (violação)
            if (!spec.IsSatisfiedBy(vehicle))
            {
                // Obtém a mensagem do dicionário (GARANTIDO pela factory)
                var info = _specMessages[spec.GetType()];

                // Adiciona notificação de violação
                vehicle.AddNotification(info.Property, info.Message);
            }
        }
    }

    /// <summary>
    /// Adiciona spec com validação de parâmetros
    /// </summary>
    public VehicleBusinessSpecs AddSpec(ISpec<VehicleEntity> spec, string property, string message)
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

        return this;
    }

    /// <summary>
    /// Valida a integridade interna da configuração
    /// </summary>
    private void ValidateConfiguration()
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
    }
}
