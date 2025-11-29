using FrotaApp.Domain.Entities;
using FrotaApp.Domain.Specs.Interfaces;
using FrotaApp.Domain.Specs.VehicleRulesApplications;
using FrotaApp.Domain.Specs.VehicleRulesValidations;

namespace FrotaApp.Domain.Specs.VehicleBusiness;
/// <summary>
/// ORQUESTRADOR de Specs de APLICAÇÃO
/// Responsável por executar todas as specs que MODIFICAM estado
/// NÃO valida - apenas aplica regras de negócio
/// </summary>
public class VehicleBusinessRulesApplier
{
    private readonly List<IBusinessRuleSpec<VehicleEntity>> _ruleSpecs;

    public VehicleBusinessRulesApplier()
    {
        // Configura TODAS as specs de aplicação
        _ruleSpecs = new List<IBusinessRuleSpec<VehicleEntity>>
            {
                new PriceAdjustmentSpec(),            // Taxa de 6% para não isentos
                new SpecialDiscountSpec(),           // Desconto de 10% para elétricos
                new LuxuryVehicleTaxSpec(),         // Taxa de 15% para veículos de luxo
                new MileageBasedDepreciationSpec(), // Depreciação baseada em Mileage
               
            };
    }

    /// <summary>
    /// APLICA todas as regras de negócio no veículo
    /// MODIFICA o estado do objeto
    /// </summary>
    public void ApplyBusinessRules(VehicleEntity vehicle)
    {
        var originalPrice = vehicle.Price;

        foreach (var spec in _ruleSpecs)
        {
            // APLICA a regra (pode modificar o preço)
            spec.ApplyRule(vehicle);
        }
    }

    /// <summary>
    /// Aplica regras seletivamente por tipo
    /// </summary>
    public void ApplySelectedRules(VehicleEntity vehicle, params Type[] ruleTypes)
    {
        foreach (var spec in _ruleSpecs)
        {
            if (ruleTypes.Contains(spec.GetType()))
            {
                spec.ApplyRule(vehicle);
            }
        }
    }

    /// <summary>
    /// Retorna as regras que seriam aplicadas ao veículo
    /// </summary>
    public IEnumerable<string> GetRulesThatApply(VehicleEntity vehicle)
    {
        return _ruleSpecs
            .Where(spec => spec.IsSatisfiedBy(vehicle))
            .Select(spec => spec.GetType().Name);
    }
}
