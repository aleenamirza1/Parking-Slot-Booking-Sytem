using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CrudApp.Models;

namespace CrudApp.Models
{
    public class ParkingSlot : CommonEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        public string SlotNumber { get; set; } = string.Empty;

        public string Location { get; set; } = string.Empty;

        public string SlotType { get; set; } = "Regular"; 

        public bool IsAvailable { get; set; } = true;

        public decimal PricePerHour { get; set; } = 50.00m;

        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}