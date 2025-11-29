using FrotaApp.Domain.Entities;
using FrotaApp.Domain.Specs.Interfaces;

namespace FrotaApp.Domain.Specs.VehicleRulesApplications;
/// <summary>
/// Spec de APLICAÇÃO: Aplica taxa extra para veículos de luxo
/// MODIFICA o estado - altera o preço
/// </summary>
public class LuxuryVehicleTaxSpec : BusinessRuleSpec<VehicleEntity>
{
    public override bool IsSatisfiedBy(VehicleEntity vehicle)
    {
        // Veículos com preço acima de 100.000 são considerados de luxo
        return vehicle.Price > 100000m;
    }

    public override void ApplyRule(VehicleEntity vehicle)
    {
        if (IsSatisfiedBy(vehicle))
        {
            // APLICA taxa de luxo de 15% - MODIFICA O ESTADO
            vehicle.ApplyPriceAdjustment(0.15m);
        }
    }
}
