using FluentAssertions;
using FrotaApp.Domain.Entities;
using FrotaApp.Domain.Enums;
using FrotaApp.Domain.Specs.VehicleRulesValidations;
using Xunit;

namespace FrotaApp.Tests.Domain.Specifications.Validation
{
    [Trait("Category", "Domain-Specifications")]
    [Trait("Type", "Validation")]
    public class VehicleValidationSpecsTests
    {
        [Theory(DisplayName = "MinimumPriceForUtilitySpec - Deve validar preço mínimo para utilitários")]
        [InlineData(EVehicleType.Bus, 50000, true)]
        [InlineData(EVehicleType.Bus, 60000, true)]
        [InlineData(EVehicleType.Bus, 49999, false)]
        [InlineData(EVehicleType.Truck, 50000, true)]
        [InlineData(EVehicleType.Truck, 49999, false)]
        [InlineData(EVehicleType.Car, 10000, true)]
        [InlineData(EVehicleType.Motorcycle, 5000, true)]
        [Trait("BusinessRule", "MinimumPrice")]
        public void MinimumPriceForUtilitySpec_DeveValidarPrecoMinimoParaUtilitarios(
            EVehicleType type, decimal price, bool expectedResult)
        {
            // Arrange
            var spec = new MinimumPriceForUtilitySpec();
            var vehicle = new VehicleEntity("Teste", "Preto", 2020, (EVehicleCategory)1, price, type);

            // Act
            var result = spec.IsSatisfiedBy(vehicle);

            // Assert
            result.Should().Be(expectedResult);
        }

        [Theory(DisplayName = "OldMotorcyclesNotAllowedSpec - Deve validar ano mínimo para motos")]
        [InlineData(EVehicleType.Motorcycle, 2000, true)]
        [InlineData(EVehicleType.Motorcycle, 2023, true)]
        [InlineData(EVehicleType.Motorcycle, 1999, false)]
        [InlineData(EVehicleType.Car, 1990, true)]
        [InlineData(EVehicleType.Bus, 1980, true)]
        [InlineData(EVehicleType.Truck, 1995, true)]
        [Trait("BusinessRule", "VehicleAge")]
        public void OldMotorcyclesNotAllowedSpec_DeveValidarAnoMinimoParaMotos(
            EVehicleType type, int modelYear, bool expectedResult)
        {
            // Arrange
            var spec = new OldMotorcyclesNotAllowedSpec();
            var vehicle = new VehicleEntity("Teste", "Preto", modelYear, (EVehicleCategory)1, 50000, type);

            // Act
            var result = spec.IsSatisfiedBy(vehicle);

            // Assert
            result.Should().Be(expectedResult);
        }

        [Theory(DisplayName = "SpecialVehiclesNeedEvaluationSpec - Deve validar veículos especiais")]
        [InlineData(1989, 100001, false)]
        [InlineData(1989, 100000, true)]
        [InlineData(1990, 200000, true)]
        [InlineData(2023, 300000, true)]
        [InlineData(1985, 50000, true)]
        [InlineData(1980, 0, true)]
        [Trait("BusinessRule", "SpecialEvaluation")]
        public void SpecialVehiclesNeedEvaluationSpec_DeveValidarVeiculosEspeciais(
            int modelYear, decimal price, bool expectedResult)
        {
            // Arrange
            var spec = new SpecialVehiclesNeedEvaluationSpec();
            var vehicle = new VehicleEntity("Veículo Especial", "Preto", modelYear, (EVehicleCategory)1, price, EVehicleType.Car);

            // Act
            var result = spec.IsSatisfiedBy(vehicle);

            // Assert
            result.Should().Be(expectedResult);
        }

        [Theory(DisplayName = "OldVehiclesTaxExemptionSpec - Deve validar isenção de imposto")]
        [InlineData(2000, true)]
        [InlineData(1999, true)]
        [InlineData(2010, false)]
        [InlineData(2020, false)]
        [InlineData(2024, false)]
        [Trait("BusinessRule", "TaxExemption")]
        public void OldVehiclesTaxExemptionSpec_DeveValidarIsencaoImposto(int modelYear, bool expectedResult)
        {
            // Arrange
            var spec = new OldVehiclesTaxExemptionSpec();
            var vehicle = new VehicleEntity("Teste", "Preto", modelYear, (EVehicleCategory)1, 50000, EVehicleType.Car);

            // Act
            var result = spec.IsSatisfiedBy(vehicle);

            // Assert
            result.Should().Be(expectedResult);
        }
    }
}