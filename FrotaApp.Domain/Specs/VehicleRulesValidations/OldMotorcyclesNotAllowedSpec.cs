using FrotaApp.Domain.Entities;
using FrotaApp.Domain.Enums;
using FrotaApp.Domain.Specs.Interfaces;

namespace FrotaApp.Domain.Specs.VehicleRulesValidations
{
    /// <summary>
    /// Regra: motos fabricadas antes de 2000 não são permitidas.
    /// Retorna TRUE quando a regra é atendida (válida).
    /// </summary>
    public class OldMotorcyclesNotAllowedSpec : ISpec<VehicleEntity>
    {
        //public bool IsSatisfiedBy(VehicleEntity vehicle) {
        //    return vehicle.Type != EVehicleType.Motorcycle || vehicle.ModelYear >= 2000;
        //}

        public bool IsSatisfiedBy(VehicleEntity vehicle)
        {
            // Aplica apenas para motos
            if (vehicle.Type != EVehicleType.Motorcycle)
                return true;

            // Motos anteriores a 2000 não são permitidas
            return vehicle.ModelYear >= 2000;
        }

    }
}
