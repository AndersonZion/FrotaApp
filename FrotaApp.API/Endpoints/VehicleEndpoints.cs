using FrotaApp.Application.Input.Commands.VehicleContext;
using FrotaApp.Application.Input.Receivers;
using FrotaApp.Application.Output.Commands.VehicleContext;
using FrotaApp.Application.Output.Receivers;
using FrotaApp.Application.Output.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FrotaApp.API.Endpoints
{
    public static class VehicleEndpoints
    {
        private const string Pattern = "/{id:int}";

        public static void MapVehicleEndpoints(this IEndpointRouteBuilder app)
        {

            var vehicles = app.MapGroup("/vehicles").WithTags("Vehicles");

       

            #region ENDPOINTS DE LEITURA

            // ======================================================
            // GET: /vehicles 
            // ======================================================

            vehicles.MapGet("/getall", ([FromServices] IReadVehicleRepository repository) =>
            {
                var response = repository.GetVehicles();

              
                return Results.Ok(new
                {
                    success = true,
                    message = "Veículos retornados com sucesso",
                    data = response
                });
            });

            // ======================================================
            // GET: /vehicles/{id}
            // ======================================================

            vehicles.MapGet(Pattern, (
                int id,
                [FromServices] IReadVehicleRepository repository) =>
            {
                var response = repository.FindById(id);
                return response is null
                    ? Results.NotFound(new { success = false, message = "Veículo não encontrado" })
                    : Results.Ok(new { success = true, data = response });
            });


            // ======================================================
            // GET: /vehicles/category/{categoryId}
            // ======================================================

            vehicles.MapGet("/category/{categoryId:int}", (
                 int categoryId,
                [FromServices] IReadVehicleRepository repository) =>
            {
                var response = repository.FindByCategoryId(categoryId);
                return Results.Ok(new
                {
                    success = true,
                    message = "Veículos por categoria retornados com sucesso",
                    data = response
                });
            });
            #endregion


            #region ENDPOINT DE PAGINAÇÃO 

            // ======================================================
            // ENDPOINT DE PAGINAÇÃO DIRETA DO REPOSITÓRIO
            // ======================================================

            vehicles.MapGet("/", (
                [FromServices] IReadVehicleRepository repository,
                [FromQuery] int pageIndex = 1,
                [FromQuery] int pageSize = 10) =>
            {
                var response = repository.GetVehiclesPagedResponse(pageIndex, pageSize);
                return Results.Ok(response);
            });

            // ======================================================
            // ENDPOINT DE PAGINAÇÃO USANDO RECEIVER (CQRS-style)
            // ======================================================

            vehicles.MapGet("/paged", (
                [FromServices] GetVehiclesPagedReceiver receiver,
                [FromQuery] int pageIndex = 1,
                [FromQuery] int pageSize = 10,
                [FromQuery] string? search = null,
                [FromQuery] int? categoryId = null
            ) =>
            {
                if (pageIndex <= 0 || pageSize <= 0)
                    return Results.BadRequest(new { message = "Parâmetros de paginação inválidos." });

                var command = new GetVehiclesPagedCommand(pageIndex, pageSize)
                {
                    Search = search,
                    CategoryId = categoryId
                };

                var response = receiver.Action(command);
                return Results.Ok(response);
            });

            #endregion


            #region ENDPOINT DE INSERÇÃO
            // ======================================================
            // POST: /vehicles
            // ======================================================
            vehicles.MapPost("/", (
                [FromServices] InsertVehicleReceiver receiver,
                [FromBody] VehicleCommand command,
                ILoggerFactory loggerFactory) =>
            {
                var logger = loggerFactory.CreateLogger("VehicleInsert");
                var response = receiver.Action(command);

                if (!response.Success)
                {
                    logger.LogWarning("Falha ao inserir veículo: {Message}", response.Message);
                    return Results.BadRequest(response);
                }

                return Results.Ok(response);
            });

            // ======================================================
            // DELETE: /vehicles/{id}
            // ======================================================
            vehicles.MapDelete(Pattern, (
                int id,
                [FromServices] DeleteVehicleReceiver receiver) =>
            {
                var command = new DeleteVehicleCommand(id);
                var response = receiver.Action(command);

                return response.Success
                    ? Results.Ok(response)
                    : Results.BadRequest(response);
            });




            // ======================================================
            // UPDATE: /vehicles/{id}
            // ======================================================
            vehicles.MapPut(Pattern, (
                 int id,
                [FromServices] UpdateVehicleReceiver receiver,
                [FromBody] UpdateVehicleCommand command,
                ILoggerFactory loggerFactory) =>
            {
                var logger = loggerFactory.CreateLogger("VehicleUpdate");

                var response = receiver.Action(command);

                if (!response.Success)
                {
                    logger.LogWarning("Falha ao atualizar veículo: {Message}", response.Message);
                    return Results.BadRequest(response);
                }

                return Results.Ok(response);
            });


            #endregion



        }
    }
}
