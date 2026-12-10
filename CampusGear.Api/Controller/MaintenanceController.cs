using CampusGear.Api.Dtos;
using CampusGear.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace CampusGear.Api.Controller
{
    // Maintenance logging for staff. Rules live in IMaintenanceService.
    [Route("api/[controller]")]
    [ApiController]
    public class MaintenanceController : ControllerBase
    {
        private readonly IMaintenanceService _maintenance;

        public MaintenanceController(IMaintenanceService maintenance)
        {
            _maintenance = maintenance;
        }

        // GET api/maintenance
        [HttpGet]
        public async Task<ActionResult<List<MaintenanceRecordDto>>> GetAll()
        {
            return await _maintenance.GetAllAsync();
        }

        // GET api/maintenance/5
        [HttpGet("{id}")]
        public async Task<ActionResult<MaintenanceRecordDto>> GetById(int id)
        {
            var record = await _maintenance.GetByIdAsync(id);
            if (record == null)
                return NotFound();

            return record;
        }

        // POST api/maintenance   body: { "equipmentId": 1, "description": "Cracked screen" }
        [HttpPost]
        public async Task<ActionResult<MaintenanceRecordDto>> Create(CreateMaintenanceRequest request)
        {
            var result = await _maintenance.CreateAsync(request);
            if (!result.Succeeded)
                return ToErrorResponse(result);

            return CreatedAtAction(nameof(GetById), new { id = result.Value!.MaintenanceRecordId }, result.Value);
        }

        // PUT api/maintenance/5   body: { "description": "..." }
        [HttpPut("{id}")]
        public async Task<ActionResult<MaintenanceRecordDto>> Update(int id, UpdateMaintenanceRequest request)
        {
            return ToResponse(await _maintenance.UpdateAsync(id, request));
        }

        // PUT api/maintenance/5/complete
        [HttpPut("{id}/complete")]
        public async Task<ActionResult<MaintenanceRecordDto>> Complete(int id)
        {
            return ToResponse(await _maintenance.CompleteAsync(id));
        }

        // DELETE api/maintenance/5   (only completed records)
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _maintenance.DeleteAsync(id);
            if (!result.Succeeded)
                return ToErrorResponse(result);

            return NoContent();
        }

        private ActionResult<MaintenanceRecordDto> ToResponse(ServiceResult<MaintenanceRecordDto> result)
        {
            return result.Succeeded ? result.Value! : ToErrorResponse(result);
        }

        private ActionResult ToErrorResponse<T>(ServiceResult<T> result) => result.Status switch
        {
            ServiceStatus.NotFound => NotFound(result.Error),
            ServiceStatus.Conflict => Conflict(result.Error),
            _ => BadRequest(result.Error)
        };
    }
}
