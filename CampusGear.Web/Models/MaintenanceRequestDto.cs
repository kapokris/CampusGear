namespace CampusGear.Web.Models
{
    // Body for POST api/Maintenance (EquipmentId + Description)
    // and PUT api/Maintenance/{id} (Description only)
    public class MaintenanceRequestDto
    {
        public int EquipmentId { get; set; }
        public string Description { get; set; } = string.Empty;
    }
}
