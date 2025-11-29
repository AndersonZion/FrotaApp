using FrotaApp.Domain.Entities;
using FrotaApp.Domain.Specs.Interfaces;

namespace FrotaApp.Domain.Specs.VehicleRulesValidations
{
    /// <summary>
    /// Regra: veículos com mais de 20 anos são isentos de imposto.
    /// Retorna TRUE quando o veículo atende a regra de isenção.
    /// </summary>
    public class OldVehiclesTaxExemptionSpec : ISpec<VehicleEntity>
    {
        public bool IsSatisfiedBy(VehicleEntity candidate)
        {
            return candidate.ModelYear < DateTime.Now.Year - 20;
        }
    }
}