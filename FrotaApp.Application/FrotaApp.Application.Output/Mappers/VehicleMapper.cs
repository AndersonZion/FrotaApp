using FrotaApp.Application.Output.DTOs;
using FrotaApp.Domain.Entities;
using FrotaApp.Domain.Enums;

namespace FrotaApp.Application.Output.Mappers
{
    /// <summary>
    /// Classe responsável por mapear entidades VehicleEntity para DTOs.
    /// </summary>
    public static class VehicleMapper
    {
        /// <summary>
        /// Converte uma entidade VehicleEntity em VehicleDTO.
        /// </summary>
        public static VehicleDTO ToDto(this VehicleEntity entity)
        {
            if (entity == null)
                return null!;

            return new VehicleDTO
            {
                Id = entity.Id,
                Name = entity.Name,
                Color = entity.Color,
                ModelYear = entity.ModelYear,
                CategoryId = (int)entity.Category,
                Price = entity.Price,
                Type = (int)entity.Type,
                CategoryName = entity.Type.ToString(),
                CreatedOn = entity.CreatedOn,
                 Mileage = entity.Mileage
    };
        }

        /// <summary>
        /// Converte lista de VehicleEntity para lista de VehicleDTO.
        /// </summary>
        public static List<VehicleDTO> ToDtoList(this IEnumerable<VehicleEntity> entities)
        {
            return entities?
                .Where(e => e != null)
                .Select(e => e.ToDto())
                .ToList()
                ?? [];
        }

        /// <summary>
        /// Converte um VehicleDTO em VehicleEntity.
        /// </summary>
        public static VehicleEntity ToEntity(this VehicleDTO dto)
        {
            if (dto == null)
                return null!;

            // Usa o construtor existente
            var entity = new VehicleEntity(
               dto.Id > 0 ? dto.Id : 0,
               dto.Name ?? string.Empty,
                dto.Color ?? string.Empty,
                dto.ModelYear,
               (EVehicleCategory)dto.CategoryId,
                dto.Price,
                (EVehicleType)dto.Type,
                 dto.Mileage
            );

         
            return entity;
        }

        /// <summary>
        /// Converte lista de DTO para lista de entidades.
        /// </summary>
        public static List<VehicleEntity> ToEntityList(this IEnumerable<VehicleDTO> dtos)
        {
            return dtos?
                .Where(d => d != null)
                .Select(d => d.ToEntity())
                .ToList()
                ?? [];
        }
    }
}
