

namespace FrotaApp.Application.Output.DTOs;
/// <summary>
/// DTO específico para dados das regras de negócio
/// </summary>
public class BusinessRulesDataDTO
{
    public List<string> BusinessRulesApplied { get; set; } = new();
    public decimal PriceAdjustment { get; set; }
    public decimal OriginalPrice { get; set; }
    public decimal FinalPrice { get; set; }
    public DateTime ProcessedAt { get; set; }
    public bool HasBusinessRulesApplied { get; set; }

    // Opcional: adicione mais métricas se quiser
    public int TotalRulesAvailable { get; set; }
    public int RulesAppliedCount => BusinessRulesApplied.Count;
    public decimal AdjustmentPercentage => OriginalPrice > 0
        ? (PriceAdjustment / OriginalPrice) * 100
        : 0;
}
