using FrotaApp.Domain.Entities;
using FrotaApp.Domain.Specs.Interfaces;

namespace FrotaApp.Domain.Specs.VehicleRulesApplications;
/// <summary>
/// Spec de APLICAÇÃO: Calcula depreciação adicional baseada na quilometragem
/// REGRA: Veículos com alta quilometragem sofrem depreciação extra
/// </summary>
public class MileageBasedDepreciationSpec : BusinessRuleSpec<VehicleEntity>
{
    public override bool IsSatisfiedBy(VehicleEntity vehicle)
    {
        // Aplica apenas para veículos com quilometragem significativa
        return vehicle.Mileage > 50000m;
    }

    public override void ApplyRule(VehicleEntity vehicle)
    {
        if (IsSatisfiedBy(vehicle))
        {
            decimal extraDepreciation = CalculateMileageDepreciation(vehicle.Mileage);
            vehicle.ApplyPriceAdjustment(-extraDepreciation); // Reduz o preço
        }
    }

    private decimal CalculateMileageDepreciation(decimal mileage)
    {
        if (mileage <= 50000m) return 0m;
        if (mileage <= 100000m) return 0.05m;  // +5% para 50k-100k km
        if (mileage <= 200000m) return 0.10m;  // +10% para 100k-200k km
        if (mileage <= 300000m) return 0.15m;  // +15% para 200k-300k km
        return 0.20m; // +20% para mais de 300k km
    }
   
}
