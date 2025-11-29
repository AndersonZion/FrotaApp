using FrotaApp.Domain.Entities;
using FrotaApp.Domain.Specs.Interfaces;
using FrotaApp.Domain.Specs.VehicleRulesValidations;

namespace FrotaApp.Domain.Specs.VehicleRulesApplications;
/// <summary>
/// Spec de APLICAÇÃO: Aplica taxa de 6% em veículos não isentos
/// MODIFICA o estado - altera o preço
/// </summary>
public class PriceAdjustmentSpec : BusinessRuleSpec<VehicleEntity>
{

    public override bool IsSatisfiedBy(VehicleEntity vehicle)
    {
        // Verifica se o veículo NÃO é isento (aplica taxa se não for isento)
        return !new OldVehiclesTaxExemptionSpec().IsSatisfiedBy(vehicle);
    }

    public override void ApplyRule(VehicleEntity vehicle)
    {
        if (IsSatisfiedBy(vehicle))
        {
            // APLICA a taxa de 6% - MODIFICA O ESTADO
            vehicle.ApplyPriceAdjustment(0.06m);
        }
    }
}
