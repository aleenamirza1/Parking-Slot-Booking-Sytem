namespace CrudApp.DTOs
{
    public class ParkingSlotDto
    {
        public int Id { get; set; }
        public string SlotNumber { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string SlotType { get; set; } = string.Empty;
        public bool IsAvailable { get; set; }
        public decimal PricePerHour { get; set; }
    }
}