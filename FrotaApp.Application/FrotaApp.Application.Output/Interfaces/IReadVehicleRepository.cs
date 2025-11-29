using FrotaApp.Application.Output.DTOs;
using FrotaApp.Application.Shared.Response;
using FrotaApp.Domain.Entities;

namespace FrotaApp.Application.Output.Interfaces;
public interface IReadVehicleRepository
{
    IEnumerable<VehicleDTO> GetVehicles();
    VehicleDTO FindById(int id);
    IEnumerable<VehicleDTO> FindByCategoryId(int categoryId);

    // ✅ Novos métodos para paginação
    IEnumerable<VehicleEntity> GetVehiclesPaged(int pageIndex, int pageSize);
    int GetTotalCount();

    // ✅ Método que retorna resposta paginada completa
    PagedApiResponse<VehicleEntity> GetVehiclesPagedResponse(int pageIndex,int pageSize, string? search = null, int? categoryId = null);
}

