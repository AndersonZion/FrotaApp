//using FluentAssertions;
//using FrotaApp.Application.Input.Commands.VehicleContext;
//using FrotaApp.Application.Input.Receivers;
//using FrotaApp.Application.Input.Repositories;
//using FrotaApp.Application.Output.DTOs;
//using FrotaApp.Application.Output.Interfaces;
//using FrotaApp.Domain.Entities;
//using FrotaApp.Domain.Enums;
//using Microsoft.Extensions.Logging;
//using Moq;
//using FrotaApp.Application.Output.Mappers;

//namespace FrotaApp.Tests.Application.Receivers
//{
//    [Trait("Category", "Application-Receivers")]
//    public class UpdateVehicleReceiverTests
//    {
//        private readonly Mock<IWriteVehicleRepository> _writeRepo;
//        private readonly Mock<IReadVehicleRepository> _readRepo;
//        private readonly Mock<ILogger<UpdateVehicleReceiver>> _logger;

//        public UpdateVehicleReceiverTests()
//        {
//            _writeRepo = new Mock<IWriteVehicleRepository>();
//            _readRepo = new Mock<IReadVehicleRepository>();
//            _logger = new Mock<ILogger<UpdateVehicleReceiver>>();
//        }

//        [Fact(DisplayName = "UpdateVehicle - Deve retornar erro quando veículo não existe")]
//        [Trait("Operation", "UpdateVehicle")]
//        public void Deve_retornar_erro_quando_veiculo_nao_existe()
//        {
//            // Arrange
//            _readRepo.Setup(r => r.FindById(1)).Returns((VehicleDTO?)null!);
//            var receiver = new UpdateVehicleReceiver(_writeRepo.Object, _readRepo.Object, _logger.Object);

//            var command = new UpdateVehicleCommand
//            {
//                Id = 1,
//                Name = "Teste",
//                Color = "Branco",
//                ModelYear = 2020,
//                CategoryId = 1,
//                Price = 100,
//                Type = EVehicleType.Car
//            };

//            // Act
//            var result = receiver.Action(command);

//            // Assert
//            result.Success.Should().BeFalse();
//            result.Message.Should().Contain("Falha");
//            _writeRepo.Verify(r => r.UpdateVehicle(It.IsAny<VehicleEntity>()), Times.Never);
//        }

//        [Fact(DisplayName = "UpdateVehicle - Deve atualizar veículo quando dados válidos")]
//        [Trait("Operation", "UpdateVehicle")]
//        public void Deve_atualizar_veiculo_quando_dados_validos()
//        {
//            // Arrange
//            var existingVehicle = new VehicleEntity(1, "Old Name", "Preto", 2019, 1, 5000, EVehicleType.Car);
//            _readRepo.Setup(r => r.FindById(1)).Returns(existingVehicle.ToDto);

//            var receiver = new UpdateVehicleReceiver(_writeRepo.Object, _readRepo.Object, _logger.Object);

//            var command = new UpdateVehicleCommand
//            {
//                Id = 1,
//                Name = "Carro Atualizado",
//                Color = "Azul",
//                ModelYear = 2021,
//                CategoryId = 1,
//                Price = 7000,
//                Type = EVehicleType.Car
//            };

//            // Act
//            var result = receiver.Action(command);

//            // Assert
//            result.Success.Should().BeTrue();
//            result.Data.Should().NotBeNull();
//            result.Data!.Name.Should().Be("Carro Atualizado");
//            result.Data.Color.Should().Be("Azul");
//            _writeRepo.Verify(r => r.UpdateVehicle(It.IsAny<VehicleEntity>()), Times.Once);
//        }

//        [Fact(DisplayName = "UpdateVehicle - Deve retornar erro quando veículo inválido")]
//        [Trait("Operation", "UpdateVehicle")]
//        public void Deve_retornar_erro_quando_veiculo_invalido()
//        {
//            // Arrange
//            var existingVehicle = new VehicleEntity(1, "X", "", 1900, 0, -1, EVehicleType.Car);
//            _readRepo.Setup(r => r.FindById(1)).Returns(existingVehicle.ToDto);

//            var receiver = new UpdateVehicleReceiver(_writeRepo.Object, _readRepo.Object, _logger.Object);

//            var command = new UpdateVehicleCommand
//            {
//                Id = 1,
//                Name = "",
//                Color = "",
//                ModelYear = 1800,
//                CategoryId = 0,
//                Price = -10,
//                Type = EVehicleType.Car
//            };

//            // Act
//            var result = receiver.Action(command);

//            // Assert
//            result.Success.Should().BeFalse();
//            result.Message.Should().Contain("Falha ao atualizar veículo");
//            _writeRepo.Verify(r => r.UpdateVehicle(It.IsAny<VehicleEntity>()), Times.Never);
//        }

//        [Fact(DisplayName = "UpdateVehicle - Deve atualizar apenas nome e cor")]
//        [Trait("Operation", "UpdateVehicle")]
//        public void Deve_atualizar_apenas_nome_e_cor()
//        {
//            // Arrange
//            var existingVehicle = new VehicleEntity(1, "Nome Antigo", "Vermelho", 2020, 1, 50000m, EVehicleType.Car);
//            _readRepo.Setup(r => r.FindById(1)).Returns(existingVehicle.ToDto);

//            var receiver = new UpdateVehicleReceiver(_writeRepo.Object, _readRepo.Object, _logger.Object);

//            var command = new UpdateVehicleCommand
//            {
//                Id = 1,
//                Name = "Novo Nome",
//                Color = "Azul",
//                ModelYear = 2020,
//                CategoryId = 1,
//                Price = 50000m,
//                Type = EVehicleType.Car
//            };

//            // Act
//            var result = receiver.Action(command);

//            // Assert
//            result.Success.Should().BeTrue();
//            result.Data!.Name.Should().Be("Novo Nome");
//            result.Data.Color.Should().Be("Azul");
//            result.Data.ModelYear.Should().Be(2020);
//            result.Data.Price.Should().Be(53000.00M);
//            _writeRepo.Verify(r => r.UpdateVehicle(It.IsAny<VehicleEntity>()), Times.Once);
//        }
//    }
//}