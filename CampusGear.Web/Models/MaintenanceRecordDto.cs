namespace CampusGear.Web.Models
{
    // One maintenance record, as returned by GET api/Maintenance
    public class MaintenanceRecordDto
    {
        public int MaintenanceRecordId { get; set; }
        public int EquipmentId { get; set; }
        public string EquipmentName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime StartedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public bool IsCompleted { get; set; }
    }
}
