//using FluentAssertions;
//using FrotaApp.Domain.Entities;
//using FrotaApp.Domain.Enums;
//using FrotaApp.Domain.Specs;
//using System.Reflection;
//using Xunit;

//namespace FrotaApp.Tests.Domain.BusinessRules
//{
//    [Trait("Category", "Domain-BusinessRules")]
//    public class VehicleBusinessRulesTests
//    {
//        [Theory(DisplayName = "ApplyPriceAdjustment - Deve ajustar preço corretamente")]
//        [InlineData(100000, 0.06, 106000)]
//        [InlineData(50000, -0.10, 45000)]
//        [InlineData(80000, 0.15, 92000)]
//        [InlineData(100000, 0, 100000)]
//        [Trait("Operation", "PriceAdjustment")]
//        public void ApplyPriceAdjustment_DeveAjustarPrecoCorretamente(
//            decimal initialPrice, decimal percentage, decimal expectedPrice)
//        {
//            // Arrange
//            var vehicle = new VehicleEntity("Teste", "Preto", 2023, 1, initialPrice, EVehicleType.Car);

//            // Act
//            vehicle.ApplyPriceAdjustment(percentage);

//            // Assert
//            vehicle.Price.Should().Be(expectedPrice);
//        }

//        [Fact(DisplayName = "ApplyBusinessRules - Deve aplicar todas as regras de negócio")]
//        [Trait("Operation", "BusinessRules")]
//        public void ApplyBusinessRules_DeveAplicarTodasRegrasNegocio()
//        {
//            // Arrange - Veículo elétrico caro
//            var vehicle = new VehicleEntity("Tesla Model S", "Vermelho", 2023, 1, 120000m, EVehicleType.Electric);

//            // Act
//            vehicle.ApplyBusinessRules();

//            // Assert
//            vehicle.Price.Should().Be(131652m); // Com todas as regras aplicadas
//        }

//        [Fact(DisplayName = "ValidateAndApplyRules - Deve validar e aplicar regras para veículo válido")]
//        [Trait("Operation", "ValidationAndRules")]
//        public void ValidateAndApplyRules_DeveValidarEAplicarRegrasParaVeiculoValido()
//        {
//            // Arrange
//            var vehicle = new VehicleEntity("Honda Civic", "Prata", 2023, 1, 80000m, EVehicleType.Car);

//            // Act
//            var result = vehicle.ValidateAndApplyRules();

//            // Assert
//            result.Should().BeTrue();
//            vehicle.Price.Should().NotBe(80000m); // Preço foi modificado
//            vehicle.HasNotifications.Should().BeFalse();
//        }

//        [Fact(DisplayName = "ValidateAndApplyRules - Deve invalidar sem aplicar regras para veículo inválido")]
//        [Trait("Operation", "ValidationAndRules")]
//        public void ValidateAndApplyRules_DeveInvalidarSemAplicarRegrasParaVeiculoInvalido()
//        {
//            // Arrange - Moto antiga (inválida)
//            var vehicle = new VehicleEntity("Moto Antiga", "Azul", 1995, 1, 25000m, EVehicleType.Motorcycle);
//            var precoOriginal = vehicle.Price;

//            // Act
//            var result = vehicle.ValidateAndApplyRules();

//            // Assert
//            result.Should().BeFalse();
//            vehicle.Price.Should().Be(precoOriginal); // Preço não modificado
//            vehicle.HasNotifications.Should().BeTrue();
//        }
//    }
//}