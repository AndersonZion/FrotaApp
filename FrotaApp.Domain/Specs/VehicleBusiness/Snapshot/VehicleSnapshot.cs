using FrotaApp.Domain.Entities;

namespace FrotaApp.Domain.Specs.VehicleBusiness.Snapshot
{
    /// <summary>
    /// Snapshot do estado do veículo para tracking
    /// </summary>
    public record VehicleSnapshot
    {
        public int Id { get; }
        public string Name { get; }
        public decimal Price { get; }
        public decimal Mileage { get; }
        public DateTime CapturedAt { get; }

        public VehicleSnapshot(VehicleEntity vehicle)
        {
            Id = vehicle.Id;
            Name = vehicle.Name;
            Price = vehicle.Price;
            Mileage = vehicle.Mileage;
            CapturedAt = DateTime.UtcNow;
        }

        public VehicleSnapshot(int id, string name, decimal price, decimal mileage, DateTime capturedAt)
        {
            Id = id;
            Name = name;
            Price = price;
            Mileage = mileage;
            CapturedAt = capturedAt;
        }

        public override string ToString()
            => $"[Snapshot] Id: {Id}, Name: {Name}, Price: {Price:C}, Mileage: {Mileage}km";
    }
}