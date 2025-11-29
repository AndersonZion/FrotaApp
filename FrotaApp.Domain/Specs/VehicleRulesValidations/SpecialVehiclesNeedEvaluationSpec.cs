using FrotaApp.Domain.Entities;
using FrotaApp.Domain.Specs.Interfaces;

namespace FrotaApp.Domain.Specs.VehicleRulesValidations
{
    /// <summary>
    /// Regra: veículos com ano < 1990 e preço > 100.000 precisam de avaliação especial.
    /// Retorna TRUE quando a regra é atendida (válida).
    /// Spec de VALIDAÇÃO: Veículos antigos e caros precisam de avaliação especial
    /// NÃO modifica o estado - apenas valida
    /// </summary>
    public class SpecialVehiclesNeedEvaluationSpec : ISpec<VehicleEntity>
    {
        //public bool IsSatisfiedBy(VehicleEntity vehicle)
        //{
        //    return  !(vehicle.ModelYear < 1990 && vehicle.Price >= 100000);
        //}
        public bool IsSatisfiedBy(VehicleEntity vehicle)
        {
            // Veículos anteriores a 1990 com preço alto precisam de avaliação
            if (vehicle.ModelYear < 1990 && vehicle.Price > 100000m)
            {
                return false; // Viola a regra - precisa de avaliação
            }

            return true; // Regra satisfeita
        }

    }
}
