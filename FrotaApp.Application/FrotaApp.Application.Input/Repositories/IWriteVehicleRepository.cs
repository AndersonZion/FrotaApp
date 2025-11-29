using FrotaApp.Domain.Entities;

namespace FrotaApp.Application.Input.Repositories
{
    public interface IWriteVehicleRepository
    {
        int InsertVehicle(VehicleEntity vehicle);
        void DeleteVehicle(VehicleEntity vehicle);
        void UpdateVehicle(VehicleEntity entity);


    }
}