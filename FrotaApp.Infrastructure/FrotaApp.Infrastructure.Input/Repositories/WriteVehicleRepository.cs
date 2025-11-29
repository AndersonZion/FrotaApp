using System.Data;
using FrotaApp.Application.Input.Repositories;
using FrotaApp.Domain.Entities;
using FrotaApp.Infrastructure.Input.Queries;
using Dapper;
using FrotaApp.Infrastructure.Shared.Factory;

namespace FrotaApp.Infrastructure.Input.Repositories
{
    public class WriteVehicleRepository : IWriteVehicleRepository
    {

        // ✅ Construtor vazio - não precisa injetar SqlFactory
        public WriteVehicleRepository() { }


        public void DeleteVehicle(VehicleEntity vehicle)
        {
            using var session = new DbSession();
            var query = new VehicleQuery().DeleteVehicleQuery(vehicle);

            session.Execute(query.Query, query.Parameters);
        }


        public int InsertVehicle(VehicleEntity vehicle)
        {
            using var session = new DbSession();
            var query = new VehicleQuery().InsertVehicleQuery(vehicle);

            // ✅ SEM try-catch - deixa exception subir
            // ✅ Retorna o ID do veículo inserido
            var id = session.ExecuteScalar<int>(query.Query, query.Parameters);
           // vehicle.SetId(id); // ✅ Atualiza o ID na entity
            return id;
        }

        public void UpdateVehicle(VehicleEntity vehicle)
        {
            using var session = new DbSession();
            var query = new VehicleQuery().UpdateVehicleQuery(vehicle);

            // Executa comando UPDATE
            session.Execute(query.Query, query.Parameters);
        }
    }
}