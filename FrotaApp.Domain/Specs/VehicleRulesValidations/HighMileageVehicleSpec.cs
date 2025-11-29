using FrotaApp.Domain.Entities;
using FrotaApp.Domain.Enums;
using FrotaApp.Domain.Specs.Interfaces;

namespace FrotaApp.Domain.Specs.VehicleRulesValidations
{
    /// <summary>
    /// Spec de VALIDAÇÃO: Verifica se veículo com alta quilometragem precisa de vistoria especial
    /// REGRA: Veículos com mais de 100.000 km OU mais de 10 anos precisam de vistoria técnica
    /// </summary>
    public class HighMileageVehicleSpec : ISpec<VehicleEntity>
    {
        private readonly int _currentYear;

        public HighMileageVehicleSpec()
        {
            _currentYear = DateTime.Now.Year;
        }

        public HighMileageVehicleSpec(int currentYear) // Para testes
        {
            _currentYear = currentYear;
        }

        public bool IsSatisfiedBy(VehicleEntity vehicle)
        {
            int vehicleAge = _currentYear - vehicle.ModelYear;

           
            // Precisa de vistoria se:
            // - Tem mais de 100.000 km OU
            // - Tem mais de 10 anos
            bool needsInspection = vehicle.Mileage > 100000m || vehicleAge > 10;

            return !needsInspection; // true = não precisa vistoria, false = precisa vistoria
        }
    }
}