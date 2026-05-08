
namespace CrudApp.DTOs
{
    public class CreateParkingSlotDto
    {
        public string SlotNumber { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string SlotType { get; set; } = "Regular";
        public decimal PricePerHour { get; set; } = 50.00m;
    }
}