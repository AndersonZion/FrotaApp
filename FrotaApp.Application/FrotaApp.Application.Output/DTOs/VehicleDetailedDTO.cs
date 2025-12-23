

namespace FrotaApp.Application.Output.DTOs;

/// DTO detalhado com informações do processamento
/// Separa dados do veículo e dados das regras de negócio
/// </summary>
public class VehicleDetailedDTO
{
    public VehicleDTO Vehicle { get; set; }
    public BusinessRulesDataDTO DataRules { get; set; }
}



