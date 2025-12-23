
using FrotaApp.Application.Shared.Interfaces;
using FrotaApp.Domain.Enums;

namespace FrotaApp.Application.Input.Commands.VehicleContext
{
    public sealed record VehicleCommand : ICommand
    {
        public string Name { get; set; }
        public string Color { get; set; }
        public int ModelYear { get; set; }
        public int CategoryId { get; set; }
        public decimal Price { get; set; }
        public EVehicleType Type { get; set; }
    }
}