

using FrotaApp.Application.Shared.Interfaces;

namespace FrotaApp.Application.Input.Commands.VehicleContext
{
    public sealed record DeleteVehicleCommand(int id) : ICommand
    {
        public int Id { get; set; } = id;
    }
}