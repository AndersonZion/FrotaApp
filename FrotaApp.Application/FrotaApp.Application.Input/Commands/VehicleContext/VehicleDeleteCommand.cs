

using FrotaApp.Application.Shared.Interfaces;

namespace FrotaApp.Application.Input.Commands.VehicleContext
{
    public class DeleteVehicleCommand(int id) : ICommand
    {
        public int Id { get; set; } = id;
    }
}