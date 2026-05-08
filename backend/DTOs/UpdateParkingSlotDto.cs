namespace CrudApp.DTOs
{
 public class UpdateParkingSlotDto
    {
        public string SlotNumber { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string SlotType { get; set; } = string.Empty;
        public decimal PricePerHour { get; set; }
        public bool IsAvailable { get; set; }
    }
}