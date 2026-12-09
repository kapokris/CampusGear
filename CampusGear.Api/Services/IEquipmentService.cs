using CampusGear.Api.Dtos;

namespace CampusGear.Api.Services
{
    public interface IEquipmentService
    {
        Task<List<EquipmentDto>> GetEquipmentAsync(string? search, int? categoryId, bool? available);
        Task<EquipmentDto?> GetEquipmentByIdAsync(int id);
    }
}
