//using FluentAssertions;
//using FrotaApp.Domain.Entities;
//using FrotaApp.Domain.Enums;
//using FrotaApp.Domain.Specs.VehicleBusiness;

//namespace FrotaApp.Tests.Domain.Integration
//{
//    [Trait("Category", "Domain-Integration")]
//    [Trait("TestType", "EndToEnd")]
//    public class VehicleEntityIntegrationTests
//    {
//        [Fact(DisplayName = "VehicleBusinessSpecs - Deve validar múltiplas specifications para veículo válido")]
//        public void VehicleBusinessSpecs_DeveValidarMultiplasSpecificationsParaVeiculoValido()
//        {
//            // Arrange
//            var vehicle = new VehicleEntity("Moto Nova", "Vermelha", 2023, 1, 25000, EVehicleType.Motorcycle);
//            var businessSpecs = VehicleBusinessSpecs.CreateDefault();

//            // Act
//            businessSpecs.Validate(vehicle);

//            // Assert
//            vehicle.HasNotifications.Should().BeFalse();
//        }

//        [Fact(DisplayName = "VehicleBusinessSpecs - Deve detectar violações em múltiplas specifications")]
//        public void VehicleBusinessSpecs_DeveDetectarViolacoesEmMultiplasSpecifications()
//        {
//            // Arrange
//            var vehicle = new VehicleEntity("Moto Antiga", "Azul", 1995, 1, 8000, EVehicleType.Motorcycle);
//            var businessSpecs = VehicleBusinessSpecs.CreateDefault();

//            // Act
//            businessSpecs.Validate(vehicle);

//            // Assert
//            vehicle.HasNotifications.Should().BeTrue();
//            vehicle.Notifications.Should().Contain(n => n.PropertyName == "ModelYear");
//        }

//        [Fact(DisplayName = "VehicleBusinessRulesApplier - Deve aplicar regras complexas corretamente")]
//        public void VehicleBusinessRulesApplier_DeveAplicarRegrasComplexasCorretamente()
//        {
//            // Arrange
//            var vehicle = new VehicleEntity("Tesla Model S", "Vermelho", 2023, 1, 120000m, EVehicleType.Electric);
//            var rulesApplier = new VehicleBusinessRulesApplier();

//            // Act
//            rulesApplier.ApplyBusinessRules(vehicle);

//            // Assert
//            vehicle.Price.Should().Be(131652m);
//        }

//        [Fact(DisplayName = "CompleteFlow - Deve executar fluxo completo de validação e aplicação de regras")]
//        public void CompleteFlow_DeveExecutarFluxoCompletoValidacaoEAplicacaoRegras()
//        {
//            // Arrange
//            var vehicle = new VehicleEntity("Honda Civic", "Prata", 2023, 1, 80000m, EVehicleType.Car);

//            // Act - Fluxo completo
//            var isValid = vehicle.ValidateAndApplyRules();

//            // Assert
//            isValid.Should().BeTrue();
//            vehicle.Price.Should().Be(84800m); // Com taxa aplicada
//            vehicle.HasNotifications.Should().BeFalse();
//        }
//    }
//}