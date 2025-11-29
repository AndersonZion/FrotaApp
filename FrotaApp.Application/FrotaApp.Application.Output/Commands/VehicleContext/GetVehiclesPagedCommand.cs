

using FrotaApp.Application.Shared.Interfaces;

namespace FrotaApp.Application.Output.Commands.VehicleContext
{
    public class GetVehiclesPagedCommand :ICommand
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? Search { get; set; }
        public int? CategoryId { get; set; }

        public GetVehiclesPagedCommand() { }

        public GetVehiclesPagedCommand(int pageIndex, int pageSize, string? search = null, int? categoryId = null)
        {
            PageIndex = pageIndex;
            PageSize = pageSize;
            Search = search;
            CategoryId = categoryId;
        }
    }
}
