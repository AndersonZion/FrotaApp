using FrotaApp.Domain.Entities;
using FrotaApp.Domain.Enums;
using FrotaApp.Domain.Specs.Interfaces;

namespace FrotaApp.Domain.Specs.VehicleRulesApplications;
/// <summary>
/// Spec de APLICAÇÃO: Aplica desconto para veículos elétricos
/// MODIFICA o estado - altera o preço
/// </summary>
public class SpecialDiscountSpec : BusinessRuleSpec<VehicleEntity>
{
    public override bool IsSatisfiedBy(VehicleEntity vehicle)
    {
        // Aplica apenas para veículos elétricos
        return vehicle.Type == EVehicleType.Electric;
    }

    public override void ApplyRule(VehicleEntity vehicle)
    {
        if (IsSatisfiedBy(vehicle))
        {
            // APLICA desconto de 10% - MODIFICA O ESTADO
            vehicle.ApplyPriceAdjustment(-0.10m);
        }
    }
}
