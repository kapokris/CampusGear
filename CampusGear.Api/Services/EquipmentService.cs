using CampusGear.Api.Dtos;
using CampusGear.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CampusGear.Api.Services
{
    public class EquipmentService : IEquipmentService
    {
        private readonly AppDbContext _db;

        public EquipmentService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<EquipmentDto>> GetEquipmentAsync(string? search, int? categoryId, bool? available)
        {
            var query = _db.Equipments.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(e => e.EquipmentName.Contains(search));

            if (categoryId != null)
                query = query.Where(e => e.CategoryId == categoryId);

            if (available != null)
                query = query.Where(e => e.IsAvailable == available);

            return await query
                .OrderBy(e => e.EquipmentName)
                .Select(e => new EquipmentDto
                {
                    EquipmentId = e.EquipmentId,
                    EquipmentName = e.EquipmentName,
                    CategoryId = e.CategoryId,
                    CategoryName = e.Category!.CategoryName,
                    Description = e.Description,
                    Location = e.Location,
                    Condition = e.Condition,
                    IsAvailable = e.IsAvailable
                })
                .ToListAsync();
        }

        public async Task<EquipmentDto?> GetEquipmentByIdAsync(int id)
        {
            return await _db.Equipments
                .Where(e => e.EquipmentId == id)
                .Select(e => new EquipmentDto
                {
                    EquipmentId = e.EquipmentId,
                    EquipmentName = e.EquipmentName,
                    CategoryId = e.CategoryId,
                    CategoryName = e.Category!.CategoryName,
                    Description = e.Description,
                    Location = e.Location,
                    Condition = e.Condition,
                    IsAvailable = e.IsAvailable
                })
                .FirstOrDefaultAsync();
        }
    }
}
