using FluentAssertions;
using FrotaApp.Domain.Entities;
using FrotaApp.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FrotaApp.Tests.Domain.Entities;
public class VehicleEntityTests
{
    [Fact]
    public void Constructor_WithValidData_ShouldCreateVehicleWithoutNotifications()
    {
        // Arrange
        var id = new Random().Next(1000, 10000);

        // Act
        var vehicle = new VehicleEntity(
            id: id,
            name: "Toyota Corolla",
            color: "Prata",
            modelYear: 2023,
            category: EVehicleCategory.Popular,
            price: 120000.50m,
            type: EVehicleType.Car,
            mileage: 15000.75m
        );

       

        // Não deve ter notificações de erro
        vehicle.Notifications.Should().BeEmpty();
    }

}
