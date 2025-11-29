using FrotaApp.Infrastructure.Shared.Shared;
using FrotaApp.Domain.Entities;

namespace FrotaApp.Infrastructure.Input.Queries
{
    public class VehicleQuery : BaseQuery
    {
        public QueryModel InsertVehicleQuery(VehicleEntity vehicle)
        {
            this.Table = Map.GetVehicleTable();
            this.Query = $@"
            INSERT INTO {this.Table}
            VALUES
            (
                @Name,
                @Color,
                @ModelYear,
                @CategoryId,
                @Price,
                @Type,
                @CreatedOn
            );
                SELECT SCOPE_IDENTITY(); -- ✅ RETORNA O ID INSERIDO
            ";

            this.Parameters = new
            {
                Name = vehicle.Name,
                Color = vehicle.Color,
                ModelYear = vehicle.ModelYear,
                CategoryId = vehicle.CategoryId,
                Price = vehicle.Price,
                Type = (int)vehicle.Type,
                CreatedOn = vehicle.CreatedOn
            };

            return new QueryModel(this.Query, this.Parameters);
        }


        // ============================================
        //  DELETE VEHICLE
        // ============================================
        public QueryModel DeleteVehicleQuery(VehicleEntity vehicle)
        {
            this.Table = Map.GetVehicleTable();
            this.Query = $@"
            DELETE FROM {this.Table}
            WHERE Id = @Id;
            ";

            this.Parameters = new
            {
                vehicle.Id
            };

            return new QueryModel(this.Query, this.Parameters);
        }

        // ============================================
        // ✅ UPDATE VEHICLE
        // ============================================
        public QueryModel UpdateVehicleQuery(VehicleEntity vehicle)
        {
            this.Table = Map.GetVehicleTable();
            this.Query = $@"
                UPDATE {this.Table}
                SET
                    CL_NAME        = @Name,
                    CL_COLOR       = @Color,
                    CL_MODEL_YEAR  = @ModelYear,
                    CL_CATEGORY_ID = @CategoryId,
                    CL_PRICE       = @Price,
                    CL_TYPE        = @Type
                WHERE Id = @Id;
                ";

            this.Parameters = new
            {
                Id = vehicle.Id,
                Name = vehicle.Name,
                Color = vehicle.Color,
                ModelYear = vehicle.ModelYear,
                CategoryId = vehicle.CategoryId,
                Price = vehicle.Price,
                Type = (int)vehicle.Type,
            };

            return new QueryModel(this.Query, this.Parameters);
        }


    }
}