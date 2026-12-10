using CampusGear.Api.Dtos;
using CampusGear.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CampusGear.Api.Services
{
    // Ravneet's maintenance logging rules (from her MaintenanceRecordController), moved into the API:
    // - only an available item can go in for maintenance, and it becomes unavailable
    // - completing a record makes the item available again
    // - a record can only be deleted once it's completed
    public class MaintenanceService : IMaintenanceService
    {
        private readonly AppDbContext _db;

        public MaintenanceService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<MaintenanceRecordDto>> GetAllAsync()
        {
            var records = await _db.MaintenanceRecords
                .Include(m => m.Equipment)
                .OrderBy(m => m.CompletedAt != null)      // open records first
                .ThenByDescending(m => m.StartedAt)
                .ToListAsync();

            return records.Select(ToDto).ToList();
        }

        public async Task<MaintenanceRecordDto?> GetByIdAsync(int id)
        {
            var record = await FindAsync(id);
            return record == null ? null : ToDto(record);
        }

        public async Task<ServiceResult<MaintenanceRecordDto>> CreateAsync(CreateMaintenanceRequest request)
        {
            var equipment = await _db.Equipments.FindAsync(request.EquipmentId);
            if (equipment == null)
                return ServiceResult<MaintenanceRecordDto>.NotFound("Equipment not found.");

            if (!equipment.IsAvailable)
                return ServiceResult<MaintenanceRecordDto>.BadRequest(
                    $"{equipment.EquipmentName} is not available, so it can't be logged for maintenance.");

            var record = new MaintenanceRecord
            {
                EquipmentId = equipment.EquipmentId,
                Description = request.Description.Trim(),
                StartedAt = DateTime.Now,
                CompletedAt = null,
                Equipment = equipment
            };

            equipment.IsAvailable = false;
            _db.MaintenanceRecords.Add(record);
            await _db.SaveChangesAsync();

            return ServiceResult<MaintenanceRecordDto>.Ok(ToDto(record));
        }

        public async Task<ServiceResult<MaintenanceRecordDto>> UpdateAsync(int id, UpdateMaintenanceRequest request)
        {
            var record = await FindAsync(id);
            if (record == null)
                return ServiceResult<MaintenanceRecordDto>.NotFound("Maintenance record not found.");

            record.Description = request.Description.Trim();
            await _db.SaveChangesAsync();

            return ServiceResult<MaintenanceRecordDto>.Ok(ToDto(record));
        }

        public async Task<ServiceResult<MaintenanceRecordDto>> CompleteAsync(int id)
        {
            var record = await FindAsync(id);
            if (record == null)
                return ServiceResult<MaintenanceRecordDto>.NotFound("Maintenance record not found.");

            if (record.CompletedAt != null)
                return ServiceResult<MaintenanceRecordDto>.BadRequest("This maintenance is already completed.");

            record.CompletedAt = DateTime.Now;
            if (record.Equipment != null)
                record.Equipment.IsAvailable = true;

            await _db.SaveChangesAsync();

            return ServiceResult<MaintenanceRecordDto>.Ok(ToDto(record));
        }

        public async Task<ServiceResult<MaintenanceRecordDto>> DeleteAsync(int id)
        {
            var record = await FindAsync(id);
            if (record == null)
                return ServiceResult<MaintenanceRecordDto>.NotFound("Maintenance record not found.");

            if (record.CompletedAt == null)
                return ServiceResult<MaintenanceRecordDto>.BadRequest("Complete maintenance before deleting the record.");

            var dto = ToDto(record);
            _db.MaintenanceRecords.Remove(record);
            await _db.SaveChangesAsync();

            return ServiceResult<MaintenanceRecordDto>.Ok(dto);
        }

        private Task<MaintenanceRecord?> FindAsync(int id)
        {
            return _db.MaintenanceRecords
                .Include(m => m.Equipment)
                .FirstOrDefaultAsync(m => m.MaintenanceRecordId == id);
        }

        private static MaintenanceRecordDto ToDto(MaintenanceRecord m) => new MaintenanceRecordDto
        {
            MaintenanceRecordId = m.MaintenanceRecordId,
            EquipmentId = m.EquipmentId,
            EquipmentName = m.Equipment?.EquipmentName ?? string.Empty,
            Description = m.Description,
            StartedAt = m.StartedAt,
            CompletedAt = m.CompletedAt,
            IsCompleted = m.CompletedAt != null
        };
    }
}
