

namespace FrotaApp.Application.Output.DTOs;
/// <summary>
/// DTO para simulação
/// </summary>
public class VehicleSimulationDTO
{
    public VehicleDTO Vehicle { get; set; }
    public bool WouldApplyRules { get; set; }
    public decimal OriginalPrice { get; set; }
    public decimal SimulatedPrice { get; set; }
    public decimal TotalAdjustment { get; set; }
    public List<AppliedRuleDTO> AppliedRules { get; set; } = new();
}
