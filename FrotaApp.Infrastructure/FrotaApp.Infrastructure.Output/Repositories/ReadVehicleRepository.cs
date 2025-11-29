
using FrotaApp.Application.Output.DTOs;
using FrotaApp.Application.Output.Interfaces;
using FrotaApp.Application.Shared.Response;
using FrotaApp.Domain.Entities;
using FrotaApp.Infrastructure.Output.Queries;
using FrotaApp.Infrastructure.Shared.Factory;

namespace FrotaApp.Infrastructure.Output.Repositories
{
    public class ReadVehicleRepository : IReadVehicleRepository
    {
        public ReadVehicleRepository() { }

        public IEnumerable<VehicleDTO> FindByCategoryId(int categoryId)
        {
            using var session = new DbSession();
            var query = new VehicleQueries().GetVehiclesByCategoryId(categoryId);
            return session.Query<VehicleDTO>(query.Query, query.Parameters);
        }

        public VehicleDTO FindById(int id)
        {
            using var session = new DbSession();
            var query = new VehicleQueries().GetVehicleById(id);
            return session.QueryFirstOrDefault<VehicleDTO>(query.Query, query.Parameters);
        }

        public IEnumerable<VehicleDTO> GetVehicles()
        {
            using var session = new DbSession();
            var query = new VehicleQueries().GetAllVehicle();
            return session.Query<VehicleDTO>(query.Query, query.Parameters);
        }

        public IEnumerable<VehicleEntity> GetVehiclesPaged(int pageIndex, int pageSize)
        {
            using var session = new DbSession();
            var query = new VehicleQueries().GetVehiclesPaged(pageIndex, pageSize);
            return session.Query<VehicleEntity>(query.Query, query.Parameters);
        }

        public int GetTotalCount()
        {
            using var session = new DbSession();
            var query = new VehicleQueries().GetTotalVehiclesCount();
            return session.ExecuteScalar<int>(query.Query, query.Parameters);
        }

        public PagedApiResponse<VehicleEntity> GetVehiclesPagedResponse(
            int pageIndex,
            int pageSize,
            string? search = null,
            int? categoryId = null)
        {
            using var session = new DbSession();

            var (query, parameters) = new VehicleQueries().GetVehiclesPaged(pageIndex, pageSize, search, categoryId);
            var countQuery = new VehicleQueries().GetTotalVehiclesCount(search, categoryId);

            var vehicles = session.Query<VehicleEntity>(query, parameters).ToList();
            var totalCount = session.ExecuteScalar<int>(countQuery.Query, countQuery.Parameters);

            return PagedApiResponse<VehicleEntity>.Create(
                vehicles, totalCount, pageIndex, pageSize,
                "Veículos filtrados e paginados retornados com sucesso"
            );
        }

      
    }
}
