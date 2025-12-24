using FluentAssertions;
using FrotaApp.Domain.Entities;
using FrotaApp.Domain.Enums;
using FrotaApp.Domain.Specs.VehicleRulesValidations;

namespace FrotaApp.Tests.Domain.Specifications.Validation
{
    [Trait("Category", "Domain-Specifications")]
    [Trait("Type", "Validation")]
    public class HighMileageVehicleSpecTests
    {
        private readonly HighMileageVehicleSpec _spec;

        public HighMileageVehicleSpecTests()
        {
            _spec = new HighMileageVehicleSpec(2024); // Ano fixo para testes
        }

        [Theory(DisplayName = "Deve validar veículo com baixa quilometragem e poucos anos")]
        [InlineData(50000, 2020, true)]   // 50k km, 4 anos → OK
        [InlineData(80000, 2021, true)]   // 80k km, 3 anos → OK
        [InlineData(20000, 2015, true)]   // 20k km, 9 anos → OK (baixa km)
        [InlineData(50000, 2023, true)]   // 50k km, 1 ano → OK
        [Trait("BusinessRule", "HighMileage")]
        public void ShouldValidate_LowMileageOrNewVehicle(decimal mileage, int modelYear, bool expectedResult)
        {
            // Arrange
            var vehicle = new VehicleEntity("Teste", "Preto", modelYear, (EVehicleCategory)1, 50000, EVehicleType.Car, mileage);

            // Act
            var result = _spec.IsSatisfiedBy(vehicle);

            // Assert
            result.Should().Be(expectedResult);
        }

        [Theory(DisplayName = "Deve invalidar veículo com alta quilometragem")]
        [InlineData(100001, 2023, false)] // 100k+ km, 1 ano → Precisa vistoria
        [InlineData(150000, 2022, false)] // 150k km, 2 anos → Precisa vistoria
        [InlineData(200000, 2021, false)] // 200k km, 3 anos → Precisa vistoria
        [Trait("BusinessRule", "HighMileage")]
        public void ShouldInvalidate_HighMileageVehicle(decimal mileage, int modelYear, bool expectedResult)
        {
            // Arrange
            var vehicle = new VehicleEntity("Teste", "Preto", modelYear, (EVehicleCategory)1, 50000, EVehicleType.Car, mileage);

            // Act
            var result = _spec.IsSatisfiedBy(vehicle);

            // Assert
            result.Should().Be(expectedResult);
        }

        [Theory(DisplayName = "Deve invalidar veículo muito antigo")]
        [InlineData(50000, 2013, false)]  // 50k km, 11 anos → Precisa vistoria (idade)
        [InlineData(20000, 2010, false)]  // 20k km, 14 anos → Precisa vistoria (idade)
        [InlineData(80000, 2005, false)]  // 80k km, 19 anos → Precisa vistoria (idade)
        [Trait("BusinessRule", "HighMileage")]
        public void ShouldInvalidate_OldVehicle(decimal mileage, int modelYear, bool expectedResult)
        {
            // Arrange
            var vehicle = new VehicleEntity("Teste", "Preto", modelYear, (EVehicleCategory)1, 50000, EVehicleType.Car, mileage);

            // Act
            var result = _spec.IsSatisfiedBy(vehicle);

            // Assert
            result.Should().Be(expectedResult);
        }

        [Theory(DisplayName = "Deve invalidar veículo com alta quilometragem E muito antigo")]
        [InlineData(120000, 2010, false)] // 120k km, 14 anos → Precisa vistoria (ambos)
        [InlineData(200000, 2008, false)] // 200k km, 16 anos → Precisa vistoria (ambos)
        [Trait("BusinessRule", "HighMileage")]
        public void ShouldInvalidate_HighMileageAndOldVehicle(decimal mileage, int modelYear, bool expectedResult)
        {
            // Arrange
            var vehicle = new VehicleEntity("Teste", "Preto", modelYear, (EVehicleCategory)1, 50000, EVehicleType.Car, mileage);

            // Act
            var result = _spec.IsSatisfiedBy(vehicle);

            // Assert
            result.Should().Be(expectedResult);
        }

        [Fact(DisplayName = "Deve validar moto nova com baixa quilometragem")]
        [Trait("BusinessRule", "HighMileage")]
        public void ShouldValidate_NewMotorcycleWithLowMileage()
        {
            // Arrange
            var vehicle = new VehicleEntity("Moto Nova", "Vermelha", 2023, (EVehicleCategory)1, 25000, EVehicleType.Motorcycle, 15000);

            // Act
            var result = _spec.IsSatisfiedBy(vehicle);

            // Assert
            result.Should().BeTrue();
        }

        [Fact(DisplayName = "Deve invalidar ônibus com alta quilometragem")]
        [Trait("BusinessRule", "HighMileage")]
        public void ShouldInvalidate_BusWithHighMileage()
        {
            // Arrange
            var vehicle = new VehicleEntity("Ônibus", "Branco", 2020, (EVehicleCategory)1, 80000, EVehicleType.Bus, 120000);

            // Act
            var result = _spec.IsSatisfiedBy(vehicle);

            // Assert
            result.Should().BeFalse();
        }

        [Fact(DisplayName = "Deve usar ano atual quando não especificado no construtor")]
        [Trait("BusinessRule", "HighMileage")]
        public void ShouldUseCurrentYear_WhenNotSpecified()
        {
            // Arrange
            var spec = new HighMileageVehicleSpec(); // Sem ano - usa DateTime.Now.Year
            var currentYear = DateTime.Now.Year;
            var vehicle = new VehicleEntity("Teste", "Preto", currentYear - 11, (EVehicleCategory)1, 50000, EVehicleType.Car, 50000);

            // Act
            var result = spec.IsSatisfiedBy(vehicle);

            // Assert - Veículo de 11 anos precisa de vistoria
            result.Should().BeFalse();
        }
    }
}