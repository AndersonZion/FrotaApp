using Dapper;
using FrotaApp.Infrastructure.Shared.Shared;
using System.Text;

namespace FrotaApp.Infrastructure.Output.Queries
{
    public class VehicleQueries : BaseQuery
    {
        public QueryModel GetAllVehicle()
        {
            Table = Map.GetVehicleTable();
            InnerTable = Map.GetVehicleCategoryTable();

            Query = $@"
                SELECT 
                    V.[ID],
                    V.[CL_NAME] AS [Name],
                    V.[CL_COLOR] AS [Color],
                    V.[CL_MODEL_YEAR] AS [ModelYear],
                    V.[CL_CATEGORY_ID] AS [CategoryId],
                    V.[CL_PRICE] AS [Price],
                    V.[CL_TYPE] AS [Type],
                    C.[CL_NAME] AS [CategoryName],
                    V.[CL_CREATED_ON] AS [CreatedOn]
                FROM {Table} AS V
                INNER JOIN {InnerTable} AS C 
                    ON V.[CL_CATEGORY_ID] = C.[ID];";

            return new QueryModel(Query, null);
        }

        public QueryModel GetVehicleById(int id)
        {
            Table = Map.GetVehicleTable();
            InnerTable = Map.GetVehicleCategoryTable();

            Query = $@"
                SELECT 
                    V.[ID],
                    V.[CL_NAME] AS [Name],
                    V.[CL_COLOR] AS [Color],
                    V.[CL_MODEL_YEAR] AS [ModelYear],
                    V.[CL_CATEGORY_ID] AS [CategoryId],
                    V.[CL_PRICE] AS [Price],
                    V.[CL_TYPE] AS [Type],
                    C.[CL_NAME] AS [CategoryName],
                    V.[CL_CREATED_ON] AS [CreatedOn]
                FROM {Table} AS V
                INNER JOIN {InnerTable} AS C 
                    ON V.[CL_CATEGORY_ID] = C.[ID]
                WHERE V.[ID] = @VehicleId;";

            Parameters = new { VehicleId = id };
            return new QueryModel(Query, Parameters);
        }

        public QueryModel GetVehiclesByCategoryId(int categoryId)
        {
            Table = Map.GetVehicleTable();
            InnerTable = Map.GetVehicleCategoryTable();

            Query = $@"
                SELECT 
                    V.[ID],
                    V.[CL_NAME] AS [Name],
                    V.[CL_COLOR] AS [Color],
                    V.[CL_MODEL_YEAR] AS [ModelYear],
                    V.[CL_CATEGORY_ID] AS [CategoryId],
                    V.[CL_PRICE] AS [Price],
                    V.[CL_TYPE] AS [Type],
                    C.[CL_NAME] AS [CategoryName],
                    V.[CL_CREATED_ON] AS [CreatedOn]
                FROM {Table} AS V
                INNER JOIN {InnerTable} AS C 
                    ON V.[CL_CATEGORY_ID] = C.[ID]
                WHERE V.[CL_CATEGORY_ID] = @CategoryId;";

            Parameters = new { CategoryId = categoryId };
            return new QueryModel(Query, Parameters);
        }

        // ✅ Método paginado e com filtro por nome e categoria


        public (string Query, object Parameters) GetVehiclesPaged(int pageIndex, int pageSize, string search = null, int? categoryId = null)
        {
            var offset = (pageIndex - 1) * pageSize;

           Query = $@"
                SELECT 
                    V.ID AS Id,
                    V.CL_NAME AS Name,
                    V.CL_COLOR AS Color,
                    V.CL_MODEL_YEAR AS ModelYear,
                    V.CL_CATEGORY_ID AS CategoryId,
                    V.CL_PRICE AS Price,
                    V.CL_TYPE AS Type,
                    V.CL_CREATED_ON AS CreatedOn,
                    C.CL_NAME AS CategoryName
                FROM {Map.GetVehicleTable()} V
                INNER JOIN {Map.GetVehicleCategoryTable()} C ON V.CL_CATEGORY_ID = C.ID
                WHERE ( @Search IS NULL OR V.CL_NAME LIKE '%' + @Search + '%' )
                  AND ( @CategoryId IS NULL OR V.CL_CATEGORY_ID = @CategoryId )
                ORDER BY V.CL_CREATED_ON DESC
                OFFSET @Offset ROWS
                FETCH NEXT @PageSize ROWS ONLY;
            ";

            var parameters = new
            {
                Search = search,
                CategoryId = categoryId,
                Offset = offset,
                PageSize = pageSize
            };

            return (Query, parameters);
        }


        // ✅ Contagem total para paginação
        public (string Query, object Parameters) GetTotalVehiclesCount(string? search = null, int? categoryId = null)
        {
            Query = $@"
                SELECT COUNT(*)
                FROM {Map.GetVehicleTable()} V
                WHERE ( @Search IS NULL OR V.CL_NAME LIKE '%' + @Search + '%' )
                  AND ( @CategoryId IS NULL OR V.CL_CATEGORY_ID = @CategoryId );
            ";

            var parameters = new
            {
                Search = search,
                CategoryId = categoryId
            };

            return (Query, parameters);
        }

    }
}

