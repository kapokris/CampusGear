using CampusGear.Api.Dtos;
using CampusGear.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace CampusGear.Api.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class EquipmentController : ControllerBase
    {
        private readonly IEquipmentService _equipment;

        public EquipmentController(IEquipmentService equipment)
        {
            _equipment = equipment;
        }

        // GET api/equipment
        // GET api/equipment?search=mac&categoryId=1&available=true
        [HttpGet]
        public async Task<ActionResult<List<EquipmentDto>>> GetEquipment(string? search, int? categoryId, bool? available)
        {
            return await _equipment.GetEquipmentAsync(search, categoryId, available);
        }

        // GET api/equipment/5
        [HttpGet("{id}")]
        public async Task<ActionResult<EquipmentDto>> GetEquipmentById(int id)
        {
            var equipment = await _equipment.GetEquipmentByIdAsync(id);
            if (equipment == null)
                return NotFound();

            return equipment;
        }
    }
}
