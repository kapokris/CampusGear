using CampusGear.Api.Dtos;

namespace CampusGear.Api.Services
{
    public interface IMaintenanceService
    {
        Task<List<MaintenanceRecordDto>> GetAllAsync();
        Task<MaintenanceRecordDto?> GetByIdAsync(int id);
        Task<ServiceResult<MaintenanceRecordDto>> CreateAsync(CreateMaintenanceRequest request);
        Task<ServiceResult<MaintenanceRecordDto>> UpdateAsync(int id, UpdateMaintenanceRequest request);
        Task<ServiceResult<MaintenanceRecordDto>> CompleteAsync(int id);
        Task<ServiceResult<MaintenanceRecordDto>> DeleteAsync(int id);
    }
}
