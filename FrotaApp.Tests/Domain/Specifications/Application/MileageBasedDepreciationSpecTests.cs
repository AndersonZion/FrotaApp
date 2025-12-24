using FluentAssertions;
using FrotaApp.Domain.Entities;
using FrotaApp.Domain.Enums;
using FrotaApp.Domain.Specs.VehicleRulesApplications;
using Xunit;

namespace FrotaApp.Tests.Domain.Specifications.Application
{
    [Trait("Category", "Domain-Specifications")]
    [Trait("Type", "Application")]
    public class MileageBasedDepreciationSpecTests
    {
        private readonly MileageBasedDepreciationSpec _spec;

        public MileageBasedDepreciationSpecTests()
        {
            _spec = new MileageBasedDepreciationSpec();
        }

        [Theory(DisplayName = "Deve aplicar apenas para veículos com mais de 50.000 km")]
        [InlineData(40000, false)] // Baixa quilometragem
        [InlineData(50000, false)] // Limite inferior (não aplica)
        [InlineData(50001, true)]  // Acima do limite (aplica)
        [InlineData(60000, true)]  // Quilometragem média
        [InlineData(150000, true)] // Quilometragem alta
        [Trait("BusinessRule", "MileageDepreciation")]
        public void ShouldApply_OnlyForHighMileageVehicles(decimal mileage, bool shouldApply)
        {
            // Arrange
            var vehicle = new VehicleEntity("Teste", "Preto", 2020, (EVehicleCategory)1, 50000, EVehicleType.Car, mileage);

            // Act
            var result = _spec.IsSatisfiedBy(vehicle);

            // Assert
            result.Should().Be(shouldApply);
        }

        [Theory(DisplayName = "Deve calcular depreciação progressiva por faixa de quilometragem")]
        [InlineData(60000, 47500)]  // 50.000 - 5% = 47.500
        [InlineData(80000, 47500)]  // 50.000 - 5% = 47.500
        [InlineData(100000, 47500)] // 50.000 - 5% = 47.500
        [InlineData(100001, 45000)] // 50.000 - 10% = 45.000
        [InlineData(120000, 45000)] // 50.000 - 10% = 45.000
        [InlineData(150000, 45000)] // 50.000 - 10% = 45.000
        [InlineData(200000, 45000)] // 50.000 - 10% = 45.000
        [InlineData(200001, 42500)] // 50.000 - 15% = 42.500
        [InlineData(250000, 42500)] // 50.000 - 15% = 42.500
        [InlineData(300000, 42500)] // 50.000 - 15% = 42.500
        [InlineData(300001, 40000)] // 50.000 - 20% = 40.000
        [InlineData(400000, 40000)] // 50.000 - 20% = 40.000
        [Trait("BusinessRule", "MileageDepreciation")]
        public void ShouldCalculate_ProgressiveDepreciationByMileageRange(decimal mileage, decimal expectedPrice)
        {
            // Arrange
            var vehicle = new VehicleEntity("Teste", "Preto", 2020, (EVehicleCategory)1, 50000, EVehicleType.Car, mileage);
            var originalPrice = vehicle.Price;

            // Act
            _spec.ApplyRule(vehicle);

            // Assert
            vehicle.Price.Should().Be(expectedPrice);
            vehicle.Price.Should().BeLessThan(originalPrice); // Sempre reduz o preço
        }

        [Fact(DisplayName = "Deve não aplicar depreciação para veículo com baixa quilometragem")]
        [Trait("BusinessRule", "MileageDepreciation")]
        public void ShouldNotApply_ForLowMileageVehicle()
        {
            // Arrange
            var vehicle = new VehicleEntity("Carro Novo", "Azul", 2023, (EVehicleCategory)1, 50000, EVehicleType.Car, 30000);
            var originalPrice = vehicle.Price;

            // Act
            _spec.ApplyRule(vehicle);

            // Assert
            vehicle.Price.Should().Be(originalPrice); // Preço mantido
        }

        [Theory(DisplayName = "Deve aplicar para todos os tipos de veículo com alta quilometragem")]
        [InlineData(EVehicleType.Car)]
        [InlineData(EVehicleType.Motorcycle)]
        [InlineData(EVehicleType.Truck)]
        [InlineData(EVehicleType.Bus)]
        [InlineData(EVehicleType.Electric)]
        [Trait("BusinessRule", "MileageDepreciation")]
        public void ShouldApply_ForAllVehicleTypesWithHighMileage(EVehicleType type)
        {
            // Arrange
            var vehicle = new VehicleEntity("Teste", "Preto", 2020, (EVehicleCategory)1, 50000, type, 80000);
            var originalPrice = vehicle.Price;

            // Act
            _spec.ApplyRule(vehicle);

            // Assert
            vehicle.Price.Should().Be(47500); // Todos aplicam -5%
        }


        [Fact(DisplayName = "Deve calcular depreciação para preço diferente de 50.000")]
        [Trait("BusinessRule", "MileageDepreciation")]
        public void ShouldCalculate_ForDifferentBasePrice()
        {
            // Arrange
            var vehicle = new VehicleEntity("Carro Caro", "Prata", 2021, (EVehicleCategory)1, 150000, EVehicleType.Car, 120000);

            // Act
            _spec.ApplyRule(vehicle);

            // Assert - 150.000 - 10% = 135.000
            vehicle.Price.Should().Be(135000);
        }
    }
}