using FrotaApp.Application.Output.Commands.VehicleContext;
using FrotaApp.Application.Output.DTOs;
using FrotaApp.Application.Output.Interfaces;
using FrotaApp.Application.Output.Mappers;
using FrotaApp.Application.Output.Receivers.Interfaces;
using FrotaApp.Application.Shared.Response;
//using FrotaApp.Domain.Entities;

namespace FrotaApp.Application.Output.Receivers
{
    public class GetVehiclesPagedReceiver(IReadVehicleRepository repository) : IOutputReceiver<GetVehiclesPagedCommand, PagedApiResponse<VehicleDTO>>
    {
        private readonly IReadVehicleRepository _repository = repository;

        public PagedApiResponse<VehicleDTO> Action(GetVehiclesPagedCommand command)
        {
            try
            {
                var response = _repository.GetVehiclesPagedResponse(
                    command.PageIndex,
                    command.PageSize,
                    command.Search,
                    command.CategoryId
                );

                var dtoList = response.Data.ToDtoList();

                var dtoResponse = PagedApiResponse<VehicleDTO>.Create(
                    dtoList,
                    response.TotalCount,
                    command.PageIndex,
                    command.PageSize,
                    response.Message
                );


                return dtoResponse;

                // ✅ Apenas uma linha!
               //return response.Map(entity => entity.ToDto());



            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);

                return PagedApiResponse<VehicleDTO>.Create(
                    [],
                    0,
                    command.PageIndex,
                    command.PageSize,
                    "Erro ao buscar veículos paginados"
                );
            }
        }
    }
}
