using FrotaApp.Domain.Entities;
using FrotaApp.Domain.Enums;
using FrotaApp.Domain.Specs.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace FrotaApp.Domain.Specs.VehicleRulesValidations
{
 
    /// <summary>
    /// Spec de VALIDAÇÃO: Verifica preço mínimo de 50.000 para veículos utilitários
    /// NÃO modifica o estado - apenas valida
    /// Retorna TRUE quando a regra é atendida (válida).
    /// </summary>
    public class MinimumPriceForUtilitySpec : ISpec<VehicleEntity>
    {
        //public bool IsSatisfiedBy(VehicleEntity vehicle)
        //{
        //    return (vehicle.Type != EVehicleType.Bus && vehicle.Type != EVehicleType.Truck)
        //           || vehicle.Price >= 50000m;
        //}

        //public bool IsSatisfiedBy(VehicleEntity vehicle)
        //{
        //    bool isUtility = vehicle.Type is EVehicleType.Bus or EVehicleType.Truck;
        //    return !isUtility || vehicle.Price >= 50000m;
        //}

        public bool IsSatisfiedBy(VehicleEntity vehicle)
        {
            if (vehicle.Type == EVehicleType.Bus || vehicle.Type == EVehicleType.Truck)
            {
                return vehicle.Price >= 50000m;
            }

            return true;
        }

    }
   
    // Regra: A lógica vehicle.Type != EVehicleType.Utility existe para:
    //✔ permitir que veículos que não são Utility passem sem precisar validar preço.
    //❌ mas bloquear Utility que tem preço abaixo do mínimo.

   
}
