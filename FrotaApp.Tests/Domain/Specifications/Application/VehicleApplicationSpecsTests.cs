using FluentAssertions;
using FrotaApp.Domain.Entities;
using FrotaApp.Domain.Enums;
using FrotaApp.Domain.Specs.VehicleRulesApplications;
using Xunit;

namespace FrotaApp.Tests.Domain.Specifications.Application
{
    [Trait("Category", "Domain-Specifications")]
    [Trait("Type", "Application")]
    public class VehicleApplicationSpecsTests
    {
        [Theory(DisplayName = "PriceAdjustmentSpec - Deve aplicar taxa apenas para veículos não isentos")]
        [InlineData(2000, 50000, false)]  // Isento
        [InlineData(2010, 50000, true)]   // Não isento
        [InlineData(2023, 50000, true)]   // Não isento
        [Trait("BusinessRule", "PriceAdjustment")]
        public void PriceAdjustmentSpec_DeveAplicarTaxaApenasParaNaoIsentos(
            int modelYear, decimal price, bool shouldApply)
        {
            // Arrange
            var spec = new PriceAdjustmentSpec();
            var vehicle = new VehicleEntity("Teste", "Preto", modelYear, (EVehicleCategory)1, price, EVehicleType.Car);

            // Act
            var shouldApplyTax = spec.IsSatisfiedBy(vehicle);

            // Assert
            shouldApplyTax.Should().Be(shouldApply);
        }

        [Theory(DisplayName = "SpecialDiscountSpec - Deve aplicar desconto apenas para veículos elétricos")]
        [InlineData(EVehicleType.Electric, true)]
        [InlineData(EVehicleType.Car, false)]
        [InlineData(EVehicleType.Motorcycle, false)]
        [InlineData(EVehicleType.Bus, false)]
        [InlineData(EVehicleType.Truck, false)]
        [Trait("BusinessRule", "SpecialDiscount")]
        public void SpecialDiscountSpec_DeveAplicarDescontoApenasParaEletricos(
            EVehicleType type, bool shouldApply)
        {
            // Arrange
            var spec = new SpecialDiscountSpec();
            var vehicle = new VehicleEntity("Teste", "Preto", 2023, (EVehicleCategory)1, 50000, type);

            // Act
            var shouldApplyDiscount = spec.IsSatisfiedBy(vehicle);

            // Assert
            shouldApplyDiscount.Should().Be(shouldApply);
        }

        [Fact(DisplayName = "PriceAdjustmentSpec - Deve aplicar taxa de 6% quando satisfeita")]
        [Trait("BusinessRule", "PriceAdjustment")]
        public void PriceAdjustmentSpec_DeveAplicarTaxaQuandoSatisfeita()
        {
            // Arrange
            var spec = new PriceAdjustmentSpec();
            var vehicle = new VehicleEntity("Teste", "Preto", 2023, (EVehicleCategory)1, 100000m, EVehicleType.Car);

            // Act
            spec.ApplyRule(vehicle);

            // Assert
            vehicle.Price.Should().Be(106000m);
        }

        [Fact(DisplayName = "SpecialDiscountSpec - Deve aplicar desconto de 10% quando satisfeita")]
        [Trait("BusinessRule", "SpecialDiscount")]
        public void SpecialDiscountSpec_DeveAplicarDescontoQuandoSatisfeita()
        {
            // Arrange
            var spec = new SpecialDiscountSpec();
            var vehicle = new VehicleEntity("Tesla", "Branco", 2023, (EVehicleCategory)1, 100000m, EVehicleType.Electric);

            // Act
            spec.ApplyRule(vehicle);

            // Assert
            vehicle.Price.Should().Be(90000m);
        }
    }
}