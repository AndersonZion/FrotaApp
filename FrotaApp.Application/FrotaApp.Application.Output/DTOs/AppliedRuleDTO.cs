

namespace FrotaApp.Application.Output.DTOs;
/// <summary>
/// DTO para regra aplicada (detalhada)
/// </summary>
public class AppliedRuleDTO
{
    public string RuleName { get; set; }
    public string Description { get; set; }
    public decimal BeforePrice { get; set; }
    public decimal AfterPrice { get; set; }
    public decimal Adjustment { get; set; }
    public DateTime AppliedAt { get; set; }
}
