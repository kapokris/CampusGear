using CampusGear.Web.Models;

namespace CampusGear.Web.Services
{
    // What the maintenance pages can ask the CampusGear API to do.
    public interface IMaintenanceApiService
    {
        Task<List<MaintenanceRecordDto>> GetAllAsync();

        // null when the record does not exist
        Task<MaintenanceRecordDto?> GetByIdAsync(int id);

        // The equipment list for the dropdown on the Create page
        Task<List<EquipmentDto>> GetEquipmentAsync();

        Task<BookingApiResult> CreateAsync(int equipmentId, string description);

        Task<BookingApiResult> UpdateAsync(int id, string description);

        Task<BookingApiResult> CompleteAsync(int id);

        Task<BookingApiResult> DeleteAsync(int id);
    }
}
