namespace CampusGear.Api.Dtos
{
    // What the website gets back for a maintenance record.
    public class MaintenanceRecordDto
    {
        public int MaintenanceRecordId { get; set; }
        public int EquipmentId { get; set; }
        public string EquipmentName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime StartedAt { get; set; }
        public DateTime? CompletedAt { get; set; }

        // True once CompletedAt is set.
        public bool IsCompleted { get; set; }
    }
}
